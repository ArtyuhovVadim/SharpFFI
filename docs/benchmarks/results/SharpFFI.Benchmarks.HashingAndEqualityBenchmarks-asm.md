## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.HashingAndEqualityBenchmarks.NativeUtf8_GetHashCode()
;     public int NativeUtf8_GetHashCode() => _nativeUtf8.GetHashCode();
;                                            ^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rbx
       sub       rsp,40
       xor       eax,eax
       mov       [rsp+30],rax
       mov       rcx,[rcx+10]
       mov       rax,[rcx+8]
       test      rax,rax
       je        near ptr M00_L06
       mov       ebx,[rcx+10]
       test      ebx,ebx
       jl        short M00_L00
       cmp       ebx,10
       ja        short M00_L01
       cmp       ebx,4
       jge       short M00_L02
       test      ebx,ebx
       je        near ptr M00_L04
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
       shl       ebx,18
       or        ecx,ebx
       add       rsp,40
       pop       rbx
       jmp       qword ptr [7FFF56A64360]; System.HashCode.Combine[[System.UInt32, System.Private.CoreLib]](UInt32)
M00_L00:
       call      qword ptr [7FFF56837D50]
       int       3
M00_L01:
       mov       [rsp+30],rax
       mov       [rsp+38],ebx
       lea       rcx,[rsp+30]
       call      qword ptr [7FFF56A643D8]
       jmp       short M00_L05
M00_L02:
       cmp       ebx,8
       jle       short M00_L03
       mov       [rsp+20],ebx
       lea       r8d,[rbx-8]
       movsxd    r8,r8d
       mov       r8d,[rax+r8]
       lea       r9d,[rbx-4]
       mov       r9d,[rax+r9]
       mov       ecx,[rax]
       mov       edx,[rax+4]
       call      qword ptr [7FFF56A643C0]
       jmp       short M00_L05
M00_L03:
       lea       edx,[rbx-4]
       movsxd    rdx,edx
       mov       edx,[rax+rdx]
       mov       ecx,[rax]
       mov       r8d,ebx
       add       rsp,40
       pop       rbx
       jmp       qword ptr [7FFF56A643A8]
M00_L04:
       xor       ecx,ecx
       add       rsp,40
       pop       rbx
       jmp       qword ptr [7FFF56A64360]; System.HashCode.Combine[[System.UInt32, System.Private.CoreLib]](UInt32)
M00_L05:
       jmp       short M00_L07
M00_L06:
       xor       eax,eax
M00_L07:
       add       rsp,40
       pop       rbx
       ret
; Total bytes of code 222
```
```assembly
; System.HashCode.Combine[[System.UInt32, System.Private.CoreLib]](UInt32)
       imul      eax,ecx,0C2B2AE3D
       add       eax,2169ED6D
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
; Total bytes of code 54
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.HashingAndEqualityBenchmarks.ReadOnlyUtf8CString_GetHashCode()
;     public int ReadOnlyUtf8CString_GetHashCode() => _cstr.GetHashCode();
;                                                     ^^^^^^^^^^^^^^^^^^^
       push      rbx
       sub       rsp,40
       xor       eax,eax
       mov       [rsp+30],rax
       mov       rbx,[rcx+48]
       test      rbx,rbx
       je        near ptr M00_L06
       mov       rcx,rbx
       call      qword ptr [7FFF5681D068]; System.SpanHelpers.IndexOfNullByte(Byte*)
       test      eax,eax
       jl        short M00_L01
       cmp       eax,10
       ja        short M00_L02
       cmp       eax,4
       jge       near ptr M00_L03
       test      eax,eax
       je        near ptr M00_L05
       movzx     ecx,byte ptr [rbx]
       mov       edx,eax
       sar       edx,1
       movsxd    rdx,edx
       movzx     edx,byte ptr [rbx+rdx]
       shl       edx,8
       or        ecx,edx
       lea       edx,[rax-1]
       movsxd    rdx,edx
       movzx     edx,byte ptr [rbx+rdx]
       shl       edx,10
       or        ecx,edx
       shl       eax,18
       or        ecx,eax
       imul      ecx,0C2B2AE3D
       add       ecx,0B70028D5
       rol       ecx,11
       imul      ecx,27D4EB2F
       mov       eax,ecx
       shr       eax,0F
       xor       eax,ecx
       imul      ecx,eax,85EBCA77
       mov       eax,ecx
       shr       eax,0D
       xor       eax,ecx
       imul      ecx,eax,0C2B2AE3D
       mov       eax,ecx
       shr       eax,10
       xor       eax,ecx
M00_L00:
       add       rsp,40
       pop       rbx
       ret
M00_L01:
       call      qword ptr [7FFF56817D50]
       int       3
M00_L02:
       mov       [rsp+30],rbx
       mov       [rsp+38],eax
       lea       rcx,[rsp+30]
       call      qword ptr [7FFF56A44408]
       jmp       short M00_L00
M00_L03:
       cmp       eax,8
       jle       short M00_L04
       mov       [rsp+20],eax
       lea       r8d,[rax-8]
       movsxd    r8,r8d
       mov       r8d,[rbx+r8]
       lea       r9d,[rax-4]
       mov       r9d,[rbx+r9]
       mov       ecx,[rbx]
       mov       edx,[rbx+4]
       call      qword ptr [7FFF56A443F0]
       jmp       short M00_L00
M00_L04:
       lea       edx,[rax-4]
       movsxd    rdx,edx
       mov       edx,[rbx+rdx]
       mov       ecx,[rbx]
       mov       r8d,eax
       add       rsp,40
       pop       rbx
       jmp       qword ptr [7FFF56A443D8]
M00_L05:
       xor       ecx,ecx
       add       rsp,40
       pop       rbx
       jmp       qword ptr [7FFF56A44390]; System.HashCode.Combine[[System.UInt32, System.Private.CoreLib]](UInt32)
M00_L06:
       xor       eax,eax
       jmp       short M00_L00
; Total bytes of code 271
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
       jae       near ptr M01_L07
M01_L00:
       cmp       rax,4
       jae       near ptr M01_L09
M01_L01:
       test      rax,rax
       jne       near ptr M01_L10
M01_L02:
       cmp       rbx,7FFFFFFF
       jae       near ptr M01_L21
       mov       eax,ecx
       lea       rdx,[rax+rbx]
       test      dl,1F
       jne       near ptr M01_L11
M01_L03:
       add       rax,rbx
       test      al,3F
       jne       near ptr M01_L12
M01_L04:
       mov       edx,ebx
       neg       edx
       add       edx,7FFFFFFF
       and       edx,0FFFFFFC0
       mov       eax,edx
       cmp       rax,rbx
       jbe       near ptr M01_L14
M01_L05:
       vmovups   zmm0,[rcx+rbx]
       vptestnmb k1,zmm0,zmm0
       kmovq     rdx,k1
       test      rdx,rdx
       je        near ptr M01_L13
       xor       ecx,ecx
       tzcnt     rcx,rdx
       mov       eax,ecx
       add       eax,ebx
M01_L06:
       vzeroupper
       add       rsp,20
       pop       rbx
       ret
M01_L07:
       add       rax,0FFFFFFFFFFFFFFF8
       cmp       byte ptr [rcx+rbx],0
       je        near ptr M01_L22
       cmp       byte ptr [rcx+rbx+1],0
       je        near ptr M01_L23
       cmp       byte ptr [rcx+rbx+2],0
       je        near ptr M01_L24
       cmp       byte ptr [rcx+rbx+3],0
       je        near ptr M01_L25
       cmp       byte ptr [rcx+rbx+4],0
       je        near ptr M01_L26
       cmp       byte ptr [rcx+rbx+5],0
       je        near ptr M01_L27
       cmp       byte ptr [rcx+rbx+6],0
       je        near ptr M01_L28
       cmp       byte ptr [rcx+rbx+7],0
       je        near ptr M01_L29
       add       rbx,8
M01_L08:
       cmp       rax,8
       jae       short M01_L07
       jmp       near ptr M01_L00
M01_L09:
       add       rax,0FFFFFFFFFFFFFFFC
       cmp       byte ptr [rcx+rbx],0
       je        near ptr M01_L22
       cmp       byte ptr [rcx+rbx+1],0
       je        near ptr M01_L23
       cmp       byte ptr [rcx+rbx+2],0
       je        near ptr M01_L24
       cmp       byte ptr [rcx+rbx+3],0
       je        near ptr M01_L25
       add       rbx,4
       test      rax,rax
       je        near ptr M01_L02
M01_L10:
       dec       rax
       cmp       byte ptr [rcx+rbx],0
       je        near ptr M01_L22
       inc       rbx
       jmp       near ptr M01_L01
M01_L11:
       vxorps    xmm0,xmm0,xmm0
       vpcmpeqb  xmm0,xmm0,[rcx+rbx]
       vpmovmskb edx,xmm0
       test      edx,edx
       jne       near ptr M01_L17
       add       rbx,10
       jmp       near ptr M01_L03
M01_L12:
       vxorps    ymm0,ymm0,ymm0
       vpcmpeqb  ymm0,ymm0,[rcx+rbx]
       vpmovmskb edx,ymm0
       test      edx,edx
       jne       near ptr M01_L18
       add       rbx,20
       jmp       near ptr M01_L04
M01_L13:
       add       rbx,40
       cmp       rax,rbx
       ja        near ptr M01_L05
M01_L14:
       mov       eax,ebx
       neg       eax
       add       eax,7FFFFFFF
       and       eax,0FFFFFFE0
       cmp       rax,rbx
       jbe       short M01_L15
       vxorps    ymm0,ymm0,ymm0
       vpcmpeqb  ymm0,ymm0,[rcx+rbx]
       vpmovmskb eax,ymm0
       test      eax,eax
       jne       short M01_L19
       add       rbx,20
M01_L15:
       mov       eax,ebx
       neg       eax
       add       eax,7FFFFFFF
       and       eax,0FFFFFFF0
       cmp       rax,rbx
       jbe       short M01_L16
       vxorps    xmm0,xmm0,xmm0
       vpcmpeqb  xmm0,xmm0,[rcx+rbx]
       vpmovmskb eax,xmm0
       test      eax,eax
       jne       short M01_L20
       add       rbx,10
M01_L16:
       cmp       rbx,7FFFFFFF
       jae       short M01_L21
       mov       rax,rbx
       neg       rax
       add       rax,7FFFFFFF
       jmp       near ptr M01_L08
M01_L17:
       xor       eax,eax
       tzcnt     eax,edx
       add       eax,ebx
       jmp       near ptr M01_L06
M01_L18:
       xor       eax,eax
       tzcnt     eax,edx
       add       eax,ebx
       jmp       near ptr M01_L06
M01_L19:
       xor       ecx,ecx
       tzcnt     ecx,eax
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M01_L06
M01_L20:
       xor       ecx,ecx
       tzcnt     ecx,eax
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M01_L06
M01_L21:
       call      qword ptr [7FFF56A46328]
       int       3
M01_L22:
       mov       eax,ebx
       jmp       near ptr M01_L06
M01_L23:
       lea       eax,[rbx+1]
       jmp       near ptr M01_L06
M01_L24:
       lea       eax,[rbx+2]
       jmp       near ptr M01_L06
M01_L25:
       lea       eax,[rbx+3]
       jmp       near ptr M01_L06
M01_L26:
       lea       eax,[rbx+4]
       jmp       near ptr M01_L06
M01_L27:
       lea       eax,[rbx+5]
       jmp       near ptr M01_L06
M01_L28:
       lea       eax,[rbx+6]
       jmp       near ptr M01_L06
M01_L29:
       lea       eax,[rbx+7]
       jmp       near ptr M01_L06
; Total bytes of code 647
```
```assembly
; System.HashCode.Combine[[System.UInt32, System.Private.CoreLib]](UInt32)
       imul      eax,ecx,0C2B2AE3D
       add       eax,0B70028D5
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
; Total bytes of code 54
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.HashingAndEqualityBenchmarks.Baseline_ManagedString_GetHashCode()
;     public int Baseline_ManagedString_GetHashCode() => _str.GetHashCode();
;                                                        ^^^^^^^^^^^^^^^^^^
       mov       rcx,[rcx+8]
       mov       edx,[rcx+8]
       add       edx,edx
       add       rcx,0C
       mov       r8d,60241877
       mov       r9d,8AA99068
       jmp       qword ptr [7FFF56A44288]; System.Marvin.ComputeHash32(Byte ByRef, UInt32, UInt32, UInt32)
; Total bytes of code 31
```
```assembly
; System.Marvin.ComputeHash32(Byte ByRef, UInt32, UInt32, UInt32)
       cmp       edx,8
       jae       short M01_L03
       cmp       edx,4
       jb        near ptr M01_L05
M01_L00:
       add       r8d,[rcx]
       xor       r9d,r8d
       rol       r8d,14
       add       r8d,r9d
       rol       r9d,9
       xor       r9d,r8d
       rol       r8d,1B
       add       r8d,r9d
       rol       r9d,13
M01_L01:
       mov       eax,edx
       and       rax,7
       mov       eax,[rcx+rax-4]
       shr       eax,8
       or        eax,80000000
       mov       ecx,edx
       not       ecx
       shl       ecx,3
       shrx      eax,eax,ecx
M01_L02:
       add       eax,r8d
       mov       ecx,r9d
       xor       ecx,eax
       rol       eax,14
       add       eax,ecx
       rol       ecx,9
       xor       ecx,eax
       rol       eax,1B
       add       eax,ecx
       rol       ecx,13
       xor       ecx,eax
       rol       eax,14
       add       eax,ecx
       rol       ecx,9
       xor       ecx,eax
       rol       eax,1B
       add       eax,ecx
       rol       ecx,13
       xor       eax,ecx
       ret
