## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.BooleanAndFormattingBenchmarks.Bool8_MarshalRoundtrip()
;         => Bool8Marshaller.ConvertToUnmanaged(Bool8Marshaller.ConvertToManaged(_rawByteDirty));
;            ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       cmp       byte ptr [rcx+4C],0
       setne     al
       movzx     eax,al
       test      eax,eax
       setne     al
       movzx     eax,al
       ret
; Total bytes of code 19
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.BooleanAndFormattingBenchmarks.Bool32_MarshalRoundtrip()
;         => Bool32Marshaller.ConvertToUnmanaged(Bool32Marshaller.ConvertToManaged(_rawUIntDirty));
;            ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       cmp       dword ptr [rcx+48],0
       setne     al
       movzx     eax,al
       ret
; Total bytes of code 11
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.BooleanAndFormattingBenchmarks.Bool8_Equals()
;         => _b8Dirty == _b8True;
;            ^^^^^^^^^^^^^^^^^^^
       movzx     eax,byte ptr [rcx+51]
       movzx     ecx,byte ptr [rcx+50]
       test      eax,eax
       setne     al
       movzx     eax,al
       test      ecx,ecx
       setne     cl
       movzx     ecx,cl
       cmp       eax,ecx
       sete      al
       movzx     eax,al
       ret
; Total bytes of code 33
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.BooleanAndFormattingBenchmarks.Bool8_LessThan()
;         => _b8False < _b8Dirty;
;            ^^^^^^^^^^^^^^^^^^^
       movzx     eax,byte ptr [rcx+4F]
       movzx     ecx,byte ptr [rcx+51]
       test      eax,eax
       setne     al
       movzx     eax,al
       test      ecx,ecx
       setne     cl
       movzx     ecx,cl
       cmp       eax,ecx
       setl      al
       movzx     eax,al
       ret
; Total bytes of code 33
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.BooleanAndFormattingBenchmarks.Bool8_CompareTo()
;         => _b8Dirty.CompareTo(_b8False);
;            ^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       lea       rax,[rcx+51]
       movzx     ecx,byte ptr [rcx+4F]
       cmp       byte ptr [rax],0
       setne     al
       movzx     eax,al
       test      ecx,ecx
       setne     cl
       movzx     ecx,cl
       cmp       eax,ecx
       setg      dl
       movzx     edx,dl
       mov       r8d,0FFFFFFFF
       mov       eax,r8d
       cmovge    eax,edx
       ret
; Total bytes of code 46
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.BooleanAndFormattingBenchmarks.Bool32_CompareTo()
;         => _b32Dirty.CompareTo(_b32False);
;            ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       lea       rax,[rcx+5C]
       mov       ecx,[rcx+54]
       cmp       dword ptr [rax],0
       setne     al
       movzx     eax,al
       test      ecx,ecx
       setne     cl
       movzx     ecx,cl
       cmp       eax,ecx
       setg      dl
       movzx     edx,dl
       mov       r8d,0FFFFFFFF
       mov       eax,r8d
       cmovge    eax,edx
       ret
; Total bytes of code 45
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.BooleanAndFormattingBenchmarks.Baseline_ManagedBool_CompareTo()
;         => _managedTrue.CompareTo(_managedFalse);
;            ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       lea       rax,[rcx+4E]
       movzx     eax,byte ptr [rax]
       movzx     ecx,byte ptr [rcx+4D]
       cmp       eax,ecx
       je        short M00_L01
       mov       ecx,1
       mov       edx,0FFFFFFFF
       test      eax,eax
       mov       eax,edx
       cmovne    eax,ecx
M00_L00:
       ret
M00_L01:
       xor       eax,eax
       jmp       short M00_L00
; Total bytes of code 37
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.BooleanAndFormattingBenchmarks.Bool8_TryParse_Utf8_TrueClean()
;         => Bool8.TryParse((ReadOnlySpan<byte>)_utf8True, out var result) ? result.Value : (byte)255;
;            ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,70
       vxorps    xmm4,xmm4,xmm4
       vmovdqu32 [rsp+20],zmm4
       vmovdqa   xmmword ptr [rsp+60],xmm4
       mov       rcx,[rcx+8]
       test      rcx,rcx
       je        near ptr M00_L10
       lea       rax,[rcx+10]
       mov       ecx,[rcx+8]
M00_L00:
       mov       [rsp+60],rax
       mov       [rsp+68],ecx
       cmp       dword ptr [rsp+68],0
       je        short M00_L05
M00_L01:
       mov       rcx,[rsp+60]
       mov       eax,[rsp+68]
       test      eax,eax
       je        near ptr M00_L30
       movzx     edx,byte ptr [rcx]
       cmp       edx,7F
       ja        near ptr M00_L11
       mov       ebx,1
M00_L02:
       mov       esi,edx
M00_L03:
       cmp       esi,7F
       ja        near ptr M00_L16
       mov       ecx,esi
       mov       rax,7FFFB58C7188
       test      byte ptr [rax+rcx],80
       jne       near ptr M00_L17
M00_L04:
       test      esi,esi
       je        near ptr M00_L17
M00_L05:
       cmp       dword ptr [rsp+68],0
       je        short M00_L08
       mov       rbx,[rsp+60]
       mov       esi,[rsp+68]
       lea       edi,[rsi-1]
       cmp       edi,esi
       jae       near ptr M00_L23
       mov       ecx,edi
       movzx     ecx,byte ptr [rbx+rcx]
       cmp       ecx,7F
       ja        near ptr M00_L18
       mov       dword ptr [rsp+50],1
       mov       [rsp+58],ecx
M00_L06:
       mov       ecx,[rsp+58]
       cmp       ecx,7F
       ja        near ptr M00_L25
       mov       rax,7FFFB58C7188
       test      byte ptr [rax+rcx],80
       jne       near ptr M00_L26
M00_L07:
       cmp       dword ptr [rsp+58],0
       je        near ptr M00_L26
M00_L08:
       mov       rbx,[rsp+60]
       mov       esi,[rsp+68]
       cmp       esi,4
       jne       near ptr M00_L28
       mov       rcx,rbx
       mov       rdx,1F17AAD5070
       mov       r8d,4
       call      qword ptr [7FFF58A84468]; System.Text.Ascii.EqualsIgnoreCase[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib],[System.Text.Ascii+PlainLoader`1[[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](Byte ByRef, Byte ByRef, UIntPtr)
       test      eax,eax
       je        near ptr M00_L28
       mov       eax,1
M00_L09:
       add       rsp,70
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M00_L10:
       xor       eax,eax
       xor       ecx,ecx
       jmp       near ptr M00_L00
M00_L11:
       mov       ebx,1
       lea       r8d,[rdx-0C2]
       cmp       r8d,32
       ja        near ptr M00_L14
       add       edx,0FFFFFF3E
       shl       edx,6
       cmp       eax,1
       jle       near ptr M00_L13
       movzx     r8d,byte ptr [rcx+1]
       movsx     r8,r8b
       cmp       r8d,0FFFFFFC0
       jge       near ptr M00_L14
       lea       edx,[rdx+r8+100]
       cmp       edx,800
       jb        near ptr M00_L12
       lea       r8d,[rdx-820]
       cmp       r8d,4EF
       ja        near ptr M00_L14
       lea       r8d,[rdx-0B60]
       cmp       r8d,1F
       jbe       short M00_L14
       lea       r8d,[rdx-0C00]
       cmp       r8d,0F
       jbe       short M00_L14
       mov       ebx,2
       cmp       eax,2
       jle       short M00_L13
       movzx     r8d,byte ptr [rcx+2]
       movsx     r8,r8b
       cmp       r8d,0FFFFFFC0
       jge       short M00_L14
       shl       edx,6
       lea       edx,[rdx+r8-1FF80]
       cmp       edx,0FFFF
       jbe       short M00_L12
       mov       ebx,3
       cmp       eax,3
       jle       short M00_L13
       movzx     r8d,byte ptr [rcx+3]
       movsx     r8,r8b
       cmp       r8d,0FFFFFFC0
       jge       short M00_L14
       shl       edx,6
       lea       edx,[rdx+r8-3FFF80]
M00_L12:
       inc       ebx
       jmp       near ptr M00_L02
M00_L13:
       mov       esi,0FFFD
       mov       ecx,2
       jmp       short M00_L15
M00_L14:
       mov       esi,0FFFD
       mov       ecx,3
M00_L15:
       test      ecx,ecx
       jne       near ptr M00_L05
       jmp       near ptr M00_L03
M00_L16:
       cmp       esi,0FFFF
       ja        near ptr M00_L04
       movzx     ecx,si
       call      qword ptr [7FFF58A86208]
       test      eax,eax
       je        near ptr M00_L04
M00_L17:
       cmp       ebx,[rsp+68]
       ja        near ptr M00_L27
       mov       ecx,ebx
       add       rcx,[rsp+60]
       mov       edx,[rsp+68]
       sub       edx,ebx
       mov       [rsp+60],rcx
       mov       [rsp+68],edx
       cmp       dword ptr [rsp+68],0
       jne       near ptr M00_L01
       jmp       near ptr M00_L05
M00_L18:
       test      cl,40
       je        short M00_L19
       mov       ecx,edi
       add       rcx,rbx
       mov       edx,esi
       sub       edx,edi
       mov       [rsp+30],rcx
       mov       [rsp+38],edx
       lea       rcx,[rsp+30]
       lea       rdx,[rsp+58]
       lea       r8,[rsp+50]
       call      qword ptr [7FFF58A843C0]; System.Text.Rune.DecodeFromUtf8(System.ReadOnlySpan`1<Byte>, System.Text.Rune ByRef, Int32 ByRef)
       jmp       near ptr M00_L24
M00_L19:
       mov       ecx,3
       test      ecx,ecx
       jle       short M00_L21
M00_L20:
       dec       edi
       cmp       edi,esi
       jae       short M00_L21
       mov       edx,edi
       cmp       byte ptr [rbx+rdx],0C0
       jge       short M00_L22
       dec       ecx
       test      ecx,ecx
       jg        short M00_L20
M00_L21:
       mov       dword ptr [rsp+58],0FFFD
       mov       dword ptr [rsp+50],1
       jmp       near ptr M00_L08
