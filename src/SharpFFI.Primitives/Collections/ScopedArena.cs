using System.Buffers;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SharpFFI.Primitives.Helpers;
using SharpFFI.Primitives.Utf16;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Collections;

/// <summary>
/// Represents a zero-GC-allocation, stack-only bump-pointer arena allocator backed by an optional <c>stackalloc</c>/pinned buffer with non-relocating <see cref="NativeMemory"/> overflow pages.
/// </summary>
/// <remarks>
/// <b>Memory layout (<see cref="LayoutKind.Sequential"/>, stack-only <see langword="ref struct"/>):</b>
/// fields <c>byte* _current</c>, <c>byte* _end</c>, <c>byte* _initialStart</c>, <c>PageHeader* _headPage</c>, <c>nuint _bytesAllocated</c>, <c>int _initialLength</c> (<c>48</c> bytes on 64-bit, <c>24</c> bytes on 32-bit).
/// Previously returned pointers remain stable across subsequent allocations and page spills until <see cref="Reset"/> or <see cref="Dispose"/>; when supplying <c>pinnedBuffer</c>, pass <c>stackalloc</c> or memory that remains pinned for the entire arena lifetime.
/// </remarks>
[DebuggerDisplay("BytesAllocated = {BytesAllocated}, IsHeapAllocated = {IsHeapAllocated}")]
[StructLayout(LayoutKind.Sequential)]
public unsafe ref struct ScopedArena : IDisposable
{
    private const nuint DefaultMinPageCapacity = 4096;
    private const nuint MaxStandardPageCapacity = 1024 * 1024;

    private byte* _current;
    private byte* _end;
    private byte* _initialStart;
    private PageHeader* _headPage;
    private nuint _bytesAllocated;
    private int _initialLength;

    /// <summary>
    /// Initializes a new <see cref="ScopedArena"/> over an optional caller-supplied <c>stackalloc</c> or pinned byte buffer.
    /// </summary>
    /// <param name="pinnedBuffer">An optional scratch buffer (typically <c>stackalloc byte[N]</c>) used before spilling into <see cref="NativeMemory"/> pages.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ScopedArena(Span<byte> pinnedBuffer = default)
    {
        if (!pinnedBuffer.IsEmpty)
        {
            var start = (byte*)Unsafe.AsPointer(ref MemoryMarshal.GetReference(pinnedBuffer));
            _initialStart = start;
            _initialLength = pinnedBuffer.Length;
            _current = start;
            _end = start + pinnedBuffer.Length;
        }
    }

    /// <summary>
    /// Gets the total payload bytes allocated from this arena since creation or the last <see cref="Reset"/> (excluding alignment padding and page headers).
    /// </summary>
    public readonly nuint BytesAllocated
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _bytesAllocated;
    }

    /// <summary>
    /// Gets a value indicating whether this arena has allocated one or more overflow pages from <see cref="NativeMemory"/>.
    /// </summary>
    public readonly bool IsHeapAllocated
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _headPage is not null;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static nuint GetNaturalAlignment<T>() where T : unmanaged
    {
        if (sizeof(T) <= 1)
        {
            return 1;
        }

        Unsafe.SkipInit(out AlignmentProbe<T> probe);
        var rawOffset = (nuint)Unsafe.ByteOffset(
            ref Unsafe.As<AlignmentProbe<T>, byte>(ref probe),
            ref Unsafe.As<T, byte>(ref probe.Value));
        return rawOffset <= 1 ? 1 : BitOperations.RoundUpToPowerOf2(rawOffset);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static nuint ResolveAlignment<T>(nuint alignment) where T : unmanaged
    {
        var natural = GetNaturalAlignment<T>();
        if (alignment == 0)
        {
            return natural;
        }

        if (!BitOperations.IsPow2(alignment))
        {
            ThrowInvalidAlignment();
        }

        return alignment > natural ? alignment : natural;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static nuint AlignUp(nuint value, nuint alignment)
    {
        var mask = alignment - 1;
        return checked(value + mask) & ~mask;
    }

    [DoesNotReturn]
    private static void ThrowInvalidAlignment() => throw new ArgumentException("Alignment must be zero or a positive power of two.", "alignment");

#pragma warning disable CS0809
    /// <inheritdoc/>
    [EditorBrowsable(EditorBrowsableState.Never)]
    [Obsolete("Equals(object) on ref struct is not supported.", true)]
    public readonly override bool Equals(object? obj) => throw new NotSupportedException();

    /// <inheritdoc/>
    [EditorBrowsable(EditorBrowsableState.Never)]
    [Obsolete("GetHashCode() on ref struct is not supported.", true)]
    public readonly override int GetHashCode() => throw new NotSupportedException();
#pragma warning restore CS0809

    /// <summary>
    /// Allocates an untyped block of <paramref name="byteCount"/> raw bytes in the arena and returns its stable <see cref="Ptr"/> (or <see cref="Ptr.Null"/> if <paramref name="byteCount"/> is <c>0</c>).
    /// </summary>
    /// <param name="byteCount">The number of bytes to allocate.</param>
    /// <param name="clear"><see langword="true"/> to zero-initialize the allocated bytes; <see langword="false"/> (the default) to leave them uninitialized.</param>
    /// <param name="alignment">An optional power-of-two byte alignment (<c>0</c> uses pointer-sized natural alignment <c>sizeof(nint)</c>; pass <c>1</c> for unaligned byte packing).</param>
    /// <returns>A stable <see cref="Ptr"/> to the allocated block, or <see cref="Ptr.Null"/> when <paramref name="byteCount"/> is <c>0</c>.</returns>
    /// <exception cref="ArgumentException"><paramref name="alignment"/> is non-zero and not a power of two.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Ptr AllocBytes(nuint byteCount, bool clear = false, nuint alignment = 0)
    {
        nuint effectiveAlignment;
        if (alignment == 0)
        {
            effectiveAlignment = (nuint)sizeof(nint);
        }
        else
        {
            if (!BitOperations.IsPow2(alignment))
            {
                ThrowInvalidAlignment();
            }

            effectiveAlignment = alignment;
        }

        if (byteCount == 0)
            return Ptr.Null;

        var pointer = AllocRaw(byteCount, effectiveAlignment);
        if (clear)
            NativeMemory.Clear(pointer, byteCount);

        return new Ptr(pointer);
    }

    /// <summary>
    /// Allocates a single <typeparamref name="T"/> slot in the arena and returns its stable <see cref="Ptr{T}"/>.
    /// </summary>
    /// <typeparam name="T">The unmanaged value type to allocate.</typeparam>
    /// <param name="clear"><see langword="true"/> to zero-initialize the slot; <see langword="false"/> (the default) to leave it uninitialized.</param>
    /// <param name="alignment">An optional power-of-two byte alignment (<c>0</c> uses the natural alignment of <typeparamref name="T"/>; values smaller than natural alignment are raised to natural alignment).</param>
    /// <returns>A stable <see cref="Ptr{T}"/> to the allocated slot.</returns>
    /// <exception cref="ArgumentException"><paramref name="alignment"/> is non-zero and not a power of two.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Ptr<T> Alloc<T>(bool clear = false, nuint alignment = 0) where T : unmanaged
    {
        var effectiveAlignment = ResolveAlignment<T>(alignment);
        var pointer = (T*)AllocRaw((nuint)sizeof(T), effectiveAlignment);
        if (clear)
            *pointer = default;

        return new Ptr<T>(pointer);
    }

    /// <summary>
    /// Allocates a single <typeparamref name="T"/> slot in the arena, copies <paramref name="value"/> into it, and returns its stable <see cref="Ptr{T}"/>.
    /// </summary>
    /// <typeparam name="T">The unmanaged value type to store.</typeparam>
    /// <param name="value">The value to copy into the arena.</param>
    /// <param name="alignment">An optional power-of-two byte alignment (<c>0</c> uses the natural alignment of <typeparamref name="T"/>; values smaller than natural alignment are raised to natural alignment).</param>
    /// <returns>A stable <see cref="Ptr{T}"/> to the stored copy of <paramref name="value"/>.</returns>
    /// <exception cref="ArgumentException"><paramref name="alignment"/> is non-zero and not a power of two.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Ptr<T> Copy<T>(scoped in T value, nuint alignment = 0) where T : unmanaged
    {
        var effectiveAlignment = ResolveAlignment<T>(alignment);
        var pointer = (T*)AllocRaw((nuint)sizeof(T), effectiveAlignment);
        *pointer = value;
        return new Ptr<T>(pointer);
    }

    /// <summary>
    /// Allocates a contiguous array of <paramref name="length"/> elements of type <typeparamref name="T"/> in the arena.
    /// </summary>
    /// <typeparam name="T">The unmanaged element type.</typeparam>
    /// <param name="length">The non-negative number of elements to allocate.</param>
    /// <param name="clear"><see langword="true"/> to zero-initialize the elements; <see langword="false"/> (the default) to leave them uninitialized.</param>
    /// <param name="alignment">An optional power-of-two byte alignment (<c>0</c> uses the natural alignment of <typeparamref name="T"/>; values smaller than natural alignment are raised to natural alignment).</param>
    /// <returns>A <see cref="PtrSpan{T}"/> over the allocated elements (or <see cref="PtrSpan{T}.Empty"/> if <paramref name="length"/> is <c>0</c>).</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="length"/> is negative.</exception>
    /// <exception cref="ArgumentException"><paramref name="alignment"/> is non-zero and not a power of two.</exception>
    /// <exception cref="OverflowException"><c>length * sizeof(T)</c> overflows <see cref="nuint"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public PtrSpan<T> AllocSpan<T>(int length, bool clear = false, nuint alignment = 0) where T : unmanaged
    {
        ArgumentOutOfRangeException.ThrowIfNegative(length);
        var effectiveAlignment = ResolveAlignment<T>(alignment);
        if (length == 0)
            return default;

        var byteCount = checked((nuint)length * (nuint)sizeof(T));
        var pointer = (T*)AllocRaw(byteCount, effectiveAlignment);
        if (clear)
            NativeMemory.Clear(pointer, byteCount);

        return new PtrSpan<T>(new Ptr<T>(pointer), (nuint)length, true);
    }

    /// <summary>
    /// Allocates space in the arena and copies the elements of <paramref name="source"/> into it.
    /// </summary>
    /// <typeparam name="T">The unmanaged element type.</typeparam>
    /// <param name="source">The source elements to copy.</param>
    /// <param name="alignment">An optional power-of-two byte alignment (<c>0</c> uses the natural alignment of <typeparamref name="T"/>; values smaller than natural alignment are raised to natural alignment).</param>
    /// <returns>A <see cref="PtrSpan{T}"/> over the copied elements (or <see cref="PtrSpan{T}.Empty"/> if <paramref name="source"/> is empty).</returns>
    /// <exception cref="ArgumentException"><paramref name="alignment"/> is non-zero and not a power of two.</exception>
    /// <exception cref="OverflowException"><c>source.Length * sizeof(T)</c> overflows <see cref="nuint"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public PtrSpan<T> CopySpan<T>(scoped ReadOnlySpan<T> source, nuint alignment = 0) where T : unmanaged
    {
        var effectiveAlignment = ResolveAlignment<T>(alignment);
        if (source.IsEmpty)
            return default;

        var length = source.Length;
        var byteCount = checked((nuint)length * (nuint)sizeof(T));
        var pointer = (T*)AllocRaw(byteCount, effectiveAlignment);
        source.CopyTo(new Span<T>(pointer, length));
        return new PtrSpan<T>(new Ptr<T>(pointer), (nuint)length, true);
    }

    /// <summary>
    /// Encodes <paramref name="value"/> into a null-terminated UTF-8 C string inside the arena (truncating at the first embedded null character, if any), or returns <see cref="Utf8CString.Null"/> when <paramref name="value"/> is <see langword="null"/>.
    /// </summary>
    /// <param name="value">The managed string to encode, or <see langword="null"/>.</param>
    /// <returns>A mutable <see cref="Utf8CString"/> pointing into the arena, or <see cref="Utf8CString.Null"/> if <paramref name="value"/> is <see langword="null"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Utf8CString AllocUtf8(string? value) => value is null ? Utf8CString.Null : AllocUtf8(value.AsSpan());

    /// <summary>
    /// Encodes <paramref name="value"/> into a null-terminated UTF-8 C string inside the arena (truncating at the first embedded null character, if any).
    /// </summary>
    /// <param name="value">The UTF-16 character span to encode.</param>
    /// <returns>A mutable <see cref="Utf8CString"/> pointing into the arena (implicitly convertible to <see cref="ReadOnlyUtf8CString"/>).</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Utf8CString AllocUtf8(scoped ReadOnlySpan<char> value)
    {
        var nullIndex = value.IndexOf('\0');
        if (nullIndex >= 0)
            value = value[..nullIndex];

        return AllocUtf8FromUtf16NoEmbeddedNull(value);
    }

    /// <summary>
    /// Copies <paramref name="utf8Value"/> into a null-terminated UTF-8 C string inside the arena (truncating at the first embedded null byte, if any).
    /// </summary>
    /// <param name="utf8Value">The UTF-8 byte span to copy.</param>
    /// <returns>A mutable <see cref="Utf8CString"/> pointing into the arena (implicitly convertible to <see cref="ReadOnlyUtf8CString"/>).</returns>
    [OverloadResolutionPriority(-1)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Utf8CString AllocUtf8(scoped ReadOnlySpan<byte> utf8Value)
    {
        var nullIndex = utf8Value.IndexOf((byte)0);
        if (nullIndex >= 0)
            utf8Value = utf8Value[..nullIndex];

        var length = utf8Value.Length;
        var destination = AllocRaw(checked((nuint)length + 1), alignment: 1);
        if (length != 0)
            utf8Value.CopyTo(new Span<byte>(destination, length));

        destination[length] = 0;
        return Utf8CString.FromPointer(destination);
    }

    /// <summary>
    /// Encodes a span of managed strings into an aligned <c>const char* const*</c> pointer table and packed null-terminated UTF-8 strings inside the arena.
    /// </summary>
    /// <param name="values">The strings to encode (<see langword="null"/> elements become <see cref="ReadOnlyUtf8CString.Null"/> entries).</param>
    /// <param name="nullTerminatedArray"><see langword="true"/> to append a trailing <see cref="ReadOnlyUtf8CString.Null"/> sentinel after the last entry (e.g., POSIX <c>argv</c>/<c>environ</c>) while keeping the returned <see cref="PtrSpan{T}.Length"/> equal to <c>values.Length</c>.</param>
    /// <returns>A <see cref="PtrSpan{T}"/> of <see cref="ReadOnlyUtf8CString"/> entries of length <c>values.Length</c>.</returns>
    public PtrSpan<ReadOnlyUtf8CString> AllocUtf8Strings(scoped ReadOnlySpan<string?> values, bool nullTerminatedArray = false)
    {
        var count = values.Length;
        var tablePtr = AllocStringTable<ReadOnlyUtf8CString>(count, nullTerminatedArray);

        for (var i = 0; i < count; i++)
        {
            tablePtr[i] = AllocUtf8(values[i]);
        }

        return new PtrSpan<ReadOnlyUtf8CString>(tablePtr, (nuint)count, true);
    }

    /// <summary>
    /// Copies a span of <see cref="Utf8String"/> values into an aligned <c>const char* const*</c> pointer table and packed null-terminated UTF-8 strings inside the arena.
    /// </summary>
    /// <param name="values">The UTF-8 strings to copy into the arena.</param>
    /// <param name="nullTerminatedArray"><see langword="true"/> to append a trailing <see cref="ReadOnlyUtf8CString.Null"/> sentinel after the last entry while keeping the returned <see cref="PtrSpan{T}.Length"/> equal to <c>values.Length</c>.</param>
    /// <returns>A <see cref="PtrSpan{T}"/> of <see cref="ReadOnlyUtf8CString"/> entries of length <c>values.Length</c>.</returns>
    [OverloadResolutionPriority(-1)]
    public PtrSpan<ReadOnlyUtf8CString> AllocUtf8Strings(scoped ReadOnlySpan<Utf8String> values, bool nullTerminatedArray = false)
    {
        var count = values.Length;
        var tablePtr = AllocStringTable<ReadOnlyUtf8CString>(count, nullTerminatedArray);

        for (var i = 0; i < count; i++)
        {
            tablePtr[i] = AllocUtf8(values[i].Span);
        }

        return new PtrSpan<ReadOnlyUtf8CString>(tablePtr, (nuint)count, true);
    }

    /// <summary>
    /// Copies <paramref name="value"/> into a null-terminated UTF-16 C string inside the arena (truncating at the first embedded null character, if any), or returns <see cref="Utf16CString.Null"/> when <paramref name="value"/> is <see langword="null"/>.
    /// </summary>
    /// <param name="value">The managed string to copy, or <see langword="null"/>.</param>
    /// <returns>A mutable <see cref="Utf16CString"/> pointing into the arena, or <see cref="Utf16CString.Null"/> if <paramref name="value"/> is <see langword="null"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Utf16CString AllocUtf16(string? value) => value is null ? Utf16CString.Null : AllocUtf16(value.AsSpan());

    /// <summary>
    /// Copies <paramref name="value"/> into a null-terminated UTF-16 C string inside the arena (truncating at the first embedded null character, if any).
    /// </summary>
    /// <param name="value">The UTF-16 character span to copy.</param>
    /// <returns>A mutable <see cref="Utf16CString"/> pointing into the arena (implicitly convertible to <see cref="ReadOnlyUtf16CString"/>).</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Utf16CString AllocUtf16(scoped ReadOnlySpan<char> value)
    {
        var nullIndex = value.IndexOf('\0');
        if (nullIndex >= 0)
            value = value[..nullIndex];

        var length = value.Length;
        var byteCount = checked(((nuint)length + 1) * sizeof(char));
        var destination = (char*)AllocRaw(byteCount, alignment: sizeof(char));
        if (length != 0)
            value.CopyTo(new Span<char>(destination, length));

        destination[length] = '\0';
        return Utf16CString.FromPointer(destination);
    }

    /// <summary>
    /// Decodes <paramref name="utf8Value"/> into a null-terminated UTF-16 C string inside the arena (truncating at the first embedded null byte, if any).
    /// </summary>
    /// <param name="utf8Value">The UTF-8 byte span to decode.</param>
    /// <returns>A mutable <see cref="Utf16CString"/> pointing into the arena (implicitly convertible to <see cref="ReadOnlyUtf16CString"/>).</returns>
    [OverloadResolutionPriority(-1)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Utf16CString AllocUtf16(scoped ReadOnlySpan<byte> utf8Value)
    {
        var nullIndex = utf8Value.IndexOf((byte)0);
        if (nullIndex >= 0)
            utf8Value = utf8Value[..nullIndex];

        return AllocUtf16FromUtf8NoEmbeddedNull(utf8Value);
    }

    /// <summary>
    /// Copies a span of managed strings into an aligned <c>const char16_t* const*</c> (<c>LPCWSTR*</c>) pointer table and packed null-terminated UTF-16 strings inside the arena.
    /// </summary>
    /// <param name="values">The strings to copy (<see langword="null"/> elements become <see cref="ReadOnlyUtf16CString.Null"/> entries).</param>
    /// <param name="nullTerminatedArray"><see langword="true"/> to append a trailing <see cref="ReadOnlyUtf16CString.Null"/> sentinel after the last entry while keeping the returned <see cref="PtrSpan{T}.Length"/> equal to <c>values.Length</c>.</param>
    /// <returns>A <see cref="PtrSpan{T}"/> of <see cref="ReadOnlyUtf16CString"/> entries of length <c>values.Length</c>.</returns>
    public PtrSpan<ReadOnlyUtf16CString> AllocUtf16Strings(scoped ReadOnlySpan<string?> values, bool nullTerminatedArray = false)
    {
        var count = values.Length;
        var tablePtr = AllocStringTable<ReadOnlyUtf16CString>(count, nullTerminatedArray);

        for (var i = 0; i < count; i++)
        {
            tablePtr[i] = AllocUtf16(values[i]);
        }

        return new PtrSpan<ReadOnlyUtf16CString>(tablePtr, (nuint)count, true);
    }

    /// <summary>
    /// Decodes a span of <see cref="Utf8String"/> values into an aligned <c>const char16_t* const*</c> (<c>LPCWSTR*</c>) pointer table and packed null-terminated UTF-16 strings inside the arena.
    /// </summary>
    /// <param name="values">The UTF-8 strings to decode into UTF-16 inside the arena.</param>
    /// <param name="nullTerminatedArray"><see langword="true"/> to append a trailing <see cref="ReadOnlyUtf16CString.Null"/> sentinel after the last entry while keeping the returned <see cref="PtrSpan{T}.Length"/> equal to <c>values.Length</c>.</param>
    /// <returns>A <see cref="PtrSpan{T}"/> of <see cref="ReadOnlyUtf16CString"/> entries of length <c>values.Length</c>.</returns>
    [OverloadResolutionPriority(-1)]
    public PtrSpan<ReadOnlyUtf16CString> AllocUtf16Strings(scoped ReadOnlySpan<Utf8String> values, bool nullTerminatedArray = false)
    {
        var count = values.Length;
        var tablePtr = AllocStringTable<ReadOnlyUtf16CString>(count, nullTerminatedArray);

        for (var i = 0; i < count; i++)
        {
            tablePtr[i] = AllocUtf16(values[i].Span);
        }

        return new PtrSpan<ReadOnlyUtf16CString>(tablePtr, (nuint)count, true);
    }

    /// <summary>
    /// Releases all <see cref="NativeMemory"/> overflow pages and rewinds the arena cursor to the start of the initial <c>pinnedBuffer</c>, invalidating all previously returned pointers.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Reset()
    {
        FreePages();
        _current = _initialStart;
        _end = _initialStart + _initialLength;
        _bytesAllocated = 0;
    }

    /// <summary>
    /// Releases all <see cref="NativeMemory"/> overflow pages and resets this arena to <see langword="default"/>, invalidating all previously returned pointers.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Dispose()
    {
        FreePages();
        _current = null;
        _end = null;
        _initialStart = null;
        _initialLength = 0;
        _bytesAllocated = 0;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private byte* AllocRaw(nuint byteCount, nuint alignment)
    {
        Debug.Assert(BitOperations.IsPow2(alignment));

        var available = (nuint)(_end - _current);
        if (alignment == 1)
        {
            if (byteCount <= available)
            {
                var unaligned = _current;
                _current = unaligned + byteCount;
                _bytesAllocated += byteCount;
                return unaligned;
            }

            return AllocFromNewPage(byteCount, 1);
        }

        var current = (nuint)_current;
        var mask = alignment - 1;
        var aligned = (current + mask) & ~mask;
        var padding = aligned - current;

        if (padding <= available && byteCount <= available - padding)
        {
            _current = (byte*)(aligned + byteCount);
            _bytesAllocated += byteCount;
            return (byte*)aligned;
        }

        return AllocFromNewPage(byteCount, alignment);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private byte* AllocFromNewPage(nuint byteCount, nuint alignment)
    {
        var previousStandard = _headPage is null ? 0 : _headPage->StandardCapacity;
        var nextStandard = previousStandard switch
        {
            0 => DefaultMinPageCapacity,
            >= MaxStandardPageCapacity => MaxStandardPageCapacity,
            _ => previousStandard * 2
        };

        var payloadCapacity = byteCount > nextStandard ? byteCount : nextStandard;
        var pageAlignment = alignment > (nuint)sizeof(nint) ? alignment : (nuint)sizeof(nint);
        var headerOffset = AlignUp((nuint)sizeof(PageHeader), alignment);
        var totalBytes = checked(headerOffset + payloadCapacity);

        var rawPage = (byte*)NativeMemory.AlignedAlloc(totalBytes, pageAlignment);
        var header = (PageHeader*)rawPage;
        header->Previous = _headPage;
        header->StandardCapacity = nextStandard;
        _headPage = header;

        var result = rawPage + headerOffset;
        var newCurrent = result + byteCount;
        var newEnd = rawPage + totalBytes;

        if ((nuint)(newEnd - newCurrent) > (nuint)(_end - _current))
        {
            _current = newCurrent;
            _end = newEnd;
        }

        _bytesAllocated += byteCount;
        return result;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void FreePages()
    {
        var page = _headPage;
        _headPage = null;
        while (page is not null)
        {
            var previous = page->Previous;
            NativeMemory.AlignedFree(page);
            page = previous;
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private Ptr<TCString> AllocStringTable<TCString>(int count, bool nullTerminatedArray) where TCString : unmanaged
    {
        if (count == 0)
            return nullTerminatedArray ? Alloc<TCString>(clear: true) : Ptr<TCString>.Null;

        var tableSlots = nullTerminatedArray ? checked(count + 1) : count;
        var tablePtr = AllocSpan<TCString>(tableSlots).Pointer;
        if (nullTerminatedArray)
            tablePtr[count] = default;

        return tablePtr;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private Utf8CString AllocUtf8FromUtf16NoEmbeddedNull(scoped ReadOnlySpan<char> value)
    {
        var available = (nuint)(_end - _current);
        if (available > (nuint)value.Length)
        {
            var writableCount = available > int.MaxValue ? int.MaxValue - 1 : (int)available - 1;
            var status = System.Text.Unicode.Utf8.FromUtf16(
                value,
                new Span<byte>(_current, writableCount),
                out _,
                out var written,
                replaceInvalidSequences: true);

            if (status == OperationStatus.Done)
            {
                var result = _current;
                result[written] = 0;
                var totalBytes = (nuint)written + 1;
                _current = result + totalBytes;
                _bytesAllocated += totalBytes;
                return Utf8CString.FromPointer(result);
            }
        }

        return AllocUtf8FromUtf16Slow(value);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private Utf8CString AllocUtf8FromUtf16Slow(scoped ReadOnlySpan<char> value)
    {
        if (value.IsEmpty)
        {
            var emptyDest = AllocRaw(1, alignment: 1);
            emptyDest[0] = 0;
            return Utf8CString.FromPointer(emptyDest);
        }

        if (value.Length <= Utf8TranscodeHelper.MaxSinglePassChars)
        {
            Span<byte> scratch = stackalloc byte[Utf8TranscodeHelper.MaxSinglePassUtf8ScratchBytes];
            var written = Utf8TranscodeHelper.TranscodeUtf16ToUtf8Scratch(value, scratch);
            var shortDest = AllocRaw((nuint)written + 1, alignment: 1);
            scratch[..written].CopyTo(new Span<byte>(shortDest, written));
            shortDest[written] = 0;
            return Utf8CString.FromPointer(shortDest);
        }

        var length = Utf8TranscodeHelper.GetUtf8ByteCount(value);
        var destination = AllocRaw(checked((nuint)length + 1), alignment: 1);
        _ = System.Text.Unicode.Utf8.FromUtf16(value, new Span<byte>(destination, length), out _, out _, replaceInvalidSequences: true);
        destination[length] = 0;
        return Utf8CString.FromPointer(destination);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private Utf16CString AllocUtf16FromUtf8NoEmbeddedNull(scoped ReadOnlySpan<byte> utf8Value)
    {
        var current = (nuint)_current;
        var availableBytes = (nuint)(_end - _current);
        var aligned = (current + 1) & ~(nuint)1;
        var padding = aligned - current;

        if (padding <= availableBytes)
        {
            var availableChars = (availableBytes - padding) / sizeof(char);
            if (availableChars >= 1 && (ulong)utf8Value.Length <= 3UL * (availableChars - 1))
            {
                var writableChars = availableChars > int.MaxValue ? int.MaxValue - 1 : (int)availableChars - 1;
                var status = System.Text.Unicode.Utf8.ToUtf16(
                    utf8Value,
                    new Span<char>((char*)aligned, writableChars),
                    out _,
                    out var written,
                    replaceInvalidSequences: true);

                if (status == OperationStatus.Done)
                {
                    var result = (char*)aligned;
                    result[written] = '\0';
                    var payloadBytes = ((nuint)written + 1) * sizeof(char);
                    _current = (byte*)aligned + payloadBytes;
                    _bytesAllocated += payloadBytes;
                    return Utf16CString.FromPointer(result);
                }
            }
        }

        return AllocUtf16FromUtf8Slow(utf8Value);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private Utf16CString AllocUtf16FromUtf8Slow(scoped ReadOnlySpan<byte> utf8Value)
    {
        if (utf8Value.IsEmpty)
        {
            var emptyDest = (char*)AllocRaw(sizeof(char), alignment: sizeof(char));
            emptyDest[0] = '\0';
            return Utf16CString.FromPointer(emptyDest);
        }

        if (utf8Value.Length <= Utf8TranscodeHelper.MaxSinglePassUtf8Bytes)
        {
            Span<char> scratch = stackalloc char[Utf8TranscodeHelper.MaxSinglePassUtf8Bytes];
            var written = Utf8TranscodeHelper.TranscodeUtf8ToUtf16Scratch(utf8Value, scratch);
            var shortDest = (char*)AllocRaw(((nuint)written + 1) * sizeof(char), alignment: sizeof(char));
            scratch[..written].CopyTo(new Span<char>(shortDest, written));
            shortDest[written] = '\0';
            return Utf16CString.FromPointer(shortDest);
        }

        var charCount = Utf8TranscodeHelper.GetUtf16CharCount(utf8Value);
        var byteCount = checked(((nuint)charCount + 1) * sizeof(char));
        var destination = (char*)AllocRaw(byteCount, alignment: sizeof(char));
        _ = System.Text.Unicode.Utf8.ToUtf16(utf8Value, new Span<char>(destination, charCount), out _, out _, replaceInvalidSequences: true);
        destination[charCount] = '\0';
        return Utf16CString.FromPointer(destination);
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct PageHeader
    {
        public PageHeader* Previous;
        public nuint StandardCapacity;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct AlignmentProbe<T> where T : unmanaged
    {
        public byte Padding;
        public T Value;
    }
}