M01_L03:
       mov       eax,edx
       shr       eax,3
M01_L04:
       add       r8d,[rcx]
       mov       r10d,[rcx+4]
       xor       r9d,r8d
       rol       r8d,14
       add       r8d,r9d
       rol       r9d,9
       xor       r9d,r8d
       rol       r8d,1B
       add       r8d,r9d
       rol       r9d,13
       add       r10d,r8d
       mov       r8d,r9d
       xor       r8d,r10d
       rol       r10d,14
       add       r10d,r8d
       rol       r8d,9
       xor       r8d,r10d
       rol       r10d,1B
       add       r10d,r8d
       rol       r8d,13
       mov       r9d,r8d
       add       rcx,8
       dec       eax
       mov       r8d,r10d
       jne       short M01_L04
       test      dl,4
       je        near ptr M01_L01
       jmp       near ptr M01_L00
M01_L05:
       mov       eax,80
       test      dl,1
       je        short M01_L06
       mov       eax,edx
       and       rax,2
       movzx     eax,byte ptr [rcx+rax]
       or        eax,8000
M01_L06:
       test      dl,2
       je        near ptr M01_L02
       shl       eax,10
       movzx     edx,word ptr [rcx]
       or        eax,edx
       jmp       near ptr M01_L02
; Total bytes of code 273
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.HashingAndEqualityBenchmarks.StringView_Equals_SameContentDifferentPointers()
;         var view1 = ReadOnlyUtf8StringView.FromUtf8Span(_bytes1);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         var view2 = ReadOnlyUtf8StringView.FromUtf8Span(_bytes2);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         return view1.Equals(view2);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rcx+18]
       test      rax,rax
       je        short M00_L05
       lea       rdx,[rax+10]
       mov       eax,[rax+8]
M00_L00:
       mov       rcx,[rcx+20]
       test      rcx,rcx
       je        short M00_L06
       lea       r8,[rcx+10]
       mov       ecx,[rcx+8]
M00_L01:
       cmp       eax,ecx
       jne       short M00_L07
       cmp       rdx,r8
       je        near ptr M00_L21
       mov       rax,rdx
       mov       r10,r8
       mov       ecx,ecx
       cmp       rcx,8
       jae       short M00_L09
       cmp       rcx,4
       jae       short M00_L08
       xor       eax,eax
       mov       r10,rcx
       and       r10,2
       je        short M00_L02
       movzx     eax,word ptr [rdx]
       movzx     r9d,word ptr [r8]
       sub       eax,r9d
M00_L02:
       test      cl,1
       je        short M00_L03
       movzx     ecx,byte ptr [rdx+r10]
       movzx     edx,byte ptr [r8+r10]
       sub       ecx,edx
       or        eax,ecx
M00_L03:
       test      eax,eax
       sete      al
       movzx     eax,al
M00_L04:
       vzeroupper
       ret
M00_L05:
       xor       edx,edx
       xor       eax,eax
       jmp       short M00_L00
M00_L06:
       xor       r8d,r8d
       xor       ecx,ecx
       jmp       short M00_L01
M00_L07:
       xor       eax,eax
       jmp       short M00_L04
M00_L08:
       add       rcx,0FFFFFFFFFFFFFFFC
       mov       eax,[rdx]
       sub       eax,[r8]
       mov       edx,[rdx+rcx]
       sub       edx,[r8+rcx]
       or        eax,edx
       sete      al
       movzx     eax,al
       jmp       short M00_L04
M00_L09:
       cmp       rax,r10
       je        near ptr M00_L18
       cmp       rcx,40
       jb        short M00_L12
       xor       edx,edx
       add       rcx,0FFFFFFFFFFFFFFC0
       je        short M00_L11
M00_L10:
       vmovups   zmm0,[rax+rdx]
       vpcmpnequb k1,zmm0,[r10+rdx]
       kortestq  k1,k1
       jne       near ptr M00_L20
       add       rdx,40
       cmp       rcx,rdx
       ja        short M00_L10
M00_L11:
       vmovups   zmm0,[rax+rcx]
       vpcmpeqb  k1,zmm0,[r10+rcx]
       kortestq  k1,k1
       jae       near ptr M00_L20
       jmp       near ptr M00_L18
M00_L12:
       cmp       rcx,20
       jb        short M00_L15
       xor       edx,edx
       add       rcx,0FFFFFFFFFFFFFFE0
       je        short M00_L14
M00_L13:
       vmovups   ymm0,[rax+rdx]
       vpcmpnequb k1,ymm0,[r10+rdx]
       kortestd  k1,k1
       jne       near ptr M00_L20
       add       rdx,20
       cmp       rcx,rdx
       ja        short M00_L13
M00_L14:
       vmovups   ymm0,[rax+rcx]
       vpcmpeqb  k1,ymm0,[r10+rcx]
       kortestd  k1,k1
       jae       short M00_L20
       jmp       short M00_L18
M00_L15:
       cmp       rcx,10
       jb        short M00_L19
       xor       edx,edx
       add       rcx,0FFFFFFFFFFFFFFF0
       je        short M00_L17
M00_L16:
       vmovups   xmm0,[rax+rdx]
       vpcmpnequb k1,xmm0,[r10+rdx]
       kortestw  k1,k1
       jne       short M00_L20
       add       rdx,10
       cmp       rcx,rdx
       ja        short M00_L16
M00_L17:
       vmovups   xmm0,[rax+rcx]
       vpcmpeqb  k1,xmm0,[r10+rcx]
       kortestw  k1,k1
       jae       short M00_L20
M00_L18:
       mov       eax,1
       jmp       near ptr M00_L04
M00_L19:
       lea       rax,[rcx-8]
       mov       rcx,[rdx]
       sub       rcx,[r8]
       mov       rdx,[rdx+rax]
       sub       rdx,[r8+rax]
       or        rcx,rdx
       sete      al
       movzx     eax,al
       jmp       near ptr M00_L04
M00_L20:
       xor       eax,eax
       jmp       near ptr M00_L04
M00_L21:
       mov       eax,1
       jmp       near ptr M00_L04
; Total bytes of code 435
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.HashingAndEqualityBenchmarks.CString_Equals_SameContentDifferentPointers()
;         return _cstr1.Equals(_cstr2);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       lea       rax,[rcx+50]
       mov       rbx,[rcx+58]
       mov       rsi,[rax]
       cmp       rsi,rbx
       je        near ptr M00_L05
       test      rsi,rsi
       je        near ptr M00_L06
       test      rbx,rbx
       je        near ptr M00_L06
       mov       rcx,rsi
       call      qword ptr [7FFF5682D068]; System.SpanHelpers.IndexOfNullByte(Byte*)
       mov       edi,eax
       test      edi,edi
       jl        short M00_L07
       mov       rcx,rbx
       call      qword ptr [7FFF5682D068]; System.SpanHelpers.IndexOfNullByte(Byte*)
       test      eax,eax
       jl        short M00_L07
       cmp       edi,eax
       jne       short M00_L08
       cmp       rsi,rbx
       je        near ptr M00_L22
       mov       rcx,rsi
       mov       rdx,rbx
       mov       eax,eax
       cmp       rax,8
       jae       short M00_L10
       cmp       rax,4
       jae       short M00_L09
       xor       ecx,ecx
       mov       rdx,rax
       and       rdx,2
       je        short M00_L00
       movzx     ecx,word ptr [rsi]
       movzx     r8d,word ptr [rbx]
       sub       ecx,r8d
M00_L00:
       test      al,1
       je        short M00_L01
       movzx     eax,byte ptr [rsi+rdx]
       movzx     edx,byte ptr [rbx+rdx]
       sub       eax,edx
       or        ecx,eax
M00_L01:
       test      ecx,ecx
       sete      al
       movzx     eax,al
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
       call      qword ptr [7FFF56827D50]
       int       3
M00_L08:
       xor       eax,eax
       jmp       short M00_L02
M00_L09:
       add       rax,0FFFFFFFFFFFFFFFC
       mov       ecx,[rsi]
       sub       ecx,[rbx]
       mov       edx,[rsi+rax]
       sub       edx,[rbx+rax]
       or        ecx,edx
       sete      al
       movzx     eax,al
       jmp       short M00_L02
M00_L10:
       cmp       rcx,rdx
       je        near ptr M00_L19
       cmp       rax,40
       jb        short M00_L13
       xor       r8d,r8d
       add       rax,0FFFFFFFFFFFFFFC0
       je        short M00_L12
M00_L11:
       vmovups   zmm0,[rcx+r8]
       vpcmpnequb k1,zmm0,[rdx+r8]
       kortestq  k1,k1
       jne       near ptr M00_L21
       add       r8,40
       cmp       rax,r8
       ja        short M00_L11
M00_L12:
       vmovups   zmm0,[rcx+rax]
       vpcmpeqb  k1,zmm0,[rdx+rax]
       kortestq  k1,k1
       jae       near ptr M00_L21
       jmp       near ptr M00_L19
M00_L13:
       cmp       rax,20
       jb        short M00_L16
       xor       r8d,r8d
       add       rax,0FFFFFFFFFFFFFFE0
       je        short M00_L15
M00_L14:
       vmovups   ymm0,[rcx+r8]
       vpcmpnequb k1,ymm0,[rdx+r8]
       kortestd  k1,k1
       jne       near ptr M00_L21
       add       r8,20
       cmp       rax,r8
       ja        short M00_L14
M00_L15:
       vmovups   ymm0,[rcx+rax]
       vpcmpeqb  k1,ymm0,[rdx+rax]
       kortestd  k1,k1
       jae       short M00_L21
       jmp       short M00_L19
M00_L16:
       cmp       rax,10
       jb        short M00_L20
       xor       r8d,r8d
       add       rax,0FFFFFFFFFFFFFFF0
       je        short M00_L18
M00_L17:
       vmovups   xmm0,[rcx+r8]
       vpcmpnequb k1,xmm0,[rdx+r8]
       kortestw  k1,k1
       jne       short M00_L21
       add       r8,10
       cmp       rax,r8
       ja        short M00_L17
M00_L18:
       vmovups   xmm0,[rcx+rax]
       vpcmpeqb  k1,xmm0,[rdx+rax]
       kortestw  k1,k1
       jae       short M00_L21
M00_L19:
       mov       eax,1
       jmp       near ptr M00_L02
M00_L20:
       add       rax,0FFFFFFFFFFFFFFF8
       mov       rcx,[rsi]
       sub       rcx,[rbx]
       mov       rdx,[rsi+rax]
       sub       rdx,[rbx+rax]
       or        rcx,rdx
       sete      al
       movzx     eax,al
       jmp       near ptr M00_L02
M00_L21:
       xor       eax,eax
       jmp       near ptr M00_L02
M00_L22:
       mov       ecx,1
       jmp       near ptr M00_L03
; Total bytes of code 492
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
       jae       near ptr M01_L07
M01_L00:
       cmp       rax,4
       jae       near ptr M01_L09
M01_L01:
       test      rax,rax
       jne       near ptr M01_L10
M01_L02:
       cmp       rbx,7FFFFFFF
       jae       near ptr M01_L21
       mov       eax,ecx
       lea       rdx,[rax+rbx]
       test      dl,1F
       jne       near ptr M01_L11
M01_L03:
       add       rax,rbx
       test      al,3F
       jne       near ptr M01_L12
M01_L04:
       mov       edx,ebx
       neg       edx
       add       edx,7FFFFFFF
       and       edx,0FFFFFFC0
       mov       eax,edx
       cmp       rax,rbx
       jbe       near ptr M01_L14
M01_L05:
       vmovups   zmm0,[rcx+rbx]
       vptestnmb k1,zmm0,zmm0
       kmovq     rdx,k1
       test      rdx,rdx
       je        near ptr M01_L13
       xor       ecx,ecx
       tzcnt     rcx,rdx
       mov       eax,ecx
       add       eax,ebx
M01_L06:
       vzeroupper
       add       rsp,20
       pop       rbx
       ret
M01_L07:
       add       rax,0FFFFFFFFFFFFFFF8
       cmp       byte ptr [rcx+rbx],0
       je        near ptr M01_L22
       cmp       byte ptr [rcx+rbx+1],0
       je        near ptr M01_L23
       cmp       byte ptr [rcx+rbx+2],0
       je        near ptr M01_L24
       cmp       byte ptr [rcx+rbx+3],0
       je        near ptr M01_L25
       cmp       byte ptr [rcx+rbx+4],0
       je        near ptr M01_L26
       cmp       byte ptr [rcx+rbx+5],0
       je        near ptr M01_L27
       cmp       byte ptr [rcx+rbx+6],0
       je        near ptr M01_L28
       cmp       byte ptr [rcx+rbx+7],0
       je        near ptr M01_L29
       add       rbx,8
M01_L08:
       cmp       rax,8
       jae       short M01_L07
       jmp       near ptr M01_L00
M01_L09:
       add       rax,0FFFFFFFFFFFFFFFC
       cmp       byte ptr [rcx+rbx],0
       je        near ptr M01_L22
       cmp       byte ptr [rcx+rbx+1],0
       je        near ptr M01_L23
       cmp       byte ptr [rcx+rbx+2],0
       je        near ptr M01_L24
       cmp       byte ptr [rcx+rbx+3],0
       je        near ptr M01_L25
       add       rbx,4
       test      rax,rax
       je        near ptr M01_L02
M01_L10:
       dec       rax
       cmp       byte ptr [rcx+rbx],0
       je        near ptr M01_L22
       inc       rbx
       jmp       near ptr M01_L01
