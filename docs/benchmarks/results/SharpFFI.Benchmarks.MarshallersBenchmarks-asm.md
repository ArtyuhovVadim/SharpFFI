## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.MarshallersBenchmarks.SharpUtf8String_PinFastPath_16()
;     {
;     ^
;         fixed (byte* ptr = &SharpUtf8StringMarshaller.GetPinnableReference(_u8Str16))
;                ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       sub       rsp,28
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rax,[rcx+60]
       test      rax,rax
       je        short M00_L01
M00_L00:
       cmp       [rax],al
       add       rax,10
       mov       [rsp+20],rax
       mov       rcx,[rsp+20]
       call      qword ptr [7FFF58A84468]; SharpFFI.Benchmarks.MarshallersBenchmarks.ConsumeUtf8(Byte*)
       nop
       add       rsp,28
       ret
M00_L01:
       mov       rcx,offset MT_SharpFFI.Primitives.Utf8.Utf8String
       call      qword ptr [7FFF58685728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,201A94009E0
       mov       rax,[rcx]
       jmp       short M00_L00
; Total bytes of code 79
```
```assembly
; SharpFFI.Benchmarks.MarshallersBenchmarks.ConsumeUtf8(Byte*)
;     private static byte ConsumeUtf8(byte* ptr) => *ptr;
;                                                   ^^^^
       movzx     eax,byte ptr [rcx]
       ret
; Total bytes of code 4
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M02_L00
       ret
M02_L00:
       jmp       qword ptr [7FFF58685C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
       push      rbx
       sub       rsp,30
       xor       eax,eax
       mov       [rsp+28],rax
       mov       rbx,rcx
       mov       rcx,rbx
       call      qword ptr [7FFFB54A4D78]; Precode of System.Runtime.CompilerServices.InitHelpers.InitClassSlow(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rbx+20]
       mov       rax,[rax-18]
       mov       [rsp+28],rax
       mov       rax,[rsp+28]
       and       rax,0FFFFFFFFFFFFFFFE
       xor       ecx,ecx
       mov       [rsp+28],rcx
       add       rsp,30
       pop       rbx
       ret
; Total bytes of code 59
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.MarshallersBenchmarks.SharpUtf8String_PinFastPath_256()
;     {
;     ^
;         fixed (byte* ptr = &SharpUtf8StringMarshaller.GetPinnableReference(_u8Str256))
;                ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       sub       rsp,28
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rax,[rcx+68]
       test      rax,rax
       je        short M00_L01
M00_L00:
       cmp       [rax],al
       add       rax,10
       mov       [rsp+20],rax
       mov       rcx,[rsp+20]
       call      qword ptr [7FFF58A64468]; SharpFFI.Benchmarks.MarshallersBenchmarks.ConsumeUtf8(Byte*)
       nop
       add       rsp,28
       ret
M00_L01:
       mov       rcx,offset MT_SharpFFI.Primitives.Utf8.Utf8String
       call      qword ptr [7FFF58665728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,20C60C009E0
       mov       rax,[rcx]
       jmp       short M00_L00
; Total bytes of code 79
```
```assembly
; SharpFFI.Benchmarks.MarshallersBenchmarks.ConsumeUtf8(Byte*)
;     private static byte ConsumeUtf8(byte* ptr) => *ptr;
;                                                   ^^^^
       movzx     eax,byte ptr [rcx]
       ret
; Total bytes of code 4
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M02_L00
       ret
M02_L00:
       jmp       qword ptr [7FFF58665C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
       push      rbx
       sub       rsp,30
       xor       eax,eax
       mov       [rsp+28],rax
       mov       rbx,rcx
       mov       rcx,rbx
       call      qword ptr [7FFFB54A4D78]; Precode of System.Runtime.CompilerServices.InitHelpers.InitClassSlow(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rbx+20]
       mov       rax,[rax-18]
       mov       [rsp+28],rax
       mov       rax,[rsp+28]
       and       rax,0FFFFFFFFFFFFFFFE
       xor       ecx,ecx
       mov       [rsp+28],rcx
       add       rsp,30
       pop       rbx
       ret
; Total bytes of code 59
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.MarshallersBenchmarks.BclUtf8StringMarshaller_In_16()
;         Span<byte> buffer = stackalloc byte[BclUtf8StringMarshaller.ManagedToUnmanagedIn.BufferSize];
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         BclUtf8StringMarshaller.ManagedToUnmanagedIn marshaller = new();
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             marshaller.FromManaged(_str16, buffer);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             return ConsumeUtf8(marshaller.ToUnmanaged());
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;     }
;     ^
;             marshaller.Free();
;             ^^^^^^^^^^^^^^^^^^
;         }
;         ^
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,80
       vzeroupper
       lea       rbp,[rsp+40]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp+20],ymm4
       mov       rax,0E16B66BA79F2
       mov       [rbp+8],rax
       test      [rsp],esp
       sub       rsp,100
       lea       rdx,[rsp+40]
       vxorps    ymm0,ymm0,ymm0
       vmovdqu32 [rdx],zmm0
       vmovdqu32 [rdx+40],zmm0
       vmovdqu32 [rdx+80],zmm0
       vmovdqu32 [rdx+0C0],zmm0
       mov       rbx,rdx
       xor       edx,edx
       mov       [rbp+18],rdx
       mov       byte ptr [rbp+14],0
       mov       rsi,[rcx+8]
       mov       edi,100
       test      rsi,rsi
       je        near ptr M00_L03
       mov       ecx,[rsi+8]
       lea       rcx,[rcx+rcx*2]
       cmp       rcx,100
       jge       near ptr M00_L06
M00_L00:
       mov       rcx,rbx
       mov       [rbp+18],rcx
       mov       rcx,1761E400108
       mov       r14,[rcx]
       lea       r15,[rsi+0C]
       mov       esi,[rsi+8]
       mov       [rbp+38],r15
       mov       [rbp+30],rbx
       mov       r13,rbx
       lea       rcx,[rbp+28]
       mov       [rsp+20],rcx
       lea       rcx,[rbp+20]
       mov       [rsp+28],rcx
       mov       rcx,r15
       mov       edx,esi
       mov       r8,r13
       mov       r9d,edi
       call      qword ptr [7FFF58677C00]; System.Text.Unicode.Utf8Utility.TranscodeToUtf8(Char*, Int32, Byte*, Int32, Char* ByRef, Byte* ByRef)
       mov       rcx,[rbp+28]
       sub       rcx,r15
       mov       rdx,rcx
       shr       rdx,3F
       add       rcx,rdx
       sar       rcx,1
       mov       eax,[rbp+20]
       sub       eax,r13d
       cmp       ecx,esi
       jne       near ptr M00_L07
M00_L01:
       xor       ecx,ecx
       mov       [rbp+38],rcx
       mov       [rbp+30],rcx
       cmp       eax,edi
       jae       short M00_L04
       mov       ecx,eax
       mov       byte ptr [rbx+rcx],0
M00_L02:
       mov       rcx,[rbp+18]
       call      qword ptr [7FFF58A74480]; SharpFFI.Benchmarks.MarshallersBenchmarks.ConsumeUtf8(Byte*)
       mov       ebx,eax
       jmp       near ptr M00_L08
M00_L03:
       xor       ecx,ecx
       mov       [rbp+18],rcx
       jmp       short M00_L02
M00_L04:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L05:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L06:
       mov       rcx,1761E400108
       mov       rcx,[rcx]
       mov       rdx,rsi
       call      qword ptr [7FFF5877CC60]; Precode of System.Text.UTF8Encoding.GetByteCount(System.String)
       mov       r14d,eax
       add       r14d,1
       jo        short M00_L05
       cmp       r14d,100
       jle       near ptr M00_L00
       mov       ecx,r14d
       call      qword ptr [7FFF5884FD68]; System.Runtime.InteropServices.NativeMemory.Alloc(UIntPtr)
       mov       rbx,rax
       mov       edi,r14d
       mov       byte ptr [rbp+14],1
       jmp       near ptr M00_L00
M00_L07:
       mov       [rsp+20],edi
       mov       [rsp+28],ecx
       mov       [rsp+30],eax
       mov       dword ptr [rsp+38],1
       mov       rcx,r14
       mov       rdx,r15
       mov       r8d,esi
       mov       r9,r13
       call      qword ptr [7FFF58A76808]
       jmp       near ptr M00_L01
M00_L08:
       cmp       byte ptr [rbp+14],0
       jne       short M00_L11
M00_L09:
       mov       eax,ebx
       mov       r8,0E16B66BA79F2
       cmp       [rbp+8],r8
       je        short M00_L10
       call      CORINFO_HELP_FAIL_FAST
M00_L10:
       nop
       lea       rsp,[rbp+40]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L11:
       cmp       qword ptr [rbp+18],0
       je        short M00_L09
       mov       rcx,[rbp+18]
       call      00007FFF586680C0
       jmp       short M00_L09
       sub       rsp,48
       vzeroupper
       cmp       byte ptr [rbp+14],0
       je        short M00_L12
       cmp       qword ptr [rbp+18],0
       je        short M00_L12
       mov       rcx,[rbp+18]
       call      00007FFF586680C0
M00_L12:
       nop
       add       rsp,48
       ret
; Total bytes of code 518
```
```assembly
; System.Text.Unicode.Utf8Utility.TranscodeToUtf8(Char*, Int32, Byte*, Int32, Char* ByRef, Byte* ByRef)
       push      rdi
       push      rsi
       push      rbx
       cmp       edx,r9d
       mov       eax,r9d
       cmovle    eax,edx
       xor       r10d,r10d
       cmp       rax,20
       jae       near ptr M01_L05
M01_L00:
       sub       rax,r10
       cmp       rax,4
       jb        short M01_L02
       lea       r11,[r10+rax-4]
       mov       rbx,[rcx+r10*2]
       mov       rsi,0FF80FF80FF80FF80
       test      rsi,rbx
       jne       near ptr M01_L28
       xchg      ax,ax
M01_L01:
       vmovq     xmm0,rbx
       vpackuswb xmm0,xmm0,xmm0
       vmovd     dword ptr [r8+r10],xmm0
       add       r10,4
       cmp       r10,r11
       ja        short M01_L02
       mov       rbx,[rcx+r10*2]
       mov       rsi,0FF80FF80FF80FF80
       test      rsi,rbx
       jne       near ptr M01_L28
       jmp       short M01_L01
M01_L02:
       test      al,2
       jne       near ptr M01_L26
M01_L03:
       test      al,1
       jne       near ptr M01_L27
M01_L04:
       lea       rcx,[rcx+r10*2]
       add       r8,r10
       cmp       r10d,edx
       jne       near ptr M01_L32
       mov       r11,[rsp+40]
       mov       [r11],rcx
       mov       rax,[rsp+48]
       mov       [rax],r8
       xor       eax,eax
       vzeroupper
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M01_L05:
       mov       r11,[rcx]
       mov       rbx,0FF80FF80FF80FF80
       test      rbx,r11
       mov       rbx,r11
       jne       near ptr M01_L28
       cmp       rax,80
       jb        near ptr M01_L12
       mov       r10,rcx
       vmovups   zmm0,[r10]
       vptestmd  k1,zmm0,dword bcst [7FFF586EC340]
       kortestw  k1,k1
       je        short M01_L06
       xor       r10d,r10d
       jmp       near ptr M01_L11
M01_L06:
       mov       r11,r8
       vpackuswb zmm0,zmm0,zmm0
       vmovups   zmm1,[7FFF586EC380]
       vpermq    zmm0,zmm1,zmm0
       vmovups   [r11],ymm0
       mov       ebx,20
       test      r8b,20
       jne       short M01_L07
       vmovups   zmm0,[r10+40]
       vptestmd  k1,zmm0,dword bcst [7FFF586EC340]
       kortestw  k1,k1
       jne       near ptr M01_L09
       vpackuswb zmm0,zmm0,zmm0
       vmovups   zmm1,[7FFF586EC380]
       vpermq    zmm0,zmm1,zmm0
       vmovups   [r11+20],ymm0
M01_L07:
       mov       rbx,r8
       and       rbx,3F
       neg       rbx
       add       rbx,40
       lea       rsi,[rax-40]
M01_L08:
       vmovups   zmm0,[r10+rbx*2]
       vmovups   zmm1,[r10+rbx*2+40]
       vmovaps   zmm2,zmm0
       vpternlogd zmm2,zmm1,dword bcst [7FFF586EC340],0A8
       vptestmw  k1,zmm2,zmm2
       kortestd  k1,k1
       jne       short M01_L10
       vpackuswb zmm0,zmm0,zmm1
       vmovups   zmm1,[7FFF586EC380]
       vpermq    zmm0,zmm1,zmm0
       vmovups   [r11+rbx],zmm0
       add       rbx,40
       cmp       rbx,rsi
       jbe       short M01_L08
M01_L09:
       mov       r10,rbx
       jmp       short M01_L11
M01_L10:
       vptestmd  k1,zmm0,dword bcst [7FFF586EC340]
       kortestw  k1,k1
       jne       short M01_L09
       vpackuswb zmm0,zmm0,zmm0
       vmovups   zmm1,[7FFF586EC380]
       vpermq    zmm0,zmm1,zmm0
       vmovups   [r11+rbx],ymm0
       add       rbx,20
       jmp       short M01_L09
M01_L11:
       jmp       near ptr M01_L00
M01_L12:
       cmp       rax,40
       jb        near ptr M01_L19
       mov       r10,rcx
       vmovups   ymm0,[r10]
       vptest    ymm0,ymmword ptr [7FFF586EC3C0]
       je        short M01_L13
       xor       r10d,r10d
       jmp       near ptr M01_L18
M01_L13:
       mov       r11,r8
       vpackuswb ymm0,ymm0,ymm0
       vpermq    ymm0,ymm0,0D8
       vmovups   [r11],xmm0
       mov       ebx,10
       test      r8b,10
       jne       short M01_L14
       vmovups   ymm0,[r10+20]
       vptest    ymm0,ymmword ptr [7FFF586EC3C0]
       jne       short M01_L16
       vpackuswb ymm0,ymm0,ymm0
       vpermq    ymm0,ymm0,0D8
       vmovups   [r11+10],xmm0
M01_L14:
       mov       rbx,r8
       and       rbx,1F
       neg       rbx
       add       rbx,20
       lea       rsi,[rax-20]
M01_L15:
       vmovups   ymm0,[r10+rbx*2]
       vmovups   ymm1,[r10+rbx*2+20]
       vmovaps   ymm2,ymm0
       vpternlogd ymm2,ymm1,dword bcst [7FFF586EC340],0A8
       vptest    ymm2,ymm2
       jne       short M01_L17
       vpackuswb ymm0,ymm0,ymm1
       vpermq    ymm0,ymm0,0D8
       vmovups   [r11+rbx],ymm0
       add       rbx,20
       cmp       rbx,rsi
       jbe       short M01_L15
M01_L16:
       mov       r10,rbx
       jmp       short M01_L18
M01_L17:
       vptest    ymm0,ymmword ptr [7FFF586EC3C0]
       jne       short M01_L16
       vpackuswb ymm0,ymm0,ymm0
       vpermq    ymm0,ymm0,0D8
       vmovups   [r11+rbx],xmm0
       add       rbx,10
       jmp       short M01_L16
M01_L18:
       jmp       near ptr M01_L00
M01_L19:
       mov       r10,rcx
       vmovups   xmm0,[r10]
       vptest    xmm0,xmmword ptr [7FFF586EC3C0]
       je        short M01_L20
       xor       r10d,r10d
       jmp       near ptr M01_L25
M01_L20:
       mov       r11,r8
       vpackuswb xmm0,xmm0,xmm0
       vmovsd    qword ptr [r11],xmm0
       mov       ebx,8
       test      r8b,8
       jne       short M01_L21
       vmovups   xmm0,[r10+10]
       vptest    xmm0,xmmword ptr [7FFF586EC3C0]
       jne       short M01_L23
       vpackuswb xmm0,xmm0,xmm0
       vmovsd    qword ptr [r11+8],xmm0
M01_L21:
       mov       rbx,r8
       and       rbx,0F
       neg       rbx
       add       rbx,10
       lea       rsi,[rax-10]
M01_L22:
       vmovups   xmm0,[r10+rbx*2]
       vmovups   xmm1,[r10+rbx*2+10]
       vmovaps   xmm2,xmm0
       vpternlogd xmm2,xmm1,dword bcst [7FFF586EC340],0A8
       vptest    xmm2,xmm2
       jne       short M01_L24
       vpackuswb xmm0,xmm0,xmm1
       vmovups   [r11+rbx],xmm0
       add       rbx,10
       cmp       rbx,rsi
       jbe       short M01_L22
M01_L23:
       mov       r10,rbx
       jmp       short M01_L25
M01_L24:
       vptest    xmm0,xmmword ptr [7FFF586EC3C0]
       jne       short M01_L23
       vpackuswb xmm0,xmm0,xmm0
       vmovsd    qword ptr [r11+rbx],xmm0
       add       rbx,8
       jmp       short M01_L23
M01_L25:
       jmp       near ptr M01_L00
M01_L26:
       mov       r11d,[rcx+r10*2]
       test      r11d,0FF80FF80
       jne       short M01_L29
       lea       rbx,[r8+r10]
       mov       [rbx],r11b
       shr       r11d,10
       mov       [rbx+1],r11b
       add       r10,2
       jmp       near ptr M01_L03
M01_L27:
       movzx     r11d,word ptr [rcx+r10*2]
       cmp       r11d,7F
       ja        near ptr M01_L04
       jmp       short M01_L30
M01_L28:
       mov       eax,ebx
       test      eax,0FF80FF80
       jne       short M01_L31
       lea       r11,[r8+r10]
       mov       [r11],al
       shr       eax,10
       mov       [r11+1],al
       shr       rbx,20
       mov       eax,ebx
       add       r10,2
       mov       r11d,eax
M01_L29:
       test      r11d,0FF80
       jne       near ptr M01_L04
M01_L30:
       mov       [r8+r10],r11b
       inc       r10
       jmp       near ptr M01_L04
M01_L31:
       mov       r11d,eax
       jmp       short M01_L29
M01_L32:
       sub       edx,r10d
       sub       r9d,r10d
       cmp       edx,2
       jl        near ptr M01_L69
       mov       eax,edx
       lea       rax,[rcx+rax*2-4]
M01_L33:
       mov       r10d,[rcx]
       jmp       near ptr M01_L58
M01_L34:
       cmp       r9d,2
       jl        near ptr M01_L70
       mov       ebx,r10d
       shr       ebx,8
       or        ebx,r10d
       mov       [r8],bx
       add       rcx,4
       add       r8,2
       add       r9d,0FFFFFFFE
       mov       r10,rax
       sub       r10,rcx
       mov       rbx,r10
       shr       rbx,3F
       add       r10,rbx
       sar       r10,1
       add       r10d,2
       movsxd    rbx,r9d
       cmp       r10,rbx
       jle       short M01_L35
       jmp       short M01_L36
M01_L35:
       mov       rbx,r10
M01_L36:
       mov       r10d,ebx
       shr       r10d,3
       xor       esi,esi
       jmp       short M01_L38
M01_L37:
       vmovups   xmm0,[rcx]
       vptest    xmm0,xmmword ptr [7FFF586EC3C0]
       jne       short M01_L39
       vpackuswb xmm0,xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       add       rcx,10
       add       r8,8
       inc       esi
M01_L38:
       cmp       esi,r10d
       jb        short M01_L37
       lea       r10d,[rsi*8]
       sub       r9d,r10d
       test      bl,4
       je        near ptr M01_L66
       mov       r10,[rcx]
       mov       rbx,0FF80FF80FF80FF80
       test      rbx,r10
       jne       short M01_L40
       jmp       near ptr M01_L61
M01_L39:
       lea       r10d,[rsi*8]
       sub       r9d,r10d
       vmovq     r10,xmm0
       mov       rsi,0FF80FF80FF80FF80
       test      rsi,r10
       jne       short M01_L40
       vpackuswb xmm1,xmm0,xmm0
       vmovd     dword ptr [r8],xmm1
       add       rcx,8
       add       r8,4
       add       r9d,0FFFFFFFC
       vpextrq   r10,xmm0,1
M01_L40:
       mov       ebx,r10d
       test      ebx,0FF80FF80
       jne       short M01_L41
       mov       esi,ebx
       shr       esi,8
       or        esi,ebx
       mov       [r8],si
       add       rcx,4
       add       r8,2
       add       r9d,0FFFFFFFE
       shr       r10,20
       mov       ebx,r10d
M01_L41:
       test      ebx,0FF80
       jne       short M01_L42
       test      r9d,r9d
       je        near ptr M01_L77
       jmp       short M01_L43
M01_L42:
       test      ebx,0F800
       jne       near ptr M01_L59
       jmp       near ptr M01_L47
M01_L43:
       mov       [r8],bl
       add       rcx,2
       inc       r8
       dec       r9d
       cmp       rcx,rax
       ja        near ptr M01_L68
       mov       ebx,[rcx]
       jmp       short M01_L42
M01_L44:
       cmp       r9d,2
       jl        near ptr M01_L77
       jmp       short M01_L48
M01_L45:
       cmp       r9d,4
       jl        short M01_L46
       mov       r10d,ebx
       shr       r10d,6
       and       r10d,1F001F
       shl       ebx,8
       and       ebx,3F003F00
       add       r10d,ebx
       add       r10d,80C080C0
       mov       [r8],r10d
       add       rcx,4
       add       r8,4
       add       r9d,0FFFFFFFC
       cmp       rcx,rax
       ja        near ptr M01_L68
       mov       ebx,[rcx]
       lea       r10d,[rbx-80]
       movzx     r10d,r10w
       cmp       r10d,780
       jl        short M01_L47
       mov       r10d,ebx
       jmp       near ptr M01_L58
M01_L46:
       mov       r10d,ebx
       jmp       near ptr M01_L70
M01_L47:
       lea       r10d,[rbx-800000]
       cmp       r10d,77FFFFF
       jbe       short M01_L45
       jmp       short M01_L44
M01_L48:
       lea       r10d,[rbx*4]
       and       r10d,1F00
       mov       esi,ebx
       and       esi,3F
       lea       r10d,[r10+rsi+0C080]
       movbe     [r8],r10w
       cmp       ebx,800000
       jb        short M01_L49
       add       rcx,2
       add       r8,2
       add       r9d,0FFFFFFFE
       cmp       rcx,rax
       ja        near ptr M01_L68
       jmp       short M01_L50
M01_L49:
       cmp       r9d,3
       jl        near ptr M01_L67
       jmp       near ptr M01_L62
M01_L50:
       mov       ebx,[rcx]
       jmp       near ptr M01_L59
M01_L51:
       test      ebx,0F8000000
       jne       short M01_L53
       jmp       short M01_L54
M01_L52:
       lea       r10d,[rbx+23FF2800]
       test      r10d,0FC00FC00
       je        near ptr M01_L64
       jmp       near ptr M01_L63
M01_L53:
       lea       r10d,[rbx+28000000]
       cmp       r10d,8000000
       jb        short M01_L54
       cmp       r9d,6
       jge       short M01_L55
M01_L54:
       cmp       r9d,3
       jl        near ptr M01_L77
       jmp       near ptr M01_L56
M01_L55:
       lea       r10d,[rbx*4]
       and       r10d,3F00
       mov       esi,ebx
       and       esi,3F
       shl       esi,10
       or        r10d,esi
       mov       esi,ebx
       shr       esi,4
       and       esi,0F000000
       mov       edi,ebx
       shr       edi,0C
       and       edi,0F
       or        esi,edi
       add       r10d,esi
       add       r10d,0E08080E0
       mov       [r8],r10d
       mov       r10d,ebx
       shr       r10d,16
       and       r10d,3F
       shr       ebx,8
       and       ebx,3F00
       add       r10d,ebx
       add       r10d,8080
       mov       [r8+4],r10w
       add       rcx,4
       add       r8,6
       add       r9d,0FFFFFFFA
       cmp       rcx,rax
       ja        near ptr M01_L68
       mov       ebx,[rcx]
       test      ebx,0F800
       jne       near ptr M01_L59
       mov       r10d,ebx
       jmp       near ptr M01_L58
M01_L56:
       lea       r10d,[rbx*4]
       and       r10d,3F00
       movzx     esi,bx
       shr       esi,0C
       add       r10d,esi
       add       r10d,80E0
       mov       [r8],r10w
       mov       r10d,ebx
       and       r10d,3F
       or        r10d,0FFFFFF80
       mov       [r8+2],r10b
       add       rcx,2
       add       r8,3
       add       r9d,0FFFFFFFD
       cmp       ebx,800000
       jb        short M01_L57
       cmp       rcx,rax
       ja        near ptr M01_L68
       jmp       short M01_L60
M01_L57:
       test      r9d,r9d
       je        near ptr M01_L77
       mov       r10d,ebx
       shr       r10d,10
       mov       [r8],r10b
       add       rcx,2
       inc       r8
       dec       r9d
       cmp       rcx,rax
       ja        near ptr M01_L68
       mov       ebx,[rcx]
       test      ebx,0F800
       jne       short M01_L59
       mov       r10d,ebx
M01_L58:
       test      r10d,0FF80FF80
       je        near ptr M01_L34
       mov       ebx,r10d
       jmp       near ptr M01_L41
M01_L59:
       lea       r10d,[rbx-0D800]
       test      r10d,0F800
       je        near ptr M01_L52
       jmp       near ptr M01_L51
M01_L60:
       mov       ebx,[rcx]
       jmp       near ptr M01_L41
M01_L61:
       vmovq     xmm0,r10
       vpackuswb xmm0,xmm0,xmm0
       vmovd     dword ptr [r8],xmm0
       add       rcx,8
       jmp       short M01_L65
M01_L62:
       mov       r10d,ebx
       shr       r10d,10
       mov       [r8+2],r10b
       add       rcx,4
       add       r8,3
       add       r9d,0FFFFFFFD
       jmp       short M01_L66
M01_L63:
       mov       eax,3
       jmp       near ptr M01_L78
M01_L64:
       cmp       r9d,4
       jl        near ptr M01_L77
       lea       r10d,[rbx+40]
       mov       ebx,r10d
       and       ebx,3
       shl       ebx,14
       or        ebx,808080F0
       mov       esi,r10d
       and       esi,3F0700
       bswap     esi
       rol       esi,10
       or        ebx,esi
       mov       esi,r10d
       shr       esi,6
       and       esi,0F0000
       or        ebx,esi
       and       r10d,0FC
       shl       r10d,6
       or        r10d,ebx
       mov       [r8],r10d
       add       rcx,4
M01_L65:
       add       r8,4
       add       r9d,0FFFFFFFC
M01_L66:
       cmp       rcx,rax
       jbe       near ptr M01_L33
       jmp       short M01_L68
M01_L67:
       add       rcx,2
       add       r8,2
       jmp       near ptr M01_L77
M01_L68:
       sub       rax,rcx
       mov       rdx,rax
       shr       rdx,3F
       add       rdx,rax
       sar       rdx,1
       add       edx,2
M01_L69:
       test      edx,edx
       je        near ptr M01_L76
       movzx     r10d,word ptr [rcx]
       jmp       short M01_L71
M01_L70:
       movzx     r10d,r10w
M01_L71:
       cmp       r10d,7F
       ja        short M01_L72
       test      r9d,r9d
       je        near ptr M01_L77
       mov       [r8],r10b
       add       rcx,2
       inc       r8
       jmp       near ptr M01_L75
M01_L72:
       cmp       r10d,800
       jae       short M01_L73
       cmp       r9d,2
       jl        near ptr M01_L77
       mov       r9d,r10d
       and       r9d,3F
       or        r9d,0FFFFFF80
       mov       [r8+1],r9b
       shr       r10d,6
       or        r10d,0FFFFFFC0
       mov       [r8],r10b
       add       rcx,2
       add       r8,2
       jmp       short M01_L75
M01_L73:
       lea       eax,[r10-0D800]
       cmp       eax,7FF
       jbe       short M01_L74
       cmp       r9d,3
       jl        short M01_L77
       mov       eax,r10d
       and       eax,3F
       or        eax,0FFFFFF80
       mov       [r8+2],al
       mov       eax,r10d
       shr       eax,6
       and       eax,3F
       or        eax,0FFFFFF80
       mov       [r8+1],al
       shr       r10d,0C
       or        r10d,0FFFFFFE0
       mov       [r8],r10b
       add       rcx,2
       add       r8,3
       jmp       short M01_L75
M01_L74:
       cmp       r10d,0DBFF
       ja        near ptr M01_L63
       mov       eax,2
       jmp       short M01_L78
M01_L75:
       cmp       edx,1
       jg        short M01_L77
M01_L76:
       xor       eax,eax
       jmp       short M01_L78
M01_L77:
       mov       eax,1
M01_L78:
       mov       r11,[rsp+40]
       mov       [r11],rcx
       mov       rcx,[rsp+48]
       mov       [rcx],r8
       vzeroupper
       pop       rbx
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 2404
```
```assembly
; SharpFFI.Benchmarks.MarshallersBenchmarks.ConsumeUtf8(Byte*)
;     private static byte ConsumeUtf8(byte* ptr) => *ptr;
;                                                   ^^^^
       movzx     eax,byte ptr [rcx]
       ret
; Total bytes of code 4
```
```assembly
; System.Runtime.InteropServices.NativeMemory.Alloc(UIntPtr)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,88
       lea       rbp,[rsp+0C0]
       mov       [rbp-98],rcx
       lea       rcx,[rbp-90]
       call      qword ptr [7FFFB5489030]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rcx,[rbp-98]
       call      qword ptr [rax]
       mov       rbx,rax
       lea       rcx,[rbp-90]
       call      qword ptr [7FFFB5489038]; CORINFO_HELP_JIT_PINVOKE_END
       mov       rax,rbx
       test      rax,rax
       je        short M03_L00
       add       rsp,88
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M03_L00:
       call      qword ptr [7FFFB549F488]
       int       3
; Total bytes of code 114
```
```assembly
; System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rbx,rdx
       call      qword ptr [7FFFB548EC68]
       mov       rsi,rax
       mov       rcx,rax
       call      qword ptr [7FFFB5489058]; Precode of System.RuntimeTypeHandle.GetRuntimeTypeFromHandle(IntPtr)
       mov       rdx,rax
       mov       rcx,rbx
       mov       r8d,1
       call      qword ptr [7FFFB549A5E8]
       mov       r8,rax
       test      r8,r8
       je        short M04_L00
       mov       rcx,rsi
       cmp       [r8],rcx
       je        short M04_L00
       mov       rdx,rax
       call      qword ptr [7FFFB5489090]; Precode of System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       mov       r8,rax
M04_L00:
       mov       rax,r8
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 88
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.MarshallersBenchmarks.BclUtf8StringMarshaller_In_96()
;         Span<byte> buffer = stackalloc byte[BclUtf8StringMarshaller.ManagedToUnmanagedIn.BufferSize];
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         BclUtf8StringMarshaller.ManagedToUnmanagedIn marshaller = new();
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             marshaller.FromManaged(_str96, buffer);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             return ConsumeUtf8(marshaller.ToUnmanaged());
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;     }
;     ^
;             marshaller.Free();
;             ^^^^^^^^^^^^^^^^^^
;         }
;         ^
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,98
       vzeroupper
       lea       rbp,[rsp+40]
       xor       eax,eax
       mov       [rbp+18],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp+20],ymm4
       vmovdqa   xmmword ptr [rbp+40],xmm4
       mov       [rbp+50],rax
       mov       rax,8DE1CD5BF80D
       mov       [rbp],rax
       test      [rsp],esp
       sub       rsp,100
       lea       r8,[rsp+40]
       vxorps    ymm0,ymm0,ymm0
       vmovdqu32 [r8],zmm0
       vmovdqu32 [r8+40],zmm0
       vmovdqu32 [r8+80],zmm0
       vmovdqu32 [r8+0C0],zmm0
       mov       rbx,r8
       xor       r8d,r8d
       mov       [rbp+10],r8
       mov       byte ptr [rbp+0C],0
       mov       rsi,[rcx+10]
       mov       edi,100
       test      rsi,rsi
       je        near ptr M00_L04
       mov       r14d,[rsi+8]
       mov       r8d,r14d
       lea       r8,[r8+r8*2]
       cmp       r8,100
       jl        near ptr M00_L01
       mov       r8,1EDFC000108
       mov       r15,[r8]
       lea       r8,[rsi+0C]
       mov       [rbp+50],r8
       mov       r13,[rbp+50]
       mov       r12d,r14d
       lea       r8,[rbp+40]
       lea       r9,[rbp+38]
       mov       rcx,r13
       mov       edx,r12d
       call      qword ptr [7FFF58677AE0]; System.Text.Unicode.Utf16Utility.GetPointerToFirstInvalidChar(Char*, Int32, Int64 ByRef, Int32 ByRef)
       sub       rax,r13
       mov       r9,rax
       shr       r9,3F
       add       r9,rax
       sar       r9,1
       movsxd    rax,r9d
       add       rax,[rbp+40]
       cmp       rax,7FFFFFFF
       ja        near ptr M00_L06
       mov       [rbp+4C],eax
       cmp       r9d,r12d
       jne       near ptr M00_L05
