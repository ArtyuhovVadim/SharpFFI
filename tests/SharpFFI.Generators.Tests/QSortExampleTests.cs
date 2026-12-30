using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SharpFFI.Primitives;
using SharpFFI.Primitives.Annotations;

namespace SharpFFI.Generators.Tests;

[FunctionPointer(CallingConvention = UnmanagedCallingConvention.Cdecl)]
public readonly partial struct QSortCompareFn<T> where T : unmanaged
{
    public partial int Invoke(in T left, in T right);
}

[FunctionCallback<QSortCompareFn<int>>]
[FunctionCallback<QSortCompareFn<float>>]
public readonly partial struct AscendingComparer
{
    public static int Invoke<T>(in T left, in T right) where T : IComparable<T> => left.CompareTo(right);
}

public sealed class QSortExampleTests
{
    [Fact]
    public void QSort_IntSpanOnWindows_SortsElementsInAscendingOrder()
    {
        // Arrange
        if (!OperatingSystem.IsWindows())
        {
            return;
        }

        Span<int> ints = [42, -7, 19, 0, 100, 3];

        // Act
        CStdLib.QSort(ints, AscendingComparer.Instance);

        // Assert
        Assert.True(ints.SequenceEqual([-7, 0, 3, 19, 42, 100]));
    }

    [Fact]
    public void QSort_FloatSpanOnWindows_SortsElementsInAscendingOrder()
    {
        // Arrange
        if (!OperatingSystem.IsWindows())
        {
            return;
        }

        Span<float> floats = [3.5f, -1.25f, 0.0f, 9.75f, 2.0f];

        // Act
        CStdLib.QSort(floats, AscendingComparer.Instance);

        // Assert
        Assert.True(floats.SequenceEqual([-1.25f, 0.0f, 2.0f, 3.5f, 9.75f]));
    }

    [Fact]
    public void QSort_NullComparator_ThrowsArgumentNullException()
    {
        // Arrange
        var nullComparer = QSortCompareFn<int>.Null;

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => CStdLib.QSort<int>([3, 1, 2], nullComparer));
    }
}

internal static partial class CStdLib
{
    public static void QSort<T>(Span<T> items, QSortCompareFn<T> compare) where T : unmanaged
    {
        if (!compare)
        {
            throw new ArgumentNullException(nameof(compare));
        }

        if (items.Length > 1)
        {
            NativeQSort(MemoryMarshal.AsBytes(items), (nuint)items.Length, (nuint)Unsafe.SizeOf<T>(), compare.Address);
        }
    }

    [LibraryImport("ucrtbase", EntryPoint = "qsort")]
    private static partial void NativeQSort(Span<byte> basePtr, nuint count, nuint size, Ptr compare);
}