M01_L11:
       vxorps    xmm0,xmm0,xmm0
       vpcmpeqb  xmm0,xmm0,[rcx+rbx]
       vpmovmskb edx,xmm0
       test      edx,edx
       jne       near ptr M01_L17
       add       rbx,10
       jmp       near ptr M01_L03
M01_L12:
       vxorps    ymm0,ymm0,ymm0
       vpcmpeqb  ymm0,ymm0,[rcx+rbx]
       vpmovmskb edx,ymm0
       test      edx,edx
       jne       near ptr M01_L18
       add       rbx,20
       jmp       near ptr M01_L04
M01_L13:
       add       rbx,40
       cmp       rax,rbx
       ja        near ptr M01_L05
M01_L14:
       mov       eax,ebx
       neg       eax
       add       eax,7FFFFFFF
       and       eax,0FFFFFFE0
       cmp       rax,rbx
       jbe       short M01_L15
       vxorps    ymm0,ymm0,ymm0
       vpcmpeqb  ymm0,ymm0,[rcx+rbx]
       vpmovmskb eax,ymm0
       test      eax,eax
       jne       short M01_L19
       add       rbx,20
M01_L15:
       mov       eax,ebx
       neg       eax
       add       eax,7FFFFFFF
       and       eax,0FFFFFFF0
       cmp       rax,rbx
       jbe       short M01_L16
       vxorps    xmm0,xmm0,xmm0
       vpcmpeqb  xmm0,xmm0,[rcx+rbx]
       vpmovmskb eax,xmm0
       test      eax,eax
       jne       short M01_L20
       add       rbx,10
M01_L16:
       cmp       rbx,7FFFFFFF
       jae       short M01_L21
       mov       rax,rbx
       neg       rax
       add       rax,7FFFFFFF
       jmp       near ptr M01_L08
M01_L17:
       xor       eax,eax
       tzcnt     eax,edx
       add       eax,ebx
       jmp       near ptr M01_L06
M01_L18:
       xor       eax,eax
       tzcnt     eax,edx
       add       eax,ebx
       jmp       near ptr M01_L06
M01_L19:
       xor       ecx,ecx
       tzcnt     ecx,eax
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M01_L06
M01_L20:
       xor       ecx,ecx
       tzcnt     ecx,eax
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M01_L06
M01_L21:
       call      qword ptr [7FFF56A562B0]
       int       3
M01_L22:
       mov       eax,ebx
       jmp       near ptr M01_L06
M01_L23:
       lea       eax,[rbx+1]
       jmp       near ptr M01_L06
M01_L24:
       lea       eax,[rbx+2]
       jmp       near ptr M01_L06
M01_L25:
       lea       eax,[rbx+3]
       jmp       near ptr M01_L06
M01_L26:
       lea       eax,[rbx+4]
       jmp       near ptr M01_L06
M01_L27:
       lea       eax,[rbx+5]
       jmp       near ptr M01_L06
M01_L28:
       lea       eax,[rbx+6]
       jmp       near ptr M01_L06
M01_L29:
       lea       eax,[rbx+7]
       jmp       near ptr M01_L06
; Total bytes of code 647
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.HashingAndEqualityBenchmarks.NativeUtf8_GetHashCode()
;     public int NativeUtf8_GetHashCode() => _nativeUtf8.GetHashCode();
;                                            ^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rbx
       sub       rsp,40
       xor       eax,eax
       mov       [rsp+30],rax
       mov       rdx,[rcx+10]
       mov       rax,[rdx+8]
       test      rax,rax
       je        near ptr M00_L06
       mov       ebx,[rdx+10]
       test      ebx,ebx
       jl        short M00_L00
       cmp       ebx,10
       ja        short M00_L01
       cmp       ebx,4
       jl        short M00_L03
       cmp       ebx,8
       jg        short M00_L02
       lea       edx,[rbx-4]
       movsxd    rdx,edx
       mov       edx,[rax+rdx]
       mov       ecx,[rax]
       mov       r8d,ebx
       add       rsp,40
       pop       rbx
       jmp       qword ptr [7FFF56A54390]; System.HashCode.Combine[[System.UInt32, System.Private.CoreLib],[System.UInt32, System.Private.CoreLib],[System.UInt32, System.Private.CoreLib]](UInt32, UInt32, UInt32)
M00_L00:
       call      qword ptr [7FFF56827D50]
       int       3
M00_L01:
       mov       [rsp+30],rax
       mov       [rsp+38],ebx
       lea       rcx,[rsp+30]
       call      qword ptr [7FFF56A543C0]
       jmp       short M00_L05
M00_L02:
       mov       [rsp+20],ebx
       lea       r8d,[rbx-8]
       movsxd    r8,r8d
       mov       r8d,[rax+r8]
       add       ebx,0FFFFFFFC
       mov       r9d,ebx
       mov       r9d,[rax+r9]
       mov       ecx,[rax]
       mov       edx,[rax+4]
       call      qword ptr [7FFF56A543A8]
       jmp       short M00_L05
M00_L03:
       test      ebx,ebx
       je        short M00_L04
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
       jmp       qword ptr [7FFF56A54348]
M00_L04:
       xor       ecx,ecx
       add       rsp,40
       pop       rbx
       jmp       qword ptr [7FFF56A54348]
M00_L05:
       jmp       short M00_L07
M00_L06:
       xor       eax,eax
M00_L07:
       add       rsp,40
       pop       rbx
       ret
; Total bytes of code 222
```
```assembly
; System.HashCode.Combine[[System.UInt32, System.Private.CoreLib],[System.UInt32, System.Private.CoreLib],[System.UInt32, System.Private.CoreLib]](UInt32, UInt32, UInt32)
       imul      eax,ecx,0C2B2AE3D
       add       eax,20B537D6
       rol       eax,11
       imul      eax,27D4EB2F
       imul      ecx,edx,0C2B2AE3D
       add       eax,ecx
       rol       eax,11
       imul      eax,27D4EB2F
       imul      ecx,r8d,0C2B2AE3D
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
; Total bytes of code 89
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.HashingAndEqualityBenchmarks.ReadOnlyUtf8CString_GetHashCode()
;     public int ReadOnlyUtf8CString_GetHashCode() => _cstr.GetHashCode();
;                                                     ^^^^^^^^^^^^^^^^^^^
       push      rbx
       sub       rsp,40
       xor       eax,eax
       mov       [rsp+30],rax
       mov       rbx,[rcx+48]
       test      rbx,rbx
       je        near ptr M00_L06
       mov       rcx,rbx
       call      qword ptr [7FFF5681D068]; System.SpanHelpers.IndexOfNullByte(Byte*)
       test      eax,eax
       jl        near ptr M00_L01
       cmp       eax,10
       ja        near ptr M00_L02
       cmp       eax,4
       jl        near ptr M00_L04
       cmp       eax,8
       jg        near ptr M00_L03
       imul      r8d,[rbx],0C2B2AE3D
       add       r8d,0C4EB129B
       rol       r8d,11
       imul      r8d,27D4EB2F
       lea       r9d,[rax-4]
       movsxd    r9,r9d
       imul      r9d,[rbx+r9],0C2B2AE3D
       add       r8d,r9d
       rol       r8d,11
       imul      r8d,27D4EB2F
       imul      eax,0C2B2AE3D
       add       r8d,eax
       rol       r8d,11
       imul      r8d,27D4EB2F
       mov       r9d,r8d
       shr       r9d,0F
       xor       r9d,r8d
       imul      r8d,r9d,85EBCA77
       mov       r9d,r8d
       shr       r9d,0D
       xor       r9d,r8d
       imul      r8d,r9d,0C2B2AE3D
       mov       eax,r8d
       shr       eax,10
       xor       eax,r8d
M00_L00:
       add       rsp,40
       pop       rbx
       ret
M00_L01:
       call      qword ptr [7FFF56817D50]
       int       3
M00_L02:
       mov       [rsp+30],rbx
       mov       [rsp+38],eax
       lea       rcx,[rsp+30]
       call      qword ptr [7FFF56A44408]
       jmp       short M00_L00
M00_L03:
       mov       [rsp+20],eax
       lea       r8d,[rax-8]
       movsxd    r8,r8d
       mov       r8d,[rbx+r8]
       add       eax,0FFFFFFFC
       mov       r9d,eax
       mov       r9d,[rbx+r9]
       mov       ecx,[rbx]
       mov       edx,[rbx+4]
       call      qword ptr [7FFF56A443F0]
       jmp       short M00_L00
M00_L04:
       test      eax,eax
       je        short M00_L05
       movzx     ecx,byte ptr [rbx]
       mov       edx,eax
       sar       edx,1
       movsxd    rdx,edx
       movzx     edx,byte ptr [rbx+rdx]
       shl       edx,8
       or        ecx,edx
       lea       edx,[rax-1]
       movsxd    rdx,edx
       movzx     edx,byte ptr [rbx+rdx]
       shl       edx,10
       or        ecx,edx
       shl       eax,18
       or        ecx,eax
       add       rsp,40
       pop       rbx
       jmp       qword ptr [7FFF56A44390]
M00_L05:
       xor       ecx,ecx
       add       rsp,40
       pop       rbx
       jmp       qword ptr [7FFF56A44390]
M00_L06:
       xor       eax,eax
       jmp       near ptr M00_L00
; Total bytes of code 333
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
       jae       short M01_L04
M01_L00:
       cmp       rax,4
       jae       near ptr M01_L06
M01_L01:
       test      rax,rax
       jne       near ptr M01_L07
M01_L02:
       cmp       rbx,7FFFFFFF
       jae       near ptr M01_L19
       mov       eax,ecx
       add       rax,rbx
       test      al,1F
       je        near ptr M01_L09
       vxorps    xmm0,xmm0,xmm0
       vpcmpeqb  xmm0,xmm0,[rcx+rbx]
       vpmovmskb eax,xmm0
       test      eax,eax
       je        near ptr M01_L08
       xor       ecx,ecx
       tzcnt     ecx,eax
       mov       eax,ecx
       add       eax,ebx
M01_L03:
       vzeroupper
       add       rsp,20
       pop       rbx
       ret
M01_L04:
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
M01_L05:
       cmp       rax,8
       jae       short M01_L04
       jmp       near ptr M01_L00
M01_L06:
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
M01_L07:
       dec       rax
       cmp       byte ptr [rcx+rbx],0
       je        near ptr M01_L20
       inc       rbx
       jmp       near ptr M01_L01
M01_L08:
       add       rbx,10
M01_L09:
       mov       eax,ecx
       add       rax,rbx
       test      al,3F
       je        short M01_L10
       vxorps    ymm0,ymm0,ymm0
       vpcmpeqb  ymm0,ymm0,[rcx+rbx]
       vpmovmskb eax,ymm0
       test      eax,eax
       jne       near ptr M01_L15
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
       jmp       near ptr M01_L05
M01_L15:
       xor       ecx,ecx
       tzcnt     ecx,eax
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M01_L03
M01_L16:
       xor       ecx,ecx
       tzcnt     rcx,rdx
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M01_L03
M01_L17:
       xor       ecx,ecx
       tzcnt     ecx,eax
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M01_L03
M01_L18:
       xor       ecx,ecx
       tzcnt     ecx,eax
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M01_L03
M01_L19:
       call      qword ptr [7FFF56A46328]
       int       3
M01_L20:
       mov       eax,ebx
       jmp       near ptr M01_L03
M01_L21:
       lea       eax,[rbx+1]
       jmp       near ptr M01_L03
M01_L22:
       lea       eax,[rbx+2]
       jmp       near ptr M01_L03
M01_L23:
       lea       eax,[rbx+3]
       jmp       near ptr M01_L03
M01_L24:
       lea       eax,[rbx+4]
       jmp       near ptr M01_L03
M01_L25:
       lea       eax,[rbx+5]
       jmp       near ptr M01_L03
M01_L26:
       lea       eax,[rbx+6]
       jmp       near ptr M01_L03
M01_L27:
       lea       eax,[rbx+7]
       jmp       near ptr M01_L03
; Total bytes of code 622
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.HashingAndEqualityBenchmarks.Baseline_ManagedString_GetHashCode()
;     public int Baseline_ManagedString_GetHashCode() => _str.GetHashCode();
;                                                        ^^^^^^^^^^^^^^^^^^
       mov       rcx,[rcx+8]
       mov       edx,[rcx+8]
       add       edx,edx
       add       rcx,0C
       mov       r8d,2A4946B5
       mov       r9d,0F4C6DE
       jmp       qword ptr [7FFF56A64288]; System.Marvin.ComputeHash32(Byte ByRef, UInt32, UInt32, UInt32)
; Total bytes of code 31
```
```assembly
; System.Marvin.ComputeHash32(Byte ByRef, UInt32, UInt32, UInt32)
       cmp       edx,8
       jb        near ptr M01_L04
       mov       eax,edx
       shr       eax,3
M01_L00:
       add       r8d,[rcx]
       mov       r10d,[rcx+4]
       xor       r9d,r8d
       rol       r8d,14
       add       r8d,r9d
       rol       r9d,9
       xor       r9d,r8d
       rol       r8d,1B
       add       r8d,r9d
       rol       r9d,13
       add       r10d,r8d
       mov       r8d,r9d
       xor       r8d,r10d
       rol       r10d,14
       add       r10d,r8d
       rol       r8d,9
       xor       r8d,r10d
       rol       r10d,1B
       add       r10d,r8d
       rol       r8d,13
       mov       r9d,r8d
       add       rcx,8
       dec       eax
       mov       r8d,r10d
       jne       short M01_L00
       test      dl,4
       je        short M01_L02
M01_L01:
       add       r8d,[rcx]
       xor       r9d,r8d
       rol       r8d,14
       add       r8d,r9d
       rol       r9d,9
       xor       r9d,r8d
       rol       r8d,1B
       add       r8d,r9d
       rol       r9d,13