M00_L00:
       xor       ecx,ecx
       mov       [rbp+50],rcx
       mov       eax,[rbp+4C]
       mov       r15d,eax
       add       r15d,1
       jo        near ptr M00_L08
       cmp       r15d,100
       jg        near ptr M00_L09
M00_L01:
       mov       rcx,rbx
       mov       [rbp+10],rcx
       mov       rcx,1EDFC000108
       mov       r15,[rcx]
       add       rsi,0C
       mov       [rbp+30],rsi
       mov       [rbp+28],rbx
       mov       r13,rbx
       lea       rcx,[rbp+20]
       mov       [rsp+20],rcx
       lea       rcx,[rbp+18]
       mov       [rsp+28],rcx
       mov       rcx,rsi
       mov       edx,r14d
       mov       r8,r13
       mov       r9d,edi
       call      qword ptr [7FFF58677C00]; System.Text.Unicode.Utf8Utility.TranscodeToUtf8(Char*, Int32, Byte*, Int32, Char* ByRef, Byte* ByRef)
       mov       rcx,[rbp+20]
       sub       rcx,rsi
       mov       rdx,rcx
       shr       rdx,3F
       add       rcx,rdx
       sar       rcx,1
       mov       eax,[rbp+18]
       sub       eax,r13d
       cmp       ecx,r14d
       jne       short M00_L10
M00_L02:
       xor       ecx,ecx
       mov       [rbp+30],rcx
       mov       [rbp+28],rcx
       cmp       eax,edi
       jae       short M00_L07
       mov       ecx,eax
       mov       byte ptr [rbx+rcx],0
M00_L03:
       mov       rcx,[rbp+10]
       call      qword ptr [7FFF58A74480]; SharpFFI.Benchmarks.MarshallersBenchmarks.ConsumeUtf8(Byte*)
       mov       ebx,eax
       jmp       near ptr M00_L11
M00_L04:
       xor       ecx,ecx
       mov       [rbp+10],rcx
       jmp       short M00_L03
M00_L05:
       mov       rcx,r15
       mov       rdx,r13
       mov       r8d,r12d
       call      qword ptr [7FFF58A761D8]
       add       eax,[rbp+4C]
       mov       r15d,eax
       test      r15d,r15d
       mov       [rbp+4C],r15d
       jge       near ptr M00_L00
M00_L06:
       call      qword ptr [7FFF58A761F0]
       int       3
M00_L07:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L08:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L09:
       mov       ecx,r15d
       call      qword ptr [7FFF5884FD68]; System.Runtime.InteropServices.NativeMemory.Alloc(UIntPtr)
       mov       rbx,rax
       mov       edi,r15d
       mov       byte ptr [rbp+0C],1
       jmp       near ptr M00_L01
M00_L10:
       mov       [rsp+20],edi
       mov       [rsp+28],ecx
       mov       [rsp+30],eax
       mov       dword ptr [rsp+38],1
       mov       rcx,r15
       mov       rdx,rsi
       mov       r8d,r14d
       mov       r9,r13
       call      qword ptr [7FFF58A76958]
       jmp       near ptr M00_L02
M00_L11:
       cmp       byte ptr [rbp+0C],0
       jne       short M00_L14
M00_L12:
       mov       eax,ebx
       mov       r8,8DE1CD5BF80D
       cmp       [rbp],r8
       je        short M00_L13
       call      CORINFO_HELP_FAIL_FAST
M00_L13:
       nop
       lea       rsp,[rbp+58]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L14:
       cmp       qword ptr [rbp+10],0
       je        short M00_L12
       mov       rcx,[rbp+10]
       call      00007FFF586680C0
       jmp       short M00_L12
       sub       rsp,48
       vzeroupper
       cmp       byte ptr [rbp+0C],0
       je        short M00_L15
       cmp       qword ptr [rbp+10],0
       je        short M00_L15
       mov       rcx,[rbp+10]
       call      00007FFF586680C0
M00_L15:
       nop
       add       rsp,48
       ret
; Total bytes of code 664
```
```assembly
; System.Text.Unicode.Utf16Utility.GetPointerToFirstInvalidChar(Char*, Int32, Int64 ByRef, Int32 ByRef)
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       mov       rax,rcx
       mov       r10d,edx
       mov       r11,rax
       cmp       r10,40
       jb        short M01_L02
       vbroadcastss zmm0,dword ptr [7FFF586EC480]
       vptestmd  k1,zmm0,[rax]
       kortestw  k1,k1
       jne       short M01_L03
       lea       rbx,[r11+r10*2-40]
       add       r11,40
       mov       rax,r11
       and       rax,0FFFFFFFFFFFFFFC0
       vptestmd  k1,zmm0,[rax]
       kortestw  k1,k1
       jne       short M01_L01
M01_L00:
       add       rax,40
       cmp       rax,rbx
       ja        short M01_L01
       vptestmd  k1,zmm0,[rax]
       kortestw  k1,k1
       je        short M01_L00
M01_L01:
       mov       r11,rax
       sub       r11,rcx
       shr       r11,1
       sub       r10,r11
       jmp       short M01_L03
M01_L02:
       cmp       r10,20
       jae       near ptr M01_L12
       cmp       r10,10
       jae       near ptr M01_L10
M01_L03:
       cmp       r10,4
       jb        short M01_L05
M01_L04:
       mov       r11d,[rax]
       mov       ebx,[rax+4]
       mov       esi,r11d
       or        esi,ebx
       test      esi,0FF80FF80
       jne       near ptr M01_L14
       add       rax,8
       add       r10,0FFFFFFFFFFFFFFFC
       cmp       r10,4
       jae       short M01_L04
M01_L05:
       test      r10b,2
       je        short M01_L06
       mov       r11d,[rax]
       test      r11d,0FF80FF80
       jne       near ptr M01_L15
       add       rax,4
M01_L06:
       test      r10b,1
       je        short M01_L08
       cmp       word ptr [rax],7F
       ja        short M01_L08
M01_L07:
       add       rax,2
M01_L08:
       sub       rax,rcx
       shr       rax,1
       mov       r10d,eax
       lea       rcx,[rcx+r10*2]
       sub       edx,eax
       jne       near ptr M01_L17
       xor       edx,edx
       mov       [r8],rdx
       mov       [r9],edx
M01_L09:
       mov       rax,rcx
       vzeroupper
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M01_L10:
       vbroadcastss xmm0,dword ptr [7FFF586EC480]
       vptest    xmm0,xmmword ptr [rax]
       jne       near ptr M01_L03
       lea       rbx,[r11+r10*2-10]
       lea       rax,[r11+10]
       and       rax,0FFFFFFFFFFFFFFF0
       vpand     xmm1,xmm0,[rax]
       vptest    xmm1,xmm1
       jne       near ptr M01_L01
M01_L11:
       add       rax,10
       cmp       rax,rbx
       ja        near ptr M01_L01
       vpand     xmm1,xmm0,[rax]
       vptest    xmm1,xmm1
       jne       near ptr M01_L01
       jmp       short M01_L11
M01_L12:
       vbroadcastss ymm0,dword ptr [7FFF586EC480]
       vptest    ymm0,ymmword ptr [rax]
       jne       near ptr M01_L03
       lea       rbx,[r11+r10*2-20]
       lea       rax,[r11+20]
       and       rax,0FFFFFFFFFFFFFFE0
       vpand     ymm1,ymm0,[rax]
       vptest    ymm1,ymm1
       jne       near ptr M01_L01
M01_L13:
       add       rax,20
       cmp       rax,rbx
       ja        near ptr M01_L01
       vpand     ymm1,ymm0,[rax]
       vptest    ymm1,ymm1
       jne       near ptr M01_L01
       jmp       short M01_L13
M01_L14:
       test      r11d,0FF80FF80
       je        short M01_L16
M01_L15:
       test      r11d,0FF80
       jne       near ptr M01_L08
       jmp       near ptr M01_L07
M01_L16:
       mov       r11d,ebx
       add       rax,4
       jmp       short M01_L15
M01_L17:
       xor       eax,eax
       xor       r10d,r10d
       mov       r11d,edx
       lea       r11,[rcx+r11*2]
       cmp       edx,8
       jl        near ptr M01_L22
       vbroadcastss xmm0,dword ptr [7FFF586EC484]
       lea       rdx,[r11-10]
M01_L18:
       vmovups   xmm1,[rcx]
       add       rcx,10
       vpaddusw  xmm2,xmm1,xmm0
       vpminuw   xmm3,xmm1,[7FFF586EC490]
       vpor      xmm2,xmm2,xmm3
       vpmovmskb ebx,xmm2
       popcnt    ebx,ebx
       vpaddw    xmm2,xmm1,[7FFF586EC4A0]
       vpcmpgtw  xmm2,xmm0,xmm2
       vpmovmskb esi,xmm2
M01_L19:
       cmp       esi,0FFFF
       je        short M01_L21
       not       esi
       vpsrlw    xmm2,xmm1,3
       vpmovmskb edi,xmm2
       mov       ebp,edi
       and       ebp,esi
       xor       edi,5555
       and       esi,edi
       shl       esi,2
       movzx     edi,si
       cmp       edi,ebp
       jne       near ptr M01_L24
       cmp       esi,0FFFF
       jbe       short M01_L20
       movzx     esi,si
       add       rbx,0FFFFFFFFFFFFFFFE
       add       rcx,0FFFFFFFFFFFFFFFE
M01_L20:
       popcnt    esi,esi
       sub       r10d,esi
       sub       rax,rsi
       sub       rax,rsi
       mov       esi,0FFFF
       jmp       short M01_L19
M01_L21:
       add       rax,rbx
       cmp       rcx,rdx
       jbe       near ptr M01_L18
M01_L22:
       cmp       rcx,r11
       jae       short M01_L25
       movzx     edx,word ptr [rcx]
       cmp       edx,7F
       jbe       short M01_L23
       lea       ebx,[rdx+1F800]
       shr       ebx,10
       add       rax,rbx
       add       edx,0FFFF2800
       cmp       edx,7FF
       ja        short M01_L23
       add       rax,0FFFFFFFFFFFFFFFE
       mov       rdx,r11
       sub       rdx,rcx
       cmp       rdx,4
       jb        short M01_L25
       mov       edx,[rcx]
       add       edx,23FF2800
       test      edx,0FC00FC00
       jne       short M01_L25
       dec       r10d
       add       rax,2
       add       rcx,2
M01_L23:
       add       rcx,2
       jmp       short M01_L22
M01_L24:
       add       rcx,0FFFFFFFFFFFFFFF0
       jmp       short M01_L22
M01_L25:
       mov       [r8],rax
       mov       [r9],r10d
       jmp       near ptr M01_L09
; Total bytes of code 725
```
```assembly
; System.Text.Unicode.Utf8Utility.TranscodeToUtf8(Char*, Int32, Byte*, Int32, Char* ByRef, Byte* ByRef)
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       mov       r10,[rsp+48]
       mov       r11,[rsp+50]
       cmp       edx,r9d
       mov       eax,r9d
       cmovle    eax,edx
       xor       ebx,ebx
       cmp       rax,20
       jb        near ptr M02_L03
       mov       rsi,[rcx]
       mov       rdi,0FF80FF80FF80FF80
       test      rdi,rsi
       mov       rdi,rsi
       jne       near ptr M02_L26
       cmp       rax,80
       jae       near ptr M02_L08
       cmp       rax,40
       jb        near ptr M02_L17
       mov       rbx,rcx
       vmovups   ymm0,[rbx]
       vbroadcastss ymm1,dword ptr [7FFF586ED1C0]
       vptest    ymm1,ymm0
       jne       near ptr M02_L15
       mov       rsi,r8
       vpackuswb ymm0,ymm0,ymm0
       vpermq    ymm0,ymm0,0D8
       vmovups   [rsi],xmm0
       mov       edi,10
       test      r8b,10
       jne       short M02_L00
       vmovups   ymm0,[rbx+20]
       vptest    ymm1,ymm0
       jne       near ptr M02_L02
       vpackuswb ymm0,ymm0,ymm0
       vpermq    ymm0,ymm0,0D8
       vmovups   [rsi+10],xmm0
M02_L00:
       mov       rdi,r8
       and       rdi,1F
       neg       rdi
       add       rdi,20
       lea       rbp,[rax-20]
       vmovups   ymm0,[rbx+rdi*2]
       vmovups   ymm2,[rbx+rdi*2+20]
       vmovaps   ymm3,ymm0
       vpternlogd ymm3,ymm1,ymm2,0C8
       vptest    ymm3,ymm3
       jne       near ptr M02_L16
       nop       dword ptr [rax+rax]
M02_L01:
       vpackuswb ymm0,ymm0,ymm2
       vpermq    ymm2,ymm0,0D8
       vmovups   [rsi+rdi],ymm2
       add       rdi,20
       cmp       rdi,rbp
       ja        short M02_L02
       vmovups   ymm0,[rbx+rdi*2]
       vmovups   ymm2,[rbx+rdi*2+20]
       vmovaps   ymm3,ymm0
       vpternlogd ymm3,ymm1,ymm2,0C8
       vptest    ymm3,ymm3
       jne       near ptr M02_L16
       jmp       short M02_L01
M02_L02:
       mov       rbx,rdi
M02_L03:
       sub       rax,rbx
       cmp       rax,4
       jb        short M02_L05
       lea       rsi,[rbx+rax-4]
       mov       rdi,[rcx+rbx*2]
       mov       rbp,0FF80FF80FF80FF80
       test      rbp,rdi
       jne       near ptr M02_L26
M02_L04:
       vmovq     xmm0,rdi
       vpackuswb xmm0,xmm0,xmm0
       vmovd     dword ptr [r8+rbx],xmm0
       add       rbx,4
       cmp       rbx,rsi
       ja        short M02_L05
       mov       rdi,[rcx+rbx*2]
       mov       rbp,0FF80FF80FF80FF80
       test      rbp,rdi
       jne       near ptr M02_L26
       jmp       short M02_L04
M02_L05:
       test      al,2
       jne       near ptr M02_L24
M02_L06:
       test      al,1
       jne       near ptr M02_L25
M02_L07:
       lea       rcx,[rcx+rbx*2]
       add       r8,rbx
       cmp       ebx,edx
       jne       near ptr M02_L30
       mov       [r10],rcx
       mov       [r11],r8
       xor       eax,eax
       vzeroupper
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M02_L08:
       mov       rbx,rcx
       vmovups   zmm0,[rbx]
       vptestmd  k1,zmm0,dword bcst [7FFF586ED1C0]
       kortestw  k1,k1
       je        short M02_L09
       xor       ebx,ebx
       jmp       near ptr M02_L14
M02_L09:
       mov       rsi,r8
       vpackuswb zmm0,zmm0,zmm0
       vmovups   zmm1,[7FFF586ED200]
       vpermq    zmm0,zmm1,zmm0
       vmovups   [rsi],ymm0
       mov       edi,20
       test      r8b,20
       jne       short M02_L10
       vmovups   zmm0,[rbx+40]
       vptestmd  k1,zmm0,dword bcst [7FFF586ED1C0]
       kortestw  k1,k1
       jne       near ptr M02_L12
       vpackuswb zmm0,zmm0,zmm0
       vmovups   zmm1,[7FFF586ED200]
       vpermq    zmm0,zmm1,zmm0
       vmovups   [rsi+20],ymm0
M02_L10:
       mov       rdi,r8
       and       rdi,3F
       neg       rdi
       add       rdi,40
       lea       rbp,[rax-40]
M02_L11:
       vmovups   zmm0,[rbx+rdi*2]
       vmovups   zmm1,[rbx+rdi*2+40]
       vmovaps   zmm2,zmm0
       vpternlogd zmm2,zmm1,dword bcst [7FFF586ED1C0],0A8
       vptestmw  k1,zmm2,zmm2
       kortestd  k1,k1
       jne       short M02_L13
       vpackuswb zmm0,zmm0,zmm1
       vmovups   zmm1,[7FFF586ED200]
       vpermq    zmm0,zmm1,zmm0
       vmovups   [rsi+rdi],zmm0
       add       rdi,40
       cmp       rdi,rbp
       jbe       short M02_L11
M02_L12:
       mov       rbx,rdi
       jmp       short M02_L14
M02_L13:
       vptestmd  k1,zmm0,dword bcst [7FFF586ED1C0]
       kortestw  k1,k1
       jne       short M02_L12
       vpackuswb zmm0,zmm0,zmm0
       vmovups   zmm1,[7FFF586ED200]
       vpermq    zmm0,zmm1,zmm0
       vmovups   [rsi+rdi],ymm0
       add       rdi,20
       jmp       short M02_L12
M02_L14:
       jmp       near ptr M02_L03
M02_L15:
       xor       ebx,ebx
       jmp       near ptr M02_L03
M02_L16:
       vptest    ymm1,ymm0
       jne       near ptr M02_L02
       vpackuswb ymm0,ymm0,ymm0
       vpermq    ymm0,ymm0,0D8
       vmovups   [rsi+rdi],xmm0
       add       rdi,10
       jmp       near ptr M02_L02
M02_L17:
       mov       rbx,rcx
       vmovups   xmm0,[rbx]
       vptest    xmm0,xmmword ptr [7FFF586ED240]
       je        short M02_L18
       xor       ebx,ebx
       jmp       near ptr M02_L23
M02_L18:
       mov       rsi,r8
       vpackuswb xmm0,xmm0,xmm0
       vmovsd    qword ptr [rsi],xmm0
       mov       edi,8
       test      r8b,8
       jne       short M02_L19
       vmovups   xmm0,[rbx+10]
       vptest    xmm0,xmmword ptr [7FFF586ED240]
       jne       short M02_L21
       vpackuswb xmm0,xmm0,xmm0
       vmovsd    qword ptr [rsi+8],xmm0
M02_L19:
       mov       rdi,r8
       and       rdi,0F
       neg       rdi
       add       rdi,10
       lea       rbp,[rax-10]
M02_L20:
       vmovups   xmm0,[rbx+rdi*2]
       vmovups   xmm1,[rbx+rdi*2+10]
       vmovaps   xmm2,xmm0
       vpternlogd xmm2,xmm1,dword bcst [7FFF586ED1C0],0A8
       vptest    xmm2,xmm2
       jne       short M02_L22
       vpackuswb xmm0,xmm0,xmm1
       vmovups   [rsi+rdi],xmm0
       add       rdi,10
       cmp       rdi,rbp
       jbe       short M02_L20
M02_L21:
       mov       rbx,rdi
       jmp       short M02_L23
M02_L22:
       vptest    xmm0,xmmword ptr [7FFF586ED240]
       jne       short M02_L21
       vpackuswb xmm0,xmm0,xmm0
       vmovsd    qword ptr [rsi+rdi],xmm0
       add       rdi,8
       jmp       short M02_L21
M02_L23:
       jmp       near ptr M02_L03
M02_L24:
       mov       esi,[rcx+rbx*2]
       test      esi,0FF80FF80
       jne       short M02_L27
       lea       rdi,[r8+rbx]
       mov       [rdi],sil
       shr       esi,10
       mov       [rdi+1],sil
       add       rbx,2
       jmp       near ptr M02_L06
M02_L25:
       movzx     esi,word ptr [rcx+rbx*2]
       cmp       esi,7F
       ja        near ptr M02_L07
       jmp       short M02_L28
M02_L26:
       mov       eax,edi
       test      eax,0FF80FF80
       jne       short M02_L29
       lea       rsi,[r8+rbx]
       mov       [rsi],al
       shr       eax,10
       mov       [rsi+1],al
       shr       rdi,20
       mov       eax,edi
       add       rbx,2
       mov       esi,eax
M02_L27:
       test      esi,0FF80
       jne       near ptr M02_L07
M02_L28:
       mov       [r8+rbx],sil
       inc       rbx
       jmp       near ptr M02_L07
M02_L29:
       mov       esi,eax
       jmp       short M02_L27
M02_L30:
       sub       edx,ebx
       sub       r9d,ebx
       cmp       edx,2
       jl        near ptr M02_L67
       mov       eax,edx
       lea       rax,[rcx+rax*2-4]
M02_L31:
       mov       ebx,[rcx]
       jmp       near ptr M02_L56
M02_L32:
       cmp       r9d,2
       jl        near ptr M02_L68
       mov       esi,ebx
       shr       esi,8
       or        esi,ebx
       mov       [r8],si
       add       rcx,4
       add       r8,2
       add       r9d,0FFFFFFFE
       mov       rbx,rax
       sub       rbx,rcx
       mov       rsi,rbx
       shr       rsi,3F
       add       rbx,rsi
       sar       rbx,1
       add       ebx,2
       movsxd    rsi,r9d
       cmp       rbx,rsi
       jle       short M02_L33
       jmp       short M02_L34
M02_L33:
       mov       rsi,rbx
M02_L34:
       mov       ebx,esi
       shr       ebx,3
       xor       edi,edi
       jmp       short M02_L36
M02_L35:
       vmovups   xmm0,[rcx]
       vptest    xmm0,xmmword ptr [7FFF586ED240]
       jne       short M02_L37
       vpackuswb xmm0,xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       add       rcx,10
       add       r8,8
       inc       edi
M02_L36:
       cmp       edi,ebx
       jb        short M02_L35
       lea       ebx,[rdi*8]
       sub       r9d,ebx
       test      sil,4
       je        near ptr M02_L64
       mov       rbx,[rcx]
       mov       rsi,0FF80FF80FF80FF80
       test      rsi,rbx
       jne       short M02_L38
       jmp       near ptr M02_L59
M02_L37:
       shl       edi,3
       sub       r9d,edi
       vmovq     rbx,xmm0
       mov       rsi,0FF80FF80FF80FF80
       test      rsi,rbx
       jne       short M02_L38
       vpackuswb xmm1,xmm0,xmm0
       vmovd     dword ptr [r8],xmm1
       add       rcx,8
       add       r8,4
       add       r9d,0FFFFFFFC
       vpextrq   rbx,xmm0,1
M02_L38:
       mov       esi,ebx
       test      esi,0FF80FF80
       jne       short M02_L39
       mov       edi,esi
       shr       edi,8
       or        edi,esi
       mov       [r8],di
       add       rcx,4
       add       r8,2
       add       r9d,0FFFFFFFE
       shr       rbx,20
       mov       esi,ebx
M02_L39:
       test      esi,0FF80
       jne       short M02_L40
       test      r9d,r9d
       je        near ptr M02_L75
       jmp       short M02_L41
M02_L40:
       test      esi,0F800
       jne       near ptr M02_L57
       jmp       near ptr M02_L45
M02_L41:
       mov       [r8],sil
       add       rcx,2
       inc       r8
       dec       r9d
       cmp       rcx,rax
       ja        near ptr M02_L66
       mov       esi,[rcx]
       jmp       short M02_L40
M02_L42:
       cmp       r9d,2
       jl        near ptr M02_L75
       jmp       short M02_L46
M02_L43:
       cmp       r9d,4
       jl        short M02_L44
       mov       ebx,esi
       shr       ebx,6
       and       ebx,1F001F
       shl       esi,8
       and       esi,3F003F00
       add       ebx,esi
       add       ebx,80C080C0
       mov       [r8],ebx
       add       rcx,4
       add       r8,4
       add       r9d,0FFFFFFFC
       cmp       rcx,rax
       ja        near ptr M02_L66
       mov       esi,[rcx]
       lea       ebx,[rsi-80]
       movzx     ebx,bx
       cmp       ebx,780
       jl        short M02_L45
       mov       ebx,esi
       jmp       near ptr M02_L56
M02_L44:
       mov       ebx,esi
       jmp       near ptr M02_L68
M02_L45:
       lea       ebx,[rsi-800000]
       cmp       ebx,77FFFFF
       jbe       short M02_L43
       jmp       short M02_L42
M02_L46:
       lea       ebx,[rsi*4]
       and       ebx,1F00
       mov       edi,esi
       and       edi,3F
       lea       ebx,[rbx+rdi+0C080]
       movbe     [r8],bx
       cmp       esi,800000
       jb        short M02_L47
       add       rcx,2
       add       r8,2
       add       r9d,0FFFFFFFE
       cmp       rcx,rax
       ja        near ptr M02_L66
       jmp       short M02_L48
M02_L47:
       cmp       r9d,3
       jl        near ptr M02_L65
       jmp       near ptr M02_L60
M02_L48:
       mov       esi,[rcx]
       jmp       near ptr M02_L57
M02_L49:
       test      esi,0F8000000
       jne       short M02_L51
       jmp       short M02_L52
M02_L50:
       lea       ebx,[rsi+23FF2800]
       test      ebx,0FC00FC00
       je        near ptr M02_L62
       jmp       near ptr M02_L61
M02_L51:
       lea       ebx,[rsi+28000000]
       cmp       ebx,8000000
       jb        short M02_L52
       cmp       r9d,6
       jge       short M02_L53
M02_L52:
       cmp       r9d,3
       jl        near ptr M02_L75
       jmp       short M02_L54
M02_L53:
       lea       ebx,[rsi*4]
       and       ebx,3F00
       mov       edi,esi
       and       edi,3F
       shl       edi,10
       or        ebx,edi
       mov       edi,esi
       shr       edi,4
       and       edi,0F000000
       mov       ebp,esi
       shr       ebp,0C
       and       ebp,0F
       or        edi,ebp
       add       ebx,edi
       add       ebx,0E08080E0
       mov       [r8],ebx
       mov       ebx,esi
       shr       ebx,16
       and       ebx,3F
       shr       esi,8
       and       esi,3F00
       add       ebx,esi
       add       ebx,8080
       mov       [r8+4],bx
       add       rcx,4
       add       r8,6
       add       r9d,0FFFFFFFA
       cmp       rcx,rax
       ja        near ptr M02_L66
       mov       esi,[rcx]
       test      esi,0F800
       jne       near ptr M02_L57
       mov       ebx,esi
       jmp       short M02_L56
M02_L54:
       lea       ebx,[rsi*4]
       and       ebx,3F00
       movzx     edi,si
       shr       edi,0C
       add       ebx,edi
       add       ebx,80E0
       mov       [r8],bx
       mov       ebx,esi
       and       ebx,3F
       or        ebx,0FFFFFF80
       mov       [r8+2],bl
       add       rcx,2
       add       r8,3
       add       r9d,0FFFFFFFD
       cmp       esi,800000
       jb        short M02_L55
       cmp       rcx,rax
       ja        near ptr M02_L66
       jmp       short M02_L58
M02_L55:
       test      r9d,r9d
       je        near ptr M02_L75
       shr       esi,10
       mov       [r8],sil
       add       rcx,2
       inc       r8
       dec       r9d
       cmp       rcx,rax
       ja        near ptr M02_L66
       mov       esi,[rcx]
       test      esi,0F800
       jne       short M02_L57
       mov       ebx,esi
M02_L56:
       test      ebx,0FF80FF80
       je        near ptr M02_L32
       mov       esi,ebx
       jmp       near ptr M02_L39
M02_L57:
       lea       ebx,[rsi-0D800]
       test      ebx,0F800
       je        near ptr M02_L50
       jmp       near ptr M02_L49
M02_L58:
       mov       esi,[rcx]
       jmp       near ptr M02_L39
M02_L59:
       vmovq     xmm0,rbx
       vpackuswb xmm0,xmm0,xmm0
       vmovd     dword ptr [r8],xmm0
       add       rcx,8
       jmp       short M02_L63
M02_L60:
       shr       esi,10
       mov       [r8+2],sil
       add       rcx,4
       add       r8,3
       add       r9d,0FFFFFFFD
       jmp       short M02_L64
M02_L61:
       mov       eax,3
       jmp       near ptr M02_L76
M02_L62:
       cmp       r9d,4
       jl        near ptr M02_L75
       add       esi,40
       mov       ebx,esi
       and       ebx,3
       shl       ebx,14
       or        ebx,808080F0
       mov       edi,esi
       and       edi,3F0700
       bswap     edi
       rol       edi,10
       or        ebx,edi
       mov       edi,esi
       shr       edi,6
       and       edi,0F0000
       or        ebx,edi
       and       esi,0FC
       shl       esi,6
       or        ebx,esi
       mov       [r8],ebx
       add       rcx,4
M02_L63:
       add       r8,4
       add       r9d,0FFFFFFFC