M00_L22:
       mov       ecx,edi
       add       rcx,rbx
       sub       esi,edi
       mov       [rsp+30],rcx
       mov       [rsp+38],esi
       lea       rcx,[rsp+30]
       lea       rdx,[rsp+48]
       lea       r8,[rsp+40]
       call      qword ptr [7FFF58A843C0]; System.Text.Rune.DecodeFromUtf8(System.ReadOnlySpan`1<Byte>, System.Text.Rune ByRef, Int32 ByRef)
       cmp       [rsp+40],esi
       jne       short M00_L21
       mov       ecx,[rsp+40]
       mov       [rsp+50],ecx
       mov       ecx,[rsp+48]
       mov       [rsp+58],ecx
       jmp       short M00_L24
M00_L23:
       mov       dword ptr [rsp+58],0FFFD
       xor       ecx,ecx
       mov       [rsp+50],ecx
       jmp       near ptr M00_L08
M00_L24:
       test      eax,eax
       jne       near ptr M00_L08
       jmp       near ptr M00_L06
M00_L25:
       cmp       ecx,0FFFF
       ja        near ptr M00_L07
       movzx     ecx,cx
       call      qword ptr [7FFF58A86208]
       test      eax,eax
       je        near ptr M00_L07
M00_L26:
       mov       eax,[rsp+50]
       mov       ecx,[rsp+68]
       sub       ecx,eax
       cmp       ecx,[rsp+68]
       ja        short M00_L27
       mov       rax,[rsp+60]
       mov       [rsp+60],rax
       mov       [rsp+68],ecx
       jmp       near ptr M00_L05
M00_L27:
       call      qword ptr [7FFF58857D50]
       int       3
M00_L28:
       mov       [rsp+30],rbx
       mov       [rsp+38],esi
       mov       rcx,1F17AAD5078
       mov       [rsp+20],rcx
       mov       dword ptr [rsp+28],5
       lea       rcx,[rsp+30]
       lea       rdx,[rsp+20]
       call      qword ptr [7FFF58A84360]; System.Text.Ascii.EqualsIgnoreCase(System.ReadOnlySpan`1<Byte>, System.ReadOnlySpan`1<Byte>)
       test      eax,eax
       je        short M00_L29
       xor       eax,eax
       jmp       near ptr M00_L09
M00_L29:
       mov       eax,0FF
       add       rsp,70
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M00_L30:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 975
```
```assembly
; System.Text.Ascii.EqualsIgnoreCase[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib],[System.Text.Ascii+PlainLoader`1[[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](Byte ByRef, Byte ByRef, UIntPtr)
       cmp       r8,10
       jae       short M01_L04
       xor       eax,eax
       test      r8,r8
       je        short M01_L02
M01_L00:
       movzx     r10d,byte ptr [rcx+rax]
       movzx     r9d,byte ptr [rdx+rax]
       mov       r11d,r10d
       or        r11d,r9d
       cmp       r11d,7F
       ja        near ptr M01_L13
       cmp       r10d,r9d
       jne       short M01_L03
M01_L01:
       inc       rax
       cmp       rax,r8
       jb        short M01_L00
M01_L02:
       mov       eax,1
       vzeroupper
       ret
M01_L03:
       or        r10d,20
       lea       r11d,[r10-61]
       cmp       r11d,19
       ja        near ptr M01_L13
       or        r9d,20
       cmp       r10d,r9d
       jne       near ptr M01_L13
       jmp       short M01_L01
M01_L04:
       cmp       r8,40
       jb        near ptr M01_L07
       lea       rax,[rcx+r8-40]
       lea       r10,[rdx+r8-40]
       vbroadcastss zmm0,dword ptr [7FFF586FC5A8]
       vbroadcastss zmm1,dword ptr [7FFF586FC5AC]
       vbroadcastss zmm2,dword ptr [7FFF586FC5B0]
M01_L05:
       vmovups   zmm3,[rcx]
       vmovups   zmm4,[rdx]
       vpord     zmm5,zmm3,zmm4
       vpmovb2m  k1,zmm5
       kmovq     r9,k1
       test      r9,r9
       jne       near ptr M01_L13
       vpcmpnequb k1,zmm3,zmm4
       vpmovm2b  zmm5,k1
       vptestmb  k1,zmm5,zmm5
       kortestq  k1,k1
       je        short M01_L06
       vpord     zmm3,zmm3,zmm0
       vpord     zmm4,zmm4,zmm0
       vpsubb    zmm16,zmm3,zmm1
       vpandd    zmm5,zmm16,zmm5
       vpcmpnleub k1,zmm5,zmm2
       kortestq  k1,k1
       setne     r9b
       movzx     r9d,r9b
       vpcmpnequb k1,zmm3,zmm4
       kortestq  k1,k1
       setne     r11b
       movzx     r11d,r11b
       or        r9d,r11d
       jne       near ptr M01_L13
M01_L06:
       add       rdx,40
       add       rcx,40
       cmp       rdx,r10
       jbe       near ptr M01_L05
       test      r8b,3F
       je        near ptr M01_L02
       vmovups   zmm3,[rax]
       vmovups   zmm4,[r10]
       vpord     zmm5,zmm3,zmm4
       vpmovb2m  k1,zmm5
       kmovq     r8,k1
       test      r8,r8
       jne       near ptr M01_L13
       vpcmpnequb k1,zmm3,zmm4
       vpmovm2b  zmm5,k1
       vptestmb  k1,zmm5,zmm5
       kortestq  k1,k1
       je        near ptr M01_L02
       vpord     zmm3,zmm3,zmm0
       vpord     zmm4,zmm4,zmm0
       vpsubb    zmm0,zmm3,zmm1
       vpandd    zmm0,zmm0,zmm5
       vpcmpnleub k1,zmm0,zmm2
       kortestq  k1,k1
       setne     al
       movzx     eax,al
       vpcmpnequb k1,zmm3,zmm4
       kortestq  k1,k1
       setne     cl
       movzx     ecx,cl
       or        eax,ecx
       je        near ptr M01_L02
       jmp       near ptr M01_L13
M01_L07:
       cmp       r8,20
       jb        near ptr M01_L10
       lea       rax,[rcx+r8-20]
       lea       r10,[rdx+r8-20]
       vbroadcastss ymm0,dword ptr [7FFF586FC5A8]
       vbroadcastss ymm1,dword ptr [7FFF586FC5AC]
       vbroadcastss ymm2,dword ptr [7FFF586FC5B0]
M01_L08:
       vmovups   ymm3,[rcx]
       vmovups   ymm4,[rdx]
       vmovaps   ymm5,ymm3
       vpternlogd ymm5,ymm4,dword bcst [7FFF586FC5B4],0A8
       vptest    ymm5,ymm5
       jne       near ptr M01_L13
       vpcmpnequb k1,ymm3,ymm4
       vpmovm2b  ymm5,k1
       vptest    ymm5,ymm5
       je        short M01_L09
       vpor      ymm3,ymm3,ymm0
       vpor      ymm4,ymm4,ymm0
       vpsubb    ymm16,ymm3,ymm1
       vpandd    ymm5,ymm16,ymm5
       vpcmpnleub k1,ymm5,ymm2
       kortestd  k1,k1
       setne     r9b
       movzx     r9d,r9b
       vpcmpnequb k1,ymm3,ymm4
       kortestd  k1,k1
       setne     r11b
       movzx     r11d,r11b
       or        r9d,r11d
       jne       near ptr M01_L13
M01_L09:
       add       rdx,20
       add       rcx,20
       cmp       rdx,r10
       jbe       near ptr M01_L08
       test      r8b,1F
       je        near ptr M01_L02
       vmovups   ymm3,[rax]
       vmovups   ymm4,[r10]
       vmovaps   ymm5,ymm3
       vpternlogd ymm5,ymm4,dword bcst [7FFF586FC5B4],0A8
       vptest    ymm5,ymm5
       jne       near ptr M01_L13
       vpcmpnequb k1,ymm3,ymm4
       vpmovm2b  ymm5,k1
       vptest    ymm5,ymm5
       je        near ptr M01_L02
       vpor      ymm3,ymm3,ymm0
       vpor      ymm4,ymm4,ymm0
       vpsubb    ymm0,ymm3,ymm1
       vpand     ymm0,ymm0,ymm5
       vpcmpnleub k1,ymm0,ymm2
       kortestd  k1,k1
       setne     r8b
       movzx     r8d,r8b
       vpcmpnequb k1,ymm3,ymm4
       kortestd  k1,k1
       setne     al
       movzx     eax,al
       or        eax,r8d
       je        near ptr M01_L02
       jmp       near ptr M01_L13
M01_L10:
       mov       rax,rcx
       lea       rcx,[rax+r8-10]
       lea       r10,[rdx+r8-10]
       vbroadcastss xmm0,dword ptr [7FFF586FC5A8]
       vbroadcastss xmm1,dword ptr [7FFF586FC5AC]
       vbroadcastss xmm2,dword ptr [7FFF586FC5B0]
M01_L11:
       vmovups   xmm3,[rax]
       vmovups   xmm4,[rdx]
       vmovaps   xmm5,xmm3
       vpternlogd xmm5,xmm4,dword bcst [7FFF586FC5B4],0A8
       vptest    xmm5,xmm5
       jne       near ptr M01_L13
       vpcmpnequb k1,xmm3,xmm4
       vpmovm2b  xmm5,k1
       vptest    xmm5,xmm5
       je        short M01_L12
       vpor      xmm3,xmm3,xmm0
       vpor      xmm4,xmm4,xmm0
       vpsubb    xmm16,xmm3,xmm1
       vpandd    xmm5,xmm16,xmm5
       vpcmpnleub k1,xmm5,xmm2
       kortestw  k1,k1
       setne     r9b
       movzx     r9d,r9b
       vpcmpnequb k1,xmm3,xmm4
       kortestw  k1,k1
       setne     r11b
       movzx     r11d,r11b
       or        r9d,r11d
       jne       near ptr M01_L13
M01_L12:
       add       rdx,10
       add       rax,10
       cmp       rdx,r10
       jbe       near ptr M01_L11
       test      r8b,0F
       je        near ptr M01_L02
       vmovups   xmm3,[rcx]
       vmovups   xmm4,[r10]
       vmovaps   xmm5,xmm3
       vpternlogd xmm5,xmm4,dword bcst [7FFF586FC5B4],0A8
       vptest    xmm5,xmm5
       jne       short M01_L13
       vpcmpnequb k1,xmm3,xmm4
       vpmovm2b  xmm5,k1
       vptest    xmm5,xmm5
       je        near ptr M01_L02
       vpor      xmm3,xmm3,xmm0
       vpor      xmm4,xmm4,xmm0
       vpsubb    xmm0,xmm3,xmm1
       vpand     xmm0,xmm0,xmm5
       vpcmpnleub k1,xmm0,xmm2
       kortestw  k1,k1
       setne     al
       movzx     eax,al
       vpcmpnequb k1,xmm3,xmm4
       kortestw  k1,k1
       setne     cl
       movzx     ecx,cl
       or        eax,ecx
       je        near ptr M01_L02
M01_L13:
       xor       eax,eax
       vzeroupper
       ret
; Total bytes of code 1080
```
```assembly
; System.Text.Rune.DecodeFromUtf8(System.ReadOnlySpan`1<Byte>, System.Text.Rune ByRef, Int32 ByRef)
       mov       rax,[rcx]
       mov       ecx,[rcx+8]
       xor       r10d,r10d
       test      ecx,ecx
       je        near ptr M02_L03
       movzx     r9d,byte ptr [rax]
       cmp       r9d,7F
       ja        short M02_L01
       mov       dword ptr [r8],1
M02_L00:
       mov       [rdx],r9d
       xor       eax,eax
       ret
M02_L01:
       mov       r10d,1
       lea       r11d,[r9-0C2]
       cmp       r11d,32
       ja        near ptr M02_L04
       add       r9d,0FFFFFF3E
       shl       r9d,6
       cmp       ecx,1
       jle       near ptr M02_L03
       movzx     r11d,byte ptr [rax+1]
       movsx     r11,r11b
       cmp       r11d,0FFFFFFC0
       jge       near ptr M02_L04
       lea       r9d,[r9+r11+100]
       cmp       r9d,800
       jb        near ptr M02_L02
       lea       r11d,[r9-820]
       cmp       r11d,4EF
       ja        near ptr M02_L04
       lea       r11d,[r9-0B60]
       cmp       r11d,1F
       jbe       near ptr M02_L04
       lea       r11d,[r9-0C00]
       cmp       r11d,0F
       jbe       short M02_L04
       mov       r10d,2
       cmp       ecx,2
       jle       short M02_L03
       movzx     r11d,byte ptr [rax+2]
       movsx     r11,r11b
       cmp       r11d,0FFFFFFC0
       jge       short M02_L04
       shl       r9d,6
       lea       r9d,[r9+r11-1FF80]
       cmp       r9d,0FFFF
       jbe       short M02_L02
       mov       r10d,3
       cmp       ecx,3
       jle       short M02_L03
       movzx     r11d,byte ptr [rax+3]
       movsx     r11,r11b
       cmp       r11d,0FFFFFFC0
       jge       short M02_L04
       shl       r9d,6
       lea       r9d,[r9+r11-3FFF80]
M02_L02:
       inc       r10d
       mov       [r8],r10d
       jmp       near ptr M02_L00
M02_L03:
       mov       [r8],r10d
       mov       dword ptr [rdx],0FFFD
       mov       eax,2
       ret
M02_L04:
       mov       [r8],r10d
       mov       dword ptr [rdx],0FFFD
       mov       eax,3
       ret
; Total bytes of code 299
```
```assembly
; System.Text.Ascii.EqualsIgnoreCase(System.ReadOnlySpan`1<Byte>, System.ReadOnlySpan`1<Byte>)
       mov       rax,[rdx]
       mov       r8d,[rdx+8]
       cmp       [rcx+8],r8d
       jne       short M03_L00
       mov       rcx,[rcx]
       mov       rdx,rax
       jmp       qword ptr [7FFF58A84468]; System.Text.Ascii.EqualsIgnoreCase[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib],[System.Text.Ascii+PlainLoader`1[[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](Byte ByRef, Byte ByRef, UIntPtr)
M03_L00:
       xor       eax,eax
       ret
; Total bytes of code 28
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.BooleanAndFormattingBenchmarks.Bool8_TryParse_Utf8_FalseClean()
;         => Bool8.TryParse((ReadOnlySpan<byte>)_utf8False, out var result) ? result.Value : (byte)255;
;            ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,60
       vxorps    xmm4,xmm4,xmm4
       vmovdqu32 [rsp+20],zmm4
       mov       rcx,[rcx+10]
       test      rcx,rcx
       je        near ptr M00_L12
       lea       rax,[rcx+10]
       mov       ecx,[rcx+8]
M00_L00:
       mov       [rsp+50],rax
       mov       [rsp+58],ecx
       cmp       dword ptr [rsp+58],0
       je        short M00_L05
M00_L01:
       mov       rcx,[rsp+50]
       mov       eax,[rsp+58]
       test      eax,eax
       je        near ptr M00_L31
       movzx     edx,byte ptr [rcx]
       cmp       edx,7F
       ja        near ptr M00_L13
       mov       ebx,1
M00_L02:
       mov       esi,edx
M00_L03:
       cmp       esi,7F
       ja        near ptr M00_L18
       mov       ecx,esi
       mov       rax,7FFFB58C7188
       test      byte ptr [rax+rcx],80
       jne       near ptr M00_L19
M00_L04:
       test      esi,esi
       je        near ptr M00_L19
M00_L05:
       cmp       dword ptr [rsp+58],0
       je        short M00_L08
       mov       rbx,[rsp+50]
       mov       esi,[rsp+58]
       lea       edi,[rsi-1]
       cmp       edi,esi
       jae       near ptr M00_L25
       mov       ecx,edi
       movzx     ecx,byte ptr [rbx+rcx]
       cmp       ecx,7F
       ja        near ptr M00_L20
       mov       dword ptr [rsp+40],1
       mov       [rsp+48],ecx
M00_L06:
       mov       ecx,[rsp+48]
       cmp       ecx,7F
       ja        near ptr M00_L27
       mov       rax,7FFFB58C7188
       test      byte ptr [rax+rcx],80
       jne       near ptr M00_L28
M00_L07:
       cmp       dword ptr [rsp+48],0
       je        near ptr M00_L28
M00_L08:
       mov       rbx,[rsp+50]
       mov       esi,[rsp+58]
       cmp       esi,4
       jne       short M00_L09
       mov       rcx,rbx
       mov       rdx,250832E5070
       mov       r8d,4
       call      qword ptr [7FFF58A84468]; System.Text.Ascii.EqualsIgnoreCase[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib],[System.Text.Ascii+PlainLoader`1[[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](Byte ByRef, Byte ByRef, UIntPtr)
       test      eax,eax
       jne       near ptr M00_L30
M00_L09:
       cmp       esi,5
       jne       short M00_L11
       mov       rcx,rbx
       mov       rdx,250832E5078
       mov       r8d,5
       call      qword ptr [7FFF58A84468]; System.Text.Ascii.EqualsIgnoreCase[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib],[System.Text.Ascii+PlainLoader`1[[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](Byte ByRef, Byte ByRef, UIntPtr)
       test      eax,eax
       je        short M00_L11
       xor       eax,eax
M00_L10:
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M00_L11:
       mov       eax,0FF
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M00_L12:
       xor       eax,eax
       xor       ecx,ecx
       jmp       near ptr M00_L00
M00_L13:
       mov       ebx,1
       lea       r8d,[rdx-0C2]
       cmp       r8d,32
       ja        near ptr M00_L16
       add       edx,0FFFFFF3E
       shl       edx,6
       cmp       eax,1
       jle       near ptr M00_L15
       movzx     r8d,byte ptr [rcx+1]
       movsx     r8,r8b
       cmp       r8d,0FFFFFFC0
       jge       near ptr M00_L16
       lea       edx,[rdx+r8+100]
       cmp       edx,800
       jb        near ptr M00_L14
       lea       r8d,[rdx-820]
       cmp       r8d,4EF
       ja        near ptr M00_L16
       lea       r8d,[rdx-0B60]
       cmp       r8d,1F
       jbe       short M00_L16
       lea       r8d,[rdx-0C00]
       cmp       r8d,0F
       jbe       short M00_L16
       mov       ebx,2
       cmp       eax,2
       jle       short M00_L15
       movzx     r8d,byte ptr [rcx+2]
       movsx     r8,r8b
       cmp       r8d,0FFFFFFC0
       jge       short M00_L16
       shl       edx,6
       lea       edx,[rdx+r8-1FF80]
       cmp       edx,0FFFF
       jbe       short M00_L14
       mov       ebx,3
       cmp       eax,3
       jle       short M00_L15
       movzx     r8d,byte ptr [rcx+3]
       movsx     r8,r8b
       cmp       r8d,0FFFFFFC0
       jge       short M00_L16
       shl       edx,6
       lea       edx,[rdx+r8-3FFF80]
M00_L14:
       inc       ebx
       jmp       near ptr M00_L02
M00_L15:
       mov       esi,0FFFD
       mov       ecx,2
       jmp       short M00_L17
M00_L16:
       mov       esi,0FFFD
       mov       ecx,3
M00_L17:
       test      ecx,ecx
       jne       near ptr M00_L05
       jmp       near ptr M00_L03
M00_L18:
       cmp       esi,0FFFF
       ja        near ptr M00_L04
       movzx     ecx,si
       call      qword ptr [7FFF58A86208]
       test      eax,eax
       je        near ptr M00_L04
M00_L19:
       cmp       ebx,[rsp+58]
       ja        near ptr M00_L29
       mov       ecx,ebx
       add       rcx,[rsp+50]
       mov       edx,[rsp+58]
       sub       edx,ebx
       mov       [rsp+50],rcx
       mov       [rsp+58],edx
       cmp       dword ptr [rsp+58],0
       jne       near ptr M00_L01
       jmp       near ptr M00_L05
M00_L20:
       test      cl,40
       je        short M00_L21
       mov       ecx,edi
       add       rcx,rbx
       mov       edx,esi
       sub       edx,edi
       mov       [rsp+20],rcx
       mov       [rsp+28],edx
       lea       rcx,[rsp+20]
       lea       rdx,[rsp+48]
       lea       r8,[rsp+40]
       call      qword ptr [7FFF58A843C0]; System.Text.Rune.DecodeFromUtf8(System.ReadOnlySpan`1<Byte>, System.Text.Rune ByRef, Int32 ByRef)
       jmp       near ptr M00_L26
M00_L21:
       mov       ecx,3
       test      ecx,ecx
       jle       short M00_L23
M00_L22:
       dec       edi
       cmp       edi,esi
       jae       short M00_L23
       mov       edx,edi
       cmp       byte ptr [rbx+rdx],0C0
       jge       short M00_L24
       dec       ecx
       test      ecx,ecx
       jg        short M00_L22
M00_L23:
       mov       dword ptr [rsp+48],0FFFD
       mov       dword ptr [rsp+40],1
       jmp       near ptr M00_L08
M00_L24:
       mov       ecx,edi
       add       rcx,rbx
       sub       esi,edi
       mov       [rsp+20],rcx
       mov       [rsp+28],esi
       lea       rcx,[rsp+20]
       lea       rdx,[rsp+38]
       lea       r8,[rsp+30]
       call      qword ptr [7FFF58A843C0]; System.Text.Rune.DecodeFromUtf8(System.ReadOnlySpan`1<Byte>, System.Text.Rune ByRef, Int32 ByRef)
       cmp       [rsp+30],esi
       jne       short M00_L23
       mov       ecx,[rsp+30]
       mov       [rsp+40],ecx
       mov       ecx,[rsp+38]
       mov       [rsp+48],ecx
       jmp       short M00_L26
M00_L25:
       mov       dword ptr [rsp+48],0FFFD
       xor       ecx,ecx
       mov       [rsp+40],ecx
       jmp       near ptr M00_L08
M00_L26:
       test      eax,eax
       jne       near ptr M00_L08
       jmp       near ptr M00_L06
M00_L27:
       cmp       ecx,0FFFF
       ja        near ptr M00_L07
       movzx     ecx,cx
       call      qword ptr [7FFF58A86208]
       test      eax,eax
       je        near ptr M00_L07
M00_L28:
       mov       eax,[rsp+40]
       mov       ecx,[rsp+58]
       sub       ecx,eax
       cmp       ecx,[rsp+58]
       ja        short M00_L29
       mov       rax,[rsp+50]
       mov       [rsp+50],rax
       mov       [rsp+58],ecx
       jmp       near ptr M00_L05
M00_L29:
       call      qword ptr [7FFF58857D50]
       int       3
M00_L30:
       mov       eax,1
       jmp       near ptr M00_L10
M00_L31:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 947
```
```assembly
; System.Text.Ascii.EqualsIgnoreCase[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib],[System.Text.Ascii+PlainLoader`1[[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](Byte ByRef, Byte ByRef, UIntPtr)
       cmp       r8,10
       jae       short M01_L04
       xor       eax,eax
       test      r8,r8
       je        short M01_L02
M01_L00:
       movzx     r10d,byte ptr [rcx+rax]
       movzx     r9d,byte ptr [rdx+rax]
       mov       r11d,r10d
       or        r11d,r9d
       cmp       r11d,7F
       ja        near ptr M01_L13
       cmp       r10d,r9d
       jne       short M01_L03
M01_L01:
       inc       rax
       cmp       rax,r8
       jb        short M01_L00
M01_L02:
       mov       eax,1
       vzeroupper
       ret
M01_L03:
       or        r10d,20
       lea       r11d,[r10-61]
       cmp       r11d,19
       ja        near ptr M01_L13
       or        r9d,20
       cmp       r10d,r9d
       jne       near ptr M01_L13
       jmp       short M01_L01
M01_L04:
       cmp       r8,40
       jb        near ptr M01_L07
       lea       rax,[rcx+r8-40]
       lea       r10,[rdx+r8-40]
       vbroadcastss zmm0,dword ptr [7FFF586FB7A8]
       vbroadcastss zmm1,dword ptr [7FFF586FB7AC]
       vbroadcastss zmm2,dword ptr [7FFF586FB7B0]
M01_L05:
       vmovups   zmm3,[rcx]
       vmovups   zmm4,[rdx]
       vpord     zmm5,zmm3,zmm4
       vpmovb2m  k1,zmm5
       kmovq     r9,k1
       test      r9,r9
       jne       near ptr M01_L13
       vpcmpnequb k1,zmm3,zmm4
       vpmovm2b  zmm5,k1
       vptestmb  k1,zmm5,zmm5
       kortestq  k1,k1
       je        short M01_L06
       vpord     zmm3,zmm3,zmm0
       vpord     zmm4,zmm4,zmm0
       vpsubb    zmm16,zmm3,zmm1
       vpandd    zmm5,zmm16,zmm5
       vpcmpnleub k1,zmm5,zmm2
       kortestq  k1,k1
       setne     r9b
       movzx     r9d,r9b
       vpcmpnequb k1,zmm3,zmm4
       kortestq  k1,k1
       setne     r11b
       movzx     r11d,r11b
       or        r9d,r11d
       jne       near ptr M01_L13
M01_L06:
       add       rdx,40
       add       rcx,40
       cmp       rdx,r10
       jbe       near ptr M01_L05
       test      r8b,3F
       je        near ptr M01_L02
       vmovups   zmm3,[rax]
       vmovups   zmm4,[r10]
       vpord     zmm5,zmm3,zmm4
       vpmovb2m  k1,zmm5
       kmovq     r8,k1
       test      r8,r8
       jne       near ptr M01_L13
       vpcmpnequb k1,zmm3,zmm4
       vpmovm2b  zmm5,k1
       vptestmb  k1,zmm5,zmm5
       kortestq  k1,k1
       je        near ptr M01_L02
       vpord     zmm3,zmm3,zmm0
       vpord     zmm4,zmm4,zmm0
       vpsubb    zmm0,zmm3,zmm1
       vpandd    zmm0,zmm0,zmm5
       vpcmpnleub k1,zmm0,zmm2
       kortestq  k1,k1
       setne     al
       movzx     eax,al
       vpcmpnequb k1,zmm3,zmm4
       kortestq  k1,k1
       setne     cl
       movzx     ecx,cl
       or        eax,ecx
       je        near ptr M01_L02
       jmp       near ptr M01_L13
M01_L07:
       cmp       r8,20
       jb        near ptr M01_L10
       lea       rax,[rcx+r8-20]
       lea       r10,[rdx+r8-20]
       vbroadcastss ymm0,dword ptr [7FFF586FB7A8]
       vbroadcastss ymm1,dword ptr [7FFF586FB7AC]
       vbroadcastss ymm2,dword ptr [7FFF586FB7B0]
M01_L08:
       vmovups   ymm3,[rcx]
       vmovups   ymm4,[rdx]
       vmovaps   ymm5,ymm3
       vpternlogd ymm5,ymm4,dword bcst [7FFF586FB7B4],0A8
       vptest    ymm5,ymm5
       jne       near ptr M01_L13
       vpcmpnequb k1,ymm3,ymm4
       vpmovm2b  ymm5,k1
       vptest    ymm5,ymm5
       je        short M01_L09
       vpor      ymm3,ymm3,ymm0
       vpor      ymm4,ymm4,ymm0
       vpsubb    ymm16,ymm3,ymm1
       vpandd    ymm5,ymm16,ymm5
       vpcmpnleub k1,ymm5,ymm2
       kortestd  k1,k1
       setne     r9b
       movzx     r9d,r9b
       vpcmpnequb k1,ymm3,ymm4
       kortestd  k1,k1
       setne     r11b
       movzx     r11d,r11b
       or        r9d,r11d
       jne       near ptr M01_L13
M01_L09:
       add       rdx,20
       add       rcx,20
       cmp       rdx,r10
       jbe       near ptr M01_L08
       test      r8b,1F
       je        near ptr M01_L02
       vmovups   ymm3,[rax]
       vmovups   ymm4,[r10]
       vmovaps   ymm5,ymm3
       vpternlogd ymm5,ymm4,dword bcst [7FFF586FB7B4],0A8
       vptest    ymm5,ymm5
       jne       near ptr M01_L13
       vpcmpnequb k1,ymm3,ymm4
       vpmovm2b  ymm5,k1
       vptest    ymm5,ymm5
       je        near ptr M01_L02
       vpor      ymm3,ymm3,ymm0
       vpor      ymm4,ymm4,ymm0
       vpsubb    ymm0,ymm3,ymm1
       vpand     ymm0,ymm0,ymm5
       vpcmpnleub k1,ymm0,ymm2
       kortestd  k1,k1
       setne     r8b
       movzx     r8d,r8b
       vpcmpnequb k1,ymm3,ymm4
       kortestd  k1,k1
       setne     al
       movzx     eax,al
       or        eax,r8d
       je        near ptr M01_L02
       jmp       near ptr M01_L13
M01_L10:
       mov       rax,rcx
       lea       rcx,[rax+r8-10]
       lea       r10,[rdx+r8-10]
       vbroadcastss xmm0,dword ptr [7FFF586FB7A8]
       vbroadcastss xmm1,dword ptr [7FFF586FB7AC]
       vbroadcastss xmm2,dword ptr [7FFF586FB7B0]
M01_L11:
       vmovups   xmm3,[rax]
       vmovups   xmm4,[rdx]
       vmovaps   xmm5,xmm3
       vpternlogd xmm5,xmm4,dword bcst [7FFF586FB7B4],0A8
       vptest    xmm5,xmm5
       jne       near ptr M01_L13
       vpcmpnequb k1,xmm3,xmm4
       vpmovm2b  xmm5,k1
       vptest    xmm5,xmm5
       je        short M01_L12
       vpor      xmm3,xmm3,xmm0
       vpor      xmm4,xmm4,xmm0
       vpsubb    xmm16,xmm3,xmm1
       vpandd    xmm5,xmm16,xmm5
       vpcmpnleub k1,xmm5,xmm2
       kortestw  k1,k1
       setne     r9b
       movzx     r9d,r9b
       vpcmpnequb k1,xmm3,xmm4
       kortestw  k1,k1
       setne     r11b
       movzx     r11d,r11b
       or        r9d,r11d
       jne       near ptr M01_L13
M01_L12:
       add       rdx,10
       add       rax,10
       cmp       rdx,r10
       jbe       near ptr M01_L11
       test      r8b,0F
       je        near ptr M01_L02
       vmovups   xmm3,[rcx]
       vmovups   xmm4,[r10]
       vmovaps   xmm5,xmm3
       vpternlogd xmm5,xmm4,dword bcst [7FFF586FB7B4],0A8
       vptest    xmm5,xmm5
       jne       short M01_L13
       vpcmpnequb k1,xmm3,xmm4
       vpmovm2b  xmm5,k1
       vptest    xmm5,xmm5
       je        near ptr M01_L02
       vpor      xmm3,xmm3,xmm0
       vpor      xmm4,xmm4,xmm0
       vpsubb    xmm0,xmm3,xmm1
       vpand     xmm0,xmm0,xmm5
       vpcmpnleub k1,xmm0,xmm2
       kortestw  k1,k1
       setne     al
       movzx     eax,al
       vpcmpnequb k1,xmm3,xmm4
       kortestw  k1,k1
       setne     cl
       movzx     ecx,cl
       or        eax,ecx
       je        near ptr M01_L02
M01_L13:
       xor       eax,eax
       vzeroupper
       ret
; Total bytes of code 1080
```
```assembly
; System.Text.Rune.DecodeFromUtf8(System.ReadOnlySpan`1<Byte>, System.Text.Rune ByRef, Int32 ByRef)
       mov       rax,[rcx]
       mov       ecx,[rcx+8]
       xor       r10d,r10d
       test      ecx,ecx
       je        near ptr M02_L03
       movzx     r9d,byte ptr [rax]
       cmp       r9d,7F
       ja        short M02_L01
       mov       dword ptr [r8],1
M02_L00:
       mov       [rdx],r9d
       xor       eax,eax
       ret
M02_L01:
       mov       r10d,1
       lea       r11d,[r9-0C2]
       cmp       r11d,32
       ja        near ptr M02_L04
       add       r9d,0FFFFFF3E
       shl       r9d,6
       cmp       ecx,1
       jle       near ptr M02_L03
       movzx     r11d,byte ptr [rax+1]
       movsx     r11,r11b
       cmp       r11d,0FFFFFFC0
       jge       near ptr M02_L04
       lea       r9d,[r9+r11+100]
       cmp       r9d,800
       jb        near ptr M02_L02
       lea       r11d,[r9-820]
       cmp       r11d,4EF
       ja        near ptr M02_L04
       lea       r11d,[r9-0B60]
       cmp       r11d,1F
       jbe       near ptr M02_L04
       lea       r11d,[r9-0C00]
       cmp       r11d,0F
       jbe       short M02_L04
       mov       r10d,2
       cmp       ecx,2
       jle       short M02_L03
       movzx     r11d,byte ptr [rax+2]
       movsx     r11,r11b
       cmp       r11d,0FFFFFFC0
       jge       short M02_L04
       shl       r9d,6
       lea       r9d,[r9+r11-1FF80]
       cmp       r9d,0FFFF
       jbe       short M02_L02
       mov       r10d,3
       cmp       ecx,3
       jle       short M02_L03
       movzx     r11d,byte ptr [rax+3]
       movsx     r11,r11b
       cmp       r11d,0FFFFFFC0
       jge       short M02_L04
       shl       r9d,6
       lea       r9d,[r9+r11-3FFF80]
M02_L02:
       inc       r10d
       mov       [r8],r10d
       jmp       near ptr M02_L00
M02_L03:
       mov       [r8],r10d
       mov       dword ptr [rdx],0FFFD
       mov       eax,2
       ret
M02_L04:
       mov       [r8],r10d
       mov       dword ptr [rdx],0FFFD
       mov       eax,3
       ret
; Total bytes of code 299
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.BooleanAndFormattingBenchmarks.Bool8_TryParse_Utf8_PaddedAndNull()
;         => Bool8.TryParse((ReadOnlySpan<byte>)_utf8PaddedNull, out var result) ? result.Value : (byte)255;
;            ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,60
       vxorps    xmm4,xmm4,xmm4
       vmovdqu32 [rsp+20],zmm4
       mov       rcx,[rcx+18]
       test      rcx,rcx
       je        near ptr M00_L15
       lea       rax,[rcx+10]
       mov       ecx,[rcx+8]
M00_L00:
       mov       [rsp+50],rax
       mov       [rsp+58],ecx
       cmp       dword ptr [rsp+58],0
       je        near ptr M00_L07
M00_L01:
       mov       rcx,[rsp+50]
       mov       eax,[rsp+58]
       test      eax,eax
       je        near ptr M00_L32
       movzx     edx,byte ptr [rcx]
       cmp       edx,7F
       ja        near ptr M00_L16
       mov       ebx,1
M00_L02:
       mov       esi,edx
M00_L03:
       cmp       esi,7F
       ja        near ptr M00_L21
       mov       ecx,esi
       mov       rax,7FFFB58C7188
       test      byte ptr [rax+rcx],80
       je        short M00_L05
M00_L04:
       cmp       ebx,[rsp+58]
       ja        near ptr M00_L30
       mov       ecx,ebx
       add       rcx,[rsp+50]
       mov       edx,[rsp+58]
       sub       edx,ebx
       mov       [rsp+50],rcx
       mov       [rsp+58],edx
       cmp       dword ptr [rsp+58],0
       jne       short M00_L01
       jmp       short M00_L07
M00_L05:
       test      esi,esi
       jne       short M00_L07
       jmp       short M00_L04
M00_L06:
       mov       eax,[rsp+40]
       mov       ecx,[rsp+58]
       mov       edx,ecx
       sub       edx,eax
       cmp       edx,ecx
       ja        near ptr M00_L30
       mov       rax,[rsp+50]
       mov       [rsp+50],rax
       mov       [rsp+58],edx
M00_L07:
       cmp       dword ptr [rsp+58],0
       je        short M00_L10
       mov       rbx,[rsp+50]
       mov       esi,[rsp+58]
       lea       edi,[rsi-1]
       cmp       edi,esi
       jae       near ptr M00_L27
       mov       ecx,edi
       movzx     ecx,byte ptr [rbx+rcx]
       cmp       ecx,7F
       ja        near ptr M00_L22
       mov       dword ptr [rsp+40],1
       mov       [rsp+48],ecx
M00_L08:
       mov       ecx,[rsp+48]
       cmp       ecx,7F
       ja        near ptr M00_L29
       mov       rax,7FFFB58C7188
       test      byte ptr [rax+rcx],80
       jne       short M00_L06
M00_L09:
       cmp       dword ptr [rsp+48],0
       je        short M00_L06
M00_L10:
       mov       rbx,[rsp+50]
       mov       esi,[rsp+58]
       cmp       esi,4
       jne       short M00_L11
       mov       rcx,rbx
       mov       rdx,227A1065070
       mov       r8d,4
       call      qword ptr [7FFF58A94468]; System.Text.Ascii.EqualsIgnoreCase[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib],[System.Text.Ascii+PlainLoader`1[[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](Byte ByRef, Byte ByRef, UIntPtr)
       test      eax,eax
       jne       near ptr M00_L31
M00_L11:
       cmp       esi,5
       je        short M00_L13
M00_L12:
       mov       eax,0FF
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M00_L13:
       mov       rcx,rbx
       mov       rdx,227A1065078
       mov       r8d,5
       call      qword ptr [7FFF58A94468]; System.Text.Ascii.EqualsIgnoreCase[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib],[System.Text.Ascii+PlainLoader`1[[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](Byte ByRef, Byte ByRef, UIntPtr)
       test      eax,eax
       je        short M00_L12
       xor       eax,eax
M00_L14:
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M00_L15:
       xor       eax,eax
       xor       ecx,ecx
       jmp       near ptr M00_L00
M00_L16:
       mov       ebx,1
       lea       r8d,[rdx-0C2]
       cmp       r8d,32
       ja        near ptr M00_L19
       add       edx,0FFFFFF3E
       shl       edx,6
       cmp       eax,1
       jle       near ptr M00_L18
       movzx     r8d,byte ptr [rcx+1]
       movsx     r8,r8b
       cmp       r8d,0FFFFFFC0
       jge       near ptr M00_L19
       lea       edx,[rdx+r8+100]
       cmp       edx,800
       jb        near ptr M00_L17
       lea       r8d,[rdx-820]
       cmp       r8d,4EF
       ja        near ptr M00_L19
       lea       r8d,[rdx-0B60]
       cmp       r8d,1F
       jbe       short M00_L19
       lea       r8d,[rdx-0C00]
       cmp       r8d,0F
       jbe       short M00_L19
       mov       ebx,2
       cmp       eax,2
       jle       short M00_L18
       movzx     r8d,byte ptr [rcx+2]
       movsx     r8,r8b
       cmp       r8d,0FFFFFFC0
       jge       short M00_L19
       shl       edx,6
       lea       edx,[rdx+r8-1FF80]
       cmp       edx,0FFFF
       jbe       short M00_L17
       mov       ebx,3
       cmp       eax,3
       jle       short M00_L18
       movzx     r8d,byte ptr [rcx+3]
       movsx     r8,r8b
       cmp       r8d,0FFFFFFC0
       jge       short M00_L19
       shl       edx,6
       lea       edx,[rdx+r8-3FFF80]
M00_L17:
       inc       ebx
       jmp       near ptr M00_L02
M00_L18:
       mov       esi,0FFFD
       mov       ecx,2
       jmp       short M00_L20
M00_L19:
       mov       esi,0FFFD
       mov       ecx,3
M00_L20:
       test      ecx,ecx
       jne       near ptr M00_L07
       jmp       near ptr M00_L03
M00_L21:
       cmp       esi,0FFFF
       ja        near ptr M00_L05
       movzx     ecx,si
       call      qword ptr [7FFF58A96208]
       test      eax,eax
       jne       near ptr M00_L04
       jmp       near ptr M00_L05
M00_L22:
       test      cl,40
       je        short M00_L23
       mov       ecx,edi
       add       rcx,rbx
       mov       edx,esi
       sub       edx,edi
       mov       [rsp+20],rcx
       mov       [rsp+28],edx
       lea       rcx,[rsp+20]
       lea       rdx,[rsp+48]
       lea       r8,[rsp+40]
       call      qword ptr [7FFF58A943C0]; System.Text.Rune.DecodeFromUtf8(System.ReadOnlySpan`1<Byte>, System.Text.Rune ByRef, Int32 ByRef)
       jmp       near ptr M00_L28
M00_L23:
       mov       ecx,3
       test      ecx,ecx
       jle       short M00_L25
M00_L24:
       dec       edi
       cmp       edi,esi
       jae       short M00_L25
       mov       edx,edi
       cmp       byte ptr [rbx+rdx],0C0
       jge       short M00_L26
       dec       ecx
       test      ecx,ecx
       jg        short M00_L24
M00_L25:
       mov       dword ptr [rsp+48],0FFFD
       mov       dword ptr [rsp+40],1
       jmp       near ptr M00_L10
M00_L26:
       mov       ecx,edi
       add       rcx,rbx
       sub       esi,edi
       mov       [rsp+20],rcx
       mov       [rsp+28],esi
       lea       rcx,[rsp+20]
       lea       rdx,[rsp+38]
       lea       r8,[rsp+30]
       call      qword ptr [7FFF58A943C0]; System.Text.Rune.DecodeFromUtf8(System.ReadOnlySpan`1<Byte>, System.Text.Rune ByRef, Int32 ByRef)
       cmp       [rsp+30],esi
       jne       short M00_L25
       mov       ecx,[rsp+30]
       mov       [rsp+40],ecx
       mov       ecx,[rsp+38]
       mov       [rsp+48],ecx
       jmp       short M00_L28
M00_L27:
       mov       dword ptr [rsp+48],0FFFD
       xor       ecx,ecx
       mov       [rsp+40],ecx
       jmp       near ptr M00_L10
M00_L28:
       test      eax,eax
       jne       near ptr M00_L10
       jmp       near ptr M00_L08
M00_L29:
       cmp       ecx,0FFFF
       ja        near ptr M00_L09
       movzx     ecx,cx
       call      qword ptr [7FFF58A96208]
       test      eax,eax
       jne       near ptr M00_L06
       jmp       near ptr M00_L09
M00_L30:
       call      qword ptr [7FFF58867D50]
       int       3
M00_L31:
       mov       eax,1
       jmp       near ptr M00_L14
M00_L32:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 939
```
```assembly
; System.Text.Ascii.EqualsIgnoreCase[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib],[System.Text.Ascii+PlainLoader`1[[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](Byte ByRef, Byte ByRef, UIntPtr)
       cmp       r8,10
       jae       short M01_L04
       xor       eax,eax
       test      r8,r8
       je        short M01_L02
M01_L00:
       movzx     r10d,byte ptr [rcx+rax]
       movzx     r9d,byte ptr [rdx+rax]
       mov       r11d,r10d
       or        r11d,r9d
       cmp       r11d,7F
       ja        near ptr M01_L13
       cmp       r10d,r9d
       jne       short M01_L03
M01_L01:
       inc       rax
       cmp       rax,r8
       jb        short M01_L00
M01_L02:
       mov       eax,1
       vzeroupper
       ret
M01_L03:
       or        r10d,20
       lea       r11d,[r10-61]
       cmp       r11d,19
       ja        near ptr M01_L13
       or        r9d,20
       cmp       r10d,r9d
       jne       near ptr M01_L13
       jmp       short M01_L01
M01_L04:
       cmp       r8,40
       jb        near ptr M01_L07
       lea       rax,[rcx+r8-40]
       lea       r10,[rdx+r8-40]
       vbroadcastss zmm0,dword ptr [7FFF5870BBC8]
       vbroadcastss zmm1,dword ptr [7FFF5870BBCC]
       vbroadcastss zmm2,dword ptr [7FFF5870BBD0]
M01_L05:
       vmovups   zmm3,[rcx]
       vmovups   zmm4,[rdx]
       vpord     zmm5,zmm3,zmm4
       vpmovb2m  k1,zmm5
       kmovq     r9,k1
       test      r9,r9
       jne       near ptr M01_L13
       vpcmpnequb k1,zmm3,zmm4
       vpmovm2b  zmm5,k1
       vptestmb  k1,zmm5,zmm5
       kortestq  k1,k1
       je        short M01_L06
       vpord     zmm3,zmm3,zmm0
       vpord     zmm4,zmm4,zmm0
       vpsubb    zmm16,zmm3,zmm1
       vpandd    zmm5,zmm16,zmm5
       vpcmpnleub k1,zmm5,zmm2
       kortestq  k1,k1
       setne     r9b
       movzx     r9d,r9b
       vpcmpnequb k1,zmm3,zmm4
       kortestq  k1,k1
       setne     r11b
       movzx     r11d,r11b
       or        r9d,r11d
       jne       near ptr M01_L13
M01_L06:
       add       rdx,40
       add       rcx,40
       cmp       rdx,r10
       jbe       near ptr M01_L05
       test      r8b,3F
       je        near ptr M01_L02
       vmovups   zmm3,[rax]
       vmovups   zmm4,[r10]
       vpord     zmm5,zmm3,zmm4
       vpmovb2m  k1,zmm5
       kmovq     r8,k1
       test      r8,r8
       jne       near ptr M01_L13
       vpcmpnequb k1,zmm3,zmm4
       vpmovm2b  zmm5,k1
       vptestmb  k1,zmm5,zmm5
       kortestq  k1,k1
       je        near ptr M01_L02
       vpord     zmm3,zmm3,zmm0
       vpord     zmm4,zmm4,zmm0
       vpsubb    zmm0,zmm3,zmm1
       vpandd    zmm0,zmm0,zmm5
       vpcmpnleub k1,zmm0,zmm2
       kortestq  k1,k1
       setne     al
       movzx     eax,al
       vpcmpnequb k1,zmm3,zmm4
       kortestq  k1,k1
       setne     cl
       movzx     ecx,cl
       or        eax,ecx
       je        near ptr M01_L02
       jmp       near ptr M01_L13
M01_L07:
       cmp       r8,20
       jb        near ptr M01_L10
       lea       rax,[rcx+r8-20]
       lea       r10,[rdx+r8-20]
       vbroadcastss ymm0,dword ptr [7FFF5870BBC8]
       vbroadcastss ymm1,dword ptr [7FFF5870BBCC]
       vbroadcastss ymm2,dword ptr [7FFF5870BBD0]
M01_L08:
       vmovups   ymm3,[rcx]
       vmovups   ymm4,[rdx]
       vmovaps   ymm5,ymm3
       vpternlogd ymm5,ymm4,dword bcst [7FFF5870BBD4],0A8
       vptest    ymm5,ymm5
       jne       near ptr M01_L13
       vpcmpnequb k1,ymm3,ymm4
       vpmovm2b  ymm5,k1
       vptest    ymm5,ymm5
       je        short M01_L09
       vpor      ymm3,ymm3,ymm0
       vpor      ymm4,ymm4,ymm0
       vpsubb    ymm16,ymm3,ymm1
       vpandd    ymm5,ymm16,ymm5
       vpcmpnleub k1,ymm5,ymm2
       kortestd  k1,k1
       setne     r9b
       movzx     r9d,r9b
       vpcmpnequb k1,ymm3,ymm4
       kortestd  k1,k1
       setne     r11b
       movzx     r11d,r11b
       or        r9d,r11d
       jne       near ptr M01_L13
M01_L09:
       add       rdx,20
       add       rcx,20
       cmp       rdx,r10
       jbe       near ptr M01_L08
       test      r8b,1F
       je        near ptr M01_L02
       vmovups   ymm3,[rax]
       vmovups   ymm4,[r10]
       vmovaps   ymm5,ymm3
       vpternlogd ymm5,ymm4,dword bcst [7FFF5870BBD4],0A8
       vptest    ymm5,ymm5
       jne       near ptr M01_L13
       vpcmpnequb k1,ymm3,ymm4
       vpmovm2b  ymm5,k1
       vptest    ymm5,ymm5
       je        near ptr M01_L02
       vpor      ymm3,ymm3,ymm0
       vpor      ymm4,ymm4,ymm0
       vpsubb    ymm0,ymm3,ymm1
       vpand     ymm0,ymm0,ymm5
       vpcmpnleub k1,ymm0,ymm2
       kortestd  k1,k1
       setne     r8b
       movzx     r8d,r8b
       vpcmpnequb k1,ymm3,ymm4
       kortestd  k1,k1
       setne     al
       movzx     eax,al
       or        eax,r8d
       je        near ptr M01_L02
       jmp       near ptr M01_L13
M01_L10:
       mov       rax,rcx
       lea       rcx,[rax+r8-10]
       lea       r10,[rdx+r8-10]
       vbroadcastss xmm0,dword ptr [7FFF5870BBC8]
       vbroadcastss xmm1,dword ptr [7FFF5870BBCC]
       vbroadcastss xmm2,dword ptr [7FFF5870BBD0]
M01_L11:
       vmovups   xmm3,[rax]
       vmovups   xmm4,[rdx]
       vmovaps   xmm5,xmm3
       vpternlogd xmm5,xmm4,dword bcst [7FFF5870BBD4],0A8
       vptest    xmm5,xmm5
       jne       near ptr M01_L13
       vpcmpnequb k1,xmm3,xmm4
       vpmovm2b  xmm5,k1
       vptest    xmm5,xmm5
       je        short M01_L12
       vpor      xmm3,xmm3,xmm0
       vpor      xmm4,xmm4,xmm0
       vpsubb    xmm16,xmm3,xmm1
       vpandd    xmm5,xmm16,xmm5
       vpcmpnleub k1,xmm5,xmm2
       kortestw  k1,k1
       setne     r9b
       movzx     r9d,r9b
       vpcmpnequb k1,xmm3,xmm4
       kortestw  k1,k1
       setne     r11b
       movzx     r11d,r11b
       or        r9d,r11d
       jne       near ptr M01_L13
M01_L12:
       add       rdx,10
       add       rax,10
       cmp       rdx,r10
       jbe       near ptr M01_L11
       test      r8b,0F
       je        near ptr M01_L02
       vmovups   xmm3,[rcx]
       vmovups   xmm4,[r10]
       vmovaps   xmm5,xmm3
       vpternlogd xmm5,xmm4,dword bcst [7FFF5870BBD4],0A8
       vptest    xmm5,xmm5
       jne       short M01_L13
       vpcmpnequb k1,xmm3,xmm4
       vpmovm2b  xmm5,k1
       vptest    xmm5,xmm5
       je        near ptr M01_L02
       vpor      xmm3,xmm3,xmm0
       vpor      xmm4,xmm4,xmm0
       vpsubb    xmm0,xmm3,xmm1
       vpand     xmm0,xmm0,xmm5
       vpcmpnleub k1,xmm0,xmm2
       kortestw  k1,k1
       setne     al
       movzx     eax,al
       vpcmpnequb k1,xmm3,xmm4
       kortestw  k1,k1
       setne     cl
       movzx     ecx,cl
       or        eax,ecx
       je        near ptr M01_L02
M01_L13:
       xor       eax,eax
       vzeroupper
       ret
; Total bytes of code 1080
```
```assembly
; System.Text.Rune.DecodeFromUtf8(System.ReadOnlySpan`1<Byte>, System.Text.Rune ByRef, Int32 ByRef)
       mov       rax,[rcx]
       mov       ecx,[rcx+8]
       xor       r10d,r10d
       test      ecx,ecx
       je        near ptr M02_L03
       movzx     r9d,byte ptr [rax]
       cmp       r9d,7F
       ja        short M02_L01
       mov       dword ptr [r8],1
M02_L00:
       mov       [rdx],r9d
       xor       eax,eax
       ret
M02_L01:
       mov       r10d,1
       lea       r11d,[r9-0C2]
       cmp       r11d,32
       ja        near ptr M02_L04
       add       r9d,0FFFFFF3E
       shl       r9d,6
       cmp       ecx,1
       jle       near ptr M02_L03
       movzx     r11d,byte ptr [rax+1]
       movsx     r11,r11b
       cmp       r11d,0FFFFFFC0
       jge       near ptr M02_L04
       lea       r9d,[r9+r11+100]
       cmp       r9d,800
       jb        near ptr M02_L02
       lea       r11d,[r9-820]
       cmp       r11d,4EF
       ja        near ptr M02_L04
       lea       r11d,[r9-0B60]
       cmp       r11d,1F
       jbe       near ptr M02_L04
       lea       r11d,[r9-0C00]
       cmp       r11d,0F
       jbe       short M02_L04
       mov       r10d,2
       cmp       ecx,2
       jle       short M02_L03
       movzx     r11d,byte ptr [rax+2]
       movsx     r11,r11b
       cmp       r11d,0FFFFFFC0
       jge       short M02_L04
       shl       r9d,6
       lea       r9d,[r9+r11-1FF80]
       cmp       r9d,0FFFF
       jbe       short M02_L02
       mov       r10d,3
       cmp       ecx,3
       jle       short M02_L03
       movzx     r11d,byte ptr [rax+3]
       movsx     r11,r11b
       cmp       r11d,0FFFFFFC0
       jge       short M02_L04
       shl       r9d,6
       lea       r9d,[r9+r11-3FFF80]
M02_L02:
       inc       r10d
       mov       [r8],r10d
       jmp       near ptr M02_L00
M02_L03:
       mov       [r8],r10d
       mov       dword ptr [rdx],0FFFD
       mov       eax,2
       ret
M02_L04:
       mov       [r8],r10d
       mov       dword ptr [rdx],0FFFD
       mov       eax,3
       ret
; Total bytes of code 299
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.BooleanAndFormattingBenchmarks.Bool32_TryParse_Utf8_PaddedAndNull()
;         => Bool32.TryParse((ReadOnlySpan<byte>)_utf8PaddedNull, out var result) ? result.Value : 255u;
;            ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,60
       vxorps    xmm4,xmm4,xmm4
       vmovdqu32 [rsp+20],zmm4
       mov       rcx,[rcx+18]
       test      rcx,rcx
       je        near ptr M00_L14
       lea       rax,[rcx+10]
       mov       ecx,[rcx+8]
M00_L00:
       mov       [rsp+50],rax
       mov       [rsp+58],ecx
       cmp       dword ptr [rsp+58],0
       je        near ptr M00_L07
M00_L01:
       mov       rcx,[rsp+50]
       mov       eax,[rsp+58]
       test      eax,eax
       je        near ptr M00_L31
       movzx     edx,byte ptr [rcx]
       cmp       edx,7F
       ja        near ptr M00_L15
       mov       ebx,1
M00_L02:
       mov       esi,edx
M00_L03:
       cmp       esi,7F
       ja        near ptr M00_L20
       mov       ecx,esi
       mov       rax,7FFFB58C7188
       test      byte ptr [rax+rcx],80
       je        short M00_L05
M00_L04:
       cmp       ebx,[rsp+58]
       ja        near ptr M00_L29
       mov       ecx,ebx
       add       rcx,[rsp+50]
       mov       edx,[rsp+58]
       sub       edx,ebx
       mov       [rsp+50],rcx
       mov       [rsp+58],edx
       cmp       dword ptr [rsp+58],0
       jne       short M00_L01
       jmp       short M00_L07
M00_L05:
       test      esi,esi
       jne       short M00_L07
       jmp       short M00_L04
M00_L06:
       mov       eax,[rsp+40]
       mov       ecx,[rsp+58]
       mov       edx,ecx
       sub       edx,eax
       cmp       edx,ecx
       ja        near ptr M00_L29
       mov       rax,[rsp+50]
       mov       [rsp+50],rax
       mov       [rsp+58],edx
M00_L07:
       cmp       dword ptr [rsp+58],0
       je        short M00_L10
       mov       rbx,[rsp+50]
       mov       esi,[rsp+58]
       lea       edi,[rsi-1]
       cmp       edi,esi
       jae       near ptr M00_L26
       mov       ecx,edi
       movzx     ecx,byte ptr [rbx+rcx]
       cmp       ecx,7F
       ja        near ptr M00_L21
       mov       dword ptr [rsp+40],1
       mov       [rsp+48],ecx
M00_L08:
       mov       ecx,[rsp+48]
       cmp       ecx,7F
       ja        near ptr M00_L28
       mov       rax,7FFFB58C7188
       test      byte ptr [rax+rcx],80
       jne       short M00_L06
M00_L09:
       cmp       dword ptr [rsp+48],0
       je        short M00_L06
M00_L10:
       mov       rbx,[rsp+50]
       mov       esi,[rsp+58]
       cmp       esi,4
       jne       short M00_L11
       mov       rcx,rbx
       mov       rdx,1B1C33A5070
       mov       r8d,4
       call      qword ptr [7FFF58A64498]; System.Text.Ascii.EqualsIgnoreCase[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib],[System.Text.Ascii+PlainLoader`1[[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](Byte ByRef, Byte ByRef, UIntPtr)
       test      eax,eax
       jne       near ptr M00_L30
M00_L11:
       cmp       esi,5
       jne       short M00_L13
       mov       rcx,rbx
       mov       rdx,1B1C33A5078
       mov       r8d,5
       call      qword ptr [7FFF58A64498]; System.Text.Ascii.EqualsIgnoreCase[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib],[System.Text.Ascii+PlainLoader`1[[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](Byte ByRef, Byte ByRef, UIntPtr)
       test      eax,eax
       je        short M00_L13
       xor       edi,edi
M00_L12:
       test      edi,edi
       setne     al
       movzx     eax,al
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M00_L13:
       mov       eax,0FF
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M00_L14:
       xor       eax,eax
       xor       ecx,ecx
       jmp       near ptr M00_L00
M00_L15:
       mov       ebx,1
       lea       r8d,[rdx-0C2]
       cmp       r8d,32
       ja        near ptr M00_L18
       add       edx,0FFFFFF3E
       shl       edx,6
       cmp       eax,1
       jle       near ptr M00_L17
       movzx     r8d,byte ptr [rcx+1]
       movsx     r8,r8b
       cmp       r8d,0FFFFFFC0
       jge       near ptr M00_L18
       lea       edx,[rdx+r8+100]
       cmp       edx,800
       jb        near ptr M00_L16
       lea       r8d,[rdx-820]
       cmp       r8d,4EF
       ja        near ptr M00_L18
       lea       r8d,[rdx-0B60]
       cmp       r8d,1F
       jbe       short M00_L18
       lea       r8d,[rdx-0C00]
       cmp       r8d,0F
       jbe       short M00_L18
       mov       ebx,2
       cmp       eax,2
       jle       short M00_L17
       movzx     r8d,byte ptr [rcx+2]
       movsx     r8,r8b
       cmp       r8d,0FFFFFFC0
       jge       short M00_L18
       shl       edx,6
       lea       edx,[rdx+r8-1FF80]
       cmp       edx,0FFFF
       jbe       short M00_L16
       mov       ebx,3
       cmp       eax,3
       jle       short M00_L17
       movzx     r8d,byte ptr [rcx+3]
       movsx     r8,r8b
       cmp       r8d,0FFFFFFC0
       jge       short M00_L18
       shl       edx,6
       lea       edx,[rdx+r8-3FFF80]
M00_L16:
       inc       ebx
       jmp       near ptr M00_L02
M00_L17:
       mov       esi,0FFFD
       mov       ecx,2
       jmp       short M00_L19
M00_L18:
       mov       esi,0FFFD
       mov       ecx,3
M00_L19:
       test      ecx,ecx
       jne       near ptr M00_L07
       jmp       near ptr M00_L03
M00_L20:
       cmp       esi,0FFFF
       ja        near ptr M00_L05
       movzx     ecx,si
       call      qword ptr [7FFF58A66238]
       test      eax,eax
       jne       near ptr M00_L04
       jmp       near ptr M00_L05
M00_L21:
       test      cl,40
       je        short M00_L22
       mov       ecx,edi
       add       rcx,rbx
       mov       edx,esi
       sub       edx,edi
       mov       [rsp+20],rcx
       mov       [rsp+28],edx
       lea       rcx,[rsp+20]
       lea       rdx,[rsp+48]
       lea       r8,[rsp+40]
       call      qword ptr [7FFF58A643F0]; System.Text.Rune.DecodeFromUtf8(System.ReadOnlySpan`1<Byte>, System.Text.Rune ByRef, Int32 ByRef)
       jmp       near ptr M00_L27
M00_L22:
       mov       ecx,3
       test      ecx,ecx
       jle       short M00_L24
M00_L23:
       dec       edi
       cmp       edi,esi
       jae       short M00_L24
       mov       edx,edi
       cmp       byte ptr [rbx+rdx],0C0
       jge       short M00_L25
       dec       ecx
       test      ecx,ecx
       jg        short M00_L23
M00_L24:
       mov       dword ptr [rsp+48],0FFFD
       mov       dword ptr [rsp+40],1
       jmp       near ptr M00_L10
M00_L25:
       mov       ecx,edi
       add       rcx,rbx
       sub       esi,edi
       mov       [rsp+20],rcx
       mov       [rsp+28],esi
       lea       rcx,[rsp+20]
       lea       rdx,[rsp+38]
       lea       r8,[rsp+30]
       call      qword ptr [7FFF58A643F0]; System.Text.Rune.DecodeFromUtf8(System.ReadOnlySpan`1<Byte>, System.Text.Rune ByRef, Int32 ByRef)
       cmp       [rsp+30],esi
       jne       short M00_L24
       mov       ecx,[rsp+30]
       mov       [rsp+40],ecx
       mov       ecx,[rsp+38]
       mov       [rsp+48],ecx
       jmp       short M00_L27
M00_L26:
       mov       dword ptr [rsp+48],0FFFD
       xor       ecx,ecx
       mov       [rsp+40],ecx
       jmp       near ptr M00_L10
M00_L27:
       test      eax,eax
       jne       near ptr M00_L10
       jmp       near ptr M00_L08
M00_L28:
       cmp       ecx,0FFFF
       ja        near ptr M00_L09
       movzx     ecx,cx
       call      qword ptr [7FFF58A66238]
       test      eax,eax
       jne       near ptr M00_L06
       jmp       near ptr M00_L09
M00_L29:
       call      qword ptr [7FFF58837D50]
       int       3
M00_L30:
       mov       edi,1
       jmp       near ptr M00_L12
M00_L31:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 947
```
```assembly
; System.Text.Ascii.EqualsIgnoreCase[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib],[System.Text.Ascii+PlainLoader`1[[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](Byte ByRef, Byte ByRef, UIntPtr)
       cmp       r8,10
       jae       short M01_L04
       xor       eax,eax
       test      r8,r8
       je        short M01_L02
M01_L00:
       movzx     r10d,byte ptr [rcx+rax]
       movzx     r9d,byte ptr [rdx+rax]
       mov       r11d,r10d
       or        r11d,r9d
       cmp       r11d,7F
       ja        near ptr M01_L13
       cmp       r10d,r9d
       jne       short M01_L03
M01_L01:
       inc       rax
       cmp       rax,r8
       jb        short M01_L00
M01_L02:
       mov       eax,1
       vzeroupper
       ret
M01_L03:
       or        r10d,20
       lea       r11d,[r10-61]
       cmp       r11d,19
       ja        near ptr M01_L13
       or        r9d,20
       cmp       r10d,r9d
       jne       near ptr M01_L13
       jmp       short M01_L01
M01_L04:
       cmp       r8,40
       jb        near ptr M01_L07
       lea       rax,[rcx+r8-40]
       lea       r10,[rdx+r8-40]
       vbroadcastss zmm0,dword ptr [7FFF586DBD68]
       vbroadcastss zmm1,dword ptr [7FFF586DBD6C]
       vbroadcastss zmm2,dword ptr [7FFF586DBD70]
M01_L05:
       vmovups   zmm3,[rcx]
       vmovups   zmm4,[rdx]
       vpord     zmm5,zmm3,zmm4
       vpmovb2m  k1,zmm5
       kmovq     r9,k1
       test      r9,r9
       jne       near ptr M01_L13
       vpcmpnequb k1,zmm3,zmm4
       vpmovm2b  zmm5,k1
       vptestmb  k1,zmm5,zmm5
       kortestq  k1,k1
       je        short M01_L06
       vpord     zmm3,zmm3,zmm0
       vpord     zmm4,zmm4,zmm0
       vpsubb    zmm16,zmm3,zmm1
       vpandd    zmm5,zmm16,zmm5
       vpcmpnleub k1,zmm5,zmm2
       kortestq  k1,k1
       setne     r9b
       movzx     r9d,r9b
       vpcmpnequb k1,zmm3,zmm4
       kortestq  k1,k1
       setne     r11b
       movzx     r11d,r11b
       or        r9d,r11d
       jne       near ptr M01_L13
M01_L06:
       add       rdx,40
       add       rcx,40
       cmp       rdx,r10
       jbe       near ptr M01_L05
       test      r8b,3F
       je        near ptr M01_L02
       vmovups   zmm3,[rax]
       vmovups   zmm4,[r10]
       vpord     zmm5,zmm3,zmm4
       vpmovb2m  k1,zmm5
       kmovq     r8,k1
       test      r8,r8
       jne       near ptr M01_L13
       vpcmpnequb k1,zmm3,zmm4
       vpmovm2b  zmm5,k1
       vptestmb  k1,zmm5,zmm5
       kortestq  k1,k1
       je        near ptr M01_L02
       vpord     zmm3,zmm3,zmm0
       vpord     zmm4,zmm4,zmm0
       vpsubb    zmm0,zmm3,zmm1
       vpandd    zmm0,zmm0,zmm5
       vpcmpnleub k1,zmm0,zmm2
       kortestq  k1,k1
       setne     al
       movzx     eax,al
       vpcmpnequb k1,zmm3,zmm4
       kortestq  k1,k1
       setne     cl
       movzx     ecx,cl
       or        eax,ecx
       je        near ptr M01_L02
       jmp       near ptr M01_L13
M01_L07:
       cmp       r8,20
       jb        near ptr M01_L10
       lea       rax,[rcx+r8-20]
       lea       r10,[rdx+r8-20]
       vbroadcastss ymm0,dword ptr [7FFF586DBD68]
       vbroadcastss ymm1,dword ptr [7FFF586DBD6C]
       vbroadcastss ymm2,dword ptr [7FFF586DBD70]
M01_L08:
       vmovups   ymm3,[rcx]
       vmovups   ymm4,[rdx]
       vmovaps   ymm5,ymm3
       vpternlogd ymm5,ymm4,dword bcst [7FFF586DBD74],0A8
       vptest    ymm5,ymm5
       jne       near ptr M01_L13
       vpcmpnequb k1,ymm3,ymm4
       vpmovm2b  ymm5,k1
       vptest    ymm5,ymm5
       je        short M01_L09
       vpor      ymm3,ymm3,ymm0
       vpor      ymm4,ymm4,ymm0
       vpsubb    ymm16,ymm3,ymm1
       vpandd    ymm5,ymm16,ymm5
       vpcmpnleub k1,ymm5,ymm2
       kortestd  k1,k1
       setne     r9b
       movzx     r9d,r9b
       vpcmpnequb k1,ymm3,ymm4
       kortestd  k1,k1
       setne     r11b
       movzx     r11d,r11b
       or        r9d,r11d
       jne       near ptr M01_L13
M01_L09:
       add       rdx,20
       add       rcx,20
       cmp       rdx,r10
       jbe       near ptr M01_L08
       test      r8b,1F
       je        near ptr M01_L02
       vmovups   ymm3,[rax]
       vmovups   ymm4,[r10]
       vmovaps   ymm5,ymm3
       vpternlogd ymm5,ymm4,dword bcst [7FFF586DBD74],0A8
       vptest    ymm5,ymm5
       jne       near ptr M01_L13
       vpcmpnequb k1,ymm3,ymm4
       vpmovm2b  ymm5,k1
       vptest    ymm5,ymm5
       je        near ptr M01_L02
       vpor      ymm3,ymm3,ymm0
       vpor      ymm4,ymm4,ymm0
       vpsubb    ymm0,ymm3,ymm1
       vpand     ymm0,ymm0,ymm5
       vpcmpnleub k1,ymm0,ymm2
       kortestd  k1,k1
       setne     r8b
       movzx     r8d,r8b
       vpcmpnequb k1,ymm3,ymm4
       kortestd  k1,k1
       setne     al
       movzx     eax,al
       or        eax,r8d
       je        near ptr M01_L02
       jmp       near ptr M01_L13
M01_L10:
       mov       rax,rcx
       lea       rcx,[rax+r8-10]
       lea       r10,[rdx+r8-10]
       vbroadcastss xmm0,dword ptr [7FFF586DBD68]
       vbroadcastss xmm1,dword ptr [7FFF586DBD6C]
       vbroadcastss xmm2,dword ptr [7FFF586DBD70]
M01_L11:
       vmovups   xmm3,[rax]
       vmovups   xmm4,[rdx]
       vmovaps   xmm5,xmm3
       vpternlogd xmm5,xmm4,dword bcst [7FFF586DBD74],0A8
       vptest    xmm5,xmm5
       jne       near ptr M01_L13
       vpcmpnequb k1,xmm3,xmm4
       vpmovm2b  xmm5,k1
       vptest    xmm5,xmm5
       je        short M01_L12
       vpor      xmm3,xmm3,xmm0
       vpor      xmm4,xmm4,xmm0
       vpsubb    xmm16,xmm3,xmm1
       vpandd    xmm5,xmm16,xmm5
       vpcmpnleub k1,xmm5,xmm2
       kortestw  k1,k1
       setne     r9b
       movzx     r9d,r9b
       vpcmpnequb k1,xmm3,xmm4
       kortestw  k1,k1
       setne     r11b
       movzx     r11d,r11b
       or        r9d,r11d
       jne       near ptr M01_L13
M01_L12:
       add       rdx,10
       add       rax,10
       cmp       rdx,r10
       jbe       near ptr M01_L11
       test      r8b,0F
       je        near ptr M01_L02
       vmovups   xmm3,[rcx]
       vmovups   xmm4,[r10]
       vmovaps   xmm5,xmm3
       vpternlogd xmm5,xmm4,dword bcst [7FFF586DBD74],0A8
       vptest    xmm5,xmm5
       jne       short M01_L13
       vpcmpnequb k1,xmm3,xmm4
       vpmovm2b  xmm5,k1
       vptest    xmm5,xmm5
       je        near ptr M01_L02
       vpor      xmm3,xmm3,xmm0
       vpor      xmm4,xmm4,xmm0
       vpsubb    xmm0,xmm3,xmm1
       vpand     xmm0,xmm0,xmm5
       vpcmpnleub k1,xmm0,xmm2
       kortestw  k1,k1
       setne     al
       movzx     eax,al
       vpcmpnequb k1,xmm3,xmm4
       kortestw  k1,k1
       setne     cl
       movzx     ecx,cl
       or        eax,ecx
       je        near ptr M01_L02
M01_L13:
       xor       eax,eax
       vzeroupper
       ret
; Total bytes of code 1080
```
```assembly
; System.Text.Rune.DecodeFromUtf8(System.ReadOnlySpan`1<Byte>, System.Text.Rune ByRef, Int32 ByRef)
       mov       rax,[rcx]
       mov       ecx,[rcx+8]
       xor       r10d,r10d
       test      ecx,ecx
       je        near ptr M02_L03
       movzx     r9d,byte ptr [rax]
       cmp       r9d,7F
       ja        short M02_L01
       mov       dword ptr [r8],1
M02_L00:
       mov       [rdx],r9d
       xor       eax,eax
       ret
M02_L01:
       mov       r10d,1
       lea       r11d,[r9-0C2]
       cmp       r11d,32
       ja        near ptr M02_L04
       add       r9d,0FFFFFF3E
       shl       r9d,6
       cmp       ecx,1
       jle       near ptr M02_L03
       movzx     r11d,byte ptr [rax+1]
       movsx     r11,r11b
       cmp       r11d,0FFFFFFC0
       jge       near ptr M02_L04
       lea       r9d,[r9+r11+100]
       cmp       r9d,800
       jb        near ptr M02_L02
       lea       r11d,[r9-820]
       cmp       r11d,4EF
       ja        near ptr M02_L04
       lea       r11d,[r9-0B60]
       cmp       r11d,1F
       jbe       near ptr M02_L04
       lea       r11d,[r9-0C00]
       cmp       r11d,0F
       jbe       short M02_L04
       mov       r10d,2
       cmp       ecx,2
       jle       short M02_L03
       movzx     r11d,byte ptr [rax+2]
       movsx     r11,r11b
       cmp       r11d,0FFFFFFC0
       jge       short M02_L04
       shl       r9d,6
       lea       r9d,[r9+r11-1FF80]
       cmp       r9d,0FFFF
       jbe       short M02_L02
       mov       r10d,3
       cmp       ecx,3
       jle       short M02_L03
       movzx     r11d,byte ptr [rax+3]
       movsx     r11,r11b
       cmp       r11d,0FFFFFFC0
       jge       short M02_L04
       shl       r9d,6
       lea       r9d,[r9+r11-3FFF80]
M02_L02:
       inc       r10d
       mov       [r8],r10d
       jmp       near ptr M02_L00
M02_L03:
       mov       [r8],r10d
       mov       dword ptr [rdx],0FFFD
       mov       eax,2
       ret
M02_L04:
       mov       [r8],r10d
       mov       dword ptr [rdx],0FFFD
       mov       eax,3
       ret
; Total bytes of code 299
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.BooleanAndFormattingBenchmarks.Baseline_Utf8Parser_TryParse_FalseClean()
;         => Utf8Parser.TryParse(_utf8False, out bool value, out _) && !value;
;            ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rcx+10]
       test      rax,rax
       je        short M00_L01
       lea       rcx,[rax+10]
       mov       eax,[rax+8]
M00_L00:
       cmp       eax,4
       jl        short M00_L02
       mov       edx,[rcx]
       and       edx,0DFDFDFDF
       cmp       edx,45555254
       je        short M00_L02
       cmp       eax,4
       jle       short M00_L02
       cmp       edx,534C4146
       jne       short M00_L02
       movzx     eax,byte ptr [rcx+4]
       and       eax,0FFFFFFDF
       cmp       eax,45
       jne       short M00_L02
       mov       eax,1
       ret
M00_L01:
       xor       ecx,ecx
       xor       eax,eax
       jmp       short M00_L00
M00_L02:
       xor       eax,eax
       ret
; Total bytes of code 77
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.BooleanAndFormattingBenchmarks.Baseline_Bool_TryParse_Chars_Padded()
;         => bool.TryParse(_strPaddedFalse.AsSpan(), out bool value) && !value;
;            ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       sub       rsp,38
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rsp+20],xmm4
       xor       eax,eax
       mov       [rsp+30],rax
       mov       rcx,[rcx+20]
       test      rcx,rcx
       jne       near ptr M00_L03
       xor       edx,edx
       xor       eax,eax
M00_L00:
       mov       rcx,217241A01E0
       cmp       rdx,rcx
       je        near ptr M00_L05
       cmp       eax,4
       jne       short M00_L01
       mov       rcx,20002000200020
       or        rcx,[rdx]
       mov       r8,65007500720074
       cmp       rcx,r8
       je        short M00_L05
M00_L01:
       mov       rcx,217241A01C0
       cmp       rdx,rcx
       je        short M00_L04
       cmp       eax,5
       jne       short M00_L02
       mov       rcx,20002000200020
       or        rcx,[rdx]
       mov       r8,73006C00610066
       xor       rcx,r8
       movzx     r8d,word ptr [rdx+8]
       or        r8d,20
       xor       r8d,65
       or        rcx,r8
       je        short M00_L04
M00_L02:
       mov       [rsp+20],rdx
       mov       [rsp+28],eax
       lea       rcx,[rsp+20]
       lea       rdx,[rsp+30]
       call      qword ptr [7FFF58A64348]; System.Boolean.<TryParse>g__TryParseUncommon|20_0(System.ReadOnlySpan`1<Char>, Boolean ByRef)
       test      eax,eax
       je        short M00_L07
       jmp       short M00_L06
M00_L03:
       lea       rdx,[rcx+0C]
       mov       eax,[rcx+8]
       jmp       near ptr M00_L00
M00_L04:
       xor       eax,eax
       mov       [rsp+30],eax
       jmp       short M00_L06
M00_L05:
       mov       dword ptr [rsp+30],1
M00_L06:
       cmp       byte ptr [rsp+30],0
       sete      al
       movzx     eax,al
       add       rsp,38
       ret
M00_L07:
       xor       eax,eax
       add       rsp,38
       ret
; Total bytes of code 236
```
```assembly
; System.Boolean.<TryParse>g__TryParseUncommon|20_0(System.ReadOnlySpan`1<Char>, Boolean ByRef)
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,20
       mov       rbx,rdx
       mov       rsi,[rcx]
       mov       edi,[rcx+8]
       cmp       edi,5
       jl        near ptr M01_L20
       xor       ebp,ebp
M01_L00:
       movzx     ecx,word ptr [rsi+rbp*2]
       cmp       ecx,100
       jge       near ptr M01_L15
       mov       rax,7FFFB58C6C20
       test      byte ptr [rax+rcx],80
       je        short M01_L02
M01_L01:
       inc       ebp
       cmp       ebp,edi
       jl        short M01_L00
       jmp       short M01_L03
M01_L02:
       cmp       word ptr [rsi+rbp*2],0
       je        short M01_L01
M01_L03:
       lea       r14d,[rdi-1]
       cmp       r14d,ebp
       jl        short M01_L07
       mov       ecx,r14d
       or        ecx,ebp
       jl        near ptr M01_L10
       cmp       r14d,edi
       jge       near ptr M01_L10
M01_L04:
       mov       ecx,r14d
       movzx     ecx,word ptr [rsi+rcx*2]
       cmp       ecx,100
       jge       near ptr M01_L16
       mov       rax,7FFFB58C6C20
       test      byte ptr [rax+rcx],80
       je        short M01_L06
M01_L05:
       dec       r14d
       cmp       r14d,ebp
       jge       short M01_L04
       jmp       short M01_L07
M01_L06:
       mov       ecx,r14d
       cmp       word ptr [rsi+rcx*2],0
       je        short M01_L05
M01_L07:
       mov       eax,r14d
       sub       eax,ebp
       inc       eax
       mov       ecx,ebp
       mov       edx,eax
       add       rcx,rdx
       mov       edx,edi
       cmp       rcx,rdx
       ja        near ptr M01_L19
       mov       ecx,ebp
       lea       rcx,[rsi+rcx*2]
       cmp       eax,edi
       je        near ptr M01_L20
       mov       rdx,217241A01E0
       cmp       rcx,rdx
       je        near ptr M01_L14
       cmp       eax,4
       jne       short M01_L08
       mov       rdx,20002000200020
       or        rdx,[rcx]
       mov       r8,65007500720074
       cmp       rdx,r8
       je        near ptr M01_L14
M01_L08:
       mov       byte ptr [rbx],0
       mov       rdx,217241A01C0
       cmp       rcx,rdx
       jne       short M01_L12
       mov       eax,1
M01_L09:
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M01_L10:
       cmp       r14d,edi
       jae       near ptr M01_L21
       mov       ecx,r14d
       movzx     ecx,word ptr [rsi+rcx*2]
       cmp       ecx,100
       jge       near ptr M01_L17
       mov       rax,7FFFB58C6C20
       test      byte ptr [rax+rcx],80
       je        near ptr M01_L18
M01_L11:
       dec       r14d
       cmp       r14d,ebp
       jge       short M01_L10
       jmp       near ptr M01_L07
M01_L12:
       cmp       eax,5
       je        short M01_L13
       xor       eax,eax
       jmp       short M01_L09
M01_L13:
       mov       rax,20002000200020
       or        rax,[rcx]
       mov       rdx,73006C00610066
       xor       rax,rdx
       movzx     ecx,word ptr [rcx+8]
       or        ecx,20
       xor       ecx,65
       or        rax,rcx
       sete      al
       movzx     eax,al
       jmp       short M01_L09
M01_L14:
       mov       byte ptr [rbx],1
       mov       eax,1
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M01_L15:
       call      qword ptr [7FFF58A66130]
       test      eax,eax
       jne       near ptr M01_L01
       jmp       near ptr M01_L02
M01_L16:
       call      qword ptr [7FFF58A66130]
       test      eax,eax
       jne       near ptr M01_L05
       jmp       near ptr M01_L06
M01_L17:
       call      qword ptr [7FFF58A66130]
       test      eax,eax
       jne       near ptr M01_L11
M01_L18:
       mov       eax,r14d
       cmp       word ptr [rsi+rax*2],0
       jne       near ptr M01_L07
       jmp       near ptr M01_L11
M01_L19:
       call      qword ptr [7FFF58837D50]
       int       3
M01_L20:
       mov       byte ptr [rbx],0
       xor       eax,eax
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M01_L21:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 526
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.BooleanAndFormattingBenchmarks.Format_Utf8TryWrite_Utf8String_And_Bool8()
;         _ = System.Text.Unicode.Utf8.TryWrite(_utf8Dest.AsSpan(), $"[{_utf8Str}:{_b8True}]", out int written);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         return written;
;         ^^^^^^^^^^^^^^^
       push      rsi
       push      rbx
       sub       rsp,48
       xor       eax,eax
       mov       [rsp+28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rsp+30],xmm4
       mov       [rsp+40],rax
       mov       rbx,rcx
       mov       r8,[rbx+30]
       test      r8,r8
       je        near ptr M00_L11
       lea       rcx,[r8+10]
       mov       r8d,[r8+8]
M00_L00:
       cmp       r8d,3
       setge     dl
       movzx     edx,dl
       xor       eax,eax
       mov       [rsp+28],rax
       mov       [rsp+30],eax
       mov       [rsp+34],dl
       mov       byte ptr [rsp+35],0
       mov       [rsp+38],rcx
       mov       [rsp+40],r8d
       test      edx,edx
       je        near ptr M00_L08
       mov       r8d,[rsp+30]
       mov       ecx,[rsp+40]
       cmp       r8d,ecx
       ja        near ptr M00_L20
       mov       edx,r8d
       add       rdx,[rsp+38]
       sub       ecx,r8d
       mov       r8d,0FFFFFFFF
       cmp       ecx,1
       jge       near ptr M00_L12
M00_L01:
       test      r8d,r8d
       jl        near ptr M00_L13
       add       r8d,[rsp+30]
       mov       [rsp+30],r8d
       mov       rdx,[rbx+60]
       cmp       byte ptr [rsp+35],0
       jne       near ptr M00_L14
       mov       r8d,[rsp+30]
       mov       ecx,[rsp+40]
       cmp       r8d,ecx
       ja        near ptr M00_L20
       mov       eax,r8d
       add       rax,[rsp+38]
       sub       ecx,r8d
       test      rdx,rdx
       je        near ptr M00_L15
       mov       esi,[rdx+8]
       cmp       esi,1
       jle       near ptr M00_L15
       add       rdx,10
       dec       esi
M00_L02:
       cmp       esi,ecx
       ja        near ptr M00_L09
       mov       r8d,esi
       mov       rcx,rax
       call      qword ptr [7FFF58675818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       add       esi,[rsp+30]
       mov       [rsp+30],esi
M00_L03:
       mov       r8d,[rsp+30]
       mov       ecx,[rsp+40]
       cmp       r8d,ecx
       ja        near ptr M00_L20
       mov       edx,r8d
       add       rdx,[rsp+38]
       sub       ecx,r8d
       mov       r8d,0FFFFFFFF
       cmp       ecx,1
       jge       near ptr M00_L16
M00_L04:
       test      r8d,r8d
       jl        near ptr M00_L17
       add       r8d,[rsp+30]
       mov       [rsp+30],r8d
       movzx     edx,byte ptr [rbx+50]
       cmp       byte ptr [rsp+35],0
       jne       near ptr M00_L18
       mov       r8d,[rsp+30]
       mov       ecx,[rsp+40]
       cmp       r8d,ecx
       ja        near ptr M00_L20
       mov       eax,r8d
       add       rax,[rsp+38]
       sub       ecx,r8d
       test      edx,edx
       je        near ptr M00_L19
       mov       rdx,26557715070
       mov       ebx,4
M00_L05:
       cmp       ebx,ecx
       ja        short M00_L10
       mov       r8d,ebx
       mov       rcx,rax
       call      qword ptr [7FFF58675818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       add       ebx,[rsp+30]
       mov       [rsp+30],ebx
M00_L06:
       mov       eax,[rsp+30]
       mov       ecx,[rsp+40]
       cmp       eax,ecx
       ja        near ptr M00_L20
       mov       edx,eax
       add       rdx,[rsp+38]
       sub       ecx,eax
       mov       eax,0FFFFFFFF
       cmp       ecx,1
       jge       near ptr M00_L21
M00_L07:
       test      eax,eax
       jl        near ptr M00_L22
       add       eax,[rsp+30]
       mov       [rsp+30],eax
M00_L08:
       xor       eax,eax
       cmp       byte ptr [rsp+34],0
       cmovne    eax,[rsp+30]
       add       rsp,48
       pop       rbx
       pop       rsi
       ret
M00_L09:
       mov       byte ptr [rsp+34],0
       jmp       short M00_L08
M00_L10:
       mov       byte ptr [rsp+34],0
       jmp       short M00_L08
M00_L11:
       xor       ecx,ecx
       xor       r8d,r8d
       jmp       near ptr M00_L00
M00_L12:
       mov       byte ptr [rdx],5B
       mov       r8d,1
       jmp       near ptr M00_L01
M00_L13:
       mov       byte ptr [rsp+34],0
       jmp       short M00_L08
M00_L14:
       lea       rcx,[rsp+28]
       xor       r8d,r8d
       call      qword ptr [7FFF58A743D8]
       test      eax,eax
       je        short M00_L08
       jmp       near ptr M00_L03
M00_L15:
       xor       edx,edx
       xor       esi,esi
       jmp       near ptr M00_L02
M00_L16:
       mov       byte ptr [rdx],3A
       mov       r8d,1
       jmp       near ptr M00_L04
M00_L17:
       mov       byte ptr [rsp+34],0
       jmp       short M00_L08
M00_L18:
       lea       rcx,[rsp+28]
       xor       r8d,r8d
       call      qword ptr [7FFF58A745A0]
       test      eax,eax
       je        near ptr M00_L08
       jmp       near ptr M00_L06
M00_L19:
       mov       rdx,26557715078
       mov       ebx,5
       jmp       near ptr M00_L05
M00_L20:
       call      qword ptr [7FFF58847D50]
       int       3
M00_L21:
       mov       byte ptr [rdx],5D
       mov       eax,1
       jmp       near ptr M00_L07
M00_L22:
       mov       byte ptr [rsp+34],0
       jmp       near ptr M00_L08
; Total bytes of code 665
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M01_L11
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M01_L11
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       ja        short M01_L01
       test      r8b,18
       jne       short M01_L06
       test      r8b,4
       je        short M01_L00
       mov       r8d,[rdx]
       mov       [rcx],r8d
       mov       edx,[rax-4]
       mov       [r10-4],edx
       jmp       short M01_L04
M01_L00:
       test      r8,r8
       je        short M01_L04
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M01_L04
       jmp       short M01_L07
M01_L01:
       cmp       r8,40
       ja        short M01_L08
M01_L02:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       ja        short M01_L05
M01_L03:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
M01_L04:
       vzeroupper
       ret
M01_L05:
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       jbe       short M01_L03
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       short M01_L03
M01_L06:
       mov       r8,[rdx]
       mov       [rcx],r8
       mov       rcx,[rax-8]
       mov       [r10-8],rcx
       jmp       short M01_L04
M01_L07:
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       short M01_L04
M01_L08:
       cmp       r8,800
       ja        short M01_L12
       cmp       r8,100
       jb        short M01_L09
       mov       r9,rcx
       and       r9,3F
       neg       r9
       add       r9,40
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rdx,r9
       add       rcx,r9
       sub       r8,r9
M01_L09:
       mov       r9,r8
       shr       r9,6
M01_L10:
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M01_L10
       and       r8,3F
       cmp       r8,10
       ja        near ptr M01_L02
       jmp       near ptr M01_L03
M01_L11:
       cmp       rcx,rdx
       jne       short M01_L12
       cmp       [rdx],dl
       jmp       near ptr M01_L04
M01_L12:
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
       call      qword ptr [7FFFB6539030]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rcx,[rbp-0A8]
       mov       rdx,[rbp-0B0]
       mov       r8,[rbp-0B8]
       call      qword ptr [rax]
       lea       rcx,[rbp-0A0]
       call      qword ptr [7FFFB6539038]; CORINFO_HELP_JIT_PINVOKE_END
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
       call      qword ptr [7FFFB653EC68]
       mov       rsi,rax
       mov       rcx,rax
       call      qword ptr [7FFFB6539058]; Precode of System.RuntimeTypeHandle.GetRuntimeTypeFromHandle(IntPtr)
       mov       rdx,rax
       mov       rcx,rbx
       mov       r8d,1
       call      qword ptr [7FFFB654A5E8]
       mov       r8,rax
       test      r8,r8
       je        short M03_L00
       mov       rcx,rsi
       cmp       [r8],rcx
       je        short M03_L00
       mov       rdx,rax
       call      qword ptr [7FFFB6539090]; Precode of System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       mov       r8,rax
M03_L00:
       mov       rax,r8
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 88
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.BooleanAndFormattingBenchmarks.Format_Utf8TryWrite_StringView_And_CString()
;         var view = ReadOnlyUtf8StringView.FromUtf8Span(_utf8RawBytes);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         _ = System.Text.Unicode.Utf8.TryWrite(_utf8Dest.AsSpan(), $"[{view}:{_roCString}]", out int written);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         return written;
;         ^^^^^^^^^^^^^^^
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,48
       xor       eax,eax
       mov       [rsp+28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rsp+30],xmm4
       mov       [rsp+40],rax
       mov       rbx,rcx
       mov       r8,[rbx+28]
       test      r8,r8
       je        near ptr M00_L08
       lea       rdx,[r8+10]
       mov       esi,[r8+8]
M00_L00:
       mov       r8,[rbx+30]
       test      r8,r8
       je        near ptr M00_L09
       lea       rcx,[r8+10]
       mov       r8d,[r8+8]
M00_L01:
       cmp       r8d,3
       setge     al
       movzx     eax,al
       xor       r10d,r10d
       mov       [rsp+28],r10
       mov       [rsp+30],r10d
       mov       [rsp+34],al
       mov       byte ptr [rsp+35],0
       mov       [rsp+38],rcx
       mov       [rsp+40],r8d
       test      eax,eax
       je        near ptr M00_L07
       mov       r8d,[rsp+30]
       mov       ecx,[rsp+40]
       cmp       r8d,ecx
       ja        near ptr M00_L18
       mov       eax,r8d
       add       rax,[rsp+38]
       sub       ecx,r8d
       mov       r8d,0FFFFFFFF
       cmp       ecx,1
       jge       near ptr M00_L10
M00_L02:
       test      r8d,r8d
       jl        near ptr M00_L11
       add       r8d,[rsp+30]
       mov       [rsp+30],r8d
       mov       r8d,[rsp+30]
       mov       ecx,[rsp+40]
       cmp       r8d,ecx
       ja        near ptr M00_L18
       mov       eax,r8d
       add       rax,[rsp+38]
       sub       ecx,r8d
       cmp       esi,ecx
       ja        near ptr M00_L12
       mov       r8d,esi
       mov       rcx,rax
       call      qword ptr [7FFF58675818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       add       esi,[rsp+30]
       mov       [rsp+30],esi
       mov       ecx,[rsp+30]
       mov       eax,[rsp+40]
       cmp       ecx,eax
       ja        near ptr M00_L18
       mov       edx,ecx
       add       rdx,[rsp+38]
       sub       eax,ecx
       mov       ecx,0FFFFFFFF
       cmp       eax,1
       jge       near ptr M00_L13
M00_L03:
       test      ecx,ecx
       jl        near ptr M00_L14
       add       ecx,[rsp+30]
       mov       [rsp+30],ecx
       mov       rbx,[rbx+68]
       cmp       byte ptr [rsp+35],0
       jne       near ptr M00_L15
       mov       ecx,[rsp+30]
       mov       esi,[rsp+40]
       cmp       ecx,esi
       ja        near ptr M00_L18
       mov       edi,ecx
       add       rdi,[rsp+38]
       sub       esi,ecx
       test      rbx,rbx
       je        near ptr M00_L16
       mov       rcx,rbx
       call      qword ptr [7FFF5884D140]; System.SpanHelpers.IndexOfNullByte(Byte*)
       mov       ebp,eax
       test      ebp,ebp
       jl        near ptr M00_L18
       mov       rdx,rbx
M00_L04:
       cmp       ebp,esi
       ja        near ptr M00_L17
       mov       r8d,ebp
       mov       rcx,rdi
       call      qword ptr [7FFF58675818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       add       ebp,[rsp+30]
       mov       [rsp+30],ebp
M00_L05:
       mov       eax,[rsp+30]
       mov       ecx,[rsp+40]
       cmp       eax,ecx
       ja        near ptr M00_L18
       mov       edx,eax
       add       rdx,[rsp+38]
       sub       ecx,eax
       mov       eax,0FFFFFFFF
       cmp       ecx,1
       jge       near ptr M00_L19
M00_L06:
       test      eax,eax
       jl        near ptr M00_L20
       add       eax,[rsp+30]
       mov       [rsp+30],eax
M00_L07:
       xor       eax,eax
       cmp       byte ptr [rsp+34],0
       cmovne    eax,[rsp+30]
       add       rsp,48
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M00_L08:
       xor       edx,edx
       xor       esi,esi
       jmp       near ptr M00_L00
M00_L09:
       xor       ecx,ecx
       xor       r8d,r8d
       jmp       near ptr M00_L01
M00_L10:
       mov       byte ptr [rax],5B
       mov       r8d,1
       jmp       near ptr M00_L02
M00_L11:
       mov       byte ptr [rsp+34],0
       jmp       short M00_L07
M00_L12:
       mov       byte ptr [rsp+34],0
       jmp       short M00_L07
M00_L13:
       mov       byte ptr [rdx],3A
       mov       ecx,1
       jmp       near ptr M00_L03
M00_L14:
       mov       byte ptr [rsp+34],0
       jmp       short M00_L07
M00_L15:
       lea       rcx,[rsp+28]
       mov       rdx,rbx
       xor       r8d,r8d
       call      qword ptr [7FFF58A74480]
       test      eax,eax
       je        short M00_L07
       jmp       near ptr M00_L05
M00_L16:
       xor       edx,edx
       xor       ebp,ebp
       jmp       near ptr M00_L04
M00_L17:
       mov       byte ptr [rsp+34],0
       jmp       near ptr M00_L07
M00_L18:
       call      qword ptr [7FFF58847D50]
       int       3
M00_L19:
       mov       byte ptr [rdx],5D
       mov       eax,1
       jmp       near ptr M00_L06
M00_L20:
       mov       byte ptr [rsp+34],0
       jmp       near ptr M00_L07
; Total bytes of code 617
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M01_L10
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M01_L10
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       jbe       short M01_L03
       cmp       r8,40
       ja        near ptr M01_L07
M01_L00:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       ja        short M01_L04
M01_L01:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
M01_L02:
       vzeroupper
       ret
M01_L03:
       test      r8b,18
       je        short M01_L05
       mov       r8,[rdx]
       mov       [rcx],r8
       mov       rdx,[rax-8]
       mov       [r10-8],rdx
       jmp       short M01_L02
M01_L04:
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       jbe       short M01_L01
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       short M01_L01
M01_L05:
       test      r8b,4
       je        short M01_L06
       mov       edx,[rdx]
       mov       [rcx],edx
       mov       ecx,[rax-4]
       mov       [r10-4],ecx
       jmp       short M01_L02
M01_L06:
       test      r8,r8
       je        short M01_L02
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M01_L02
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       short M01_L02
M01_L07:
       cmp       r8,800
       ja        short M01_L11
       cmp       r8,100
       jb        short M01_L08
       mov       r9,rcx
       and       r9,3F
       neg       r9
       add       r9,40
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rdx,r9
       add       rcx,r9
       sub       r8,r9
M01_L08:
       mov       r9,r8
       shr       r9,6
M01_L09:
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M01_L09
       and       r8,3F
       cmp       r8,10
       ja        near ptr M01_L00
       jmp       near ptr M01_L01
M01_L10:
       cmp       rcx,rdx
       jne       short M01_L11
       cmp       [rdx],dl
       jmp       near ptr M01_L02
M01_L11:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFF586766E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 309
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
       jae       near ptr M02_L07
M02_L00:
       cmp       rax,4
       jae       near ptr M02_L09
M02_L01:
       test      rax,rax
       jne       near ptr M02_L10
M02_L02:
       cmp       rbx,7FFFFFFF
       jae       near ptr M02_L21
       mov       eax,ecx
       lea       rdx,[rax+rbx]
       test      dl,1F
       jne       near ptr M02_L11
M02_L03:
       add       rax,rbx
       test      al,3F
       jne       near ptr M02_L12
M02_L04:
       mov       edx,ebx
       neg       edx
       add       edx,7FFFFFFF
       and       edx,0FFFFFFC0
       mov       eax,edx
       cmp       rax,rbx
       jbe       near ptr M02_L14
M02_L05:
       vmovups   zmm0,[rcx+rbx]
       vptestnmb k1,zmm0,zmm0
       kmovq     rdx,k1
       test      rdx,rdx
       je        near ptr M02_L13
       xor       ecx,ecx
       tzcnt     rcx,rdx
       mov       eax,ecx
       add       eax,ebx
M02_L06:
       vzeroupper
       add       rsp,20
       pop       rbx
       ret
M02_L07:
       add       rax,0FFFFFFFFFFFFFFF8
       cmp       byte ptr [rcx+rbx],0
       je        near ptr M02_L22
       cmp       byte ptr [rcx+rbx+1],0
       je        near ptr M02_L23
       cmp       byte ptr [rcx+rbx+2],0
       je        near ptr M02_L24
       cmp       byte ptr [rcx+rbx+3],0
       je        near ptr M02_L25
       cmp       byte ptr [rcx+rbx+4],0
       je        near ptr M02_L26
       cmp       byte ptr [rcx+rbx+5],0
       je        near ptr M02_L27
       cmp       byte ptr [rcx+rbx+6],0
       je        near ptr M02_L28
       cmp       byte ptr [rcx+rbx+7],0
       je        near ptr M02_L29
       add       rbx,8
M02_L08:
       cmp       rax,8
       jae       short M02_L07
       jmp       near ptr M02_L00
M02_L09:
       add       rax,0FFFFFFFFFFFFFFFC
       cmp       byte ptr [rcx+rbx],0
       je        near ptr M02_L22
       cmp       byte ptr [rcx+rbx+1],0
       je        near ptr M02_L23
       cmp       byte ptr [rcx+rbx+2],0
       je        near ptr M02_L24
       cmp       byte ptr [rcx+rbx+3],0
       je        near ptr M02_L25
       add       rbx,4
       test      rax,rax
       je        near ptr M02_L02
M02_L10:
       dec       rax
       cmp       byte ptr [rcx+rbx],0
       je        near ptr M02_L22
       inc       rbx
       jmp       near ptr M02_L01
M02_L11:
       vxorps    xmm0,xmm0,xmm0
       vpcmpeqb  xmm0,xmm0,[rcx+rbx]
       vpmovmskb edx,xmm0
       test      edx,edx
       jne       near ptr M02_L17
       add       rbx,10
       jmp       near ptr M02_L03
M02_L12:
       vxorps    ymm0,ymm0,ymm0
       vpcmpeqb  ymm0,ymm0,[rcx+rbx]
       vpmovmskb edx,ymm0
       test      edx,edx
       jne       near ptr M02_L18
       add       rbx,20
       jmp       near ptr M02_L04
M02_L13:
       add       rbx,40
       cmp       rax,rbx
       ja        near ptr M02_L05
M02_L14:
       mov       eax,ebx
       neg       eax
       add       eax,7FFFFFFF
       and       eax,0FFFFFFE0
       cmp       rax,rbx
       jbe       short M02_L15
       vxorps    ymm0,ymm0,ymm0
       vpcmpeqb  ymm0,ymm0,[rcx+rbx]
       vpmovmskb eax,ymm0
       test      eax,eax
       jne       short M02_L19
       add       rbx,20
M02_L15:
       mov       eax,ebx
       neg       eax
       add       eax,7FFFFFFF
       and       eax,0FFFFFFF0
       cmp       rax,rbx
       jbe       short M02_L16
       vxorps    xmm0,xmm0,xmm0
       vpcmpeqb  xmm0,xmm0,[rcx+rbx]
       vpmovmskb eax,xmm0
       test      eax,eax
       jne       short M02_L20
       add       rbx,10
M02_L16:
       cmp       rbx,7FFFFFFF
       jae       short M02_L21
       mov       rax,rbx
       neg       rax
       add       rax,7FFFFFFF
       jmp       near ptr M02_L08
M02_L17:
       xor       eax,eax
       tzcnt     eax,edx
       add       eax,ebx
       jmp       near ptr M02_L06
M02_L18:
       xor       eax,eax
       tzcnt     eax,edx
       add       eax,ebx
       jmp       near ptr M02_L06
M02_L19:
       xor       ecx,ecx
       tzcnt     ecx,eax
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M02_L06
M02_L20:
       xor       ecx,ecx
       tzcnt     ecx,eax
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M02_L06
M02_L21:
       call      qword ptr [7FFF58A76C40]
       int       3
M02_L22:
       mov       eax,ebx
       jmp       near ptr M02_L06
M02_L23:
       lea       eax,[rbx+1]
       jmp       near ptr M02_L06
M02_L24:
       lea       eax,[rbx+2]
       jmp       near ptr M02_L06
M02_L25:
       lea       eax,[rbx+3]
       jmp       near ptr M02_L06
M02_L26:
       lea       eax,[rbx+4]
       jmp       near ptr M02_L06
M02_L27:
       lea       eax,[rbx+5]
       jmp       near ptr M02_L06
M02_L28:
       lea       eax,[rbx+6]
       jmp       near ptr M02_L06
M02_L29:
       lea       eax,[rbx+7]
       jmp       near ptr M02_L06
; Total bytes of code 647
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
       call      qword ptr [7FFFB6539030]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rcx,[rbp-0A8]
       mov       rdx,[rbp-0B0]
       mov       r8,[rbp-0B8]
       call      qword ptr [rax]
       lea       rcx,[rbp-0A0]
       call      qword ptr [7FFFB6539038]; CORINFO_HELP_JIT_PINVOKE_END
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
       call      qword ptr [7FFFB653EC68]
       mov       rsi,rax
       mov       rcx,rax
       call      qword ptr [7FFFB6539058]; Precode of System.RuntimeTypeHandle.GetRuntimeTypeFromHandle(IntPtr)
       mov       rdx,rax
       mov       rcx,rbx
       mov       r8d,1
       call      qword ptr [7FFFB654A5E8]
       mov       r8,rax
       test      r8,r8
       je        short M04_L00
       mov       rcx,rsi
       cmp       [r8],rcx
       je        short M04_L00
       mov       rdx,rax
       call      qword ptr [7FFFB6539090]; Precode of System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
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
; SharpFFI.Benchmarks.BooleanAndFormattingBenchmarks.Format_CharSpanTryWrite_Utf8String_And_Bool8()
;         _ = MemoryExtensions.TryWrite(_charDest.AsSpan(), $"[{_utf8Str}:{_b8True}]", out int written);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         return written;
;         ^^^^^^^^^^^^^^^
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,80
       lea       rbp,[rsp+0B0]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu32 [rbp-70],zmm4
       mov       rbx,rcx
       mov       rcx,[rbx+38]
       test      rcx,rcx
       je        near ptr M00_L08
       lea       rdx,[rcx+10]
       mov       ecx,[rcx+8]
M00_L00:
       cmp       ecx,3
       setge     r8b
       movzx     r8d,r8b
       xor       r9d,r9d
       mov       [rbp-50],r9
       mov       [rbp-48],r9d
       mov       [rbp-44],r8b
       mov       byte ptr [rbp-43],0
       mov       [rbp-40],rdx
       mov       [rbp-38],ecx
       test      r8d,r8d
       je        near ptr M00_L07
       mov       ecx,[rbp-48]
       mov       edx,[rbp-38]
       cmp       ecx,edx
       ja        near ptr M00_L19
       mov       r8,[rbp-40]
       mov       r9d,ecx
       lea       r8,[r8+r9*2]
       sub       edx,ecx
       je        near ptr M00_L09
       mov       word ptr [r8],5B
       mov       ecx,[rbp-48]
       inc       ecx
       mov       [rbp-48],ecx
       mov       rdx,[rbx+60]
       cmp       byte ptr [rbp-43],0
       jne       near ptr M00_L10
       mov       ecx,[rbp-48]
       mov       esi,[rbp-38]
       cmp       ecx,esi
       ja        near ptr M00_L19
       mov       r8,[rbp-40]
       mov       r9d,ecx
       lea       rdi,[r8+r9*2]
       sub       esi,ecx
       mov       rcx,2233B000108
       mov       r14,[rcx]
       test      rdx,rdx
       je        near ptr M00_L11
       mov       r15d,[rdx+8]
       cmp       r15d,1
       jle       near ptr M00_L11
       add       rdx,10
       dec       r15d
       mov       r13,rdx
M00_L01:
       mov       [rbp-58],r13
       mov       [rbp-60],rdi
       lea       rcx,[rbp-68]
       mov       [rsp+20],rcx
       lea       rcx,[rbp-70]
       mov       [rsp+28],rcx
       mov       rcx,r13
       mov       edx,r15d
       mov       r8,rdi
       mov       r9d,esi
       call      qword ptr [7FFF58864E70]; System.Text.Unicode.Utf8Utility.TranscodeToUtf16(Byte*, Int32, Char*, Int32, Byte* ByRef, Char* ByRef)
       mov       ecx,[rbp-68]
       sub       ecx,r13d
       mov       rax,[rbp-70]
       sub       rax,rdi
       mov       r10,rax
       shr       r10,3F
       add       rax,r10
       sar       rax,1
       cmp       ecx,r15d
       jne       near ptr M00_L12
M00_L02:
       test      eax,eax
       jl        near ptr M00_L13
       mov       ecx,1
M00_L03:
       xor       edx,edx
       mov       [rbp-58],rdx
       mov       [rbp-60],rdx
       test      ecx,ecx
       je        near ptr M00_L14
       add       eax,[rbp-48]
       mov       [rbp-48],eax
M00_L04:
       mov       ecx,[rbp-48]
       mov       edx,[rbp-38]
       cmp       ecx,edx
       ja        near ptr M00_L19
       mov       r8,[rbp-40]
       mov       eax,ecx
       lea       r8,[r8+rax*2]
       sub       edx,ecx
       je        near ptr M00_L15
       mov       word ptr [r8],3A
       mov       ecx,[rbp-48]
       inc       ecx
       mov       [rbp-48],ecx
       movzx     edx,byte ptr [rbx+50]
       cmp       byte ptr [rbp-43],0
       jne       near ptr M00_L16
       mov       ecx,[rbp-48]
       mov       r8d,[rbp-38]
       cmp       ecx,r8d
       ja        near ptr M00_L19
       mov       rax,[rbp-40]
       mov       r10d,ecx
       lea       rax,[rax+r10*2]
       sub       r8d,ecx
       test      edx,edx
       je        near ptr M00_L18
       cmp       r8d,4
       jb        near ptr M00_L17
       mov       r8,65007500720054
       mov       [rax],r8
       mov       ecx,4
M00_L05:
       add       ecx,[rbp-48]
       mov       [rbp-48],ecx
M00_L06:
       mov       eax,[rbp-48]
       mov       ecx,[rbp-38]
       cmp       eax,ecx
       ja        near ptr M00_L19
       mov       rdx,[rbp-40]
       mov       r8d,eax
       lea       rdx,[rdx+r8*2]
       sub       ecx,eax
       je        near ptr M00_L20
       mov       word ptr [rdx],5D
       mov       eax,[rbp-48]
       inc       eax
       mov       [rbp-48],eax
M00_L07:
       xor       eax,eax
       cmp       byte ptr [rbp-44],0
       cmovne    eax,[rbp-48]
       add       rsp,80
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L08:
       xor       edx,edx
       xor       ecx,ecx
       jmp       near ptr M00_L00
M00_L09:
       mov       byte ptr [rbp-44],0
       jmp       short M00_L07
M00_L10:
       lea       rcx,[rbp-50]
       xor       r8d,r8d
       call      qword ptr [7FFF58A943C0]
       test      eax,eax
       je        short M00_L07
       jmp       near ptr M00_L04
M00_L11:
       xor       r13d,r13d
       xor       r15d,r15d
       jmp       near ptr M00_L01
M00_L12:
       mov       [rsp+20],esi
       mov       [rsp+28],ecx
       mov       [rsp+30],eax
       xor       ecx,ecx
       mov       [rsp+38],ecx
       mov       rcx,r14
       mov       rdx,r13
       mov       r8d,r15d
       mov       r9,rdi
       call      qword ptr [7FFF58A965E0]
       jmp       near ptr M00_L02
M00_L13:
       xor       eax,eax
       xor       ecx,ecx
       jmp       near ptr M00_L03
M00_L14:
       mov       byte ptr [rbp-44],0
       jmp       near ptr M00_L07
M00_L15:
       mov       byte ptr [rbp-44],0
       jmp       near ptr M00_L07
M00_L16:
       lea       rcx,[rbp-50]
       xor       r8d,r8d
       call      qword ptr [7FFF58A944C8]
       test      eax,eax
       je        near ptr M00_L07
       jmp       near ptr M00_L06
M00_L17:
       mov       byte ptr [rbp-44],0
       jmp       near ptr M00_L07
M00_L18:
       cmp       r8d,5
       jb        short M00_L17
       mov       rcx,73006C00610046
       mov       [rax],rcx
       mov       word ptr [rax+8],65
       mov       ecx,5
       jmp       near ptr M00_L05
M00_L19:
       call      qword ptr [7FFF58867D50]
       int       3
M00_L20:
       mov       byte ptr [rbp-44],0
       jmp       near ptr M00_L07
; Total bytes of code 766
```
```assembly
; System.Text.Unicode.Utf8Utility.TranscodeToUtf16(Byte*, Int32, Char*, Int32, Byte* ByRef, Char* ByRef)
       push      rsi
       push      rbx
       cmp       edx,r9d
       mov       eax,r9d
       cmovle    eax,edx
       xor       r10d,r10d
       cmp       rax,10
       jb        short M01_L01
       cmp       rax,40
       jae       near ptr M01_L35
       cmp       rax,20
       jae       near ptr M01_L39
       lea       r11,[rax-10]
       vmovups   xmm0,[rcx]
       vptest    xmm0,xmmword ptr [7FFF5870DBA0]
       jne       short M01_L01
       vpmovzxbw xmm1,xmm0
       vpsrldq   xmm0,xmm0,8
       vpmovzxbw xmm0,xmm0
       vmovups   [r8],xmm1
       vmovups   [r8+10],xmm0
       lea       rbx,[r8+20]
       test      bl,1
       jne       near ptr M01_L43
       and       rbx,0FFFFFFFFFFFFFFF0
       mov       r10,rbx
       sub       r10,r8
       shr       r10,1
M01_L00:
       cmp       r10,r11
       jbe       near ptr M01_L15
M01_L01:
       sub       rax,r10
       cmp       rax,4
       jb        near ptr M01_L44
       lea       r11,[r10+rax-4]
       mov       ebx,[rcx+r10]
       test      ebx,80808080
       jne       short M01_L03
M01_L02:
       lea       rsi,[r8+r10*2]
       vmovd     xmm0,ebx
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [rsi],xmm0
       add       r10,4
       cmp       r10,r11
       ja        near ptr M01_L44
       mov       ebx,[rcx+r10]
       test      ebx,80808080
       je        short M01_L02
M01_L03:
       movzx     eax,bl
       test      al,80
       jne       short M01_L05
M01_L04:
       movzx     eax,bl
       mov       [r8+r10*2],ax
       inc       r10
       shr       ebx,8
       movzx     eax,bl
       test      al,80
       je        short M01_L04
M01_L05:
       add       rcx,r10
       lea       r8,[r8+r10*2]
       cmp       r10d,edx
       je        near ptr M01_L46
       sub       edx,r10d
       sub       r9d,r10d
       cmp       edx,4
       jl        near ptr M01_L29
       mov       edx,edx
       lea       rdx,[rcx+rdx-4]
M01_L06:
       mov       eax,[rcx]
M01_L07:
       test      eax,80808080
       je        near ptr M01_L47
M01_L08:
       test      al,80
       jne       short M01_L12
       cmp       r9d,3
       jl        near ptr M01_L17
       mov       r10d,1
       movzx     r11d,al
       mov       [r8],r11w
       test      eax,8000
       je        near ptr M01_L16
M01_L09:
       add       rcx,r10
       lea       r8,[r8+r10*2]
       sub       r9d,r10d
M01_L10:
       cmp       rcx,rdx
       ja        near ptr M01_L26
M01_L11:
       mov       eax,[rcx]
M01_L12:
       lea       r10d,[rax-80C0]
       test      r10d,0C0E0
       jne       near ptr M01_L21
       cmp       al,0C2
       jb        near ptr M01_L61
       mov       r10d,eax
       and       r10d,0C0FF0000
       add       r10d,7F3E0000
       cmp       r10d,1D0000
       ja        short M01_L14
M01_L13:
       cmp       r9d,2
       jl        near ptr M01_L26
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
       ja        near ptr M01_L26
       mov       eax,[rcx]
       mov       r10d,eax
       and       r10d,0C0FF
       add       r10d,0FFFF7F3E
       cmp       r10d,1D
       ja        near ptr M01_L07
       mov       r10d,eax
       and       r10d,0C0FF0000
       add       r10d,7F3E0000
       cmp       r10d,1D0000
       jbe       short M01_L13
M01_L14:
       mov       r10d,eax
       shr       r10d,8
       movzx     r10d,r10b
       movzx     r11d,al
       shl       r11d,6
       lea       r10d,[r10+r11-3080]
       test      eax,800000
       jne       near ptr M01_L20
       test      eax,eax
       jge       near ptr M01_L33
       cmp       r9d,2
       jl        near ptr M01_L26
       mov       [r8],r10w
       shr       eax,10
       movzx     r10d,al
       mov       [r8+2],r10w
       add       rcx,3
       add       r8,4
       add       r9d,0FFFFFFFE
       cmp       rdx,rcx
       jb        near ptr M01_L26
       jmp       near ptr M01_L11
M01_L15:
       vmovups   xmm0,[rcx+r10]
       vptest    xmm0,xmmword ptr [7FFF5870DBA0]
       jne       near ptr M01_L01
       vpmovzxbw xmm1,xmm0
       vpsrldq   xmm0,xmm0,8
       vpmovzxbw xmm0,xmm0
       vmovups   [rbx],xmm1
       vmovups   [rbx+10],xmm0
       add       r10,10
       add       rbx,20
       cmp       r10,r11
       jbe       short M01_L15
       jmp       near ptr M01_L01
M01_L16:
       mov       r10d,2
       mov       r11d,eax
       shr       r11d,8
       movzx     ebx,r11b
       mov       [r8+2],bx
       test      eax,800000
       jne       near ptr M01_L09
       mov       r10d,3
       shr       r11d,8
       movzx     eax,r11b
       mov       [r8+4],ax
       jmp       near ptr M01_L09
M01_L17:
       test      r9d,r9d
       je        short M01_L18
       inc       rcx
       mov       r10,r8
       lea       r8,[r10+2]
       movzx     r11d,al
       mov       [r10],r11w
       dec       r9d
       test      eax,8000
       jne       near ptr M01_L10
       test      r9d,r9d
       je        short M01_L18
       inc       rcx
       mov       r9d,eax
       shr       r9d,8
       mov       r10,r8
       lea       r8,[r10+2]
       movzx     r9d,r9b
       mov       [r10],r9w
       test      eax,800000
       jne       short M01_L19
M01_L18:
       mov       eax,1
       jmp       near ptr M01_L31
M01_L19:
       xor       r9d,r9d
       jmp       near ptr M01_L10
M01_L20:
       test      r9d,r9d
       je        near ptr M01_L26
       mov       [r8],r10w
       add       rcx,2
       add       r8,2
       dec       r9d
       cmp       rdx,rcx
       jb        near ptr M01_L26
       mov       eax,[rcx]
M01_L21:
       lea       r10d,[rax-8080E0]
       test      r10d,0C0C0F0
       jne       near ptr M01_L56
M01_L22:
       test      eax,200F
       je        near ptr M01_L61
       lea       r10d,[rax-200D]
       test      r10d,200F
       je        near ptr M01_L61
       test      r9d,r9d
       je        short M01_L18
       lea       r10d,[rax+20000000]
       test      r10d,0F0000000
       je        near ptr M01_L53
M01_L23:
       mov       r10d,eax
       and       r10d,3F0000
       shr       r10d,10
       mov       r11d,eax
       and       r11d,3F00
       shr       r11d,2
       or        r10d,r11d
       mov       r11d,eax
       and       r11d,0F
       shl       r11d,0C
       or        r10d,r11d
       mov       [r8],r10w
       add       rcx,3
       add       r8,2
       dec       r9d
M01_L24:
       test      eax,eax
       jge       short M01_L32
M01_L25:
       cmp       rcx,rdx
       jbe       near ptr M01_L54
M01_L26:
       sub       edx,ecx
       add       edx,4
       test      edx,edx
       jle       short M01_L30
M01_L27:
       movzx     eax,byte ptr [rcx]
       cmp       eax,7F
       ja        near ptr M01_L57
       test      r9d,r9d
       je        near ptr M01_L18
       mov       [r8],ax
       inc       rcx
       add       r8,2
       dec       edx
M01_L28:
       dec       r9d
M01_L29:
       test      edx,edx
       jg        short M01_L27
M01_L30:
       xor       eax,eax
M01_L31:
       mov       rdx,[rsp+38]
       mov       [rdx],rcx
       mov       r10,[rsp+40]
       mov       [r10],r8
       vzeroupper
       pop       rbx
       pop       rsi
       ret
M01_L32:
       test      r9d,r9d
       je        near ptr M01_L18
       shr       eax,18
       mov       [r8],ax
       inc       rcx
       add       r8,2
       dec       r9d
       jmp       short M01_L25
M01_L33:
       cmp       r9d,3
       jl        short M01_L26
       mov       [r8],r10w
       shr       eax,10
       movzx     r10d,al
       mov       [r8+2],r10w
       shr       eax,8
       mov       [r8+4],ax
       add       rcx,4
       add       r8,6
       add       r9d,0FFFFFFFD
M01_L34:
       cmp       rcx,rdx
       jbe       near ptr M01_L06
       jmp       near ptr M01_L26
M01_L35:
       lea       r11,[rax-40]
       vmovups   zmm0,[rcx]
       vptestmd  k1,zmm0,dword bcst [7FFF5870DBA0]
       kortestw  k1,k1
       jne       near ptr M01_L01
       vmovaps   zmm1,zmm0
       vpmovzxbw zmm1,ymm1
       vextracti32x8 ymm0,zmm0,1
       vpmovzxbw zmm0,ymm0
       vmovups   [r8],zmm1
       vmovups   [r8+40],zmm0
       lea       rbx,[r8+80]
       test      bl,1
       jne       short M01_L36
       and       rbx,0FFFFFFFFFFFFFFC0
       mov       r10,rbx
       sub       r10,r8
       shr       r10,1
       jmp       short M01_L38
M01_L36:
       mov       r10d,40
       cmp       r10,r11
       ja        near ptr M01_L01
M01_L37:
       vmovups   zmm0,[rcx+r10]
       vptestmd  k1,zmm0,dword bcst [7FFF5870DBA0]
       kortestw  k1,k1
       jne       near ptr M01_L01
       vmovaps   zmm1,zmm0
       vpmovzxbw zmm1,ymm1
       vextracti32x8 ymm0,zmm0,1
       vpmovzxbw zmm0,ymm0
       vmovups   [rbx],zmm1
       vmovups   [rbx+40],zmm0
       add       r10,40
       add       rbx,80
M01_L38:
       cmp       r10,r11
       jbe       short M01_L37
       jmp       near ptr M01_L01
M01_L39:
       lea       r11,[rax-20]
       vmovups   ymm0,[rcx]
       vptest    ymm0,ymmword ptr [7FFF5870DBC0]
       jne       near ptr M01_L01
       vmovaps   ymm1,ymm0
       vpmovzxbw ymm1,xmm1
       vextracti128 xmm0,ymm0,1
       vpmovzxbw ymm0,xmm0
       vmovups   [r8],ymm1
       vmovups   [r8+20],ymm0
       lea       rbx,[r8+40]
       test      bl,1
       jne       short M01_L40
       and       rbx,0FFFFFFFFFFFFFFE0
       mov       r10,rbx
       sub       r10,r8
       shr       r10,1
       jmp       short M01_L42
M01_L40:
       mov       r10d,20
       cmp       r10,r11
       ja        near ptr M01_L01
M01_L41:
       vmovups   ymm0,[rcx+r10]
       vptest    ymm0,ymmword ptr [7FFF5870DBC0]
       jne       near ptr M01_L01
       vmovaps   ymm1,ymm0
       vpmovzxbw ymm1,xmm1
       vextracti128 xmm0,ymm0,1
       vpmovzxbw ymm0,xmm0
       vmovups   [rbx],ymm1
       vmovups   [rbx+20],ymm0
       add       r10,20
       add       rbx,40
M01_L42:
       cmp       r10,r11
       jbe       short M01_L41
       jmp       near ptr M01_L01
M01_L43:
       mov       r10d,10
       jmp       near ptr M01_L00
M01_L44:
       test      al,2
       je        short M01_L45
       movzx     ebx,word ptr [rcx+r10]
       test      ebx,80808080
       jne       near ptr M01_L03
       movzx     r11d,bl
       mov       [r8+r10*2],r11w
       mov       r11d,ebx
       shr       r11d,8
       mov       [r8+r10*2+2],r11w
       add       r10,2
M01_L45:
       test      al,1
       je        near ptr M01_L05
       movzx     ebx,byte ptr [rcx+r10]
       test      bl,80
       jne       near ptr M01_L05
       mov       [r8+r10*2],bx
       inc       r10
       jmp       near ptr M01_L05
M01_L46:
       mov       rdx,[rsp+38]
       mov       [rdx],rcx
       mov       r10,[rsp+40]
       mov       [r10],r8
       xor       eax,eax
       vzeroupper
       pop       rbx
       pop       rsi
       ret
M01_L47:
       cmp       r9d,4
       jl        near ptr M01_L26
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
       jbe       short M01_L48
       mov       r10d,r9d
M01_L48:
       shr       r10d,3
       xor       r11d,r11d
       jmp       short M01_L50
M01_L49:
       mov       eax,[rcx]
       mov       ebx,[rcx+4]
       mov       esi,eax
       or        esi,ebx
       test      esi,80808080
       jne       short M01_L51
       add       rcx,8
       vmovd     xmm0,eax
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       vmovd     xmm0,ebx
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8+8],xmm0
       add       r8,10
       inc       r11d
M01_L50:
       cmp       r11d,r10d
       jb        short M01_L49
       jmp       near ptr M01_L55
M01_L51:
       test      eax,80808080
       jne       short M01_L52
       vmovd     xmm0,eax
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       mov       eax,ebx
       add       rcx,4
       add       r8,8
       add       r9d,0FFFFFFFC
M01_L52:
       shl       r11d,3
       sub       r9d,r11d
       jmp       near ptr M01_L08
M01_L53:
       cmp       r9d,1
       jle       near ptr M01_L23
       mov       r10,rdx
       sub       r10,rcx
       cmp       r10,3
       jl        near ptr M01_L23
       mov       r10d,[rcx+3]
       lea       r11d,[r10-8080E0]
       test      r11d,0C0C0F0
       jne       near ptr M01_L23
       test      r10d,200F
       je        near ptr M01_L23
       lea       r11d,[r10-200D]
       test      r11d,200F
       je        near ptr M01_L23
       mov       r11d,eax
       and       r11d,3F0000
       shr       r11d,10
       mov       ebx,eax
       and       ebx,3F00
       shr       ebx,2
       or        r11d,ebx
       mov       ebx,eax
       and       ebx,0F
       shl       ebx,0C
       or        r11d,ebx
       mov       [r8],r11w
       mov       r11d,r10d
       and       r11d,3F0000
       shr       r11d,10
       mov       ebx,r10d
       and       ebx,3F00
       shr       ebx,2
       or        r11d,ebx
       and       r10d,0F
       shl       r10d,0C
       or        r10d,r11d
       mov       [r8+2],r10w
       add       rcx,6
       add       r8,4
       add       r9d,0FFFFFFFE
       jmp       near ptr M01_L24
M01_L54:
       mov       eax,[rcx]
       lea       r10d,[rax-8080E0]
       test      r10d,0C0C0F0
       je        near ptr M01_L22
       jmp       near ptr M01_L07
M01_L55:
       lea       eax,[r11*8]
       sub       r9d,eax
       jmp       near ptr M01_L34
M01_L56:
       lea       r10d,[rax+7F7F7F10]
       test      r10d,0C0C0C0F8
       jne       near ptr M01_L61
       movzx     r10d,ax
       ror       r10d,8
       add       r10d,0FFFFF70
       cmp       r10d,3FFFFFF
       ja        near ptr M01_L61
       cmp       r9d,2
       jl        near ptr M01_L18
       movzx     r10d,al
       shl       r10d,8
       mov       r11d,eax
       and       r11d,3F00
       shr       r11d,6
       or        r10d,r11d
       mov       r11d,eax
       and       r11d,300000
       shr       r11d,14
       or        r10d,r11d
       mov       r11d,eax
       and       r11d,3F000000
       shr       r11d,8
       or        r10d,r11d
       and       eax,0F0000
       shl       eax,6
       or        eax,r10d
       add       eax,0DBFFE7C0
       mov       [r8],eax
       add       rcx,4
       add       r8,4
       add       r9d,0FFFFFFFE
       jmp       near ptr M01_L34
M01_L57:
       add       eax,0FFFFFF3E
       cmp       al,1D
       ja        short M01_L58
       cmp       edx,2
       jl        near ptr M01_L62
       movzx     r10d,byte ptr [rcx+1]
       lea       r11d,[r10-80]
       movzx     r11d,r11b
       cmp       r11d,3F
       jg        near ptr M01_L61
       test      r9d,r9d
       je        near ptr M01_L18
       shl       eax,6
       add       eax,r10d
       mov       [r8],ax
       add       rcx,2
       add       r8,2
       add       edx,0FFFFFFFE
       jmp       near ptr M01_L28
M01_L58:
       cmp       al,2D
       ja        near ptr M01_L60
       cmp       edx,3
       jl        short M01_L59
       movzx     r10d,byte ptr [rcx+1]
       movzx     r11d,byte ptr [rcx+2]
       lea       ebx,[r10-80]
       movzx     ebx,bl
       cmp       ebx,3F
       jg        near ptr M01_L61
       lea       ebx,[r11-80]
       movzx     ebx,bl
       cmp       ebx,3F
       jg        near ptr M01_L61
       shl       eax,0C
       shl       r10d,6
       add       eax,r10d
       cmp       eax,20800
       jb        near ptr M01_L61
       add       eax,0FFFD2800
       cmp       eax,800
       jb        near ptr M01_L61
       test      r9d,r9d
       je        near ptr M01_L18
       add       r11d,eax
       add       r11d,0D780
       mov       [r8],r11w
       add       rcx,3
       add       r8,2
       add       edx,0FFFFFFFD
       jmp       near ptr M01_L28
M01_L59:
       cmp       edx,2
       jl        near ptr M01_L62
       movzx     edx,byte ptr [rcx+1]
       lea       r10d,[rdx-80]
       movzx     r10d,r10b
       cmp       r10d,3F
       jg        short M01_L61
       shl       eax,6
       add       eax,edx
       cmp       eax,820
       jb        short M01_L61
       add       eax,0FFFFF4A0
       cmp       eax,1F
       ja        short M01_L62
       jmp       short M01_L61
M01_L60:
       cmp       al,32
       ja        short M01_L61
       cmp       edx,2
       jl        short M01_L62
       movzx     r10d,byte ptr [rcx+1]
       lea       r9d,[r10-80]
       movzx     r9d,r9b
       cmp       r9d,3F
       jg        short M01_L61
       shl       eax,6
       lea       eax,[rax+r10-0C10]
       cmp       eax,0FF
       ja        short M01_L61
       cmp       edx,3
       jl        short M01_L62
       movzx     eax,byte ptr [rcx+2]
       add       eax,0FFFFFF80
       movzx     eax,al
       cmp       eax,3F
       jg        short M01_L61
       cmp       edx,4
       jl        short M01_L62
       movzx     eax,byte ptr [rcx+3]
       add       eax,0FFFFFF80
       movzx     eax,al
       cmp       eax,3F
       jle       near ptr M01_L18
M01_L61:
       mov       eax,3
       jmp       near ptr M01_L31
M01_L62:
       mov       eax,2
       jmp       near ptr M01_L31
; Total bytes of code 2555
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.BooleanAndFormattingBenchmarks.Format_CharSpanTryWrite_CString_And_Bool8()
;         _ = MemoryExtensions.TryWrite(_charDest.AsSpan(), $"[{_roCString}:{_b8True}]", out int written);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         return written;
;         ^^^^^^^^^^^^^^^
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,80
       lea       rbp,[rsp+0B0]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu32 [rbp-70],zmm4
       mov       rbx,rcx
       mov       rcx,[rbx+38]
       test      rcx,rcx
       je        near ptr M00_L08
       lea       rax,[rcx+10]
       mov       ecx,[rcx+8]
M00_L00:
       cmp       ecx,3
       setge     dl
       movzx     edx,dl
       xor       r8d,r8d
       mov       [rbp-50],r8
       mov       [rbp-48],r8d
       mov       [rbp-44],dl
       mov       byte ptr [rbp-43],0
       mov       [rbp-40],rax
       mov       [rbp-38],ecx
       test      edx,edx
       je        near ptr M00_L07
       mov       ecx,[rbp-48]
       mov       eax,[rbp-38]
       cmp       ecx,eax
       ja        near ptr M00_L19
       mov       rdx,[rbp-40]
       mov       r8d,ecx
       lea       rdx,[rdx+r8*2]
       sub       eax,ecx
       je        near ptr M00_L09
       mov       word ptr [rdx],5B
       mov       ecx,[rbp-48]
       inc       ecx
       mov       [rbp-48],ecx
       mov       rsi,[rbx+68]
       cmp       byte ptr [rbp-43],0
       jne       near ptr M00_L10
       mov       ecx,[rbp-48]
       mov       edi,[rbp-38]
       cmp       ecx,edi
       ja        near ptr M00_L19
       mov       rax,[rbp-40]
       mov       edx,ecx
       lea       r14,[rax+rdx*2]
       sub       edi,ecx
       test      rsi,rsi
       je        near ptr M00_L11
       mov       rcx,rsi
       call      qword ptr [7FFF5886D140]; System.SpanHelpers.IndexOfNullByte(Byte*)
       mov       r15d,eax
       test      r15d,r15d
       jl        near ptr M00_L19
M00_L01:
       mov       rcx,1A207C00108
       mov       r13,[rcx]
       mov       [rbp-58],rsi
       mov       [rbp-60],r14
       lea       rcx,[rbp-68]
       mov       [rsp+20],rcx
       lea       rcx,[rbp-70]
       mov       [rsp+28],rcx
       mov       rcx,rsi
       mov       edx,r15d
       mov       r8,r14
       mov       r9d,edi
       call      qword ptr [7FFF58864E70]; System.Text.Unicode.Utf8Utility.TranscodeToUtf16(Byte*, Int32, Char*, Int32, Byte* ByRef, Char* ByRef)
       mov       ecx,[rbp-68]
       sub       ecx,esi
       mov       rax,[rbp-70]
       sub       rax,r14
       mov       r10,rax
       shr       r10,3F
       add       rax,r10
       sar       rax,1
       cmp       ecx,r15d
       jne       near ptr M00_L12
M00_L02:
       test      eax,eax
       jl        near ptr M00_L13
       mov       ecx,1
M00_L03:
       xor       edx,edx
       mov       [rbp-58],rdx
       mov       [rbp-60],rdx
       test      ecx,ecx
       je        near ptr M00_L14
       add       eax,[rbp-48]
       mov       [rbp-48],eax
M00_L04:
       mov       ecx,[rbp-48]
       mov       edx,[rbp-38]
       cmp       ecx,edx
       ja        near ptr M00_L19
       mov       r8,[rbp-40]
       mov       eax,ecx
       lea       r8,[r8+rax*2]
       sub       edx,ecx
       je        near ptr M00_L15
       mov       word ptr [r8],3A
       mov       ecx,[rbp-48]
       inc       ecx
       mov       [rbp-48],ecx
       movzx     edx,byte ptr [rbx+50]
       cmp       byte ptr [rbp-43],0
       jne       near ptr M00_L16
       mov       ecx,[rbp-48]
       mov       r8d,[rbp-38]
       cmp       ecx,r8d
       ja        near ptr M00_L19
       mov       rax,[rbp-40]
       mov       r10d,ecx
       lea       rax,[rax+r10*2]
       sub       r8d,ecx
       test      edx,edx
       je        near ptr M00_L18
       cmp       r8d,4
       jb        near ptr M00_L17
       mov       r8,65007500720054
       mov       [rax],r8
       mov       ecx,4
M00_L05:
       add       ecx,[rbp-48]
       mov       [rbp-48],ecx
M00_L06:
       mov       eax,[rbp-48]
       mov       ecx,[rbp-38]
       cmp       eax,ecx
       ja        near ptr M00_L19
       mov       rdx,[rbp-40]
       mov       r8d,eax
       lea       rdx,[rdx+r8*2]
       sub       ecx,eax
       je        near ptr M00_L20
       mov       word ptr [rdx],5D
       mov       eax,[rbp-48]
       inc       eax
       mov       [rbp-48],eax
M00_L07:
       xor       eax,eax
       cmp       byte ptr [rbp-44],0
       cmovne    eax,[rbp-48]
       add       rsp,80
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L08:
       xor       eax,eax
       xor       ecx,ecx
       jmp       near ptr M00_L00
M00_L09:
       mov       byte ptr [rbp-44],0
       jmp       short M00_L07
M00_L10:
       lea       rcx,[rbp-50]
       mov       rdx,rsi
       xor       r8d,r8d
       call      qword ptr [7FFF58A943C0]
       test      eax,eax
       je        short M00_L07
       jmp       near ptr M00_L04
M00_L11:
       xor       esi,esi
       xor       r15d,r15d
       jmp       near ptr M00_L01
M00_L12:
       mov       [rsp+20],edi
       mov       [rsp+28],ecx
       mov       [rsp+30],eax
       xor       ecx,ecx
       mov       [rsp+38],ecx
       mov       rcx,r13
       mov       rdx,rsi
       mov       r8d,r15d
       mov       r9,r14
       call      qword ptr [7FFF58A96748]
       jmp       near ptr M00_L02
M00_L13:
       xor       eax,eax
       xor       ecx,ecx
       jmp       near ptr M00_L03
M00_L14:
       mov       byte ptr [rbp-44],0
       jmp       near ptr M00_L07
M00_L15:
       mov       byte ptr [rbp-44],0
       jmp       near ptr M00_L07
M00_L16:
       lea       rcx,[rbp-50]
       xor       r8d,r8d
       call      qword ptr [7FFF58A94540]
       test      eax,eax
       je        near ptr M00_L07
       jmp       near ptr M00_L06
M00_L17:
       mov       byte ptr [rbp-44],0
       jmp       near ptr M00_L07
M00_L18:
       cmp       r8d,5
       jb        short M00_L17
       mov       rcx,73006C00610046
       mov       [rax],rcx
       mov       word ptr [rax+8],65
       mov       ecx,5
       jmp       near ptr M00_L05
M00_L19:
       call      qword ptr [7FFF58867D50]
       int       3
M00_L20:
       mov       byte ptr [rbp-44],0
       jmp       near ptr M00_L07
; Total bytes of code 758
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
       call      qword ptr [7FFF58A966B8]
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
; System.Text.Unicode.Utf8Utility.TranscodeToUtf16(Byte*, Int32, Char*, Int32, Byte* ByRef, Char* ByRef)
       push      rsi
       push      rbx
       cmp       edx,r9d
       mov       eax,r9d
       cmovle    eax,edx
       xor       r10d,r10d
       cmp       rax,10
       jb        short M02_L01
       cmp       rax,40
       jae       near ptr M02_L36
       cmp       rax,20
       jae       near ptr M02_L40
       lea       r11,[rax-10]
       vmovups   xmm0,[rcx]
       vptest    xmm0,xmmword ptr [7FFF5870E840]
       jne       short M02_L01
       vpmovzxbw xmm1,xmm0
       vpsrldq   xmm0,xmm0,8
       vpmovzxbw xmm0,xmm0
       vmovups   [r8],xmm1
       vmovups   [r8+10],xmm0
       lea       rbx,[r8+20]
       test      bl,1
       jne       near ptr M02_L44
       and       rbx,0FFFFFFFFFFFFFFF0
       mov       r10,rbx
       sub       r10,r8
       shr       r10,1
M02_L00:
       cmp       r10,r11
       jbe       near ptr M02_L15
M02_L01:
       sub       rax,r10
       cmp       rax,4
       jb        near ptr M02_L16
       lea       r11,[r10+rax-4]
       mov       ebx,[rcx+r10]
       test      ebx,80808080
       jne       short M02_L03
M02_L02:
       lea       rsi,[r8+r10*2]
       vmovd     xmm0,ebx
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [rsi],xmm0
       add       r10,4
       cmp       r10,r11
       ja        near ptr M02_L16
       mov       ebx,[rcx+r10]
       test      ebx,80808080
       je        short M02_L02
M02_L03:
       movzx     eax,bl
       test      al,80
       jne       short M02_L05
M02_L04:
       movzx     eax,bl
       mov       [r8+r10*2],ax
       inc       r10
       shr       ebx,8
       movzx     eax,bl
       test      al,80
       je        short M02_L04
M02_L05:
       add       rcx,r10
       lea       r8,[r8+r10*2]
       cmp       r10d,edx
       je        near ptr M02_L47
       sub       edx,r10d
       sub       r9d,r10d
       cmp       edx,4
       jl        near ptr M02_L30
       mov       edx,edx
       lea       rdx,[rcx+rdx-4]
M02_L06:
       mov       eax,[rcx]
M02_L07:
       test      eax,80808080
       je        near ptr M02_L48
M02_L08:
       test      al,80
       jne       short M02_L12
       cmp       r9d,3
       jl        near ptr M02_L18
       mov       r10d,1
       movzx     r11d,al
       mov       [r8],r11w
       test      eax,8000
       je        near ptr M02_L17
M02_L09:
       add       rcx,r10
       lea       r8,[r8+r10*2]
       sub       r9d,r10d
M02_L10:
       cmp       rcx,rdx
       ja        near ptr M02_L27
M02_L11:
       mov       eax,[rcx]
M02_L12:
       lea       r10d,[rax-80C0]
       test      r10d,0C0E0
       jne       near ptr M02_L22
       cmp       al,0C2
       jb        near ptr M02_L62
       mov       r10d,eax
       and       r10d,0C0FF0000
       add       r10d,7F3E0000
       cmp       r10d,1D0000
       ja        short M02_L14
M02_L13:
       cmp       r9d,2
       jl        near ptr M02_L27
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
       ja        near ptr M02_L27
       mov       eax,[rcx]
       mov       r10d,eax
       and       r10d,0C0FF
       add       r10d,0FFFF7F3E
       cmp       r10d,1D
       ja        near ptr M02_L07
       mov       r10d,eax
       and       r10d,0C0FF0000
       add       r10d,7F3E0000
       cmp       r10d,1D0000
       jbe       short M02_L13
M02_L14:
       mov       r10d,eax
       shr       r10d,8
       movzx     r10d,r10b
       movzx     r11d,al
       shl       r11d,6
       lea       r10d,[r10+r11-3080]
       test      eax,800000
       jne       near ptr M02_L21
       test      eax,eax
       jge       near ptr M02_L34
       cmp       r9d,2
       jl        near ptr M02_L27
       mov       [r8],r10w
       shr       eax,10
       movzx     r10d,al
       mov       [r8+2],r10w
       add       rcx,3
       add       r8,4
       add       r9d,0FFFFFFFE
       cmp       rdx,rcx
       jb        near ptr M02_L27
       jmp       near ptr M02_L11
M02_L15:
       vmovups   xmm0,[rcx+r10]
       vptest    xmm0,xmmword ptr [7FFF5870E840]
       jne       near ptr M02_L01
       vpmovzxbw xmm1,xmm0
       vpsrldq   xmm0,xmm0,8
       vpmovzxbw xmm0,xmm0
       vmovups   [rbx],xmm1
       vmovups   [rbx+10],xmm0
       add       r10,10
       add       rbx,20
       cmp       r10,r11
       jbe       short M02_L15
       jmp       near ptr M02_L01
M02_L16:
       test      al,2
       je        near ptr M02_L46
       movzx     ebx,word ptr [rcx+r10]
       test      ebx,80808080
       jne       near ptr M02_L03
       jmp       near ptr M02_L45
M02_L17:
       mov       r10d,2
       mov       r11d,eax
       shr       r11d,8
       movzx     ebx,r11b
       mov       [r8+2],bx
       test      eax,800000
       jne       near ptr M02_L09
       mov       r10d,3
       shr       r11d,8
       movzx     eax,r11b
       mov       [r8+4],ax
       jmp       near ptr M02_L09
M02_L18:
       test      r9d,r9d
       je        short M02_L19
       inc       rcx
       mov       r10,r8
       lea       r8,[r10+2]
       movzx     r11d,al
       mov       [r10],r11w
       dec       r9d
       test      eax,8000
       jne       near ptr M02_L10
       test      r9d,r9d
       je        short M02_L19
       inc       rcx
       mov       r9d,eax
       shr       r9d,8
       mov       r10,r8
       lea       r8,[r10+2]
       movzx     r9d,r9b
       mov       [r10],r9w
       test      eax,800000
       jne       short M02_L20
M02_L19:
       mov       eax,1
       jmp       near ptr M02_L32
M02_L20:
       xor       r9d,r9d
       jmp       near ptr M02_L10
M02_L21:
       test      r9d,r9d
       je        near ptr M02_L27
       mov       [r8],r10w
       add       rcx,2
       add       r8,2
       dec       r9d
       cmp       rdx,rcx
       jb        near ptr M02_L27
       mov       eax,[rcx]
M02_L22:
       lea       r10d,[rax-8080E0]
       test      r10d,0C0C0F0
       jne       near ptr M02_L57
M02_L23:
       test      eax,200F
       je        near ptr M02_L62
       lea       r10d,[rax-200D]
       test      r10d,200F
       je        near ptr M02_L62
       test      r9d,r9d
       je        short M02_L19
       lea       r10d,[rax+20000000]
       test      r10d,0F0000000
       je        near ptr M02_L54
M02_L24:
       mov       r10d,eax
       and       r10d,3F0000
       shr       r10d,10
       mov       r11d,eax
       and       r11d,3F00
       shr       r11d,2
       or        r10d,r11d
       mov       r11d,eax
       and       r11d,0F
       shl       r11d,0C
       or        r10d,r11d
       mov       [r8],r10w
       add       rcx,3
       add       r8,2
       dec       r9d
M02_L25:
       test      eax,eax
       jge       short M02_L33
M02_L26:
       cmp       rcx,rdx
       jbe       near ptr M02_L55
M02_L27:
       sub       edx,ecx
       add       edx,4
       test      edx,edx
       jle       short M02_L31
M02_L28:
       movzx     eax,byte ptr [rcx]
       cmp       eax,7F
       ja        near ptr M02_L58
       test      r9d,r9d
       je        near ptr M02_L19
       mov       [r8],ax
       inc       rcx
       add       r8,2
       dec       edx
M02_L29:
       dec       r9d
M02_L30:
       test      edx,edx
       jg        short M02_L28
M02_L31:
       xor       eax,eax
M02_L32:
       mov       rdx,[rsp+38]
       mov       [rdx],rcx
       mov       r10,[rsp+40]
       mov       [r10],r8
       vzeroupper
       pop       rbx
       pop       rsi
       ret
M02_L33:
       test      r9d,r9d
       je        near ptr M02_L19
       shr       eax,18
       mov       [r8],ax
       inc       rcx
       add       r8,2
       dec       r9d
       jmp       short M02_L26
M02_L34:
       cmp       r9d,3
       jl        short M02_L27
       mov       [r8],r10w
       shr       eax,10
       movzx     r10d,al
       mov       [r8+2],r10w
       shr       eax,8
       mov       [r8+4],ax
       add       rcx,4
       add       r8,6
       add       r9d,0FFFFFFFD
M02_L35:
       cmp       rcx,rdx
       jbe       near ptr M02_L06
       jmp       near ptr M02_L27
M02_L36:
       lea       r11,[rax-40]
       vmovups   zmm0,[rcx]
       vptestmd  k1,zmm0,dword bcst [7FFF5870E840]
       kortestw  k1,k1
       jne       near ptr M02_L01
       vmovaps   zmm1,zmm0
       vpmovzxbw zmm1,ymm1
       vextracti32x8 ymm0,zmm0,1
       vpmovzxbw zmm0,ymm0
       vmovups   [r8],zmm1
       vmovups   [r8+40],zmm0
       lea       rbx,[r8+80]
       test      bl,1
       jne       short M02_L37
       and       rbx,0FFFFFFFFFFFFFFC0
       mov       r10,rbx
       sub       r10,r8
       shr       r10,1
       jmp       short M02_L39
M02_L37:
       mov       r10d,40
       cmp       r10,r11
       ja        near ptr M02_L01
M02_L38:
       vmovups   zmm0,[rcx+r10]
       vptestmd  k1,zmm0,dword bcst [7FFF5870E840]
       kortestw  k1,k1
       jne       near ptr M02_L01
       vmovaps   zmm1,zmm0
       vpmovzxbw zmm1,ymm1
       vextracti32x8 ymm0,zmm0,1
       vpmovzxbw zmm0,ymm0
       vmovups   [rbx],zmm1
       vmovups   [rbx+40],zmm0
       add       r10,40
       add       rbx,80
M02_L39:
       cmp       r10,r11
       jbe       short M02_L38
       jmp       near ptr M02_L01
M02_L40:
       lea       r11,[rax-20]
       vmovups   ymm0,[rcx]
       vptest    ymm0,ymmword ptr [7FFF5870E860]
       jne       near ptr M02_L01
       vmovaps   ymm1,ymm0
       vpmovzxbw ymm1,xmm1
       vextracti128 xmm0,ymm0,1
       vpmovzxbw ymm0,xmm0
       vmovups   [r8],ymm1
       vmovups   [r8+20],ymm0
       lea       rbx,[r8+40]
       test      bl,1
       jne       short M02_L41
       and       rbx,0FFFFFFFFFFFFFFE0
       mov       r10,rbx
       sub       r10,r8
       shr       r10,1
       jmp       short M02_L43
M02_L41:
       mov       r10d,20
       cmp       r10,r11
       ja        near ptr M02_L01
M02_L42:
       vmovups   ymm0,[rcx+r10]
       vptest    ymm0,ymmword ptr [7FFF5870E860]
       jne       near ptr M02_L01
       vmovaps   ymm1,ymm0
       vpmovzxbw ymm1,xmm1
       vextracti128 xmm0,ymm0,1
       vpmovzxbw ymm0,xmm0
       vmovups   [rbx],ymm1
       vmovups   [rbx+20],ymm0
       add       r10,20
       add       rbx,40
M02_L43:
       cmp       r10,r11
       jbe       short M02_L42
       jmp       near ptr M02_L01
M02_L44:
       mov       r10d,10
       jmp       near ptr M02_L00
M02_L45:
       movzx     r11d,bl
       mov       [r8+r10*2],r11w
       mov       r11d,ebx
       shr       r11d,8
       mov       [r8+r10*2+2],r11w
       add       r10,2
M02_L46:
       test      al,1
       je        near ptr M02_L05
       movzx     ebx,byte ptr [rcx+r10]
       test      bl,80
       jne       near ptr M02_L05
       mov       [r8+r10*2],bx
       inc       r10
       jmp       near ptr M02_L05
M02_L47:
       mov       rdx,[rsp+38]
       mov       [rdx],rcx
       mov       r10,[rsp+40]
       mov       [r10],r8
       xor       eax,eax
       vzeroupper
       pop       rbx
       pop       rsi
       ret
M02_L48:
       cmp       r9d,4
       jl        near ptr M02_L27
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
       jbe       short M02_L49
       mov       r10d,r9d
M02_L49:
       shr       r10d,3
       xor       r11d,r11d
       jmp       short M02_L51
M02_L50:
       mov       eax,[rcx]
       mov       ebx,[rcx+4]
       mov       esi,eax
       or        esi,ebx
       test      esi,80808080
       jne       short M02_L52
       add       rcx,8
       vmovd     xmm0,eax
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       vmovd     xmm0,ebx
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8+8],xmm0
       add       r8,10
       inc       r11d
M02_L51:
       cmp       r11d,r10d
       jb        short M02_L50
       jmp       near ptr M02_L56
M02_L52:
       test      eax,80808080
       jne       short M02_L53
       vmovd     xmm0,eax
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       mov       eax,ebx
       add       rcx,4
       add       r8,8
       add       r9d,0FFFFFFFC
M02_L53:
       shl       r11d,3
       sub       r9d,r11d
       jmp       near ptr M02_L08
M02_L54:
       cmp       r9d,1
       jle       near ptr M02_L24
       mov       r10,rdx
       sub       r10,rcx
       cmp       r10,3
       jl        near ptr M02_L24
       mov       r10d,[rcx+3]
       lea       r11d,[r10-8080E0]
       test      r11d,0C0C0F0
       jne       near ptr M02_L24
       test      r10d,200F
       je        near ptr M02_L24
       lea       r11d,[r10-200D]
       test      r11d,200F
       je        near ptr M02_L24
       mov       r11d,eax
       and       r11d,3F0000
       shr       r11d,10
       mov       ebx,eax
       and       ebx,3F00
       shr       ebx,2
       or        r11d,ebx
       mov       ebx,eax
       and       ebx,0F
       shl       ebx,0C
       or        r11d,ebx
       mov       [r8],r11w
       mov       r11d,r10d
       and       r11d,3F0000
       shr       r11d,10
       mov       ebx,r10d
       and       ebx,3F00
       shr       ebx,2
       or        r11d,ebx
       and       r10d,0F
       shl       r10d,0C
       or        r10d,r11d
       mov       [r8+2],r10w
       add       rcx,6
       add       r8,4
       add       r9d,0FFFFFFFE
       jmp       near ptr M02_L25
M02_L55:
       mov       eax,[rcx]
       lea       r10d,[rax-8080E0]
       test      r10d,0C0C0F0
       je        near ptr M02_L23
       jmp       near ptr M02_L07
M02_L56:
       lea       eax,[r11*8]
       sub       r9d,eax
       jmp       near ptr M02_L35
M02_L57:
       lea       r10d,[rax+7F7F7F10]
       test      r10d,0C0C0C0F8
       jne       near ptr M02_L62
       movzx     r10d,ax
       ror       r10d,8
       add       r10d,0FFFFF70
       cmp       r10d,3FFFFFF
       ja        near ptr M02_L62
       cmp       r9d,2
       jl        near ptr M02_L19
       movzx     r10d,al
       shl       r10d,8
       mov       r11d,eax
       and       r11d,3F00
       shr       r11d,6
       or        r10d,r11d
       mov       r11d,eax
       and       r11d,300000
       shr       r11d,14
       or        r10d,r11d
       mov       r11d,eax
       and       r11d,3F000000
       shr       r11d,8
       or        r10d,r11d
       and       eax,0F0000
       shl       eax,6
       or        eax,r10d
       add       eax,0DBFFE7C0
       mov       [r8],eax
       add       rcx,4
       add       r8,4
       add       r9d,0FFFFFFFE
       jmp       near ptr M02_L35
M02_L58:
       add       eax,0FFFFFF3E
       cmp       al,1D
       ja        short M02_L59
       cmp       edx,2
       jl        near ptr M02_L63
       movzx     r10d,byte ptr [rcx+1]
       lea       r11d,[r10-80]
       movzx     r11d,r11b
       cmp       r11d,3F
       jg        near ptr M02_L62
       test      r9d,r9d
       je        near ptr M02_L19
       shl       eax,6
       add       eax,r10d
       mov       [r8],ax
       add       rcx,2
       add       r8,2
       add       edx,0FFFFFFFE
       jmp       near ptr M02_L29
M02_L59:
       cmp       al,2D
       ja        near ptr M02_L61
       cmp       edx,3
       jl        short M02_L60
       movzx     r10d,byte ptr [rcx+1]
       movzx     r11d,byte ptr [rcx+2]
       lea       ebx,[r10-80]
       movzx     ebx,bl
       cmp       ebx,3F
       jg        near ptr M02_L62
       lea       ebx,[r11-80]
       movzx     ebx,bl
       cmp       ebx,3F
       jg        near ptr M02_L62
       shl       eax,0C
       shl       r10d,6
       add       eax,r10d
       cmp       eax,20800
       jb        near ptr M02_L62
       add       eax,0FFFD2800
       cmp       eax,800
       jb        near ptr M02_L62
       test      r9d,r9d
       je        near ptr M02_L19
       add       r11d,eax
       add       r11d,0D780
       mov       [r8],r11w
       add       rcx,3
       add       r8,2
       add       edx,0FFFFFFFD
       jmp       near ptr M02_L29
M02_L60:
       cmp       edx,2
       jl        near ptr M02_L63
       movzx     edx,byte ptr [rcx+1]
       lea       r10d,[rdx-80]
       movzx     r10d,r10b
       cmp       r10d,3F
       jg        short M02_L62
       shl       eax,6
       add       eax,edx
       cmp       eax,820
       jb        short M02_L62
       add       eax,0FFFFF4A0
       cmp       eax,1F
       ja        short M02_L63
       jmp       short M02_L62
M02_L61:
       cmp       al,32
       ja        short M02_L62
       cmp       edx,2
       jl        short M02_L63
       movzx     r10d,byte ptr [rcx+1]
       lea       r9d,[r10-80]
       movzx     r9d,r9b
       cmp       r9d,3F
       jg        short M02_L62
       shl       eax,6
       lea       eax,[rax+r10-0C10]
       cmp       eax,0FF
       ja        short M02_L62
       cmp       edx,3
       jl        short M02_L63
       movzx     eax,byte ptr [rcx+2]
       add       eax,0FFFFFF80
       movzx     eax,al
       cmp       eax,3F
       jg        short M02_L62
       cmp       edx,4
       jl        short M02_L63
       movzx     eax,byte ptr [rcx+3]
       add       eax,0FFFFFF80
       movzx     eax,al
       cmp       eax,3F
       jle       near ptr M02_L19
M02_L62:
       mov       eax,3
       jmp       near ptr M02_L32
M02_L63:
       mov       eax,2
       jmp       near ptr M02_L32
; Total bytes of code 2564
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.BooleanAndFormattingBenchmarks.Format_ReadOnlyUtf8StringView_TryFormatChars()
;         var view = ReadOnlyUtf8StringView.FromUtf8Span(_utf8RawBytes);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         _ = view.TryFormat(_charDest.AsSpan(), out int written);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         return written;
;         ^^^^^^^^^^^^^^^
       push      rbp
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,68
       lea       rbp,[rsp+90]
       xor       eax,eax
       mov       [rbp-48],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-40],xmm4
       mov       [rbp-30],rax
       mov       rdx,[rcx+28]
       test      rdx,rdx
       je        near ptr M00_L03
       lea       rbx,[rdx+10]
       mov       esi,[rdx+8]
M00_L00:
       mov       rcx,[rcx+38]
       test      rcx,rcx
       je        near ptr M00_L04
       lea       rdi,[rcx+10]
       mov       r14d,[rcx+8]
M00_L01:
       mov       rcx,19B50000108
       mov       r15,[rcx]
       mov       [rbp-30],rbx
       mov       [rbp-38],rdi
       lea       rcx,[rbp-40]
       mov       [rsp+20],rcx
       lea       rcx,[rbp-48]
       mov       [rsp+28],rcx
       mov       rcx,rbx
       mov       edx,esi
       mov       r8,rdi
       mov       r9d,r14d
       call      qword ptr [7FFF58844E70]; System.Text.Unicode.Utf8Utility.TranscodeToUtf16(Byte*, Int32, Char*, Int32, Byte* ByRef, Char* ByRef)
       mov       ecx,[rbp-40]
       sub       ecx,ebx
       mov       rax,[rbp-48]
       sub       rax,rdi
       mov       r10,rax
       shr       r10,3F
       add       rax,r10
       sar       rax,1
       cmp       ecx,esi
       jne       short M00_L05
M00_L02:
       xor       ecx,ecx
       test      eax,eax
       cmovl     eax,ecx
       mov       [rbp-30],rcx
       mov       [rbp-38],rcx
       add       rsp,68
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L03:
       xor       ebx,ebx
       xor       esi,esi
       jmp       near ptr M00_L00
M00_L04:
       xor       edi,edi
       xor       r14d,r14d
       jmp       near ptr M00_L01
M00_L05:
       mov       [rsp+20],r14d
       mov       [rsp+28],ecx
       mov       [rsp+30],eax
       xor       ecx,ecx
       mov       [rsp+38],ecx
       mov       rcx,r15
       mov       rdx,rbx
       mov       r8d,esi
       mov       r9,rdi
       call      qword ptr [7FFF58A76A60]
       jmp       short M00_L02
; Total bytes of code 251
```
```assembly
; System.Text.Unicode.Utf8Utility.TranscodeToUtf16(Byte*, Int32, Char*, Int32, Byte* ByRef, Char* ByRef)
       push      rsi
       push      rbx
       cmp       edx,r9d
       mov       eax,r9d
       cmovle    eax,edx
       xor       r10d,r10d
       cmp       rax,10
       jb        short M01_L01
       cmp       rax,40
       jae       near ptr M01_L35
       cmp       rax,20
       jae       near ptr M01_L39
       lea       r11,[rax-10]
       vmovups   xmm0,[rcx]
       vptest    xmm0,xmmword ptr [7FFF586EBAC0]
       jne       short M01_L01
       vpmovzxbw xmm1,xmm0
       vpsrldq   xmm0,xmm0,8
       vpmovzxbw xmm0,xmm0
       vmovups   [r8],xmm1
       vmovups   [r8+10],xmm0
       lea       rbx,[r8+20]
       test      bl,1
       jne       near ptr M01_L43
       and       rbx,0FFFFFFFFFFFFFFF0
       mov       r10,rbx
       sub       r10,r8
       shr       r10,1
M01_L00:
       cmp       r10,r11
       jbe       near ptr M01_L30
M01_L01:
       sub       rax,r10
       cmp       rax,4
       jb        near ptr M01_L44
       lea       r11,[r10+rax-4]
       mov       ebx,[rcx+r10]
       test      ebx,80808080
       jne       short M01_L03
M01_L02:
       lea       rsi,[r8+r10*2]
       vmovd     xmm0,ebx
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [rsi],xmm0
       add       r10,4
       cmp       r10,r11
       ja        near ptr M01_L44
       mov       ebx,[rcx+r10]
       test      ebx,80808080
       je        short M01_L02
M01_L03:
       movzx     eax,bl
       test      al,80
       jne       short M01_L05
M01_L04:
       movzx     eax,bl
       mov       [r8+r10*2],ax
       inc       r10
       shr       ebx,8
       movzx     eax,bl
       test      al,80
       je        short M01_L04
M01_L05:
       add       rcx,r10
       lea       r8,[r8+r10*2]
       cmp       r10d,edx
       je        near ptr M01_L46
       sub       edx,r10d
       sub       r9d,r10d
       cmp       edx,4
       jl        near ptr M01_L27
       mov       edx,edx
       lea       rdx,[rcx+rdx-4]
M01_L06:
       mov       eax,[rcx]
M01_L07:
       test      eax,80808080
       je        near ptr M01_L47
M01_L08:
       test      al,80
       jne       short M01_L12
       cmp       r9d,3
       jl        near ptr M01_L15
       mov       r10d,1
       movzx     r11d,al
       mov       [r8],r11w
       test      eax,8000
       je        near ptr M01_L31
M01_L09:
       add       rcx,r10
       lea       r8,[r8+r10*2]
       sub       r9d,r10d
M01_L10:
       cmp       rcx,rdx
       ja        near ptr M01_L24
M01_L11:
       mov       eax,[rcx]
M01_L12:
       lea       r10d,[rax-80C0]
       test      r10d,0C0E0
       jne       near ptr M01_L19
       cmp       al,0C2
       jb        near ptr M01_L61
       mov       r10d,eax
       and       r10d,0C0FF0000
       add       r10d,7F3E0000
       cmp       r10d,1D0000
       ja        short M01_L14
M01_L13:
       cmp       r9d,2
       jl        near ptr M01_L24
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
       ja        near ptr M01_L24
       mov       eax,[rcx]
       mov       r10d,eax
       and       r10d,0C0FF
       add       r10d,0FFFF7F3E
       cmp       r10d,1D
       ja        near ptr M01_L07
       mov       r10d,eax
       and       r10d,0C0FF0000
       add       r10d,7F3E0000
       cmp       r10d,1D0000
       jbe       short M01_L13
M01_L14:
       mov       r10d,eax
       shr       r10d,8
       movzx     r10d,r10b
       movzx     r11d,al
       shl       r11d,6
       lea       r10d,[r10+r11-3080]
       test      eax,800000
       jne       near ptr M01_L18
       test      eax,eax
       jge       near ptr M01_L33
       cmp       r9d,2
       jl        near ptr M01_L24
       mov       [r8],r10w
       shr       eax,10
       movzx     r10d,al
       mov       [r8+2],r10w
       add       rcx,3
       add       r8,4
       add       r9d,0FFFFFFFE
       cmp       rdx,rcx
       jb        near ptr M01_L24
       jmp       near ptr M01_L11
M01_L15:
       test      r9d,r9d
       je        short M01_L16
       inc       rcx
       mov       r10,r8
       lea       r8,[r10+2]
       movzx     r11d,al
       mov       [r10],r11w
       dec       r9d
       test      eax,8000
       jne       near ptr M01_L10
       test      r9d,r9d
       je        short M01_L16
       inc       rcx
       mov       r9d,eax
       shr       r9d,8
       mov       r10,r8
       lea       r8,[r10+2]
       movzx     r9d,r9b
       mov       [r10],r9w
       test      eax,800000
       jne       short M01_L17
M01_L16:
       mov       eax,1
       jmp       near ptr M01_L29
M01_L17:
       xor       r9d,r9d
       jmp       near ptr M01_L10
M01_L18:
       test      r9d,r9d
       je        near ptr M01_L24
       mov       [r8],r10w
       add       rcx,2
       add       r8,2
       dec       r9d
       cmp       rdx,rcx
       jb        near ptr M01_L24
       mov       eax,[rcx]
M01_L19:
       lea       r10d,[rax-8080E0]
       test      r10d,0C0C0F0
       jne       near ptr M01_L56
M01_L20:
       test      eax,200F
       je        near ptr M01_L61
       lea       r10d,[rax-200D]
       test      r10d,200F
       je        near ptr M01_L61
       test      r9d,r9d
       je        short M01_L16
       lea       r10d,[rax+20000000]
       test      r10d,0F0000000
       je        near ptr M01_L53
M01_L21:
       mov       r10d,eax
       and       r10d,3F0000
       shr       r10d,10
       mov       r11d,eax
       and       r11d,3F00
       shr       r11d,2
       or        r10d,r11d
       mov       r11d,eax
       and       r11d,0F
       shl       r11d,0C
       or        r10d,r11d
       mov       [r8],r10w
       add       rcx,3
       add       r8,2
       dec       r9d
M01_L22:
       test      eax,eax
       jge       near ptr M01_L32
M01_L23:
       cmp       rcx,rdx
       jbe       near ptr M01_L54
M01_L24:
       sub       edx,ecx
       add       edx,4
       test      edx,edx
       jle       short M01_L28
M01_L25:
       movzx     eax,byte ptr [rcx]
       cmp       eax,7F
       ja        near ptr M01_L57
       test      r9d,r9d
       je        near ptr M01_L16
       mov       [r8],ax
       inc       rcx
       add       r8,2
       dec       edx
M01_L26:
       dec       r9d
M01_L27:
       test      edx,edx
       jg        short M01_L25
M01_L28:
       xor       eax,eax
M01_L29:
       mov       rdx,[rsp+38]
       mov       [rdx],rcx
       mov       r10,[rsp+40]
       mov       [r10],r8
       vzeroupper
       pop       rbx
       pop       rsi
       ret
M01_L30:
       vmovups   xmm0,[rcx+r10]
       vptest    xmm0,xmmword ptr [7FFF586EBAC0]
       jne       near ptr M01_L01
       vpmovzxbw xmm1,xmm0
       vpsrldq   xmm0,xmm0,8
       vpmovzxbw xmm0,xmm0
       vmovups   [rbx],xmm1
       vmovups   [rbx+10],xmm0
       add       r10,10
       add       rbx,20
       cmp       r10,r11
       jbe       short M01_L30
       jmp       near ptr M01_L01
M01_L31:
       mov       r10d,2
       mov       r11d,eax
       shr       r11d,8
       movzx     ebx,r11b
       mov       [r8+2],bx
       test      eax,800000
       jne       near ptr M01_L09
       mov       r10d,3
       shr       r11d,8
       movzx     eax,r11b
       mov       [r8+4],ax
       jmp       near ptr M01_L09
M01_L32:
       test      r9d,r9d
       je        near ptr M01_L16
       shr       eax,18
       mov       [r8],ax
       inc       rcx
       add       r8,2
       dec       r9d
       jmp       near ptr M01_L23
M01_L33:
       cmp       r9d,3
       jl        near ptr M01_L24
       mov       [r8],r10w
       shr       eax,10
       movzx     r10d,al
       mov       [r8+2],r10w
       shr       eax,8
       mov       [r8+4],ax
       add       rcx,4
       add       r8,6
       add       r9d,0FFFFFFFD
M01_L34:
       cmp       rcx,rdx
       jbe       near ptr M01_L06
       jmp       near ptr M01_L24
M01_L35:
       lea       r11,[rax-40]
       vmovups   zmm0,[rcx]
       vptestmd  k1,zmm0,dword bcst [7FFF586EBAC0]
       kortestw  k1,k1
       jne       near ptr M01_L01
       vmovaps   zmm1,zmm0
       vpmovzxbw zmm1,ymm1
       vextracti32x8 ymm0,zmm0,1
       vpmovzxbw zmm0,ymm0
       vmovups   [r8],zmm1
       vmovups   [r8+40],zmm0
       lea       rbx,[r8+80]
       test      bl,1
       jne       short M01_L36
       and       rbx,0FFFFFFFFFFFFFFC0
       mov       r10,rbx
       sub       r10,r8
       shr       r10,1
       jmp       short M01_L38
M01_L36:
       mov       r10d,40
       cmp       r10,r11
       ja        near ptr M01_L01
M01_L37:
       vmovups   zmm0,[rcx+r10]
       vptestmd  k1,zmm0,dword bcst [7FFF586EBAC0]
       kortestw  k1,k1
       jne       near ptr M01_L01
       vmovaps   zmm1,zmm0
       vpmovzxbw zmm1,ymm1
       vextracti32x8 ymm0,zmm0,1
       vpmovzxbw zmm0,ymm0
       vmovups   [rbx],zmm1
       vmovups   [rbx+40],zmm0
       add       r10,40
       add       rbx,80
M01_L38:
       cmp       r10,r11
       jbe       short M01_L37
       jmp       near ptr M01_L01
M01_L39:
       lea       r11,[rax-20]
       vmovups   ymm0,[rcx]
       vptest    ymm0,ymmword ptr [7FFF586EBAE0]
       jne       near ptr M01_L01
       vmovaps   ymm1,ymm0
       vpmovzxbw ymm1,xmm1
       vextracti128 xmm0,ymm0,1
       vpmovzxbw ymm0,xmm0
       vmovups   [r8],ymm1
       vmovups   [r8+20],ymm0
       lea       rbx,[r8+40]
       test      bl,1
       jne       short M01_L40
       and       rbx,0FFFFFFFFFFFFFFE0
       mov       r10,rbx
       sub       r10,r8
       shr       r10,1
       jmp       short M01_L42
M01_L40:
       mov       r10d,20
       cmp       r10,r11
       ja        near ptr M01_L01
M01_L41:
       vmovups   ymm0,[rcx+r10]
       vptest    ymm0,ymmword ptr [7FFF586EBAE0]
       jne       near ptr M01_L01
       vmovaps   ymm1,ymm0
       vpmovzxbw ymm1,xmm1
       vextracti128 xmm0,ymm0,1
       vpmovzxbw ymm0,xmm0
       vmovups   [rbx],ymm1
       vmovups   [rbx+20],ymm0
       add       r10,20
       add       rbx,40
M01_L42:
       cmp       r10,r11
       jbe       short M01_L41
       jmp       near ptr M01_L01
M01_L43:
       mov       r10d,10
       jmp       near ptr M01_L00
M01_L44:
       test      al,2
       je        short M01_L45
       movzx     ebx,word ptr [rcx+r10]
       test      ebx,80808080
       jne       near ptr M01_L03
       movzx     r11d,bl
       mov       [r8+r10*2],r11w
       mov       r11d,ebx
       shr       r11d,8
       mov       [r8+r10*2+2],r11w
       add       r10,2
M01_L45:
       test      al,1
       je        near ptr M01_L05
       movzx     ebx,byte ptr [rcx+r10]
       test      bl,80
       jne       near ptr M01_L05
       mov       [r8+r10*2],bx
       inc       r10
       jmp       near ptr M01_L05
M01_L46:
       mov       rdx,[rsp+38]
       mov       [rdx],rcx
       mov       r10,[rsp+40]
       mov       [r10],r8
       xor       eax,eax
       vzeroupper
       pop       rbx
       pop       rsi
       ret
M01_L47:
       cmp       r9d,4
       jl        near ptr M01_L24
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
       jbe       short M01_L48
       mov       r10d,r9d
M01_L48:
       shr       r10d,3
       xor       r11d,r11d
       jmp       short M01_L50
M01_L49:
       mov       eax,[rcx]
       mov       ebx,[rcx+4]
       mov       esi,eax
       or        esi,ebx
       test      esi,80808080
       jne       short M01_L51
       add       rcx,8
       vmovd     xmm0,eax
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       vmovd     xmm0,ebx
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8+8],xmm0
       add       r8,10
       inc       r11d
M01_L50:
       cmp       r11d,r10d
       jb        short M01_L49
       jmp       near ptr M01_L55
M01_L51:
       test      eax,80808080
       jne       short M01_L52
       vmovd     xmm0,eax
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       mov       eax,ebx
       add       rcx,4
       add       r8,8
       add       r9d,0FFFFFFFC
M01_L52:
       shl       r11d,3
       sub       r9d,r11d
       jmp       near ptr M01_L08
M01_L53:
       cmp       r9d,1
       jle       near ptr M01_L21
       mov       r10,rdx
       sub       r10,rcx
       cmp       r10,3
       jl        near ptr M01_L21
       mov       r10d,[rcx+3]
       lea       r11d,[r10-8080E0]
       test      r11d,0C0C0F0
       jne       near ptr M01_L21
       test      r10d,200F
       je        near ptr M01_L21
       lea       r11d,[r10-200D]
       test      r11d,200F
       je        near ptr M01_L21
       mov       r11d,eax
       and       r11d,3F0000
       shr       r11d,10
       mov       ebx,eax
       and       ebx,3F00
       shr       ebx,2
       or        r11d,ebx
       mov       ebx,eax
       and       ebx,0F
       shl       ebx,0C
       or        r11d,ebx
       mov       [r8],r11w
       mov       r11d,r10d
       and       r11d,3F0000
       shr       r11d,10
       mov       ebx,r10d
       and       ebx,3F00
       shr       ebx,2
       or        r11d,ebx
       and       r10d,0F
       shl       r10d,0C
       or        r10d,r11d
       mov       [r8+2],r10w
       add       rcx,6
       add       r8,4
       add       r9d,0FFFFFFFE
       jmp       near ptr M01_L22
M01_L54:
       mov       eax,[rcx]
       lea       r10d,[rax-8080E0]
       test      r10d,0C0C0F0
       je        near ptr M01_L20
       jmp       near ptr M01_L07
M01_L55:
       lea       eax,[r11*8]
       sub       r9d,eax
       jmp       near ptr M01_L34
M01_L56:
       lea       r10d,[rax+7F7F7F10]
       test      r10d,0C0C0C0F8
       jne       near ptr M01_L61
       movzx     r10d,ax
       ror       r10d,8
       add       r10d,0FFFFF70
       cmp       r10d,3FFFFFF
       ja        near ptr M01_L61
       cmp       r9d,2
       jl        near ptr M01_L16
       movzx     r10d,al
       shl       r10d,8
       mov       r11d,eax
       and       r11d,3F00
       shr       r11d,6
       or        r10d,r11d
       mov       r11d,eax
       and       r11d,300000
       shr       r11d,14
       or        r10d,r11d
       mov       r11d,eax
       and       r11d,3F000000
       shr       r11d,8
       or        r10d,r11d
       and       eax,0F0000
       shl       eax,6
       or        eax,r10d
       add       eax,0DBFFE7C0
       mov       [r8],eax
       add       rcx,4
       add       r8,4
       add       r9d,0FFFFFFFE
       jmp       near ptr M01_L34
M01_L57:
       add       eax,0FFFFFF3E
       cmp       al,1D
       ja        short M01_L58
       cmp       edx,2
       jl        near ptr M01_L62
       movzx     r10d,byte ptr [rcx+1]
       lea       r11d,[r10-80]
       movzx     r11d,r11b
       cmp       r11d,3F
       jg        near ptr M01_L61
       test      r9d,r9d
       je        near ptr M01_L16
       shl       eax,6
       add       eax,r10d
       mov       [r8],ax
       add       rcx,2
       add       r8,2
       add       edx,0FFFFFFFE
       jmp       near ptr M01_L26
M01_L58:
       cmp       al,2D
       ja        near ptr M01_L60
       cmp       edx,3
       jl        short M01_L59
       movzx     r10d,byte ptr [rcx+1]
       movzx     r11d,byte ptr [rcx+2]
       lea       ebx,[r10-80]
       movzx     ebx,bl
       cmp       ebx,3F
       jg        near ptr M01_L61
       lea       ebx,[r11-80]
       movzx     ebx,bl
       cmp       ebx,3F
       jg        near ptr M01_L61
       shl       eax,0C
       shl       r10d,6
       add       eax,r10d
       cmp       eax,20800
       jb        near ptr M01_L61
       add       eax,0FFFD2800
       cmp       eax,800
       jb        near ptr M01_L61
       test      r9d,r9d
       je        near ptr M01_L16
       add       r11d,eax
       add       r11d,0D780
       mov       [r8],r11w
       add       rcx,3
       add       r8,2
       add       edx,0FFFFFFFD
       jmp       near ptr M01_L26
M01_L59:
       cmp       edx,2
       jl        near ptr M01_L62
       movzx     edx,byte ptr [rcx+1]
       lea       r10d,[rdx-80]
       movzx     r10d,r10b
       cmp       r10d,3F
       jg        short M01_L61
       shl       eax,6
       add       eax,edx
       cmp       eax,820
       jb        short M01_L61
       add       eax,0FFFFF4A0
       cmp       eax,1F
       ja        short M01_L62
       jmp       short M01_L61
M01_L60:
       cmp       al,32
       ja        short M01_L61
       cmp       edx,2
       jl        short M01_L62
       movzx     r10d,byte ptr [rcx+1]
       lea       r9d,[r10-80]
       movzx     r9d,r9b
       cmp       r9d,3F
       jg        short M01_L61
       shl       eax,6
       lea       eax,[rax+r10-0C10]
       cmp       eax,0FF
       ja        short M01_L61
       cmp       edx,3
       jl        short M01_L62
       movzx     eax,byte ptr [rcx+2]
       add       eax,0FFFFFF80
       movzx     eax,al
       cmp       eax,3F
       jg        short M01_L61
       cmp       edx,4
       jl        short M01_L62
       movzx     eax,byte ptr [rcx+3]
       add       eax,0FFFFFF80
       movzx     eax,al
       cmp       eax,3F
       jle       near ptr M01_L16
M01_L61:
       mov       eax,3
       jmp       near ptr M01_L29
M01_L62:
       mov       eax,2
       jmp       near ptr M01_L29
; Total bytes of code 2566
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.BooleanAndFormattingBenchmarks.Format_StringInterp_ISpanFormattable()
;         string formatted = $"[{_utf8Str}:{_b8True}]";
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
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
       vxorps    xmm4,xmm4,xmm4
       vmovdqu32 [rbp-90],zmm4
       vmovdqa   xmmword ptr [rbp-50],xmm4
       xor       eax,eax
       mov       [rbp-40],rax
       mov       rbx,rcx
       mov       rcx,17E698002B0
       mov       rsi,[rcx]
       mov       rcx,17E698002B8
       mov       rdi,[rcx]
       mov       rcx,gs:[58]
       mov       rcx,[rcx+48]
       cmp       dword ptr [rcx+238],3
       jle       near ptr M00_L14
       mov       rcx,[rcx+240]
       mov       rax,[rcx+18]
       test      rax,rax
       je        near ptr M00_L14
M00_L00:
       mov       rcx,[rax+10]
       test      rcx,rcx
       je        near ptr M00_L16
       mov       eax,[rcx+8]
       cmp       eax,4
       jle       near ptr M00_L16
       mov       r14,[rcx+50]
       test      r14,r14
       je        near ptr M00_L16
       xor       eax,eax
       mov       [rcx+50],rax
       cmp       byte ptr [rdi+9D],0
       jne       near ptr M00_L15
M00_L01:
       mov       [rbp-58],r14
       lea       rcx,[r14+10]
       mov       edx,[r14+8]
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       xor       ecx,ecx
       mov       [rbp-50],ecx
       mov       byte ptr [rbp-4C],0
       mov       ecx,[rbp-50]
       mov       edx,[rbp-40]
       cmp       ecx,edx
       ja        near ptr M00_L41
       mov       rax,[rbp-48]
       mov       r8d,ecx
       lea       rax,[rax+r8*2]
       sub       edx,ecx
       je        near ptr M00_L30
       mov       word ptr [rax],5B
       mov       ecx,[rbp-50]
       inc       ecx
       mov       [rbp-50],ecx
M00_L02:
       mov       rsi,[rbx+60]
       cmp       byte ptr [rbp-4C],0
       jne       near ptr M00_L31
M00_L03:
       mov       ecx,[rbp-50]
       mov       edi,[rbp-40]
       cmp       ecx,edi
       ja        near ptr M00_L41
       mov       rdx,[rbp-48]
       mov       r8d,ecx
       lea       r14,[rdx+r8*2]
       sub       edi,ecx
       mov       rcx,17E69800108
       mov       r15,[rcx]
       test      rsi,rsi
       je        near ptr M00_L33
       mov       r13d,[rsi+8]
       cmp       r13d,1
       jle       near ptr M00_L33
       lea       r12,[rsi+10]
       dec       r13d
M00_L04:
       mov       [rbp-68],r12
       mov       [rbp-70],r14
       lea       rcx,[rbp-78]
       mov       [rsp+20],rcx
       lea       rcx,[rbp-80]
       mov       [rsp+28],rcx
       mov       rcx,r12
       mov       edx,r13d
       mov       r8,r14
       mov       r9d,edi
       call      qword ptr [7FFF58844E70]; System.Text.Unicode.Utf8Utility.TranscodeToUtf16(Byte*, Int32, Char*, Int32, Byte* ByRef, Char* ByRef)
       mov       ecx,[rbp-78]
       sub       ecx,r12d
       mov       rax,[rbp-80]
       sub       rax,r14
       mov       r10,rax
       shr       r10,3F
       add       rax,r10
       sar       rax,1
       cmp       ecx,r13d
       jne       near ptr M00_L34
M00_L05:
       test      eax,eax
       jl        near ptr M00_L35
       mov       ecx,1
M00_L06:
       xor       edx,edx
       mov       [rbp-68],rdx
       mov       [rbp-70],rdx
       test      ecx,ecx
       je        near ptr M00_L32
       add       eax,[rbp-50]
       mov       [rbp-50],eax
M00_L07:
       mov       ecx,[rbp-50]
       mov       edx,[rbp-40]
       cmp       ecx,edx
       ja        near ptr M00_L41
       mov       rax,[rbp-48]
       mov       r8d,ecx
       lea       rax,[rax+r8*2]
       sub       edx,ecx
       je        near ptr M00_L36
       mov       word ptr [rax],3A
       mov       ecx,[rbp-50]
       inc       ecx
       mov       [rbp-50],ecx
M00_L08:
       movzx     ebx,byte ptr [rbx+50]
       cmp       byte ptr [rbp-4C],0
       jne       near ptr M00_L37
       mov       esi,[rbp-50]
       cmp       esi,[rbp-40]
       ja        near ptr M00_L41
M00_L09:
       mov       rcx,[rbp-48]
       mov       eax,esi
       lea       rdi,[rcx+rax*2]
       mov       ecx,[rbp-40]
       sub       ecx,esi
       test      bl,bl
       je        near ptr M00_L39
       cmp       ecx,4
       jb        near ptr M00_L38
       mov       rcx,65007500720054
       mov       [rdi],rcx
       mov       ecx,4
M00_L10:
       add       ecx,[rbp-50]
       mov       [rbp-50],ecx
M00_L11:
       mov       ecx,[rbp-50]
       mov       edx,[rbp-40]
       cmp       ecx,edx
       ja        near ptr M00_L41
       mov       rax,[rbp-48]
       mov       r8d,ecx
       lea       rax,[rax+r8*2]
       sub       edx,ecx
       je        near ptr M00_L40
       mov       word ptr [rax],5D
       mov       ecx,[rbp-50]
       inc       ecx
       mov       [rbp-50],ecx
M00_L12:
       mov       ecx,[rbp-50]
       cmp       ecx,[rbp-40]
       ja        near ptr M00_L41
       mov       rax,[rbp-48]
       mov       [rbp-90],rax
       mov       [rbp-88],ecx
       lea       rcx,[rbp-90]
       call      System.String.Ctor(System.ReadOnlySpan`1<Char>)
       mov       rbx,rax
       mov       rdx,[rbp-58]
       xor       ecx,ecx
       mov       [rbp-58],rcx
       vxorps    xmm0,xmm0,xmm0
       vmovdqu   xmmword ptr [rbp-48],xmm0
       mov       [rbp-50],ecx
       test      rdx,rdx
       je        short M00_L13
       mov       rcx,17E698002B0
       mov       rcx,[rcx]
       xor       r8d,r8d
       call      qword ptr [7FFF58869840]; System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Return(Char[], Boolean)
M00_L13:
       mov       eax,[rbx+8]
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
M00_L14:
       mov       ecx,3
       call      qword ptr [7FFF58A765E0]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       near ptr M00_L00
M00_L15:
       mov       rcx,r14
       call      qword ptr [7FFF58A766A0]
       mov       r15d,eax
       mov       r13d,[r14+8]
       mov       rcx,rsi
       call      qword ptr [7FFF58A766A0]
       mov       r9d,eax
       mov       dword ptr [rsp+20],4
       mov       edx,r15d
       mov       r8d,r13d
       mov       rcx,rdi
       call      qword ptr [7FFF58A76880]
       jmp       near ptr M00_L01
M00_L16:
       mov       rcx,[rsi+10]
       cmp       dword ptr [rcx+8],4
       jle       near ptr M00_L28
       mov       rcx,[rcx+30]
       test      rcx,rcx
       je        near ptr M00_L27
       mov       r14,[rcx+8]
       mov       rcx,offset MT_System.Threading.ProcessorIdCache
       call      qword ptr [7FFF58675740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       cmp       byte ptr [7FFF585BB0FC],0
       je        short M00_L17
       call      qword ptr [7FFF58A76628]
       mov       r15d,eax
       jmp       short M00_L19
M00_L17:
       mov       ecx,5
       call      qword ptr [7FFF58A76640]
       mov       r15d,[rax+10]
       mov       ecx,5
       call      qword ptr [7FFF58A76640]
       lea       ecx,[r15-1]
       mov       [rax+10],ecx
       movzx     eax,r15w
       test      eax,eax
       jne       short M00_L18
       call      qword ptr [7FFF58A76658]
       mov       r15d,eax
       jmp       short M00_L19
M00_L18:
       sar       r15d,10
M00_L19:
       mov       rcx,offset MT_System.Buffers.SharedArrayPoolStatics
       call      qword ptr [7FFF58675740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       eax,r15d
       xor       edx,edx
       div       dword ptr [7FFF585BB0F0]
       mov       r15d,edx
       xor       r13d,r13d
       jmp       short M00_L23
M00_L20:
       cmp       r15d,[r14+8]
       jae       near ptr M00_L42
       mov       ecx,r15d
       mov       r12,[r14+rcx*8+10]
       cmp       [r12],r12b
       xor       eax,eax
       mov       [rbp-98],rax
       mov       rcx,r12
       call      qword ptr [7FFF5895FAF8]; System.Threading.Monitor.Enter(System.Object)
       mov       rcx,[r12+8]
       mov       eax,[r12+10]
       dec       eax
       cmp       [rcx+8],eax
       jbe       short M00_L21
       mov       edx,eax
       mov       rdx,[rcx+rdx*8+10]
       mov       [rbp-98],rdx
       mov       r8d,eax
       xor       r10d,r10d
       mov       [rcx+r8*8+10],r10
       mov       [r12+10],eax
M00_L21:
       mov       rcx,r12
       call      qword ptr [7FFF58676820]; System.Threading.Monitor.Exit(System.Object)
       mov       r12,[rbp-98]
       test      r12,r12
       jne       short M00_L24
       inc       r15d
       cmp       [r14+8],r15d
       jne       short M00_L22
       xor       r15d,r15d
M00_L22:
       inc       r13d
M00_L23:
       cmp       [r14+8],r13d
       jg        near ptr M00_L20
       jmp       short M00_L25
M00_L24:
       mov       r14,r12
       jmp       short M00_L26
M00_L25:
       xor       r14d,r14d
M00_L26:
       test      r14,r14
       je        short M00_L27
       cmp       byte ptr [rdi+9D],0
       je        near ptr M00_L01
       mov       rcx,r14
       call      qword ptr [7FFF58A766A0]
       mov       r15d,eax
       mov       r13d,[r14+8]
       mov       rcx,rsi
       call      qword ptr [7FFF58A766A0]
       mov       r9d,eax
       mov       dword ptr [rsp+20],4
       mov       edx,r15d
       mov       r8d,r13d
       mov       rcx,rdi
       call      qword ptr [7FFF58A76880]
       jmp       near ptr M00_L01
M00_L27:
       mov       edx,100
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r14,rax
       cmp       byte ptr [rdi+9D],0
       je        near ptr M00_L01
       jmp       short M00_L29
M00_L28:
       mov       ecx,100
       mov       rdx,17E241B1AF8
       call      qword ptr [7FFF5895C630]; System.ArgumentOutOfRangeException.ThrowIfNegative[[System.Int32, System.Private.CoreLib]](Int32, System.String)
       jmp       short M00_L27
M00_L29:
       mov       rcx,r14
       call      qword ptr [7FFF58A766A0]
       mov       r15d,eax
       mov       rcx,rsi
       call      qword ptr [7FFF58A766A0]
       mov       r9d,eax
       mov       dword ptr [rsp+20],0FFFFFFFF
       mov       edx,r15d
       mov       r8d,100
       mov       rcx,rdi
       call      qword ptr [7FFF58A76880]
       mov       rcx,rsi
       call      qword ptr [7FFF58A766A0]
       mov       r9d,eax
       mov       rcx,[rsi+10]
       mov       edx,1
       mov       r8d,2
       cmp       dword ptr [rcx+8],4
       cmovg     edx,r8d
       mov       dword ptr [rsp+20],0FFFFFFFF
       mov       [rsp+28],edx
       mov       rcx,rdi
       mov       edx,r15d
       mov       r8d,100
       call      qword ptr [7FFF58A76898]
       jmp       near ptr M00_L01
M00_L30:
       lea       rcx,[rbp-60]
       mov       rdx,17E241B8C30
       call      qword ptr [7FFF589FC5D0]
       jmp       near ptr M00_L02
M00_L31:
       lea       rcx,[rbp-60]
       mov       rdx,rsi
       xor       r8d,r8d
       call      qword ptr [7FFF58A74360]
       jmp       near ptr M00_L07
M00_L32:
       lea       rcx,[rbp-60]
       call      qword ptr [7FFF58A74390]
       jmp       near ptr M00_L03
M00_L33:
       xor       r12d,r12d
       xor       r13d,r13d
       jmp       near ptr M00_L04
M00_L34:
       mov       [rsp+20],edi
       mov       [rsp+28],ecx
       mov       [rsp+30],eax
       xor       ecx,ecx
       mov       [rsp+38],ecx
       mov       rcx,r15
       mov       rdx,r12
       mov       r8d,r13d
       mov       r9,r14
       call      qword ptr [7FFF58A769A0]
       jmp       near ptr M00_L05
M00_L35:
       xor       eax,eax
       xor       ecx,ecx
       jmp       near ptr M00_L06
M00_L36:
       lea       rcx,[rbp-60]
       mov       rdx,17E241B0C68
       call      qword ptr [7FFF589FC5D0]
       jmp       near ptr M00_L08
M00_L37:
       lea       rcx,[rbp-60]
       mov       edx,ebx
       xor       r8d,r8d
       call      qword ptr [7FFF58A74468]
       jmp       near ptr M00_L11
M00_L38:
       lea       rcx,[rbp-60]
       call      qword ptr [7FFF58A74390]
       mov       esi,[rbp-50]
       cmp       esi,[rbp-40]
       jbe       near ptr M00_L09
       jmp       short M00_L41
M00_L39:
       cmp       ecx,5
       jb        short M00_L38
       mov       rcx,73006C00610046
       mov       [rdi],rcx
       mov       word ptr [rdi+8],65
       mov       ecx,5
       jmp       near ptr M00_L10
M00_L40:
       lea       rcx,[rbp-60]
       mov       rdx,17E241B8C48
       call      qword ptr [7FFF589FC5D0]
       jmp       near ptr M00_L12
M00_L41:
       call      qword ptr [7FFF58847D50]
       int       3
M00_L42:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1639
```
```assembly
; System.Text.Unicode.Utf8Utility.TranscodeToUtf16(Byte*, Int32, Char*, Int32, Byte* ByRef, Char* ByRef)
       push      rsi
       push      rbx
       cmp       edx,r9d
       mov       eax,r9d
       cmovle    eax,edx
       xor       r10d,r10d
       cmp       rax,10
       jb        short M01_L01
       cmp       rax,40
       jae       near ptr M01_L35
       cmp       rax,20
       jae       near ptr M01_L39
       lea       r11,[rax-10]
       vmovups   xmm0,[rcx]
       vptest    xmm0,xmmword ptr [7FFF586EF360]
       jne       short M01_L01
       vpmovzxbw xmm1,xmm0
       vpsrldq   xmm0,xmm0,8
       vpmovzxbw xmm0,xmm0
       vmovups   [r8],xmm1
       vmovups   [r8+10],xmm0
       lea       rbx,[r8+20]
       test      bl,1
       jne       near ptr M01_L43
       and       rbx,0FFFFFFFFFFFFFFF0
       mov       r10,rbx
       sub       r10,r8
       shr       r10,1
M01_L00:
       cmp       r10,r11
       jbe       near ptr M01_L30
M01_L01:
       sub       rax,r10
       cmp       rax,4
       jb        near ptr M01_L44
       lea       r11,[r10+rax-4]
       mov       ebx,[rcx+r10]
       test      ebx,80808080
       jne       short M01_L03
M01_L02:
       lea       rsi,[r8+r10*2]
       vmovd     xmm0,ebx
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [rsi],xmm0
       add       r10,4
       cmp       r10,r11
       ja        near ptr M01_L44
       mov       ebx,[rcx+r10]
       test      ebx,80808080
       je        short M01_L02
M01_L03:
       movzx     eax,bl
       test      al,80
       jne       short M01_L05
M01_L04:
       movzx     eax,bl
       mov       [r8+r10*2],ax
       inc       r10
       shr       ebx,8
       movzx     eax,bl
       test      al,80
       je        short M01_L04
M01_L05:
       add       rcx,r10
       lea       r8,[r8+r10*2]
       cmp       r10d,edx
       je        near ptr M01_L46
       sub       edx,r10d
       sub       r9d,r10d
       cmp       edx,4
       jl        near ptr M01_L27
       mov       edx,edx
       lea       rdx,[rcx+rdx-4]
M01_L06:
       mov       eax,[rcx]
M01_L07:
       test      eax,80808080
       je        near ptr M01_L47
M01_L08:
       test      al,80
       jne       short M01_L12
       cmp       r9d,3
       jl        near ptr M01_L15
       mov       r10d,1
       movzx     r11d,al
       mov       [r8],r11w
       test      eax,8000
       je        near ptr M01_L31
M01_L09:
       add       rcx,r10
       lea       r8,[r8+r10*2]
       sub       r9d,r10d
M01_L10:
       cmp       rcx,rdx
       ja        near ptr M01_L24
M01_L11:
       mov       eax,[rcx]
M01_L12:
       lea       r10d,[rax-80C0]
       test      r10d,0C0E0
       jne       near ptr M01_L19
       cmp       al,0C2
       jb        near ptr M01_L61
       mov       r10d,eax
       and       r10d,0C0FF0000
       add       r10d,7F3E0000
       cmp       r10d,1D0000
       ja        short M01_L14
M01_L13:
       cmp       r9d,2
       jl        near ptr M01_L24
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
       ja        near ptr M01_L24
       mov       eax,[rcx]
       mov       r10d,eax
       and       r10d,0C0FF
       add       r10d,0FFFF7F3E
       cmp       r10d,1D
       ja        near ptr M01_L07
       mov       r10d,eax
       and       r10d,0C0FF0000
       add       r10d,7F3E0000
       cmp       r10d,1D0000
       jbe       short M01_L13
M01_L14:
       mov       r10d,eax
       shr       r10d,8
       movzx     r10d,r10b
       movzx     r11d,al
       shl       r11d,6
       lea       r10d,[r10+r11-3080]
       test      eax,800000
       jne       near ptr M01_L18
       test      eax,eax
       jge       near ptr M01_L33
       cmp       r9d,2
       jl        near ptr M01_L24
       mov       [r8],r10w
       shr       eax,10
       movzx     r10d,al
       mov       [r8+2],r10w
       add       rcx,3
       add       r8,4
       add       r9d,0FFFFFFFE
       cmp       rdx,rcx
       jb        near ptr M01_L24
       jmp       near ptr M01_L11
M01_L15:
       test      r9d,r9d
       je        short M01_L16
       inc       rcx
       mov       r10,r8
       lea       r8,[r10+2]
       movzx     r11d,al
       mov       [r10],r11w
       dec       r9d
       test      eax,8000
       jne       near ptr M01_L10
       test      r9d,r9d
       je        short M01_L16
       inc       rcx
       mov       r9d,eax
       shr       r9d,8
       mov       r10,r8
       lea       r8,[r10+2]
       movzx     r9d,r9b
       mov       [r10],r9w
       test      eax,800000
       jne       short M01_L17
M01_L16:
       mov       eax,1
       jmp       near ptr M01_L29
M01_L17:
       xor       r9d,r9d
       jmp       near ptr M01_L10
M01_L18:
       test      r9d,r9d
       je        near ptr M01_L24
       mov       [r8],r10w
       add       rcx,2
       add       r8,2
       dec       r9d
       cmp       rdx,rcx
       jb        near ptr M01_L24
       mov       eax,[rcx]
M01_L19:
       lea       r10d,[rax-8080E0]
       test      r10d,0C0C0F0
       jne       near ptr M01_L56
M01_L20:
       test      eax,200F
       je        near ptr M01_L61
       lea       r10d,[rax-200D]
       test      r10d,200F
       je        near ptr M01_L61
       test      r9d,r9d
       je        short M01_L16
       lea       r10d,[rax+20000000]
       test      r10d,0F0000000
       je        near ptr M01_L53
M01_L21:
       mov       r10d,eax
       and       r10d,3F0000
       shr       r10d,10
       mov       r11d,eax
       and       r11d,3F00
       shr       r11d,2
       or        r10d,r11d
       mov       r11d,eax
       and       r11d,0F
       shl       r11d,0C
       or        r10d,r11d
       mov       [r8],r10w
       add       rcx,3
       add       r8,2
       dec       r9d
M01_L22:
       test      eax,eax
       jge       near ptr M01_L32
M01_L23:
       cmp       rcx,rdx
       jbe       near ptr M01_L54
M01_L24:
       sub       edx,ecx
       add       edx,4
       test      edx,edx
       jle       short M01_L28
M01_L25:
       movzx     eax,byte ptr [rcx]
       cmp       eax,7F
       ja        near ptr M01_L57
       test      r9d,r9d
       je        near ptr M01_L16
       mov       [r8],ax
       inc       rcx
       add       r8,2
       dec       edx
M01_L26:
       dec       r9d
M01_L27:
       test      edx,edx
       jg        short M01_L25
M01_L28:
       xor       eax,eax
M01_L29:
       mov       rdx,[rsp+38]
       mov       [rdx],rcx
       mov       r10,[rsp+40]
       mov       [r10],r8
       vzeroupper
       pop       rbx
       pop       rsi
       ret
M01_L30:
       vmovups   xmm0,[rcx+r10]
       vptest    xmm0,xmmword ptr [7FFF586EF360]
       jne       near ptr M01_L01
       vpmovzxbw xmm1,xmm0
       vpsrldq   xmm0,xmm0,8
       vpmovzxbw xmm0,xmm0
       vmovups   [rbx],xmm1
       vmovups   [rbx+10],xmm0
       add       r10,10
       add       rbx,20
       cmp       r10,r11
       jbe       short M01_L30
       jmp       near ptr M01_L01
M01_L31:
       mov       r10d,2
       mov       r11d,eax
       shr       r11d,8
       movzx     ebx,r11b
       mov       [r8+2],bx
       test      eax,800000
       jne       near ptr M01_L09
       mov       r10d,3
       shr       r11d,8
       movzx     eax,r11b
       mov       [r8+4],ax
       jmp       near ptr M01_L09
M01_L32:
       test      r9d,r9d
       je        near ptr M01_L16
       shr       eax,18
       mov       [r8],ax
       inc       rcx
       add       r8,2
       dec       r9d
       jmp       near ptr M01_L23
M01_L33:
       cmp       r9d,3
       jl        near ptr M01_L24
       mov       [r8],r10w
       shr       eax,10
       movzx     r10d,al
       mov       [r8+2],r10w
       shr       eax,8
       mov       [r8+4],ax
       add       rcx,4
       add       r8,6
       add       r9d,0FFFFFFFD
M01_L34:
       cmp       rcx,rdx
       jbe       near ptr M01_L06
       jmp       near ptr M01_L24
M01_L35:
       lea       r11,[rax-40]
       vmovups   zmm0,[rcx]
       vptestmd  k1,zmm0,dword bcst [7FFF586EF360]
       kortestw  k1,k1
       jne       near ptr M01_L01
       vmovaps   zmm1,zmm0
       vpmovzxbw zmm1,ymm1
       vextracti32x8 ymm0,zmm0,1
       vpmovzxbw zmm0,ymm0
       vmovups   [r8],zmm1
       vmovups   [r8+40],zmm0
       lea       rbx,[r8+80]
       test      bl,1
       jne       short M01_L36
       and       rbx,0FFFFFFFFFFFFFFC0
       mov       r10,rbx
       sub       r10,r8
       shr       r10,1
       jmp       short M01_L38
M01_L36:
       mov       r10d,40
       cmp       r10,r11
       ja        near ptr M01_L01
M01_L37:
       vmovups   zmm0,[rcx+r10]
       vptestmd  k1,zmm0,dword bcst [7FFF586EF360]
       kortestw  k1,k1
       jne       near ptr M01_L01
       vmovaps   zmm1,zmm0
       vpmovzxbw zmm1,ymm1
       vextracti32x8 ymm0,zmm0,1
       vpmovzxbw zmm0,ymm0
       vmovups   [rbx],zmm1
       vmovups   [rbx+40],zmm0
       add       r10,40
       add       rbx,80
M01_L38:
       cmp       r10,r11
       jbe       short M01_L37
       jmp       near ptr M01_L01
M01_L39:
       lea       r11,[rax-20]
       vmovups   ymm0,[rcx]
       vptest    ymm0,ymmword ptr [7FFF586EF380]
       jne       near ptr M01_L01
       vmovaps   ymm1,ymm0
       vpmovzxbw ymm1,xmm1
       vextracti128 xmm0,ymm0,1
       vpmovzxbw ymm0,xmm0
       vmovups   [r8],ymm1
       vmovups   [r8+20],ymm0
       lea       rbx,[r8+40]
       test      bl,1
       jne       short M01_L40
       and       rbx,0FFFFFFFFFFFFFFE0
       mov       r10,rbx
       sub       r10,r8
       shr       r10,1
       jmp       short M01_L42
M01_L40:
       mov       r10d,20
       cmp       r10,r11
       ja        near ptr M01_L01
M01_L41:
       vmovups   ymm0,[rcx+r10]
       vptest    ymm0,ymmword ptr [7FFF586EF380]
       jne       near ptr M01_L01
       vmovaps   ymm1,ymm0
       vpmovzxbw ymm1,xmm1
       vextracti128 xmm0,ymm0,1
       vpmovzxbw ymm0,xmm0
       vmovups   [rbx],ymm1
       vmovups   [rbx+20],ymm0
       add       r10,20
       add       rbx,40
M01_L42:
       cmp       r10,r11
       jbe       short M01_L41
       jmp       near ptr M01_L01
M01_L43:
       mov       r10d,10
       jmp       near ptr M01_L00
M01_L44:
       test      al,2
       je        short M01_L45
       movzx     ebx,word ptr [rcx+r10]
       test      ebx,80808080
       jne       near ptr M01_L03
       movzx     r11d,bl
       mov       [r8+r10*2],r11w
       mov       r11d,ebx
       shr       r11d,8
       mov       [r8+r10*2+2],r11w
       add       r10,2
M01_L45:
       test      al,1
       je        near ptr M01_L05
       movzx     ebx,byte ptr [rcx+r10]
       test      bl,80
       jne       near ptr M01_L05
       mov       [r8+r10*2],bx
       inc       r10
       jmp       near ptr M01_L05
M01_L46:
       mov       rdx,[rsp+38]
       mov       [rdx],rcx
       mov       r10,[rsp+40]
       mov       [r10],r8
       xor       eax,eax
       vzeroupper
       pop       rbx
       pop       rsi
       ret
M01_L47:
       cmp       r9d,4
       jl        near ptr M01_L24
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
       jbe       short M01_L48
       mov       r10d,r9d
M01_L48:
       shr       r10d,3
       xor       r11d,r11d
       jmp       short M01_L50
M01_L49:
       mov       eax,[rcx]
       mov       ebx,[rcx+4]
       mov       esi,eax
       or        esi,ebx
       test      esi,80808080
       jne       short M01_L51
       add       rcx,8
       vmovd     xmm0,eax
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       vmovd     xmm0,ebx
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8+8],xmm0
       add       r8,10
       inc       r11d
M01_L50:
       cmp       r11d,r10d
       jb        short M01_L49
       jmp       near ptr M01_L55
M01_L51:
       test      eax,80808080
       jne       short M01_L52
       vmovd     xmm0,eax
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       mov       eax,ebx
       add       rcx,4
       add       r8,8
       add       r9d,0FFFFFFFC
M01_L52:
       shl       r11d,3
       sub       r9d,r11d
       jmp       near ptr M01_L08
M01_L53:
       cmp       r9d,1
       jle       near ptr M01_L21
       mov       r10,rdx
       sub       r10,rcx
       cmp       r10,3
       jl        near ptr M01_L21
       mov       r10d,[rcx+3]
       lea       r11d,[r10-8080E0]
       test      r11d,0C0C0F0
       jne       near ptr M01_L21
       test      r10d,200F
       je        near ptr M01_L21
       lea       r11d,[r10-200D]
       test      r11d,200F
       je        near ptr M01_L21
       mov       r11d,eax
       and       r11d,3F0000
       shr       r11d,10
       mov       ebx,eax
       and       ebx,3F00
       shr       ebx,2
       or        r11d,ebx
       mov       ebx,eax
       and       ebx,0F
       shl       ebx,0C
       or        r11d,ebx
       mov       [r8],r11w
       mov       r11d,r10d
       and       r11d,3F0000
       shr       r11d,10
       mov       ebx,r10d
       and       ebx,3F00
       shr       ebx,2
       or        r11d,ebx
       and       r10d,0F
       shl       r10d,0C
       or        r10d,r11d
       mov       [r8+2],r10w
       add       rcx,6
       add       r8,4
       add       r9d,0FFFFFFFE
       jmp       near ptr M01_L22
M01_L54:
       mov       eax,[rcx]
       lea       r10d,[rax-8080E0]
       test      r10d,0C0C0F0
       je        near ptr M01_L20
       jmp       near ptr M01_L07
M01_L55:
       lea       eax,[r11*8]
       sub       r9d,eax
       jmp       near ptr M01_L34
M01_L56:
       lea       r10d,[rax+7F7F7F10]
       test      r10d,0C0C0C0F8
       jne       near ptr M01_L61
       movzx     r10d,ax
       ror       r10d,8
       add       r10d,0FFFFF70
       cmp       r10d,3FFFFFF
       ja        near ptr M01_L61
       cmp       r9d,2
       jl        near ptr M01_L16
       movzx     r10d,al
       shl       r10d,8
       mov       r11d,eax
       and       r11d,3F00
       shr       r11d,6
       or        r10d,r11d
       mov       r11d,eax
       and       r11d,300000
       shr       r11d,14
       or        r10d,r11d
       mov       r11d,eax
       and       r11d,3F000000
       shr       r11d,8
       or        r10d,r11d
       and       eax,0F0000
       shl       eax,6
       or        eax,r10d
       add       eax,0DBFFE7C0
       mov       [r8],eax
       add       rcx,4
       add       r8,4
       add       r9d,0FFFFFFFE
       jmp       near ptr M01_L34
M01_L57:
       add       eax,0FFFFFF3E
       cmp       al,1D
       ja        short M01_L58
       cmp       edx,2
       jl        near ptr M01_L62
       movzx     r10d,byte ptr [rcx+1]
       lea       r11d,[r10-80]
       movzx     r11d,r11b
       cmp       r11d,3F
       jg        near ptr M01_L61
       test      r9d,r9d
       je        near ptr M01_L16
       shl       eax,6
       add       eax,r10d
       mov       [r8],ax
       add       rcx,2
       add       r8,2
       add       edx,0FFFFFFFE
       jmp       near ptr M01_L26
M01_L58:
       cmp       al,2D
       ja        near ptr M01_L60
       cmp       edx,3
       jl        short M01_L59
       movzx     r10d,byte ptr [rcx+1]
       movzx     r11d,byte ptr [rcx+2]
       lea       ebx,[r10-80]
       movzx     ebx,bl
       cmp       ebx,3F
       jg        near ptr M01_L61
       lea       ebx,[r11-80]
       movzx     ebx,bl
       cmp       ebx,3F
       jg        near ptr M01_L61
       shl       eax,0C
       shl       r10d,6
       add       eax,r10d
       cmp       eax,20800
       jb        near ptr M01_L61
       add       eax,0FFFD2800
       cmp       eax,800
       jb        near ptr M01_L61
       test      r9d,r9d
       je        near ptr M01_L16
       add       r11d,eax
       add       r11d,0D780
       mov       [r8],r11w
       add       rcx,3
       add       r8,2
       add       edx,0FFFFFFFD
       jmp       near ptr M01_L26
M01_L59:
       cmp       edx,2
       jl        near ptr M01_L62
       movzx     edx,byte ptr [rcx+1]
       lea       r10d,[rdx-80]
       movzx     r10d,r10b
       cmp       r10d,3F
       jg        short M01_L61
       shl       eax,6
       add       eax,edx
       cmp       eax,820
       jb        short M01_L61
       add       eax,0FFFFF4A0
       cmp       eax,1F
       ja        short M01_L62
       jmp       short M01_L61
M01_L60:
       cmp       al,32
       ja        short M01_L61
       cmp       edx,2
       jl        short M01_L62
       movzx     r10d,byte ptr [rcx+1]
       lea       r9d,[r10-80]
       movzx     r9d,r9b
       cmp       r9d,3F
       jg        short M01_L61
       shl       eax,6
       lea       eax,[rax+r10-0C10]
       cmp       eax,0FF
       ja        short M01_L61
       cmp       edx,3
       jl        short M01_L62
       movzx     eax,byte ptr [rcx+2]
       add       eax,0FFFFFF80
       movzx     eax,al
       cmp       eax,3F
       jg        short M01_L61
       cmp       edx,4
       jl        short M01_L62
       movzx     eax,byte ptr [rcx+3]
       add       eax,0FFFFFF80
       movzx     eax,al
       cmp       eax,3F
       jle       near ptr M01_L16
M01_L61:
       mov       eax,3
       jmp       near ptr M01_L29
M01_L62:
       mov       eax,2
       jmp       near ptr M01_L29
; Total bytes of code 2566
```
```assembly
; System.String.Ctor(System.ReadOnlySpan`1<Char>)
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rbx,[rcx]
       mov       esi,[rcx+8]
       test      esi,esi
       je        short M02_L00
       mov       edx,esi
       mov       rcx,offset MT_System.String
       call      00007FFFB83150F0
       mov       rdi,rax
       cmp       [rdi],dil
       lea       rcx,[rdi+0C]
       mov       r8d,esi
       add       r8,r8
       mov       rdx,rbx
       call      qword ptr [7FFF58675818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rdi
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M02_L00:
       mov       rax,17E241B0008
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 88
```
```assembly
; System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Return(Char[], Boolean)
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,48
       mov       rdi,rcx
       mov       rbx,rdx
       mov       esi,r8d
       test      rbx,rbx
       je        near ptr M03_L05
       mov       ebp,[rbx+8]
       lea       ecx,[rbp-1]
       or        ecx,0F
       xor       r14d,r14d
       lzcnt     r14d,ecx
       xor       r14d,1F
       add       r14d,0FFFFFFFD
       mov       rcx,gs:[58]
       mov       rcx,[rcx+48]
       cmp       dword ptr [rcx+238],3
       jle       near ptr M03_L06
       mov       rcx,[rcx+240]
       mov       rax,[rcx+18]
       test      rax,rax
       je        near ptr M03_L06
M03_L00:
       mov       r15,[rax+10]
       test      r15,r15
       je        near ptr M03_L07
M03_L01:
       xor       r13d,r13d
       mov       r12d,1
       cmp       [r15+8],r14d
       jbe       short M03_L03
       mov       r13d,1
       test      sil,sil
       jne       near ptr M03_L08
M03_L02:
       mov       ecx,10
       shlx      ecx,ecx,r14d
       cmp       ebp,ecx
       jne       near ptr M03_L09
       mov       ecx,r14d
       shl       rcx,4
       lea       rsi,[r15+rcx+10]
       mov       r15,[rsi]
       mov       rcx,rsi
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       [rsi+8],ecx
       test      r15,r15
       jne       near ptr M03_L10
M03_L03:
       mov       rcx,17E698002B8
       mov       rsi,[rcx]
       cmp       byte ptr [rsi+9D],0
       jne       near ptr M03_L25
M03_L04:
       add       rsp,48
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L05:
       mov       ecx,2
       call      qword ptr [7FFF5867FD38]
       int       3
M03_L06:
       mov       ecx,3
       call      qword ptr [7FFF58A765E0]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       near ptr M03_L00
M03_L07:
       mov       rcx,rdi
       call      qword ptr [7FFF58845EF0]; System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].InitializeTlsBucketsAndTrimming()
       mov       r15,rax
       jmp       near ptr M03_L01
M03_L08:
       mov       rcx,rbx
       call      qword ptr [7FFF58A76700]
       jmp       near ptr M03_L02
M03_L09:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       call      qword ptr [7FFF58A765F8]
       mov       rbx,rax
       mov       ecx,29B
       mov       rdx,7FFF585B4000
       call      qword ptr [7FFF5867F210]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rbp
       call      qword ptr [7FFF5895C018]
       mov       rcx,rbp
       call      CORINFO_HELP_THROW
       int       3
M03_L10:
       mov       rcx,[rdi+10]
       cmp       r14d,[rcx+8]
       jae       near ptr M03_L28
       mov       edx,r14d
       mov       rax,[rcx+rdx*8+10]
       test      rax,rax
       jne       short M03_L11
       mov       rcx,rdi
       mov       edx,r14d
       call      qword ptr [7FFF58A76610]
M03_L11:
       mov       r12,[rax+8]
       mov       rcx,offset MT_System.Threading.ProcessorIdCache
       call      qword ptr [7FFF58675740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       cmp       byte ptr [7FFF585BB0FC],0
       je        short M03_L12
       call      qword ptr [7FFF58A76628]
       mov       esi,eax
       jmp       short M03_L14
M03_L12:
       mov       ecx,5
       call      qword ptr [7FFF58A76640]
       mov       esi,[rax+10]
       mov       ecx,5
       call      qword ptr [7FFF58A76640]
       lea       ecx,[rsi-1]
       mov       [rax+10],ecx
       movzx     eax,si
       test      eax,eax
       jne       short M03_L13
       call      qword ptr [7FFF58A76658]
       mov       esi,eax
       jmp       short M03_L14
M03_L13:
       sar       esi,10
M03_L14:
       mov       rcx,offset MT_System.Buffers.SharedArrayPoolStatics
       call      qword ptr [7FFF58675740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       eax,esi
       xor       edx,edx
       div       dword ptr [7FFF585BB0F0]
       mov       esi,edx
       xor       eax,eax
       jmp       near ptr M03_L21
M03_L15:
       cmp       esi,[r12+8]
       jae       near ptr M03_L28
       mov       ecx,esi
       mov       rdx,[r12+rcx*8+10]
       mov       [rsp+30],rdx
       cmp       [rdx],dl
       xor       r8d,r8d
       mov       [rsp+3C],r8d
       mov       rcx,rdx
       call      qword ptr [7FFF5895FAF8]; System.Threading.Monitor.Enter(System.Object)
       mov       rax,[rsp+30]
       mov       rcx,[rax+8]
       mov       r8d,[rax+10]
       mov       [rsp+38],r8d
       cmp       [rcx+8],r8d
       jbe       short M03_L17
       test      r8d,r8d
       jne       short M03_L18
       xor       edx,edx
       mov       [rax+14],edx
M03_L16:
       mov       edx,r8d
       lea       rcx,[rcx+rdx*8+10]
       mov       rdx,r15
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rsp+38]
       inc       ecx
       mov       rax,[rsp+30]
       mov       [rax+10],ecx
       mov       dword ptr [rsp+3C],1
M03_L17:
       mov       rcx,rax
       call      qword ptr [7FFF58676820]; System.Threading.Monitor.Exit(System.Object)
       cmp       dword ptr [rsp+3C],0
       je        short M03_L19
       jmp       short M03_L22
M03_L18:
       jmp       short M03_L16
M03_L19:
       inc       esi
       cmp       [r12+8],esi
       jne       short M03_L20
       xor       esi,esi
M03_L20:
       mov       eax,[rsp+40]
       inc       eax
M03_L21:
       mov       [rsp+40],eax
       cmp       [r12+8],eax
       jg        near ptr M03_L15
       jmp       short M03_L23
M03_L22:
       mov       r12d,1
       jmp       short M03_L24
M03_L23:
       xor       r12d,r12d
M03_L24:
       jmp       near ptr M03_L03
M03_L25:
       test      ebp,ebp
       je        near ptr M03_L04
       mov       rcx,rbx
       call      qword ptr [7FFF58A766A0]
       mov       r15d,eax
       mov       [rsp+44],ebp
       cmp       [rdi],dil
       mov       rcx,rdi
       call      qword ptr [7FFF58A766A0]
       mov       [rsp+20],eax
       mov       rcx,rsi
       mov       r8d,r15d
       mov       r9d,[rsp+44]
       mov       edx,3
       call      qword ptr [7FFF58A766B8]
       test      r12d,r13d
       jne       near ptr M03_L04
       mov       rcx,rbx
       call      qword ptr [7FFF58A766A0]
       mov       ebx,eax
       mov       rcx,rdi
       call      qword ptr [7FFF58A766A0]
       mov       r9d,eax
       test      r13d,r13d
       jne       short M03_L26
       mov       ecx,0FFFFFFFF
       mov       edx,1
       jmp       short M03_L27
M03_L26:
       mov       ecx,r14d
       xor       edx,edx
M03_L27:
       mov       [rsp+20],ecx
       mov       [rsp+28],edx
       mov       rcx,rsi
       mov       edx,ebx
       mov       r8d,ebp
       call      qword ptr [7FFF58A766D0]
       jmp       near ptr M03_L04
M03_L28:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 877
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       push      rbx
       sub       rsp,20
       mov       ebx,ecx
       call      qword ptr [7FFFB6551D20]; Precode of System.Threading.Thread.GetThreadStaticsBase()
       mov       ecx,ebx
       and       ecx,0FFFFFF
       mov       edx,ecx
       mov       r8d,ebx
       sar       r8d,18
       jne       short M04_L01
       cmp       [rax],ecx
       jle       short M04_L03
       mov       rax,[rax+8]
       cmp       [rax],al
       add       edx,0FFFFFFFE
       movsxd    rcx,edx
       mov       rax,[rax+rcx*8+10]
       test      rax,rax
       je        short M04_L03
M04_L00:
       add       rsp,20
       pop       rbx
       ret
M04_L01:
       mov       ecx,ebx
       sar       ecx,18
       cmp       ecx,2
       jne       short M04_L02
       movsxd    rcx,edx
       add       rax,rcx
       jmp       short M04_L00
M04_L02:
       cmp       [rax+4],edx
       jle       short M04_L03
       mov       rcx,[rax+10]
       movsxd    rax,edx
       mov       rcx,[rcx+rax*8]
       test      rcx,rcx
       je        short M04_L03
       mov       rax,[rcx]
       test      rax,rax
       je        short M04_L03
       jmp       short M04_L00
M04_L03:
       mov       ecx,ebx
       lea       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       add       rsp,20
       pop       rbx
       jmp       qword ptr [rax]
; Total bytes of code 130
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-10]
       mov       rdx,rax
       test      dl,1
       jne       short M05_L00
       ret
M05_L00:
       jmp       qword ptr [7FFF5884E940]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```
```assembly
; System.Threading.Monitor.Enter(System.Object)
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       test      rbx,rbx
       je        short M06_L01
       mov       rcx,rbx
       call      qword ptr [7FFFB6551BE0]
       test      eax,eax
       je        short M06_L00
       add       rsp,20
       pop       rbx
       ret
M06_L00:
       mov       rcx,rbx
       lea       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       add       rsp,20
       pop       rbx
       jmp       qword ptr [rax]
M06_L01:
       xor       ecx,ecx
       call      qword ptr [7FFFB654C210]
       int       3
; Total bytes of code 59
```
```assembly
; System.Threading.Monitor.Exit(System.Object)
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       test      rbx,rbx
       je        short M07_L00
       mov       rcx,rbx
       call      00007FFFB831DE90
       test      eax,eax
       jne       short M07_L01
       add       rsp,20
       pop       rbx
       ret
M07_L00:
       xor       ecx,ecx
       call      qword ptr [7FFF58A77270]
       int       3
M07_L01:
       mov       ecx,eax
       mov       rdx,rbx
       add       rsp,20
       pop       rbx
       jmp       qword ptr [7FFF58A76688]
; Total bytes of code 56
```
```assembly
; System.ArgumentOutOfRangeException.ThrowIfNegative[[System.Int32, System.Private.CoreLib]](Int32, System.String)
       sub       rsp,28
       test      ecx,ecx
       jl        short M08_L00
       add       rsp,28
       ret
M08_L00:
       call      qword ptr [7FFFB6561910]
       int       3
; Total bytes of code 20
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M09_L10
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M09_L10
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       ja        short M09_L01
       test      r8b,18
       jne       short M09_L05
       test      r8b,4
       jne       short M09_L06
       test      r8,r8
       je        short M09_L00
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M09_L00
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
M09_L00:
       vzeroupper
       ret
M09_L01:
       cmp       r8,40
       ja        short M09_L07
M09_L02:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       jbe       short M09_L03
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       ja        short M09_L04
M09_L03:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
       jmp       short M09_L00
M09_L04:
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       short M09_L03
M09_L05:
       mov       r8,[rdx]
       mov       [rcx],r8
       mov       rcx,[rax-8]
       mov       [r10-8],rcx
       jmp       short M09_L00
M09_L06:
       mov       edx,[rdx]
       mov       [rcx],edx
       mov       ecx,[rax-4]
       mov       [r10-4],ecx
       jmp       short M09_L00
M09_L07:
       cmp       r8,800
       ja        short M09_L11
       cmp       r8,100
       jb        short M09_L08
       mov       r9,rcx
       and       r9,3F
       neg       r9
       add       r9,40
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rdx,r9
       add       rcx,r9
       sub       r8,r9
M09_L08:
       mov       r9,r8
       shr       r9,6
M09_L09:
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M09_L09
       and       r8,3F
       cmp       r8,10
       ja        near ptr M09_L02
       jmp       near ptr M09_L03
M09_L10:
       cmp       rcx,rdx
       jne       short M09_L11
       cmp       [rdx],dl
       jmp       near ptr M09_L00
M09_L11:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFF586766E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 305
```
```assembly
; System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].InitializeTlsBucketsAndTrimming()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       ecx,1B
       call      qword ptr [7FFFB6546C40]
       mov       rsi,rax
       call      qword ptr [7FFFB653AF40]
       lea       rcx,[rax+10]
       mov       rdx,rsi
       call      qword ptr [7FFFB6538FE8]; CORINFO_HELP_ASSIGN_REF
       mov       rcx,[rbx+8]
       mov       rdx,rsi
       xor       r8d,r8d
       cmp       [rcx],ecx
       call      qword ptr [7FFFB655F880]
       lea       rax,[rbx+18]
       mov       ecx,1
       xchg      cl,[rax]
       movzx     ecx,cl
       test      ecx,ecx
       je        short M10_L01
M10_L00:
       mov       rax,rsi
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M10_L01:
       call      qword ptr [7FFFB653A0A0]
       mov       rdi,rax
       mov       rbp,[rdi+8]
       test      rbp,rbp
       jne       short M10_L02
       call      qword ptr [7FFFB6544E08]
       mov       rbp,rax
       mov       rdx,[rdi]
       mov       rcx,rbp
       call      qword ptr [7FFFB6549990]
       lea       rcx,[rdi+8]
       mov       rdx,rbp
       call      qword ptr [7FFFB6538FE8]; CORINFO_HELP_ASSIGN_REF
M10_L02:
       call      qword ptr [7FFFB6543658]
       mov       rdi,rax
       lea       rcx,[rdi+10]
       mov       rdx,rbp
       call      qword ptr [7FFFB6538FE8]; CORINFO_HELP_ASSIGN_REF
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFFB6554558]
       test      rax,rax
       je        short M10_L04
M10_L03:
       mov       [rsp+20],rax
       mov       rax,[rsp+20]
       mov       [rdi+18],rax
       jmp       short M10_L00
M10_L04:
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFFB6554560]
       jmp       short M10_L03
; Total bytes of code 211
```
```assembly
; System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rbx,rdx
       call      qword ptr [7FFFB653EC68]
       mov       rsi,rax
       mov       rcx,rax
       call      qword ptr [7FFFB6539058]; Precode of System.RuntimeTypeHandle.GetRuntimeTypeFromHandle(IntPtr)
       mov       rdx,rax
       mov       rcx,rbx
       mov       r8d,1
       call      qword ptr [7FFFB654A5E8]
       mov       r8,rax
       test      r8,r8
       je        short M11_L00
       mov       rcx,rsi
       cmp       [r8],rcx
       je        short M11_L00
       mov       rdx,rax
       call      qword ptr [7FFFB6539090]; Precode of System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       mov       r8,rax
M11_L00:
       mov       rax,r8
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 88
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
       push      rbx
       sub       rsp,30
       xor       eax,eax
       mov       [rsp+28],rax
       mov       rbx,rcx
       mov       rcx,rbx
       call      qword ptr [7FFFB6554D78]; Precode of System.Runtime.CompilerServices.InitHelpers.InitClassSlow(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rbx+20]
       mov       rax,[rax-10]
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
       call      qword ptr [7FFFB6539030]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rcx,[rbp-0A8]
       mov       rdx,[rbp-0B0]
       mov       r8,[rbp-0B8]
       call      qword ptr [rax]
       lea       rcx,[rbp-0A0]
       call      qword ptr [7FFFB6539038]; CORINFO_HELP_JIT_PINVOKE_END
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

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.BooleanAndFormattingBenchmarks.Baseline_StringInterp_WithToString()
;         string formatted = $"[{_utf8Str.ToString()}:{_b8True.ToString()}]";
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,88
       vxorps    xmm4,xmm4,xmm4
       vmovdqu32 [rsp+30],zmm4
       vmovdqa   xmmword ptr [rsp+70],xmm4
       xor       eax,eax
       mov       [rsp+80],rax
       mov       rbx,rcx
       mov       rcx,1D0C20002B0
       mov       rcx,[rcx]
       mov       edx,100
       call      qword ptr [7FFF58869838]; System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Rent(Int32)
       mov       [rsp+68],rax
       test      rax,rax
       je        near ptr M00_L12
       lea       rcx,[rax+10]
       mov       edx,[rax+8]
M00_L00:
       mov       [rsp+78],rcx
       mov       [rsp+80],edx
       xor       ecx,ecx
       mov       [rsp+70],ecx
       mov       byte ptr [rsp+74],0
       mov       ecx,[rsp+70]
       cmp       ecx,[rsp+80]
       ja        near ptr M00_L22
       mov       rdx,[rsp+78]
       mov       eax,ecx
       lea       rdx,[rdx+rax*2]
       mov       eax,[rsp+80]
       sub       eax,ecx
       je        near ptr M00_L13
       mov       word ptr [rdx],5B
       mov       ecx,[rsp+70]
       inc       ecx
       mov       [rsp+70],ecx
M00_L01:
       lea       r8,[rbx+60]
       mov       r9,[r8]
       test      r9,r9
       je        near ptr M00_L17
       mov       r9d,[r9+8]
       cmp       r9d,1
       jle       near ptr M00_L17
       lea       esi,[r9-1]
       mov       ecx,esi
       test      ecx,ecx
       je        near ptr M00_L17
       mov       rcx,1D0C2000108
       mov       rdi,[rcx]
       mov       rbp,[r8]
       test      rbp,rbp
       je        near ptr M00_L14
       cmp       r9d,1
       jle       near ptr M00_L14
       add       rbp,10
M00_L02:
       mov       r8d,1
       test      esi,esi
       cmove     rbp,r8
       mov       [rsp+58],rbp
       test      rbp,rbp
       je        near ptr M00_L15
       lea       r8,[rsp+48]
       lea       r9,[rsp+40]
       mov       rcx,rbp
       mov       edx,esi
       call      qword ptr [7FFF5895D800]; System.Text.Unicode.Utf8Utility.GetPointerToFirstInvalidByte(Byte*, Int32, Int32 ByRef, Int32 ByRef)
       mov       r9d,eax
       sub       r9d,ebp
       mov       r14d,r9d
       add       r14d,[rsp+48]
       cmp       r9d,esi
       jne       near ptr M00_L16
M00_L03:
       test      r14d,r14d
       je        short M00_L04
       movsxd    rcx,r14d
       call      qword ptr [7FFF58676670]; System.String.FastAllocateString(IntPtr)
       mov       r15,rax
       cmp       [r15],r15b
       lea       r9,[r15+0C]
       mov       [rsp+50],r9
       mov       r9,[rsp+50]
       mov       [rsp+20],r14d
       mov       rdx,rbp
       mov       r8d,esi
       mov       rcx,rdi
       call      qword ptr [7FFF5877CCF8]; System.Text.UTF8Encoding.GetChars(Byte*, Int32, Char*, Int32)
       xor       ecx,ecx
       mov       [rsp+50],rcx
       mov       rdx,r15
       jmp       short M00_L05
M00_L04:
       mov       rdx,1D0A4310008
M00_L05:
       xor       ecx,ecx
       mov       [rsp+50],rcx
       mov       [rsp+58],rcx
M00_L06:
       cmp       byte ptr [rsp+74],0
       jne       near ptr M00_L18
       test      rdx,rdx
       je        near ptr M00_L18
       mov       r8d,[rsp+70]
       cmp       r8d,[rsp+80]
       ja        near ptr M00_L22
       mov       rcx,[rsp+78]
       mov       eax,r8d
       lea       rcx,[rcx+rax*2]
       mov       eax,[rsp+80]
       sub       eax,r8d
       mov       esi,[rdx+8]
       cmp       esi,eax
       ja        near ptr M00_L18
       mov       r8d,esi
       add       r8,r8
       add       rdx,0C
       call      qword ptr [7FFF58675818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       add       esi,[rsp+70]
       mov       [rsp+70],esi
M00_L07:
       mov       ecx,[rsp+70]
       cmp       ecx,[rsp+80]
       ja        near ptr M00_L22
       mov       rdx,[rsp+78]
       mov       eax,ecx
       lea       rdx,[rdx+rax*2]
       mov       eax,[rsp+80]
       sub       eax,ecx
       je        near ptr M00_L19
       mov       word ptr [rdx],3A
       mov       ecx,[rsp+70]
       inc       ecx
       mov       [rsp+70],ecx
M00_L08:
       mov       rdx,1D0A43101E0
       mov       r8,1D0A43101C0
       cmp       byte ptr [rbx+50],0
       cmove     rdx,r8
       cmp       byte ptr [rsp+74],0
       jne       near ptr M00_L20
       mov       r8d,[rsp+70]
       cmp       r8d,[rsp+80]
       ja        near ptr M00_L22
       mov       rcx,[rsp+78]
       mov       eax,r8d
       lea       rcx,[rcx+rax*2]
       mov       eax,[rsp+80]
       sub       eax,r8d
       mov       ebx,[rdx+8]
       cmp       ebx,eax
       ja        near ptr M00_L20
       mov       r8d,ebx
       add       r8,r8
       add       rdx,0C
       call      qword ptr [7FFF58675818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       add       ebx,[rsp+70]
       mov       [rsp+70],ebx
M00_L09:
       mov       ecx,[rsp+70]
       cmp       ecx,[rsp+80]
       ja        near ptr M00_L22
       mov       rdx,[rsp+78]
       mov       eax,ecx
       lea       rdx,[rdx+rax*2]
       mov       eax,[rsp+80]
       sub       eax,ecx
       je        near ptr M00_L21
       mov       word ptr [rdx],5D
       mov       ecx,[rsp+70]
       inc       ecx
       mov       [rsp+70],ecx
M00_L10:
       mov       ecx,[rsp+70]
       cmp       ecx,[rsp+80]
       ja        near ptr M00_L22
       mov       rax,[rsp+78]
       mov       [rsp+30],rax
       mov       [rsp+38],ecx
       lea       rcx,[rsp+30]
       call      System.String.Ctor(System.ReadOnlySpan`1<Char>)
       mov       rbx,rax
       mov       rdx,[rsp+68]
       xor       ecx,ecx
       mov       [rsp+68],rcx
       vxorps    xmm0,xmm0,xmm0
       vmovdqu   xmmword ptr [rsp+78],xmm0
       mov       [rsp+70],ecx
       test      rdx,rdx
       je        short M00_L11
       mov       rcx,1D0C20002B0
       mov       rcx,[rcx]
       xor       r8d,r8d
       call      qword ptr [7FFF58869840]; System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Return(Char[], Boolean)
M00_L11:
       mov       eax,[rbx+8]
       add       rsp,88
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M00_L12:
       xor       ecx,ecx
       xor       edx,edx
       jmp       near ptr M00_L00
M00_L13:
       lea       rcx,[rsp+60]
       mov       rdx,1D0A4318C30
       call      qword ptr [7FFF589FC5D0]
       jmp       near ptr M00_L01
M00_L14:
       xor       ebp,ebp
       xor       esi,esi
       jmp       near ptr M00_L02
M00_L15:
       mov       ecx,0A
       mov       edx,31
       call      qword ptr [7FFF58A76910]
       int       3
M00_L16:
       mov       rcx,rdi
       mov       rdx,rbp
       mov       r8d,esi
       call      qword ptr [7FFF58A76928]
       add       r14d,eax
       jns       near ptr M00_L03
       call      qword ptr [7FFF58A76940]
       int       3
M00_L17:
       mov       rdx,1D0A4310008
       jmp       near ptr M00_L06
M00_L18:
       lea       rcx,[rsp+60]
       call      qword ptr [7FFF58A76478]
       jmp       near ptr M00_L07
M00_L19:
       lea       rcx,[rsp+60]
       mov       rdx,1D0A4310C68
       call      qword ptr [7FFF589FC5D0]
       jmp       near ptr M00_L08
M00_L20:
       lea       rcx,[rsp+60]
       call      qword ptr [7FFF58A76478]
       jmp       near ptr M00_L09
M00_L21:
       lea       rcx,[rsp+60]
       mov       rdx,1D0A4318C48
       call      qword ptr [7FFF589FC5D0]
       jmp       near ptr M00_L10
M00_L22:
       call      qword ptr [7FFF58847D50]
       int       3
; Total bytes of code 1057
```
```assembly
; System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Rent(Int32)
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,38
       mov       rsi,rcx
       mov       ebx,edx
       mov       rcx,1D0C20002B8
       mov       rdi,[rcx]
       lea       ecx,[rbx-1]
       or        ecx,0F
       xor       ebp,ebp
       lzcnt     ebp,ecx
       xor       ebp,1F
       add       ebp,0FFFFFFFD
       mov       rcx,gs:[58]
       mov       rcx,[rcx+48]
       cmp       dword ptr [rcx+238],3
       jle       short M01_L02
       mov       rcx,[rcx+240]
       mov       rax,[rcx+18]
       test      rax,rax
       je        short M01_L02
M01_L00:
       mov       rcx,[rax+10]
       test      rcx,rcx
       je        short M01_L04
       mov       eax,[rcx+8]
       cmp       eax,ebp
       jbe       short M01_L04
       mov       eax,ebp
       shl       rax,4
       mov       r14,[rcx+rax+10]
       test      r14,r14
       je        short M01_L04
       xor       edx,edx
       mov       [rcx+rax+10],rdx
       cmp       byte ptr [rdi+9D],0
       jne       short M01_L03
M01_L01:
       mov       rax,r14
       add       rsp,38
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L02:
       mov       ecx,3
       call      qword ptr [7FFF58A76508]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       short M01_L00
M01_L03:
       mov       rcx,r14
       call      qword ptr [7FFF58A765C8]
       mov       ebx,eax
       mov       r15d,[r14+8]
       cmp       [rsi],sil
       mov       rcx,rsi
       call      qword ptr [7FFF58A765C8]
       mov       r9d,eax
       mov       [rsp+20],ebp
       mov       edx,ebx
       mov       r8d,r15d
       mov       rcx,rdi
       call      qword ptr [7FFF58A767A8]
       jmp       short M01_L01
M01_L04:
       mov       rcx,[rsi+10]
       cmp       [rcx+8],ebp
       jbe       near ptr M01_L16
       mov       eax,ebp
       mov       rcx,[rcx+rax*8+10]
       test      rcx,rcx
       je        near ptr M01_L15
       mov       r14,[rcx+8]
       mov       rcx,offset MT_System.Threading.ProcessorIdCache
       call      qword ptr [7FFF58675740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       cmp       byte ptr [7FFF585BB0FC],0
       je        short M01_L05
       call      qword ptr [7FFF58A76550]
       mov       ebx,eax
       jmp       short M01_L07
M01_L05:
       mov       ecx,5
       call      qword ptr [7FFF58A76568]
       mov       ebx,[rax+10]
       mov       ecx,5
       call      qword ptr [7FFF58A76568]
       lea       ecx,[rbx-1]
       mov       [rax+10],ecx
       movzx     eax,bx
       test      eax,eax
       jne       short M01_L06
       call      qword ptr [7FFF58A76580]
       mov       ebx,eax
       jmp       short M01_L07
M01_L06:
       sar       ebx,10
M01_L07:
       mov       rcx,offset MT_System.Buffers.SharedArrayPoolStatics
       call      qword ptr [7FFF58675740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       eax,ebx
       xor       edx,edx
       div       dword ptr [7FFF585BB0F0]
       mov       ebx,edx
       xor       r15d,r15d
       jmp       short M01_L11
M01_L08:
       cmp       ebx,[r14+8]
       jae       near ptr M01_L21
       mov       ecx,ebx
       mov       r13,[r14+rcx*8+10]
       cmp       [r13],r13b
       xor       r12d,r12d
       mov       rcx,r13
       call      qword ptr [7FFF5895FAF8]; System.Threading.Monitor.Enter(System.Object)
       mov       rcx,[r13+8]
       mov       eax,[r13+10]
       dec       eax
       cmp       [rcx+8],eax
       jbe       short M01_L09
       mov       edx,eax
       mov       r12,[rcx+rdx*8+10]
       mov       edx,eax
       xor       r8d,r8d
       mov       [rcx+rdx*8+10],r8
       mov       [r13+10],eax
M01_L09:
       mov       rcx,r13
       call      qword ptr [7FFF58676820]; System.Threading.Monitor.Exit(System.Object)
       test      r12,r12
       jne       short M01_L12
       inc       ebx
       cmp       [r14+8],ebx
       jne       short M01_L10
       xor       ebx,ebx
M01_L10:
       inc       r15d
M01_L11:
       cmp       [r14+8],r15d
       jg        short M01_L08
       jmp       short M01_L13
M01_L12:
       mov       r14,r12
       jmp       short M01_L14
M01_L13:
       xor       r14d,r14d
M01_L14:
       test      r14,r14
       je        short M01_L15
       cmp       byte ptr [rdi+9D],0
       je        near ptr M01_L01
       mov       rcx,r14
       call      qword ptr [7FFF58A765C8]
       mov       ebx,eax
       mov       r15d,[r14+8]
       mov       rcx,rsi
       call      qword ptr [7FFF58A765C8]
       mov       r9d,eax
       mov       [rsp+20],ebp
       mov       edx,ebx
       mov       r8d,r15d
       mov       rcx,rdi
       call      qword ptr [7FFF58A767A8]
       jmp       near ptr M01_L01
M01_L15:
       mov       ecx,10
       shlx      ebx,ecx,ebp
       jmp       short M01_L18
M01_L16:
       test      ebx,ebx
       jne       short M01_L17
       mov       rcx,offset MT_System.Array+EmptyArray<System.Char>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,1D0C2001348
       mov       rax,[rax]
       add       rsp,38
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L17:
       mov       ecx,ebx
       mov       rdx,1D0A4311AF8
       call      qword ptr [7FFF5895C630]; System.ArgumentOutOfRangeException.ThrowIfNegative[[System.Int32, System.Private.CoreLib]](Int32, System.String)
M01_L18:
       cmp       ebx,400
       jge       short M01_L19
       movsxd    rdx,ebx
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r14,rax
       jmp       short M01_L20
M01_L19:
       mov       ecx,ebx
       xor       edx,edx
       call      qword ptr [7FFF58A76760]
       mov       r14,rax
M01_L20:
       cmp       byte ptr [rdi+9D],0
       je        near ptr M01_L01
       cmp       [r14],r14b
       mov       rcx,r14
       call      qword ptr [7FFF58A765C8]
       mov       ebx,eax
       mov       r15d,[r14+8]
       mov       rcx,rsi
       call      qword ptr [7FFF58A765C8]
       mov       r9d,eax
       mov       dword ptr [rsp+20],0FFFFFFFF
       mov       edx,ebx
       mov       r8d,r15d
       mov       rcx,rdi
       call      qword ptr [7FFF58A767A8]
       mov       r15d,[r14+8]
       mov       rcx,rsi
       call      qword ptr [7FFF58A765C8]
       mov       r9d,eax
       mov       rcx,[rsi+10]
       mov       edx,1
       mov       r8d,2
       cmp       [rcx+8],ebp
       cmovg     edx,r8d
       mov       dword ptr [rsp+20],0FFFFFFFF
       mov       [rsp+28],edx
       mov       rcx,rdi
       mov       edx,ebx
       mov       r8d,r15d
       call      qword ptr [7FFF58A767C0]
       jmp       near ptr M01_L01
M01_L21:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 816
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
       jb        near ptr M02_L17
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
       jne       near ptr M02_L21
       add       rax,8
       add       r10,0FFFFFFFFFFFFFFF8
       cmp       r10,8
       jae       short M02_L03
M02_L04:
       test      r10b,4
       je        short M02_L05
       mov       r11d,[rax]
       test      r11d,80808080
       jne       near ptr M02_L22
       add       rax,4
M02_L05:
       test      r10b,2
       je        short M02_L06
       movzx     r11d,word ptr [rax]
       test      r11d,80808080
       jne       near ptr M02_L22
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
       je        near ptr M02_L31
       xor       eax,eax
       xor       r10d,r10d
       cmp       edx,4
       jl        near ptr M02_L47
       lea       rdx,[rcx+rdx-4]
       cmp       rcx,rdx
       ja        near ptr M02_L16
M02_L08:
       mov       r11d,[rcx]
M02_L09:
       test      r11d,80808080
       je        near ptr M02_L32
M02_L10:
       and       r11d,80808080
       tzcnt     r11d,r11d
       shr       r11d,3
       add       rcx,r11
       cmp       rdx,rcx
       jb        near ptr M02_L16
M02_L11:
       mov       r11d,[rcx]
       add       r11d,0FFFF7F40
       test      r11d,0C0E0
       jne       near ptr M02_L35
M02_L12:
       cmp       r11b,2
       jb        near ptr M02_L28
       mov       ebx,r11d
       and       ebx,0C0FF0000
       add       ebx,7F3E0000
       cmp       ebx,1D0000
       ja        short M02_L14
M02_L13:
       add       rcx,4
       add       eax,0FFFFFFFE
       cmp       rcx,rdx
       ja        short M02_L16
       mov       r11d,[rcx]
       mov       ebx,r11d
       and       ebx,0C0FF
       add       ebx,0FFFF7F3E
       cmp       ebx,1D
       ja        near ptr M02_L09
       mov       ebx,r11d
       and       ebx,0C0FF0000
       add       ebx,7F3E0000
       cmp       ebx,1D0000
       jbe       short M02_L13
M02_L14:
       dec       eax
       test      r11d,800000
       jne       near ptr M02_L25
       test      r11d,r11d
       jge       near ptr M02_L24
       add       rcx,3
       cmp       rcx,rdx
       jbe       near ptr M02_L23
M02_L15:
       cmp       rcx,rdx
       jbe       near ptr M02_L08
M02_L16:
       sub       rdx,rcx
       add       rdx,4
       jmp       near ptr M02_L27
M02_L17:
       cmp       r10,40
       jae       short M02_L19
       cmp       r10,20
       jb        near ptr M02_L02
       vmovups   xmm0,[rax]
       vptest    xmm0,xmmword ptr [7FFF586EEFF0]
       jne       near ptr M02_L02
       lea       rbx,[r11+r10-10]
       lea       rax,[r11+10]
       and       rax,0FFFFFFFFFFFFFFF0
       vmovdqa   xmm0,xmmword ptr [rax]
       vptest    xmm0,xmmword ptr [7FFF586EEFF0]
       jne       near ptr M02_L01
M02_L18:
       add       rax,10
       cmp       rax,rbx
       ja        near ptr M02_L01
       vmovdqa   xmm0,xmmword ptr [rax]
       vptest    xmm0,xmmword ptr [7FFF586EEFF0]
       jne       near ptr M02_L01
       jmp       short M02_L18
M02_L19:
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
M02_L20:
       add       rax,20
       cmp       rax,rbx
       ja        near ptr M02_L01
       vmovdqa   ymm0,ymmword ptr [rax]
       vpmovmskb r11d,ymm0
       test      r11d,r11d
       jne       near ptr M02_L01
       jmp       short M02_L20
M02_L21:
       test      r11d,80808080
       je        short M02_L30
M02_L22:
       and       r11d,80808080
       xor       r10d,r10d
       tzcnt     r10d,r11d
       shr       r10d,3
       add       rax,r10
       jmp       near ptr M02_L07
M02_L23:
       mov       r11d,[rcx]
       add       r11d,0FFFF7F40
       test      r11d,0C0E0
       jne       near ptr M02_L35
       jmp       near ptr M02_L12
M02_L24:
       add       rcx,4
       jmp       near ptr M02_L15
M02_L25:
       add       rcx,2
       jmp       near ptr M02_L15
M02_L26:
       movzx     r11d,byte ptr [rcx]
       cmp       r11d,80
       jae       near ptr M02_L48
       inc       rcx
       dec       rdx
M02_L27:
       test      rdx,rdx
       jne       short M02_L26
M02_L28:
       mov       [r8],eax
       mov       [r9],r10d
M02_L29:
       mov       rax,rcx
       vzeroupper
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M02_L30:
       mov       r11d,ebx
       add       rax,4
       jmp       short M02_L22
M02_L31:
       xor       eax,eax
       mov       [r8],eax
       mov       [r9],eax
       jmp       short M02_L29
M02_L32:
       add       rcx,4
       mov       r11,rdx
       sub       r11,rcx
       cmp       r11,10
       jl        near ptr M02_L15
       mov       r11d,[rcx]
       test      r11d,80808080
       jne       near ptr M02_L10
       add       rcx,4
       and       rcx,0FFFFFFFFFFFFFFFC
       lea       r11,[rdx-0C]
M02_L33:
       vmovups   xmm0,[rcx]
       vpmovmskb ebx,xmm0
       test      ebx,ebx
       jne       short M02_L34
       add       rcx,10
       cmp       rcx,r11
       jbe       short M02_L33
       jmp       near ptr M02_L15
M02_L34:
       xor       r11d,r11d
       tzcnt     r11d,ebx
       add       rcx,r11
       cmp       rcx,rdx
       ja        near ptr M02_L16
       jmp       near ptr M02_L11
M02_L35:
       add       r11d,0FF7FFFE0
       test      r11d,0C0C0F0
       jne       near ptr M02_L46
       jmp       near ptr M02_L44
M02_L36:
       lea       ebx,[r11-200D]
       test      ebx,200F
       je        near ptr M02_L28
M02_L37:
       sar       r11d,1F
       movsxd    r11,r11d
       lea       rcx,[rcx+r11+4]
       add       eax,0FFFFFFFE
M02_L38:
       mov       r11,rdx
       sub       r11,rcx
       cmp       r11,5
       jl        near ptr M02_L43
       mov       r11,[rcx]
       mov       ebx,r11d
       mov       rsi,0C0F0C0C0F0C0C0F0
       and       rsi,r11
       mov       rdi,80E08080E08080E0
       cmp       rsi,rdi
       jne       near ptr M02_L40
       cmp       byte ptr [rcx+8],0C0
       jge       near ptr M02_L40
       test      r11d,200F
       je        near ptr M02_L28
       lea       esi,[r11-200D]
       test      esi,200F
       je        near ptr M02_L28
       shr       r11,18
       test      r11d,200F
       je        short M02_L39
       mov       ebp,ebx
       mov       rbx,r11
       mov       r11d,ebp
       lea       esi,[rbx-200D]
       test      esi,200F
       je        near ptr M02_L37
       shr       rbx,18
       test      ebx,200F
       je        near ptr M02_L37
       add       ebx,0FFFFDFF3
       test      ebx,200F
       je        near ptr M02_L37
       add       rcx,9
       add       eax,0FFFFFFFA
       jmp       near ptr M02_L38
M02_L39:
       mov       r11d,ebx
       jmp       near ptr M02_L37
M02_L40:
       mov       rsi,0C0C0F0C0C0F0
       and       rsi,r11
       mov       rdi,8080E08080E0
       cmp       rsi,rdi
       jne       short M02_L42
       test      r11d,200F
       je        near ptr M02_L28
       lea       esi,[r11-200D]
       test      esi,200F
       je        near ptr M02_L28
       shr       r11,18
       test      r11d,200F
       je        short M02_L41
       mov       ebp,ebx
       mov       rbx,r11
       mov       r11d,ebp
       add       ebx,0FFFFDFF3
       test      ebx,200F
       je        near ptr M02_L37
       jmp       short M02_L45
M02_L41:
       mov       r11d,ebx
       jmp       near ptr M02_L37
M02_L42:
       lea       r11d,[rbx-8080E0]
       test      r11d,0C0C0F0
       mov       r11d,ebx
       je        short M02_L44
       jmp       near ptr M02_L09
M02_L43:
       cmp       rcx,rdx
       ja        near ptr M02_L16
       mov       ebx,[rcx]
       lea       r11d,[rbx-8080E0]
       test      r11d,0C0C0F0
       mov       r11d,ebx
       jne       near ptr M02_L09
M02_L44:
       test      r11d,200F
       je        near ptr M02_L28
       jmp       near ptr M02_L36
M02_L45:
       add       rcx,6
       add       eax,0FFFFFFFC
       jmp       near ptr M02_L15
M02_L46:
       and       r11d,0C0C0FFFF
       cmp       r11d,80003FFF
       jg        near ptr M02_L28
       ror       r11d,8
       add       r11d,0EF7FFFF0
       cmp       r11d,3FFFFFF
       ja        near ptr M02_L28
       add       rcx,4
       add       eax,0FFFFFFFE
       dec       r10d
       jmp       near ptr M02_L15
M02_L47:
       mov       edx,edx
       test      rdx,rdx
       jne       near ptr M02_L26
       jmp       near ptr M02_L28
M02_L48:
       cmp       rdx,2
       jb        near ptr M02_L28
       movzx     ebx,byte ptr [rcx+1]
       cmp       r11d,0E0
       jae       short M02_L49
       cmp       r11d,0C2
       jb        near ptr M02_L28
       add       ebx,0FFFFFF80
       movzx     r11d,bl
       cmp       r11d,3F
       jg        near ptr M02_L28
       add       rcx,2
       dec       eax
       add       rdx,0FFFFFFFFFFFFFFFE
       jmp       near ptr M02_L27
M02_L49:
       cmp       rdx,3
       jb        near ptr M02_L28
       cmp       r11d,0F0
       jae       near ptr M02_L28
       cmp       r11d,0E0
       jne       short M02_L50
       lea       r11d,[rbx-0A0]
       cmp       r11d,1F
       jbe       short M02_L52
       jmp       near ptr M02_L28
M02_L50:
       cmp       r11d,0ED
       jne       short M02_L51
       lea       r11d,[rbx-80]
       cmp       r11d,1F
       jbe       short M02_L52
       jmp       near ptr M02_L28
M02_L51:
       lea       r11d,[rbx-80]
       movzx     r11d,r11b
       cmp       r11d,3F
       jg        near ptr M02_L28
M02_L52:
       cmp       byte ptr [rcx+2],0C0
       jge       near ptr M02_L28
       add       rcx,3
       add       eax,0FFFFFFFE
       add       rdx,0FFFFFFFFFFFFFFFD
       jmp       near ptr M02_L27
; Total bytes of code 1628
```
```assembly
; System.String.FastAllocateString(IntPtr)
       mov       rdx,rcx
       mov       rcx,offset MT_System.String
       jmp       near ptr 00007FFFB83150F0
; Total bytes of code 18
```
```assembly
; System.Text.UTF8Encoding.GetChars(Byte*, Int32, Char*, Int32)
       push      rbp
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,58
       lea       rbp,[rsp+80]
       mov       r14,rcx
       mov       rbx,rdx
       mov       esi,r8d
       mov       rdi,r9
       mov       r15d,[rbp+30]
       test      rbx,rbx
       je        short M04_L01
       test      rdi,rdi
       je        short M04_L03
       mov       ecx,esi
       or        ecx,r15d
       jl        short M04_L04
       cmp       [r14],r14b
       lea       rcx,[rbp-30]
       mov       [rsp+20],rcx
       lea       rcx,[rbp-38]
       mov       [rsp+28],rcx
       mov       rcx,rbx
       mov       edx,esi
       mov       r8,rdi
       mov       r9d,r15d
       call      qword ptr [7FFF58844E70]; System.Text.Unicode.Utf8Utility.TranscodeToUtf16(Byte*, Int32, Char*, Int32, Byte* ByRef, Char* ByRef)
       mov       ecx,[rbp-30]
       sub       ecx,ebx
       mov       rax,[rbp-38]
       sub       rax,rdi
       mov       rdx,rax
       shr       rdx,3F
       add       rax,rdx
       sar       rax,1
       cmp       ecx,esi
       jne       short M04_L05
M04_L00:
       add       rsp,58
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       pop       rbp
       ret
M04_L01:
       mov       ecx,0A
M04_L02:
       mov       edx,31
       call      qword ptr [7FFF58A76910]
       int       3
M04_L03:
       mov       ecx,0E
       jmp       short M04_L02
M04_L04:
       mov       ecx,0C
       mov       edx,10
       test      esi,esi
       cmovge    ecx,edx
       mov       edx,0D
       call      qword ptr [7FFF589F59B0]
       int       3
M04_L05:
       mov       [rsp+20],r15d
       mov       [rsp+28],ecx
       mov       [rsp+30],eax
       mov       dword ptr [rsp+38],1
       mov       rcx,r14
       mov       rdx,rbx
       mov       r8d,esi
       mov       r9,rdi
       call      qword ptr [7FFF58A76958]
       jmp       short M04_L00
; Total bytes of code 225
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M05_L10
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M05_L10
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       ja        short M05_L02
       test      r8b,18
       jne       short M05_L01
       test      r8b,4
       jne       short M05_L06
       test      r8,r8
       je        short M05_L00
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M05_L00
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
M05_L00:
       vzeroupper
       ret
M05_L01:
       mov       r8,[rdx]
       mov       [rcx],r8
       mov       rcx,[rax-8]
       mov       [r10-8],rcx
       jmp       short M05_L00
M05_L02:
       cmp       r8,40
       ja        short M05_L07
M05_L03:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       jbe       short M05_L04
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       ja        short M05_L05
M05_L04:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
       jmp       short M05_L00
M05_L05:
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       short M05_L04
M05_L06:
       mov       edx,[rdx]
       mov       [rcx],edx
       mov       ecx,[rax-4]
       mov       [r10-4],ecx
       jmp       short M05_L00
M05_L07:
       cmp       r8,800
       ja        short M05_L11
       cmp       r8,100
       jb        short M05_L08
       mov       r9,rcx
       and       r9,3F
       neg       r9
       add       r9,40
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rdx,r9
       add       rcx,r9
       sub       r8,r9
M05_L08:
       mov       r9,r8
       shr       r9,6
M05_L09:
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M05_L09
       and       r8,3F
       cmp       r8,10
       ja        near ptr M05_L03
       jmp       near ptr M05_L04
M05_L10:
       cmp       rcx,rdx
       jne       short M05_L11
       cmp       [rdx],dl
       jmp       near ptr M05_L00
M05_L11:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFF586766E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 305
```
```assembly
; System.String.Ctor(System.ReadOnlySpan`1<Char>)
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rbx,[rcx]
       mov       esi,[rcx+8]
       test      esi,esi
       je        short M06_L00
       mov       edx,esi
       mov       rcx,offset MT_System.String
       call      00007FFFB83150F0
       mov       rdi,rax
       cmp       [rdi],dil
       lea       rcx,[rdi+0C]
       mov       r8d,esi
       add       r8,r8
       mov       rdx,rbx
       call      qword ptr [7FFF58675818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rdi
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M06_L00:
       mov       rax,1D0A4310008
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 88
```
```assembly
; System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Return(Char[], Boolean)
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,48
       mov       rdi,rcx
       mov       rbx,rdx
       mov       esi,r8d
       test      rbx,rbx
       je        near ptr M07_L05
       mov       ebp,[rbx+8]
       lea       ecx,[rbp-1]
       or        ecx,0F
       xor       r14d,r14d
       lzcnt     r14d,ecx
       xor       r14d,1F
       add       r14d,0FFFFFFFD
       mov       rcx,gs:[58]
       mov       rcx,[rcx+48]
       cmp       dword ptr [rcx+238],3
       jle       near ptr M07_L06
       mov       rcx,[rcx+240]
       mov       rax,[rcx+18]
       test      rax,rax
       je        near ptr M07_L06
M07_L00:
       mov       r15,[rax+10]
       test      r15,r15
       je        near ptr M07_L07
M07_L01:
       xor       r13d,r13d
       mov       r12d,1
       cmp       [r15+8],r14d
       jbe       short M07_L03
       mov       r13d,1
       test      sil,sil
       jne       near ptr M07_L08
M07_L02:
       mov       ecx,10
       shlx      ecx,ecx,r14d
       cmp       ebp,ecx
       jne       near ptr M07_L09
       mov       ecx,r14d
       shl       rcx,4
       lea       rsi,[r15+rcx+10]
       mov       r15,[rsi]
       mov       rcx,rsi
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       [rsi+8],ecx
       test      r15,r15
       jne       near ptr M07_L10
M07_L03:
       mov       rcx,1D0C20002B8
       mov       rsi,[rcx]
       cmp       byte ptr [rsi+9D],0
       jne       near ptr M07_L25
M07_L04:
       add       rsp,48
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M07_L05:
       mov       ecx,2
       call      qword ptr [7FFF5867FD38]
       int       3
M07_L06:
       mov       ecx,3
       call      qword ptr [7FFF58A76508]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       near ptr M07_L00
M07_L07:
       mov       rcx,rdi
       call      qword ptr [7FFF58845EF0]; System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].InitializeTlsBucketsAndTrimming()
       mov       r15,rax
       jmp       near ptr M07_L01
M07_L08:
       mov       rcx,rbx
       call      qword ptr [7FFF58A76628]
       jmp       near ptr M07_L02
M07_L09:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       call      qword ptr [7FFF58A76520]
       mov       rbx,rax
       mov       ecx,29B
       mov       rdx,7FFF585B4000
       call      qword ptr [7FFF5867F210]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rbp
       call      qword ptr [7FFF5895C018]
       mov       rcx,rbp
       call      CORINFO_HELP_THROW
       int       3
M07_L10:
       mov       rcx,[rdi+10]
       cmp       r14d,[rcx+8]
       jae       near ptr M07_L28
       mov       edx,r14d
       mov       rax,[rcx+rdx*8+10]
       test      rax,rax
       jne       short M07_L11
       mov       rcx,rdi
       mov       edx,r14d
       call      qword ptr [7FFF58A76538]
M07_L11:
       mov       r12,[rax+8]
       mov       rcx,offset MT_System.Threading.ProcessorIdCache
       call      qword ptr [7FFF58675740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       cmp       byte ptr [7FFF585BB0FC],0
       je        short M07_L12
       call      qword ptr [7FFF58A76550]
       mov       esi,eax
       jmp       short M07_L14
M07_L12:
       mov       ecx,5
       call      qword ptr [7FFF58A76568]
       mov       esi,[rax+10]
       mov       ecx,5
       call      qword ptr [7FFF58A76568]
       lea       ecx,[rsi-1]
       mov       [rax+10],ecx
       movzx     eax,si
       test      eax,eax
       jne       short M07_L13
       call      qword ptr [7FFF58A76580]
       mov       esi,eax
       jmp       short M07_L14
M07_L13:
       sar       esi,10
M07_L14:
       mov       rcx,offset MT_System.Buffers.SharedArrayPoolStatics
       call      qword ptr [7FFF58675740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       eax,esi
       xor       edx,edx
       div       dword ptr [7FFF585BB0F0]
       mov       esi,edx
       xor       eax,eax
       jmp       near ptr M07_L21
M07_L15:
       cmp       esi,[r12+8]
       jae       near ptr M07_L28
       mov       ecx,esi
       mov       rdx,[r12+rcx*8+10]
       mov       [rsp+30],rdx
       cmp       [rdx],dl
       xor       r8d,r8d
       mov       [rsp+3C],r8d
       mov       rcx,rdx
       call      qword ptr [7FFF5895FAF8]; System.Threading.Monitor.Enter(System.Object)
       mov       rax,[rsp+30]
       mov       rcx,[rax+8]
       mov       r8d,[rax+10]
       mov       [rsp+38],r8d
       cmp       [rcx+8],r8d
       jbe       short M07_L17
       test      r8d,r8d
       jne       short M07_L18
       xor       edx,edx
       mov       [rax+14],edx
M07_L16:
       mov       edx,r8d
       lea       rcx,[rcx+rdx*8+10]
       mov       rdx,r15
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rsp+38]
       inc       ecx
       mov       rax,[rsp+30]
       mov       [rax+10],ecx
       mov       dword ptr [rsp+3C],1
M07_L17:
       mov       rcx,rax
       call      qword ptr [7FFF58676820]; System.Threading.Monitor.Exit(System.Object)
       cmp       dword ptr [rsp+3C],0
       je        short M07_L19
       jmp       short M07_L22
M07_L18:
       jmp       short M07_L16
M07_L19:
       inc       esi
       cmp       [r12+8],esi
       jne       short M07_L20
       xor       esi,esi
M07_L20:
       mov       eax,[rsp+40]
       inc       eax
M07_L21:
       mov       [rsp+40],eax
       cmp       [r12+8],eax
       jg        near ptr M07_L15
       jmp       short M07_L23
M07_L22:
       mov       r12d,1
       jmp       short M07_L24
M07_L23:
       xor       r12d,r12d
M07_L24:
       jmp       near ptr M07_L03
M07_L25:
       test      ebp,ebp
       je        near ptr M07_L04
       mov       rcx,rbx
       call      qword ptr [7FFF58A765C8]
       mov       r15d,eax
       mov       [rsp+44],ebp
       cmp       [rdi],dil
       mov       rcx,rdi
       call      qword ptr [7FFF58A765C8]
       mov       [rsp+20],eax
       mov       rcx,rsi
       mov       r8d,r15d
       mov       r9d,[rsp+44]
       mov       edx,3
       call      qword ptr [7FFF58A765E0]
       test      r12d,r13d
       jne       near ptr M07_L04
       mov       rcx,rbx
       call      qword ptr [7FFF58A765C8]
       mov       ebx,eax
       mov       rcx,rdi
       call      qword ptr [7FFF58A765C8]
       mov       r9d,eax
       test      r13d,r13d
       jne       short M07_L26
       mov       ecx,0FFFFFFFF
       mov       edx,1
       jmp       short M07_L27
M07_L26:
       mov       ecx,r14d
       xor       edx,edx
M07_L27:
       mov       [rsp+20],ecx
       mov       [rsp+28],edx
       mov       rcx,rsi
       mov       edx,ebx
       mov       r8d,ebp
       call      qword ptr [7FFF58A765F8]
       jmp       near ptr M07_L04
M07_L28:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 877
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       push      rbx
       sub       rsp,20
       mov       ebx,ecx
       call      qword ptr [7FFFB6551D20]; Precode of System.Threading.Thread.GetThreadStaticsBase()
       mov       ecx,ebx
       and       ecx,0FFFFFF
       mov       edx,ecx
       mov       r8d,ebx
       sar       r8d,18
       jne       short M08_L01
       cmp       [rax],ecx
       jle       short M08_L03
       mov       rax,[rax+8]
       cmp       [rax],al
       add       edx,0FFFFFFFE
       movsxd    rcx,edx
       mov       rax,[rax+rcx*8+10]
       test      rax,rax
       je        short M08_L03
M08_L00:
       add       rsp,20
       pop       rbx
       ret
M08_L01:
       mov       ecx,ebx
       sar       ecx,18
       cmp       ecx,2
       jne       short M08_L02
       movsxd    rcx,edx
       add       rax,rcx
       jmp       short M08_L00
M08_L02:
       cmp       [rax+4],edx
       jle       short M08_L03
       mov       rcx,[rax+10]
       movsxd    rax,edx
       mov       rcx,[rcx+rax*8]
       test      rcx,rcx
       je        short M08_L03
       mov       rax,[rcx]
       test      rax,rax
       je        short M08_L03
       jmp       short M08_L00
M08_L03:
       mov       ecx,ebx
       lea       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       add       rsp,20
       pop       rbx
       jmp       qword ptr [rax]
; Total bytes of code 130
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-10]
       mov       rdx,rax
       test      dl,1
       jne       short M09_L00
       ret
M09_L00:
       jmp       qword ptr [7FFF5884E940]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```
```assembly
; System.Threading.Monitor.Enter(System.Object)
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       test      rbx,rbx
       je        short M10_L01
       mov       rcx,rbx
       call      qword ptr [7FFFB6551BE0]
       test      eax,eax
       je        short M10_L00
       add       rsp,20
       pop       rbx
       ret
M10_L00:
       mov       rcx,rbx
       lea       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       add       rsp,20
       pop       rbx
       jmp       qword ptr [rax]
M10_L01:
       xor       ecx,ecx
       call      qword ptr [7FFFB654C210]
       int       3
; Total bytes of code 59
```
```assembly
; System.Threading.Monitor.Exit(System.Object)
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       test      rbx,rbx
       je        short M11_L00
       mov       rcx,rbx
       call      00007FFFB831DE90
       test      eax,eax
       jne       short M11_L01
       add       rsp,20
       pop       rbx
       ret
M11_L00:
       xor       ecx,ecx
       call      qword ptr [7FFF58A77258]
       int       3
M11_L01:
       mov       ecx,eax
       mov       rdx,rbx
       add       rsp,20
       pop       rbx
       jmp       qword ptr [7FFF58A765B0]
; Total bytes of code 56
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M12_L00
       ret
M12_L00:
       jmp       qword ptr [7FFF58675C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```
```assembly
; System.ArgumentOutOfRangeException.ThrowIfNegative[[System.Int32, System.Private.CoreLib]](Int32, System.String)
       sub       rsp,28
       test      ecx,ecx
       jl        short M13_L00
       add       rsp,28
       ret
M13_L00:
       call      qword ptr [7FFFB6561910]
       int       3
; Total bytes of code 20
```
```assembly
; System.Text.Unicode.Utf8Utility.TranscodeToUtf16(Byte*, Int32, Char*, Int32, Byte* ByRef, Char* ByRef)
       push      rsi
       push      rbx
       cmp       edx,r9d
       mov       eax,r9d
       cmovle    eax,edx
       xor       r10d,r10d
       cmp       rax,10
       jb        short M14_L01
       cmp       rax,40
       jae       near ptr M14_L37
       cmp       rax,20
       jae       near ptr M14_L41
       lea       r11,[rax-10]
       vmovups   xmm0,[rcx]
       vptest    xmm0,xmmword ptr [7FFF586EFE20]
       jne       short M14_L01
       vpmovzxbw xmm1,xmm0
       vpsrldq   xmm0,xmm0,8
       vpmovzxbw xmm0,xmm0
       vmovups   [r8],xmm1
       vmovups   [r8+10],xmm0
       lea       rbx,[r8+20]
       test      bl,1
       jne       near ptr M14_L45
       and       rbx,0FFFFFFFFFFFFFFF0
       mov       r10,rbx
       sub       r10,r8
       shr       r10,1
M14_L00:
       cmp       r10,r11
       jbe       near ptr M14_L15
M14_L01:
       sub       rax,r10
       cmp       rax,4
       jb        near ptr M14_L16
       lea       r11,[r10+rax-4]
       mov       ebx,[rcx+r10]
       test      ebx,80808080
       jne       short M14_L03
M14_L02:
       lea       rsi,[r8+r10*2]
       vmovd     xmm0,ebx
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [rsi],xmm0
       add       r10,4
       cmp       r10,r11
       ja        near ptr M14_L16
       mov       ebx,[rcx+r10]
       test      ebx,80808080
       je        short M14_L02
M14_L03:
       movzx     eax,bl
       test      al,80
       jne       short M14_L05
M14_L04:
       movzx     eax,bl
       mov       [r8+r10*2],ax
       inc       r10
       shr       ebx,8
       movzx     eax,bl
       test      al,80
       je        short M14_L04
M14_L05:
       add       rcx,r10
       lea       r8,[r8+r10*2]
       cmp       r10d,edx
       je        near ptr M14_L48
       sub       edx,r10d
       sub       r9d,r10d
       cmp       edx,4
       jl        near ptr M14_L31
       mov       edx,edx
       lea       rdx,[rcx+rdx-4]
M14_L06:
       mov       eax,[rcx]
M14_L07:
       test      eax,80808080
       je        near ptr M14_L49
M14_L08:
       test      al,80
       jne       short M14_L12
       cmp       r9d,3
       jl        near ptr M14_L19
       mov       r10d,1
       movzx     r11d,al
       mov       [r8],r11w
       test      eax,8000
       je        near ptr M14_L18
M14_L09:
       add       rcx,r10
       lea       r8,[r8+r10*2]
       sub       r9d,r10d
M14_L10:
       cmp       rcx,rdx
       ja        near ptr M14_L28
M14_L11:
       mov       eax,[rcx]
M14_L12:
       lea       r10d,[rax-80C0]
       test      r10d,0C0E0
       jne       near ptr M14_L23
       cmp       al,0C2
       jb        near ptr M14_L63
       mov       r10d,eax
       and       r10d,0C0FF0000
       add       r10d,7F3E0000
       cmp       r10d,1D0000
       ja        short M14_L14
M14_L13:
       cmp       r9d,2
       jl        near ptr M14_L28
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
       ja        near ptr M14_L28
       mov       eax,[rcx]
       mov       r10d,eax
       and       r10d,0C0FF
       add       r10d,0FFFF7F3E
       cmp       r10d,1D
       ja        near ptr M14_L07
       mov       r10d,eax
       and       r10d,0C0FF0000
       add       r10d,7F3E0000
       cmp       r10d,1D0000
       jbe       short M14_L13
M14_L14:
       mov       r10d,eax
       shr       r10d,8
       movzx     r10d,r10b
       movzx     r11d,al
       shl       r11d,6
       lea       r10d,[r10+r11-3080]
       test      eax,800000
       jne       near ptr M14_L22
       test      eax,eax
       jge       near ptr M14_L35
       cmp       r9d,2
       jl        near ptr M14_L28
       mov       [r8],r10w
       shr       eax,10
       movzx     r10d,al
       mov       [r8+2],r10w
       add       rcx,3
       add       r8,4
       add       r9d,0FFFFFFFE
       cmp       rdx,rcx
       jb        near ptr M14_L28
       jmp       near ptr M14_L11
M14_L15:
       vmovups   xmm0,[rcx+r10]
       vptest    xmm0,xmmword ptr [7FFF586EFE20]
       jne       near ptr M14_L01
       vpmovzxbw xmm1,xmm0
       vpsrldq   xmm0,xmm0,8
       vpmovzxbw xmm0,xmm0
       vmovups   [rbx],xmm1
       vmovups   [rbx+10],xmm0
       add       r10,10
       add       rbx,20
       cmp       r10,r11
       jbe       short M14_L15
       jmp       near ptr M14_L01
M14_L16:
       test      al,2
       jne       near ptr M14_L46
M14_L17:
       test      al,1
       je        near ptr M14_L05
       jmp       near ptr M14_L47
M14_L18:
       mov       r10d,2
       mov       r11d,eax
       shr       r11d,8
       movzx     ebx,r11b
       mov       [r8+2],bx
       test      eax,800000
       jne       near ptr M14_L09
       mov       r10d,3
       shr       r11d,8
       movzx     eax,r11b
       mov       [r8+4],ax
       jmp       near ptr M14_L09
M14_L19:
       test      r9d,r9d
       je        short M14_L20
       inc       rcx
       mov       r10,r8
       lea       r8,[r10+2]
       movzx     r11d,al
       mov       [r10],r11w
       dec       r9d
       test      eax,8000
       jne       near ptr M14_L10
       test      r9d,r9d
       je        short M14_L20
       inc       rcx
       mov       r9d,eax
       shr       r9d,8
       mov       r10,r8
       lea       r8,[r10+2]
       movzx     r9d,r9b
       mov       [r10],r9w
       test      eax,800000
       jne       short M14_L21
M14_L20:
       mov       eax,1
       jmp       near ptr M14_L33
M14_L21:
       xor       r9d,r9d
       jmp       near ptr M14_L10
M14_L22:
       test      r9d,r9d
       je        near ptr M14_L28
       mov       [r8],r10w
       add       rcx,2
       add       r8,2
       dec       r9d
       cmp       rdx,rcx
       jb        near ptr M14_L28
       mov       eax,[rcx]
M14_L23:
       lea       r10d,[rax-8080E0]
       test      r10d,0C0C0F0
       jne       near ptr M14_L58
M14_L24:
       test      eax,200F
       je        near ptr M14_L63
       lea       r10d,[rax-200D]
       test      r10d,200F
       je        near ptr M14_L63
       test      r9d,r9d
       je        short M14_L20
       lea       r10d,[rax+20000000]
       test      r10d,0F0000000
       je        near ptr M14_L55
M14_L25:
       mov       r10d,eax
       and       r10d,3F0000
       shr       r10d,10
       mov       r11d,eax
       and       r11d,3F00
       shr       r11d,2
       or        r10d,r11d
       mov       r11d,eax
       and       r11d,0F
       shl       r11d,0C
       or        r10d,r11d
       mov       [r8],r10w
       add       rcx,3
       add       r8,2
       dec       r9d
M14_L26:
       test      eax,eax
       jge       short M14_L34
M14_L27:
       cmp       rcx,rdx
       jbe       near ptr M14_L56
M14_L28:
       sub       edx,ecx
       add       edx,4
       test      edx,edx
       jle       short M14_L32
M14_L29:
       movzx     eax,byte ptr [rcx]
       cmp       eax,7F
       ja        near ptr M14_L59
       test      r9d,r9d
       je        near ptr M14_L20
       mov       [r8],ax
       inc       rcx
       add       r8,2
       dec       edx
M14_L30:
       dec       r9d
M14_L31:
       test      edx,edx
       jg        short M14_L29
M14_L32:
       xor       eax,eax
M14_L33:
       mov       rdx,[rsp+38]
       mov       [rdx],rcx
       mov       r10,[rsp+40]
       mov       [r10],r8
       vzeroupper
       pop       rbx
       pop       rsi
       ret
M14_L34:
       test      r9d,r9d
       je        near ptr M14_L20
       shr       eax,18
       mov       [r8],ax
       inc       rcx
       add       r8,2
       dec       r9d
       jmp       short M14_L27
M14_L35:
       cmp       r9d,3
       jl        short M14_L28
       mov       [r8],r10w
       shr       eax,10
       movzx     r10d,al
       mov       [r8+2],r10w
       shr       eax,8
       mov       [r8+4],ax
       add       rcx,4
       add       r8,6
       add       r9d,0FFFFFFFD
M14_L36:
       cmp       rcx,rdx
       jbe       near ptr M14_L06
       jmp       near ptr M14_L28
M14_L37:
       lea       r11,[rax-40]
       vmovups   zmm0,[rcx]
       vptestmd  k1,zmm0,dword bcst [7FFF586EFE20]
       kortestw  k1,k1
       jne       near ptr M14_L01
       vmovaps   zmm1,zmm0
       vpmovzxbw zmm1,ymm1
       vextracti32x8 ymm0,zmm0,1
       vpmovzxbw zmm0,ymm0
       vmovups   [r8],zmm1
       vmovups   [r8+40],zmm0
       lea       rbx,[r8+80]
       test      bl,1
       jne       short M14_L38
       and       rbx,0FFFFFFFFFFFFFFC0
       mov       r10,rbx
       sub       r10,r8
       shr       r10,1
       jmp       short M14_L40
M14_L38:
       mov       r10d,40
       cmp       r10,r11
       ja        near ptr M14_L01
M14_L39:
       vmovups   zmm0,[rcx+r10]
       vptestmd  k1,zmm0,dword bcst [7FFF586EFE20]
       kortestw  k1,k1
       jne       near ptr M14_L01
       vmovaps   zmm1,zmm0
       vpmovzxbw zmm1,ymm1
       vextracti32x8 ymm0,zmm0,1
       vpmovzxbw zmm0,ymm0
       vmovups   [rbx],zmm1
       vmovups   [rbx+40],zmm0
       add       r10,40
       add       rbx,80
M14_L40:
       cmp       r10,r11
       jbe       short M14_L39
       jmp       near ptr M14_L01
M14_L41:
       lea       r11,[rax-20]
       vmovups   ymm0,[rcx]
       vptest    ymm0,ymmword ptr [7FFF586EFE40]
       jne       near ptr M14_L01
       vmovaps   ymm1,ymm0
       vpmovzxbw ymm1,xmm1
       vextracti128 xmm0,ymm0,1
       vpmovzxbw ymm0,xmm0
       vmovups   [r8],ymm1
       vmovups   [r8+20],ymm0
       lea       rbx,[r8+40]
       test      bl,1
       jne       short M14_L42
       and       rbx,0FFFFFFFFFFFFFFE0
       mov       r10,rbx
       sub       r10,r8
       shr       r10,1
       jmp       short M14_L44
M14_L42:
       mov       r10d,20
       cmp       r10,r11
       ja        near ptr M14_L01
M14_L43:
       vmovups   ymm0,[rcx+r10]
       vptest    ymm0,ymmword ptr [7FFF586EFE40]
       jne       near ptr M14_L01
       vmovaps   ymm1,ymm0
       vpmovzxbw ymm1,xmm1
       vextracti128 xmm0,ymm0,1
       vpmovzxbw ymm0,xmm0
       vmovups   [rbx],ymm1
       vmovups   [rbx+20],ymm0
       add       r10,20
       add       rbx,40
M14_L44:
       cmp       r10,r11
       jbe       short M14_L43
       jmp       near ptr M14_L01
M14_L45:
       mov       r10d,10
       jmp       near ptr M14_L00
M14_L46:
       movzx     ebx,word ptr [rcx+r10]
       test      ebx,80808080
       jne       near ptr M14_L03
       movzx     r11d,bl
       mov       [r8+r10*2],r11w
       mov       r11d,ebx
       shr       r11d,8
       mov       [r8+r10*2+2],r11w
       add       r10,2
       jmp       near ptr M14_L17
M14_L47:
       movzx     ebx,byte ptr [rcx+r10]
       test      bl,80
       jne       near ptr M14_L05
       mov       [r8+r10*2],bx
       inc       r10
       jmp       near ptr M14_L05
M14_L48:
       mov       rdx,[rsp+38]
       mov       [rdx],rcx
       mov       r10,[rsp+40]
       mov       [r10],r8
       xor       eax,eax
       vzeroupper
       pop       rbx
       pop       rsi
       ret
M14_L49:
       cmp       r9d,4
       jl        near ptr M14_L28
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
       jbe       short M14_L50
       mov       r10d,r9d
M14_L50:
       shr       r10d,3
       xor       r11d,r11d
       jmp       short M14_L52
M14_L51:
       mov       eax,[rcx]
       mov       ebx,[rcx+4]
       mov       esi,eax
       or        esi,ebx
       test      esi,80808080
       jne       short M14_L53
       add       rcx,8
       vmovd     xmm0,eax
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       vmovd     xmm0,ebx
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8+8],xmm0
       add       r8,10
       inc       r11d
M14_L52:
       cmp       r11d,r10d
       jb        short M14_L51
       jmp       near ptr M14_L57
M14_L53:
       test      eax,80808080
       jne       short M14_L54
       vmovd     xmm0,eax
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       mov       eax,ebx
       add       rcx,4
       add       r8,8
       add       r9d,0FFFFFFFC
M14_L54:
       shl       r11d,3
       sub       r9d,r11d
       jmp       near ptr M14_L08
M14_L55:
       cmp       r9d,1
       jle       near ptr M14_L25
       mov       r10,rdx
       sub       r10,rcx
       cmp       r10,3
       jl        near ptr M14_L25
       mov       r10d,[rcx+3]
       lea       r11d,[r10-8080E0]
       test      r11d,0C0C0F0
       jne       near ptr M14_L25
       test      r10d,200F
       je        near ptr M14_L25
       lea       r11d,[r10-200D]
       test      r11d,200F
       je        near ptr M14_L25
       mov       r11d,eax
       and       r11d,3F0000
       shr       r11d,10
       mov       ebx,eax
       and       ebx,3F00
       shr       ebx,2
       or        r11d,ebx
       mov       ebx,eax
       and       ebx,0F
       shl       ebx,0C
       or        r11d,ebx
       mov       [r8],r11w
       mov       r11d,r10d
       and       r11d,3F0000
       shr       r11d,10
       mov       ebx,r10d
       and       ebx,3F00
       shr       ebx,2
       or        r11d,ebx
       and       r10d,0F
       shl       r10d,0C
       or        r10d,r11d
       mov       [r8+2],r10w
       add       rcx,6
       add       r8,4
       add       r9d,0FFFFFFFE
       jmp       near ptr M14_L26
M14_L56:
       mov       eax,[rcx]
       lea       r10d,[rax-8080E0]
       test      r10d,0C0C0F0
       je        near ptr M14_L24
       jmp       near ptr M14_L07
M14_L57:
       lea       eax,[r11*8]
       sub       r9d,eax
       jmp       near ptr M14_L36
M14_L58:
       lea       r10d,[rax+7F7F7F10]
       test      r10d,0C0C0C0F8
       jne       near ptr M14_L63
       movzx     r10d,ax
       ror       r10d,8
       add       r10d,0FFFFF70
       cmp       r10d,3FFFFFF
       ja        near ptr M14_L63
       cmp       r9d,2
       jl        near ptr M14_L20
       movzx     r10d,al
       shl       r10d,8
       mov       r11d,eax
       and       r11d,3F00
       shr       r11d,6
       or        r10d,r11d
       mov       r11d,eax
       and       r11d,300000
       shr       r11d,14
       or        r10d,r11d
       mov       r11d,eax
       and       r11d,3F000000
       shr       r11d,8
       or        r10d,r11d
       and       eax,0F0000
       shl       eax,6
       or        eax,r10d
       add       eax,0DBFFE7C0
       mov       [r8],eax
       add       rcx,4
       add       r8,4
       add       r9d,0FFFFFFFE
       jmp       near ptr M14_L36
M14_L59:
       add       eax,0FFFFFF3E
       cmp       al,1D
       ja        short M14_L60
       cmp       edx,2
       jl        near ptr M14_L64
       movzx     r10d,byte ptr [rcx+1]
       lea       r11d,[r10-80]
       movzx     r11d,r11b
       cmp       r11d,3F
       jg        near ptr M14_L63
       test      r9d,r9d
       je        near ptr M14_L20
       shl       eax,6
       add       eax,r10d
       mov       [r8],ax
       add       rcx,2
       add       r8,2
       add       edx,0FFFFFFFE
       jmp       near ptr M14_L30
M14_L60:
       cmp       al,2D
       ja        near ptr M14_L62
       cmp       edx,3
       jl        short M14_L61
       movzx     r10d,byte ptr [rcx+1]
       movzx     r11d,byte ptr [rcx+2]
       lea       ebx,[r10-80]
       movzx     ebx,bl
       cmp       ebx,3F
       jg        near ptr M14_L63
       lea       ebx,[r11-80]
       movzx     ebx,bl
       cmp       ebx,3F
       jg        near ptr M14_L63
       shl       eax,0C
       shl       r10d,6
       add       eax,r10d
       cmp       eax,20800
       jb        near ptr M14_L63
       add       eax,0FFFD2800
       cmp       eax,800
       jb        near ptr M14_L63
       test      r9d,r9d
       je        near ptr M14_L20
       add       r11d,eax
       add       r11d,0D780
       mov       [r8],r11w
       add       rcx,3
       add       r8,2
       add       edx,0FFFFFFFD
       jmp       near ptr M14_L30
M14_L61:
       cmp       edx,2
       jl        near ptr M14_L64
       movzx     edx,byte ptr [rcx+1]
       lea       r10d,[rdx-80]
       movzx     r10d,r10b
       cmp       r10d,3F
       jg        short M14_L63
       shl       eax,6
       add       eax,edx
       cmp       eax,820
       jb        short M14_L63
       add       eax,0FFFFF4A0
       cmp       eax,1F
       ja        short M14_L64
       jmp       short M14_L63
M14_L62:
       cmp       al,32
       ja        short M14_L63
       cmp       edx,2
       jl        short M14_L64
       movzx     r10d,byte ptr [rcx+1]
       lea       r9d,[r10-80]
       movzx     r9d,r9b
       cmp       r9d,3F
       jg        short M14_L63
       shl       eax,6
       lea       eax,[rax+r10-0C10]
       cmp       eax,0FF
       ja        short M14_L63
       cmp       edx,3
       jl        short M14_L64
       movzx     eax,byte ptr [rcx+2]
       add       eax,0FFFFFF80
       movzx     eax,al
       cmp       eax,3F
       jg        short M14_L63
       cmp       edx,4
       jl        short M14_L64
       movzx     eax,byte ptr [rcx+3]
       add       eax,0FFFFFF80
       movzx     eax,al
       cmp       eax,3F
       jle       near ptr M14_L20
M14_L63:
       mov       eax,3
       jmp       near ptr M14_L33
M14_L64:
       mov       eax,2
       jmp       near ptr M14_L33
; Total bytes of code 2569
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
       call      qword ptr [7FFFB6539030]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rcx,[rbp-0A8]
       mov       rdx,[rbp-0B0]
       mov       r8,[rbp-0B8]
       call      qword ptr [rax]
       lea       rcx,[rbp-0A0]
       call      qword ptr [7FFFB6539038]; CORINFO_HELP_JIT_PINVOKE_END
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
; System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].InitializeTlsBucketsAndTrimming()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       ecx,1B
       call      qword ptr [7FFFB6546C40]
       mov       rsi,rax
       call      qword ptr [7FFFB653AF40]
       lea       rcx,[rax+10]
       mov       rdx,rsi
       call      qword ptr [7FFFB6538FE8]; CORINFO_HELP_ASSIGN_REF
       mov       rcx,[rbx+8]
       mov       rdx,rsi
       xor       r8d,r8d
       cmp       [rcx],ecx
       call      qword ptr [7FFFB655F880]
       lea       rax,[rbx+18]
       mov       ecx,1
       xchg      cl,[rax]
       movzx     ecx,cl
       test      ecx,ecx
       je        short M16_L01
M16_L00:
       mov       rax,rsi
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M16_L01:
       call      qword ptr [7FFFB653A0A0]
       mov       rdi,rax
       mov       rbp,[rdi+8]
       test      rbp,rbp
       jne       short M16_L02
       call      qword ptr [7FFFB6544E08]
       mov       rbp,rax
       mov       rdx,[rdi]
       mov       rcx,rbp
       call      qword ptr [7FFFB6549990]
       lea       rcx,[rdi+8]
       mov       rdx,rbp
       call      qword ptr [7FFFB6538FE8]; CORINFO_HELP_ASSIGN_REF
M16_L02:
       call      qword ptr [7FFFB6543658]
       mov       rdi,rax
       lea       rcx,[rdi+10]
       mov       rdx,rbp
       call      qword ptr [7FFFB6538FE8]; CORINFO_HELP_ASSIGN_REF
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFFB6554558]
       test      rax,rax
       je        short M16_L04
M16_L03:
       mov       [rsp+20],rax
       mov       rax,[rsp+20]
       mov       [rdi+18],rax
       jmp       short M16_L00
M16_L04:
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFFB6554560]
       jmp       short M16_L03
; Total bytes of code 211
```
```assembly
; System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rbx,rdx
       call      qword ptr [7FFFB653EC68]
       mov       rsi,rax
       mov       rcx,rax
       call      qword ptr [7FFFB6539058]; Precode of System.RuntimeTypeHandle.GetRuntimeTypeFromHandle(IntPtr)
       mov       rdx,rax
       mov       rcx,rbx
       mov       r8d,1
       call      qword ptr [7FFFB654A5E8]
       mov       r8,rax
       test      r8,r8
       je        short M17_L00
       mov       rcx,rsi
       cmp       [r8],rcx
       je        short M17_L00
       mov       rdx,rax
       call      qword ptr [7FFFB6539090]; Precode of System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       mov       r8,rax
M17_L00:
       mov       rax,r8
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 88
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
       push      rbx
       sub       rsp,30
       xor       eax,eax
       mov       [rsp+28],rax
       mov       rbx,rcx
       mov       rcx,rbx
       call      qword ptr [7FFFB6554D78]; Precode of System.Runtime.CompilerServices.InitHelpers.InitClassSlow(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rbx+20]
       mov       rax,[rax-10]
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
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
       push      rbx
       sub       rsp,30
       xor       eax,eax
       mov       [rsp+28],rax
       mov       rbx,rcx
       mov       rcx,rbx
       call      qword ptr [7FFFB6554D78]; Precode of System.Runtime.CompilerServices.InitHelpers.InitClassSlow(System.Runtime.CompilerServices.MethodTable*)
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