M01_L02:
       mov       eax,edx
       and       rax,7
       mov       ecx,[rcx+rax-4]
       shr       ecx,8
       or        ecx,80000000
       not       edx
       shl       edx,3
       shrx      eax,ecx,edx
M01_L03:
       add       eax,r8d
       mov       ecx,r9d
       xor       ecx,eax
       rol       eax,14
       add       eax,ecx
       rol       ecx,9
       xor       ecx,eax
       rol       eax,1B
       add       eax,ecx
       rol       ecx,13
       xor       ecx,eax
       rol       eax,14
       add       eax,ecx
       rol       ecx,9
       xor       ecx,eax
       rol       eax,1B
       add       eax,ecx
       rol       ecx,13
       xor       eax,ecx
       ret
M01_L04:
       cmp       edx,4
       jae       short M01_L01
       mov       eax,80
       test      dl,1
       je        short M01_L05
       mov       eax,edx
       and       rax,2
       movzx     eax,byte ptr [rcx+rax]
       or        eax,8000
M01_L05:
       test      dl,2
       je        short M01_L03
       shl       eax,10
       movzx     ecx,word ptr [rcx]
       or        eax,ecx
       jmp       short M01_L03
; Total bytes of code 256
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.HashingAndEqualityBenchmarks.StringView_Equals_SameContentDifferentPointers()
;         var view1 = ReadOnlyUtf8StringView.FromUtf8Span(_bytes1);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         var view2 = ReadOnlyUtf8StringView.FromUtf8Span(_bytes2);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         return view1.Equals(view2);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rcx+18]
       test      rax,rax
       je        short M00_L03
       lea       rdx,[rax+10]
       mov       eax,[rax+8]
M00_L00:
       mov       rcx,[rcx+20]
       test      rcx,rcx
       je        short M00_L04
       lea       r8,[rcx+10]
       mov       ecx,[rcx+8]
M00_L01:
       cmp       eax,ecx
       jne       short M00_L05
       cmp       rdx,r8
       je        near ptr M00_L21
       mov       rax,rdx
       mov       r10,r8
       mov       ecx,ecx
       cmp       rcx,8
       jae       short M00_L09
       cmp       rcx,4
       jb        short M00_L06
       add       rcx,0FFFFFFFFFFFFFFFC
       mov       eax,[rdx]
       sub       eax,[r8]
       mov       edx,[rdx+rcx]
       sub       edx,[r8+rcx]
       or        eax,edx
       sete      al
       movzx     eax,al
M00_L02:
       vzeroupper
       ret
M00_L03:
       xor       edx,edx
       xor       eax,eax
       jmp       short M00_L00
M00_L04:
       xor       r8d,r8d
       xor       ecx,ecx
       jmp       short M00_L01
M00_L05:
       xor       eax,eax
       jmp       short M00_L02
M00_L06:
       xor       eax,eax
       mov       r10,rcx
       and       r10,2
       je        short M00_L07
       movzx     eax,word ptr [rdx]
       movzx     r9d,word ptr [r8]
       sub       eax,r9d
M00_L07:
       test      cl,1
       je        short M00_L08
       movzx     ecx,byte ptr [rdx+r10]
       movzx     edx,byte ptr [r8+r10]
       sub       ecx,edx
       or        eax,ecx
M00_L08:
       test      eax,eax
       sete      al
       movzx     eax,al
       jmp       short M00_L02
M00_L09:
       cmp       rax,r10
       je        near ptr M00_L18
       cmp       rcx,40
       jb        short M00_L12
       xor       edx,edx
       add       rcx,0FFFFFFFFFFFFFFC0
       je        short M00_L11
M00_L10:
       vmovups   zmm0,[rax+rdx]
       vpcmpnequb k1,zmm0,[r10+rdx]
       kortestq  k1,k1
       jne       near ptr M00_L20
       add       rdx,40
       cmp       rcx,rdx
       ja        short M00_L10
M00_L11:
       vmovups   zmm0,[rax+rcx]
       vpcmpeqb  k1,zmm0,[r10+rcx]
       kortestq  k1,k1
       jae       near ptr M00_L20
       jmp       near ptr M00_L18
M00_L12:
       cmp       rcx,20
       jb        short M00_L15
       xor       edx,edx
       add       rcx,0FFFFFFFFFFFFFFE0
       je        short M00_L14
M00_L13:
       vmovups   ymm0,[rax+rdx]
       vpcmpnequb k1,ymm0,[r10+rdx]
       kortestd  k1,k1
       jne       near ptr M00_L20
       add       rdx,20
       cmp       rcx,rdx
       ja        short M00_L13
M00_L14:
       vmovups   ymm0,[rax+rcx]
       vpcmpeqb  k1,ymm0,[r10+rcx]
       kortestd  k1,k1
       jae       short M00_L20
       jmp       short M00_L18
M00_L15:
       cmp       rcx,10
       jb        short M00_L19
       xor       edx,edx
       add       rcx,0FFFFFFFFFFFFFFF0
       je        short M00_L17
M00_L16:
       vmovups   xmm0,[rax+rdx]
       vpcmpnequb k1,xmm0,[r10+rdx]
       kortestw  k1,k1
       jne       short M00_L20
       add       rdx,10
       cmp       rcx,rdx
       ja        short M00_L16
M00_L17:
       vmovups   xmm0,[rax+rcx]
       vpcmpeqb  k1,xmm0,[r10+rcx]
       kortestw  k1,k1
       jae       short M00_L20
M00_L18:
       mov       eax,1
       jmp       near ptr M00_L02
M00_L19:
       lea       rax,[rcx-8]
       mov       rcx,[rdx]
       sub       rcx,[r8]
       mov       rdx,[rdx+rax]
       sub       rdx,[r8+rax]
       or        rcx,rdx
       sete      al
       movzx     eax,al
       jmp       near ptr M00_L02
M00_L20:
       xor       eax,eax
       jmp       near ptr M00_L02
M00_L21:
       mov       eax,1
       jmp       near ptr M00_L02
; Total bytes of code 435
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.HashingAndEqualityBenchmarks.CString_Equals_SameContentDifferentPointers()
;         return _cstr1.Equals(_cstr2);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       lea       rax,[rcx+50]
       mov       rbx,[rcx+58]
       mov       rsi,[rax]
       cmp       rsi,rbx
       je        short M00_L03
       test      rsi,rsi
       je        short M00_L04
       test      rbx,rbx
       je        short M00_L04
       mov       rcx,rsi
       call      qword ptr [7FFF5681D068]; System.SpanHelpers.IndexOfNullByte(Byte*)
       mov       edi,eax
       test      edi,edi
       jl        short M00_L05
       mov       rcx,rbx
       call      qword ptr [7FFF5681D068]; System.SpanHelpers.IndexOfNullByte(Byte*)
       test      eax,eax
       jl        short M00_L05
       cmp       edi,eax
       jne       short M00_L06
       cmp       rsi,rbx
       je        near ptr M00_L22
       mov       rcx,rsi
       mov       rdx,rbx
       mov       eax,eax
       cmp       rax,8
       jae       short M00_L10
       cmp       rax,4
       jb        short M00_L07
       add       rax,0FFFFFFFFFFFFFFFC
       mov       ecx,[rsi]
       sub       ecx,[rbx]
       mov       edx,[rsi+rax]
       sub       edx,[rbx+rax]
       or        ecx,edx
       sete      al
       movzx     eax,al
M00_L00:
       mov       ecx,eax
M00_L01:
       mov       eax,ecx
M00_L02:
       vzeroupper
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M00_L03:
       mov       eax,1
       jmp       short M00_L02
M00_L04:
       xor       eax,eax
       jmp       short M00_L02
M00_L05:
       call      qword ptr [7FFF56817D50]
       int       3
M00_L06:
       xor       eax,eax
       jmp       short M00_L00
M00_L07:
       xor       ecx,ecx
       mov       rdx,rax
       and       rdx,2
       je        short M00_L08
       movzx     ecx,word ptr [rsi]
       movzx     r8d,word ptr [rbx]
       sub       ecx,r8d
M00_L08:
       test      al,1
       je        short M00_L09
       movzx     eax,byte ptr [rsi+rdx]
       movzx     edx,byte ptr [rbx+rdx]
       sub       eax,edx
       or        ecx,eax
M00_L09:
       test      ecx,ecx
       sete      al
       movzx     eax,al
       jmp       short M00_L00
M00_L10:
       cmp       rcx,rdx
       je        near ptr M00_L19
       cmp       rax,40
       jb        short M00_L13
       xor       r8d,r8d
       add       rax,0FFFFFFFFFFFFFFC0
       je        short M00_L12
M00_L11:
       vmovups   zmm0,[rcx+r8]
       vpcmpnequb k1,zmm0,[rdx+r8]
       kortestq  k1,k1
       jne       near ptr M00_L21
       add       r8,40
       cmp       rax,r8
       ja        short M00_L11
M00_L12:
       vmovups   zmm0,[rcx+rax]
       vpcmpeqb  k1,zmm0,[rdx+rax]
       kortestq  k1,k1
       jae       near ptr M00_L21
       jmp       near ptr M00_L19
M00_L13:
       cmp       rax,20
       jb        short M00_L16
       xor       r8d,r8d
       add       rax,0FFFFFFFFFFFFFFE0
       je        short M00_L15
M00_L14:
       vmovups   ymm0,[rcx+r8]
       vpcmpnequb k1,ymm0,[rdx+r8]
       kortestd  k1,k1
       jne       near ptr M00_L21
       add       r8,20
       cmp       rax,r8
       ja        short M00_L14
M00_L15:
       vmovups   ymm0,[rcx+rax]
       vpcmpeqb  k1,ymm0,[rdx+rax]
       kortestd  k1,k1
       jae       short M00_L21
       jmp       short M00_L19
M00_L16:
       cmp       rax,10
       jb        short M00_L20
       xor       r8d,r8d
       add       rax,0FFFFFFFFFFFFFFF0
       je        short M00_L18
M00_L17:
       vmovups   xmm0,[rcx+r8]
       vpcmpnequb k1,xmm0,[rdx+r8]
       kortestw  k1,k1
       jne       short M00_L21
       add       r8,10
       cmp       rax,r8
       ja        short M00_L17
M00_L18:
       vmovups   xmm0,[rcx+rax]
       vpcmpeqb  k1,xmm0,[rdx+rax]
       kortestw  k1,k1
       jae       short M00_L21
M00_L19:
       mov       eax,1
       jmp       near ptr M00_L00
M00_L20:
       add       rax,0FFFFFFFFFFFFFFF8
       mov       rcx,[rsi]
       sub       rcx,[rbx]
       mov       rdx,[rsi+rax]
       sub       rdx,[rbx+rax]
       or        rcx,rdx
       sete      al
       movzx     eax,al
       jmp       near ptr M00_L00
M00_L21:
       xor       eax,eax
       jmp       near ptr M00_L00
M00_L22:
       mov       ecx,1
       jmp       near ptr M00_L01
; Total bytes of code 480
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
       jae       near ptr M01_L07
M01_L00:
       cmp       rax,4
       jae       near ptr M01_L09
M01_L01:
       test      rax,rax
       jne       near ptr M01_L10
M01_L02:
       cmp       rbx,7FFFFFFF
       jae       near ptr M01_L20
       mov       eax,ecx
       add       rax,rbx
       test      al,1F
       je        short M01_L04
       vxorps    xmm0,xmm0,xmm0
       vpcmpeqb  xmm0,xmm0,[rcx+rbx]
       vpmovmskb eax,xmm0
       test      eax,eax
       je        near ptr M01_L11
       xor       ecx,ecx
       tzcnt     ecx,eax
       mov       eax,ecx
       add       eax,ebx
M01_L03:
       vzeroupper
       add       rsp,20
       pop       rbx
       ret
M01_L04:
       mov       eax,ecx
       add       rax,rbx
       test      al,3F
       jne       near ptr M01_L12
M01_L05:
       mov       eax,ebx
       neg       eax
       add       eax,7FFFFFFF
       and       eax,0FFFFFFC0
       cmp       rax,rbx
       jbe       near ptr M01_L14
M01_L06:
       vmovups   zmm0,[rcx+rbx]
       vptestnmb k1,zmm0,zmm0
       kmovq     rdx,k1
       test      rdx,rdx
       je        near ptr M01_L13
       xor       ecx,ecx
       tzcnt     rcx,rdx
       mov       eax,ecx
       add       eax,ebx
       jmp       short M01_L03
M01_L07:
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
M01_L08:
       cmp       rax,8
       jae       short M01_L07
       jmp       near ptr M01_L00
M01_L09:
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
M01_L10:
       dec       rax
       cmp       byte ptr [rcx+rbx],0
       je        near ptr M01_L21
       inc       rbx
       jmp       near ptr M01_L01
M01_L11:
       add       rbx,10
       jmp       near ptr M01_L04
M01_L12:
       vxorps    ymm0,ymm0,ymm0
       vpcmpeqb  ymm0,ymm0,[rcx+rbx]
       vpmovmskb eax,ymm0
       test      eax,eax
       jne       near ptr M01_L17
       add       rbx,20
       jmp       near ptr M01_L05
M01_L13:
       add       rbx,40
       cmp       rax,rbx
       ja        near ptr M01_L06
M01_L14:
       mov       eax,ebx
       neg       eax
       add       eax,7FFFFFFF
       and       eax,0FFFFFFE0
       cmp       rax,rbx
       jbe       short M01_L15
       vxorps    ymm0,ymm0,ymm0
       vpcmpeqb  ymm0,ymm0,[rcx+rbx]
       vpmovmskb eax,ymm0
       test      eax,eax
       jne       short M01_L18
       add       rbx,20