M02_L64:
       cmp       rcx,rax
       jbe       near ptr M02_L31
       jmp       short M02_L66
M02_L65:
       add       rcx,2
       add       r8,2
       jmp       near ptr M02_L75
M02_L66:
       sub       rax,rcx
       mov       rdx,rax
       shr       rdx,3F
       add       rdx,rax
       sar       rdx,1
       add       edx,2
M02_L67:
       test      edx,edx
       je        near ptr M02_L74
       movzx     ebx,word ptr [rcx]
       jmp       short M02_L69
M02_L68:
       movzx     ebx,bx
M02_L69:
       cmp       ebx,7F
       ja        short M02_L70
       test      r9d,r9d
       je        near ptr M02_L75
       mov       [r8],bl
       add       rcx,2
       inc       r8
       jmp       near ptr M02_L73
M02_L70:
       cmp       ebx,800
       jae       short M02_L71
       cmp       r9d,2
       jl        near ptr M02_L75
       mov       r9d,ebx
       and       r9d,3F
       or        r9d,0FFFFFF80
       mov       [r8+1],r9b
       shr       ebx,6
       or        ebx,0FFFFFFC0
       mov       [r8],bl
       add       rcx,2
       add       r8,2
       jmp       short M02_L73
M02_L71:
       lea       eax,[rbx-0D800]
       cmp       eax,7FF
       jbe       short M02_L72
       cmp       r9d,3
       jl        short M02_L75
       mov       eax,ebx
       and       eax,3F
       or        eax,0FFFFFF80
       mov       [r8+2],al
       mov       eax,ebx
       shr       eax,6
       and       eax,3F
       or        eax,0FFFFFF80
       mov       [r8+1],al
       mov       eax,ebx
       shr       eax,0C
       or        eax,0FFFFFFE0
       mov       [r8],al
       add       rcx,2
       add       r8,3
       jmp       short M02_L73
M02_L72:
       cmp       ebx,0DBFF
       ja        near ptr M02_L61
       mov       eax,2
       jmp       short M02_L76
M02_L73:
       cmp       edx,1
       jg        short M02_L75
M02_L74:
       xor       eax,eax
       jmp       short M02_L76
M02_L75:
       mov       eax,1
M02_L76:
       mov       [r10],rcx
       mov       [r11],r8
       vzeroupper
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 2318
```
```assembly
; SharpFFI.Benchmarks.MarshallersBenchmarks.ConsumeUtf8(Byte*)
;     private static byte ConsumeUtf8(byte* ptr) => *ptr;
;                                                   ^^^^
       movzx     eax,byte ptr [rcx]
       ret
; Total bytes of code 4
```
```assembly
; System.Runtime.InteropServices.NativeMemory.Alloc(UIntPtr)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,88
       lea       rbp,[rsp+0C0]
       mov       [rbp-98],rcx
       lea       rcx,[rbp-90]
       call      qword ptr [7FFFB5489030]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rcx,[rbp-98]
       call      qword ptr [rax]
       mov       rbx,rax
       lea       rcx,[rbp-90]
       call      qword ptr [7FFFB5489038]; CORINFO_HELP_JIT_PINVOKE_END
       mov       rax,rbx
       test      rax,rax
       je        short M04_L00
       add       rsp,88
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M04_L00:
       call      qword ptr [7FFFB549F488]
       int       3
; Total bytes of code 114
```
```assembly
; System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rbx,rdx
       call      qword ptr [7FFFB548EC68]
       mov       rsi,rax
       mov       rcx,rax
       call      qword ptr [7FFFB5489058]; Precode of System.RuntimeTypeHandle.GetRuntimeTypeFromHandle(IntPtr)
       mov       rdx,rax
       mov       rcx,rbx
       mov       r8d,1
       call      qword ptr [7FFFB549A5E8]
       mov       r8,rax
       test      r8,r8
       je        short M05_L00
       mov       rcx,rsi
       cmp       [r8],rcx
       je        short M05_L00
       mov       rdx,rax
       call      qword ptr [7FFFB5489090]; Precode of System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       mov       r8,rax
M05_L00:
       mov       rax,r8
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 88
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.MarshallersBenchmarks.BclUtf8StringMarshaller_In_256_HeapFallback()
;         Span<byte> buffer = stackalloc byte[BclUtf8StringMarshaller.ManagedToUnmanagedIn.BufferSize];
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         BclUtf8StringMarshaller.ManagedToUnmanagedIn marshaller = new();
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             marshaller.FromManaged(_str256, buffer);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             return ConsumeUtf8(marshaller.ToUnmanaged());
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;     }
;     ^
;             marshaller.Free();
;             ^^^^^^^^^^^^^^^^^^
;         }
;         ^
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0D8
       vzeroupper
       lea       rbp,[rsp+40]
       xor       eax,eax
       mov       [rbp+58],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp+60],ymm4
       vmovdqa32 [rbp+80],xmm4
       mov       [rbp+90],rax
       mov       rax,12AE4CA78A0
       mov       [rbp],rax
       mov       rbx,rcx
       lea       rcx,[rbp+20]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rsi,rax
       mov       r8,rsp
       mov       [rbp+38],r8
       mov       r8,rbp
       mov       [rbp+48],r8
       test      [rsp],esp
       sub       rsp,100
       lea       r8,[rsp+40]
       vxorps    ymm1,ymm1,ymm1
       vmovdqu32 [r8],zmm1
       vmovdqu32 [r8+40],zmm1
       vmovdqu32 [r8+80],zmm1
       vmovdqu32 [r8+0C0],zmm1
       mov       rdi,r8
       xor       r8d,r8d
       mov       [rbp+18],r8
       mov       byte ptr [rbp+14],0
       mov       rbx,[rbx+18]
       mov       [rbp+8],rbx
       mov       r14d,100
       test      rbx,rbx
       je        near ptr M00_L06
       mov       r15d,[rbx+8]
       mov       r8d,r15d
       lea       r8,[r8+r8*2]
       cmp       r8,100
       jl        near ptr M00_L03
       mov       r8,1EC0D400108
       mov       r13,[r8]
       lea       r8,[rbx+0C]
       mov       [rbp+90],r8
       mov       r12,[rbp+90]
       mov       eax,r15d
       mov       [rbp+8C],eax
       lea       r8,[rbp+80]
       lea       r9,[rbp+78]
       mov       rcx,r12
       mov       edx,eax
       call      qword ptr [7FFF58677AE0]; System.Text.Unicode.Utf16Utility.GetPointerToFirstInvalidChar(Char*, Int32, Int64 ByRef, Int32 ByRef)
       sub       rax,r12
       mov       r9,rax
       shr       r9,3F
       add       r9,rax
       sar       r9,1
       movsxd    rax,r9d
       add       rax,[rbp+80]
       cmp       rax,7FFFFFFF
       ja        near ptr M00_L08
       mov       [rbp+88],eax
       mov       r8d,[rbp+8C]
       cmp       r9d,r8d
       jne       near ptr M00_L07
M00_L00:
       xor       ecx,ecx
       mov       [rbp+90],rcx
       mov       eax,[rbp+88]
       mov       r13d,eax
       add       r13d,1
       jo        near ptr M00_L12
       cmp       r13d,100
       jle       near ptr M00_L10
       mov       ecx,r13d
       mov       rax,7FFF588B82A8
       mov       [rbp+30],rax
       lea       rax,[M00_L01]
       mov       [rbp+40],rax
       lea       rax,[rbp+20]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FF890ECADA0
       call      rax
M00_L01:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFFB85D3A90],0
       je        short M00_L02
       call      qword ptr [7FFFB85C2648]; CORINFO_HELP_STOP_FOR_GC
M00_L02:
       mov       rcx,[rbp+28]
       mov       [rsi+8],rcx
       mov       rdi,rax
       test      rdi,rdi
       je        near ptr M00_L09
       mov       r14d,r13d
       mov       byte ptr [rbp+14],1
       mov       rbx,[rbp+8]
M00_L03:
       mov       rcx,rdi
       mov       [rbp+18],rcx
       mov       rcx,1EC0D400108
       mov       rsi,[rcx]
       add       rbx,0C
       mov       [rbp+70],rbx
       mov       [rbp+68],rdi
       mov       r13,rdi
       lea       rcx,[rbp+60]
       mov       [rsp+20],rcx
       lea       rcx,[rbp+58]
       mov       [rsp+28],rcx
       mov       rcx,rbx
       mov       edx,r15d
       mov       r8,r13
       mov       r9d,r14d
       call      qword ptr [7FFF58677C00]; System.Text.Unicode.Utf8Utility.TranscodeToUtf8(Char*, Int32, Byte*, Int32, Char* ByRef, Byte* ByRef)
       mov       rcx,[rbp+60]
       sub       rcx,rbx
       mov       rdx,rcx
       shr       rdx,3F
       add       rcx,rdx
       sar       rcx,1
       mov       eax,[rbp+58]
       sub       eax,r13d
       cmp       ecx,r15d
       jne       short M00_L13
M00_L04:
       xor       ecx,ecx
       mov       [rbp+70],rcx
       mov       [rbp+68],rcx
       cmp       eax,r14d
       jae       short M00_L11
       mov       ecx,eax
       mov       byte ptr [rdi+rcx],0
M00_L05:
       mov       rcx,[rbp+18]
       call      qword ptr [7FFF58A74480]; SharpFFI.Benchmarks.MarshallersBenchmarks.ConsumeUtf8(Byte*)
       mov       ebx,eax
       jmp       short M00_L14
M00_L06:
       xor       ecx,ecx
       mov       [rbp+18],rcx
       jmp       short M00_L05
M00_L07:
       mov       rcx,r13
       mov       rdx,r12
       call      qword ptr [7FFF58A761D8]
       add       eax,[rbp+88]
       mov       r13d,eax
       test      r13d,r13d
       mov       [rbp+88],r13d
       jge       near ptr M00_L00
M00_L08:
       call      qword ptr [7FFF58A761F0]
       int       3
M00_L09:
       call      qword ptr [7FFF58A76A48]
       int       3
M00_L10:
       mov       rbx,[rbp+8]
       jmp       near ptr M00_L03
M00_L11:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L13:
       mov       [rsp+20],r14d
       mov       [rsp+28],ecx
       mov       [rsp+30],eax
       mov       dword ptr [rsp+38],1
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r8d,r15d
       mov       r9,r13
       call      qword ptr [7FFF58A76958]
       jmp       near ptr M00_L04
M00_L14:
       cmp       byte ptr [rbp+14],0
       je        short M00_L15
       cmp       qword ptr [rbp+18],0
       je        short M00_L15
       mov       rcx,[rbp+18]
       call      00007FFF586680C0
M00_L15:
       movzx     eax,bl
       mov       r8,12AE4CA78A0
       cmp       [rbp],r8
       je        short M00_L16
       call      CORINFO_HELP_FAIL_FAST
M00_L16:
       nop
       lea       rsp,[rbp+98]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
       sub       rsp,48
       vzeroupper
       cmp       byte ptr [rbp+14],0
       je        short M00_L17
       cmp       qword ptr [rbp+18],0
       je        short M00_L17
       mov       rcx,[rbp+18]
       call      00007FFF586680C0
M00_L17:
       nop
       add       rsp,48
       ret
; Total bytes of code 834
```
```assembly
; System.Text.Unicode.Utf16Utility.GetPointerToFirstInvalidChar(Char*, Int32, Int64 ByRef, Int32 ByRef)
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       mov       rax,rcx
       mov       r10d,edx
       mov       r11,rax
       cmp       r10,40
       jb        short M01_L02
       vbroadcastss zmm0,dword ptr [7FFF586EC480]
       vptestmd  k1,zmm0,[rax]
       kortestw  k1,k1
       jne       short M01_L03
       lea       rbx,[r11+r10*2-40]
       add       r11,40
       mov       rax,r11
       and       rax,0FFFFFFFFFFFFFFC0
       vptestmd  k1,zmm0,[rax]
       kortestw  k1,k1
       jne       short M01_L01
M01_L00:
       add       rax,40
       cmp       rax,rbx
       ja        short M01_L01
       vptestmd  k1,zmm0,[rax]
       kortestw  k1,k1
       je        short M01_L00
M01_L01:
       mov       r11,rax
       sub       r11,rcx
       shr       r11,1
       sub       r10,r11
       jmp       short M01_L03
M01_L02:
       cmp       r10,20
       jae       near ptr M01_L12
       cmp       r10,10
       jae       near ptr M01_L10
M01_L03:
       cmp       r10,4
       jb        short M01_L05
M01_L04:
       mov       r11d,[rax]
       mov       ebx,[rax+4]
       mov       esi,r11d
       or        esi,ebx
       test      esi,0FF80FF80
       jne       near ptr M01_L14
       add       rax,8
       add       r10,0FFFFFFFFFFFFFFFC
       cmp       r10,4
       jae       short M01_L04
M01_L05:
       test      r10b,2
       je        short M01_L06
       mov       r11d,[rax]
       test      r11d,0FF80FF80
       jne       near ptr M01_L15
       add       rax,4
M01_L06:
       test      r10b,1
       je        short M01_L08
       cmp       word ptr [rax],7F
       ja        short M01_L08
M01_L07:
       add       rax,2
M01_L08:
       sub       rax,rcx
       shr       rax,1
       mov       r10d,eax
       lea       rcx,[rcx+r10*2]
       sub       edx,eax
       jne       near ptr M01_L17
       xor       edx,edx
       mov       [r8],rdx
       mov       [r9],edx
M01_L09:
       mov       rax,rcx
       vzeroupper
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M01_L10:
       vbroadcastss xmm0,dword ptr [7FFF586EC480]
       vptest    xmm0,xmmword ptr [rax]
       jne       near ptr M01_L03
       lea       rbx,[r11+r10*2-10]
       lea       rax,[r11+10]
       and       rax,0FFFFFFFFFFFFFFF0
       vpand     xmm1,xmm0,[rax]
       vptest    xmm1,xmm1
       jne       near ptr M01_L01
M01_L11:
       add       rax,10
       cmp       rax,rbx
       ja        near ptr M01_L01
       vpand     xmm1,xmm0,[rax]
       vptest    xmm1,xmm1
       jne       near ptr M01_L01
       jmp       short M01_L11
M01_L12:
       vbroadcastss ymm0,dword ptr [7FFF586EC480]
       vptest    ymm0,ymmword ptr [rax]
       jne       near ptr M01_L03
       lea       rbx,[r11+r10*2-20]
       lea       rax,[r11+20]
       and       rax,0FFFFFFFFFFFFFFE0
       vpand     ymm1,ymm0,[rax]
       vptest    ymm1,ymm1
       jne       near ptr M01_L01
M01_L13:
       add       rax,20
       cmp       rax,rbx
       ja        near ptr M01_L01
       vpand     ymm1,ymm0,[rax]
       vptest    ymm1,ymm1
       jne       near ptr M01_L01
       jmp       short M01_L13
M01_L14:
       test      r11d,0FF80FF80
       je        short M01_L16
M01_L15:
       test      r11d,0FF80
       jne       near ptr M01_L08
       jmp       near ptr M01_L07
M01_L16:
       mov       r11d,ebx
       add       rax,4
       jmp       short M01_L15
M01_L17:
       xor       eax,eax
       xor       r10d,r10d
       mov       r11d,edx
       lea       r11,[rcx+r11*2]
       cmp       edx,8
       jl        near ptr M01_L22
       vbroadcastss xmm0,dword ptr [7FFF586EC484]
       lea       rdx,[r11-10]
M01_L18:
       vmovups   xmm1,[rcx]
       add       rcx,10
       vpaddusw  xmm2,xmm1,xmm0
       vpminuw   xmm3,xmm1,[7FFF586EC490]
       vpor      xmm2,xmm2,xmm3
       vpmovmskb ebx,xmm2
       popcnt    ebx,ebx
       vpaddw    xmm2,xmm1,[7FFF586EC4A0]
       vpcmpgtw  xmm2,xmm0,xmm2
       vpmovmskb esi,xmm2
M01_L19:
       cmp       esi,0FFFF
       je        short M01_L21
       not       esi
       vpsrlw    xmm2,xmm1,3
       vpmovmskb edi,xmm2
       mov       ebp,edi
       and       ebp,esi
       xor       edi,5555
       and       esi,edi
       shl       esi,2
       movzx     edi,si
       cmp       edi,ebp
       jne       near ptr M01_L24
       cmp       esi,0FFFF
       jbe       short M01_L20
       movzx     esi,si
       add       rbx,0FFFFFFFFFFFFFFFE
       add       rcx,0FFFFFFFFFFFFFFFE
M01_L20:
       popcnt    esi,esi
       sub       r10d,esi
       sub       rax,rsi
       sub       rax,rsi
       mov       esi,0FFFF
       jmp       short M01_L19
M01_L21:
       add       rax,rbx
       cmp       rcx,rdx
       jbe       near ptr M01_L18
M01_L22:
       cmp       rcx,r11
       jae       short M01_L25
       movzx     edx,word ptr [rcx]
       cmp       edx,7F
       jbe       short M01_L23
       lea       ebx,[rdx+1F800]
       shr       ebx,10
       add       rax,rbx
       add       edx,0FFFF2800
       cmp       edx,7FF
       ja        short M01_L23
       add       rax,0FFFFFFFFFFFFFFFE
       mov       rdx,r11
       sub       rdx,rcx
       cmp       rdx,4
       jb        short M01_L25
       mov       edx,[rcx]
       add       edx,23FF2800
       test      edx,0FC00FC00
       jne       short M01_L25
       dec       r10d
       add       rax,2
       add       rcx,2
M01_L23:
       add       rcx,2
       jmp       short M01_L22
M01_L24:
       add       rcx,0FFFFFFFFFFFFFFF0
       jmp       short M01_L22
M01_L25:
       mov       [r8],rax
       mov       [r9],r10d
       jmp       near ptr M01_L09
; Total bytes of code 725
```
```assembly
; System.Text.Unicode.Utf8Utility.TranscodeToUtf8(Char*, Int32, Byte*, Int32, Char* ByRef, Byte* ByRef)
       push      rdi
       push      rsi
       push      rbx
       cmp       edx,r9d
       mov       eax,r9d
       cmovle    eax,edx
       xor       r10d,r10d
       cmp       rax,20
       jb        near ptr M02_L04
       mov       r11,[rcx]
       mov       rbx,0FF80FF80FF80FF80
       test      rbx,r11
       mov       rbx,r11
       jne       near ptr M02_L26
       cmp       rax,80
       jb        near ptr M02_L10
       mov       r10,rcx
       vmovups   zmm0,[r10]
       vbroadcastss zmm1,dword ptr [7FFF586ED240]
       vptestmd  k1,zmm0,zmm1
       kortestw  k1,k1
       jne       near ptr M02_L06
       mov       r11,r8
       vpackuswb zmm0,zmm0,zmm0
       vmovups   zmm2,[7FFF586ED280]
       vpermq    zmm0,zmm2,zmm0
       vmovups   [r11],ymm0
       mov       ebx,20
       test      r8b,20
       jne       short M02_L00
       vmovups   zmm0,[r10+40]
       vptestmd  k1,zmm0,zmm1
       kortestw  k1,k1
       jne       near ptr M02_L03
       vpackuswb zmm0,zmm0,zmm0
       vpermq    zmm0,zmm2,zmm0
       vmovups   [r11+20],ymm0
M02_L00:
       mov       rbx,r8
       and       rbx,3F
       neg       rbx
       add       rbx,40
       lea       rsi,[rax-40]
       vmovups   zmm0,[r10+rbx*2]
       vmovups   zmm3,[r10+rbx*2+40]
       vmovaps   zmm4,zmm0
       vpternlogd zmm4,zmm1,zmm3,0C8
       vptestmw  k1,zmm4,zmm4
       kortestd  k1,k1
       jne       short M02_L02
M02_L01:
       vpackuswb zmm0,zmm0,zmm3
       vpermq    zmm3,zmm2,zmm0
       vmovups   [r11+rbx],zmm3
       add       rbx,40
       cmp       rbx,rsi
       ja        short M02_L03
       vmovups   zmm0,[r10+rbx*2]
       vmovups   zmm3,[r10+rbx*2+40]
       vmovaps   zmm4,zmm0
       vpternlogd zmm4,zmm1,zmm3,0C8
       vptestmw  k1,zmm4,zmm4
       kortestd  k1,k1
       je        short M02_L01
M02_L02:
       vptestmd  k1,zmm0,zmm1
       kortestw  k1,k1
       jne       short M02_L03
       vpackuswb zmm0,zmm0,zmm0
       vpermq    zmm0,zmm2,zmm0
       vmovups   [r11+rbx],ymm0
       add       rbx,20
M02_L03:
       mov       r10,rbx
M02_L04:
       sub       rax,r10
       cmp       rax,4
       jb        short M02_L07
       lea       r11,[r10+rax-4]
       mov       rbx,[rcx+r10*2]
       mov       rsi,0FF80FF80FF80FF80
       test      rsi,rbx
       jne       near ptr M02_L26
M02_L05:
       vmovq     xmm0,rbx
       vpackuswb xmm0,xmm0,xmm0
       vmovd     dword ptr [r8+r10],xmm0
       add       r10,4
       cmp       r10,r11
       ja        short M02_L07
       mov       rbx,[rcx+r10*2]
       mov       rsi,0FF80FF80FF80FF80
       test      rsi,rbx
       jne       near ptr M02_L26
       jmp       short M02_L05
M02_L06:
       xor       r10d,r10d
       jmp       short M02_L04
M02_L07:
       test      al,2
       jne       near ptr M02_L24
M02_L08:
       test      al,1
       jne       near ptr M02_L25
M02_L09:
       lea       rcx,[rcx+r10*2]
       add       r8,r10
       cmp       r10d,edx
       jne       near ptr M02_L30
       mov       r11,[rsp+40]
       mov       [r11],rcx
       mov       rax,[rsp+48]
       mov       [rax],r8
       xor       eax,eax
       vzeroupper
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M02_L10:
       cmp       rax,40
       jb        near ptr M02_L17
       mov       r10,rcx
       vmovups   ymm0,[r10]
       vptest    ymm0,ymmword ptr [7FFF586ED2C0]
       je        short M02_L11
       xor       r10d,r10d
       jmp       near ptr M02_L16
M02_L11:
       mov       r11,r8
       vpackuswb ymm0,ymm0,ymm0
       vpermq    ymm0,ymm0,0D8
       vmovups   [r11],xmm0
       mov       ebx,10
       test      r8b,10
       jne       short M02_L12
       vmovups   ymm0,[r10+20]
       vptest    ymm0,ymmword ptr [7FFF586ED2C0]
       jne       short M02_L14
       vpackuswb ymm0,ymm0,ymm0
       vpermq    ymm0,ymm0,0D8
       vmovups   [r11+10],xmm0
M02_L12:
       mov       rbx,r8
       and       rbx,1F
       neg       rbx
       add       rbx,20
       lea       rsi,[rax-20]
M02_L13:
       vmovups   ymm0,[r10+rbx*2]
       vmovups   ymm1,[r10+rbx*2+20]
       vmovaps   ymm2,ymm0
       vpternlogd ymm2,ymm1,dword bcst [7FFF586ED240],0A8
       vptest    ymm2,ymm2
       jne       short M02_L15
       vpackuswb ymm0,ymm0,ymm1
       vpermq    ymm0,ymm0,0D8
       vmovups   [r11+rbx],ymm0
       add       rbx,20
       cmp       rbx,rsi
       jbe       short M02_L13
M02_L14:
       mov       r10,rbx
       jmp       short M02_L16
M02_L15:
       vptest    ymm0,ymmword ptr [7FFF586ED2C0]
       jne       short M02_L14
       vpackuswb ymm0,ymm0,ymm0
       vpermq    ymm0,ymm0,0D8
       vmovups   [r11+rbx],xmm0
       add       rbx,10
       jmp       short M02_L14
M02_L16:
       jmp       near ptr M02_L04
M02_L17:
       mov       r10,rcx
       vmovups   xmm0,[r10]
       vptest    xmm0,xmmword ptr [7FFF586ED2C0]
       je        short M02_L18
       xor       r10d,r10d
       jmp       near ptr M02_L23
M02_L18:
       mov       r11,r8
       vpackuswb xmm0,xmm0,xmm0
       vmovsd    qword ptr [r11],xmm0
       mov       ebx,8
       test      r8b,8
       jne       short M02_L19
       vmovups   xmm0,[r10+10]
       vptest    xmm0,xmmword ptr [7FFF586ED2C0]
       jne       short M02_L21
       vpackuswb xmm0,xmm0,xmm0
       vmovsd    qword ptr [r11+8],xmm0
M02_L19:
       mov       rbx,r8
       and       rbx,0F
       neg       rbx
       add       rbx,10
       lea       rsi,[rax-10]
M02_L20:
       vmovups   xmm0,[r10+rbx*2]
       vmovups   xmm1,[r10+rbx*2+10]
       vmovaps   xmm2,xmm0
       vpternlogd xmm2,xmm1,dword bcst [7FFF586ED240],0A8
       vptest    xmm2,xmm2
       jne       short M02_L22
       vpackuswb xmm0,xmm0,xmm1
       vmovups   [r11+rbx],xmm0
       add       rbx,10
       cmp       rbx,rsi
       jbe       short M02_L20
M02_L21:
       mov       r10,rbx
       jmp       short M02_L23
M02_L22:
       vptest    xmm0,xmmword ptr [7FFF586ED2C0]
       jne       short M02_L21
       vpackuswb xmm0,xmm0,xmm0
       vmovsd    qword ptr [r11+rbx],xmm0
       add       rbx,8
       jmp       short M02_L21
M02_L23:
       jmp       near ptr M02_L04
M02_L24:
       mov       r11d,[rcx+r10*2]
       test      r11d,0FF80FF80
       jne       short M02_L27
       lea       rbx,[r8+r10]
       mov       [rbx],r11b
       shr       r11d,10
       mov       [rbx+1],r11b
       add       r10,2
       jmp       near ptr M02_L08
M02_L25:
       movzx     r11d,word ptr [rcx+r10*2]
       cmp       r11d,7F
       ja        near ptr M02_L09
       jmp       short M02_L28
M02_L26:
       mov       eax,ebx
       test      eax,0FF80FF80
       jne       short M02_L29
       lea       r11,[r8+r10]
       mov       [r11],al
       shr       eax,10
       mov       [r11+1],al
       shr       rbx,20
       mov       eax,ebx
       add       r10,2
       mov       r11d,eax
M02_L27:
       test      r11d,0FF80
       jne       near ptr M02_L09
M02_L28:
       mov       [r8+r10],r11b
       inc       r10
       jmp       near ptr M02_L09
M02_L29:
       mov       r11d,eax
       jmp       short M02_L27
M02_L30:
       sub       edx,r10d
       sub       r9d,r10d
       cmp       edx,2
       jl        near ptr M02_L67
       mov       eax,edx
       lea       rax,[rcx+rax*2-4]
M02_L31:
       mov       r10d,[rcx]
       jmp       near ptr M02_L56
M02_L32:
       cmp       r9d,2
       jl        near ptr M02_L68
       mov       ebx,r10d
       shr       ebx,8
       or        ebx,r10d
       mov       [r8],bx
       add       rcx,4
       add       r8,2
       add       r9d,0FFFFFFFE
       mov       r10,rax
       sub       r10,rcx
       mov       rbx,r10
       shr       rbx,3F
       add       r10,rbx
       sar       r10,1
       add       r10d,2
       movsxd    rbx,r9d
       cmp       r10,rbx
       jle       short M02_L33
       jmp       short M02_L34
M02_L33:
       mov       rbx,r10
M02_L34:
       mov       r10d,ebx
       shr       r10d,3
       xor       esi,esi
       jmp       short M02_L36
M02_L35:
       vmovups   xmm0,[rcx]
       vptest    xmm0,xmmword ptr [7FFF586ED2C0]
       jne       short M02_L37
       vpackuswb xmm0,xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       add       rcx,10
       add       r8,8
       inc       esi
M02_L36:
       cmp       esi,r10d
       jb        short M02_L35
       lea       r10d,[rsi*8]
       sub       r9d,r10d
       test      bl,4
       je        near ptr M02_L64
       mov       r10,[rcx]
       mov       rbx,0FF80FF80FF80FF80
       test      rbx,r10
       jne       short M02_L38
       jmp       near ptr M02_L59
M02_L37:
       lea       r10d,[rsi*8]
       sub       r9d,r10d
       vmovq     r10,xmm0
       mov       rsi,0FF80FF80FF80FF80
       test      rsi,r10
       jne       short M02_L38
       vpackuswb xmm1,xmm0,xmm0
       vmovd     dword ptr [r8],xmm1
       add       rcx,8
       add       r8,4
       add       r9d,0FFFFFFFC
       vpextrq   r10,xmm0,1
M02_L38:
       mov       ebx,r10d
       test      ebx,0FF80FF80
       jne       short M02_L39
       mov       esi,ebx
       shr       esi,8
       or        esi,ebx
       mov       [r8],si
       add       rcx,4
       add       r8,2
       add       r9d,0FFFFFFFE
       shr       r10,20
       mov       ebx,r10d
M02_L39:
       test      ebx,0FF80
       jne       short M02_L40
       test      r9d,r9d
       je        near ptr M02_L75
       jmp       short M02_L41
M02_L40:
       test      ebx,0F800
       jne       near ptr M02_L57
       jmp       near ptr M02_L45
M02_L41:
       mov       [r8],bl
       add       rcx,2
       inc       r8
       dec       r9d
       cmp       rcx,rax
       ja        near ptr M02_L66
       mov       ebx,[rcx]
       jmp       short M02_L40
M02_L42:
       cmp       r9d,2
       jl        near ptr M02_L75
       jmp       short M02_L46
M02_L43:
       cmp       r9d,4
       jl        short M02_L44
       mov       r10d,ebx
       shr       r10d,6
       and       r10d,1F001F
       shl       ebx,8
       and       ebx,3F003F00
       add       r10d,ebx
       add       r10d,80C080C0
       mov       [r8],r10d
       add       rcx,4
       add       r8,4
       add       r9d,0FFFFFFFC
       cmp       rcx,rax
       ja        near ptr M02_L66
       mov       ebx,[rcx]
       lea       r10d,[rbx-80]
       movzx     r10d,r10w
       cmp       r10d,780
       jl        short M02_L45
       mov       r10d,ebx
       jmp       near ptr M02_L56
M02_L44:
       mov       r10d,ebx
       jmp       near ptr M02_L68
M02_L45:
       lea       r10d,[rbx-800000]
       cmp       r10d,77FFFFF
       jbe       short M02_L43
       jmp       short M02_L42
M02_L46:
       lea       r10d,[rbx*4]
       and       r10d,1F00
       mov       esi,ebx
       and       esi,3F
       lea       r10d,[r10+rsi+0C080]
       movbe     [r8],r10w
       cmp       ebx,800000
       jb        short M02_L47
       add       rcx,2
       add       r8,2
       add       r9d,0FFFFFFFE
       cmp       rcx,rax
       ja        near ptr M02_L66
       jmp       short M02_L48
M02_L47:
       cmp       r9d,3
       jl        near ptr M02_L65
       jmp       near ptr M02_L60
M02_L48:
       mov       ebx,[rcx]
       jmp       near ptr M02_L57
M02_L49:
       test      ebx,0F8000000
       jne       short M02_L51
       jmp       short M02_L52
M02_L50:
       lea       r10d,[rbx+23FF2800]
       test      r10d,0FC00FC00
       je        near ptr M02_L62
       jmp       near ptr M02_L61
M02_L51:
       lea       r10d,[rbx+28000000]
       cmp       r10d,8000000
       jb        short M02_L52
       cmp       r9d,6
       jge       short M02_L53
M02_L52:
       cmp       r9d,3
       jl        near ptr M02_L75
       jmp       near ptr M02_L54
M02_L53:
       lea       r10d,[rbx*4]
       and       r10d,3F00
       mov       esi,ebx
       and       esi,3F
       shl       esi,10
       or        r10d,esi
       mov       esi,ebx
       shr       esi,4
       and       esi,0F000000
       mov       edi,ebx
       shr       edi,0C
       and       edi,0F
       or        esi,edi
       add       r10d,esi
       add       r10d,0E08080E0
       mov       [r8],r10d
       mov       r10d,ebx
       shr       r10d,16
       and       r10d,3F
       shr       ebx,8
       and       ebx,3F00
       add       r10d,ebx
       add       r10d,8080
       mov       [r8+4],r10w
       add       rcx,4
       add       r8,6
       add       r9d,0FFFFFFFA
       cmp       rcx,rax
       ja        near ptr M02_L66
       mov       ebx,[rcx]
       test      ebx,0F800
       jne       near ptr M02_L57
       mov       r10d,ebx
       jmp       near ptr M02_L56
M02_L54:
       lea       r10d,[rbx*4]
       and       r10d,3F00
       movzx     esi,bx
       shr       esi,0C
       add       r10d,esi
       add       r10d,80E0
       mov       [r8],r10w
       mov       r10d,ebx
       and       r10d,3F
       or        r10d,0FFFFFF80
       mov       [r8+2],r10b
       add       rcx,2
       add       r8,3
       add       r9d,0FFFFFFFD
       cmp       ebx,800000
       jb        short M02_L55
       cmp       rcx,rax
       ja        near ptr M02_L66
       jmp       short M02_L58
M02_L55:
       test      r9d,r9d
       je        near ptr M02_L75
       mov       r10d,ebx
       shr       r10d,10
       mov       [r8],r10b
       add       rcx,2
       inc       r8
       dec       r9d
       cmp       rcx,rax
       ja        near ptr M02_L66
       mov       ebx,[rcx]
       test      ebx,0F800
       jne       short M02_L57
       mov       r10d,ebx
M02_L56:
       test      r10d,0FF80FF80
       je        near ptr M02_L32
       mov       ebx,r10d
       jmp       near ptr M02_L39
M02_L57:
       lea       r10d,[rbx-0D800]
       test      r10d,0F800
       je        near ptr M02_L50
       jmp       near ptr M02_L49
M02_L58:
       mov       ebx,[rcx]
       jmp       near ptr M02_L39
M02_L59:
       vmovq     xmm0,r10
       vpackuswb xmm0,xmm0,xmm0
       vmovd     dword ptr [r8],xmm0
       add       rcx,8
       jmp       short M02_L63
M02_L60:
       mov       r10d,ebx
       shr       r10d,10
       mov       [r8+2],r10b
       add       rcx,4
       add       r8,3
       add       r9d,0FFFFFFFD
       jmp       short M02_L64
M02_L61:
       mov       eax,3
       jmp       near ptr M02_L76
M02_L62:
       cmp       r9d,4
       jl        near ptr M02_L75
       lea       r10d,[rbx+40]
       mov       ebx,r10d
       and       ebx,3
       shl       ebx,14
       or        ebx,808080F0
       mov       esi,r10d
       and       esi,3F0700
       bswap     esi
       rol       esi,10
       or        ebx,esi
       mov       esi,r10d
       shr       esi,6
       and       esi,0F0000
       or        ebx,esi
       and       r10d,0FC
       shl       r10d,6
       or        r10d,ebx
       mov       [r8],r10d
       add       rcx,4
M02_L63:
       add       r8,4
       add       r9d,0FFFFFFFC
M02_L64:
       cmp       rcx,rax
       jbe       near ptr M02_L31
       jmp       short M02_L66
M02_L65:
       add       rcx,2
       add       r8,2
       jmp       near ptr M02_L75
M02_L66:
       sub       rax,rcx
       mov       rdx,rax
       shr       rdx,3F
       add       rdx,rax
       sar       rdx,1
       add       edx,2
M02_L67:
       test      edx,edx
       je        near ptr M02_L74
       movzx     r10d,word ptr [rcx]
       jmp       short M02_L69
M02_L68:
       movzx     r10d,r10w
M02_L69:
       cmp       r10d,7F
       ja        short M02_L70
       test      r9d,r9d
       je        near ptr M02_L75
       mov       [r8],r10b
       add       rcx,2
       inc       r8
       jmp       near ptr M02_L73
M02_L70:
       cmp       r10d,800
       jae       short M02_L71
       cmp       r9d,2
       jl        near ptr M02_L75
       mov       r9d,r10d
       and       r9d,3F
       or        r9d,0FFFFFF80
       mov       [r8+1],r9b
       shr       r10d,6
       or        r10d,0FFFFFFC0
       mov       [r8],r10b
       add       rcx,2
       add       r8,2
       jmp       short M02_L73
M02_L71:
       lea       eax,[r10-0D800]
       cmp       eax,7FF
       jbe       short M02_L72
       cmp       r9d,3
       jl        short M02_L75
       mov       eax,r10d
       and       eax,3F
       or        eax,0FFFFFF80
       mov       [r8+2],al
       mov       eax,r10d
       shr       eax,6
       and       eax,3F
       or        eax,0FFFFFF80
       mov       [r8+1],al
       shr       r10d,0C
       or        r10d,0FFFFFFE0
       mov       [r8],r10b
       add       rcx,2
       add       r8,3
       jmp       short M02_L73
M02_L72:
       cmp       r10d,0DBFF
       ja        near ptr M02_L61
       mov       eax,2
       jmp       short M02_L76
M02_L73:
       cmp       edx,1
       jg        short M02_L75
M02_L74:
       xor       eax,eax
       jmp       short M02_L76
M02_L75:
       mov       eax,1
M02_L76:
       mov       r11,[rsp+40]
       mov       [r11],rcx
       mov       rcx,[rsp+48]
       mov       [rcx],r8
       vzeroupper
       pop       rbx
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 2399
```
```assembly
; SharpFFI.Benchmarks.MarshallersBenchmarks.ConsumeUtf8(Byte*)
;     private static byte ConsumeUtf8(byte* ptr) => *ptr;
;                                                   ^^^^
       movzx     eax,byte ptr [rcx]
       ret
; Total bytes of code 4
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.MarshallersBenchmarks.SharpUtf8String_NonPinnable_AllocFree_16()
;         byte* ptr = SharpUtf8StringMarshaller.ConvertToUnmanaged(_u8Str16);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             return ConsumeUtf8(ptr);
;             ^^^^^^^^^^^^^^^^^^^^^^^^
;     }
;     ^
;             SharpUtf8StringMarshaller.Free(ptr);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         }
;         ^
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,68
       vzeroupper
       lea       rbp,[rsp+0A0]
       mov       rbx,rcx
       lea       rcx,[rbp-78]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rsi,rax
       mov       rcx,rsp
       mov       [rbp-60],rcx
       mov       rcx,rbp
       mov       [rbp-50],rcx
       mov       rbx,[rbx+60]
       test      rbx,rbx
       je        near ptr M00_L03
       mov       edi,[rbx+8]
       cmp       edi,1
       jle       near ptr M00_L03
       add       rbx,10
       dec       edi
       mov       [rbp-80],rbx
M00_L00:
       lea       ecx,[rdi+1]
       movsxd    rcx,ecx
       mov       rax,7FFF588C82A8
       mov       [rbp-68],rax
       lea       rax,[M00_L01]
       mov       [rbp-58],rax
       lea       rax,[rbp-78]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FF890ECADA0
       call      rax
M00_L01:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFFB85D3A90],0
       je        short M00_L02
       call      qword ptr [7FFFB85C2648]; CORINFO_HELP_STOP_FOR_GC
M00_L02:
       mov       r8,[rbp-70]
       mov       [rsi+8],r8
       mov       rbx,rax
       test      rbx,rbx
       je        short M00_L04
       mov       rcx,rbx
       mov       r8d,edi
       mov       rdx,[rbp-80]
       call      qword ptr [7FFF58685818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,edi
       mov       byte ptr [rbx+rcx],0
       mov       [rbp-40],rbx
       mov       rcx,rbx
       call      qword ptr [7FFF58A84450]; SharpFFI.Benchmarks.MarshallersBenchmarks.ConsumeUtf8(Byte*)
       mov       esi,eax
       mov       rcx,rbx
       call      00007FFF586780C0
       movzx     eax,sil
       add       rsp,68
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L03:
       xor       ebx,ebx
       mov       [rbp-80],rbx
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L04:
       call      qword ptr [7FFF58A86448]
       int       3
       sub       rsp,28
       vzeroupper
       mov       rcx,[rbp-40]
       call      00007FFF586780C0
       nop
       add       rsp,28
       ret
; Total bytes of code 289
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M01_L09
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M01_L09
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       ja        short M01_L01
       test      r8b,18
       je        short M01_L03
       mov       r8,[rdx]
       mov       [rcx],r8
       mov       rdx,[rax-8]
       mov       [r10-8],rdx
M01_L00:
       vzeroupper
       ret
M01_L01:
       cmp       r8,40
       ja        short M01_L05
M01_L02:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       jbe       near ptr M01_L08
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       jbe       near ptr M01_L08
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       near ptr M01_L08
M01_L03:
       test      r8b,4
       je        short M01_L04
       mov       r8d,[rdx]
       mov       [rcx],r8d
       mov       ecx,[rax-4]
       mov       [r10-4],ecx
       jmp       short M01_L00
M01_L04:
       test      r8,r8
       je        short M01_L00
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M01_L00
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       short M01_L00
M01_L05:
       cmp       r8,800
       ja        short M01_L10
       cmp       r8,100
       jb        short M01_L06
       mov       r9,rcx
       and       r9,3F
       neg       r9
       add       r9,40
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rdx,r9
       add       rcx,r9
       sub       r8,r9
M01_L06:
       mov       r9,r8
       shr       r9,6
M01_L07:
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M01_L07
       and       r8,3F
       cmp       r8,10
       ja        near ptr M01_L02
M01_L08:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
       jmp       near ptr M01_L00
M01_L09:
       cmp       rcx,rdx
       jne       short M01_L10
       cmp       [rdx],dl
       jmp       near ptr M01_L00
M01_L10:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFF586866E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 316
```
```assembly
; SharpFFI.Benchmarks.MarshallersBenchmarks.ConsumeUtf8(Byte*)
;     private static byte ConsumeUtf8(byte* ptr) => *ptr;
;                                                   ^^^^
       movzx     eax,byte ptr [rcx]
       ret
; Total bytes of code 4
```
```assembly
; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0A8
       lea       rbp,[rsp+0E0]
       mov       [rbp-40],rcx
       mov       [rbp-48],rdx
       mov       [rbp-0A8],rcx
       mov       [rbp-0B0],rdx
       mov       [rbp-0B8],r8
       lea       rcx,[rbp-0A0]
       call      qword ptr [7FFFB5489030]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rcx,[rbp-0A8]
       mov       rdx,[rbp-0B0]
       mov       r8,[rbp-0B8]
       call      qword ptr [rax]
       lea       rcx,[rbp-0A0]
       call      qword ptr [7FFFB5489038]; CORINFO_HELP_JIT_PINVOKE_END
       xor       eax,eax
       mov       [rbp-48],rax
       mov       [rbp-40],rax
       add       rsp,0A8
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 142
```
```assembly
; System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rbx,rdx
       call      qword ptr [7FFFB548EC68]
       mov       rsi,rax
       mov       rcx,rax
       call      qword ptr [7FFFB5489058]; Precode of System.RuntimeTypeHandle.GetRuntimeTypeFromHandle(IntPtr)
       mov       rdx,rax
       mov       rcx,rbx
       mov       r8d,1
       call      qword ptr [7FFFB549A5E8]
       mov       r8,rax
       test      r8,r8
       je        short M04_L00
       mov       rcx,rsi
       cmp       [r8],rcx
       je        short M04_L00
       mov       rdx,rax
       call      qword ptr [7FFFB5489090]; Precode of System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       mov       r8,rax
M04_L00:
       mov       rax,r8
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 88
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.MarshallersBenchmarks.SharpUtf8String_NonPinnable_AllocFree_256()
;         byte* ptr = SharpUtf8StringMarshaller.ConvertToUnmanaged(_u8Str256);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             return ConsumeUtf8(ptr);
;             ^^^^^^^^^^^^^^^^^^^^^^^^
;     }
;     ^
;             SharpUtf8StringMarshaller.Free(ptr);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         }
;         ^
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,68
       vzeroupper
       lea       rbp,[rsp+0A0]
       mov       rbx,rcx
       lea       rcx,[rbp-78]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rsi,rax
       mov       rcx,rsp
       mov       [rbp-60],rcx
       mov       rcx,rbp
       mov       [rbp-50],rcx
       mov       rbx,[rbx+68]
       test      rbx,rbx
       je        near ptr M00_L03
       mov       edi,[rbx+8]
       cmp       edi,1
       jle       near ptr M00_L03
       add       rbx,10
       dec       edi
       mov       [rbp-80],rbx
M00_L00:
       lea       ecx,[rdi+1]
       movsxd    rcx,ecx
       mov       rax,7FFF588A82A8
       mov       [rbp-68],rax
       lea       rax,[M00_L01]
       mov       [rbp-58],rax
       lea       rax,[rbp-78]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FF890ECADA0
       call      rax
M00_L01:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFFB85D3A90],0
       je        short M00_L02
       call      qword ptr [7FFFB85C2648]; CORINFO_HELP_STOP_FOR_GC