M01_L15:
       mov       eax,ebx
       neg       eax
       add       eax,7FFFFFFF
       and       eax,0FFFFFFF0
       cmp       rax,rbx
       jbe       short M01_L16
       vxorps    xmm0,xmm0,xmm0
       vpcmpeqb  xmm0,xmm0,[rcx+rbx]
       vpmovmskb eax,xmm0
       test      eax,eax
       jne       short M01_L19
       add       rbx,10
M01_L16:
       cmp       rbx,7FFFFFFF
       jae       short M01_L20
       mov       rax,rbx
       neg       rax
       add       rax,7FFFFFFF
       jmp       near ptr M01_L08
M01_L17:
       tzcnt     eax,eax
       add       eax,ebx
       jmp       near ptr M01_L03
M01_L18:
       xor       ecx,ecx
       tzcnt     ecx,eax
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M01_L03
M01_L19:
       xor       ecx,ecx
       tzcnt     ecx,eax
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M01_L03
M01_L20:
       call      qword ptr [7FFF56A462B0]
       int       3
M01_L21:
       mov       eax,ebx
       jmp       near ptr M01_L03
M01_L22:
       lea       eax,[rbx+1]
       jmp       near ptr M01_L03
M01_L23:
       lea       eax,[rbx+2]
       jmp       near ptr M01_L03
M01_L24:
       lea       eax,[rbx+3]
       jmp       near ptr M01_L03
M01_L25:
       lea       eax,[rbx+4]
       jmp       near ptr M01_L03
M01_L26:
       lea       eax,[rbx+5]
       jmp       near ptr M01_L03
M01_L27:
       lea       eax,[rbx+6]
       jmp       near ptr M01_L03
M01_L28:
       lea       eax,[rbx+7]
       jmp       near ptr M01_L03
; Total bytes of code 637
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.HashingAndEqualityBenchmarks.NativeUtf8_GetHashCode()
;     public int NativeUtf8_GetHashCode() => _nativeUtf8.GetHashCode();
;                                            ^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rbx
       sub       rsp,40
       xor       eax,eax
       mov       [rsp+30],rax
       mov       rcx,[rcx+10]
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
       call      qword ptr [7FFF56A743A8]; SharpFFI.Primitives.Utf8.Utf8StringView.GetHashCodeLong(System.ReadOnlySpan`1<Byte>)
M00_L00:
       nop
       add       rsp,40
       pop       rbx
       ret
M00_L01:
       call      qword ptr [7FFF56847D50]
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
       call      qword ptr [7FFF56A74390]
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
       jmp       qword ptr [7FFF56A74330]
M00_L04:
       lea       edx,[rbx-4]
       movsxd    rdx,edx
       mov       edx,[rax+rdx]
       mov       ecx,[rax]
       mov       r8d,ebx
       add       rsp,40
       pop       rbx
       jmp       qword ptr [7FFF56A74378]
M00_L05:
       xor       ecx,ecx
       add       rsp,40
       pop       rbx
       jmp       qword ptr [7FFF56A74330]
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
       jne       near ptr M01_L07
       mov       dword ptr [rsp+20],77427321
       mov       dword ptr [rsp+24],0D90AF970
       mov       dword ptr [rsp+28],531F2EF9
       mov       dword ptr [rsp+2C],0B4E7B548
M01_L01:
       mov       rcx,rdi
       sub       rcx,rsi
       mov       rdx,rcx
       sar       rdx,3F
       and       rdx,0F
       add       rdx,rcx
       and       rdx,0FFFFFFFFFFFFFFF0
       sub       rcx,rdx
       mov       rdx,rdi
       sub       rdx,rcx
       mov       rcx,rdx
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
       jge       near ptr M01_L08
M01_L04:
       cmp       rsi,rdi
       jb        near ptr M01_L09
       mov       eax,[rsp+3C]
       mov       ecx,eax
       and       ecx,3
       cmp       eax,4
       jb        near ptr M01_L10
       rorx      edx,[rsp+20],1F
       rorx      r8d,[rsp+24],19
       add       edx,r8d
       rorx      r8d,[rsp+28],14
       add       edx,r8d
       rorx      r8d,[rsp+2C],0E
       add       edx,r8d
M01_L05:
       lea       eax,[rdx+rax*4]
       test      ecx,ecx
       jne       near ptr M01_L11
M01_L06:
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
M01_L07:
       mov       edx,[rsp+3C]
       and       edx,3
       dec       edx
       cmp       edx,2
       ja        near ptr M01_L01
       lea       rcx,[7FFF566EAD30]
       mov       ecx,[rcx+rdx*4]
       lea       rax,[M01_L00]
       add       rcx,rax
       jmp       rcx
       mov       edx,[rbx]
       lea       rcx,[rsp+20]
       call      qword ptr [7FFF56A76208]
       lea       rsi,[rbx+4]
       mov       edx,[rsi]
       lea       rcx,[rsp+20]
       call      qword ptr [7FFF56A76208]
       add       rsi,4
       mov       edx,[rsi]
       lea       rcx,[rsp+20]
       call      qword ptr [7FFF56A76208]
       add       rsi,4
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
       jae       near ptr M01_L03
       jmp       near ptr M01_L02
M01_L08:
       mov       edx,[rsi]
       lea       rcx,[rsp+20]
       call      qword ptr [7FFF56A76208]
       add       rsi,4
       jmp       near ptr M01_L03
M01_L09:
       movzx     edx,byte ptr [rsi]
       lea       rcx,[rsp+20]
       call      qword ptr [7FFF56A76208]
       inc       rsi
       jmp       near ptr M01_L04
M01_L10:
       mov       edx,697596AA
       jmp       near ptr M01_L05
M01_L11:
       imul      edx,[rsp+30],0C2B2AE3D
       add       eax,edx
       rol       eax,11
       imul      eax,27D4EB2F
       cmp       ecx,1
       jbe       near ptr M01_L06
       imul      edx,[rsp+34],0C2B2AE3D
       add       edx,eax
       rol       edx,11
       imul      eax,edx,27D4EB2F
       cmp       ecx,2
       jbe       near ptr M01_L06
       imul      ecx,[rsp+38],0C2B2AE3D
       add       ecx,eax
       rol       ecx,11
       imul      eax,ecx,27D4EB2F
       jmp       near ptr M01_L06
; Total bytes of code 647
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.HashingAndEqualityBenchmarks.ReadOnlyUtf8CString_GetHashCode()
;     public int ReadOnlyUtf8CString_GetHashCode() => _cstr.GetHashCode();
;                                                     ^^^^^^^^^^^^^^^^^^^
       push      rbx
       sub       rsp,40
       xor       eax,eax
       mov       [rsp+30],rax
       mov       rbx,[rcx+48]
       test      rbx,rbx
       je        near ptr M00_L06
       mov       rcx,rbx
       call      qword ptr [7FFF5681D068]; System.SpanHelpers.IndexOfNullByte(Byte*)
       test      eax,eax
       jl        short M00_L01
       cmp       eax,10
       jbe       short M00_L02
       mov       [rsp+30],rbx
       mov       [rsp+38],eax
       lea       rcx,[rsp+30]
       call      qword ptr [7FFF56A443F0]; SharpFFI.Primitives.Utf8.Utf8StringView.GetHashCodeLong(System.ReadOnlySpan`1<Byte>)
M00_L00:
       nop
       add       rsp,40
       pop       rbx
       ret
M00_L01:
       call      qword ptr [7FFF56817D50]
       int       3
M00_L02:
       cmp       eax,4
       jl        short M00_L03
       cmp       eax,8
       jle       short M00_L04
       mov       [rsp+20],eax
       lea       r8d,[rax-8]
       movsxd    r8,r8d
       mov       r8d,[rbx+r8]
       add       eax,0FFFFFFFC
       mov       r9d,eax
       mov       r9d,[rbx+r9]
       mov       ecx,[rbx]
       mov       edx,[rbx+4]
       call      qword ptr [7FFF56A443D8]
       jmp       short M00_L00
M00_L03:
       test      eax,eax
       je        short M00_L05
       movzx     ecx,byte ptr [rbx]
       mov       edx,eax
       sar       edx,1
       movsxd    rdx,edx
       movzx     edx,byte ptr [rbx+rdx]
       shl       edx,8
       or        ecx,edx
       lea       edx,[rax-1]
       movsxd    rdx,edx
       movzx     edx,byte ptr [rbx+rdx]
       shl       edx,10
       or        ecx,edx
       shl       eax,18
       or        ecx,eax
       add       rsp,40
       pop       rbx
       jmp       qword ptr [7FFF56A44378]
M00_L04:
       lea       edx,[rax-4]
       movsxd    rdx,edx
       mov       edx,[rbx+rdx]
       mov       ecx,[rbx]
       mov       r8d,eax
       add       rsp,40
       pop       rbx
       jmp       qword ptr [7FFF56A443C0]
M00_L05:
       xor       ecx,ecx
       add       rsp,40
       pop       rbx
       jmp       qword ptr [7FFF56A44378]
M00_L06:
       xor       eax,eax
       jmp       near ptr M00_L00
; Total bytes of code 224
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
       jae       near ptr M01_L21
       mov       eax,ecx
       lea       rdx,[rax+rbx]
       test      dl,1F
       jne       near ptr M01_L12
M01_L03:
       add       rax,rbx
       test      al,3F
       jne       near ptr M01_L13
M01_L04:
       mov       edx,ebx
       neg       edx
       add       edx,7FFFFFFF
       and       edx,0FFFFFFC0
       mov       eax,edx
       cmp       rax,rbx
       jbe       near ptr M01_L14
       vmovups   zmm0,[rcx+rbx]
       vptestnmb k1,zmm0,zmm0
       kmovq     rdx,k1
       test      rdx,rdx
       jne       short M01_L06
M01_L05:
       add       rbx,40
       cmp       rax,rbx
       jbe       near ptr M01_L14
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
       je        near ptr M01_L22
       cmp       byte ptr [rcx+rbx+1],0
       je        near ptr M01_L23
       cmp       byte ptr [rcx+rbx+2],0
       je        near ptr M01_L24
       cmp       byte ptr [rcx+rbx+3],0
       je        near ptr M01_L25
       cmp       byte ptr [rcx+rbx+4],0
       je        near ptr M01_L26
       cmp       byte ptr [rcx+rbx+5],0
       je        near ptr M01_L27
       cmp       byte ptr [rcx+rbx+6],0
       je        near ptr M01_L28
       cmp       byte ptr [rcx+rbx+7],0
       je        near ptr M01_L29
       add       rbx,8
M01_L09:
       cmp       rax,8
       jae       short M01_L08
       jmp       near ptr M01_L00
M01_L10:
       add       rax,0FFFFFFFFFFFFFFFC
       cmp       byte ptr [rcx+rbx],0
       je        near ptr M01_L22
       cmp       byte ptr [rcx+rbx+1],0
       je        near ptr M01_L23
       cmp       byte ptr [rcx+rbx+2],0
       je        near ptr M01_L24
       cmp       byte ptr [rcx+rbx+3],0
       je        near ptr M01_L25
       add       rbx,4
       test      rax,rax
       je        near ptr M01_L02
M01_L11:
       dec       rax
       cmp       byte ptr [rcx+rbx],0
       je        near ptr M01_L22
       inc       rbx
       jmp       near ptr M01_L01
M01_L12:
       vxorps    xmm0,xmm0,xmm0
       vpcmpeqb  xmm0,xmm0,[rcx+rbx]
       vpmovmskb edx,xmm0
       test      edx,edx
       jne       near ptr M01_L17
       add       rbx,10
       jmp       near ptr M01_L03
M01_L13:
       vxorps    ymm0,ymm0,ymm0
       vpcmpeqb  ymm0,ymm0,[rcx+rbx]
       vpmovmskb edx,ymm0
       test      edx,edx
       jne       near ptr M01_L18
       add       rbx,20
       jmp       near ptr M01_L04
M01_L14:
       mov       eax,ebx
       neg       eax
       add       eax,7FFFFFFF
       and       eax,0FFFFFFE0
       cmp       rax,rbx
       jbe       short M01_L15
       vxorps    ymm0,ymm0,ymm0
       vpcmpeqb  ymm0,ymm0,[rcx+rbx]
       vpmovmskb eax,ymm0
       test      eax,eax
       jne       short M01_L19
       add       rbx,20
M01_L15:
       mov       eax,ebx
       neg       eax
       add       eax,7FFFFFFF
       and       eax,0FFFFFFF0
       cmp       rax,rbx
       jbe       short M01_L16
       vxorps    xmm0,xmm0,xmm0
       vpcmpeqb  xmm0,xmm0,[rcx+rbx]
       vpmovmskb eax,xmm0
       test      eax,eax
       jne       short M01_L20
       add       rbx,10
M01_L16:
       cmp       rbx,7FFFFFFF
       jae       short M01_L21
       mov       rax,rbx
       neg       rax
       add       rax,7FFFFFFF
       jmp       near ptr M01_L09
M01_L17:
       xor       eax,eax
       tzcnt     eax,edx
       add       eax,ebx
       jmp       near ptr M01_L07
M01_L18:
       xor       eax,eax
       tzcnt     eax,edx
       add       eax,ebx
       jmp       near ptr M01_L07
M01_L19:
       xor       ecx,ecx
       tzcnt     ecx,eax
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M01_L07
M01_L20:
       xor       ecx,ecx
       tzcnt     ecx,eax
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M01_L07
M01_L21:
       call      qword ptr [7FFF56A462E0]
       int       3
M01_L22:
       mov       eax,ebx
       jmp       near ptr M01_L07
M01_L23:
       lea       eax,[rbx+1]
       jmp       near ptr M01_L07
M01_L24:
       lea       eax,[rbx+2]
       jmp       near ptr M01_L07
M01_L25:
       lea       eax,[rbx+3]
       jmp       near ptr M01_L07
M01_L26:
       lea       eax,[rbx+4]
       jmp       near ptr M01_L07
M01_L27:
       lea       eax,[rbx+5]
       jmp       near ptr M01_L07
M01_L28:
       lea       eax,[rbx+6]
       jmp       near ptr M01_L07
M01_L29:
       lea       eax,[rbx+7]
       jmp       near ptr M01_L07
; Total bytes of code 666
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
M02_L00:
       mov       rbx,[rcx]
       mov       edx,[rcx+8]
       mov       rsi,rbx
       mov       edi,edx
       add       rdi,rsi
       cmp       edx,10
       jl        near ptr M02_L03
       cmp       dword ptr [rsp+3C],0
       jne       near ptr M02_L07
       mov       dword ptr [rsp+20],0D2F88E5B
       mov       dword ptr [rsp+24],34C114AA
       mov       dword ptr [rsp+28],0AED54A33
       mov       dword ptr [rsp+2C],109DD082
M02_L01:
       mov       rcx,rdi
       sub       rcx,rsi
       mov       rdx,rcx
       sar       rdx,3F
       and       rdx,0F
       add       rdx,rcx
       and       rdx,0FFFFFFFFFFFFFFF0
       sub       rcx,rdx
       mov       rdx,rdi
       sub       rdx,rcx
       mov       rcx,rdx
       cmp       rsi,rcx
       jae       short M02_L03
M02_L02:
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
       jb        short M02_L02
M02_L03:
       mov       rdx,rdi
       sub       rdx,rsi
       cmp       rdx,4
       jge       near ptr M02_L08
M02_L04:
       cmp       rsi,rdi
       jb        near ptr M02_L09
       mov       eax,[rsp+3C]
       mov       ecx,eax
       and       ecx,3
       cmp       eax,4
       jb        near ptr M02_L10
       rorx      edx,[rsp+20],1F
       rorx      r8d,[rsp+24],19
       add       edx,r8d
       rorx      r8d,[rsp+28],14
       add       edx,r8d
       rorx      r8d,[rsp+2C],0E
       add       edx,r8d
M02_L05:
       lea       eax,[rdx+rax*4]
       test      ecx,ecx
       jne       near ptr M02_L11
M02_L06:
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
M02_L07:
       mov       edx,[rsp+3C]
       and       edx,3
       dec       edx
       cmp       edx,2
       ja        near ptr M02_L01
       lea       rcx,[7FFF566BB3B0]
       mov       ecx,[rcx+rdx*4]
       lea       rax,[M02_L00]
       add       rcx,rax
       jmp       rcx
       mov       edx,[rbx]
       lea       rcx,[rsp+20]
       call      qword ptr [7FFF56A46358]
       lea       rsi,[rbx+4]
       mov       edx,[rsi]
       lea       rcx,[rsp+20]
       call      qword ptr [7FFF56A46358]
       add       rsi,4
       mov       edx,[rsi]
       lea       rcx,[rsp+20]
       call      qword ptr [7FFF56A46358]
       add       rsi,4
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
       jae       near ptr M02_L03
       jmp       near ptr M02_L02
M02_L08:
       mov       edx,[rsi]
       lea       rcx,[rsp+20]
       call      qword ptr [7FFF56A46358]
       add       rsi,4
       jmp       near ptr M02_L03
M02_L09:
       movzx     edx,byte ptr [rsi]
       lea       rcx,[rsp+20]
       call      qword ptr [7FFF56A46358]
       inc       rsi
       jmp       near ptr M02_L04
M02_L10:
       mov       edx,0C52BB1E4
       jmp       near ptr M02_L05
M02_L11:
       imul      edx,[rsp+30],0C2B2AE3D
       add       eax,edx
       rol       eax,11
       imul      eax,27D4EB2F
       cmp       ecx,1
       jbe       near ptr M02_L06
       imul      edx,[rsp+34],0C2B2AE3D
       add       edx,eax
       rol       edx,11
       imul      eax,edx,27D4EB2F
       cmp       ecx,2
       jbe       near ptr M02_L06
       imul      ecx,[rsp+38],0C2B2AE3D
       add       ecx,eax
       rol       ecx,11
       imul      eax,ecx,27D4EB2F
       jmp       near ptr M02_L06
; Total bytes of code 647
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.HashingAndEqualityBenchmarks.Baseline_ManagedString_GetHashCode()
;     public int Baseline_ManagedString_GetHashCode() => _str.GetHashCode();
;                                                        ^^^^^^^^^^^^^^^^^^
       mov       rcx,[rcx+8]
       mov       edx,[rcx+8]
       add       edx,edx
       add       rcx,0C
       mov       r8d,0B0C307AD
       mov       r9d,7861B75E
       jmp       qword ptr [7FFF56A34258]; System.Marvin.ComputeHash32(Byte ByRef, UInt32, UInt32, UInt32)
; Total bytes of code 31
```
```assembly
; System.Marvin.ComputeHash32(Byte ByRef, UInt32, UInt32, UInt32)
       cmp       edx,8
       jb        near ptr M01_L03
       mov       eax,edx
       shr       eax,3
       xchg      ax,ax
M01_L00:
       add       r8d,[rcx]
       mov       r10d,[rcx+4]
       xor       r9d,r8d
       rol       r8d,14
       add       r8d,r9d
       rol       r9d,9
       xor       r9d,r8d
       rol       r8d,1B
       add       r8d,r9d
       rol       r9d,13
       add       r10d,r8d
       mov       r8d,r9d
       xor       r8d,r10d
       rol       r10d,14
       add       r10d,r8d
       rol       r8d,9
       xor       r8d,r10d
       rol       r10d,1B
       add       r10d,r8d
       rol       r8d,13
       mov       r9d,r8d
       add       rcx,8
       dec       eax
       mov       r8d,r10d
       jne       short M01_L00
       test      dl,4
       jne       short M01_L04
M01_L01:
       mov       eax,edx
       and       rax,7
       mov       ecx,[rcx+rax-4]
       shr       ecx,8
       or        ecx,80000000
       not       edx
       shl       edx,3
       shrx      eax,ecx,edx
M01_L02:
       add       eax,r8d
       mov       ecx,r9d
       xor       ecx,eax
       rol       eax,14
       add       eax,ecx
       rol       ecx,9
       xor       ecx,eax
       rol       eax,1B
       add       eax,ecx
       rol       ecx,13
       xor       ecx,eax
       rol       eax,14
       add       eax,ecx
       rol       ecx,9
       xor       ecx,eax
       rol       eax,1B
       add       eax,ecx
       rol       ecx,13
       xor       eax,ecx
       ret
M01_L03:
       cmp       edx,4
       jae       short M01_L04
       mov       eax,80
       test      dl,1
       je        short M01_L06
       jmp       short M01_L05
M01_L04:
       add       r8d,[rcx]
       xor       r9d,r8d
       rol       r8d,14
       add       r8d,r9d
       rol       r9d,9
       xor       r9d,r8d
       rol       r8d,1B
       add       r8d,r9d
       rol       r9d,13
       jmp       short M01_L01
M01_L05:
       mov       eax,edx
       and       rax,2
       movzx     eax,byte ptr [rcx+rax]
       or        eax,8000
M01_L06:
       test      dl,2
       je        short M01_L02
       shl       eax,10
       movzx     ecx,word ptr [rcx]
       or        eax,ecx
       jmp       near ptr M01_L02
; Total bytes of code 265
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.HashingAndEqualityBenchmarks.StringView_Equals_SameContentDifferentPointers()
;         var view1 = ReadOnlyUtf8StringView.FromUtf8Span(_bytes1);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         var view2 = ReadOnlyUtf8StringView.FromUtf8Span(_bytes2);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         return view1.Equals(view2);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rcx+18]
       test      rax,rax
       je        short M00_L05
       lea       rdx,[rax+10]
       mov       eax,[rax+8]
M00_L00:
       mov       rcx,[rcx+20]
       test      rcx,rcx
       je        short M00_L06
       lea       r8,[rcx+10]
       mov       ecx,[rcx+8]
M00_L01:
       cmp       eax,ecx
       jne       short M00_L07
       cmp       rdx,r8
       je        near ptr M00_L22
       mov       rax,rdx
       mov       r10,r8
       mov       ecx,ecx
       cmp       rcx,8
       jb        short M00_L08
       cmp       rax,r10
       je        short M00_L03
       cmp       rcx,40
       jb        near ptr M00_L14
       xor       edx,edx
       add       rcx,0FFFFFFFFFFFFFFC0
       jne       near ptr M00_L13
M00_L02:
       vmovups   zmm0,[rax+rcx]
       vpcmpeqb  k1,zmm0,[r10+rcx]
       kortestq  k1,k1
       jae       near ptr M00_L21
M00_L03:
       mov       eax,1
M00_L04:
       vzeroupper
       ret
M00_L05:
       xor       edx,edx
       xor       eax,eax
       jmp       short M00_L00
M00_L06:
       xor       r8d,r8d
       xor       ecx,ecx
       jmp       short M00_L01
M00_L07:
       xor       eax,eax
       jmp       short M00_L04
M00_L08:
       cmp       rcx,4
       jae       short M00_L11
       xor       eax,eax
       mov       r10,rcx
       and       r10,2
       je        short M00_L09
       movzx     eax,word ptr [rdx]
       movzx     r9d,word ptr [r8]
       sub       eax,r9d
M00_L09:
       test      cl,1
       je        short M00_L10
       movzx     ecx,byte ptr [rdx+r10]
       movzx     edx,byte ptr [r8+r10]
       sub       ecx,edx
       or        eax,ecx
M00_L10:
       test      eax,eax
       sete      al
       movzx     eax,al
       jmp       short M00_L12
M00_L11:
       lea       rax,[rcx-4]
       mov       ecx,[rdx]
       sub       ecx,[r8]
       mov       edx,[rdx+rax]
       sub       edx,[r8+rax]
       or        ecx,edx
       sete      al
       movzx     eax,al
M00_L12:
       jmp       short M00_L04
M00_L13:
       vmovups   zmm0,[rax+rdx]
       vpcmpnequb k1,zmm0,[r10+rdx]
       kortestq  k1,k1
       jne       near ptr M00_L21
       add       rdx,40
       cmp       rcx,rdx
       ja        short M00_L13
       jmp       near ptr M00_L02
M00_L14:
       cmp       rcx,20
       jb        short M00_L17
       xor       edx,edx
       add       rcx,0FFFFFFFFFFFFFFE0
       je        short M00_L16
M00_L15:
       vmovups   ymm0,[rax+rdx]
       vpcmpnequb k1,ymm0,[r10+rdx]
       kortestd  k1,k1
       jne       near ptr M00_L21
       add       rdx,20
       cmp       rcx,rdx
       ja        short M00_L15
M00_L16:
       vmovups   ymm0,[rax+rcx]
       vpcmpeqb  k1,ymm0,[r10+rcx]
       kortestd  k1,k1
       jae       short M00_L21
       jmp       near ptr M00_L03
M00_L17:
       cmp       rcx,10
       jb        short M00_L20
       xor       edx,edx
       add       rcx,0FFFFFFFFFFFFFFF0
       je        short M00_L19
M00_L18:
       vmovups   xmm0,[rax+rdx]
       vpcmpnequb k1,xmm0,[r10+rdx]
       kortestw  k1,k1
       jne       short M00_L21
       add       rdx,10
       cmp       rcx,rdx
       ja        short M00_L18
M00_L19:
       vmovups   xmm0,[rax+rcx]
       vpcmpeqb  k1,xmm0,[r10+rcx]
       kortestw  k1,k1
       jae       short M00_L21
       jmp       near ptr M00_L03
M00_L20:
       lea       rax,[rcx-8]
       mov       rcx,[rdx]
       sub       rcx,[r8]
       mov       rdx,[rdx+rax]
       sub       rdx,[r8+rax]
       or        rcx,rdx
       sete      al
       movzx     eax,al
       jmp       near ptr M00_L12
M00_L21:
       xor       eax,eax
       jmp       near ptr M00_L04
M00_L22:
       mov       eax,1
       jmp       near ptr M00_L04
; Total bytes of code 444
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.HashingAndEqualityBenchmarks.CString_Equals_SameContentDifferentPointers()
;         return _cstr1.Equals(_cstr2);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       lea       rax,[rcx+50]
       mov       rbx,[rcx+58]
       mov       rsi,[rax]
       cmp       rsi,rbx
       je        near ptr M00_L05
       test      rsi,rsi
       je        near ptr M00_L06
       test      rbx,rbx
       je        near ptr M00_L06
       mov       rcx,rsi
       call      qword ptr [7FFF5682D068]; System.SpanHelpers.IndexOfNullByte(Byte*)
       mov       edi,eax
       test      edi,edi
       jl        near ptr M00_L07
       mov       rcx,rbx
       call      qword ptr [7FFF5682D068]; System.SpanHelpers.IndexOfNullByte(Byte*)
       test      eax,eax
       jl        short M00_L07
       cmp       edi,eax
       jne       short M00_L08
       cmp       rsi,rbx
       je        near ptr M00_L23
       mov       rcx,rsi
       mov       rdx,rbx
       mov       eax,eax
       cmp       rax,8
       jb        short M00_L09
       cmp       rcx,rdx
       je        short M00_L01
       cmp       rax,40
       jb        near ptr M00_L15
       xor       r8d,r8d
       add       rax,0FFFFFFFFFFFFFFC0
       jne       near ptr M00_L14