M00_L02:
       mov       r8,[rbp-70]
       mov       [rsi+8],r8
       mov       rbx,rax
       test      rbx,rbx
       je        short M00_L04
       mov       rcx,rbx
       mov       r8d,edi
       mov       rdx,[rbp-80]
       call      qword ptr [7FFF58665818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,edi
       mov       byte ptr [rbx+rcx],0
       mov       [rbp-40],rbx
       mov       rcx,rbx
       call      qword ptr [7FFF58A64468]; SharpFFI.Benchmarks.MarshallersBenchmarks.ConsumeUtf8(Byte*)
       mov       esi,eax
       mov       rcx,rbx
       call      00007FFF586580C0
       movzx     eax,sil
       add       rsp,68
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L03:
       xor       ebx,ebx
       mov       [rbp-80],rbx
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L04:
       call      qword ptr [7FFF58A66448]
       int       3
       sub       rsp,28
       vzeroupper
       mov       rcx,[rbp-40]
       call      00007FFF586580C0
       nop
       add       rsp,28
       ret
; Total bytes of code 289
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M01_L09
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M01_L09
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       jbe       near ptr M01_L06
       cmp       r8,40
       jbe       short M01_L02
       cmp       r8,800
       ja        near ptr M01_L10
       cmp       r8,100
       jb        short M01_L00
       mov       r9,rcx
       and       r9,3F
       neg       r9
       add       r9,40
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rdx,r9
       add       rcx,r9
       sub       r8,r9
M01_L00:
       mov       r9,r8
       shr       r9,6
M01_L01:
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M01_L01
       and       r8,3F
       cmp       r8,10
       jbe       short M01_L03
M01_L02:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       jbe       short M01_L03
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       ja        short M01_L05
M01_L03:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
M01_L04:
       vzeroupper
       ret
M01_L05:
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       short M01_L03
M01_L06:
       test      r8b,18
       je        short M01_L07
       mov       rdx,[rdx]
       mov       [rcx],rdx
       mov       rcx,[rax-8]
       mov       [r10-8],rcx
       jmp       short M01_L04
M01_L07:
       test      r8b,4
       je        short M01_L08
       mov       edx,[rdx]
       mov       [rcx],edx
       mov       ecx,[rax-4]
       mov       [r10-4],ecx
       jmp       short M01_L04
M01_L08:
       test      r8,r8
       je        short M01_L04
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M01_L04
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       short M01_L04
M01_L09:
       cmp       rcx,rdx
       jne       short M01_L10
       cmp       [rdx],dl
       jmp       short M01_L04
M01_L10:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFF586666E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 301
```
```assembly
; SharpFFI.Benchmarks.MarshallersBenchmarks.ConsumeUtf8(Byte*)
;     private static byte ConsumeUtf8(byte* ptr) => *ptr;
;                                                   ^^^^
       movzx     eax,byte ptr [rcx]
       ret
; Total bytes of code 4
```
```assembly
; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0A8
       lea       rbp,[rsp+0E0]
       mov       [rbp-40],rcx
       mov       [rbp-48],rdx
       mov       [rbp-0A8],rcx
       mov       [rbp-0B0],rdx
       mov       [rbp-0B8],r8
       lea       rcx,[rbp-0A0]
       call      qword ptr [7FFFB5489030]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rcx,[rbp-0A8]
       mov       rdx,[rbp-0B0]
       mov       r8,[rbp-0B8]
       call      qword ptr [rax]
       lea       rcx,[rbp-0A0]
       call      qword ptr [7FFFB5489038]; CORINFO_HELP_JIT_PINVOKE_END
       xor       eax,eax
       mov       [rbp-48],rax
       mov       [rbp-40],rax
       add       rsp,0A8
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 142
```
```assembly
; System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rbx,rdx
       call      qword ptr [7FFFB548EC68]
       mov       rsi,rax
       mov       rcx,rax
       call      qword ptr [7FFFB5489058]; Precode of System.RuntimeTypeHandle.GetRuntimeTypeFromHandle(IntPtr)
       mov       rdx,rax
       mov       rcx,rbx
       mov       r8d,1
       call      qword ptr [7FFFB549A5E8]
       mov       r8,rax
       test      r8,r8
       je        short M04_L00
       mov       rcx,rsi
       cmp       [r8],rcx
       je        short M04_L00
       mov       rdx,rax
       call      qword ptr [7FFFB5489090]; Precode of System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       mov       r8,rax
M04_L00:
       mov       rax,r8
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 88
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.MarshallersBenchmarks.SharpUtf8String_ConvertToManaged_16()
;         => SharpUtf8StringMarshaller.ConvertToManaged(_nativeUtf8Ptr16);
;            ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rbx,[rcx+40]
       test      rbx,rbx
       je        near ptr M00_L06
       mov       rcx,rbx
       call      qword ptr [7FFF5884D188]; System.SpanHelpers.IndexOfNullByte(Byte*)
       mov       esi,eax
       test      esi,esi
       jl        short M00_L02
       test      esi,esi
       je        short M00_L06
       lea       ecx,[rsi+1]
       cmp       ecx,800
       jge       short M00_L03
       movsxd    rdx,ecx
       mov       rcx,offset MT_System.Byte[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rdi,rax
M00_L00:
       test      rdi,rdi
       je        short M00_L04
       lea       rcx,[rdi+10]
       mov       r8d,[rdi+8]
M00_L01:
       cmp       esi,r8d
       ja        short M00_L05
       mov       r8d,esi
       mov       rdx,rbx
       call      qword ptr [7FFF58675818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       cmp       esi,[rdi+8]
       jae       short M00_L07
       mov       eax,esi
       mov       byte ptr [rdi+rax+10],0
       mov       rax,rdi
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M00_L02:
       call      qword ptr [7FFF58847D50]
       int       3
M00_L03:
       xor       edx,edx
       call      qword ptr [7FFF58A76568]
       mov       rdi,rax
       jmp       short M00_L00
M00_L04:
       xor       ecx,ecx
       xor       r8d,r8d
       jmp       short M00_L01
M00_L05:
       call      qword ptr [7FFF58A76658]
       int       3
M00_L06:
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       jmp       qword ptr [7FFF589F6EC8]
M00_L07:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 177
```
```assembly
; System.SpanHelpers.IndexOfNullByte(Byte*)
       push      rbx
       sub       rsp,20
       xor       ebx,ebx
       mov       eax,ecx
       and       eax,0F
       neg       eax
       add       eax,10
       and       eax,0F
       cmp       rax,8
       jae       short M01_L05
M01_L00:
       cmp       rax,4
       jae       near ptr M01_L07
M01_L01:
       test      rax,rax
       jne       near ptr M01_L08
M01_L02:
       cmp       rbx,7FFFFFFF
       jae       near ptr M01_L19
       mov       eax,ecx
       lea       rdx,[rax+rbx]
       test      dl,1F
       je        short M01_L03
       vxorps    xmm0,xmm0,xmm0
       vpcmpeqb  xmm0,xmm0,[rcx+rbx]
       vpmovmskb edx,xmm0
       test      edx,edx
       jne       near ptr M01_L15
       add       rbx,10
M01_L03:
       add       rax,rbx
       test      al,3F
       je        near ptr M01_L10
       vxorps    ymm0,ymm0,ymm0
       vpcmpeqb  ymm0,ymm0,[rcx+rbx]
       vpmovmskb eax,ymm0
       test      eax,eax
       je        near ptr M01_L09
       xor       ecx,ecx
       tzcnt     ecx,eax
       mov       eax,ecx
       add       eax,ebx
M01_L04:
       vzeroupper
       add       rsp,20
       pop       rbx
       ret
M01_L05:
       add       rax,0FFFFFFFFFFFFFFF8
       cmp       byte ptr [rcx+rbx],0
       je        near ptr M01_L20
       cmp       byte ptr [rcx+rbx+1],0
       je        near ptr M01_L21
       cmp       byte ptr [rcx+rbx+2],0
       je        near ptr M01_L22
       cmp       byte ptr [rcx+rbx+3],0
       je        near ptr M01_L23
       cmp       byte ptr [rcx+rbx+4],0
       je        near ptr M01_L24
       cmp       byte ptr [rcx+rbx+5],0
       je        near ptr M01_L25
       cmp       byte ptr [rcx+rbx+6],0
       je        near ptr M01_L26
       cmp       byte ptr [rcx+rbx+7],0
       je        near ptr M01_L27
       add       rbx,8
M01_L06:
       cmp       rax,8
       jae       short M01_L05
       jmp       near ptr M01_L00
M01_L07:
       add       rax,0FFFFFFFFFFFFFFFC
       cmp       byte ptr [rcx+rbx],0
       je        near ptr M01_L20
       cmp       byte ptr [rcx+rbx+1],0
       je        near ptr M01_L21
       cmp       byte ptr [rcx+rbx+2],0
       je        near ptr M01_L22
       cmp       byte ptr [rcx+rbx+3],0
       je        near ptr M01_L23
       add       rbx,4
       test      rax,rax
       je        near ptr M01_L02
M01_L08:
       dec       rax
       cmp       byte ptr [rcx+rbx],0
       je        near ptr M01_L20
       inc       rbx
       jmp       near ptr M01_L01
M01_L09:
       add       rbx,20
M01_L10:
       mov       eax,ebx
       neg       eax
       add       eax,7FFFFFFF
       and       eax,0FFFFFFC0
       cmp       rax,rbx
       jbe       short M01_L12
M01_L11:
       vmovups   zmm0,[rcx+rbx]
       vptestnmb k1,zmm0,zmm0
       kmovq     rdx,k1
       test      rdx,rdx
       jne       near ptr M01_L16
       add       rbx,40
       cmp       rax,rbx
       ja        short M01_L11
M01_L12:
       mov       eax,ebx
       neg       eax
       add       eax,7FFFFFFF
       and       eax,0FFFFFFE0
       cmp       rax,rbx
       jbe       short M01_L13
       vxorps    ymm0,ymm0,ymm0
       vpcmpeqb  ymm0,ymm0,[rcx+rbx]
       vpmovmskb eax,ymm0
       test      eax,eax
       jne       short M01_L17
       add       rbx,20
M01_L13:
       mov       eax,ebx
       neg       eax
       add       eax,7FFFFFFF
       and       eax,0FFFFFFF0
       cmp       rax,rbx
       jbe       short M01_L14
       vxorps    xmm0,xmm0,xmm0
       vpcmpeqb  xmm0,xmm0,[rcx+rbx]
       vpmovmskb eax,xmm0
       test      eax,eax
       jne       short M01_L18
       add       rbx,10
M01_L14:
       cmp       rbx,7FFFFFFF
       jae       short M01_L19
       mov       rax,rbx
       neg       rax
       add       rax,7FFFFFFF
       jmp       near ptr M01_L06
M01_L15:
       xor       eax,eax
       tzcnt     eax,edx
       add       eax,ebx
       jmp       near ptr M01_L04
M01_L16:
       xor       ecx,ecx
       tzcnt     rcx,rdx
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M01_L04
M01_L17:
       xor       ecx,ecx
       tzcnt     ecx,eax
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M01_L04
M01_L18:
       xor       ecx,ecx
       tzcnt     ecx,eax
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M01_L04
M01_L19:
       call      qword ptr [7FFF58A76550]
       int       3
M01_L20:
       mov       eax,ebx
       jmp       near ptr M01_L04
M01_L21:
       lea       eax,[rbx+1]
       jmp       near ptr M01_L04
M01_L22:
       lea       eax,[rbx+2]
       jmp       near ptr M01_L04
M01_L23:
       lea       eax,[rbx+3]
       jmp       near ptr M01_L04
M01_L24:
       lea       eax,[rbx+4]
       jmp       near ptr M01_L04
M01_L25:
       lea       eax,[rbx+5]
       jmp       near ptr M01_L04
M01_L26:
       lea       eax,[rbx+6]
       jmp       near ptr M01_L04
M01_L27:
       lea       eax,[rbx+7]
       jmp       near ptr M01_L04
; Total bytes of code 620
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M02_L09
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M02_L09
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       ja        short M02_L01
       test      r8b,18
       je        short M02_L03
       mov       r8,[rdx]
       mov       [rcx],r8
       mov       rdx,[rax-8]
       mov       [r10-8],rdx
M02_L00:
       vzeroupper
       ret
M02_L01:
       cmp       r8,40
       ja        short M02_L05
M02_L02:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       jbe       near ptr M02_L08
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       jbe       near ptr M02_L08
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       near ptr M02_L08
M02_L03:
       test      r8b,4
       je        short M02_L04
       mov       r8d,[rdx]
       mov       [rcx],r8d
       mov       ecx,[rax-4]
       mov       [r10-4],ecx
       jmp       short M02_L00
M02_L04:
       test      r8,r8
       je        short M02_L00
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M02_L00
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       short M02_L00
M02_L05:
       cmp       r8,800
       ja        short M02_L10
       cmp       r8,100
       jb        short M02_L06
       mov       r9,rcx
       and       r9,3F
       neg       r9
       add       r9,40
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rdx,r9
       add       rcx,r9
       sub       r8,r9
M02_L06:
       mov       r9,r8
       shr       r9,6
M02_L07:
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M02_L07
       and       r8,3F
       cmp       r8,10
       ja        near ptr M02_L02
M02_L08:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
       jmp       near ptr M02_L00
M02_L09:
       cmp       rcx,rdx
       jne       short M02_L10
       cmp       [rdx],dl
       jmp       near ptr M02_L00
M02_L10:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFF586766E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 316
```
```assembly
; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0A8
       lea       rbp,[rsp+0E0]
       mov       [rbp-40],rcx
       mov       [rbp-48],rdx
       mov       [rbp-0A8],rcx
       mov       [rbp-0B0],rdx
       mov       [rbp-0B8],r8
       lea       rcx,[rbp-0A0]
       call      qword ptr [7FFFB5489030]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rcx,[rbp-0A8]
       mov       rdx,[rbp-0B0]
       mov       r8,[rbp-0B8]
       call      qword ptr [rax]
       lea       rcx,[rbp-0A0]
       call      qword ptr [7FFFB5489038]; CORINFO_HELP_JIT_PINVOKE_END
       xor       eax,eax
       mov       [rbp-48],rax
       mov       [rbp-40],rax
       add       rsp,0A8
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 142
```
```assembly
; System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rbx,rdx
       call      qword ptr [7FFFB548EC68]
       mov       rsi,rax
       mov       rcx,rax
       call      qword ptr [7FFFB5489058]; Precode of System.RuntimeTypeHandle.GetRuntimeTypeFromHandle(IntPtr)
       mov       rdx,rax
       mov       rcx,rbx
       mov       r8d,1
       call      qword ptr [7FFFB549A5E8]
       mov       r8,rax
       test      r8,r8
       je        short M04_L00
       mov       rcx,rsi
       cmp       [r8],rcx
       je        short M04_L00
       mov       rdx,rax
       call      qword ptr [7FFFB5489090]; Precode of System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       mov       r8,rax
M04_L00:
       mov       rax,r8
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 88
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.MarshallersBenchmarks.BclUtf8StringMarshaller_ConvertToManaged_16()
;         => BclUtf8StringMarshaller.ConvertToManaged(_nativeUtf8Ptr16);
;            ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,70
       lea       rbp,[rsp+0A0]
       xor       eax,eax
       mov       [rbp-38],rax
       mov       rbx,[rcx+40]
       test      rbx,0FFFFFFFFFFFF0000
       je        near ptr M00_L04
       mov       rcx,rbx
       call      qword ptr [7FFF5885D188]; System.SpanHelpers.IndexOfNullByte(Byte*)
       mov       esi,eax
       mov       r8,2AC3A800108
       mov       rdi,[r8]
       test      rbx,rbx
       je        near ptr M00_L06
       test      esi,esi
       jl        near ptr M00_L07
       lea       r8,[rbp-40]
       lea       r9,[rbp-48]
       mov       rcx,rbx
       mov       edx,esi
       call      qword ptr [7FFF5896D848]; System.Text.Unicode.Utf8Utility.GetPointerToFirstInvalidByte(Byte*, Int32, Int32 ByRef, Int32 ByRef)
       mov       r9d,eax
       sub       r9d,ebx
       mov       r14d,r9d
       add       r14d,[rbp-40]
       cmp       r9d,esi
       jne       near ptr M00_L08
M00_L00:
       test      r14d,r14d
       je        near ptr M00_L02
       movsxd    rdx,r14d
       mov       rcx,offset MT_System.String
       call      00007FFFB83150F0
       mov       r15,rax
       cmp       [r15],r15b
       lea       rcx,[r15+0C]
       mov       [rbp-38],rcx
       mov       r13,[rbp-38]
       test      r13,r13
       je        near ptr M00_L09
       mov       ecx,esi
       or        ecx,r14d
       jl        near ptr M00_L10
       lea       rcx,[rbp-50]
       mov       [rsp+20],rcx
       lea       rcx,[rbp-58]
       mov       [rsp+28],rcx
       mov       rcx,rbx
       mov       edx,esi
       mov       r8,r13
       mov       r9d,r14d
       call      qword ptr [7FFF58854E70]; System.Text.Unicode.Utf8Utility.TranscodeToUtf16(Byte*, Int32, Char*, Int32, Byte* ByRef, Char* ByRef)
       mov       ecx,[rbp-50]
       sub       ecx,ebx
       mov       rdx,[rbp-58]
       sub       rdx,r13
       mov       r8,rdx
       shr       r8,3F
       add       rdx,r8
       sar       rdx,1
       cmp       ecx,esi
       jne       near ptr M00_L11
M00_L01:
       xor       ecx,ecx
       mov       [rbp-38],rcx
       jmp       short M00_L03
M00_L02:
       mov       r15,2AC241B0008
M00_L03:
       jmp       short M00_L05
M00_L04:
       xor       r15d,r15d
M00_L05:
       mov       rax,r15
       add       rsp,70
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L06:
       mov       ecx,0A
       mov       edx,31
       call      qword ptr [7FFF58A861F0]
       int       3
M00_L07:
       mov       ecx,1B
       mov       edx,0D
       call      qword ptr [7FFF58A059F8]
       int       3
M00_L08:
       mov       rcx,rdi
       mov       rdx,rbx
       mov       r8d,esi
       call      qword ptr [7FFF58A86A48]
       add       r14d,eax
       jns       near ptr M00_L00
       call      qword ptr [7FFF58A86A60]
       int       3
M00_L09:
       mov       ecx,0E
       mov       edx,31
       call      qword ptr [7FFF58A861F0]
       int       3
M00_L10:
       mov       ecx,10
       mov       edx,0D
       call      qword ptr [7FFF58A059F8]
       int       3
M00_L11:
       mov       [rsp+20],r14d
       mov       [rsp+28],ecx
       mov       [rsp+30],edx
       mov       dword ptr [rsp+38],1
       mov       rcx,rdi
       mov       rdx,rbx
       mov       r8d,esi
       mov       r9,r13
       call      qword ptr [7FFF58A86208]
       jmp       near ptr M00_L01
; Total bytes of code 444
```
```assembly
; System.SpanHelpers.IndexOfNullByte(Byte*)
       push      rbx
       sub       rsp,20
       xor       ebx,ebx
       mov       eax,ecx
       and       eax,0F
       neg       eax
       add       eax,10
       and       eax,0F
       cmp       rax,8
       jae       short M01_L05
M01_L00:
       cmp       rax,4
       jae       near ptr M01_L07
M01_L01:
       test      rax,rax
       jne       near ptr M01_L08
M01_L02:
       cmp       rbx,7FFFFFFF
       jae       near ptr M01_L20
       mov       eax,ecx
       lea       rdx,[rax+rbx]
       test      dl,1F
       jne       near ptr M01_L09
M01_L03:
       add       rax,rbx
       test      al,3F
       je        near ptr M01_L11
       vxorps    ymm0,ymm0,ymm0
       vpcmpeqb  ymm0,ymm0,[rcx+rbx]
       vpmovmskb edx,ymm0
       test      edx,edx
       je        near ptr M01_L10
       xor       ecx,ecx
       tzcnt     ecx,edx
       mov       eax,ecx
       add       eax,ebx
M01_L04:
       vzeroupper
       add       rsp,20
       pop       rbx
       ret
M01_L05:
       add       rax,0FFFFFFFFFFFFFFF8
       cmp       byte ptr [rcx+rbx],0
       je        near ptr M01_L21
       cmp       byte ptr [rcx+rbx+1],0
       je        near ptr M01_L22
       cmp       byte ptr [rcx+rbx+2],0
       je        near ptr M01_L23
       cmp       byte ptr [rcx+rbx+3],0
       je        near ptr M01_L24
       cmp       byte ptr [rcx+rbx+4],0
       je        near ptr M01_L25
       cmp       byte ptr [rcx+rbx+5],0
       je        near ptr M01_L26
       cmp       byte ptr [rcx+rbx+6],0
       je        near ptr M01_L27
       cmp       byte ptr [rcx+rbx+7],0
       je        near ptr M01_L28
       add       rbx,8
M01_L06:
       cmp       rax,8
       jae       short M01_L05
       jmp       near ptr M01_L00
M01_L07:
       add       rax,0FFFFFFFFFFFFFFFC
       cmp       byte ptr [rcx+rbx],0
       je        near ptr M01_L21
       cmp       byte ptr [rcx+rbx+1],0
       je        near ptr M01_L22
       cmp       byte ptr [rcx+rbx+2],0
       je        near ptr M01_L23
       cmp       byte ptr [rcx+rbx+3],0
       je        near ptr M01_L24
       add       rbx,4
       test      rax,rax
       je        near ptr M01_L02
M01_L08:
       dec       rax
       cmp       byte ptr [rcx+rbx],0
       je        near ptr M01_L21
       inc       rbx
       jmp       near ptr M01_L01
M01_L09:
       vxorps    xmm0,xmm0,xmm0
       vpcmpeqb  xmm0,xmm0,[rcx+rbx]
       vpmovmskb edx,xmm0
       test      edx,edx
       jne       near ptr M01_L16
       add       rbx,10
       jmp       near ptr M01_L03
M01_L10:
       add       rbx,20
M01_L11:
       mov       eax,ebx
       neg       eax
       add       eax,7FFFFFFF
       and       eax,0FFFFFFC0
       cmp       rax,rbx
       jbe       short M01_L13
M01_L12:
       vmovups   zmm0,[rcx+rbx]
       vptestnmb k1,zmm0,zmm0
       kmovq     rdx,k1
       test      rdx,rdx
       jne       near ptr M01_L17
       add       rbx,40
       cmp       rax,rbx
       ja        short M01_L12
M01_L13:
       mov       eax,ebx
       neg       eax
       add       eax,7FFFFFFF
       and       eax,0FFFFFFE0
       cmp       rax,rbx
       jbe       short M01_L14
       vxorps    ymm0,ymm0,ymm0
       vpcmpeqb  ymm0,ymm0,[rcx+rbx]
       vpmovmskb eax,ymm0
       test      eax,eax
       jne       short M01_L18
       add       rbx,20
M01_L14:
       mov       eax,ebx
       neg       eax
       add       eax,7FFFFFFF
       and       eax,0FFFFFFF0
       cmp       rax,rbx
       jbe       short M01_L15
       vxorps    xmm0,xmm0,xmm0
       vpcmpeqb  xmm0,xmm0,[rcx+rbx]
       vpmovmskb eax,xmm0
       test      eax,eax
       jne       short M01_L19
       add       rbx,10
M01_L15:
       cmp       rbx,7FFFFFFF
       jae       short M01_L20
       mov       rax,rbx
       neg       rax
       add       rax,7FFFFFFF
       jmp       near ptr M01_L06
M01_L16:
       xor       eax,eax
       tzcnt     eax,edx
       add       eax,ebx
       jmp       near ptr M01_L04
M01_L17:
       xor       ecx,ecx
       tzcnt     rcx,rdx
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M01_L04
M01_L18:
       xor       ecx,ecx
       tzcnt     ecx,eax
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M01_L04
M01_L19:
       xor       ecx,ecx
       tzcnt     ecx,eax
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M01_L04
M01_L20:
       call      qword ptr [7FFF58A86AC0]
       int       3
M01_L21:
       mov       eax,ebx
       jmp       near ptr M01_L04
M01_L22:
       lea       eax,[rbx+1]
       jmp       near ptr M01_L04
M01_L23:
       lea       eax,[rbx+2]
       jmp       near ptr M01_L04
M01_L24:
       lea       eax,[rbx+3]
       jmp       near ptr M01_L04
M01_L25:
       lea       eax,[rbx+4]
       jmp       near ptr M01_L04
M01_L26:
       lea       eax,[rbx+5]
       jmp       near ptr M01_L04
M01_L27:
       lea       eax,[rbx+6]
       jmp       near ptr M01_L04
M01_L28:
       lea       eax,[rbx+7]
       jmp       near ptr M01_L04
; Total bytes of code 629
```
```assembly
; System.Text.Unicode.Utf8Utility.GetPointerToFirstInvalidByte(Byte*, Int32, Int32 ByRef, Int32 ByRef)
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       mov       rax,rcx
       mov       r10d,edx
       mov       r11,rax
       cmp       r10,80
       jb        near ptr M02_L09
       vmovups   zmm0,[rax]
       vpmovb2m  k1,zmm0
       kmovq     rbx,k1
       test      rbx,rbx
       jne       short M02_L02
       lea       rbx,[r11+r10-40]
       add       r11,40
       mov       rax,r11
       and       rax,0FFFFFFFFFFFFFFC0
       vmovdqa32 zmm0,[rax]
       vpmovb2m  k1,zmm0
       kmovq     r11,k1
       test      r11,r11
       jne       short M02_L01
M02_L00:
       add       rax,40
       cmp       rax,rbx
       ja        short M02_L01
       vmovdqa32 zmm0,[rax]
       vpmovb2m  k1,zmm0
       kmovq     r11,k1
       test      r11,r11
       je        short M02_L00
M02_L01:
       sub       r10,rax
       add       r10,rcx
M02_L02:
       cmp       r10,8
       jb        short M02_L04
M02_L03:
       mov       r11d,[rax]
       mov       ebx,[rax+4]
       mov       esi,r11d
       or        esi,ebx
       test      esi,80808080
       jne       near ptr M02_L13
       add       rax,8
       add       r10,0FFFFFFFFFFFFFFF8
       cmp       r10,8
       jae       short M02_L03
M02_L04:
       test      r10b,4
       je        short M02_L05
       mov       r11d,[rax]
       test      r11d,80808080
       jne       near ptr M02_L14
       add       rax,4
M02_L05:
       test      r10b,2
       je        short M02_L06
       movzx     r11d,word ptr [rax]
       test      r11d,80808080
       jne       near ptr M02_L14
       add       rax,2
M02_L06:
       test      r10b,1
       je        short M02_L07
       lea       r11,[rax+1]
       cmp       byte ptr [rax],0
       cmovge    rax,r11
M02_L07:
       sub       rax,rcx
       add       rcx,rax
       sub       edx,eax
       jne       near ptr M02_L16
       xor       edx,edx
       mov       [r8],edx
       mov       [r9],edx
M02_L08:
       mov       rax,rcx
       vzeroupper
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M02_L09:
       cmp       r10,40
       jae       short M02_L11
       cmp       r10,20
       jb        near ptr M02_L02
       vmovups   xmm0,[rax]
       vptest    xmm0,xmmword ptr [7FFF586FE900]
       jne       near ptr M02_L02
       lea       rbx,[r11+r10-10]
       lea       rax,[r11+10]
       and       rax,0FFFFFFFFFFFFFFF0
       vmovdqa   xmm0,xmmword ptr [rax]
       vptest    xmm0,xmmword ptr [7FFF586FE900]
       jne       near ptr M02_L01
M02_L10:
       add       rax,10
       cmp       rax,rbx
       ja        near ptr M02_L01
       vmovdqa   xmm0,xmmword ptr [rax]
       vptest    xmm0,xmmword ptr [7FFF586FE900]
       jne       near ptr M02_L01
       jmp       short M02_L10
M02_L11:
       vmovups   ymm0,[rax]
       vpmovmskb ebx,ymm0
       test      ebx,ebx
       jne       near ptr M02_L02
       lea       rbx,[r11+r10-20]
       lea       rax,[r11+20]
       and       rax,0FFFFFFFFFFFFFFE0
       vmovdqa   ymm0,ymmword ptr [rax]
       vpmovmskb r11d,ymm0
       test      r11d,r11d
       jne       near ptr M02_L01
M02_L12:
       add       rax,20
       cmp       rax,rbx
       ja        near ptr M02_L01
       vmovdqa   ymm0,ymmword ptr [rax]
       vpmovmskb r11d,ymm0
       test      r11d,r11d
       jne       near ptr M02_L01
       jmp       short M02_L12
M02_L13:
       test      r11d,80808080
       je        short M02_L15
M02_L14:
       and       r11d,80808080
       xor       r10d,r10d
       tzcnt     r10d,r11d
       shr       r10d,3
       add       rax,r10
       jmp       near ptr M02_L07
M02_L15:
       mov       r11d,ebx
       add       rax,4
       jmp       short M02_L14
M02_L16:
       xor       eax,eax
       xor       r10d,r10d
       cmp       edx,4
       jl        near ptr M02_L44
       mov       edx,edx
       lea       rdx,[rcx+rdx-4]
       cmp       rcx,rdx
       ja        near ptr M02_L43
M02_L17:
       mov       r11d,[rcx]
       jmp       near ptr M02_L38
M02_L18:
       add       rcx,4
       mov       r11,rdx
       sub       r11,rcx
       cmp       r11,10
       jl        near ptr M02_L40
       mov       r11d,[rcx]
       test      r11d,80808080
       jne       short M02_L21
       add       rcx,4
       and       rcx,0FFFFFFFFFFFFFFFC
       lea       r11,[rdx-0C]
M02_L19:
       vmovups   xmm0,[rcx]
       vpmovmskb ebx,xmm0
       test      ebx,ebx
       jne       short M02_L20
       add       rcx,10
       cmp       rcx,r11
       jbe       short M02_L19
       jmp       near ptr M02_L40
M02_L20:
       xor       r11d,r11d
       tzcnt     r11d,ebx
       add       rcx,r11
       cmp       rcx,rdx
       ja        near ptr M02_L43
       jmp       near ptr M02_L29
M02_L21:
       and       r11d,80808080
       tzcnt     r11d,r11d
       shr       r11d,3
       add       rcx,r11
       cmp       rdx,rcx
       jb        near ptr M02_L43
       jmp       near ptr M02_L29
M02_L22:
       cmp       r11b,2
       jb        near ptr M02_L52
       jmp       short M02_L25
M02_L23:
       dec       eax
       test      r11d,800000
       je        short M02_L27
       jmp       short M02_L26
M02_L24:
       add       rcx,4
       add       eax,0FFFFFFFE
       cmp       rcx,rdx
       ja        near ptr M02_L43
       mov       r11d,[rcx]
       mov       ebx,r11d
       and       ebx,0C0FF
       add       ebx,0FFFF7F3E
       cmp       ebx,1D
       ja        near ptr M02_L38
M02_L25:
       mov       ebx,r11d
       and       ebx,0C0FF0000
       add       ebx,7F3E0000
       cmp       ebx,1D0000
       jbe       short M02_L24
       jmp       short M02_L23
M02_L26:
       add       rcx,2
       jmp       near ptr M02_L40
M02_L27:
       test      r11d,r11d
       jge       short M02_L28
       add       rcx,3
       cmp       rcx,rdx
       ja        near ptr M02_L40
       jmp       short M02_L29
M02_L28:
       add       rcx,4
       jmp       near ptr M02_L40
M02_L29:
       mov       r11d,[rcx]
       add       r11d,0FFFF7F40
       test      r11d,0C0E0
       je        near ptr M02_L22
       add       r11d,0FF7FFFE0
       test      r11d,0C0C0F0
       jne       near ptr M02_L42
       jmp       near ptr M02_L39
M02_L30:
       lea       ebx,[r11-200D]
       test      ebx,200F
       je        near ptr M02_L52
M02_L31:
       sar       r11d,1F
       movsxd    r11,r11d
       lea       rcx,[rcx+r11+4]
       add       eax,0FFFFFFFE
M02_L32:
       mov       r11,rdx
       sub       r11,rcx
       cmp       r11,5
       jl        near ptr M02_L37
       mov       r11,[rcx]
       mov       ebx,r11d
       mov       rsi,0C0F0C0C0F0C0C0F0
       and       rsi,r11
       mov       rdi,80E08080E08080E0
       cmp       rsi,rdi
       jne       near ptr M02_L34
       cmp       byte ptr [rcx+8],0C0
       jge       near ptr M02_L34
       test      r11d,200F
       je        near ptr M02_L52
       lea       esi,[r11-200D]
       test      esi,200F
       je        near ptr M02_L52
       shr       r11,18
       test      r11d,200F
       je        short M02_L33
       mov       ebp,ebx
       mov       rbx,r11
       mov       r11d,ebp
       lea       esi,[rbx-200D]
       test      esi,200F
       je        near ptr M02_L31
       shr       rbx,18
       test      ebx,200F
       je        near ptr M02_L31
       add       ebx,0FFFFDFF3
       test      ebx,200F
       je        near ptr M02_L31
       add       rcx,9
       add       eax,0FFFFFFFA
       jmp       near ptr M02_L32
M02_L33:
       mov       r11d,ebx
       jmp       near ptr M02_L31
M02_L34:
       mov       rsi,0C0C0F0C0C0F0
       and       rsi,r11
       mov       rdi,8080E08080E0
       cmp       rsi,rdi
       jne       short M02_L36
       test      r11d,200F
       je        near ptr M02_L52
       lea       esi,[r11-200D]
       test      esi,200F
       je        near ptr M02_L52
       shr       r11,18
       test      r11d,200F
       je        short M02_L35
       mov       ebp,ebx
       mov       rbx,r11
       mov       r11d,ebp
       add       ebx,0FFFFDFF3
       test      ebx,200F
       je        near ptr M02_L31
       jmp       short M02_L41
M02_L35:
       mov       r11d,ebx
       jmp       near ptr M02_L31
M02_L36:
       lea       r11d,[rbx-8080E0]
       test      r11d,0C0C0F0
       mov       r11d,ebx
       je        short M02_L39
       jmp       short M02_L38
M02_L37:
       cmp       rcx,rdx
       ja        near ptr M02_L43
       mov       ebx,[rcx]
       lea       r11d,[rbx-8080E0]
       test      r11d,0C0C0F0
       mov       r11d,ebx
       je        short M02_L39
M02_L38:
       test      r11d,80808080
       jne       near ptr M02_L21
       jmp       near ptr M02_L18
M02_L39:
       test      r11d,200F
       je        near ptr M02_L52
       jmp       near ptr M02_L30
M02_L40:
       cmp       rcx,rdx
       jbe       near ptr M02_L17
       jmp       short M02_L43
M02_L41:
       add       rcx,6
       add       eax,0FFFFFFFC
       jmp       short M02_L40
M02_L42:
       and       r11d,0C0C0FFFF
       cmp       r11d,80003FFF
       jg        near ptr M02_L52
       ror       r11d,8
       add       r11d,0EF7FFFF0
       cmp       r11d,3FFFFFF
       ja        near ptr M02_L52
       add       rcx,4
       add       eax,0FFFFFFFE
       dec       r10d
       jmp       short M02_L40
M02_L43:
       sub       rdx,rcx
       add       rdx,4
       jmp       near ptr M02_L51
M02_L44:
       mov       edx,edx
       test      rdx,rdx
       je        near ptr M02_L52
M02_L45:
       movzx     r11d,byte ptr [rcx]
       cmp       r11d,80
       jae       short M02_L46
       inc       rcx
       dec       rdx
       jmp       near ptr M02_L51
M02_L46:
       cmp       rdx,2
       jb        near ptr M02_L52
       movzx     ebx,byte ptr [rcx+1]
       cmp       r11d,0E0
       jae       short M02_L47
       cmp       r11d,0C2
       jb        near ptr M02_L52
       add       ebx,0FFFFFF80
       movzx     r11d,bl
       cmp       r11d,3F
       jg        short M02_L52
       add       rcx,2
       dec       eax
       add       rdx,0FFFFFFFFFFFFFFFE
       jmp       short M02_L51
M02_L47:
       cmp       rdx,3
       jb        short M02_L52
       cmp       r11d,0F0
       jae       short M02_L52
       cmp       r11d,0E0
       jne       short M02_L48
       lea       r11d,[rbx-0A0]
       cmp       r11d,1F
       jbe       short M02_L50
       jmp       short M02_L52
M02_L48:
       cmp       r11d,0ED
       jne       short M02_L49
       lea       r11d,[rbx-80]
       cmp       r11d,1F
       jbe       short M02_L50
       jmp       short M02_L52
M02_L49:
       lea       r11d,[rbx-80]
       movzx     r11d,r11b
       cmp       r11d,3F
       jg        short M02_L52
M02_L50:
       cmp       byte ptr [rcx+2],0C0
       jge       short M02_L52
       add       rcx,3
       add       eax,0FFFFFFFE
       add       rdx,0FFFFFFFFFFFFFFFD
M02_L51:
       test      rdx,rdx
       jne       near ptr M02_L45
M02_L52:
       mov       [r8],eax
       mov       [r9],r10d
       jmp       near ptr M02_L08
; Total bytes of code 1552
```
```assembly
; System.Text.Unicode.Utf8Utility.TranscodeToUtf16(Byte*, Int32, Char*, Int32, Byte* ByRef, Char* ByRef)
       push      rdi
       push      rsi
       push      rbx
       cmp       edx,r9d
       mov       eax,r9d
       cmovle    eax,edx
       xor       r10d,r10d
       cmp       rax,10
       jb        short M03_L01
       cmp       rax,40
       jae       near ptr M03_L07
       cmp       rax,20
       jae       near ptr M03_L11
       lea       r11,[rax-10]
       vmovups   xmm0,[rcx]
       vptest    xmm0,xmmword ptr [7FFF586FD8C0]
       jne       short M03_L01
       vpmovzxbw xmm1,xmm0
       vpsrldq   xmm0,xmm0,8
       vpmovzxbw xmm0,xmm0
       vmovups   [r8],xmm1
       vmovups   [r8+10],xmm0
       lea       rbx,[r8+20]
       test      bl,1
       jne       near ptr M03_L15
       and       rbx,0FFFFFFFFFFFFFFF0
       mov       r10,rbx
       sub       r10,r8
       shr       r10,1
M03_L00:
       cmp       r10,r11
       jbe       near ptr M03_L06
M03_L01:
       sub       rax,r10
       cmp       rax,4
       jb        short M03_L03
       lea       r11,[r10+rax-4]
       mov       ebx,[rcx+r10]
       test      ebx,80808080
       jne       near ptr M03_L18
M03_L02:
       lea       rsi,[r8+r10*2]
       vmovd     xmm0,ebx
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [rsi],xmm0
       add       r10,4
       cmp       r10,r11
       jbe       near ptr M03_L16
M03_L03:
       test      al,2
       je        short M03_L04
       movzx     ebx,word ptr [rcx+r10]
       test      ebx,80808080
       jne       near ptr M03_L18
       movzx     r11d,bl
       mov       [r8+r10*2],r11w
       shr       ebx,8
       mov       [r8+r10*2+2],bx
       add       r10,2
M03_L04:
       test      al,1
       jne       near ptr M03_L17
M03_L05:
       add       rcx,r10
       lea       r8,[r8+r10*2]
       cmp       r10d,edx
       jne       near ptr M03_L19
       mov       r11,[rsp+40]
       mov       [r11],rcx
       mov       rax,[rsp+48]
       mov       [rax],r8
       xor       eax,eax
       vzeroupper
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M03_L06:
       vmovups   xmm0,[rcx+r10]
       vptest    xmm0,xmmword ptr [7FFF586FD8C0]
       jne       near ptr M03_L01
       vpmovzxbw xmm1,xmm0
       vpsrldq   xmm0,xmm0,8
       vpmovzxbw xmm0,xmm0
       vmovups   [rbx],xmm1
       vmovups   [rbx+10],xmm0
       add       r10,10
       add       rbx,20
       cmp       r10,r11
       jbe       short M03_L06
       jmp       near ptr M03_L01
M03_L07:
       lea       r11,[rax-40]
       vmovups   zmm0,[rcx]
       vptestmd  k1,zmm0,dword bcst [7FFF586FD8C0]
       kortestw  k1,k1
       jne       near ptr M03_L01
       vmovaps   zmm1,zmm0
       vpmovzxbw zmm1,ymm1
       vextracti32x8 ymm0,zmm0,1
       vpmovzxbw zmm0,ymm0
       vmovups   [r8],zmm1
       vmovups   [r8+40],zmm0
       lea       rbx,[r8+80]
       test      bl,1
       jne       short M03_L08
       and       rbx,0FFFFFFFFFFFFFFC0
       mov       r10,rbx
       sub       r10,r8
       shr       r10,1
       jmp       short M03_L10
M03_L08:
       mov       r10d,40
       cmp       r10,r11
       ja        near ptr M03_L01
M03_L09:
       vmovups   zmm0,[rcx+r10]
       vptestmd  k1,zmm0,dword bcst [7FFF586FD8C0]
       kortestw  k1,k1
       jne       near ptr M03_L01
       vmovaps   zmm1,zmm0
       vpmovzxbw zmm1,ymm1
       vextracti32x8 ymm0,zmm0,1
       vpmovzxbw zmm0,ymm0
       vmovups   [rbx],zmm1
       vmovups   [rbx+40],zmm0
       add       r10,40
       add       rbx,80
M03_L10:
       cmp       r10,r11
       jbe       short M03_L09
       jmp       near ptr M03_L01
M03_L11:
       lea       r11,[rax-20]
       vmovups   ymm0,[rcx]
       vptest    ymm0,ymmword ptr [7FFF586FD8E0]
       jne       near ptr M03_L01
       vmovaps   ymm1,ymm0
       vpmovzxbw ymm1,xmm1
       vextracti128 xmm0,ymm0,1
       vpmovzxbw ymm0,xmm0
       vmovups   [r8],ymm1
       vmovups   [r8+20],ymm0
       lea       rbx,[r8+40]
       test      bl,1
       jne       short M03_L12
       and       rbx,0FFFFFFFFFFFFFFE0
       mov       r10,rbx
       sub       r10,r8
       shr       r10,1
       jmp       short M03_L14
M03_L12:
       mov       r10d,20
       cmp       r10,r11
       ja        near ptr M03_L01
M03_L13:
       vmovups   ymm0,[rcx+r10]
       vptest    ymm0,ymmword ptr [7FFF586FD8E0]
       jne       near ptr M03_L01
       vmovaps   ymm1,ymm0
       vpmovzxbw ymm1,xmm1
       vextracti128 xmm0,ymm0,1
       vpmovzxbw ymm0,xmm0
       vmovups   [rbx],ymm1
       vmovups   [rbx+20],ymm0
       add       r10,20
       add       rbx,40
M03_L14:
       cmp       r10,r11
       jbe       short M03_L13
       jmp       near ptr M03_L01
M03_L15:
       mov       r10d,10
       jmp       near ptr M03_L00
M03_L16:
       mov       ebx,[rcx+r10]
       test      ebx,80808080
       jne       short M03_L18
       jmp       near ptr M03_L02
M03_L17:
       movzx     ebx,byte ptr [rcx+r10]
       test      bl,80
       jne       near ptr M03_L05
       mov       [r8+r10*2],bx
       inc       r10
       jmp       near ptr M03_L05
M03_L18:
       movzx     eax,bl
       test      al,80
       jne       near ptr M03_L05
       movzx     eax,bl
       mov       [r8+r10*2],ax
       inc       r10
       shr       ebx,8
       jmp       short M03_L18
M03_L19:
       sub       edx,r10d
       sub       r9d,r10d
       cmp       edx,4
       jl        near ptr M03_L66
       lea       rdx,[rcx+rdx-4]
M03_L20:
       mov       eax,[rcx]
       jmp       near ptr M03_L54
M03_L21:
       cmp       r9d,4
       jl        near ptr M03_L61
       vmovd     xmm0,eax
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       add       rcx,4
       add       r8,8
       add       r9d,0FFFFFFFC
       mov       r10d,edx
       sub       r10d,ecx
       add       r10d,4
       cmp       r10d,r9d
       jbe       short M03_L22
       mov       r10d,r9d
M03_L22:
       shr       r10d,3
       xor       ebx,ebx
       jmp       short M03_L24
M03_L23:
       mov       eax,[rcx]
       mov       esi,[rcx+4]
       mov       edi,eax
       or        edi,esi
       test      edi,80808080
       jne       short M03_L25
       add       rcx,8
       vmovd     xmm0,eax
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       vmovd     xmm0,esi
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8+8],xmm0
       add       r8,10
       inc       ebx
M03_L24:
       cmp       ebx,r10d
       jb        short M03_L23
       jmp       near ptr M03_L56
M03_L25:
       test      eax,80808080
       jne       short M03_L26
       vmovd     xmm0,eax
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       mov       eax,esi
       add       rcx,4
       add       r8,8
       add       r9d,0FFFFFFFC
M03_L26:
       lea       r10d,[rbx*8]
       sub       r9d,r10d
M03_L27:
       test      al,80
       jne       short M03_L28
       cmp       r9d,3
       jl        short M03_L31
       jmp       short M03_L29
M03_L28:
       lea       r10d,[rax-80C0]
       test      r10d,0C0E0
       je        near ptr M03_L36
       jmp       near ptr M03_L35
M03_L29:
       mov       r10d,1
       movzx     ebx,al
       mov       [r8],bx
       test      eax,8000
       jne       short M03_L30
       mov       r10d,2
       mov       ebx,eax
       shr       ebx,8
       movzx     esi,bl
       mov       [r8+2],si
       test      eax,800000
       jne       short M03_L30
       mov       r10d,3
       shr       ebx,8
       movzx     eax,bl
       mov       [r8+4],ax
M03_L30:
       add       rcx,r10
       lea       r8,[r8+r10*2]
       sub       r9d,r10d
       jmp       short M03_L32
M03_L31:
       test      r9d,r9d
       je        short M03_L34
       inc       rcx
       mov       r10,r8
       lea       r8,[r10+2]
       movzx     ebx,al
       mov       [r10],bx
       dec       r9d
       test      eax,8000
       jne       short M03_L32
       test      r9d,r9d
       je        short M03_L34
       jmp       short M03_L33
M03_L32:
       cmp       rcx,rdx
       ja        near ptr M03_L61
       jmp       near ptr M03_L44
M03_L33:
       inc       rcx
       mov       r9d,eax
       shr       r9d,8
       mov       r10,r8
       lea       r8,[r10+2]
       movzx     r9d,r9b
       mov       [r10],r9w
       test      eax,800000
       je        short M03_L34
       xor       r9d,r9d
       jmp       short M03_L32
M03_L34:
       mov       eax,1
       jmp       near ptr M03_L71
M03_L35:
       lea       r10d,[rax-8080E0]
       test      r10d,0C0C0F0
       je        near ptr M03_L55
       jmp       near ptr M03_L46
M03_L36:
       cmp       al,0C2
       jb        near ptr M03_L58
       jmp       near ptr M03_L39
M03_L37:
       mov       r10d,eax
       shr       r10d,8
       movzx     r10d,r10b
       movzx     ebx,al
       shl       ebx,6
       lea       r10d,[r10+rbx-3080]
       test      eax,800000
       je        near ptr M03_L41
       jmp       short M03_L40
M03_L38:
       cmp       r9d,2
       jl        near ptr M03_L61
       mov       r10d,eax
       and       r10d,3F003F00
       shr       r10d,8
       and       eax,1F001F
       shl       eax,6
       or        eax,r10d
       mov       [r8],eax
       add       rcx,4
       add       r8,4
       add       r9d,0FFFFFFFE
       cmp       rcx,rdx
       ja        near ptr M03_L61
       mov       eax,[rcx]
       mov       r10d,eax
       and       r10d,0C0FF
       add       r10d,0FFFF7F3E
       cmp       r10d,1D
       ja        near ptr M03_L54
M03_L39:
       mov       r10d,eax
       and       r10d,0C0FF0000
       add       r10d,7F3E0000
       cmp       r10d,1D0000
       jbe       short M03_L38
       jmp       near ptr M03_L37
M03_L40:
       test      r9d,r9d
       je        near ptr M03_L61
       jmp       short M03_L45
M03_L41:
       test      eax,eax
       jge       short M03_L42
       cmp       r9d,2
       jl        near ptr M03_L61
       jmp       short M03_L43
M03_L42:
       cmp       r9d,3
       jl        near ptr M03_L61
       jmp       near ptr M03_L57
M03_L43:
       mov       [r8],r10w
       shr       eax,10
       movzx     r10d,al
       mov       [r8+2],r10w
       add       rcx,3
       add       r8,4
       add       r9d,0FFFFFFFE
       cmp       rdx,rcx
       jb        near ptr M03_L61
M03_L44:
       mov       eax,[rcx]
       jmp       near ptr M03_L28
M03_L45:
       mov       [r8],r10w
       add       rcx,2
       add       r8,2
       dec       r9d
       cmp       rdx,rcx
       jb        near ptr M03_L61
       mov       eax,[rcx]
       jmp       near ptr M03_L35
M03_L46:
       lea       r10d,[rax+7F7F7F10]
       test      r10d,0C0C0C0F8
       je        near ptr M03_L59
       jmp       near ptr M03_L58
M03_L47:
       lea       r10d,[rax-200D]
       test      r10d,200F
       je        near ptr M03_L58
       test      r9d,r9d
       je        near ptr M03_L34
       lea       r10d,[rax+20000000]
       test      r10d,0F0000000
       jne       short M03_L48
       cmp       r9d,1
       jle       short M03_L48
       mov       r10,rdx
       sub       r10,rcx
       cmp       r10,3
       jl        short M03_L48
       mov       r10d,[rcx+3]
       lea       ebx,[r10-8080E0]
       test      ebx,0C0C0F0
       jne       short M03_L48
       test      r10d,200F
       jne       short M03_L49
M03_L48:
       mov       r10d,eax
       and       r10d,3F0000
       shr       r10d,10
       mov       ebx,eax
       and       ebx,3F00
       shr       ebx,2
       or        r10d,ebx
       mov       ebx,eax
       and       ebx,0F
       shl       ebx,0C
       or        r10d,ebx
       mov       [r8],r10w
       add       rcx,3
       add       r8,2
       dec       r9d
       jmp       short M03_L50
M03_L49:
       lea       ebx,[r10-200D]
       test      ebx,200F
       je        short M03_L48
       mov       ebx,eax
       and       ebx,3F0000
       shr       ebx,10
       mov       esi,eax
       and       esi,3F00
       shr       esi,2
       or        ebx,esi
       mov       esi,eax
       and       esi,0F
       shl       esi,0C
       or        ebx,esi
       mov       [r8],bx
       mov       ebx,r10d
       and       ebx,3F0000
       shr       ebx,10
       mov       esi,r10d
       and       esi,3F00
       shr       esi,2
       or        ebx,esi
       and       r10d,0F
       shl       r10d,0C
       or        r10d,ebx
       mov       [r8+2],r10w
       add       rcx,6
       add       r8,4
       add       r9d,0FFFFFFFE
M03_L50:
       test      eax,eax
       jl        short M03_L51
       test      r9d,r9d
       je        near ptr M03_L34
       jmp       short M03_L52
M03_L51:
       cmp       rcx,rdx
       ja        near ptr M03_L61
       jmp       short M03_L53
M03_L52:
       shr       eax,18
       mov       [r8],ax
       inc       rcx
       add       r8,2
       dec       r9d
       jmp       short M03_L51
M03_L53:
       mov       eax,[rcx]
       lea       r10d,[rax-8080E0]
       test      r10d,0C0C0F0
       je        short M03_L55
M03_L54:
       test      eax,80808080
       jne       near ptr M03_L27
       jmp       near ptr M03_L21
M03_L55:
       test      eax,200F
       je        short M03_L58
       jmp       near ptr M03_L47
M03_L56:
       lea       eax,[rbx*8]
       sub       r9d,eax
       jmp       near ptr M03_L60
M03_L57:
       mov       [r8],r10w
       shr       eax,10
       movzx     r10d,al
       mov       [r8+2],r10w
       shr       eax,8
       mov       [r8+4],ax
       add       rcx,4
       add       r8,6
       add       r9d,0FFFFFFFD
       jmp       near ptr M03_L60
M03_L58:
       mov       eax,3
       jmp       near ptr M03_L71
M03_L59:
       movzx     r10d,ax
       ror       r10d,8
       add       r10d,0FFFFF70
       cmp       r10d,3FFFFFF
       ja        short M03_L58
       cmp       r9d,2
       jl        near ptr M03_L34
       movzx     r10d,al
       shl       r10d,8
       mov       ebx,eax
       and       ebx,3F00
       shr       ebx,6
       or        r10d,ebx
       mov       ebx,eax
       and       ebx,300000
       shr       ebx,14
       or        r10d,ebx
       mov       ebx,eax
       and       ebx,3F000000
       shr       ebx,8
       or        r10d,ebx
       and       eax,0F0000
       shl       eax,6
       or        eax,r10d
       add       eax,0DBFFE7C0
       mov       [r8],eax
       add       rcx,4
       add       r8,4
       add       r9d,0FFFFFFFE
M03_L60:
       cmp       rcx,rdx
       jbe       near ptr M03_L20
M03_L61:
       sub       edx,ecx
       add       edx,4
       test      edx,edx
       jle       near ptr M03_L69
M03_L62:
       movzx     eax,byte ptr [rcx]
       cmp       eax,7F
       ja        short M03_L64
       test      r9d,r9d
       je        near ptr M03_L34
       mov       [r8],ax
       inc       rcx
       add       r8,2
       dec       edx
M03_L63:
       dec       r9d
       jmp       near ptr M03_L66
M03_L64:
       add       eax,0FFFFFF3E
       cmp       al,1D
       ja        short M03_L65
       cmp       edx,2
       jl        near ptr M03_L70
       movzx     r10d,byte ptr [rcx+1]
       lea       ebx,[r10-80]
       movzx     ebx,bl
       cmp       ebx,3F
       jg        near ptr M03_L58
       test      r9d,r9d
       je        near ptr M03_L34
       shl       eax,6
       add       eax,r10d
       mov       [r8],ax
       add       rcx,2
       add       r8,2
       add       edx,0FFFFFFFE
       jmp       short M03_L63
M03_L65:
       cmp       al,2D
       ja        near ptr M03_L68
       cmp       edx,3
       jl        near ptr M03_L67
       movzx     r10d,byte ptr [rcx+1]
       movzx     ebx,byte ptr [rcx+2]
       lea       esi,[r10-80]
       movzx     esi,sil
       cmp       esi,3F
       jg        near ptr M03_L58
       lea       esi,[rbx-80]
       movzx     esi,sil
       cmp       esi,3F
       jg        near ptr M03_L58
       shl       eax,0C
       shl       r10d,6
       add       eax,r10d
       cmp       eax,20800
       jb        near ptr M03_L58
       add       eax,0FFFD2800
       cmp       eax,800
       jb        near ptr M03_L58
       test      r9d,r9d
       je        near ptr M03_L34
       add       ebx,eax
       add       ebx,0D780
       mov       [r8],bx
       add       rcx,3
       add       r8,2
       add       edx,0FFFFFFFD
       jmp       near ptr M03_L63
M03_L66:
       test      edx,edx
       jg        near ptr M03_L62
       jmp       near ptr M03_L69
M03_L67:
       cmp       edx,2
       jl        near ptr M03_L70
       movzx     edx,byte ptr [rcx+1]
       lea       r10d,[rdx-80]
       movzx     r10d,r10b
       cmp       r10d,3F
       jg        near ptr M03_L58
       shl       eax,6
       add       eax,edx
       cmp       eax,820
       jb        near ptr M03_L58
       add       eax,0FFFFF4A0
       cmp       eax,1F
       ja        short M03_L70
       jmp       near ptr M03_L58
M03_L68:
       cmp       al,32
       ja        near ptr M03_L58
       cmp       edx,2
       jl        short M03_L70
       movzx     r10d,byte ptr [rcx+1]
       lea       r9d,[r10-80]
       movzx     r9d,r9b
       cmp       r9d,3F
       jg        near ptr M03_L58
       shl       eax,6
       lea       eax,[rax+r10-0C10]
       cmp       eax,0FF
       ja        near ptr M03_L58
       cmp       edx,3
       jl        short M03_L70
       movzx     eax,byte ptr [rcx+2]
       add       eax,0FFFFFF80
       movzx     eax,al
       cmp       eax,3F
       jg        near ptr M03_L58
       cmp       edx,4
       jl        short M03_L70
       movzx     eax,byte ptr [rcx+3]
       add       eax,0FFFFFF80
       movzx     eax,al
       cmp       eax,3F
       jle       near ptr M03_L34
       jmp       near ptr M03_L58
M03_L69:
       xor       eax,eax
       jmp       short M03_L71
M03_L70:
       mov       eax,2
M03_L71:
       mov       r11,[rsp+40]
       mov       [r11],rcx
       mov       rcx,[rsp+48]
       mov       [rcx],r8
       vzeroupper
       pop       rbx
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 2535
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.MarshallersBenchmarks.SharpUtf8String_ConvertToManaged_256()
;         => SharpUtf8StringMarshaller.ConvertToManaged(_nativeUtf8Ptr256);
;            ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rbx,[rcx+48]
       test      rbx,rbx
       je        near ptr M00_L06
       mov       rcx,rbx
       call      qword ptr [7FFF5884D188]; System.SpanHelpers.IndexOfNullByte(Byte*)
       mov       esi,eax
       test      esi,esi
       jl        short M00_L02
       test      esi,esi
       je        short M00_L06
       lea       ecx,[rsi+1]
       cmp       ecx,800
       jge       short M00_L03
       movsxd    rdx,ecx
       mov       rcx,offset MT_System.Byte[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rdi,rax
M00_L00:
       test      rdi,rdi
       je        short M00_L04
       lea       rcx,[rdi+10]
       mov       r8d,[rdi+8]
M00_L01:
       cmp       esi,r8d
       ja        short M00_L05
       mov       r8d,esi
       mov       rdx,rbx
       call      qword ptr [7FFF58675818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       cmp       esi,[rdi+8]
       jae       short M00_L07
       mov       eax,esi
       mov       byte ptr [rdi+rax+10],0
       mov       rax,rdi
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M00_L02:
       call      qword ptr [7FFF58847D50]
       int       3
M00_L03:
       xor       edx,edx
       call      qword ptr [7FFF58A76568]
       mov       rdi,rax
       jmp       short M00_L00
M00_L04:
       xor       ecx,ecx
       xor       r8d,r8d
       jmp       short M00_L01
M00_L05:
       call      qword ptr [7FFF58A76658]
       int       3
M00_L06:
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       jmp       qword ptr [7FFF589F6EC8]
M00_L07:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 177
```
```assembly
; System.SpanHelpers.IndexOfNullByte(Byte*)
       push      rbx
       sub       rsp,20
       xor       ebx,ebx
       mov       eax,ecx
       and       eax,0F
       neg       eax
       add       eax,10
       and       eax,0F
       cmp       rax,8
       jae       near ptr M01_L08
M01_L00:
       cmp       rax,4
       jae       near ptr M01_L10
M01_L01:
       test      rax,rax
       jne       near ptr M01_L11
M01_L02:
       cmp       rbx,7FFFFFFF
       jae       near ptr M01_L20
       mov       eax,ecx
       lea       rdx,[rax+rbx]
       test      dl,1F
       je        short M01_L03
       vxorps    xmm0,xmm0,xmm0
       vpcmpeqb  xmm0,xmm0,[rcx+rbx]
       vpmovmskb edx,xmm0
       test      edx,edx
       jne       near ptr M01_L16
       add       rbx,10
M01_L03:
       add       rax,rbx
       test      al,3F
       jne       near ptr M01_L12
M01_L04:
       mov       eax,ebx
       neg       eax
       add       eax,7FFFFFFF
       and       eax,0FFFFFFC0
       cmp       rax,rbx
       jbe       near ptr M01_L13
       vmovups   zmm0,[rcx+rbx]
       vptestnmb k1,zmm0,zmm0
       kmovq     rdx,k1
       nop       dword ptr [rax]
       test      rdx,rdx
       jne       short M01_L06
       nop       dword ptr [rax]
M01_L05:
       add       rbx,40
       cmp       rax,rbx
       jbe       near ptr M01_L13
       vmovups   zmm0,[rcx+rbx]
       vptestnmb k1,zmm0,zmm0
       kmovq     rdx,k1
       test      rdx,rdx
       je        short M01_L05
M01_L06:
       xor       ecx,ecx
       tzcnt     rcx,rdx
       mov       eax,ecx
       add       eax,ebx
M01_L07:
       vzeroupper
       add       rsp,20
       pop       rbx
       ret
M01_L08:
       add       rax,0FFFFFFFFFFFFFFF8
       cmp       byte ptr [rcx+rbx],0
       je        near ptr M01_L21
       cmp       byte ptr [rcx+rbx+1],0
       je        near ptr M01_L22
       cmp       byte ptr [rcx+rbx+2],0
       je        near ptr M01_L23
       cmp       byte ptr [rcx+rbx+3],0
       je        near ptr M01_L24
       cmp       byte ptr [rcx+rbx+4],0
       je        near ptr M01_L25
       cmp       byte ptr [rcx+rbx+5],0
       je        near ptr M01_L26
       cmp       byte ptr [rcx+rbx+6],0
       je        near ptr M01_L27
       cmp       byte ptr [rcx+rbx+7],0
       je        near ptr M01_L28
       add       rbx,8
M01_L09:
       cmp       rax,8
       jae       short M01_L08
       jmp       near ptr M01_L00
M01_L10:
       add       rax,0FFFFFFFFFFFFFFFC
       cmp       byte ptr [rcx+rbx],0
       je        near ptr M01_L21
       cmp       byte ptr [rcx+rbx+1],0
       je        near ptr M01_L22
       cmp       byte ptr [rcx+rbx+2],0
       je        near ptr M01_L23
       cmp       byte ptr [rcx+rbx+3],0
       je        near ptr M01_L24
       add       rbx,4
       test      rax,rax
       je        near ptr M01_L02
M01_L11:
       dec       rax
       cmp       byte ptr [rcx+rbx],0
       je        near ptr M01_L21
       inc       rbx
       jmp       near ptr M01_L01
M01_L12:
       vxorps    ymm0,ymm0,ymm0
       vpcmpeqb  ymm0,ymm0,[rcx+rbx]
       vpmovmskb eax,ymm0
       test      eax,eax
       jne       near ptr M01_L17
       add       rbx,20
       jmp       near ptr M01_L04
M01_L13:
       mov       eax,ebx
       neg       eax
       add       eax,7FFFFFFF
       and       eax,0FFFFFFE0
       cmp       rax,rbx
       jbe       short M01_L14
       vxorps    ymm0,ymm0,ymm0
       vpcmpeqb  ymm0,ymm0,[rcx+rbx]
       vpmovmskb eax,ymm0
       test      eax,eax
       jne       short M01_L18
       add       rbx,20
M01_L14:
       mov       eax,ebx
       neg       eax
       add       eax,7FFFFFFF
       and       eax,0FFFFFFF0
       cmp       rax,rbx
       jbe       short M01_L15
       vxorps    xmm0,xmm0,xmm0
       vpcmpeqb  xmm0,xmm0,[rcx+rbx]
       vpmovmskb eax,xmm0
       test      eax,eax
       jne       short M01_L19
       add       rbx,10
M01_L15:
       cmp       rbx,7FFFFFFF
       jae       short M01_L20
       mov       rax,rbx
       neg       rax
       add       rax,7FFFFFFF
       jmp       near ptr M01_L09
M01_L16:
       xor       eax,eax
       tzcnt     eax,edx
       add       eax,ebx
       jmp       near ptr M01_L07
M01_L17:
       tzcnt     eax,eax
       add       eax,ebx
       jmp       near ptr M01_L07
M01_L18:
       xor       ecx,ecx
       tzcnt     ecx,eax
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M01_L07
M01_L19:
       xor       ecx,ecx
       tzcnt     ecx,eax
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M01_L07
M01_L20:
       call      qword ptr [7FFF58A76550]
       int       3
M01_L21:
       mov       eax,ebx
       jmp       near ptr M01_L07
M01_L22:
       lea       eax,[rbx+1]
       jmp       near ptr M01_L07
M01_L23:
       lea       eax,[rbx+2]
       jmp       near ptr M01_L07
M01_L24:
       lea       eax,[rbx+3]
       jmp       near ptr M01_L07
M01_L25:
       lea       eax,[rbx+4]
       jmp       near ptr M01_L07
M01_L26:
       lea       eax,[rbx+5]
       jmp       near ptr M01_L07
M01_L27:
       lea       eax,[rbx+6]
       jmp       near ptr M01_L07
M01_L28:
       lea       eax,[rbx+7]
       jmp       near ptr M01_L07
; Total bytes of code 659
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M02_L08
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M02_L08
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       jbe       near ptr M02_L05
       cmp       r8,40
       jbe       short M02_L02
       cmp       r8,800
       ja        near ptr M02_L09
       cmp       r8,100
       jb        short M02_L00
       mov       r9,rcx
       and       r9,3F
       neg       r9
       add       r9,40
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rdx,r9
       add       rcx,r9
       sub       r8,r9
M02_L00:
       mov       r9,r8
       shr       r9,6
       nop       word ptr [rax+rax]
M02_L01:
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M02_L01
       and       r8,3F
       cmp       r8,10
       jbe       short M02_L03
M02_L02:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       jbe       short M02_L03
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       jbe       short M02_L03
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
M02_L03:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
M02_L04:
       vzeroupper
       ret
M02_L05:
       test      r8b,18
       je        short M02_L06
       mov       rdx,[rdx]
       mov       [rcx],rdx
       mov       rcx,[rax-8]
       mov       [r10-8],rcx
       jmp       short M02_L04
M02_L06:
       test      r8b,4
       je        short M02_L07
       mov       edx,[rdx]
       mov       [rcx],edx
       mov       ecx,[rax-4]
       mov       [r10-4],ecx
       jmp       short M02_L04
M02_L07:
       test      r8,r8
       je        short M02_L04
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M02_L04
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       short M02_L04
M02_L08:
       cmp       rcx,rdx
       jne       short M02_L09
       cmp       [rdx],dl
       jmp       short M02_L04
M02_L09:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFF586766E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 309
```
```assembly
; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0A8
       lea       rbp,[rsp+0E0]
       mov       [rbp-40],rcx
       mov       [rbp-48],rdx
       mov       [rbp-0A8],rcx
       mov       [rbp-0B0],rdx
       mov       [rbp-0B8],r8
       lea       rcx,[rbp-0A0]
       call      qword ptr [7FFFB5489030]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rcx,[rbp-0A8]
       mov       rdx,[rbp-0B0]
       mov       r8,[rbp-0B8]
       call      qword ptr [rax]
       lea       rcx,[rbp-0A0]
       call      qword ptr [7FFFB5489038]; CORINFO_HELP_JIT_PINVOKE_END
       xor       eax,eax
       mov       [rbp-48],rax
       mov       [rbp-40],rax
       add       rsp,0A8
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 142
```
```assembly
; System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rbx,rdx
       call      qword ptr [7FFFB548EC68]
       mov       rsi,rax
       mov       rcx,rax
       call      qword ptr [7FFFB5489058]; Precode of System.RuntimeTypeHandle.GetRuntimeTypeFromHandle(IntPtr)
       mov       rdx,rax
       mov       rcx,rbx
       mov       r8d,1
       call      qword ptr [7FFFB549A5E8]
       mov       r8,rax
       test      r8,r8
       je        short M04_L00
       mov       rcx,rsi
       cmp       [r8],rcx
       je        short M04_L00
       mov       rdx,rax
       call      qword ptr [7FFFB5489090]; Precode of System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       mov       r8,rax
M04_L00:
       mov       rax,r8
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 88
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.MarshallersBenchmarks.BclUtf8StringMarshaller_ConvertToManaged_256()
;         => BclUtf8StringMarshaller.ConvertToManaged(_nativeUtf8Ptr256);
;            ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,70
       lea       rbp,[rsp+0A0]
       xor       eax,eax
       mov       [rbp-38],rax
       mov       rbx,[rcx+48]
       test      rbx,0FFFFFFFFFFFF0000
       je        near ptr M00_L04
       mov       rcx,rbx
       call      qword ptr [7FFF5887D188]; System.SpanHelpers.IndexOfNullByte(Byte*)
       mov       esi,eax
       mov       r8,1DD38C00108
       mov       rdi,[r8]
       test      rbx,rbx
       je        near ptr M00_L06
       test      esi,esi
       jl        near ptr M00_L07
       lea       r8,[rbp-40]
       lea       r9,[rbp-48]
       mov       rcx,rbx
       mov       edx,esi
       call      qword ptr [7FFF5898D848]; System.Text.Unicode.Utf8Utility.GetPointerToFirstInvalidByte(Byte*, Int32, Int32 ByRef, Int32 ByRef)
       mov       r9d,eax
       sub       r9d,ebx
       mov       r14d,r9d
       add       r14d,[rbp-40]
       cmp       r9d,esi
       jne       near ptr M00_L08
M00_L00:
       test      r14d,r14d
       je        near ptr M00_L02
       movsxd    rdx,r14d
       mov       rcx,offset MT_System.String
       call      00007FFFB83150F0
       mov       r15,rax
       cmp       [r15],r15b
       lea       rcx,[r15+0C]
       mov       [rbp-38],rcx
       mov       r13,[rbp-38]
       test      r13,r13
       je        near ptr M00_L09
       mov       ecx,esi
       or        ecx,r14d
       jl        near ptr M00_L10
       lea       rcx,[rbp-50]
       mov       [rsp+20],rcx
       lea       rcx,[rbp-58]
       mov       [rsp+28],rcx
       mov       rcx,rbx
       mov       edx,esi
       mov       r8,r13
       mov       r9d,r14d
       call      qword ptr [7FFF58874E70]; System.Text.Unicode.Utf8Utility.TranscodeToUtf16(Byte*, Int32, Char*, Int32, Byte* ByRef, Char* ByRef)
       mov       ecx,[rbp-50]
       sub       ecx,ebx
       mov       rdx,[rbp-58]
       sub       rdx,r13
       mov       r8,rdx
       shr       r8,3F
       add       rdx,r8
       sar       rdx,1
       cmp       ecx,esi
       jne       near ptr M00_L11
M00_L01:
       xor       ecx,ecx
       mov       [rbp-38],rcx
       jmp       short M00_L03
M00_L02:
       mov       r15,1DD241B0008
M00_L03:
       jmp       short M00_L05
M00_L04:
       xor       r15d,r15d
M00_L05:
       mov       rax,r15
       add       rsp,70
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L06:
       mov       ecx,0A
       mov       edx,31
       call      qword ptr [7FFF58AA61D8]
       int       3
M00_L07:
       mov       ecx,1B
       mov       edx,0D
       call      qword ptr [7FFF58A259F8]
       int       3
M00_L08:
       mov       rcx,rdi
       mov       rdx,rbx
       mov       r8d,esi
       call      qword ptr [7FFF58AA6A30]
       add       r14d,eax
       jns       near ptr M00_L00
       call      qword ptr [7FFF58AA6A48]
       int       3
M00_L09:
       mov       ecx,0E
       mov       edx,31
       call      qword ptr [7FFF58AA61D8]
       int       3
M00_L10:
       mov       ecx,10
       mov       edx,0D
       call      qword ptr [7FFF58A259F8]
       int       3
M00_L11:
       mov       [rsp+20],r14d
       mov       [rsp+28],ecx
       mov       [rsp+30],edx
       mov       dword ptr [rsp+38],1
       mov       rcx,rdi
       mov       rdx,rbx
       mov       r8d,esi
       mov       r9,r13
       call      qword ptr [7FFF58AA61F0]
       jmp       near ptr M00_L01
; Total bytes of code 444
```
```assembly
; System.SpanHelpers.IndexOfNullByte(Byte*)
       push      rbx
       sub       rsp,20
       xor       ebx,ebx
       mov       eax,ecx
       and       eax,0F
       neg       eax
       add       eax,10
       and       eax,0F
       cmp       rax,8
       jae       near ptr M01_L08
M01_L00:
       cmp       rax,4
       jae       near ptr M01_L10
M01_L01:
       test      rax,rax
       jne       near ptr M01_L11
M01_L02:
       cmp       rbx,7FFFFFFF
       jae       near ptr M01_L20
       mov       eax,ecx
       lea       rdx,[rax+rbx]
       test      dl,1F
       jne       near ptr M01_L12
M01_L03:
       add       rax,rbx
       test      al,3F
       je        short M01_L04
       vxorps    ymm0,ymm0,ymm0
       vpcmpeqb  ymm0,ymm0,[rcx+rbx]
       vpmovmskb edx,ymm0
       test      edx,edx
       jne       near ptr M01_L17
       add       rbx,20
M01_L04:
       mov       eax,ebx
       neg       eax
       add       eax,7FFFFFFF
       and       eax,0FFFFFFC0
       cmp       rax,rbx
       jbe       near ptr M01_L13
       vmovups   zmm0,[rcx+rbx]
       vptestnmb k1,zmm0,zmm0
       kmovq     rdx,k1
       test      rdx,rdx
       jne       short M01_L06
M01_L05:
       add       rbx,40
       cmp       rax,rbx
       jbe       near ptr M01_L13
       vmovups   zmm0,[rcx+rbx]
       vptestnmb k1,zmm0,zmm0
       kmovq     rdx,k1
       test      rdx,rdx
       je        short M01_L05
M01_L06:
       xor       ecx,ecx
       tzcnt     rcx,rdx
       mov       eax,ecx
       add       eax,ebx
M01_L07:
       vzeroupper
       add       rsp,20
       pop       rbx
       ret
M01_L08:
       add       rax,0FFFFFFFFFFFFFFF8
       cmp       byte ptr [rcx+rbx],0
       je        near ptr M01_L21
       cmp       byte ptr [rcx+rbx+1],0
       je        near ptr M01_L22
       cmp       byte ptr [rcx+rbx+2],0
       je        near ptr M01_L23
       cmp       byte ptr [rcx+rbx+3],0
       je        near ptr M01_L24
       cmp       byte ptr [rcx+rbx+4],0
       je        near ptr M01_L25
       cmp       byte ptr [rcx+rbx+5],0
       je        near ptr M01_L26
       cmp       byte ptr [rcx+rbx+6],0
       je        near ptr M01_L27
       cmp       byte ptr [rcx+rbx+7],0
       je        near ptr M01_L28
       add       rbx,8
M01_L09:
       cmp       rax,8
       jae       short M01_L08
       jmp       near ptr M01_L00
M01_L10:
       add       rax,0FFFFFFFFFFFFFFFC
       cmp       byte ptr [rcx+rbx],0
       je        near ptr M01_L21
       cmp       byte ptr [rcx+rbx+1],0
       je        near ptr M01_L22
       cmp       byte ptr [rcx+rbx+2],0
       je        near ptr M01_L23
       cmp       byte ptr [rcx+rbx+3],0
       je        near ptr M01_L24
       add       rbx,4
       test      rax,rax
       je        near ptr M01_L02
M01_L11:
       dec       rax
       cmp       byte ptr [rcx+rbx],0
       je        near ptr M01_L21
       inc       rbx
       jmp       near ptr M01_L01
M01_L12:
       vxorps    xmm0,xmm0,xmm0
       vpcmpeqb  xmm0,xmm0,[rcx+rbx]
       vpmovmskb edx,xmm0
       test      edx,edx
       jne       short M01_L16
       add       rbx,10
       jmp       near ptr M01_L03
M01_L13:
       mov       eax,ebx
       neg       eax
       add       eax,7FFFFFFF
       and       eax,0FFFFFFE0
       cmp       rax,rbx
       jbe       short M01_L14
       vxorps    ymm0,ymm0,ymm0
       vpcmpeqb  ymm0,ymm0,[rcx+rbx]
       vpmovmskb eax,ymm0
       test      eax,eax
       jne       short M01_L18
       add       rbx,20
M01_L14:
       mov       eax,ebx
       neg       eax
       add       eax,7FFFFFFF
       and       eax,0FFFFFFF0
       cmp       rax,rbx
       jbe       short M01_L15
       vxorps    xmm0,xmm0,xmm0
       vpcmpeqb  xmm0,xmm0,[rcx+rbx]
       vpmovmskb eax,xmm0
       test      eax,eax
       jne       short M01_L19
       add       rbx,10
M01_L15:
       cmp       rbx,7FFFFFFF
       jae       short M01_L20
       mov       rax,rbx
       neg       rax
       add       rax,7FFFFFFF
       jmp       near ptr M01_L09
M01_L16:
       xor       eax,eax
       tzcnt     eax,edx
       add       eax,ebx
       jmp       near ptr M01_L07
M01_L17:
       xor       ecx,ecx
       tzcnt     ecx,edx
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M01_L07
M01_L18:
       xor       ecx,ecx
       tzcnt     ecx,eax
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M01_L07
M01_L19:
       xor       ecx,ecx
       tzcnt     ecx,eax
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M01_L07
M01_L20:
       call      qword ptr [7FFF58AA6AA8]
       int       3
M01_L21:
       mov       eax,ebx
       jmp       near ptr M01_L07
M01_L22:
       lea       eax,[rbx+1]
       jmp       near ptr M01_L07
M01_L23:
       lea       eax,[rbx+2]
       jmp       near ptr M01_L07
M01_L24:
       lea       eax,[rbx+3]
       jmp       near ptr M01_L07
M01_L25:
       lea       eax,[rbx+4]
       jmp       near ptr M01_L07
M01_L26:
       lea       eax,[rbx+5]
       jmp       near ptr M01_L07
M01_L27:
       lea       eax,[rbx+6]
       jmp       near ptr M01_L07
M01_L28:
       lea       eax,[rbx+7]
       jmp       near ptr M01_L07
; Total bytes of code 652
```
```assembly
; System.Text.Unicode.Utf8Utility.GetPointerToFirstInvalidByte(Byte*, Int32, Int32 ByRef, Int32 ByRef)
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       mov       rax,rcx
       mov       r10d,edx
       mov       r11,rax
       cmp       r10,80
       jb        near ptr M02_L09
       vmovups   zmm0,[rax]
       vpmovb2m  k1,zmm0
       kmovq     rbx,k1
       test      rbx,rbx
       jne       short M02_L02
       lea       rbx,[r11+r10-40]
       add       r11,40
       mov       rax,r11
       and       rax,0FFFFFFFFFFFFFFC0
       vmovdqa32 zmm0,[rax]
       vpmovb2m  k1,zmm0
       kmovq     r11,k1
       test      r11,r11
       jne       short M02_L01
M02_L00:
       add       rax,40
       cmp       rax,rbx
       ja        short M02_L01
       vmovdqa32 zmm0,[rax]
       vpmovb2m  k1,zmm0
       kmovq     r11,k1
       test      r11,r11
       je        short M02_L00
M02_L01:
       sub       r10,rax
       add       r10,rcx
M02_L02:
       cmp       r10,8
       jb        short M02_L04
M02_L03:
       mov       r11d,[rax]
       mov       ebx,[rax+4]
       mov       esi,r11d
       or        esi,ebx
       test      esi,80808080
       jne       near ptr M02_L13
       add       rax,8
       add       r10,0FFFFFFFFFFFFFFF8
       cmp       r10,8
       jae       short M02_L03
M02_L04:
       test      r10b,4
       je        short M02_L05
       mov       r11d,[rax]
       test      r11d,80808080
       jne       near ptr M02_L14
       add       rax,4
M02_L05:
       test      r10b,2
       je        short M02_L06
       movzx     r11d,word ptr [rax]
       test      r11d,80808080
       jne       near ptr M02_L14
       add       rax,2
M02_L06:
       test      r10b,1
       je        short M02_L07
       lea       r11,[rax+1]
       cmp       byte ptr [rax],0
       cmovge    rax,r11
M02_L07:
       sub       rax,rcx
       add       rcx,rax
       sub       edx,eax
       jne       near ptr M02_L16
       xor       edx,edx
       mov       [r8],edx
       mov       [r9],edx
M02_L08:
       mov       rax,rcx
       vzeroupper
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M02_L09:
       cmp       r10,40
       jae       short M02_L11
       cmp       r10,20
       jb        near ptr M02_L02
       vmovups   xmm0,[rax]
       vptest    xmm0,xmmword ptr [7FFF5871E900]
       jne       near ptr M02_L02
       lea       rbx,[r11+r10-10]
       lea       rax,[r11+10]
       and       rax,0FFFFFFFFFFFFFFF0
       vmovdqa   xmm0,xmmword ptr [rax]
       vptest    xmm0,xmmword ptr [7FFF5871E900]
       jne       near ptr M02_L01
M02_L10:
       add       rax,10
       cmp       rax,rbx
       ja        near ptr M02_L01
       vmovdqa   xmm0,xmmword ptr [rax]
       vptest    xmm0,xmmword ptr [7FFF5871E900]
       jne       near ptr M02_L01
       jmp       short M02_L10
M02_L11:
       vmovups   ymm0,[rax]
       vpmovmskb ebx,ymm0
       test      ebx,ebx
       jne       near ptr M02_L02
       lea       rbx,[r11+r10-20]
       lea       rax,[r11+20]
       and       rax,0FFFFFFFFFFFFFFE0
       vmovdqa   ymm0,ymmword ptr [rax]
       vpmovmskb r11d,ymm0
       test      r11d,r11d
       jne       near ptr M02_L01
M02_L12:
       add       rax,20
       cmp       rax,rbx
       ja        near ptr M02_L01
       vmovdqa   ymm0,ymmword ptr [rax]
       vpmovmskb r11d,ymm0
       test      r11d,r11d
       jne       near ptr M02_L01
       jmp       short M02_L12
M02_L13:
       test      r11d,80808080
       je        short M02_L15
M02_L14:
       and       r11d,80808080
       xor       r10d,r10d
       tzcnt     r10d,r11d
       shr       r10d,3
       add       rax,r10
       jmp       near ptr M02_L07
M02_L15:
       mov       r11d,ebx
       add       rax,4
       jmp       short M02_L14
M02_L16:
       xor       eax,eax
       xor       r10d,r10d
       cmp       edx,4
       jl        near ptr M02_L44
       mov       edx,edx
       lea       rdx,[rcx+rdx-4]
       cmp       rcx,rdx
       ja        near ptr M02_L43
M02_L17:
       mov       r11d,[rcx]
       jmp       near ptr M02_L38
M02_L18:
       add       rcx,4
       mov       r11,rdx
       sub       r11,rcx
       cmp       r11,10
       jl        near ptr M02_L40
       mov       r11d,[rcx]
       test      r11d,80808080
       jne       short M02_L21
       add       rcx,4
       and       rcx,0FFFFFFFFFFFFFFFC
       lea       r11,[rdx-0C]
M02_L19:
       vmovups   xmm0,[rcx]
       vpmovmskb ebx,xmm0
       test      ebx,ebx
       jne       short M02_L20
       add       rcx,10
       cmp       rcx,r11
       jbe       short M02_L19
       jmp       near ptr M02_L40
M02_L20:
       xor       r11d,r11d
       tzcnt     r11d,ebx
       add       rcx,r11
       cmp       rcx,rdx
       ja        near ptr M02_L43
       jmp       near ptr M02_L29
M02_L21:
       and       r11d,80808080
       tzcnt     r11d,r11d
       shr       r11d,3
       add       rcx,r11
       cmp       rdx,rcx
       jb        near ptr M02_L43
       jmp       near ptr M02_L29
M02_L22:
       cmp       r11b,2
       jb        near ptr M02_L52
       jmp       short M02_L25
M02_L23:
       dec       eax
       test      r11d,800000
       je        short M02_L27
       jmp       short M02_L26
M02_L24:
       add       rcx,4
       add       eax,0FFFFFFFE
       cmp       rcx,rdx
       ja        near ptr M02_L43
       mov       r11d,[rcx]
       mov       ebx,r11d
       and       ebx,0C0FF
       add       ebx,0FFFF7F3E
       cmp       ebx,1D
       ja        near ptr M02_L38
M02_L25:
       mov       ebx,r11d
       and       ebx,0C0FF0000
       add       ebx,7F3E0000
       cmp       ebx,1D0000
       jbe       short M02_L24
       jmp       short M02_L23
M02_L26:
       add       rcx,2
       jmp       near ptr M02_L40
M02_L27:
       test      r11d,r11d
       jge       short M02_L28
       add       rcx,3
       cmp       rcx,rdx
       ja        near ptr M02_L40
       jmp       short M02_L29
M02_L28:
       add       rcx,4
       jmp       near ptr M02_L40
M02_L29:
       mov       r11d,[rcx]
       add       r11d,0FFFF7F40
       test      r11d,0C0E0
       je        near ptr M02_L22
       add       r11d,0FF7FFFE0
       test      r11d,0C0C0F0
       jne       near ptr M02_L42
       jmp       near ptr M02_L39
M02_L30:
       lea       ebx,[r11-200D]
       test      ebx,200F
       je        near ptr M02_L52
M02_L31:
       sar       r11d,1F
       movsxd    r11,r11d
       lea       rcx,[rcx+r11+4]
       add       eax,0FFFFFFFE
M02_L32:
       mov       r11,rdx
       sub       r11,rcx
       cmp       r11,5
       jl        near ptr M02_L37
       mov       r11,[rcx]
       mov       ebx,r11d
       mov       rsi,0C0F0C0C0F0C0C0F0
       and       rsi,r11
       mov       rdi,80E08080E08080E0
       cmp       rsi,rdi
       jne       near ptr M02_L34
       cmp       byte ptr [rcx+8],0C0
       jge       near ptr M02_L34
       test      r11d,200F
       je        near ptr M02_L52
       lea       esi,[r11-200D]
       test      esi,200F
       je        near ptr M02_L52
       shr       r11,18
       test      r11d,200F
       je        short M02_L33
       mov       ebp,ebx
       mov       rbx,r11
       mov       r11d,ebp
       lea       esi,[rbx-200D]
       test      esi,200F
       je        near ptr M02_L31
       shr       rbx,18
       test      ebx,200F
       je        near ptr M02_L31
       add       ebx,0FFFFDFF3
       test      ebx,200F
       je        near ptr M02_L31
       add       rcx,9
       add       eax,0FFFFFFFA
       jmp       near ptr M02_L32
M02_L33:
       mov       r11d,ebx
       jmp       near ptr M02_L31
M02_L34:
       mov       rsi,0C0C0F0C0C0F0
       and       rsi,r11
       mov       rdi,8080E08080E0
       cmp       rsi,rdi
       jne       short M02_L36
       test      r11d,200F
       je        near ptr M02_L52
       lea       esi,[r11-200D]
       test      esi,200F
       je        near ptr M02_L52
       shr       r11,18
       test      r11d,200F
       je        short M02_L35
       mov       ebp,ebx
       mov       rbx,r11
       mov       r11d,ebp
       add       ebx,0FFFFDFF3
       test      ebx,200F
       je        near ptr M02_L31
       jmp       short M02_L41
M02_L35:
       mov       r11d,ebx
       jmp       near ptr M02_L31
M02_L36:
       lea       r11d,[rbx-8080E0]
       test      r11d,0C0C0F0
       mov       r11d,ebx
       je        short M02_L39
       jmp       short M02_L38
M02_L37:
       cmp       rcx,rdx
       ja        near ptr M02_L43
       mov       ebx,[rcx]
       lea       r11d,[rbx-8080E0]
       test      r11d,0C0C0F0
       mov       r11d,ebx
       je        short M02_L39
M02_L38:
       test      r11d,80808080
       jne       near ptr M02_L21
       jmp       near ptr M02_L18
M02_L39:
       test      r11d,200F
       je        near ptr M02_L52
       jmp       near ptr M02_L30
M02_L40:
       cmp       rcx,rdx
       jbe       near ptr M02_L17
       jmp       short M02_L43
M02_L41:
       add       rcx,6
       add       eax,0FFFFFFFC
       jmp       short M02_L40
M02_L42:
       and       r11d,0C0C0FFFF
       cmp       r11d,80003FFF
       jg        near ptr M02_L52
       ror       r11d,8
       add       r11d,0EF7FFFF0
       cmp       r11d,3FFFFFF
       ja        near ptr M02_L52
       add       rcx,4
       add       eax,0FFFFFFFE
       dec       r10d
       jmp       short M02_L40
M02_L43:
       sub       rdx,rcx
       add       rdx,4
       jmp       near ptr M02_L51
M02_L44:
       mov       edx,edx
       test      rdx,rdx
       je        near ptr M02_L52
M02_L45:
       movzx     r11d,byte ptr [rcx]
       cmp       r11d,80
       jae       short M02_L46
       inc       rcx
       dec       rdx
       jmp       near ptr M02_L51
M02_L46:
       cmp       rdx,2
       jb        near ptr M02_L52
       movzx     ebx,byte ptr [rcx+1]
       cmp       r11d,0E0
       jae       short M02_L47
       cmp       r11d,0C2
       jb        near ptr M02_L52
       add       ebx,0FFFFFF80
       movzx     r11d,bl
       cmp       r11d,3F
       jg        short M02_L52
       add       rcx,2
       dec       eax
       add       rdx,0FFFFFFFFFFFFFFFE
       jmp       short M02_L51
M02_L47:
       cmp       rdx,3
       jb        short M02_L52
       cmp       r11d,0F0
       jae       short M02_L52
       cmp       r11d,0E0
       jne       short M02_L48
       lea       r11d,[rbx-0A0]
       cmp       r11d,1F
       jbe       short M02_L50
       jmp       short M02_L52
M02_L48:
       cmp       r11d,0ED
       jne       short M02_L49
       lea       r11d,[rbx-80]
       cmp       r11d,1F
       jbe       short M02_L50
       jmp       short M02_L52
M02_L49:
       lea       r11d,[rbx-80]
       movzx     r11d,r11b
       cmp       r11d,3F
       jg        short M02_L52
M02_L50:
       cmp       byte ptr [rcx+2],0C0
       jge       short M02_L52
       add       rcx,3
       add       eax,0FFFFFFFE
       add       rdx,0FFFFFFFFFFFFFFFD
M02_L51:
       test      rdx,rdx
       jne       near ptr M02_L45
M02_L52:
       mov       [r8],eax
       mov       [r9],r10d
       jmp       near ptr M02_L08
; Total bytes of code 1552
```
```assembly
; System.Text.Unicode.Utf8Utility.TranscodeToUtf16(Byte*, Int32, Char*, Int32, Byte* ByRef, Char* ByRef)
       push      rdi
       push      rsi
       push      rbx
       cmp       edx,r9d
       mov       eax,r9d
       cmovle    eax,edx
       xor       r10d,r10d
       cmp       rax,10
       jb        near ptr M03_L02
       cmp       rax,40
       jb        near ptr M03_L08
       lea       r11,[rax-40]
       vmovups   zmm0,[rcx]
       vbroadcastss zmm1,dword ptr [7FFF5871D8C0]
       vptestmd  k1,zmm0,zmm1
       kortestw  k1,k1
       xchg      ax,ax
       jne       near ptr M03_L02
       vmovaps   zmm2,zmm0
       vpmovzxbw zmm2,ymm2
       vextracti32x8 ymm0,zmm0,1
       vpmovzxbw zmm0,ymm0
       vmovups   [r8],zmm2
       vmovups   [r8+40],zmm0
       lea       rbx,[r8+80]
       test      bl,1
       jne       near ptr M03_L04
       and       rbx,0FFFFFFFFFFFFFFC0
       mov       r10,rbx
       sub       r10,r8
       shr       r10,1
M03_L00:
       cmp       r10,r11
       ja        short M03_L02
M03_L01:
       vmovups   zmm0,[rcx+r10]
       vptestmd  k1,zmm0,zmm1
       kortestw  k1,k1
       xchg      ax,ax
       jne       short M03_L02
       vmovaps   zmm2,zmm0
       vpmovzxbw zmm2,ymm2
       vextracti32x8 ymm0,zmm0,1
       vpmovzxbw zmm0,ymm0
       vmovups   [rbx],zmm2
       vmovups   [rbx+40],zmm0
       add       r10,40
       add       rbx,80
       cmp       r10,r11
       jbe       short M03_L01
M03_L02:
       sub       rax,r10
       cmp       rax,4
       jb        short M03_L05
       lea       r11,[r10+rax-4]
       mov       ebx,[rcx+r10]
       test      ebx,80808080
       jne       near ptr M03_L17
       nop       word ptr [rax+rax]
M03_L03:
       lea       rsi,[r8+r10*2]
       vmovd     xmm0,ebx
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [rsi],xmm0
       add       r10,4
       cmp       r10,r11
       ja        short M03_L05
       mov       ebx,[rcx+r10]
       test      ebx,80808080
       jne       near ptr M03_L17
       jmp       short M03_L03
M03_L04:
       mov       r10d,40
       jmp       near ptr M03_L00
M03_L05:
       test      al,2
       je        short M03_L06
       movzx     ebx,word ptr [rcx+r10]
       test      ebx,80808080
       jne       near ptr M03_L17
       movzx     r11d,bl
       mov       [r8+r10*2],r11w
       shr       ebx,8
       mov       [r8+r10*2+2],bx
       add       r10,2
M03_L06:
       test      al,1
       jne       near ptr M03_L16
M03_L07:
       add       rcx,r10
       lea       r8,[r8+r10*2]
       cmp       r10d,edx
       jne       near ptr M03_L18
       mov       r11,[rsp+40]
       mov       [r11],rcx
       mov       rax,[rsp+48]
       mov       [rax],r8
       xor       eax,eax
       vzeroupper
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M03_L08:
       cmp       rax,20
       jb        near ptr M03_L12
       lea       r11,[rax-20]
       vmovups   ymm0,[rcx]
       vptest    ymm0,ymmword ptr [7FFF5871D8E0]
       jne       near ptr M03_L02
       vmovaps   ymm1,ymm0
       vpmovzxbw ymm1,xmm1
       vextracti128 xmm0,ymm0,1
       vpmovzxbw ymm0,xmm0
       vmovups   [r8],ymm1
       vmovups   [r8+20],ymm0
       lea       rbx,[r8+40]
       test      bl,1
       jne       short M03_L09
       and       rbx,0FFFFFFFFFFFFFFE0
       mov       r10,rbx
       sub       r10,r8
       shr       r10,1
       jmp       short M03_L11
M03_L09:
       mov       r10d,20
       cmp       r10,r11
       ja        near ptr M03_L02
M03_L10:
       vmovups   ymm0,[rcx+r10]
       vptest    ymm0,ymmword ptr [7FFF5871D8E0]
       jne       near ptr M03_L02
       vmovaps   ymm1,ymm0
       vpmovzxbw ymm1,xmm1
       vextracti128 xmm0,ymm0,1
       vpmovzxbw ymm0,xmm0
       vmovups   [rbx],ymm1
       vmovups   [rbx+20],ymm0
       add       r10,20
       add       rbx,40
M03_L11:
       cmp       r10,r11
       jbe       short M03_L10
       jmp       near ptr M03_L02
M03_L12:
       lea       r11,[rax-10]
       vmovups   xmm0,[rcx]
       vptest    xmm0,xmmword ptr [7FFF5871D8E0]
       jne       near ptr M03_L02
       vpmovzxbw xmm1,xmm0
       vpsrldq   xmm0,xmm0,8
       vpmovzxbw xmm0,xmm0
       vmovups   [r8],xmm1
       vmovups   [r8+10],xmm0
       lea       rbx,[r8+20]
       test      bl,1
       jne       short M03_L13
       and       rbx,0FFFFFFFFFFFFFFF0
       mov       r10,rbx
       sub       r10,r8
       shr       r10,1
       jmp       short M03_L15
M03_L13:
       mov       r10d,10
       cmp       r10,r11
       ja        near ptr M03_L02
M03_L14:
       vmovups   xmm0,[rcx+r10]
       vptest    xmm0,xmmword ptr [7FFF5871D8E0]
       jne       near ptr M03_L02
       vpmovzxbw xmm1,xmm0
       vpsrldq   xmm0,xmm0,8
       vpmovzxbw xmm0,xmm0
       vmovups   [rbx],xmm1
       vmovups   [rbx+10],xmm0
       add       r10,10
       add       rbx,20
M03_L15:
       cmp       r10,r11
       jbe       short M03_L14
       jmp       near ptr M03_L02
M03_L16:
       movzx     ebx,byte ptr [rcx+r10]
       test      bl,80
       jne       near ptr M03_L07
       mov       [r8+r10*2],bx
       inc       r10
       jmp       near ptr M03_L07
M03_L17:
       movzx     eax,bl
       test      al,80
       jne       near ptr M03_L07
       movzx     eax,bl
       mov       [r8+r10*2],ax
       inc       r10
       shr       ebx,8
       jmp       short M03_L17
M03_L18:
       sub       edx,r10d
       sub       r9d,r10d
       cmp       edx,4
       jl        near ptr M03_L65
       lea       rdx,[rcx+rdx-4]
M03_L19:
       mov       eax,[rcx]
       jmp       near ptr M03_L53
M03_L20:
       cmp       r9d,4
       jl        near ptr M03_L60
       vmovd     xmm0,eax
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       add       rcx,4
       add       r8,8
       add       r9d,0FFFFFFFC
       mov       r10d,edx
       sub       r10d,ecx
       add       r10d,4
       cmp       r10d,r9d
       jbe       short M03_L21
       mov       r10d,r9d
M03_L21:
       shr       r10d,3
       xor       ebx,ebx
       jmp       short M03_L23
M03_L22:
       mov       eax,[rcx]
       mov       esi,[rcx+4]
       mov       edi,eax
       or        edi,esi
       test      edi,80808080
       jne       short M03_L24
       add       rcx,8
       vmovd     xmm0,eax
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       vmovd     xmm0,esi
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8+8],xmm0
       add       r8,10
       inc       ebx
M03_L23:
       cmp       ebx,r10d
       jb        short M03_L22
       jmp       near ptr M03_L55
M03_L24:
       test      eax,80808080
       jne       short M03_L25
       vmovd     xmm0,eax
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       mov       eax,esi
       add       rcx,4
       add       r8,8
       add       r9d,0FFFFFFFC
M03_L25:
       lea       r10d,[rbx*8]
       sub       r9d,r10d
M03_L26:
       test      al,80
       jne       short M03_L27
       cmp       r9d,3
       jl        short M03_L30
       jmp       short M03_L28
M03_L27:
       lea       r10d,[rax-80C0]
       test      r10d,0C0E0
       je        near ptr M03_L35
       jmp       near ptr M03_L34
M03_L28:
       mov       r10d,1
       movzx     ebx,al
       mov       [r8],bx
       test      eax,8000
       jne       short M03_L29
       mov       r10d,2
       mov       ebx,eax
       shr       ebx,8
       movzx     esi,bl
       mov       [r8+2],si
       test      eax,800000
       jne       short M03_L29
       mov       r10d,3
       shr       ebx,8
       movzx     eax,bl
       mov       [r8+4],ax
M03_L29:
       add       rcx,r10
       lea       r8,[r8+r10*2]
       sub       r9d,r10d
       jmp       short M03_L31
M03_L30:
       test      r9d,r9d
       je        short M03_L33
       inc       rcx
       mov       r10,r8
       lea       r8,[r10+2]
       movzx     ebx,al
       mov       [r10],bx
       dec       r9d
       test      eax,8000
       jne       short M03_L31
       test      r9d,r9d
       je        short M03_L33
       jmp       short M03_L32
M03_L31:
       cmp       rcx,rdx
       ja        near ptr M03_L60
       jmp       near ptr M03_L43
M03_L32:
       inc       rcx
       mov       r9d,eax
       shr       r9d,8
       mov       r10,r8
       lea       r8,[r10+2]
       movzx     r9d,r9b
       mov       [r10],r9w
       test      eax,800000
       je        short M03_L33
       xor       r9d,r9d
       jmp       short M03_L31
M03_L33:
       mov       eax,1
       jmp       near ptr M03_L70
M03_L34:
       lea       r10d,[rax-8080E0]
       test      r10d,0C0C0F0
       je        near ptr M03_L54
       jmp       near ptr M03_L45
M03_L35:
       cmp       al,0C2
       jb        near ptr M03_L57
       jmp       near ptr M03_L38
M03_L36:
       mov       r10d,eax
       shr       r10d,8
       movzx     r10d,r10b
       movzx     ebx,al
       shl       ebx,6
       lea       r10d,[r10+rbx-3080]
       test      eax,800000
       je        near ptr M03_L40
       jmp       short M03_L39
M03_L37:
       cmp       r9d,2
       jl        near ptr M03_L60
       mov       r10d,eax
       and       r10d,3F003F00
       shr       r10d,8
       and       eax,1F001F
       shl       eax,6
       or        eax,r10d
       mov       [r8],eax
       add       rcx,4
       add       r8,4
       add       r9d,0FFFFFFFE
       cmp       rcx,rdx
       ja        near ptr M03_L60
       mov       eax,[rcx]
       mov       r10d,eax
       and       r10d,0C0FF
       add       r10d,0FFFF7F3E
       cmp       r10d,1D
       ja        near ptr M03_L53
M03_L38:
       mov       r10d,eax
       and       r10d,0C0FF0000
       add       r10d,7F3E0000
       cmp       r10d,1D0000
       jbe       short M03_L37
       jmp       near ptr M03_L36
M03_L39:
       test      r9d,r9d
       je        near ptr M03_L60
       jmp       short M03_L44
M03_L40:
       test      eax,eax
       jge       short M03_L41
       cmp       r9d,2
       jl        near ptr M03_L60
       jmp       short M03_L42
M03_L41:
       cmp       r9d,3
       jl        near ptr M03_L60
       jmp       near ptr M03_L56
M03_L42:
       mov       [r8],r10w
       shr       eax,10
       movzx     r10d,al
       mov       [r8+2],r10w
       add       rcx,3
       add       r8,4
       add       r9d,0FFFFFFFE
       cmp       rdx,rcx
       jb        near ptr M03_L60
M03_L43:
       mov       eax,[rcx]
       jmp       near ptr M03_L27
M03_L44:
       mov       [r8],r10w
       add       rcx,2
       add       r8,2
       dec       r9d
       cmp       rdx,rcx
       jb        near ptr M03_L60
       mov       eax,[rcx]
       jmp       near ptr M03_L34
M03_L45:
       lea       r10d,[rax+7F7F7F10]
       test      r10d,0C0C0C0F8
       je        near ptr M03_L58
       jmp       near ptr M03_L57
M03_L46:
       lea       r10d,[rax-200D]
       test      r10d,200F
       je        near ptr M03_L57
       test      r9d,r9d
       je        near ptr M03_L33
       lea       r10d,[rax+20000000]
       test      r10d,0F0000000
       jne       short M03_L47
       cmp       r9d,1
       jle       short M03_L47
       mov       r10,rdx
       sub       r10,rcx
       cmp       r10,3
       jl        short M03_L47
       mov       r10d,[rcx+3]
       lea       ebx,[r10-8080E0]
       test      ebx,0C0C0F0
       jne       short M03_L47
       test      r10d,200F
       jne       short M03_L48
M03_L47:
       mov       r10d,eax
       and       r10d,3F0000
       shr       r10d,10
       mov       ebx,eax
       and       ebx,3F00
       shr       ebx,2
       or        r10d,ebx
       mov       ebx,eax
       and       ebx,0F
       shl       ebx,0C
       or        r10d,ebx
       mov       [r8],r10w
       add       rcx,3
       add       r8,2
       dec       r9d
       jmp       short M03_L49
M03_L48:
       lea       ebx,[r10-200D]
       test      ebx,200F
       je        short M03_L47
       mov       ebx,eax
       and       ebx,3F0000
       shr       ebx,10
       mov       esi,eax
       and       esi,3F00
       shr       esi,2
       or        ebx,esi
       mov       esi,eax
       and       esi,0F
       shl       esi,0C
       or        ebx,esi
       mov       [r8],bx
       mov       ebx,r10d
       and       ebx,3F0000
       shr       ebx,10
       mov       esi,r10d
       and       esi,3F00
       shr       esi,2
       or        ebx,esi
       and       r10d,0F
       shl       r10d,0C
       or        r10d,ebx
       mov       [r8+2],r10w
       add       rcx,6
       add       r8,4
       add       r9d,0FFFFFFFE
M03_L49:
       test      eax,eax
       jl        short M03_L50
       test      r9d,r9d
       je        near ptr M03_L33
       jmp       short M03_L51
M03_L50:
       cmp       rcx,rdx
       ja        near ptr M03_L60
       jmp       short M03_L52
M03_L51:
       shr       eax,18
       mov       [r8],ax
       inc       rcx
       add       r8,2
       dec       r9d
       jmp       short M03_L50
M03_L52:
       mov       eax,[rcx]
       lea       r10d,[rax-8080E0]
       test      r10d,0C0C0F0
       je        short M03_L54
M03_L53:
       test      eax,80808080
       jne       near ptr M03_L26
       jmp       near ptr M03_L20
M03_L54:
       test      eax,200F
       je        short M03_L57
       jmp       near ptr M03_L46
M03_L55:
       lea       eax,[rbx*8]
       sub       r9d,eax
       jmp       near ptr M03_L59
M03_L56:
       mov       [r8],r10w
       shr       eax,10
       movzx     r10d,al
       mov       [r8+2],r10w
       shr       eax,8
       mov       [r8+4],ax
       add       rcx,4
       add       r8,6
       add       r9d,0FFFFFFFD
       jmp       near ptr M03_L59
M03_L57:
       mov       eax,3
       jmp       near ptr M03_L70
M03_L58:
       movzx     r10d,ax
       ror       r10d,8
       add       r10d,0FFFFF70
       cmp       r10d,3FFFFFF
       ja        short M03_L57
       cmp       r9d,2
       jl        near ptr M03_L33
       movzx     r10d,al
       shl       r10d,8
       mov       ebx,eax
       and       ebx,3F00
       shr       ebx,6
       or        r10d,ebx
       mov       ebx,eax
       and       ebx,300000
       shr       ebx,14
       or        r10d,ebx
       mov       ebx,eax
       and       ebx,3F000000
       shr       ebx,8
       or        r10d,ebx
       and       eax,0F0000
       shl       eax,6
       or        eax,r10d
       add       eax,0DBFFE7C0
       mov       [r8],eax
       add       rcx,4
       add       r8,4
       add       r9d,0FFFFFFFE
M03_L59:
       cmp       rcx,rdx
       jbe       near ptr M03_L19
M03_L60:
       sub       edx,ecx
       add       edx,4
       test      edx,edx
       jle       near ptr M03_L68
M03_L61:
       movzx     eax,byte ptr [rcx]
       cmp       eax,7F
       ja        short M03_L63
       test      r9d,r9d
       je        near ptr M03_L33
       mov       [r8],ax
       inc       rcx
       add       r8,2
       dec       edx
M03_L62:
       dec       r9d
       jmp       near ptr M03_L65
M03_L63:
       add       eax,0FFFFFF3E
       cmp       al,1D
       ja        short M03_L64
       cmp       edx,2
       jl        near ptr M03_L69
       movzx     r10d,byte ptr [rcx+1]
       lea       ebx,[r10-80]
       movzx     ebx,bl
       cmp       ebx,3F
       jg        near ptr M03_L57
       test      r9d,r9d
       je        near ptr M03_L33
       shl       eax,6
       add       eax,r10d
       mov       [r8],ax
       add       rcx,2
       add       r8,2
       add       edx,0FFFFFFFE
       jmp       short M03_L62
M03_L64:
       cmp       al,2D
       ja        near ptr M03_L67
       cmp       edx,3
       jl        near ptr M03_L66
       movzx     r10d,byte ptr [rcx+1]
       movzx     ebx,byte ptr [rcx+2]
       lea       esi,[r10-80]
       movzx     esi,sil
       cmp       esi,3F
       jg        near ptr M03_L57
       lea       esi,[rbx-80]
       movzx     esi,sil
       cmp       esi,3F
       jg        near ptr M03_L57
       shl       eax,0C
       shl       r10d,6
       add       eax,r10d
       cmp       eax,20800
       jb        near ptr M03_L57
       add       eax,0FFFD2800
       cmp       eax,800
       jb        near ptr M03_L57
       test      r9d,r9d
       je        near ptr M03_L33
       add       ebx,eax
       add       ebx,0D780
       mov       [r8],bx
       add       rcx,3
       add       r8,2
       add       edx,0FFFFFFFD
       jmp       near ptr M03_L62
M03_L65:
       test      edx,edx
       jg        near ptr M03_L61
       jmp       near ptr M03_L68
M03_L66:
       cmp       edx,2
       jl        near ptr M03_L69
       movzx     edx,byte ptr [rcx+1]
       lea       r10d,[rdx-80]
       movzx     r10d,r10b
       cmp       r10d,3F
       jg        near ptr M03_L57
       shl       eax,6
       add       eax,edx
       cmp       eax,820
       jb        near ptr M03_L57
       add       eax,0FFFFF4A0
       cmp       eax,1F
       ja        short M03_L69
       jmp       near ptr M03_L57
M03_L67:
       cmp       al,32
       ja        near ptr M03_L57
       cmp       edx,2
       jl        short M03_L69
       movzx     r10d,byte ptr [rcx+1]
       lea       r9d,[r10-80]
       movzx     r9d,r9b
       cmp       r9d,3F
       jg        near ptr M03_L57
       shl       eax,6
       lea       eax,[rax+r10-0C10]
       cmp       eax,0FF
       ja        near ptr M03_L57
       cmp       edx,3
       jl        short M03_L69
       movzx     eax,byte ptr [rcx+2]
       add       eax,0FFFFFF80
       movzx     eax,al
       cmp       eax,3F
       jg        near ptr M03_L57
       cmp       edx,4
       jl        short M03_L69
       movzx     eax,byte ptr [rcx+3]
       add       eax,0FFFFFF80
       movzx     eax,al
       cmp       eax,3F
       jle       near ptr M03_L33
       jmp       near ptr M03_L57
M03_L68:
       xor       eax,eax
       jmp       short M03_L70
M03_L69:
       mov       eax,2
M03_L70:
       mov       r11,[rsp+40]
       mov       [r11],rcx
       mov       rcx,[rsp+48]
       mov       [rcx],r8
       vzeroupper
       pop       rbx
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 2539
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.MarshallersBenchmarks.Utf8CStringMarshaller_RoundTrip()
;         byte* raw = Utf8CStringMarshaller.ConvertToUnmanaged(_utf8CString16);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rcx+70]
       ret
; Total bytes of code 5
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.MarshallersBenchmarks.Utf8CStringMarshaller_ReadOnly_RoundTrip()
;         byte* raw = Utf8CStringMarshaller.ReadOnly.ConvertToUnmanaged(_roUtf8CString16);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rcx+78]
       ret
; Total bytes of code 5
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.MarshallersBenchmarks.Utf16CStringMarshaller_RoundTrip()
;         char* raw = Utf16CStringMarshaller.ConvertToUnmanaged(_utf16CString16);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rcx+90]
       ret