M00_L00:
       vmovups   zmm0,[rcx+rax]
       vpcmpeqb  k1,zmm0,[rdx+rax]
       kortestq  k1,k1
       jae       near ptr M00_L22
M00_L01:
       mov       eax,1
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
       call      qword ptr [7FFF56827D50]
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
       vmovups   zmm0,[rcx+r8]
       vpcmpnequb k1,zmm0,[rdx+r8]
       kortestq  k1,k1
       jne       near ptr M00_L22
       add       r8,40
       cmp       rax,r8
       ja        short M00_L14
       jmp       near ptr M00_L00
M00_L15:
       cmp       rax,20
       jb        short M00_L18
       xor       r8d,r8d
       add       rax,0FFFFFFFFFFFFFFE0
       je        short M00_L17
M00_L16:
       vmovups   ymm0,[rcx+r8]
       vpcmpnequb k1,ymm0,[rdx+r8]
       kortestd  k1,k1
       jne       near ptr M00_L22
       add       r8,20
       cmp       rax,r8
       ja        short M00_L16
M00_L17:
       vmovups   ymm0,[rcx+rax]
       vpcmpeqb  k1,ymm0,[rdx+rax]
       kortestd  k1,k1
       jae       short M00_L22
       jmp       near ptr M00_L01
M00_L18:
       cmp       rax,10
       jb        short M00_L21
       xor       r8d,r8d
       add       rax,0FFFFFFFFFFFFFFF0
       je        short M00_L20
M00_L19:
       vmovups   xmm0,[rcx+r8]
       vpcmpnequb k1,xmm0,[rdx+r8]
       kortestw  k1,k1
       jne       short M00_L22
       add       r8,10
       cmp       rax,r8
       ja        short M00_L19
M00_L20:
       vmovups   xmm0,[rcx+rax]
       vpcmpeqb  k1,xmm0,[rdx+rax]
       kortestw  k1,k1
       jae       short M00_L22
       jmp       near ptr M00_L01
M00_L21:
       add       rax,0FFFFFFFFFFFFFFF8
       mov       rcx,[rsi]
       sub       rcx,[rbx]
       mov       rdx,[rsi+rax]
       sub       rdx,[rbx+rax]
       or        rcx,rdx
       sete      al
       movzx     eax,al
       jmp       near ptr M00_L13
M00_L22:
       xor       eax,eax
       jmp       near ptr M00_L02
M00_L23:
       mov       ecx,1
       jmp       near ptr M00_L03
; Total bytes of code 505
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
       vpmovmskb eax,ymm0
       test      eax,eax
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
       tzcnt     eax,eax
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
       call      qword ptr [7FFF56A56298]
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
; Total bytes of code 643
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.HashingAndEqualityBenchmarks.NativeUtf8_GetHashCode()
;     public int NativeUtf8_GetHashCode() => _nativeUtf8.GetHashCode();
;                                            ^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rbx
       sub       rsp,40
       xor       eax,eax
       mov       [rsp+30],rax
       mov       rcx,[rcx+10]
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
       call      qword ptr [7FFF56A443D8]; SharpFFI.Primitives.Utf8.Utf8StringView.GetHashCodeLong(System.ReadOnlySpan`1<Byte>)
M00_L00:
       nop
       add       rsp,40
       pop       rbx
       ret
M00_L01:
       call      qword ptr [7FFF56817D50]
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
       call      qword ptr [7FFF56A443C0]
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
       jmp       qword ptr [7FFF56A44360]
M00_L04:
       lea       edx,[rbx-4]
       movsxd    rdx,edx
       mov       edx,[rax+rdx]
       mov       ecx,[rax]
       mov       r8d,ebx
       add       rsp,40
       pop       rbx
       jmp       qword ptr [7FFF56A443A8]
M00_L05:
       xor       ecx,ecx
       add       rsp,40
       pop       rbx
       jmp       qword ptr [7FFF56A44360]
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
       jne       near ptr M01_L07
       mov       dword ptr [rsp+20],4C1B0F76
       mov       dword ptr [rsp+24],0ADE395C5
       mov       dword ptr [rsp+28],27F7CB4E
       mov       dword ptr [rsp+2C],89C0519D
M01_L01:
       mov       rcx,rdi
       sub       rcx,rsi
       mov       rdx,rcx
       sar       rdx,3F
       and       rdx,0F
       add       rdx,rcx
       and       rdx,0FFFFFFFFFFFFFFF0
       sub       rcx,rdx
       mov       rdx,rdi
       sub       rdx,rcx
       mov       rcx,rdx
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
       jge       near ptr M01_L08
M01_L04:
       cmp       rsi,rdi
       jb        near ptr M01_L09
       mov       eax,[rsp+3C]
       mov       ecx,eax
       and       ecx,3
       cmp       eax,4
       jb        near ptr M01_L10
       rorx      edx,[rsp+20],1F
       rorx      r8d,[rsp+24],19
       add       edx,r8d
       rorx      r8d,[rsp+28],14
       add       edx,r8d
       rorx      r8d,[rsp+2C],0E
       add       edx,r8d
M01_L05:
       lea       eax,[rdx+rax*4]
       test      ecx,ecx
       jne       near ptr M01_L11
M01_L06:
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
M01_L07:
       mov       edx,[rsp+3C]
       and       edx,3
       dec       edx
       cmp       edx,2
       ja        near ptr M01_L01
       lea       rcx,[7FFF566BAD30]
       mov       ecx,[rcx+rdx*4]
       lea       rax,[M01_L00]
       add       rcx,rax
       jmp       rcx
       mov       edx,[rbx]
       lea       rcx,[rsp+20]
       call      qword ptr [7FFF56A46220]
       lea       rsi,[rbx+4]
       mov       edx,[rsi]
       lea       rcx,[rsp+20]
       call      qword ptr [7FFF56A46220]
       add       rsi,4
       mov       edx,[rsi]
       lea       rcx,[rsp+20]
       call      qword ptr [7FFF56A46220]
       add       rsi,4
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
       jae       near ptr M01_L03
       jmp       near ptr M01_L02
M01_L08:
       mov       edx,[rsi]
       lea       rcx,[rsp+20]
       call      qword ptr [7FFF56A46220]
       add       rsi,4
       jmp       near ptr M01_L03
M01_L09:
       movzx     edx,byte ptr [rsi]
       lea       rcx,[rsp+20]
       call      qword ptr [7FFF56A46220]
       inc       rsi
       jmp       near ptr M01_L04
M01_L10:
       mov       edx,3E4E32FF
       jmp       near ptr M01_L05
M01_L11:
       imul      edx,[rsp+30],0C2B2AE3D
       add       eax,edx
       rol       eax,11
       imul      eax,27D4EB2F
       cmp       ecx,1
       jbe       near ptr M01_L06
       imul      edx,[rsp+34],0C2B2AE3D
       add       edx,eax
       rol       edx,11
       imul      eax,edx,27D4EB2F
       cmp       ecx,2
       jbe       near ptr M01_L06
       imul      ecx,[rsp+38],0C2B2AE3D
       add       ecx,eax
       rol       ecx,11
       imul      eax,ecx,27D4EB2F
       jmp       near ptr M01_L06
; Total bytes of code 647
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.HashingAndEqualityBenchmarks.ReadOnlyUtf8CString_GetHashCode()
;     public int ReadOnlyUtf8CString_GetHashCode() => _cstr.GetHashCode();
;                                                     ^^^^^^^^^^^^^^^^^^^
       push      rbx
       sub       rsp,40
       xor       eax,eax
       mov       [rsp+30],rax
       mov       rbx,[rcx+48]
       test      rbx,rbx
       je        near ptr M00_L06
       mov       rcx,rbx
       call      qword ptr [7FFF5682D068]; System.SpanHelpers.IndexOfNullByte(Byte*)
       test      eax,eax
       jl        short M00_L01
       cmp       eax,10
       jbe       short M00_L02
       mov       [rsp+30],rbx
       mov       [rsp+38],eax
       lea       rcx,[rsp+30]
       call      qword ptr [7FFF56A543D8]; SharpFFI.Primitives.Utf8.Utf8StringView.GetHashCodeLong(System.ReadOnlySpan`1<Byte>)
M00_L00:
       nop
       add       rsp,40
       pop       rbx
       ret
M00_L01:
       call      qword ptr [7FFF56827D50]
       int       3
M00_L02:
       cmp       eax,4
       jl        short M00_L03
       cmp       eax,8
       jle       short M00_L04
       mov       [rsp+20],eax
       lea       r8d,[rax-8]
       movsxd    r8,r8d
       mov       r8d,[rbx+r8]
       add       eax,0FFFFFFFC
       mov       r9d,eax
       mov       r9d,[rbx+r9]
       mov       ecx,[rbx]
       mov       edx,[rbx+4]
       call      qword ptr [7FFF56A543C0]
       jmp       short M00_L00
M00_L03:
       test      eax,eax
       je        short M00_L05
       movzx     ecx,byte ptr [rbx]
       mov       edx,eax
       sar       edx,1
       movsxd    rdx,edx
       movzx     edx,byte ptr [rbx+rdx]
       shl       edx,8
       or        ecx,edx
       lea       edx,[rax-1]
       movsxd    rdx,edx
       movzx     edx,byte ptr [rbx+rdx]
       shl       edx,10
       or        ecx,edx
       shl       eax,18
       or        ecx,eax
       add       rsp,40
       pop       rbx
       jmp       qword ptr [7FFF56A54360]
M00_L04:
       lea       edx,[rax-4]
       movsxd    rdx,edx
       mov       edx,[rbx+rdx]
       mov       ecx,[rbx]
       mov       r8d,eax
       add       rsp,40
       pop       rbx
       jmp       qword ptr [7FFF56A543A8]
M00_L05:
       xor       ecx,ecx
       add       rsp,40
       pop       rbx
       jmp       qword ptr [7FFF56A54360]
M00_L06:
       xor       eax,eax
       jmp       near ptr M00_L00
; Total bytes of code 224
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
       call      qword ptr [7FFF56A562F8]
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
M02_L00:
       mov       rbx,[rcx]
       mov       edx,[rcx+8]
       mov       rsi,rbx
       mov       edi,edx
       add       rdi,rsi
       cmp       edx,10
       jl        near ptr M02_L03
       cmp       dword ptr [rsp+3C],0
       jne       near ptr M02_L07
       mov       dword ptr [rsp+20],531240BC
       mov       dword ptr [rsp+24],0B4DAC70B
       mov       dword ptr [rsp+28],2EEEFC94
       mov       dword ptr [rsp+2C],90B782E3
M02_L01:
       mov       rcx,rdi
       sub       rcx,rsi
       mov       rdx,rcx
       sar       rdx,3F
       and       rdx,0F
       add       rdx,rcx
       and       rdx,0FFFFFFFFFFFFFFF0
       sub       rcx,rdx
       mov       rdx,rdi
       sub       rdx,rcx
       mov       rcx,rdx
       cmp       rsi,rcx
       jae       short M02_L03
M02_L02:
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
       jb        short M02_L02
M02_L03:
       mov       rdx,rdi
       sub       rdx,rsi
       cmp       rdx,4
       jge       near ptr M02_L08
M02_L04:
       cmp       rsi,rdi
       jb        near ptr M02_L09
       mov       eax,[rsp+3C]
       mov       ecx,eax
       and       ecx,3
       cmp       eax,4
       jb        near ptr M02_L10
       rorx      edx,[rsp+20],1F
       rorx      r8d,[rsp+24],19
       add       edx,r8d
       rorx      r8d,[rsp+28],14
       add       edx,r8d
       rorx      r8d,[rsp+2C],0E
       add       edx,r8d
M02_L05:
       lea       eax,[rdx+rax*4]
       test      ecx,ecx
       jne       near ptr M02_L11
M02_L06:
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
M02_L07:
       mov       edx,[rsp+3C]
       and       edx,3
       dec       edx
       cmp       edx,2
       ja        near ptr M02_L01
       lea       rcx,[7FFF566CB390]
       mov       ecx,[rcx+rdx*4]
       lea       rax,[M02_L00]
       add       rcx,rax
       jmp       rcx
       mov       edx,[rbx]
       lea       rcx,[rsp+20]
       call      qword ptr [7FFF56A56370]
       lea       rsi,[rbx+4]
       mov       edx,[rsi]
       lea       rcx,[rsp+20]
       call      qword ptr [7FFF56A56370]
       add       rsi,4
       mov       edx,[rsi]
       lea       rcx,[rsp+20]
       call      qword ptr [7FFF56A56370]
       add       rsi,4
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
       jae       near ptr M02_L03
       jmp       near ptr M02_L02
M02_L08:
       mov       edx,[rsi]
       lea       rcx,[rsp+20]
       call      qword ptr [7FFF56A56370]
       add       rsi,4
       jmp       near ptr M02_L03
M02_L09:
       movzx     edx,byte ptr [rsi]
       lea       rcx,[rsp+20]
       call      qword ptr [7FFF56A56370]
       inc       rsi
       jmp       near ptr M02_L04
M02_L10:
       mov       edx,45456445
       jmp       near ptr M02_L05
M02_L11:
       imul      edx,[rsp+30],0C2B2AE3D
       add       eax,edx
       rol       eax,11
       imul      eax,27D4EB2F
       cmp       ecx,1
       jbe       near ptr M02_L06
       imul      edx,[rsp+34],0C2B2AE3D
       add       edx,eax
       rol       edx,11
       imul      eax,edx,27D4EB2F
       cmp       ecx,2
       jbe       near ptr M02_L06
       imul      ecx,[rsp+38],0C2B2AE3D
       add       ecx,eax
       rol       ecx,11
       imul      eax,ecx,27D4EB2F
       jmp       near ptr M02_L06