; Total bytes of code 8
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.MarshallersBenchmarks.NativeUtf8_GetHashCode_16B_FastPath()
;     public int NativeUtf8_GetHashCode_16B_FastPath() => _native16B.GetHashCode();
;                                                         ^^^^^^^^^^^^^^^^^^^^^^^^
       push      rbx
       sub       rsp,40
       xor       eax,eax
       mov       [rsp+30],rax
       mov       r8,[rcx+30]
       mov       rax,[r8+8]
       test      rax,rax
       je        near ptr M00_L06
       mov       ebx,[r8+10]
       test      ebx,ebx
       jl        short M00_L01
       cmp       ebx,10
       ja        short M00_L02
       cmp       ebx,4
       jl        short M00_L03
       cmp       ebx,8
       jle       near ptr M00_L04
       mov       [rsp+20],ebx
       lea       r8d,[rbx-8]
       movsxd    r8,r8d
       mov       r8d,[rax+r8]
       add       ebx,0FFFFFFFC
       mov       r9d,ebx
       mov       r9d,[rax+r9]
       mov       ecx,[rax]
       mov       edx,[rax+4]
       call      qword ptr [7FFF58A945B8]; System.HashCode.Combine[[System.UInt32, System.Private.CoreLib],[System.UInt32, System.Private.CoreLib],[System.UInt32, System.Private.CoreLib],[System.UInt32, System.Private.CoreLib],[System.UInt32, System.Private.CoreLib]](UInt32, UInt32, UInt32, UInt32, UInt32)