; Total bytes of code 647
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.HashingAndEqualityBenchmarks.Baseline_ManagedString_GetHashCode()
;     public int Baseline_ManagedString_GetHashCode() => _str.GetHashCode();
;                                                        ^^^^^^^^^^^^^^^^^^
       mov       rcx,[rcx+8]
       mov       edx,[rcx+8]
       add       edx,edx
       add       rcx,0C
       mov       r8d,8A7173EF
       mov       r9d,0BE23AA6A
       jmp       qword ptr [7FFF56A54270]; System.Marvin.ComputeHash32(Byte ByRef, UInt32, UInt32, UInt32)
; Total bytes of code 31
```
```assembly
; System.Marvin.ComputeHash32(Byte ByRef, UInt32, UInt32, UInt32)
       cmp       edx,8
       jb        near ptr M01_L03
       mov       eax,edx
       shr       eax,3
       xchg      ax,ax
M01_L00:
       add       r8d,[rcx]
       mov       r10d,[rcx+4]
       xor       r9d,r8d
       rol       r8d,14
       add       r8d,r9d
       rol       r9d,9
       xor       r9d,r8d
       rol       r8d,1B
       add       r8d,r9d
       rol       r9d,13
       add       r10d,r8d
       mov       r8d,r9d
       xor       r8d,r10d
       rol       r10d,14
       add       r10d,r8d
       rol       r8d,9
       xor       r8d,r10d
       rol       r10d,1B
       add       r10d,r8d
       rol       r8d,13
       mov       r9d,r8d
       add       rcx,8
       dec       eax
       mov       r8d,r10d
       jne       short M01_L00
       test      dl,4
       jne       short M01_L04
M01_L01:
       mov       eax,edx
       and       rax,7
       mov       ecx,[rcx+rax-4]
       shr       ecx,8
       or        ecx,80000000
       not       edx
       shl       edx,3
       shrx      eax,ecx,edx
M01_L02:
       add       eax,r8d
       mov       ecx,r9d
       xor       ecx,eax
       rol       eax,14
       add       eax,ecx
       rol       ecx,9
       xor       ecx,eax
       rol       eax,1B
       add       eax,ecx
       rol       ecx,13
       xor       ecx,eax
       rol       eax,14
       add       eax,ecx
       rol       ecx,9
       xor       ecx,eax
       rol       eax,1B
       add       eax,ecx
       rol       ecx,13
       xor       eax,ecx
       ret
M01_L03:
       cmp       edx,4
       jae       short M01_L04
       mov       eax,80
       test      dl,1
       je        short M01_L06
       jmp       short M01_L05
M01_L04:
       add       r8d,[rcx]
       xor       r9d,r8d
       rol       r8d,14
       add       r8d,r9d
       rol       r9d,9
       xor       r9d,r8d
       rol       r8d,1B
       add       r8d,r9d
       rol       r9d,13
       jmp       short M01_L01
M01_L05:
       mov       eax,edx
       and       rax,2
       movzx     eax,byte ptr [rcx+rax]
       or        eax,8000
M01_L06:
       test      dl,2
       je        short M01_L02
       shl       eax,10
       movzx     ecx,word ptr [rcx]
       or        eax,ecx
       jmp       near ptr M01_L02
; Total bytes of code 265
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.HashingAndEqualityBenchmarks.StringView_Equals_SameContentDifferentPointers()
;         var view1 = ReadOnlyUtf8StringView.FromUtf8Span(_bytes1);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         var view2 = ReadOnlyUtf8StringView.FromUtf8Span(_bytes2);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         return view1.Equals(view2);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rcx+18]
       test      rax,rax
       je        near ptr M00_L06
       lea       rdx,[rax+10]
       mov       eax,[rax+8]
M00_L00:
       mov       rcx,[rcx+20]
       test      rcx,rcx
       je        near ptr M00_L07
       lea       r8,[rcx+10]
       mov       ecx,[rcx+8]
M00_L01:
       cmp       eax,ecx
       jne       near ptr M00_L08
       cmp       rdx,r8
       je        near ptr M00_L22
       mov       rax,rdx
       mov       r10,r8
       mov       ecx,ecx
       cmp       rcx,8
       jb        near ptr M00_L09
       cmp       rax,r10
       je        short M00_L04
       cmp       rcx,40
       jb        near ptr M00_L14
       xor       edx,edx
       add       rcx,0FFFFFFFFFFFFFFC0
       je        short M00_L03
       vmovups   zmm0,[rax]
       vpcmpnequb k1,zmm0,[r10]
       kortestq  k1,k1
       jne       near ptr M00_L21
M00_L02:
       add       rdx,40
       cmp       rcx,rdx
       jbe       short M00_L03
       vmovups   zmm0,[rax+rdx]
       vpcmpnequb k1,zmm0,[r10+rdx]
       kortestq  k1,k1
       jne       near ptr M00_L21
       jmp       short M00_L02
M00_L03:
       vmovups   zmm0,[rax+rcx]
       vpcmpeqb  k1,zmm0,[r10+rcx]
       kortestq  k1,k1
       jae       near ptr M00_L21
M00_L04:
       mov       eax,1
M00_L05:
       vzeroupper
       ret
M00_L06:
       xor       edx,edx
       xor       eax,eax
       jmp       near ptr M00_L00
M00_L07:
       xor       r8d,r8d
       xor       ecx,ecx
       jmp       near ptr M00_L01
M00_L08:
       xor       eax,eax
       jmp       short M00_L05
M00_L09:
       cmp       rcx,4
       jae       short M00_L12
       xor       eax,eax
       mov       r10,rcx
       and       r10,2
       je        short M00_L10
       movzx     eax,word ptr [rdx]
       movzx     r9d,word ptr [r8]
       sub       eax,r9d
M00_L10:
       test      cl,1
       je        short M00_L11
       movzx     ecx,byte ptr [rdx+r10]
       movzx     edx,byte ptr [r8+r10]
       sub       ecx,edx
       or        eax,ecx
M00_L11:
       test      eax,eax
       sete      al
       movzx     eax,al
       jmp       short M00_L13
M00_L12:
       lea       rax,[rcx-4]
       mov       ecx,[rdx]
       sub       ecx,[r8]
       mov       edx,[rdx+rax]
       sub       edx,[r8+rax]
       or        ecx,edx
       sete      al
       movzx     eax,al
M00_L13:
       jmp       short M00_L05
M00_L14:
       cmp       rcx,20
       jb        short M00_L17
       xor       edx,edx
       add       rcx,0FFFFFFFFFFFFFFE0
       je        short M00_L16
M00_L15:
       vmovups   ymm0,[rax+rdx]
       vpcmpnequb k1,ymm0,[r10+rdx]
       kortestd  k1,k1
       jne       near ptr M00_L21
       add       rdx,20
       cmp       rcx,rdx
       ja        short M00_L15
M00_L16:
       vmovups   ymm0,[rax+rcx]
       vpcmpeqb  k1,ymm0,[r10+rcx]
       kortestd  k1,k1
       jae       short M00_L21
       jmp       near ptr M00_L04
M00_L17:
       cmp       rcx,10
       jb        short M00_L20
       xor       edx,edx
       add       rcx,0FFFFFFFFFFFFFFF0
       je        short M00_L19
M00_L18:
       vmovups   xmm0,[rax+rdx]
       vpcmpnequb k1,xmm0,[r10+rdx]
       kortestw  k1,k1
       jne       short M00_L21
       add       rdx,10
       cmp       rcx,rdx
       ja        short M00_L18
M00_L19:
       vmovups   xmm0,[rax+rcx]
       vpcmpeqb  k1,xmm0,[r10+rcx]
       kortestw  k1,k1
       jae       short M00_L21
       jmp       near ptr M00_L04
M00_L20:
       lea       rax,[rcx-8]
       mov       rcx,[rdx]
       sub       rcx,[r8]
       mov       rdx,[rdx+rax]
       sub       rdx,[r8+rax]
       or        rcx,rdx
       sete      al
       movzx     eax,al
       jmp       near ptr M00_L13
M00_L21:
       xor       eax,eax
       jmp       near ptr M00_L05
M00_L22:
       mov       eax,1
       jmp       near ptr M00_L05
; Total bytes of code 483
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.HashingAndEqualityBenchmarks.CString_Equals_SameContentDifferentPointers()
;         return _cstr1.Equals(_cstr2);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       lea       rax,[rcx+50]
       mov       rbx,[rcx+58]
       mov       rsi,[rax]
       cmp       rsi,rbx
       je        near ptr M00_L06
       test      rsi,rsi
       je        near ptr M00_L07
       test      rbx,rbx
       je        near ptr M00_L07
       mov       rcx,rsi
       call      qword ptr [7FFF5682D068]; System.SpanHelpers.IndexOfNullByte(Byte*)
       mov       edi,eax
       test      edi,edi
       jl        near ptr M00_L08
       mov       rcx,rbx
       call      qword ptr [7FFF5682D068]; System.SpanHelpers.IndexOfNullByte(Byte*)
       test      eax,eax
       jl        near ptr M00_L08
       cmp       edi,eax
       jne       near ptr M00_L09
       cmp       rsi,rbx
       je        near ptr M00_L23
       mov       rcx,rsi
       mov       rdx,rbx
       mov       eax,eax
       cmp       rax,8
       jb        near ptr M00_L10
       cmp       rcx,rdx
       je        short M00_L02
       cmp       rax,40
       jb        near ptr M00_L15
       xor       r8d,r8d
       add       rax,0FFFFFFFFFFFFFFC0
       je        short M00_L01
       vmovups   zmm0,[rcx]
       vpcmpnequb k1,zmm0,[rdx]
       kortestq  k1,k1
       jne       near ptr M00_L22
M00_L00:
       add       r8,40
       cmp       rax,r8
       jbe       short M00_L01
       vmovups   zmm0,[rcx+r8]
       vpcmpnequb k1,zmm0,[rdx+r8]
       kortestq  k1,k1
       jne       near ptr M00_L22
       jmp       short M00_L00
M00_L01:
       vmovups   zmm0,[rcx+rax]
       vpcmpeqb  k1,zmm0,[rdx+rax]
       kortestq  k1,k1
       jae       near ptr M00_L22
M00_L02:
       mov       eax,1
M00_L03:
       mov       ecx,eax
M00_L04:
       mov       eax,ecx
M00_L05:
       vzeroupper
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M00_L06:
       mov       eax,1
       jmp       short M00_L05
M00_L07:
       xor       eax,eax
       jmp       short M00_L05
M00_L08:
       call      qword ptr [7FFF56827D50]
       int       3
M00_L09:
       xor       eax,eax
       jmp       short M00_L03
M00_L10:
       cmp       rax,4
       jae       short M00_L13
       xor       ecx,ecx
       mov       rdx,rax
       and       rdx,2
       je        short M00_L11
       movzx     ecx,word ptr [rsi]
       movzx     r8d,word ptr [rbx]
       sub       ecx,r8d
M00_L11:
       test      al,1
       je        short M00_L12
       movzx     eax,byte ptr [rsi+rdx]
       movzx     edx,byte ptr [rbx+rdx]
       sub       eax,edx
       or        ecx,eax
M00_L12:
       test      ecx,ecx
       sete      al
       movzx     eax,al
       jmp       short M00_L14
M00_L13:
       add       rax,0FFFFFFFFFFFFFFFC
       mov       ecx,[rsi]
       sub       ecx,[rbx]
       mov       edx,[rsi+rax]
       sub       edx,[rbx+rax]
       or        ecx,edx
       sete      al
       movzx     eax,al
M00_L14:
       jmp       short M00_L03
M00_L15:
       cmp       rax,20
       jb        short M00_L18
       xor       r8d,r8d
       add       rax,0FFFFFFFFFFFFFFE0
       je        short M00_L17
M00_L16:
       vmovups   ymm0,[rcx+r8]
       vpcmpnequb k1,ymm0,[rdx+r8]
       kortestd  k1,k1
       jne       near ptr M00_L22
       add       r8,20
       cmp       rax,r8
       ja        short M00_L16
M00_L17:
       vmovups   ymm0,[rcx+rax]
       vpcmpeqb  k1,ymm0,[rdx+rax]
       kortestd  k1,k1
       jae       short M00_L22
       jmp       near ptr M00_L02
M00_L18:
       cmp       rax,10
       jb        short M00_L21
       xor       r8d,r8d
       add       rax,0FFFFFFFFFFFFFFF0
       je        short M00_L20
M00_L19:
       vmovups   xmm0,[rcx+r8]
       vpcmpnequb k1,xmm0,[rdx+r8]
       kortestw  k1,k1
       jne       short M00_L22
       add       r8,10
       cmp       rax,r8
       ja        short M00_L19
M00_L20:
       vmovups   xmm0,[rcx+rax]
       vpcmpeqb  k1,xmm0,[rdx+rax]
       kortestw  k1,k1
       jae       short M00_L22
       jmp       near ptr M00_L02
M00_L21:
       add       rax,0FFFFFFFFFFFFFFF8
       mov       rcx,[rsi]
       sub       rcx,[rbx]
       mov       rdx,[rsi+rax]
       sub       rdx,[rbx+rax]
       or        rcx,rdx
       sete      al
       movzx     eax,al
       jmp       near ptr M00_L14
M00_L22:
       xor       eax,eax
       jmp       near ptr M00_L03
M00_L23:
       mov       ecx,1
       jmp       near ptr M00_L04
; Total bytes of code 534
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
       vpmovmskb eax,ymm0
       test      eax,eax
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
       tzcnt     ecx,eax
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
       call      qword ptr [7FFF56A562B0]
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