M00_L00:
       nop
       add       rsp,40
       pop       rbx
       ret
M00_L01:
       call      qword ptr [7FFF58867D50]
       int       3
M00_L02:
       mov       [rsp+30],rax
       mov       [rsp+38],ebx
       lea       rcx,[rsp+30]
       call      qword ptr [7FFF58A945D0]
       jmp       short M00_L00
M00_L03:
       test      ebx,ebx
       je        short M00_L05
       movzx     ecx,byte ptr [rax]
       mov       edx,ebx
       sar       edx,1
       movsxd    rdx,edx
       movzx     edx,byte ptr [rax+rdx]
       shl       edx,8
       or        ecx,edx
       lea       edx,[rbx-1]
       movsxd    rdx,edx
       movzx     eax,byte ptr [rax+rdx]
       shl       eax,10
       or        ecx,eax
       mov       eax,ebx
       shl       eax,18
       or        ecx,eax
       add       rsp,40
       pop       rbx
       jmp       qword ptr [7FFF58A94558]
M00_L04:
       lea       edx,[rbx-4]
       movsxd    rdx,edx
       mov       edx,[rax+rdx]
       mov       ecx,[rax]
       mov       r8d,ebx
       add       rsp,40
       pop       rbx
       jmp       qword ptr [7FFF58A945A0]
M00_L05:
       xor       ecx,ecx
       add       rsp,40
       pop       rbx
       jmp       qword ptr [7FFF58A94558]
M00_L06:
       xor       eax,eax
       jmp       near ptr M00_L00
; Total bytes of code 229
```
```assembly
; System.HashCode.Combine[[System.UInt32, System.Private.CoreLib],[System.UInt32, System.Private.CoreLib],[System.UInt32, System.Private.CoreLib],[System.UInt32, System.Private.CoreLib],[System.UInt32, System.Private.CoreLib]](UInt32, UInt32, UInt32, UInt32, UInt32)
       imul      eax,ecx,85EBCA77
       add       eax,36BB60B1
       rol       eax,0D
       imul      eax,9E3779B1
       rol       eax,1
       imul      ecx,edx,85EBCA77
       add       ecx,9883E700
       rol       ecx,0D
       imul      ecx,9E3779B1
       rol       ecx,7
       add       eax,ecx
       imul      ecx,r8d,85EBCA77
       add       ecx,12981C89
       rol       ecx,0D
       imul      ecx,9E3779B1
       rol       ecx,0C
       add       eax,ecx
       imul      ecx,r9d,85EBCA77
       add       ecx,7460A2D8
       rol       ecx,0D
       imul      ecx,9E3779B1
       rol       ecx,12
       lea       eax,[rax+rcx+14]
       imul      ecx,[rsp+28],0C2B2AE3D
       add       eax,ecx
       rol       eax,11
       imul      eax,27D4EB2F
       mov       ecx,eax
       shr       ecx,0F
       xor       ecx,eax
       imul      eax,ecx,85EBCA77
       mov       ecx,eax
       shr       ecx,0D
       xor       ecx,eax
       imul      eax,ecx,0C2B2AE3D
       mov       ecx,eax
       shr       ecx,10
       xor       eax,ecx
       ret
; Total bytes of code 157
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.MarshallersBenchmarks.NativeUtf8_GetHashCode_17B_LongPathCliff()
;     public int NativeUtf8_GetHashCode_17B_LongPathCliff() => _native17B.GetHashCode();
;                                                              ^^^^^^^^^^^^^^^^^^^^^^^^
       push      rbx
       sub       rsp,40
       xor       eax,eax
       mov       [rsp+30],rax
       mov       rcx,[rcx+38]
       mov       rax,[rcx+8]
       test      rax,rax
       je        near ptr M00_L06
       mov       ebx,[rcx+10]
       test      ebx,ebx
       jl        short M00_L01
       cmp       ebx,10
       jbe       short M00_L02
       mov       [rsp+30],rax
       mov       [rsp+38],ebx
       lea       rcx,[rsp+30]
       call      qword ptr [7FFF58A645B8]; SharpFFI.Primitives.Utf8.Utf8StringView.GetHashCodeLong(System.ReadOnlySpan`1<Byte>)
M00_L00:
       nop
       add       rsp,40
       pop       rbx
       ret
M00_L01:
       call      qword ptr [7FFF58837D50]
       int       3
M00_L02:
       cmp       ebx,4
       jl        short M00_L03
       cmp       ebx,8
       jle       short M00_L04
       mov       [rsp+20],ebx
       lea       r8d,[rbx-8]
       movsxd    r8,r8d
       mov       r8d,[rax+r8]
       add       ebx,0FFFFFFFC
       mov       r9d,ebx
       mov       r9d,[rax+r9]
       mov       ecx,[rax]
       mov       edx,[rax+4]
       call      qword ptr [7FFF58A645A0]
       jmp       short M00_L00
M00_L03:
       test      ebx,ebx
       je        short M00_L05
       movzx     ecx,byte ptr [rax]
       mov       edx,ebx
       sar       edx,1
       movsxd    rdx,edx
       movzx     edx,byte ptr [rax+rdx]
       shl       edx,8
       or        ecx,edx
       lea       edx,[rbx-1]
       movsxd    rdx,edx
       movzx     eax,byte ptr [rax+rdx]
       shl       eax,10
       or        ecx,eax
       mov       eax,ebx
       shl       eax,18
       or        ecx,eax
       add       rsp,40
       pop       rbx
       jmp       qword ptr [7FFF58A64540]
M00_L04:
       lea       edx,[rbx-4]
       movsxd    rdx,edx
       mov       edx,[rax+rdx]
       mov       ecx,[rax]
       mov       r8d,ebx
       add       rsp,40
       pop       rbx
       jmp       qword ptr [7FFF58A64588]
M00_L05:
       xor       ecx,ecx
       add       rsp,40
       pop       rbx
       jmp       qword ptr [7FFF58A64540]
M00_L06:
       xor       eax,eax
       jmp       near ptr M00_L00
; Total bytes of code 224
```
```assembly
; SharpFFI.Primitives.Utf8.Utf8StringView.GetHashCodeLong(System.ReadOnlySpan`1<Byte>)
;         var hashCode = new HashCode();
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         hashCode.AddBytes(span);
;         ^^^^^^^^^^^^^^^^^^^^^^^^
;         return hashCode.ToHashCode();
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,40
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+20],ymm4
M01_L00:
       mov       rbx,[rcx]
       mov       edx,[rcx+8]
       mov       rsi,rbx
       mov       edi,edx
       add       rdi,rsi
       cmp       edx,10
       jl        near ptr M01_L03
       cmp       dword ptr [rsp+3C],0
       jne       near ptr M01_L09
       mov       dword ptr [rsp+20],0A78AE777
       mov       dword ptr [rsp+24],9536DC6
       mov       dword ptr [rsp+28],8367A34F
       mov       dword ptr [rsp+2C],0E530299E
M01_L01:
       mov       rdx,rdi
       sub       rdx,rsi
       mov       rcx,rdx
       sar       rcx,3F
       and       rcx,0F
       add       rcx,rdx
       and       rcx,0FFFFFFFFFFFFFFF0
       sub       rdx,rcx
       mov       rcx,rdi
       sub       rcx,rdx
       cmp       rsi,rcx
       jae       short M01_L03
M01_L02:
       imul      edx,[rsi],85EBCA77
       add       edx,[rsp+20]
       rol       edx,0D
       imul      edx,9E3779B1
       mov       [rsp+20],edx
       imul      edx,[rsi+4],85EBCA77
       add       edx,[rsp+24]
       rol       edx,0D
       imul      edx,9E3779B1
       mov       [rsp+24],edx
       imul      edx,[rsi+8],85EBCA77
       add       edx,[rsp+28]
       rol       edx,0D
       imul      edx,9E3779B1
       mov       [rsp+28],edx
       imul      edx,[rsi+0C],85EBCA77
       add       edx,[rsp+2C]
       rol       edx,0D
       imul      edx,9E3779B1
       mov       [rsp+2C],edx
       mov       edx,[rsp+3C]
       add       edx,4
       mov       [rsp+3C],edx
       add       rsi,10
       cmp       rsi,rcx
       jb        short M01_L02
M01_L03:
       mov       rdx,rdi
       sub       rdx,rsi
       cmp       rdx,4
       jge       near ptr M01_L10
       cmp       rsi,rdi
       jae       short M01_L06
M01_L04:
       movzx     eax,byte ptr [rsi]
       mov       ecx,[rsp+3C]
       lea       edx,[rcx+1]
       mov       [rsp+3C],edx
       mov       edx,ecx
       and       edx,3
       jne       near ptr M01_L11
       mov       [rsp+30],eax
M01_L05:
       inc       rsi
       cmp       rsi,rdi
       jb        short M01_L04
M01_L06:
       mov       eax,[rsp+3C]
       mov       ecx,eax
       and       ecx,3
       cmp       eax,4
       jb        near ptr M01_L15
       rorx      edx,[rsp+20],1F
       rorx      r8d,[rsp+24],19
       add       edx,r8d
       rorx      r8d,[rsp+28],14
       add       edx,r8d
       rorx      r8d,[rsp+2C],0E
       add       edx,r8d
M01_L07:
       lea       eax,[rdx+rax*4]
       test      ecx,ecx
       je        short M01_L08
       imul      edx,[rsp+30],0C2B2AE3D
       add       eax,edx
       rol       eax,11
       imul      eax,27D4EB2F
       cmp       ecx,1
       ja        near ptr M01_L16
M01_L08:
       mov       ecx,eax
       shr       ecx,0F
       xor       ecx,eax
       imul      eax,ecx,85EBCA77
       mov       ecx,eax
       shr       ecx,0D
       xor       ecx,eax
       imul      eax,ecx,0C2B2AE3D
       mov       ecx,eax
       shr       ecx,10
       xor       eax,ecx
       add       rsp,40
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M01_L09:
       mov       edx,[rsp+3C]
       and       edx,3
       dec       edx
       cmp       edx,2
       ja        near ptr M01_L01
       lea       rcx,[7FFF586DB3B0]
       mov       ecx,[rcx+rdx*4]
       lea       rax,[M01_L00]
       add       rcx,rax
       jmp       rcx
       mov       edx,[rbx]
       lea       rcx,[rsp+20]
       call      qword ptr [7FFF58A64630]; System.HashCode.Add(Int32)
       lea       rsi,[rbx+4]
       mov       edx,[rsi]
       lea       rcx,[rsp+20]
       call      qword ptr [7FFF58A64630]; System.HashCode.Add(Int32)
       add       rsi,4
       mov       edx,[rsi]
       lea       rcx,[rsp+20]
       call      qword ptr [7FFF58A64630]; System.HashCode.Add(Int32)
       add       rsi,4
       jmp       near ptr M01_L01
M01_L10:
       mov       edx,[rsi]
       lea       rcx,[rsp+20]
       call      qword ptr [7FFF58A64630]; System.HashCode.Add(Int32)
       add       rsi,4
       jmp       near ptr M01_L03
M01_L11:
       cmp       edx,1
       jne       short M01_L12
       mov       [rsp+34],eax
       jmp       near ptr M01_L05
M01_L12:
       cmp       edx,2
       jne       short M01_L13
       mov       [rsp+38],eax
       jmp       near ptr M01_L05
M01_L13:
       cmp       ecx,3
       jne       short M01_L14
       mov       dword ptr [rsp+20],0A78AE777
       mov       dword ptr [rsp+24],9536DC6
       mov       dword ptr [rsp+28],8367A34F
       mov       dword ptr [rsp+2C],0E530299E
M01_L14:
       imul      ecx,[rsp+30],85EBCA77
       add       ecx,[rsp+20]
       rol       ecx,0D
       imul      ecx,9E3779B1
       mov       [rsp+20],ecx
       imul      ecx,[rsp+34],85EBCA77
       add       ecx,[rsp+24]
       rol       ecx,0D
       imul      ecx,9E3779B1
       mov       [rsp+24],ecx
       imul      ecx,[rsp+38],85EBCA77
       add       ecx,[rsp+28]
       rol       ecx,0D
       imul      ecx,9E3779B1
       mov       [rsp+28],ecx
       imul      eax,85EBCA77
       add       eax,[rsp+2C]
       rol       eax,0D
       imul      eax,9E3779B1
       mov       [rsp+2C],eax
       jmp       near ptr M01_L05
M01_L15:
       mov       edx,99BE0B00
       jmp       near ptr M01_L07
M01_L16:
       imul      edx,[rsp+34],0C2B2AE3D
       add       edx,eax
       rol       edx,11
       imul      eax,edx,27D4EB2F
       cmp       ecx,2
       jbe       near ptr M01_L08
       imul      ecx,[rsp+38],0C2B2AE3D
       add       ecx,eax
       rol       ecx,11
       imul      eax,ecx,27D4EB2F
       jmp       near ptr M01_L08
; Total bytes of code 777
```
```assembly
; System.HashCode.Add(Int32)
       mov       eax,[rcx+1C]
       lea       r8d,[rax+1]
       mov       [rcx+1C],r8d
       mov       r8d,eax
       and       r8d,3
       jne       short M02_L01
       mov       [rcx+10],edx
M02_L00:
       ret
M02_L01:
       cmp       r8d,1
       jne       short M02_L02
       mov       [rcx+14],edx
       jmp       short M02_L00
M02_L02:
       cmp       r8d,2
       jne       short M02_L03
       mov       [rcx+18],edx
       jmp       short M02_L00
M02_L03:
       cmp       eax,3
       jne       short M02_L04
       lea       rax,[rcx+4]
       lea       r8,[rcx+8]
       lea       r10,[rcx+0C]
       mov       dword ptr [rcx],0A78AE777
       mov       dword ptr [rax],9536DC6
       mov       dword ptr [r8],8367A34F
       mov       dword ptr [r10],0E530299E
M02_L04:
       mov       eax,[rcx]
       imul      r8d,[rcx+10],85EBCA77
       add       eax,r8d
       rol       eax,0D
       imul      eax,9E3779B1
       mov       [rcx],eax
       mov       eax,[rcx+4]
       imul      r8d,[rcx+14],85EBCA77
       add       eax,r8d
       rol       eax,0D
       imul      eax,9E3779B1
       mov       [rcx+4],eax
       mov       eax,[rcx+8]
       imul      r8d,[rcx+18],85EBCA77
       add       eax,r8d
       rol       eax,0D
       imul      eax,9E3779B1
       mov       [rcx+8],eax
       imul      edx,85EBCA77
       add       edx,[rcx+0C]
       rol       edx,0D
       imul      eax,edx,9E3779B1
       mov       [rcx+0C],eax
       jmp       near ptr M02_L00
; Total bytes of code 191
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.MarshallersBenchmarks.ReadOnlyUtf8CString_Equals_FirstByteMismatch_256()
;         => _roUtf8CString256.Equals(_roUtf8CString256Mismatch0);
;            ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       lea       rax,[rcx+80]
       mov       rbx,[rcx+88]
       mov       rsi,[rax]
       cmp       rsi,rbx
       je        near ptr M00_L05
       test      rsi,rsi
       je        near ptr M00_L06
       test      rbx,rbx
       je        near ptr M00_L06
       mov       rcx,rsi
       call      qword ptr [7FFF5885D188]; System.SpanHelpers.IndexOfNullByte(Byte*)
       mov       edi,eax
       test      edi,edi
       jl        near ptr M00_L07
       mov       rcx,rbx
       call      qword ptr [7FFF5885D188]; System.SpanHelpers.IndexOfNullByte(Byte*)
       test      eax,eax
       jl        short M00_L07
       cmp       edi,eax
       jne       short M00_L08
       cmp       rsi,rbx
       je        near ptr M00_L24
       mov       rcx,rsi
       mov       rdx,rbx
       mov       eax,eax
       cmp       rax,8
       jb        short M00_L09
       cmp       rcx,rdx
       je        near ptr M00_L22
       cmp       rax,40
       jb        near ptr M00_L16
       xor       r8d,r8d
       add       rax,0FFFFFFFFFFFFFFC0
       je        near ptr M00_L15
M00_L00:
       vmovups   zmm0,[rcx+r8]
       vpcmpnequb k1,zmm0,[rdx+r8]
       kortestq  k1,k1
       je        short M00_L14
M00_L01:
       xor       eax,eax
M00_L02:
       mov       ecx,eax
M00_L03:
       mov       eax,ecx
M00_L04:
       vzeroupper
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M00_L05:
       mov       eax,1
       jmp       short M00_L04
M00_L06:
       xor       eax,eax
       jmp       short M00_L04
M00_L07:
       call      qword ptr [7FFF58857D50]
       int       3
M00_L08:
       xor       eax,eax
       jmp       short M00_L02
M00_L09:
       cmp       rax,4
       jae       short M00_L12
       xor       ecx,ecx
       mov       rdx,rax
       and       rdx,2
       je        short M00_L10
       movzx     ecx,word ptr [rsi]
       movzx     r8d,word ptr [rbx]
       sub       ecx,r8d
M00_L10:
       test      al,1
       je        short M00_L11
       movzx     eax,byte ptr [rsi+rdx]
       movzx     edx,byte ptr [rbx+rdx]
       sub       eax,edx
       or        ecx,eax
M00_L11:
       test      ecx,ecx
       sete      al
       movzx     eax,al
       jmp       short M00_L13
M00_L12:
       add       rax,0FFFFFFFFFFFFFFFC
       mov       ecx,[rsi]
       sub       ecx,[rbx]
       mov       edx,[rsi+rax]
       sub       edx,[rbx+rax]
       or        ecx,edx
       sete      al
       movzx     eax,al
M00_L13:
       jmp       short M00_L02
M00_L14:
       add       r8,40
       cmp       rax,r8
       ja        near ptr M00_L00
M00_L15:
       vmovups   zmm0,[rcx+rax]
       vpcmpeqb  k1,zmm0,[rdx+rax]
       kortestq  k1,k1
       jae       near ptr M00_L01
       jmp       near ptr M00_L22
M00_L16:
       cmp       rax,20
       jb        short M00_L19
       xor       r8d,r8d
       add       rax,0FFFFFFFFFFFFFFE0
       je        short M00_L18
M00_L17:
       vmovups   ymm0,[rcx+r8]
       vpcmpnequb k1,ymm0,[rdx+r8]
       kortestd  k1,k1
       jne       near ptr M00_L01
       add       r8,20
       cmp       rax,r8
       ja        short M00_L17
M00_L18:
       vmovups   ymm0,[rcx+rax]
       vpcmpeqb  k1,ymm0,[rdx+rax]
       kortestd  k1,k1
       jae       near ptr M00_L01
       jmp       short M00_L22
M00_L19:
       cmp       rax,10
       jb        short M00_L23
       xor       r8d,r8d
       add       rax,0FFFFFFFFFFFFFFF0
       je        short M00_L21
M00_L20:
       vmovups   xmm0,[rcx+r8]
       vpcmpnequb k1,xmm0,[rdx+r8]
       kortestw  k1,k1
       jne       near ptr M00_L01
       add       r8,10
       cmp       rax,r8
       ja        short M00_L20
M00_L21:
       vmovups   xmm0,[rcx+rax]
       vpcmpeqb  k1,xmm0,[rdx+rax]
       kortestw  k1,k1
       jae       near ptr M00_L01
M00_L22:
       mov       eax,1
       jmp       near ptr M00_L02
M00_L23:
       add       rax,0FFFFFFFFFFFFFFF8
       mov       rcx,[rsi]
       sub       rcx,[rbx]
       mov       rdx,[rsi+rax]
       sub       rdx,[rbx+rax]
       or        rcx,rdx
       sete      al
       movzx     eax,al
       jmp       near ptr M00_L13
M00_L24:
       mov       ecx,1
       jmp       near ptr M00_L03
; Total bytes of code 519
```
```assembly
; System.SpanHelpers.IndexOfNullByte(Byte*)
       push      rbx
       sub       rsp,20
       xor       ebx,ebx
       mov       eax,ecx
       and       eax,0F
       neg       eax
       add       eax,10
       and       eax,0F
       cmp       rax,8
       jae       near ptr M01_L08
M01_L00:
       cmp       rax,4
       jae       near ptr M01_L10
M01_L01:
       test      rax,rax
       jne       near ptr M01_L11
M01_L02:
       cmp       rbx,7FFFFFFF
       jae       near ptr M01_L19
       mov       eax,ecx
       lea       rdx,[rax+rbx]
       test      dl,1F
       je        short M01_L03
       vxorps    xmm0,xmm0,xmm0
       vpcmpeqb  xmm0,xmm0,[rcx+rbx]
       vpmovmskb edx,xmm0
       test      edx,edx
       jne       near ptr M01_L15
       add       rbx,10
M01_L03:
       add       rax,rbx
       test      al,3F
       je        short M01_L04
       vxorps    ymm0,ymm0,ymm0
       vpcmpeqb  ymm0,ymm0,[rcx+rbx]
       vpmovmskb edx,ymm0
       test      edx,edx
       jne       near ptr M01_L16
       add       rbx,20
M01_L04:
       mov       eax,ebx
       neg       eax
       add       eax,7FFFFFFF
       and       eax,0FFFFFFC0
       cmp       rax,rbx
       jbe       near ptr M01_L12
       vmovups   zmm0,[rcx+rbx]
       vptestnmb k1,zmm0,zmm0
       kmovq     rdx,k1
       test      rdx,rdx
       jne       short M01_L06
M01_L05:
       add       rbx,40
       cmp       rax,rbx
       jbe       near ptr M01_L12
       vmovups   zmm0,[rcx+rbx]
       vptestnmb k1,zmm0,zmm0
       kmovq     rdx,k1
       test      rdx,rdx
       je        short M01_L05
M01_L06:
       xor       ecx,ecx
       tzcnt     rcx,rdx
       mov       eax,ecx
       add       eax,ebx
M01_L07:
       vzeroupper
       add       rsp,20
       pop       rbx
       ret
M01_L08:
       add       rax,0FFFFFFFFFFFFFFF8
       cmp       byte ptr [rcx+rbx],0
       je        near ptr M01_L20
       cmp       byte ptr [rcx+rbx+1],0
       je        near ptr M01_L21
       cmp       byte ptr [rcx+rbx+2],0
       je        near ptr M01_L22
       cmp       byte ptr [rcx+rbx+3],0
       je        near ptr M01_L23
       cmp       byte ptr [rcx+rbx+4],0
       je        near ptr M01_L24
       cmp       byte ptr [rcx+rbx+5],0
       je        near ptr M01_L25
       cmp       byte ptr [rcx+rbx+6],0
       je        near ptr M01_L26
       cmp       byte ptr [rcx+rbx+7],0
       je        near ptr M01_L27
       add       rbx,8
M01_L09:
       cmp       rax,8
       jae       short M01_L08
       jmp       near ptr M01_L00
M01_L10:
       add       rax,0FFFFFFFFFFFFFFFC
       cmp       byte ptr [rcx+rbx],0
       je        near ptr M01_L20
       cmp       byte ptr [rcx+rbx+1],0
       je        near ptr M01_L21
       cmp       byte ptr [rcx+rbx+2],0
       je        near ptr M01_L22
       cmp       byte ptr [rcx+rbx+3],0
       je        near ptr M01_L23
       add       rbx,4
       test      rax,rax
       je        near ptr M01_L02
M01_L11:
       dec       rax
       cmp       byte ptr [rcx+rbx],0
       je        near ptr M01_L20
       inc       rbx
       jmp       near ptr M01_L01
M01_L12:
       mov       eax,ebx
       neg       eax
       add       eax,7FFFFFFF
       and       eax,0FFFFFFE0
       cmp       rax,rbx
       jbe       short M01_L13
       vxorps    ymm0,ymm0,ymm0
       vpcmpeqb  ymm0,ymm0,[rcx+rbx]
       vpmovmskb eax,ymm0
       test      eax,eax
       jne       short M01_L17
       add       rbx,20
M01_L13:
       mov       eax,ebx
       neg       eax
       add       eax,7FFFFFFF
       and       eax,0FFFFFFF0
       cmp       rax,rbx
       jbe       short M01_L14
       vxorps    xmm0,xmm0,xmm0
       vpcmpeqb  xmm0,xmm0,[rcx+rbx]
       vpmovmskb eax,xmm0
       test      eax,eax
       jne       short M01_L18
       add       rbx,10
M01_L14:
       cmp       rbx,7FFFFFFF
       jae       short M01_L19
       mov       rax,rbx
       neg       rax
       add       rax,7FFFFFFF
       jmp       near ptr M01_L09
M01_L15:
       xor       eax,eax
       tzcnt     eax,edx
       add       eax,ebx
       jmp       near ptr M01_L07
M01_L16:
       xor       ecx,ecx
       tzcnt     ecx,edx
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M01_L07
M01_L17:
       xor       ecx,ecx
       tzcnt     ecx,eax
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M01_L07
M01_L18:
       xor       ecx,ecx
       tzcnt     ecx,eax
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M01_L07
M01_L19:
       call      qword ptr [7FFF58A86490]
       int       3
M01_L20:
       mov       eax,ebx
       jmp       near ptr M01_L07
M01_L21:
       lea       eax,[rbx+1]
       jmp       near ptr M01_L07
M01_L22:
       lea       eax,[rbx+2]
       jmp       near ptr M01_L07
M01_L23:
       lea       eax,[rbx+3]
       jmp       near ptr M01_L07
M01_L24:
       lea       eax,[rbx+4]
       jmp       near ptr M01_L07
M01_L25:
       lea       eax,[rbx+5]
       jmp       near ptr M01_L07
M01_L26:
       lea       eax,[rbx+6]
       jmp       near ptr M01_L07
M01_L27:
       lea       eax,[rbx+7]
       jmp       near ptr M01_L07
; Total bytes of code 647
```

