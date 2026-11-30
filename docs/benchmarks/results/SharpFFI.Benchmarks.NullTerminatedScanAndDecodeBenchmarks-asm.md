## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.NullTerminatedScanAndDecodeBenchmarks.Utf8CString_AsReadOnlyView()
;     public int Utf8CString_AsReadOnlyView() => _cstr.AsReadOnlyView().Length;
;                                                ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       sub       rsp,28
       mov       rcx,[rcx+28]
       test      rcx,rcx
       je        short M00_L01
       call      qword ptr [7FFF5884D0B0]; System.SpanHelpers.IndexOfNullByte(Byte*)
       test      eax,eax
       jl        short M00_L02
M00_L00:
       add       rsp,28
       ret
M00_L01:
       xor       eax,eax
       jmp       short M00_L00
M00_L02:
       call      qword ptr [7FFF58847D50]
       int       3
; Total bytes of code 39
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
       jne       near ptr M01_L11
M01_L04:
       mov       eax,ebx
       neg       eax
       add       eax,7FFFFFFF
       and       eax,0FFFFFFC0
       cmp       rax,rbx
       jbe       near ptr M01_L13
M01_L05:
       vmovups   zmm0,[rcx+rbx]
       vptestnmb k1,zmm0,zmm0
       kmovq     rdx,k1
       test      rdx,rdx
       je        near ptr M01_L12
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
       vxorps    ymm0,ymm0,ymm0
       vpcmpeqb  ymm0,ymm0,[rcx+rbx]
       vpmovmskb eax,ymm0
       test      eax,eax
       jne       near ptr M01_L17
       add       rbx,20
       jmp       near ptr M01_L04
M01_L12:
       add       rbx,40
       cmp       rax,rbx
       ja        near ptr M01_L05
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
       jmp       near ptr M01_L08
M01_L16:
       xor       eax,eax
       tzcnt     eax,edx
       add       eax,ebx
       jmp       near ptr M01_L06
M01_L17:
       tzcnt     eax,eax
       add       eax,ebx
       jmp       near ptr M01_L06
M01_L18:
       xor       ecx,ecx
       tzcnt     ecx,eax
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M01_L06
M01_L19:
       xor       ecx,ecx
       tzcnt     ecx,eax
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M01_L06
M01_L20:
       call      qword ptr [7FFF58A76208]
       int       3
M01_L21:
       mov       eax,ebx
       jmp       near ptr M01_L06
M01_L22:
       lea       eax,[rbx+1]
       jmp       near ptr M01_L06
M01_L23:
       lea       eax,[rbx+2]
       jmp       near ptr M01_L06
M01_L24:
       lea       eax,[rbx+3]
       jmp       near ptr M01_L06
M01_L25:
       lea       eax,[rbx+4]
       jmp       near ptr M01_L06
M01_L26:
       lea       eax,[rbx+5]
       jmp       near ptr M01_L06
M01_L27:
       lea       eax,[rbx+6]
       jmp       near ptr M01_L06
M01_L28:
       lea       eax,[rbx+7]
       jmp       near ptr M01_L06
; Total bytes of code 633
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.NullTerminatedScanAndDecodeBenchmarks.Utf16CString_AsReadOnlyView()
;     public int Utf16CString_AsReadOnlyView() => _utf16Cstr.AsReadOnlyView().Length;
;                                                 ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       sub       rsp,28
       mov       rcx,[rcx+30]
       test      rcx,rcx
       je        short M00_L01
       call      qword ptr [7FFF58696658]; System.SpanHelpers.IndexOfNullCharacter(Char*)
       test      eax,eax
       jl        short M00_L02
M00_L00:
       add       rsp,28
       ret
M00_L01:
       xor       eax,eax
       jmp       short M00_L00
M00_L02:
       call      qword ptr [7FFF58867D50]
       int       3
; Total bytes of code 39
```
```assembly
; System.SpanHelpers.IndexOfNullCharacter(Char*)
       push      rbx
       sub       rsp,20
       xor       ebx,ebx
       mov       eax,7FFFFFFF
       test      cl,1
       jne       near ptr M01_L06
       mov       eax,ecx
       neg       eax
       mov       edx,eax
       shr       edx,1F
       add       eax,edx
       sar       eax,1
       and       rax,7
       cmp       rax,4
       jge       near ptr M01_L05
M01_L00:
       test      rax,rax
       jg        near ptr M01_L07
       cmp       rbx,7FFFFFFF
       jge       near ptr M01_L17
       lea       rax,[rcx+rbx*2]
       test      al,1F
       je        short M01_L01
       vxorps    xmm0,xmm0,xmm0
       vpcmpeqw  xmm0,xmm0,[rcx+rbx*2]
       vpmovmskb eax,xmm0
       test      eax,eax
       jne       near ptr M01_L13
       add       rbx,8
M01_L01:
       lea       rax,[rcx+rbx*2]
       test      al,3F
       jne       near ptr M01_L08
M01_L02:
       mov       rax,rbx
       neg       rax
       add       rax,7FFFFFFF
       and       rax,0FFFFFFFFFFFFFFE0
       jle       near ptr M01_L10
M01_L03:
       vmovups   zmm0,[rcx+rbx*2]
       vptestnmw k1,zmm0,zmm0
       kortestd  k1,k1
       je        near ptr M01_L09
       kmovd     ecx,k1
       xor       eax,eax
       tzcnt     rax,rcx
       mov       eax,eax
       add       eax,ebx
M01_L04:
       vzeroupper
       add       rsp,20
       pop       rbx
       ret
M01_L05:
       cmp       word ptr [rcx+rbx*2],0
       je        near ptr M01_L21
       cmp       word ptr [rcx+rbx*2+2],0
       je        near ptr M01_L20
       cmp       word ptr [rcx+rbx*2+4],0
       je        near ptr M01_L19
       cmp       word ptr [rcx+rbx*2+6],0
       je        near ptr M01_L18
       add       rbx,4
       add       rax,0FFFFFFFFFFFFFFFC
M01_L06:
       cmp       rax,4
       jge       short M01_L05
       jmp       near ptr M01_L00
M01_L07:
       cmp       word ptr [rcx+rbx*2],0
       je        near ptr M01_L21
       inc       rbx
       dec       rax
       jmp       near ptr M01_L00
M01_L08:
       vxorps    ymm0,ymm0,ymm0
       vpcmpeqw  ymm0,ymm0,[rcx+rbx*2]
       vpmovmskb eax,ymm0
       test      eax,eax
       jne       near ptr M01_L14
       add       rbx,10
       jmp       near ptr M01_L02
M01_L09:
       add       rbx,20
       add       rax,0FFFFFFFFFFFFFFE0
       test      rax,rax
       jg        near ptr M01_L03
M01_L10:
       mov       rax,rbx
       neg       rax
       add       rax,7FFFFFFF
       and       rax,0FFFFFFFFFFFFFFF0
       jle       short M01_L11
       vxorps    ymm0,ymm0,ymm0
       vpcmpeqw  ymm0,ymm0,[rcx+rbx*2]
       vpmovmskb eax,ymm0
       test      eax,eax
       jne       short M01_L15
       add       rbx,10
M01_L11:
       mov       rax,rbx
       neg       rax
       add       rax,7FFFFFFF
       and       rax,0FFFFFFFFFFFFFFF8
       jle       short M01_L12
       vxorps    xmm0,xmm0,xmm0
       vpcmpeqw  xmm0,xmm0,[rcx+rbx*2]
       vpmovmskb eax,xmm0
       test      eax,eax
       jne       short M01_L16
       add       rbx,8
M01_L12:
       cmp       rbx,7FFFFFFF
       jge       short M01_L17
       mov       rax,rbx
       neg       rax
       add       rax,7FFFFFFF
       jmp       near ptr M01_L06
M01_L13:
       xor       ecx,ecx
       tzcnt     ecx,eax
       shr       ecx,1
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M01_L04
M01_L14:
       tzcnt     eax,eax
       shr       eax,1
       add       eax,ebx
       jmp       near ptr M01_L04
M01_L15:
       xor       ecx,ecx
       tzcnt     ecx,eax
       shr       ecx,1
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M01_L04
M01_L16:
       xor       ecx,ecx
       tzcnt     ecx,eax
       shr       ecx,1
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M01_L04
M01_L17:
       call      qword ptr [7FFF58A961F0]
       int       3
M01_L18:
       lea       eax,[rbx+3]
       jmp       near ptr M01_L04
M01_L19:
       lea       eax,[rbx+2]
       jmp       near ptr M01_L04
M01_L20:
       lea       eax,[rbx+1]
       jmp       near ptr M01_L04
M01_L21:
       mov       eax,ebx
       jmp       near ptr M01_L04
; Total bytes of code 526
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.NullTerminatedScanAndDecodeBenchmarks.Utf8CString_ToString_UnknownLength()
;     public string Utf8CString_ToString_UnknownLength() => _cstr.ToString();
;                                                           ^^^^^^^^^^^^^^^^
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
       mov       [rbp-40],rax
       add       rcx,28
       mov       rbx,[rcx]
       test      rbx,rbx
       je        near ptr M00_L04
       cmp       byte ptr [rbx],0
       je        near ptr M00_L04
       mov       rcx,rbx
       call      qword ptr [7FFF5884D0B0]; System.SpanHelpers.IndexOfNullByte(Byte*)
       mov       esi,eax
       test      esi,esi
       jl        near ptr M00_L05
       test      esi,esi
       je        near ptr M00_L11
       mov       r8,2ECAA400108
       mov       rdi,[r8]
       mov       [rbp-38],rbx
       test      rbx,rbx
       je        near ptr M00_L06
       lea       r8,[rbp-48]
       lea       r9,[rbp-50]
       mov       rcx,rbx
       mov       edx,esi
       call      qword ptr [7FFF5895D770]; System.Text.Unicode.Utf8Utility.GetPointerToFirstInvalidByte(Byte*, Int32, Int32 ByRef, Int32 ByRef)
       mov       r9d,eax
       sub       r9d,ebx
       mov       r14d,r9d
       add       r14d,[rbp-48]
       cmp       r9d,esi
       jne       near ptr M00_L07
M00_L00:
       test      r14d,r14d
       je        near ptr M00_L02
       movsxd    rdx,r14d
       mov       rcx,offset MT_System.String
       call      00007FFFB83150F0
       mov       r15,rax
       cmp       [r15],r15b
       lea       rcx,[r15+0C]
       mov       [rbp-40],rcx
       mov       r13,[rbp-40]
       test      r13,r13
       je        near ptr M00_L08
       mov       ecx,esi
       or        ecx,r14d
       jl        near ptr M00_L09
       lea       rcx,[rbp-58]
       mov       [rsp+20],rcx
       lea       rcx,[rbp-60]
       mov       [rsp+28],rcx
       mov       rcx,rbx
       mov       edx,esi
       mov       r8,r13
       mov       r9d,r14d
       call      qword ptr [7FFF58844E70]; System.Text.Unicode.Utf8Utility.TranscodeToUtf16(Byte*, Int32, Char*, Int32, Byte* ByRef, Char* ByRef)
       mov       ecx,[rbp-58]
       sub       ecx,ebx
       mov       rdx,[rbp-60]
       sub       rdx,r13
       mov       r8,rdx
       shr       r8,3F
       add       rdx,r8
       sar       rdx,1
       cmp       ecx,esi
       jne       near ptr M00_L10
M00_L01:
       xor       ecx,ecx
       mov       [rbp-40],rcx
       jmp       short M00_L03
M00_L02:
       mov       r15,2ECA42A0008
M00_L03:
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
M00_L04:
       mov       r15,2ECA42A0008
       jmp       short M00_L03
M00_L05:
       call      qword ptr [7FFF58847D50]
       int       3
M00_L06:
       mov       ecx,0A
       mov       edx,31
       call      qword ptr [7FFF58A76190]
       int       3
M00_L07:
       mov       rcx,rdi
       mov       rdx,rbx
       mov       r8d,esi
       call      qword ptr [7FFF58A76B68]
       add       r14d,eax
       jns       near ptr M00_L00
       call      qword ptr [7FFF58A76B80]
       int       3
M00_L08:
       mov       ecx,0E
       mov       edx,31
       call      qword ptr [7FFF58A76190]
       int       3
M00_L09:
       mov       ecx,10
       mov       edx,0D
       call      qword ptr [7FFF589F5920]
       int       3
M00_L10:
       mov       [rsp+20],r14d
       mov       [rsp+28],ecx
       mov       [rsp+30],edx
       mov       dword ptr [rsp+38],1
       mov       rcx,rdi
       mov       rdx,rbx
       mov       r8d,esi
       mov       r9,r13
       call      qword ptr [7FFF58A761A8]
       jmp       near ptr M00_L01
M00_L11:
       mov       r15,2ECA42A0008
       jmp       near ptr M00_L03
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
       jne       near ptr M01_L11
M01_L04:
       mov       eax,ebx
       neg       eax
       add       eax,7FFFFFFF
       and       eax,0FFFFFFC0
       cmp       rax,rbx
       jbe       near ptr M01_L13
M01_L05:
       vmovups   zmm0,[rcx+rbx]
       vptestnmb k1,zmm0,zmm0
       kmovq     rdx,k1
       test      rdx,rdx
       je        near ptr M01_L12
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
       vxorps    ymm0,ymm0,ymm0
       vpcmpeqb  ymm0,ymm0,[rcx+rbx]
       vpmovmskb eax,ymm0
       test      eax,eax
       jne       near ptr M01_L17
       add       rbx,20
       jmp       near ptr M01_L04
M01_L12:
       add       rbx,40
       cmp       rax,rbx
       ja        near ptr M01_L05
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
       jmp       near ptr M01_L08
M01_L16:
       xor       eax,eax
       tzcnt     eax,edx
       add       eax,ebx
       jmp       near ptr M01_L06
M01_L17:
       tzcnt     eax,eax
       add       eax,ebx
       jmp       near ptr M01_L06
M01_L18:
       xor       ecx,ecx
       tzcnt     ecx,eax
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M01_L06
M01_L19:
       xor       ecx,ecx
       tzcnt     ecx,eax
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M01_L06
M01_L20:
       call      qword ptr [7FFF58A76A60]
       int       3
M01_L21:
       mov       eax,ebx
       jmp       near ptr M01_L06
M01_L22:
       lea       eax,[rbx+1]
       jmp       near ptr M01_L06
M01_L23:
       lea       eax,[rbx+2]
       jmp       near ptr M01_L06
M01_L24:
       lea       eax,[rbx+3]
       jmp       near ptr M01_L06
M01_L25:
       lea       eax,[rbx+4]
       jmp       near ptr M01_L06
M01_L26:
       lea       eax,[rbx+5]
       jmp       near ptr M01_L06
M01_L27:
       lea       eax,[rbx+6]
       jmp       near ptr M01_L06
M01_L28:
       lea       eax,[rbx+7]
       jmp       near ptr M01_L06
; Total bytes of code 633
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
       vptest    xmm0,xmmword ptr [7FFF586EEAE0]
       jne       near ptr M02_L02
       lea       rbx,[r11+r10-10]
       lea       rax,[r11+10]
       and       rax,0FFFFFFFFFFFFFFF0
       vmovdqa   xmm0,xmmword ptr [rax]
       vptest    xmm0,xmmword ptr [7FFF586EEAE0]
       jne       near ptr M02_L01
M02_L10:
       add       rax,10
       cmp       rax,rbx
       ja        near ptr M02_L01
       vmovdqa   xmm0,xmmword ptr [rax]
       vptest    xmm0,xmmword ptr [7FFF586EEAE0]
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
       vptest    xmm0,xmmword ptr [7FFF586ED5E0]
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
       vptest    xmm0,xmmword ptr [7FFF586ED5E0]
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
       vptestmd  k1,zmm0,dword bcst [7FFF586ED5E0]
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
       vptestmd  k1,zmm0,dword bcst [7FFF586ED5E0]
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
       vptest    ymm0,ymmword ptr [7FFF586ED600]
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
       vptest    ymm0,ymmword ptr [7FFF586ED600]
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
; SharpFFI.Benchmarks.NullTerminatedScanAndDecodeBenchmarks.NativeUtf8CString_ToString_KnownLength()
;     public string NativeUtf8CString_ToString_KnownLength() => _nativeStr.ToString();
;                                                               ^^^^^^^^^^^^^^^^^^^^^
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,50
       xor       eax,eax
       mov       [rsp+48],rax
       mov       [rsp+40],rax
       mov       r8,[rcx+8]
       mov       ebx,[r8+10]
       test      ebx,ebx
       je        near ptr M00_L06
       mov       r9,1BB25400108
       mov       rsi,[r9]
       mov       rdi,[r8+8]
       test      ebx,ebx
       jl        near ptr M00_L03
       mov       [rsp+48],rdi
       test      rdi,rdi
       je        near ptr M00_L04
       lea       r8,[rsp+38]
       lea       r9,[rsp+30]
       mov       rcx,rdi
       mov       edx,ebx
       call      qword ptr [7FFF5895D770]; System.Text.Unicode.Utf8Utility.GetPointerToFirstInvalidByte(Byte*, Int32, Int32 ByRef, Int32 ByRef)
       mov       r9d,eax
       sub       r9d,edi
       mov       ebp,r9d
       add       ebp,[rsp+38]
       cmp       r9d,ebx
       jne       short M00_L05
M00_L00:
       test      ebp,ebp
       je        short M00_L01
       movsxd    rcx,ebp
       call      qword ptr [7FFF58676670]; System.String.FastAllocateString(IntPtr)
       mov       r14,rax
       cmp       [r14],r14b
       lea       r9,[r14+0C]
       mov       [rsp+40],r9
       mov       r9,[rsp+40]
       mov       [rsp+20],ebp
       mov       rdx,rdi
       mov       r8d,ebx
       mov       rcx,rsi
       call      qword ptr [7FFF5877CCF8]; System.Text.UTF8Encoding.GetChars(Byte*, Int32, Char*, Int32)
       xor       ecx,ecx
       mov       [rsp+40],rcx
       mov       rax,r14
       jmp       short M00_L02
M00_L01:
       mov       rax,1CAD4430008
M00_L02:
       add       rsp,50
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M00_L03:
       call      qword ptr [7FFF58847D50]
       int       3
M00_L04:
       mov       ecx,0A
       mov       edx,31
       call      qword ptr [7FFF58A760B8]
       int       3
M00_L05:
       mov       rcx,rsi
       mov       rdx,rdi
       mov       r8d,ebx
       call      qword ptr [7FFF58A76A18]
       add       ebp,eax
       jns       short M00_L00
       call      qword ptr [7FFF58A76A30]
       int       3
M00_L06:
       mov       rax,1CAD4430008
       jmp       short M00_L02
; Total bytes of code 263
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
       jb        near ptr M01_L09
       vmovups   zmm0,[rax]
       vpmovb2m  k1,zmm0
       kmovq     rbx,k1
       test      rbx,rbx
       jne       short M01_L02
       lea       rbx,[r11+r10-40]
       add       r11,40
       mov       rax,r11
       and       rax,0FFFFFFFFFFFFFFC0
       vmovdqa32 zmm0,[rax]
       vpmovb2m  k1,zmm0
       kmovq     r11,k1
       test      r11,r11
       jne       short M01_L01
M01_L00:
       add       rax,40
       cmp       rax,rbx
       ja        short M01_L01
       vmovdqa32 zmm0,[rax]
       vpmovb2m  k1,zmm0
       kmovq     r11,k1
       test      r11,r11
       je        short M01_L00
M01_L01:
       sub       r10,rax
       add       r10,rcx
M01_L02:
       cmp       r10,8
       jb        short M01_L04
M01_L03:
       mov       r11d,[rax]
       mov       ebx,[rax+4]
       mov       esi,r11d
       or        esi,ebx
       test      esi,80808080
       jne       near ptr M01_L13
       add       rax,8
       add       r10,0FFFFFFFFFFFFFFF8
       cmp       r10,8
       jae       short M01_L03
M01_L04:
       test      r10b,4
       je        short M01_L05
       mov       r11d,[rax]
       test      r11d,80808080
       jne       near ptr M01_L14
       add       rax,4
M01_L05:
       test      r10b,2
       je        short M01_L06
       movzx     r11d,word ptr [rax]
       test      r11d,80808080
       jne       near ptr M01_L14
       add       rax,2
M01_L06:
       test      r10b,1
       je        short M01_L07
       lea       r11,[rax+1]
       cmp       byte ptr [rax],0
       cmovge    rax,r11
M01_L07:
       sub       rax,rcx
       add       rcx,rax
       sub       edx,eax
       jne       near ptr M01_L16
       xor       edx,edx
       mov       [r8],edx
       mov       [r9],edx
M01_L08:
       mov       rax,rcx
       vzeroupper
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M01_L09:
       cmp       r10,40
       jae       short M01_L11
       cmp       r10,20
       jb        near ptr M01_L02
       vmovups   xmm0,[rax]
       vptest    xmm0,xmmword ptr [7FFF586EDD60]
       jne       near ptr M01_L02
       lea       rbx,[r11+r10-10]
       lea       rax,[r11+10]
       and       rax,0FFFFFFFFFFFFFFF0
       vmovdqa   xmm0,xmmword ptr [rax]
       vptest    xmm0,xmmword ptr [7FFF586EDD60]
       jne       near ptr M01_L01
M01_L10:
       add       rax,10
       cmp       rax,rbx
       ja        near ptr M01_L01
       vmovdqa   xmm0,xmmword ptr [rax]
       vptest    xmm0,xmmword ptr [7FFF586EDD60]
       jne       near ptr M01_L01
       jmp       short M01_L10
M01_L11:
       vmovups   ymm0,[rax]
       vpmovmskb ebx,ymm0
       test      ebx,ebx
       jne       near ptr M01_L02
       lea       rbx,[r11+r10-20]
       lea       rax,[r11+20]
       and       rax,0FFFFFFFFFFFFFFE0
       vmovdqa   ymm0,ymmword ptr [rax]
       vpmovmskb r11d,ymm0
       test      r11d,r11d
       jne       near ptr M01_L01
M01_L12:
       add       rax,20
       cmp       rax,rbx
       ja        near ptr M01_L01
       vmovdqa   ymm0,ymmword ptr [rax]
       vpmovmskb r11d,ymm0
       test      r11d,r11d
       jne       near ptr M01_L01
       jmp       short M01_L12
M01_L13:
       test      r11d,80808080
       je        short M01_L15
M01_L14:
       and       r11d,80808080
       xor       r10d,r10d
       tzcnt     r10d,r11d
       shr       r10d,3
       add       rax,r10
       jmp       near ptr M01_L07
M01_L15:
       mov       r11d,ebx
       add       rax,4
       jmp       short M01_L14
M01_L16:
       xor       eax,eax
       xor       r10d,r10d
       cmp       edx,4
       jl        near ptr M01_L44
       mov       edx,edx
       lea       rdx,[rcx+rdx-4]
       cmp       rcx,rdx
       ja        near ptr M01_L43
M01_L17:
       mov       r11d,[rcx]
       jmp       near ptr M01_L38
M01_L18:
       add       rcx,4
       mov       r11,rdx
       sub       r11,rcx
       cmp       r11,10
       jl        near ptr M01_L40
       mov       r11d,[rcx]
       test      r11d,80808080
       jne       short M01_L21
       add       rcx,4
       and       rcx,0FFFFFFFFFFFFFFFC
       lea       r11,[rdx-0C]
M01_L19:
       vmovups   xmm0,[rcx]
       vpmovmskb ebx,xmm0
       test      ebx,ebx
       jne       short M01_L20
       add       rcx,10
       cmp       rcx,r11
       jbe       short M01_L19
       jmp       near ptr M01_L40
M01_L20:
       xor       r11d,r11d
       tzcnt     r11d,ebx
       add       rcx,r11
       cmp       rcx,rdx
       ja        near ptr M01_L43
       jmp       near ptr M01_L29
M01_L21:
       and       r11d,80808080
       tzcnt     r11d,r11d
       shr       r11d,3
       add       rcx,r11
       cmp       rdx,rcx
       jb        near ptr M01_L43
       jmp       near ptr M01_L29
M01_L22:
       cmp       r11b,2
       jb        near ptr M01_L52
       jmp       short M01_L25
M01_L23:
       dec       eax
       test      r11d,800000
       je        short M01_L27
       jmp       short M01_L26
M01_L24:
       add       rcx,4
       add       eax,0FFFFFFFE
       cmp       rcx,rdx
       ja        near ptr M01_L43
       mov       r11d,[rcx]
       mov       ebx,r11d
       and       ebx,0C0FF
       add       ebx,0FFFF7F3E
       cmp       ebx,1D
       ja        near ptr M01_L38
M01_L25:
       mov       ebx,r11d
       and       ebx,0C0FF0000
       add       ebx,7F3E0000
       cmp       ebx,1D0000
       jbe       short M01_L24
       jmp       short M01_L23
M01_L26:
       add       rcx,2
       jmp       near ptr M01_L40
M01_L27:
       test      r11d,r11d
       jge       short M01_L28
       add       rcx,3
       cmp       rcx,rdx
       ja        near ptr M01_L40
       jmp       short M01_L29
M01_L28:
       add       rcx,4
       jmp       near ptr M01_L40
M01_L29:
       mov       r11d,[rcx]
       add       r11d,0FFFF7F40
       test      r11d,0C0E0
       je        near ptr M01_L22
       add       r11d,0FF7FFFE0
       test      r11d,0C0C0F0
       jne       near ptr M01_L42
       jmp       near ptr M01_L39
M01_L30:
       lea       ebx,[r11-200D]
       test      ebx,200F
       je        near ptr M01_L52
M01_L31:
       sar       r11d,1F
       movsxd    r11,r11d
       lea       rcx,[rcx+r11+4]
       add       eax,0FFFFFFFE
M01_L32:
       mov       r11,rdx
       sub       r11,rcx
       cmp       r11,5
       jl        near ptr M01_L37
       mov       r11,[rcx]
       mov       ebx,r11d
       mov       rsi,0C0F0C0C0F0C0C0F0
       and       rsi,r11
       mov       rdi,80E08080E08080E0
       cmp       rsi,rdi
       jne       near ptr M01_L34
       cmp       byte ptr [rcx+8],0C0
       jge       near ptr M01_L34
       test      r11d,200F
       je        near ptr M01_L52
       lea       esi,[r11-200D]
       test      esi,200F
       je        near ptr M01_L52
       shr       r11,18
       test      r11d,200F
       je        short M01_L33
       mov       ebp,ebx
       mov       rbx,r11
       mov       r11d,ebp
       lea       esi,[rbx-200D]
       test      esi,200F
       je        near ptr M01_L31
       shr       rbx,18
       test      ebx,200F
       je        near ptr M01_L31
       add       ebx,0FFFFDFF3
       test      ebx,200F
       je        near ptr M01_L31
       add       rcx,9
       add       eax,0FFFFFFFA
       jmp       near ptr M01_L32
M01_L33:
       mov       r11d,ebx
       jmp       near ptr M01_L31
M01_L34:
       mov       rsi,0C0C0F0C0C0F0
       and       rsi,r11
       mov       rdi,8080E08080E0
       cmp       rsi,rdi
       jne       short M01_L36
       test      r11d,200F
       je        near ptr M01_L52
       lea       esi,[r11-200D]
       test      esi,200F
       je        near ptr M01_L52
       shr       r11,18
       test      r11d,200F
       je        short M01_L35
       mov       ebp,ebx
       mov       rbx,r11
       mov       r11d,ebp
       add       ebx,0FFFFDFF3
       test      ebx,200F
       je        near ptr M01_L31
       jmp       short M01_L41
M01_L35:
       mov       r11d,ebx
       jmp       near ptr M01_L31
M01_L36:
       lea       r11d,[rbx-8080E0]
       test      r11d,0C0C0F0
       mov       r11d,ebx
       je        short M01_L39
       jmp       short M01_L38
M01_L37:
       cmp       rcx,rdx
       ja        near ptr M01_L43
       mov       ebx,[rcx]
       lea       r11d,[rbx-8080E0]
       test      r11d,0C0C0F0
       mov       r11d,ebx
       je        short M01_L39
M01_L38:
       test      r11d,80808080
       jne       near ptr M01_L21
       jmp       near ptr M01_L18
M01_L39:
       test      r11d,200F
       je        near ptr M01_L52
       jmp       near ptr M01_L30
M01_L40:
       cmp       rcx,rdx
       jbe       near ptr M01_L17
       jmp       short M01_L43
M01_L41:
       add       rcx,6
       add       eax,0FFFFFFFC
       jmp       short M01_L40
M01_L42:
       and       r11d,0C0C0FFFF
       cmp       r11d,80003FFF
       jg        near ptr M01_L52
       ror       r11d,8
       add       r11d,0EF7FFFF0
       cmp       r11d,3FFFFFF
       ja        near ptr M01_L52
       add       rcx,4
       add       eax,0FFFFFFFE
       dec       r10d
       jmp       short M01_L40
M01_L43:
       sub       rdx,rcx
       add       rdx,4
       jmp       near ptr M01_L51
M01_L44:
       mov       edx,edx
       test      rdx,rdx
       je        near ptr M01_L52
M01_L45:
       movzx     r11d,byte ptr [rcx]
       cmp       r11d,80
       jae       short M01_L46
       inc       rcx
       dec       rdx
       jmp       near ptr M01_L51
M01_L46:
       cmp       rdx,2
       jb        near ptr M01_L52
       movzx     ebx,byte ptr [rcx+1]
       cmp       r11d,0E0
       jae       short M01_L47
       cmp       r11d,0C2
       jb        near ptr M01_L52
       add       ebx,0FFFFFF80
       movzx     r11d,bl
       cmp       r11d,3F
       jg        short M01_L52
       add       rcx,2
       dec       eax
       add       rdx,0FFFFFFFFFFFFFFFE
       jmp       short M01_L51
M01_L47:
       cmp       rdx,3
       jb        short M01_L52
       cmp       r11d,0F0
       jae       short M01_L52
       cmp       r11d,0E0
       jne       short M01_L48
       lea       r11d,[rbx-0A0]
       cmp       r11d,1F
       jbe       short M01_L50
       jmp       short M01_L52
M01_L48:
       cmp       r11d,0ED
       jne       short M01_L49
       lea       r11d,[rbx-80]
       cmp       r11d,1F
       jbe       short M01_L50
       jmp       short M01_L52
M01_L49:
       lea       r11d,[rbx-80]
       movzx     r11d,r11b
       cmp       r11d,3F
       jg        short M01_L52
M01_L50:
       cmp       byte ptr [rcx+2],0C0
       jge       short M01_L52
       add       rcx,3
       add       eax,0FFFFFFFE
       add       rdx,0FFFFFFFFFFFFFFFD
M01_L51:
       test      rdx,rdx
       jne       near ptr M01_L45
M01_L52:
       mov       [r8],eax
       mov       [r9],r10d
       jmp       near ptr M01_L08
; Total bytes of code 1552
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
       je        short M03_L01
       test      rdi,rdi
       je        short M03_L02
       mov       ecx,esi
       or        ecx,r15d
       jl        short M03_L04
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
       jne       short M03_L05
M03_L00:
       add       rsp,58
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       pop       rbp
       ret
M03_L01:
       mov       ecx,0A
       jmp       short M03_L03
M03_L02:
       mov       ecx,0E
M03_L03:
       mov       edx,31
       call      qword ptr [7FFF58A760B8]
       int       3
M03_L04:
       mov       ecx,0C
       mov       edx,10
       test      esi,esi
       cmovge    ecx,edx
       mov       edx,0D
       call      qword ptr [7FFF589F5920]
       int       3
M03_L05:
       mov       [rsp+20],r15d
       mov       [rsp+28],ecx
       mov       [rsp+30],eax
       mov       dword ptr [rsp+38],1
       mov       rcx,r14
       mov       rdx,rbx
       mov       r8d,esi
       mov       r9,rdi
       call      qword ptr [7FFF58A760D0]
       jmp       short M03_L00
; Total bytes of code 225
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
       jb        short M04_L01
       cmp       rax,40
       jae       near ptr M04_L07
       cmp       rax,20
       jae       near ptr M04_L11
       lea       r11,[rax-10]
       vmovups   xmm0,[rcx]
       vptest    xmm0,xmmword ptr [7FFF586ECEA0]
       jne       short M04_L01
       vpmovzxbw xmm1,xmm0
       vpsrldq   xmm0,xmm0,8
       vpmovzxbw xmm0,xmm0
       vmovups   [r8],xmm1
       vmovups   [r8+10],xmm0
       lea       rbx,[r8+20]
       test      bl,1
       jne       near ptr M04_L15
       and       rbx,0FFFFFFFFFFFFFFF0
       mov       r10,rbx
       sub       r10,r8
       shr       r10,1
M04_L00:
       cmp       r10,r11
       jbe       near ptr M04_L06
M04_L01:
       sub       rax,r10
       cmp       rax,4
       jb        short M04_L03
       lea       r11,[r10+rax-4]
       mov       ebx,[rcx+r10]
       test      ebx,80808080
       jne       near ptr M04_L18
M04_L02:
       lea       rsi,[r8+r10*2]
       vmovd     xmm0,ebx
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [rsi],xmm0
       add       r10,4
       cmp       r10,r11
       jbe       near ptr M04_L16
M04_L03:
       test      al,2
       je        short M04_L04
       movzx     ebx,word ptr [rcx+r10]
       test      ebx,80808080
       jne       near ptr M04_L18
       movzx     r11d,bl
       mov       [r8+r10*2],r11w
       shr       ebx,8
       mov       [r8+r10*2+2],bx
       add       r10,2
M04_L04:
       test      al,1
       jne       near ptr M04_L17
M04_L05:
       add       rcx,r10
       lea       r8,[r8+r10*2]
       cmp       r10d,edx
       jne       near ptr M04_L19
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
M04_L06:
       vmovups   xmm0,[rcx+r10]
       vptest    xmm0,xmmword ptr [7FFF586ECEA0]
       jne       near ptr M04_L01
       vpmovzxbw xmm1,xmm0
       vpsrldq   xmm0,xmm0,8
       vpmovzxbw xmm0,xmm0
       vmovups   [rbx],xmm1
       vmovups   [rbx+10],xmm0
       add       r10,10
       add       rbx,20
       cmp       r10,r11
       jbe       short M04_L06
       jmp       near ptr M04_L01
M04_L07:
       lea       r11,[rax-40]
       vmovups   zmm0,[rcx]
       vptestmd  k1,zmm0,dword bcst [7FFF586ECEA0]
       kortestw  k1,k1
       jne       near ptr M04_L01
       vmovaps   zmm1,zmm0
       vpmovzxbw zmm1,ymm1
       vextracti32x8 ymm0,zmm0,1
       vpmovzxbw zmm0,ymm0
       vmovups   [r8],zmm1
       vmovups   [r8+40],zmm0
       lea       rbx,[r8+80]
       test      bl,1
       jne       short M04_L08
       and       rbx,0FFFFFFFFFFFFFFC0
       mov       r10,rbx
       sub       r10,r8
       shr       r10,1
       jmp       short M04_L10
M04_L08:
       mov       r10d,40
       cmp       r10,r11
       ja        near ptr M04_L01
M04_L09:
       vmovups   zmm0,[rcx+r10]
       vptestmd  k1,zmm0,dword bcst [7FFF586ECEA0]
       kortestw  k1,k1
       jne       near ptr M04_L01
       vmovaps   zmm1,zmm0
       vpmovzxbw zmm1,ymm1
       vextracti32x8 ymm0,zmm0,1
       vpmovzxbw zmm0,ymm0
       vmovups   [rbx],zmm1
       vmovups   [rbx+40],zmm0
       add       r10,40
       add       rbx,80
M04_L10:
       cmp       r10,r11
       jbe       short M04_L09
       jmp       near ptr M04_L01
M04_L11:
       lea       r11,[rax-20]
       vmovups   ymm0,[rcx]
       vptest    ymm0,ymmword ptr [7FFF586ECEC0]
       jne       near ptr M04_L01
       vmovaps   ymm1,ymm0
       vpmovzxbw ymm1,xmm1
       vextracti128 xmm0,ymm0,1
       vpmovzxbw ymm0,xmm0
       vmovups   [r8],ymm1
       vmovups   [r8+20],ymm0
       lea       rbx,[r8+40]
       test      bl,1
       jne       short M04_L12
       and       rbx,0FFFFFFFFFFFFFFE0
       mov       r10,rbx
       sub       r10,r8
       shr       r10,1
       jmp       short M04_L14
M04_L12:
       mov       r10d,20
       cmp       r10,r11
       ja        near ptr M04_L01
M04_L13:
       vmovups   ymm0,[rcx+r10]
       vptest    ymm0,ymmword ptr [7FFF586ECEC0]
       jne       near ptr M04_L01
       vmovaps   ymm1,ymm0
       vpmovzxbw ymm1,xmm1
       vextracti128 xmm0,ymm0,1
       vpmovzxbw ymm0,xmm0
       vmovups   [rbx],ymm1
       vmovups   [rbx+20],ymm0
       add       r10,20
       add       rbx,40
M04_L14:
       cmp       r10,r11
       jbe       short M04_L13
       jmp       near ptr M04_L01
M04_L15:
       mov       r10d,10
       jmp       near ptr M04_L00
M04_L16:
       mov       ebx,[rcx+r10]
       test      ebx,80808080
       jne       short M04_L18
       jmp       near ptr M04_L02
M04_L17:
       movzx     ebx,byte ptr [rcx+r10]
       test      bl,80
       jne       near ptr M04_L05
       mov       [r8+r10*2],bx
       inc       r10
       jmp       near ptr M04_L05
M04_L18:
       movzx     eax,bl
       test      al,80
       jne       near ptr M04_L05
       movzx     eax,bl
       mov       [r8+r10*2],ax
       inc       r10
       shr       ebx,8
       jmp       short M04_L18
M04_L19:
       sub       edx,r10d
       sub       r9d,r10d
       cmp       edx,4
       jl        near ptr M04_L66
       lea       rdx,[rcx+rdx-4]
M04_L20:
       mov       eax,[rcx]
       jmp       near ptr M04_L54
M04_L21:
       cmp       r9d,4
       jl        near ptr M04_L61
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
       jbe       short M04_L22
       mov       r10d,r9d
M04_L22:
       shr       r10d,3
       xor       ebx,ebx
       jmp       short M04_L24
M04_L23:
       mov       eax,[rcx]
       mov       esi,[rcx+4]
       mov       edi,eax
       or        edi,esi
       test      edi,80808080
       jne       short M04_L25
       add       rcx,8
       vmovd     xmm0,eax
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       vmovd     xmm0,esi
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8+8],xmm0
       add       r8,10
       inc       ebx
M04_L24:
       cmp       ebx,r10d
       jb        short M04_L23
       jmp       near ptr M04_L56
M04_L25:
       test      eax,80808080
       jne       short M04_L26
       vmovd     xmm0,eax
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       mov       eax,esi
       add       rcx,4
       add       r8,8
       add       r9d,0FFFFFFFC
M04_L26:
       lea       r10d,[rbx*8]
       sub       r9d,r10d
M04_L27:
       test      al,80
       jne       short M04_L28
       cmp       r9d,3
       jl        short M04_L31
       jmp       short M04_L29
M04_L28:
       lea       r10d,[rax-80C0]
       test      r10d,0C0E0
       je        near ptr M04_L36
       jmp       near ptr M04_L35
M04_L29:
       mov       r10d,1
       movzx     ebx,al
       mov       [r8],bx
       test      eax,8000
       jne       short M04_L30
       mov       r10d,2
       mov       ebx,eax
       shr       ebx,8
       movzx     esi,bl
       mov       [r8+2],si
       test      eax,800000
       jne       short M04_L30
       mov       r10d,3
       shr       ebx,8
       movzx     eax,bl
       mov       [r8+4],ax
M04_L30:
       add       rcx,r10
       lea       r8,[r8+r10*2]
       sub       r9d,r10d
       jmp       short M04_L32
M04_L31:
       test      r9d,r9d
       je        short M04_L34
       inc       rcx
       mov       r10,r8
       lea       r8,[r10+2]
       movzx     ebx,al
       mov       [r10],bx
       dec       r9d
       test      eax,8000
       jne       short M04_L32
       test      r9d,r9d
       je        short M04_L34
       jmp       short M04_L33
M04_L32:
       cmp       rcx,rdx
       ja        near ptr M04_L61
       jmp       near ptr M04_L44
M04_L33:
       inc       rcx
       mov       r9d,eax
       shr       r9d,8
       mov       r10,r8
       lea       r8,[r10+2]
       movzx     r9d,r9b
       mov       [r10],r9w
       test      eax,800000
       je        short M04_L34
       xor       r9d,r9d
       jmp       short M04_L32
M04_L34:
       mov       eax,1
       jmp       near ptr M04_L71
M04_L35:
       lea       r10d,[rax-8080E0]
       test      r10d,0C0C0F0
       je        near ptr M04_L55
       jmp       near ptr M04_L46
M04_L36:
       cmp       al,0C2
       jb        near ptr M04_L58
       jmp       near ptr M04_L39
M04_L37:
       mov       r10d,eax
       shr       r10d,8
       movzx     r10d,r10b
       movzx     ebx,al
       shl       ebx,6
       lea       r10d,[r10+rbx-3080]
       test      eax,800000
       je        near ptr M04_L41
       jmp       short M04_L40
M04_L38:
       cmp       r9d,2
       jl        near ptr M04_L61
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
       ja        near ptr M04_L61
       mov       eax,[rcx]
       mov       r10d,eax
       and       r10d,0C0FF
       add       r10d,0FFFF7F3E
       cmp       r10d,1D
       ja        near ptr M04_L54
M04_L39:
       mov       r10d,eax
       and       r10d,0C0FF0000
       add       r10d,7F3E0000
       cmp       r10d,1D0000
       jbe       short M04_L38
       jmp       near ptr M04_L37
M04_L40:
       test      r9d,r9d
       je        near ptr M04_L61
       jmp       short M04_L45
M04_L41:
       test      eax,eax
       jge       short M04_L42
       cmp       r9d,2
       jl        near ptr M04_L61
       jmp       short M04_L43
M04_L42:
       cmp       r9d,3
       jl        near ptr M04_L61
       jmp       near ptr M04_L57
M04_L43:
       mov       [r8],r10w
       shr       eax,10
       movzx     r10d,al
       mov       [r8+2],r10w
       add       rcx,3
       add       r8,4
       add       r9d,0FFFFFFFE
       cmp       rdx,rcx
       jb        near ptr M04_L61
M04_L44:
       mov       eax,[rcx]
       jmp       near ptr M04_L28
M04_L45:
       mov       [r8],r10w
       add       rcx,2
       add       r8,2
       dec       r9d
       cmp       rdx,rcx
       jb        near ptr M04_L61
       mov       eax,[rcx]
       jmp       near ptr M04_L35
M04_L46:
       lea       r10d,[rax+7F7F7F10]
       test      r10d,0C0C0C0F8
       je        near ptr M04_L59
       jmp       near ptr M04_L58
M04_L47:
       lea       r10d,[rax-200D]
       test      r10d,200F
       je        near ptr M04_L58
       test      r9d,r9d
       je        near ptr M04_L34
       lea       r10d,[rax+20000000]
       test      r10d,0F0000000
       jne       short M04_L48
       cmp       r9d,1
       jle       short M04_L48
       mov       r10,rdx
       sub       r10,rcx
       cmp       r10,3
       jl        short M04_L48
       mov       r10d,[rcx+3]
       lea       ebx,[r10-8080E0]
       test      ebx,0C0C0F0
       jne       short M04_L48
       test      r10d,200F
       jne       short M04_L49
M04_L48:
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
       jmp       short M04_L50
M04_L49:
       lea       ebx,[r10-200D]
       test      ebx,200F
       je        short M04_L48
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
M04_L50:
       test      eax,eax
       jl        short M04_L51
       test      r9d,r9d
       je        near ptr M04_L34
       jmp       short M04_L52
M04_L51:
       cmp       rcx,rdx
       ja        near ptr M04_L61
       jmp       short M04_L53
M04_L52:
       shr       eax,18
       mov       [r8],ax
       inc       rcx
       add       r8,2
       dec       r9d
       jmp       short M04_L51
M04_L53:
       mov       eax,[rcx]
       lea       r10d,[rax-8080E0]
       test      r10d,0C0C0F0
       je        short M04_L55
M04_L54:
       test      eax,80808080
       jne       near ptr M04_L27
       jmp       near ptr M04_L21
M04_L55:
       test      eax,200F
       je        short M04_L58
       jmp       near ptr M04_L47
M04_L56:
       lea       eax,[rbx*8]
       sub       r9d,eax
       jmp       near ptr M04_L60
M04_L57:
       mov       [r8],r10w
       shr       eax,10
       movzx     r10d,al
       mov       [r8+2],r10w
       shr       eax,8
       mov       [r8+4],ax
       add       rcx,4
       add       r8,6
       add       r9d,0FFFFFFFD
       jmp       near ptr M04_L60
M04_L58:
       mov       eax,3
       jmp       near ptr M04_L71
M04_L59:
       movzx     r10d,ax
       ror       r10d,8
       add       r10d,0FFFFF70
       cmp       r10d,3FFFFFF
       ja        short M04_L58
       cmp       r9d,2
       jl        near ptr M04_L34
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
M04_L60:
       cmp       rcx,rdx
       jbe       near ptr M04_L20
M04_L61:
       sub       edx,ecx
       add       edx,4
       test      edx,edx
       jle       near ptr M04_L69
M04_L62:
       movzx     eax,byte ptr [rcx]
       cmp       eax,7F
       ja        short M04_L64
       test      r9d,r9d
       je        near ptr M04_L34
       mov       [r8],ax
       inc       rcx
       add       r8,2
       dec       edx
M04_L63:
       dec       r9d
       jmp       near ptr M04_L66
M04_L64:
       add       eax,0FFFFFF3E
       cmp       al,1D
       ja        short M04_L65
       cmp       edx,2
       jl        near ptr M04_L70
       movzx     r10d,byte ptr [rcx+1]
       lea       ebx,[r10-80]
       movzx     ebx,bl
       cmp       ebx,3F
       jg        near ptr M04_L58
       test      r9d,r9d
       je        near ptr M04_L34
       shl       eax,6
       add       eax,r10d
       mov       [r8],ax
       add       rcx,2
       add       r8,2
       add       edx,0FFFFFFFE
       jmp       short M04_L63
M04_L65:
       cmp       al,2D
       ja        near ptr M04_L68
       cmp       edx,3
       jl        near ptr M04_L67
       movzx     r10d,byte ptr [rcx+1]
       movzx     ebx,byte ptr [rcx+2]
       lea       esi,[r10-80]
       movzx     esi,sil
       cmp       esi,3F
       jg        near ptr M04_L58
       lea       esi,[rbx-80]
       movzx     esi,sil
       cmp       esi,3F
       jg        near ptr M04_L58
       shl       eax,0C
       shl       r10d,6
       add       eax,r10d
       cmp       eax,20800
       jb        near ptr M04_L58
       add       eax,0FFFD2800
       cmp       eax,800
       jb        near ptr M04_L58
       test      r9d,r9d
       je        near ptr M04_L34
       add       ebx,eax
       add       ebx,0D780
       mov       [r8],bx
       add       rcx,3
       add       r8,2
       add       edx,0FFFFFFFD
       jmp       near ptr M04_L63
M04_L66:
       test      edx,edx
       jg        near ptr M04_L62
       jmp       near ptr M04_L69
M04_L67:
       cmp       edx,2
       jl        near ptr M04_L70
       movzx     edx,byte ptr [rcx+1]
       lea       r10d,[rdx-80]
       movzx     r10d,r10b
       cmp       r10d,3F
       jg        near ptr M04_L58
       shl       eax,6
       add       eax,edx
       cmp       eax,820
       jb        near ptr M04_L58
       add       eax,0FFFFF4A0
       cmp       eax,1F
       ja        short M04_L70
       jmp       near ptr M04_L58
M04_L68:
       cmp       al,32
       ja        near ptr M04_L58
       cmp       edx,2
       jl        short M04_L70
       movzx     r10d,byte ptr [rcx+1]
       lea       r9d,[r10-80]
       movzx     r9d,r9b
       cmp       r9d,3F
       jg        near ptr M04_L58
       shl       eax,6
       lea       eax,[rax+r10-0C10]
       cmp       eax,0FF
       ja        near ptr M04_L58
       cmp       edx,3
       jl        short M04_L70
       movzx     eax,byte ptr [rcx+2]
       add       eax,0FFFFFF80
       movzx     eax,al
       cmp       eax,3F
       jg        near ptr M04_L58
       cmp       edx,4
       jl        short M04_L70
       movzx     eax,byte ptr [rcx+3]
       add       eax,0FFFFFF80
       movzx     eax,al
       cmp       eax,3F
       jle       near ptr M04_L34
       jmp       near ptr M04_L58
M04_L69:
       xor       eax,eax
       jmp       short M04_L71
M04_L70:
       mov       eax,2
M04_L71:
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
; SharpFFI.Benchmarks.NullTerminatedScanAndDecodeBenchmarks.Baseline_Marshal_PtrToStringUTF8()
;     public string? Baseline_Marshal_PtrToStringUTF8() => Marshal.PtrToStringUTF8((IntPtr)_cstr.Pointer);
;                                                          ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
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
       mov       rbx,[rcx+28]
       test      rbx,0FFFFFFFFFFFF0000
       je        near ptr M00_L04
       mov       rcx,rbx
       call      qword ptr [7FFF5884D0B0]; System.SpanHelpers.IndexOfNullByte(Byte*)
       mov       esi,eax
       mov       r8,15726400108
       mov       rdi,[r8]
       test      rbx,rbx
       je        near ptr M00_L05
       test      esi,esi
       jl        near ptr M00_L06
       lea       r8,[rbp-40]
       lea       r9,[rbp-48]
       mov       rcx,rbx
       mov       edx,esi
       call      qword ptr [7FFF5895D770]; System.Text.Unicode.Utf8Utility.GetPointerToFirstInvalidByte(Byte*, Int32, Int32 ByRef, Int32 ByRef)
       mov       r9d,eax
       sub       r9d,ebx
       mov       r14d,r9d
       add       r14d,[rbp-40]
       cmp       r9d,esi
       jne       near ptr M00_L07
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
       je        near ptr M00_L08
       mov       ecx,esi
       or        ecx,r14d
       jl        near ptr M00_L09
       lea       rcx,[rbp-50]
       mov       [rsp+20],rcx
       lea       rcx,[rbp-58]
       mov       [rsp+28],rcx
       mov       rcx,rbx
       mov       edx,esi
       mov       r8,r13
       mov       r9d,r14d
       call      qword ptr [7FFF58844E70]; System.Text.Unicode.Utf8Utility.TranscodeToUtf16(Byte*, Int32, Char*, Int32, Byte* ByRef, Char* ByRef)
       mov       ecx,[rbp-50]
       sub       ecx,ebx
       mov       rdx,[rbp-58]
       sub       rdx,r13
       mov       r8,rdx
       shr       r8,3F
       add       rdx,r8
       sar       rdx,1
       cmp       ecx,esi
       jne       near ptr M00_L10
M00_L01:
       xor       ecx,ecx
       mov       [rbp-38],rcx
       jmp       short M00_L03
M00_L02:
       mov       r15,166B1200008
M00_L03:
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
M00_L04:
       xor       r15d,r15d
       jmp       short M00_L03
M00_L05:
       mov       ecx,0A
       mov       edx,31
       call      qword ptr [7FFF58A76070]
       int       3
M00_L06:
       mov       ecx,1B
       mov       edx,0D
       call      qword ptr [7FFF589F5920]
       int       3
M00_L07:
       mov       rcx,rdi
       mov       rdx,rbx
       mov       r8d,esi
       call      qword ptr [7FFF58A768C8]
       add       r14d,eax
       jns       near ptr M00_L00
       call      qword ptr [7FFF58A768E0]
       int       3
M00_L08:
       mov       ecx,0E
       mov       edx,31
       call      qword ptr [7FFF58A76070]
       int       3
M00_L09:
       mov       ecx,10
       mov       edx,0D
       call      qword ptr [7FFF589F5920]
       int       3
M00_L10:
       mov       [rsp+20],r14d
       mov       [rsp+28],ecx
       mov       [rsp+30],edx
       mov       dword ptr [rsp+38],1
       mov       rcx,rdi
       mov       rdx,rbx
       mov       r8d,esi
       mov       r9,r13
       call      qword ptr [7FFF58A76088]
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
       call      qword ptr [7FFF58A76940]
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
       vptest    xmm0,xmmword ptr [7FFF586EDEE0]
       jne       near ptr M02_L02
       lea       rbx,[r11+r10-10]
       lea       rax,[r11+10]
       and       rax,0FFFFFFFFFFFFFFF0
       vmovdqa   xmm0,xmmword ptr [rax]
       vptest    xmm0,xmmword ptr [7FFF586EDEE0]
       jne       near ptr M02_L01
M02_L10:
       add       rax,10
       cmp       rax,rbx
       ja        near ptr M02_L01
       vmovdqa   xmm0,xmmword ptr [rax]
       vptest    xmm0,xmmword ptr [7FFF586EDEE0]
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
       vptest    xmm0,xmmword ptr [7FFF586ECEA0]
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
       vptest    xmm0,xmmword ptr [7FFF586ECEA0]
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
       vptestmd  k1,zmm0,dword bcst [7FFF586ECEA0]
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
       vptestmd  k1,zmm0,dword bcst [7FFF586ECEA0]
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
       vptest    ymm0,ymmword ptr [7FFF586ECEC0]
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
       vptest    ymm0,ymmword ptr [7FFF586ECEC0]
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
; SharpFFI.Benchmarks.NullTerminatedScanAndDecodeBenchmarks.Utf16CString_ToString()
;     public string Utf16CString_ToString() => _utf16Cstr.ToString();
;                                              ^^^^^^^^^^^^^^^^^^^^^
       push      rbx
       sub       rsp,30
       xor       eax,eax
       mov       [rsp+20],rax
       add       rcx,30
       mov       rbx,[rcx]
       test      rbx,rbx
       je        short M00_L01
       cmp       word ptr [rbx],0
       je        short M00_L01
       mov       rcx,rbx
       call      qword ptr [7FFF58686658]; System.SpanHelpers.IndexOfNullCharacter(Char*)
       test      eax,eax
       jl        short M00_L02
       test      eax,eax
       je        short M00_L03
       mov       [rsp+20],rbx
       mov       [rsp+28],eax
       lea       rcx,[rsp+20]
       call      System.String.Ctor(System.ReadOnlySpan`1<Char>)
M00_L00:
       nop
       add       rsp,30
       pop       rbx
       ret
M00_L01:
       mov       rax,29AA41A0008
       jmp       short M00_L00
M00_L02:
       call      qword ptr [7FFF58857D50]
       int       3
M00_L03:
       mov       rax,29AA41A0008
       jmp       short M00_L00
; Total bytes of code 104
```
```assembly
; System.SpanHelpers.IndexOfNullCharacter(Char*)
       push      rbx
       sub       rsp,20
       xor       ebx,ebx
       mov       eax,7FFFFFFF
       test      cl,1
       jne       near ptr M01_L06
       mov       eax,ecx
       neg       eax
       mov       edx,eax
       shr       edx,1F
       add       eax,edx
       sar       eax,1
       and       rax,7
       cmp       rax,4
       jge       near ptr M01_L05
M01_L00:
       test      rax,rax
       jg        near ptr M01_L07
       cmp       rbx,7FFFFFFF
       jge       near ptr M01_L17
       lea       rax,[rcx+rbx*2]
       test      al,1F
       je        short M01_L01
       vxorps    xmm0,xmm0,xmm0
       vpcmpeqw  xmm0,xmm0,[rcx+rbx*2]
       vpmovmskb eax,xmm0
       test      eax,eax
       jne       near ptr M01_L13
       add       rbx,8
M01_L01:
       lea       rax,[rcx+rbx*2]
       test      al,3F
       jne       near ptr M01_L08
M01_L02:
       mov       rax,rbx
       neg       rax
       add       rax,7FFFFFFF
       and       rax,0FFFFFFFFFFFFFFE0
       jle       near ptr M01_L10
M01_L03:
       vmovups   zmm0,[rcx+rbx*2]
       vptestnmw k1,zmm0,zmm0
       kortestd  k1,k1
       je        near ptr M01_L09
       kmovd     ecx,k1
       xor       eax,eax
       tzcnt     rax,rcx
       mov       eax,eax
       add       eax,ebx
M01_L04:
       vzeroupper
       add       rsp,20
       pop       rbx
       ret
M01_L05:
       cmp       word ptr [rcx+rbx*2],0
       je        near ptr M01_L21
       cmp       word ptr [rcx+rbx*2+2],0
       je        near ptr M01_L20
       cmp       word ptr [rcx+rbx*2+4],0
       je        near ptr M01_L19
       cmp       word ptr [rcx+rbx*2+6],0
       je        near ptr M01_L18
       add       rbx,4
       add       rax,0FFFFFFFFFFFFFFFC
M01_L06:
       cmp       rax,4
       jge       short M01_L05
       jmp       near ptr M01_L00
M01_L07:
       cmp       word ptr [rcx+rbx*2],0
       je        near ptr M01_L21
       inc       rbx
       dec       rax
       jmp       near ptr M01_L00
M01_L08:
       vxorps    ymm0,ymm0,ymm0
       vpcmpeqw  ymm0,ymm0,[rcx+rbx*2]
       vpmovmskb eax,ymm0
       test      eax,eax
       jne       near ptr M01_L14
       add       rbx,10
       jmp       near ptr M01_L02
M01_L09:
       add       rbx,20
       add       rax,0FFFFFFFFFFFFFFE0
       test      rax,rax
       jg        near ptr M01_L03
M01_L10:
       mov       rax,rbx
       neg       rax
       add       rax,7FFFFFFF
       and       rax,0FFFFFFFFFFFFFFF0
       jle       short M01_L11
       vxorps    ymm0,ymm0,ymm0
       vpcmpeqw  ymm0,ymm0,[rcx+rbx*2]
       vpmovmskb eax,ymm0
       test      eax,eax
       jne       short M01_L15
       add       rbx,10
M01_L11:
       mov       rax,rbx
       neg       rax
       add       rax,7FFFFFFF
       and       rax,0FFFFFFFFFFFFFFF8
       jle       short M01_L12
       vxorps    xmm0,xmm0,xmm0
       vpcmpeqw  xmm0,xmm0,[rcx+rbx*2]
       vpmovmskb eax,xmm0
       test      eax,eax
       jne       short M01_L16
       add       rbx,8
M01_L12:
       cmp       rbx,7FFFFFFF
       jge       short M01_L17
       mov       rax,rbx
       neg       rax
       add       rax,7FFFFFFF
       jmp       near ptr M01_L06
M01_L13:
       xor       ecx,ecx
       tzcnt     ecx,eax
       shr       ecx,1
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M01_L04
M01_L14:
       tzcnt     eax,eax
       shr       eax,1
       add       eax,ebx
       jmp       near ptr M01_L04
M01_L15:
       xor       ecx,ecx
       tzcnt     ecx,eax
       shr       ecx,1
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M01_L04
M01_L16:
       xor       ecx,ecx
       tzcnt     ecx,eax
       shr       ecx,1
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M01_L04
M01_L17:
       call      qword ptr [7FFF58A86238]
       int       3
M01_L18:
       lea       eax,[rbx+3]
       jmp       near ptr M01_L04
M01_L19:
       lea       eax,[rbx+2]
       jmp       near ptr M01_L04
M01_L20:
       lea       eax,[rbx+1]
       jmp       near ptr M01_L04
M01_L21:
       mov       eax,ebx
       jmp       near ptr M01_L04
; Total bytes of code 526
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
       call      qword ptr [7FFF58685818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rdi
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M02_L00:
       mov       rax,29AA41A0008
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 88
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M03_L10
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M03_L10
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       jbe       short M03_L04
       cmp       r8,40
       ja        near ptr M03_L07
M03_L00:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       ja        short M03_L03
M03_L01:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
M03_L02:
       vzeroupper
       ret
M03_L03:
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       jbe       short M03_L01
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       short M03_L01
M03_L04:
       test      r8b,18
       je        short M03_L05
       mov       rdx,[rdx]
       mov       [rcx],rdx
       mov       rcx,[rax-8]
       mov       [r10-8],rcx
       jmp       short M03_L02
M03_L05:
       test      r8b,4
       je        short M03_L06
       mov       edx,[rdx]
       mov       [rcx],edx
       mov       ecx,[rax-4]
       mov       [r10-4],ecx
       jmp       short M03_L02
M03_L06:
       test      r8,r8
       je        short M03_L02
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M03_L02
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       short M03_L02
M03_L07:
       cmp       r8,800
       ja        short M03_L11
       cmp       r8,100
       jb        short M03_L08
       mov       r9,rcx
       and       r9,3F
       neg       r9
       add       r9,40
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rdx,r9
       add       rcx,r9
       sub       r8,r9
M03_L08:
       mov       r9,r8
       shr       r9,6
M03_L09:
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M03_L09
       and       r8,3F
       cmp       r8,10
       ja        near ptr M03_L00
       jmp       near ptr M03_L01
M03_L10:
       cmp       rcx,rdx
       jne       short M03_L11
       cmp       [rdx],dl
       jmp       near ptr M03_L02
M03_L11:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFF586866E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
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

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.NullTerminatedScanAndDecodeBenchmarks.Baseline_Marshal_PtrToStringUni()
;     public string? Baseline_Marshal_PtrToStringUni() => Marshal.PtrToStringUni((IntPtr)_utf16Cstr.Pointer);
;                                                         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       sub       rsp,28
       mov       rcx,[rcx+30]
       test      rcx,0FFFFFFFFFFFF0000
       je        short M00_L01
       call      System.String.Ctor(Char*)
M00_L00:
       nop
       add       rsp,28
       ret
M00_L01:
       xor       eax,eax
       jmp       short M00_L00
; Total bytes of code 32
```
```assembly
; System.String.Ctor(Char*)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       test      rbx,rbx
       je        short M01_L00
       mov       rcx,rbx
       call      qword ptr [7FFF58686658]; System.SpanHelpers.IndexOfNullCharacter(Char*)
       test      eax,eax
       je        short M01_L00
       movsxd    rdx,eax
       mov       rcx,offset MT_System.String
       call      00007FFFB83150F0
       mov       rsi,rax
       lea       rcx,[rsi+0C]
       mov       r8d,[rsi+8]
       add       r8,r8
       mov       rdx,rbx
       call      qword ptr [7FFF58685818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M01_L00:
       mov       rax,1EB241A0008
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 95
```
```assembly
; System.SpanHelpers.IndexOfNullCharacter(Char*)
       push      rbx
       sub       rsp,20
       xor       ebx,ebx
       mov       eax,7FFFFFFF
       test      cl,1
       jne       near ptr M02_L06
       mov       eax,ecx
       neg       eax
       mov       edx,eax
       shr       edx,1F
       add       eax,edx
       sar       eax,1
       and       rax,7
       cmp       rax,4
       jge       near ptr M02_L05
M02_L00:
       test      rax,rax
       jg        near ptr M02_L07
       cmp       rbx,7FFFFFFF
       jge       near ptr M02_L17
       lea       rax,[rcx+rbx*2]
       test      al,1F
       jne       near ptr M02_L08
M02_L01:
       lea       rax,[rcx+rbx*2]
       test      al,3F
       je        short M02_L02
       vxorps    ymm0,ymm0,ymm0
       vpcmpeqw  ymm0,ymm0,[rcx+rbx*2]
       vpmovmskb eax,ymm0
       test      eax,eax
       jne       near ptr M02_L14
       add       rbx,10
M02_L02:
       mov       rax,rbx
       neg       rax
       add       rax,7FFFFFFF
       and       rax,0FFFFFFFFFFFFFFE0
       jle       near ptr M02_L10
M02_L03:
       vmovups   zmm0,[rcx+rbx*2]
       vptestnmw k1,zmm0,zmm0
       kortestd  k1,k1
       je        near ptr M02_L09
       kmovd     ecx,k1
       xor       eax,eax
       tzcnt     rax,rcx
       mov       eax,eax
       add       eax,ebx
M02_L04:
       vzeroupper
       add       rsp,20
       pop       rbx
       ret
M02_L05:
       cmp       word ptr [rcx+rbx*2],0
       je        near ptr M02_L21
       cmp       word ptr [rcx+rbx*2+2],0
       je        near ptr M02_L20
       cmp       word ptr [rcx+rbx*2+4],0
       je        near ptr M02_L19
       cmp       word ptr [rcx+rbx*2+6],0
       je        near ptr M02_L18
       add       rbx,4
       add       rax,0FFFFFFFFFFFFFFFC
M02_L06:
       cmp       rax,4
       jge       short M02_L05
       jmp       near ptr M02_L00
M02_L07:
       cmp       word ptr [rcx+rbx*2],0
       je        near ptr M02_L21
       inc       rbx
       dec       rax
       jmp       near ptr M02_L00
M02_L08:
       vxorps    xmm0,xmm0,xmm0
       vpcmpeqw  xmm0,xmm0,[rcx+rbx*2]
       vpmovmskb eax,xmm0
       test      eax,eax
       jne       near ptr M02_L13
       add       rbx,8
       jmp       near ptr M02_L01
M02_L09:
       add       rbx,20
       add       rax,0FFFFFFFFFFFFFFE0
       test      rax,rax
       jg        near ptr M02_L03
M02_L10:
       mov       rax,rbx
       neg       rax
       add       rax,7FFFFFFF
       and       rax,0FFFFFFFFFFFFFFF0
       jle       short M02_L11
       vxorps    ymm0,ymm0,ymm0
       vpcmpeqw  ymm0,ymm0,[rcx+rbx*2]
       vpmovmskb eax,ymm0
       test      eax,eax
       jne       short M02_L15
       add       rbx,10
M02_L11:
       mov       rax,rbx
       neg       rax
       add       rax,7FFFFFFF
       and       rax,0FFFFFFFFFFFFFFF8
       jle       short M02_L12
       vxorps    xmm0,xmm0,xmm0
       vpcmpeqw  xmm0,xmm0,[rcx+rbx*2]
       vpmovmskb eax,xmm0
       test      eax,eax
       jne       short M02_L16
       add       rbx,8
M02_L12:
       cmp       rbx,7FFFFFFF
       jge       short M02_L17
       mov       rax,rbx
       neg       rax
       add       rax,7FFFFFFF
       jmp       near ptr M02_L06
M02_L13:
       tzcnt     eax,eax
       shr       eax,1
       add       eax,ebx
       jmp       near ptr M02_L04
M02_L14:
       xor       ecx,ecx
       tzcnt     ecx,eax
       shr       ecx,1
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M02_L04
M02_L15:
       xor       ecx,ecx
       tzcnt     ecx,eax
       shr       ecx,1
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M02_L04
M02_L16:
       xor       ecx,ecx
       tzcnt     ecx,eax
       shr       ecx,1
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M02_L04
M02_L17:
       call      qword ptr [7FFF58A86160]
       int       3
M02_L18:
       lea       eax,[rbx+3]
       jmp       near ptr M02_L04
M02_L19:
       lea       eax,[rbx+2]
       jmp       near ptr M02_L04
M02_L20:
       lea       eax,[rbx+1]
       jmp       near ptr M02_L04
M02_L21:
       mov       eax,ebx
       jmp       near ptr M02_L04
; Total bytes of code 526
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M03_L10
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M03_L10
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       jbe       short M03_L04
       cmp       r8,40
       ja        near ptr M03_L07
M03_L00:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       ja        short M03_L03
M03_L01:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
M03_L02:
       vzeroupper
       ret
M03_L03:
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       jbe       short M03_L01
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       short M03_L01
M03_L04:
       test      r8b,18
       je        short M03_L05
       mov       rdx,[rdx]
       mov       [rcx],rdx
       mov       rcx,[rax-8]
       mov       [r10-8],rcx
       jmp       short M03_L02
M03_L05:
       test      r8b,4
       je        short M03_L06
       mov       edx,[rdx]
       mov       [rcx],edx
       mov       ecx,[rax-4]
       mov       [r10-4],ecx
       jmp       short M03_L02
M03_L06:
       test      r8,r8
       je        short M03_L02
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M03_L02
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       short M03_L02
M03_L07:
       cmp       r8,800
       ja        short M03_L11
       cmp       r8,100
       jb        short M03_L08
       mov       r9,rcx
       and       r9,3F
       neg       r9
       add       r9,40
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rdx,r9
       add       rcx,r9
       sub       r8,r9
M03_L08:
       mov       r9,r8
       shr       r9,6
M03_L09:
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M03_L09
       and       r8,3F
       cmp       r8,10
       ja        near ptr M03_L00
       jmp       near ptr M03_L01
M03_L10:
       cmp       rcx,rdx
       jne       short M03_L11
       cmp       [rdx],dl
       jmp       near ptr M03_L02
M03_L11:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFF586866E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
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

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.NullTerminatedScanAndDecodeBenchmarks.Utf8CString_AsReadOnlyView()
;     public int Utf8CString_AsReadOnlyView() => _cstr.AsReadOnlyView().Length;
;                                                ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       sub       rsp,28
       mov       rcx,[rcx+28]
       test      rcx,rcx
       je        short M00_L01
       call      qword ptr [7FFF5886D0B0]; System.SpanHelpers.IndexOfNullByte(Byte*)
       test      eax,eax
       jl        short M00_L02
M00_L00:
       add       rsp,28
       ret
M00_L01:
       xor       eax,eax
       jmp       short M00_L00
M00_L02:
       call      qword ptr [7FFF58867D50]
       int       3
; Total bytes of code 39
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
       call      qword ptr [7FFF58A96208]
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

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.NullTerminatedScanAndDecodeBenchmarks.Utf16CString_AsReadOnlyView()
;     public int Utf16CString_AsReadOnlyView() => _utf16Cstr.AsReadOnlyView().Length;
;                                                 ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       sub       rsp,28
       mov       rcx,[rcx+30]
       test      rcx,rcx
       je        short M00_L01
       call      qword ptr [7FFF58666658]; System.SpanHelpers.IndexOfNullCharacter(Char*)
       test      eax,eax
       jl        short M00_L02
M00_L00:
       add       rsp,28
       ret
M00_L01:
       xor       eax,eax
       jmp       short M00_L00
M00_L02:
       call      qword ptr [7FFF58837D50]
       int       3
; Total bytes of code 39
```
```assembly
; System.SpanHelpers.IndexOfNullCharacter(Char*)
       push      rbx
       sub       rsp,20
       xor       ebx,ebx
       mov       eax,7FFFFFFF
       test      cl,1
       jne       near ptr M01_L07
       mov       eax,ecx
       neg       eax
       mov       edx,eax
       shr       edx,1F
       add       eax,edx
       sar       eax,1
       and       rax,7
       cmp       rax,4
       jge       near ptr M01_L06
M01_L00:
       test      rax,rax
       jg        near ptr M01_L08
       cmp       rbx,7FFFFFFF
       jge       near ptr M01_L17
       lea       rax,[rcx+rbx*2]
       test      al,1F
       je        short M01_L01
       vxorps    xmm0,xmm0,xmm0
       vpcmpeqw  xmm0,xmm0,[rcx+rbx*2]
       vpmovmskb eax,xmm0
       test      eax,eax
       jne       near ptr M01_L13
       add       rbx,8
M01_L01:
       lea       rax,[rcx+rbx*2]
       test      al,3F
       jne       near ptr M01_L09
M01_L02:
       mov       rax,rbx
       neg       rax
       add       rax,7FFFFFFF
       and       rax,0FFFFFFFFFFFFFFE0
       jle       near ptr M01_L10
       vmovups   zmm0,[rcx+rbx*2]
       vptestnmw k1,zmm0,zmm0
       kortestd  k1,k1
       jne       short M01_L04
M01_L03:
       add       rbx,20
       add       rax,0FFFFFFFFFFFFFFE0
       test      rax,rax
       jle       near ptr M01_L10
       vmovups   zmm0,[rcx+rbx*2]
       vptestnmw k1,zmm0,zmm0
       kortestd  k1,k1
       je        short M01_L03
M01_L04:
       vptestnmw k1,zmm0,zmm0
       kmovd     ecx,k1
       xor       eax,eax
       tzcnt     rax,rcx
       mov       eax,eax
       add       eax,ebx
M01_L05:
       vzeroupper
       add       rsp,20
       pop       rbx
       ret
M01_L06:
       cmp       word ptr [rcx+rbx*2],0
       je        near ptr M01_L21
       cmp       word ptr [rcx+rbx*2+2],0
       je        near ptr M01_L20
       cmp       word ptr [rcx+rbx*2+4],0
       je        near ptr M01_L19
       cmp       word ptr [rcx+rbx*2+6],0
       je        near ptr M01_L18
       add       rbx,4
       add       rax,0FFFFFFFFFFFFFFFC
M01_L07:
       cmp       rax,4
       jge       short M01_L06
       jmp       near ptr M01_L00
M01_L08:
       cmp       word ptr [rcx+rbx*2],0
       je        near ptr M01_L21
       inc       rbx
       dec       rax
       jmp       near ptr M01_L00
M01_L09:
       vxorps    ymm0,ymm0,ymm0
       vpcmpeqw  ymm0,ymm0,[rcx+rbx*2]
       vpmovmskb eax,ymm0
       test      eax,eax
       jne       near ptr M01_L14
       add       rbx,10
       jmp       near ptr M01_L02
M01_L10:
       mov       rax,rbx
       neg       rax
       add       rax,7FFFFFFF
       and       rax,0FFFFFFFFFFFFFFF0
       jle       short M01_L11
       vxorps    ymm0,ymm0,ymm0
       vpcmpeqw  ymm0,ymm0,[rcx+rbx*2]
       vpmovmskb eax,ymm0
       test      eax,eax
       jne       short M01_L15
       add       rbx,10
M01_L11:
       mov       rax,rbx
       neg       rax
       add       rax,7FFFFFFF
       and       rax,0FFFFFFFFFFFFFFF8
       jle       short M01_L12
       vxorps    xmm0,xmm0,xmm0
       vpcmpeqw  xmm0,xmm0,[rcx+rbx*2]
       vpmovmskb eax,xmm0
       test      eax,eax
       jne       short M01_L16
       add       rbx,8
M01_L12:
       cmp       rbx,7FFFFFFF
       jge       short M01_L17
       mov       rax,rbx
       neg       rax
       add       rax,7FFFFFFF
       jmp       near ptr M01_L07
M01_L13:
       xor       ecx,ecx
       tzcnt     ecx,eax
       shr       ecx,1
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M01_L05
M01_L14:
       tzcnt     eax,eax
       shr       eax,1
       add       eax,ebx
       jmp       near ptr M01_L05
M01_L15:
       xor       ecx,ecx
       tzcnt     ecx,eax
       shr       ecx,1
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M01_L05
M01_L16:
       xor       ecx,ecx
       tzcnt     ecx,eax
       shr       ecx,1
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M01_L05
M01_L17:
       call      qword ptr [7FFF58A661D8]
       int       3
M01_L18:
       lea       eax,[rbx+3]
       jmp       near ptr M01_L05
M01_L19:
       lea       eax,[rbx+2]
       jmp       near ptr M01_L05
M01_L20:
       lea       eax,[rbx+1]
       jmp       near ptr M01_L05
M01_L21:
       mov       eax,ebx
       jmp       near ptr M01_L05
; Total bytes of code 548
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.NullTerminatedScanAndDecodeBenchmarks.Utf8CString_ToString_UnknownLength()
;     public string Utf8CString_ToString_UnknownLength() => _cstr.ToString();
;                                                           ^^^^^^^^^^^^^^^^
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
       mov       [rbp-40],rax
       add       rcx,28
       mov       rbx,[rcx]
       test      rbx,rbx
       je        near ptr M00_L04
       cmp       byte ptr [rbx],0
       je        near ptr M00_L04
       mov       rcx,rbx
       call      qword ptr [7FFF5884D0B0]; System.SpanHelpers.IndexOfNullByte(Byte*)
       mov       esi,eax
       test      esi,esi
       jl        near ptr M00_L05
       test      esi,esi
       je        near ptr M00_L11
       mov       r8,1AE94000108
       mov       rdi,[r8]
       mov       [rbp-38],rbx
       test      rbx,rbx
       je        near ptr M00_L06
       lea       r8,[rbp-48]
       lea       r9,[rbp-50]
       mov       rcx,rbx
       mov       edx,esi
       call      qword ptr [7FFF5895D770]; System.Text.Unicode.Utf8Utility.GetPointerToFirstInvalidByte(Byte*, Int32, Int32 ByRef, Int32 ByRef)
       mov       r9d,eax
       sub       r9d,ebx
       mov       r14d,r9d
       add       r14d,[rbp-48]
       cmp       r9d,esi
       jne       near ptr M00_L07
M00_L00:
       test      r14d,r14d
       je        near ptr M00_L02
       movsxd    rdx,r14d
       mov       rcx,offset MT_System.String
       call      00007FFFB83150F0
       mov       r15,rax
       cmp       [r15],r15b
       lea       rcx,[r15+0C]
       mov       [rbp-40],rcx
       mov       r13,[rbp-40]
       test      r13,r13
       je        near ptr M00_L08
       mov       ecx,esi
       or        ecx,r14d
       jl        near ptr M00_L09
       lea       rcx,[rbp-58]
       mov       [rsp+20],rcx
       lea       rcx,[rbp-60]
       mov       [rsp+28],rcx
       mov       rcx,rbx
       mov       edx,esi
       mov       r8,r13
       mov       r9d,r14d
       call      qword ptr [7FFF58844E70]; System.Text.Unicode.Utf8Utility.TranscodeToUtf16(Byte*, Int32, Char*, Int32, Byte* ByRef, Char* ByRef)
       mov       ecx,[rbp-58]
       sub       ecx,ebx
       mov       rdx,[rbp-60]
       sub       rdx,r13
       mov       r8,rdx
       shr       r8,3F
       add       rdx,r8
       sar       rdx,1
       cmp       ecx,esi
       jne       near ptr M00_L10
M00_L01:
       xor       ecx,ecx
       mov       [rbp-40],rcx
       jmp       short M00_L03
M00_L02:
       mov       r15,1BE430A0008
M00_L03:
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
M00_L04:
       mov       r15,1BE430A0008
       jmp       short M00_L03
M00_L05:
       call      qword ptr [7FFF58847D50]
       int       3
M00_L06:
       mov       ecx,0A
       mov       edx,31
       call      qword ptr [7FFF58A76160]
       int       3
M00_L07:
       mov       rcx,rdi
       mov       rdx,rbx
       mov       r8d,esi
       call      qword ptr [7FFF58A76B38]
       add       r14d,eax
       jns       near ptr M00_L00
       call      qword ptr [7FFF58A76B50]
       int       3
M00_L08:
       mov       ecx,0E
       mov       edx,31
       call      qword ptr [7FFF58A76160]
       int       3
M00_L09:
       mov       ecx,10
       mov       edx,0D
       call      qword ptr [7FFF589F5920]
       int       3
M00_L10:
       mov       [rsp+20],r14d
       mov       [rsp+28],ecx
       mov       [rsp+30],edx
       mov       dword ptr [rsp+38],1
       mov       rcx,rdi
       mov       rdx,rbx
       mov       r8d,esi
       mov       r9,r13
       call      qword ptr [7FFF58A76178]
       jmp       near ptr M00_L01
M00_L11:
       mov       r15,1BE430A0008
       jmp       near ptr M00_L03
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
       call      qword ptr [7FFF58A76A30]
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
       vptest    xmm0,xmmword ptr [7FFF586EEAE0]
       jne       near ptr M02_L02
       lea       rbx,[r11+r10-10]
       lea       rax,[r11+10]
       and       rax,0FFFFFFFFFFFFFFF0
       vmovdqa   xmm0,xmmword ptr [rax]
       vptest    xmm0,xmmword ptr [7FFF586EEAE0]
       jne       near ptr M02_L01
M02_L10:
       add       rax,10
       cmp       rax,rbx
       ja        near ptr M02_L01
       vmovdqa   xmm0,xmmword ptr [rax]
       vptest    xmm0,xmmword ptr [7FFF586EEAE0]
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
       vbroadcastss zmm1,dword ptr [7FFF586ED5E0]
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
       vptest    ymm0,ymmword ptr [7FFF586ED600]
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
       vptest    ymm0,ymmword ptr [7FFF586ED600]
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
       vptest    xmm0,xmmword ptr [7FFF586ED600]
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
       vptest    xmm0,xmmword ptr [7FFF586ED600]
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
; SharpFFI.Benchmarks.NullTerminatedScanAndDecodeBenchmarks.NativeUtf8CString_ToString_KnownLength()
;     public string NativeUtf8CString_ToString_KnownLength() => _nativeStr.ToString();
;                                                               ^^^^^^^^^^^^^^^^^^^^^
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,50
       xor       eax,eax
       mov       [rsp+48],rax
       mov       [rsp+40],rax
       mov       r8,[rcx+8]
       mov       ebx,[r8+10]
       test      ebx,ebx
       je        near ptr M00_L06
       mov       r9,28F20400108
       mov       rsi,[r9]
       mov       rdi,[r8+8]
       test      ebx,ebx
       jl        near ptr M00_L03
       mov       [rsp+48],rdi
       test      rdi,rdi
       je        near ptr M00_L04
       lea       r8,[rsp+38]
       lea       r9,[rsp+30]
       mov       rcx,rdi
       mov       edx,ebx
       call      qword ptr [7FFF5894D770]; System.Text.Unicode.Utf8Utility.GetPointerToFirstInvalidByte(Byte*, Int32, Int32 ByRef, Int32 ByRef)
       mov       r9d,eax
       sub       r9d,edi
       mov       ebp,r9d
       add       ebp,[rsp+38]
       cmp       r9d,ebx
       jne       short M00_L05
M00_L00:
       test      ebp,ebp
       je        short M00_L01
       movsxd    rcx,ebp
       call      qword ptr [7FFF58666670]; System.String.FastAllocateString(IntPtr)
       mov       r14,rax
       cmp       [r14],r14b
       lea       r9,[r14+0C]
       mov       [rsp+40],r9
       mov       r9,[rsp+40]
       mov       [rsp+20],ebp
       mov       rdx,rdi
       mov       r8d,ebx
       mov       rcx,rsi
       call      qword ptr [7FFF5876CCF8]; System.Text.UTF8Encoding.GetChars(Byte*, Int32, Char*, Int32)
       xor       ecx,ecx
       mov       [rsp+40],rcx
       mov       rax,r14
       jmp       short M00_L02
M00_L01:
       mov       rax,29ECF460008
M00_L02:
       add       rsp,50
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M00_L03:
       call      qword ptr [7FFF58837D50]
       int       3
M00_L04:
       mov       ecx,0A
       mov       edx,31
       call      qword ptr [7FFF58A660B8]
       int       3
M00_L05:
       mov       rcx,rsi
       mov       rdx,rdi
       mov       r8d,ebx
       call      qword ptr [7FFF58A66A18]
       add       ebp,eax
       jns       short M00_L00
       call      qword ptr [7FFF58A66A30]
       int       3
M00_L06:
       mov       rax,29ECF460008
       jmp       short M00_L02
; Total bytes of code 263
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
       jb        near ptr M01_L09
       vmovups   zmm0,[rax]
       vpmovb2m  k1,zmm0
       kmovq     rbx,k1
       test      rbx,rbx
       jne       short M01_L02
       lea       rbx,[r11+r10-40]
       add       r11,40
       mov       rax,r11
       and       rax,0FFFFFFFFFFFFFFC0
       vmovdqa32 zmm0,[rax]
       vpmovb2m  k1,zmm0
       kmovq     r11,k1
       test      r11,r11
       jne       short M01_L01
M01_L00:
       add       rax,40
       cmp       rax,rbx
       ja        short M01_L01
       vmovdqa32 zmm0,[rax]
       vpmovb2m  k1,zmm0
       kmovq     r11,k1
       test      r11,r11
       je        short M01_L00
M01_L01:
       sub       r10,rax
       add       r10,rcx
M01_L02:
       cmp       r10,8
       jb        short M01_L04
M01_L03:
       mov       r11d,[rax]
       mov       ebx,[rax+4]
       mov       esi,r11d
       or        esi,ebx
       test      esi,80808080
       jne       near ptr M01_L13
       add       rax,8
       add       r10,0FFFFFFFFFFFFFFF8
       cmp       r10,8
       jae       short M01_L03
M01_L04:
       test      r10b,4
       je        short M01_L05
       mov       r11d,[rax]
       test      r11d,80808080
       jne       near ptr M01_L14
       add       rax,4
M01_L05:
       test      r10b,2
       je        short M01_L06
       movzx     r11d,word ptr [rax]
       test      r11d,80808080
       jne       near ptr M01_L14
       add       rax,2
M01_L06:
       test      r10b,1
       je        short M01_L07
       lea       r11,[rax+1]
       cmp       byte ptr [rax],0
       cmovge    rax,r11
M01_L07:
       sub       rax,rcx
       add       rcx,rax
       sub       edx,eax
       jne       near ptr M01_L16
       xor       edx,edx
       mov       [r8],edx
       mov       [r9],edx
M01_L08:
       mov       rax,rcx
       vzeroupper
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M01_L09:
       cmp       r10,40
       jae       short M01_L11
       cmp       r10,20
       jb        near ptr M01_L02
       vmovups   xmm0,[rax]
       vptest    xmm0,xmmword ptr [7FFF586DDD40]
       jne       near ptr M01_L02
       lea       rbx,[r11+r10-10]
       lea       rax,[r11+10]
       and       rax,0FFFFFFFFFFFFFFF0
       vmovdqa   xmm0,xmmword ptr [rax]
       vptest    xmm0,xmmword ptr [7FFF586DDD40]
       jne       near ptr M01_L01
M01_L10:
       add       rax,10
       cmp       rax,rbx
       ja        near ptr M01_L01
       vmovdqa   xmm0,xmmword ptr [rax]
       vptest    xmm0,xmmword ptr [7FFF586DDD40]
       jne       near ptr M01_L01
       jmp       short M01_L10
M01_L11:
       vmovups   ymm0,[rax]
       vpmovmskb ebx,ymm0
       test      ebx,ebx
       jne       near ptr M01_L02
       lea       rbx,[r11+r10-20]
       lea       rax,[r11+20]
       and       rax,0FFFFFFFFFFFFFFE0
       vmovdqa   ymm0,ymmword ptr [rax]
       vpmovmskb r11d,ymm0
       test      r11d,r11d
       jne       near ptr M01_L01
M01_L12:
       add       rax,20
       cmp       rax,rbx
       ja        near ptr M01_L01
       vmovdqa   ymm0,ymmword ptr [rax]
       vpmovmskb r11d,ymm0
       test      r11d,r11d
       jne       near ptr M01_L01
       jmp       short M01_L12
M01_L13:
       test      r11d,80808080
       je        short M01_L15
M01_L14:
       and       r11d,80808080
       xor       r10d,r10d
       tzcnt     r10d,r11d
       shr       r10d,3
       add       rax,r10
       jmp       near ptr M01_L07
M01_L15:
       mov       r11d,ebx
       add       rax,4
       jmp       short M01_L14
M01_L16:
       xor       eax,eax
       xor       r10d,r10d
       cmp       edx,4
       jl        near ptr M01_L44
       mov       edx,edx
       lea       rdx,[rcx+rdx-4]
       cmp       rcx,rdx
       ja        near ptr M01_L43
M01_L17:
       mov       r11d,[rcx]
       jmp       near ptr M01_L38
M01_L18:
       add       rcx,4
       mov       r11,rdx
       sub       r11,rcx
       cmp       r11,10
       jl        near ptr M01_L40
       mov       r11d,[rcx]
       test      r11d,80808080
       jne       short M01_L21
       add       rcx,4
       and       rcx,0FFFFFFFFFFFFFFFC
       lea       r11,[rdx-0C]
M01_L19:
       vmovups   xmm0,[rcx]
       vpmovmskb ebx,xmm0
       test      ebx,ebx
       jne       short M01_L20
       add       rcx,10
       cmp       rcx,r11
       jbe       short M01_L19
       jmp       near ptr M01_L40
M01_L20:
       xor       r11d,r11d
       tzcnt     r11d,ebx
       add       rcx,r11
       cmp       rcx,rdx
       ja        near ptr M01_L43
       jmp       near ptr M01_L29
M01_L21:
       and       r11d,80808080
       tzcnt     r11d,r11d
       shr       r11d,3
       add       rcx,r11
       cmp       rdx,rcx
       jb        near ptr M01_L43
       jmp       near ptr M01_L29
M01_L22:
       cmp       r11b,2
       jb        near ptr M01_L52
       jmp       short M01_L25
M01_L23:
       dec       eax
       test      r11d,800000
       je        short M01_L27
       jmp       short M01_L26
M01_L24:
       add       rcx,4
       add       eax,0FFFFFFFE
       cmp       rcx,rdx
       ja        near ptr M01_L43
       mov       r11d,[rcx]
       mov       ebx,r11d
       and       ebx,0C0FF
       add       ebx,0FFFF7F3E
       cmp       ebx,1D
       ja        near ptr M01_L38
M01_L25:
       mov       ebx,r11d
       and       ebx,0C0FF0000
       add       ebx,7F3E0000
       cmp       ebx,1D0000
       jbe       short M01_L24
       jmp       short M01_L23
M01_L26:
       add       rcx,2
       jmp       near ptr M01_L40
M01_L27:
       test      r11d,r11d
       jge       short M01_L28
       add       rcx,3
       cmp       rcx,rdx
       ja        near ptr M01_L40
       jmp       short M01_L29
M01_L28:
       add       rcx,4
       jmp       near ptr M01_L40
M01_L29:
       mov       r11d,[rcx]
       add       r11d,0FFFF7F40
       test      r11d,0C0E0
       je        near ptr M01_L22
       add       r11d,0FF7FFFE0
       test      r11d,0C0C0F0
       jne       near ptr M01_L42
       jmp       near ptr M01_L39
M01_L30:
       lea       ebx,[r11-200D]
       test      ebx,200F
       je        near ptr M01_L52
M01_L31:
       sar       r11d,1F
       movsxd    r11,r11d
       lea       rcx,[rcx+r11+4]
       add       eax,0FFFFFFFE
M01_L32:
       mov       r11,rdx
       sub       r11,rcx
       cmp       r11,5
       jl        near ptr M01_L37
       mov       r11,[rcx]
       mov       ebx,r11d
       mov       rsi,0C0F0C0C0F0C0C0F0
       and       rsi,r11
       mov       rdi,80E08080E08080E0
       cmp       rsi,rdi
       jne       near ptr M01_L34
       cmp       byte ptr [rcx+8],0C0
       jge       near ptr M01_L34
       test      r11d,200F
       je        near ptr M01_L52
       lea       esi,[r11-200D]
       test      esi,200F
       je        near ptr M01_L52
       shr       r11,18
       test      r11d,200F
       je        short M01_L33
       mov       ebp,ebx
       mov       rbx,r11
       mov       r11d,ebp
       lea       esi,[rbx-200D]
       test      esi,200F
       je        near ptr M01_L31
       shr       rbx,18
       test      ebx,200F
       je        near ptr M01_L31
       add       ebx,0FFFFDFF3
       test      ebx,200F
       je        near ptr M01_L31
       add       rcx,9
       add       eax,0FFFFFFFA
       jmp       near ptr M01_L32
M01_L33:
       mov       r11d,ebx
       jmp       near ptr M01_L31
M01_L34:
       mov       rsi,0C0C0F0C0C0F0
       and       rsi,r11
       mov       rdi,8080E08080E0
       cmp       rsi,rdi
       jne       short M01_L36
       test      r11d,200F
       je        near ptr M01_L52
       lea       esi,[r11-200D]
       test      esi,200F
       je        near ptr M01_L52
       shr       r11,18
       test      r11d,200F
       je        short M01_L35
       mov       ebp,ebx
       mov       rbx,r11
       mov       r11d,ebp
       add       ebx,0FFFFDFF3
       test      ebx,200F
       je        near ptr M01_L31
       jmp       short M01_L41
M01_L35:
       mov       r11d,ebx
       jmp       near ptr M01_L31
M01_L36:
       lea       r11d,[rbx-8080E0]
       test      r11d,0C0C0F0
       mov       r11d,ebx
       je        short M01_L39
       jmp       short M01_L38
M01_L37:
       cmp       rcx,rdx
       ja        near ptr M01_L43
       mov       ebx,[rcx]
       lea       r11d,[rbx-8080E0]
       test      r11d,0C0C0F0
       mov       r11d,ebx
       je        short M01_L39
M01_L38:
       test      r11d,80808080
       jne       near ptr M01_L21
       jmp       near ptr M01_L18
M01_L39:
       test      r11d,200F
       je        near ptr M01_L52
       jmp       near ptr M01_L30
M01_L40:
       cmp       rcx,rdx
       jbe       near ptr M01_L17
       jmp       short M01_L43
M01_L41:
       add       rcx,6
       add       eax,0FFFFFFFC
       jmp       short M01_L40
M01_L42:
       and       r11d,0C0C0FFFF
       cmp       r11d,80003FFF
       jg        near ptr M01_L52
       ror       r11d,8
       add       r11d,0EF7FFFF0
       cmp       r11d,3FFFFFF
       ja        near ptr M01_L52
       add       rcx,4
       add       eax,0FFFFFFFE
       dec       r10d
       jmp       short M01_L40
M01_L43:
       sub       rdx,rcx
       add       rdx,4
       jmp       near ptr M01_L51
M01_L44:
       mov       edx,edx
       test      rdx,rdx
       je        near ptr M01_L52
M01_L45:
       movzx     r11d,byte ptr [rcx]
       cmp       r11d,80
       jae       short M01_L46
       inc       rcx
       dec       rdx
       jmp       near ptr M01_L51
M01_L46:
       cmp       rdx,2
       jb        near ptr M01_L52
       movzx     ebx,byte ptr [rcx+1]
       cmp       r11d,0E0
       jae       short M01_L47
       cmp       r11d,0C2
       jb        near ptr M01_L52
       add       ebx,0FFFFFF80
       movzx     r11d,bl
       cmp       r11d,3F
       jg        short M01_L52
       add       rcx,2
       dec       eax
       add       rdx,0FFFFFFFFFFFFFFFE
       jmp       short M01_L51
M01_L47:
       cmp       rdx,3
       jb        short M01_L52
       cmp       r11d,0F0
       jae       short M01_L52
       cmp       r11d,0E0
       jne       short M01_L48
       lea       r11d,[rbx-0A0]
       cmp       r11d,1F
       jbe       short M01_L50
       jmp       short M01_L52
M01_L48:
       cmp       r11d,0ED
       jne       short M01_L49
       lea       r11d,[rbx-80]
       cmp       r11d,1F
       jbe       short M01_L50
       jmp       short M01_L52
M01_L49:
       lea       r11d,[rbx-80]
       movzx     r11d,r11b
       cmp       r11d,3F
       jg        short M01_L52
M01_L50:
       cmp       byte ptr [rcx+2],0C0
       jge       short M01_L52
       add       rcx,3
       add       eax,0FFFFFFFE
       add       rdx,0FFFFFFFFFFFFFFFD
M01_L51:
       test      rdx,rdx
       jne       near ptr M01_L45
M01_L52:
       mov       [r8],eax
       mov       [r9],r10d
       jmp       near ptr M01_L08
; Total bytes of code 1552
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
       je        short M03_L01
       test      rdi,rdi
       je        short M03_L02
       mov       ecx,esi
       or        ecx,r15d
       jl        short M03_L04
       cmp       [r14],r14b
       lea       rcx,[rbp-30]
       mov       [rsp+20],rcx
       lea       rcx,[rbp-38]
       mov       [rsp+28],rcx
       mov       rcx,rbx
       mov       edx,esi
       mov       r8,rdi
       mov       r9d,r15d
       call      qword ptr [7FFF58834E70]; System.Text.Unicode.Utf8Utility.TranscodeToUtf16(Byte*, Int32, Char*, Int32, Byte* ByRef, Char* ByRef)
       mov       ecx,[rbp-30]
       sub       ecx,ebx
       mov       rax,[rbp-38]
       sub       rax,rdi
       mov       rdx,rax
       shr       rdx,3F
       add       rax,rdx
       sar       rax,1
       cmp       ecx,esi
       jne       short M03_L05
M03_L00:
       add       rsp,58
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       pop       rbp
       ret
M03_L01:
       mov       ecx,0A
       jmp       short M03_L03
M03_L02:
       mov       ecx,0E
M03_L03:
       mov       edx,31
       call      qword ptr [7FFF58A660B8]
       int       3
M03_L04:
       mov       ecx,0C
       mov       edx,10
       test      esi,esi
       cmovge    ecx,edx
       mov       edx,0D
       call      qword ptr [7FFF589E5920]
       int       3
M03_L05:
       mov       [rsp+20],r15d
       mov       [rsp+28],ecx
       mov       [rsp+30],eax
       mov       dword ptr [rsp+38],1
       mov       rcx,r14
       mov       rdx,rbx
       mov       r8d,esi
       mov       r9,rdi
       call      qword ptr [7FFF58A660D0]
       jmp       short M03_L00
; Total bytes of code 225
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
       jb        near ptr M04_L02
       cmp       rax,40
       jb        near ptr M04_L08
       lea       r11,[rax-40]
       vmovups   zmm0,[rcx]
       vbroadcastss zmm1,dword ptr [7FFF586DCEA0]
       vptestmd  k1,zmm0,zmm1
       kortestw  k1,k1
       xchg      ax,ax
       jne       near ptr M04_L02
       vmovaps   zmm2,zmm0
       vpmovzxbw zmm2,ymm2
       vextracti32x8 ymm0,zmm0,1
       vpmovzxbw zmm0,ymm0
       vmovups   [r8],zmm2
       vmovups   [r8+40],zmm0
       lea       rbx,[r8+80]
       test      bl,1
       jne       near ptr M04_L04
       and       rbx,0FFFFFFFFFFFFFFC0
       mov       r10,rbx
       sub       r10,r8
       shr       r10,1
M04_L00:
       cmp       r10,r11
       ja        short M04_L02
M04_L01:
       vmovups   zmm0,[rcx+r10]
       vptestmd  k1,zmm0,zmm1
       kortestw  k1,k1
       xchg      ax,ax
       jne       short M04_L02
       vmovaps   zmm2,zmm0
       vpmovzxbw zmm2,ymm2
       vextracti32x8 ymm0,zmm0,1
       vpmovzxbw zmm0,ymm0
       vmovups   [rbx],zmm2
       vmovups   [rbx+40],zmm0
       add       r10,40
       add       rbx,80
       cmp       r10,r11
       jbe       short M04_L01
M04_L02:
       sub       rax,r10
       cmp       rax,4
       jb        short M04_L05
       lea       r11,[r10+rax-4]
       mov       ebx,[rcx+r10]
       test      ebx,80808080
       jne       near ptr M04_L17
       nop       word ptr [rax+rax]
M04_L03:
       lea       rsi,[r8+r10*2]
       vmovd     xmm0,ebx
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [rsi],xmm0
       add       r10,4
       cmp       r10,r11
       ja        short M04_L05
       mov       ebx,[rcx+r10]
       test      ebx,80808080
       jne       near ptr M04_L17
       jmp       short M04_L03
M04_L04:
       mov       r10d,40
       jmp       near ptr M04_L00
M04_L05:
       test      al,2
       je        short M04_L06
       movzx     ebx,word ptr [rcx+r10]
       test      ebx,80808080
       jne       near ptr M04_L17
       movzx     r11d,bl
       mov       [r8+r10*2],r11w
       shr       ebx,8
       mov       [r8+r10*2+2],bx
       add       r10,2
M04_L06:
       test      al,1
       jne       near ptr M04_L16
M04_L07:
       add       rcx,r10
       lea       r8,[r8+r10*2]
       cmp       r10d,edx
       jne       near ptr M04_L18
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
M04_L08:
       cmp       rax,20
       jb        near ptr M04_L12
       lea       r11,[rax-20]
       vmovups   ymm0,[rcx]
       vptest    ymm0,ymmword ptr [7FFF586DCEC0]
       jne       near ptr M04_L02
       vmovaps   ymm1,ymm0
       vpmovzxbw ymm1,xmm1
       vextracti128 xmm0,ymm0,1
       vpmovzxbw ymm0,xmm0
       vmovups   [r8],ymm1
       vmovups   [r8+20],ymm0
       lea       rbx,[r8+40]
       test      bl,1
       jne       short M04_L09
       and       rbx,0FFFFFFFFFFFFFFE0
       mov       r10,rbx
       sub       r10,r8
       shr       r10,1
       jmp       short M04_L11
M04_L09:
       mov       r10d,20
       cmp       r10,r11
       ja        near ptr M04_L02
M04_L10:
       vmovups   ymm0,[rcx+r10]
       vptest    ymm0,ymmword ptr [7FFF586DCEC0]
       jne       near ptr M04_L02
       vmovaps   ymm1,ymm0
       vpmovzxbw ymm1,xmm1
       vextracti128 xmm0,ymm0,1
       vpmovzxbw ymm0,xmm0
       vmovups   [rbx],ymm1
       vmovups   [rbx+20],ymm0
       add       r10,20
       add       rbx,40
M04_L11:
       cmp       r10,r11
       jbe       short M04_L10
       jmp       near ptr M04_L02
M04_L12:
       lea       r11,[rax-10]
       vmovups   xmm0,[rcx]
       vptest    xmm0,xmmword ptr [7FFF586DCEC0]
       jne       near ptr M04_L02
       vpmovzxbw xmm1,xmm0
       vpsrldq   xmm0,xmm0,8
       vpmovzxbw xmm0,xmm0
       vmovups   [r8],xmm1
       vmovups   [r8+10],xmm0
       lea       rbx,[r8+20]
       test      bl,1
       jne       short M04_L13
       and       rbx,0FFFFFFFFFFFFFFF0
       mov       r10,rbx
       sub       r10,r8
       shr       r10,1
       jmp       short M04_L15
M04_L13:
       mov       r10d,10
       cmp       r10,r11
       ja        near ptr M04_L02
M04_L14:
       vmovups   xmm0,[rcx+r10]
       vptest    xmm0,xmmword ptr [7FFF586DCEC0]
       jne       near ptr M04_L02
       vpmovzxbw xmm1,xmm0
       vpsrldq   xmm0,xmm0,8
       vpmovzxbw xmm0,xmm0
       vmovups   [rbx],xmm1
       vmovups   [rbx+10],xmm0
       add       r10,10
       add       rbx,20
M04_L15:
       cmp       r10,r11
       jbe       short M04_L14
       jmp       near ptr M04_L02
M04_L16:
       movzx     ebx,byte ptr [rcx+r10]
       test      bl,80
       jne       near ptr M04_L07
       mov       [r8+r10*2],bx
       inc       r10
       jmp       near ptr M04_L07
M04_L17:
       movzx     eax,bl
       test      al,80
       jne       near ptr M04_L07
       movzx     eax,bl
       mov       [r8+r10*2],ax
       inc       r10
       shr       ebx,8
       jmp       short M04_L17
M04_L18:
       sub       edx,r10d
       sub       r9d,r10d
       cmp       edx,4
       jl        near ptr M04_L65
       lea       rdx,[rcx+rdx-4]
M04_L19:
       mov       eax,[rcx]
       jmp       near ptr M04_L53
M04_L20:
       cmp       r9d,4
       jl        near ptr M04_L60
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
       jbe       short M04_L21
       mov       r10d,r9d
M04_L21:
       shr       r10d,3
       xor       ebx,ebx
       jmp       short M04_L23
M04_L22:
       mov       eax,[rcx]
       mov       esi,[rcx+4]
       mov       edi,eax
       or        edi,esi
       test      edi,80808080
       jne       short M04_L24
       add       rcx,8
       vmovd     xmm0,eax
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       vmovd     xmm0,esi
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8+8],xmm0
       add       r8,10
       inc       ebx
M04_L23:
       cmp       ebx,r10d
       jb        short M04_L22
       jmp       near ptr M04_L55
M04_L24:
       test      eax,80808080
       jne       short M04_L25
       vmovd     xmm0,eax
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       mov       eax,esi
       add       rcx,4
       add       r8,8
       add       r9d,0FFFFFFFC
M04_L25:
       lea       r10d,[rbx*8]
       sub       r9d,r10d
M04_L26:
       test      al,80
       jne       short M04_L27
       cmp       r9d,3
       jl        short M04_L30
       jmp       short M04_L28
M04_L27:
       lea       r10d,[rax-80C0]
       test      r10d,0C0E0
       je        near ptr M04_L35
       jmp       near ptr M04_L34
M04_L28:
       mov       r10d,1
       movzx     ebx,al
       mov       [r8],bx
       test      eax,8000
       jne       short M04_L29
       mov       r10d,2
       mov       ebx,eax
       shr       ebx,8
       movzx     esi,bl
       mov       [r8+2],si
       test      eax,800000
       jne       short M04_L29
       mov       r10d,3
       shr       ebx,8
       movzx     eax,bl
       mov       [r8+4],ax
M04_L29:
       add       rcx,r10
       lea       r8,[r8+r10*2]
       sub       r9d,r10d
       jmp       short M04_L31
M04_L30:
       test      r9d,r9d
       je        short M04_L33
       inc       rcx
       mov       r10,r8
       lea       r8,[r10+2]
       movzx     ebx,al
       mov       [r10],bx
       dec       r9d
       test      eax,8000
       jne       short M04_L31
       test      r9d,r9d
       je        short M04_L33
       jmp       short M04_L32
M04_L31:
       cmp       rcx,rdx
       ja        near ptr M04_L60
       jmp       near ptr M04_L43
M04_L32:
       inc       rcx
       mov       r9d,eax
       shr       r9d,8
       mov       r10,r8
       lea       r8,[r10+2]
       movzx     r9d,r9b
       mov       [r10],r9w
       test      eax,800000
       je        short M04_L33
       xor       r9d,r9d
       jmp       short M04_L31
M04_L33:
       mov       eax,1
       jmp       near ptr M04_L70
M04_L34:
       lea       r10d,[rax-8080E0]
       test      r10d,0C0C0F0
       je        near ptr M04_L54
       jmp       near ptr M04_L45
M04_L35:
       cmp       al,0C2
       jb        near ptr M04_L57
       jmp       near ptr M04_L38
M04_L36:
       mov       r10d,eax
       shr       r10d,8
       movzx     r10d,r10b
       movzx     ebx,al
       shl       ebx,6
       lea       r10d,[r10+rbx-3080]
       test      eax,800000
       je        near ptr M04_L40
       jmp       short M04_L39
M04_L37:
       cmp       r9d,2
       jl        near ptr M04_L60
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
       ja        near ptr M04_L60
       mov       eax,[rcx]
       mov       r10d,eax
       and       r10d,0C0FF
       add       r10d,0FFFF7F3E
       cmp       r10d,1D
       ja        near ptr M04_L53
M04_L38:
       mov       r10d,eax
       and       r10d,0C0FF0000
       add       r10d,7F3E0000
       cmp       r10d,1D0000
       jbe       short M04_L37
       jmp       near ptr M04_L36
M04_L39:
       test      r9d,r9d
       je        near ptr M04_L60
       jmp       short M04_L44
M04_L40:
       test      eax,eax
       jge       short M04_L41
       cmp       r9d,2
       jl        near ptr M04_L60
       jmp       short M04_L42
M04_L41:
       cmp       r9d,3
       jl        near ptr M04_L60
       jmp       near ptr M04_L56
M04_L42:
       mov       [r8],r10w
       shr       eax,10
       movzx     r10d,al
       mov       [r8+2],r10w
       add       rcx,3
       add       r8,4
       add       r9d,0FFFFFFFE
       cmp       rdx,rcx
       jb        near ptr M04_L60
M04_L43:
       mov       eax,[rcx]
       jmp       near ptr M04_L27
M04_L44:
       mov       [r8],r10w
       add       rcx,2
       add       r8,2
       dec       r9d
       cmp       rdx,rcx
       jb        near ptr M04_L60
       mov       eax,[rcx]
       jmp       near ptr M04_L34
M04_L45:
       lea       r10d,[rax+7F7F7F10]
       test      r10d,0C0C0C0F8
       je        near ptr M04_L58
       jmp       near ptr M04_L57
M04_L46:
       lea       r10d,[rax-200D]
       test      r10d,200F
       je        near ptr M04_L57
       test      r9d,r9d
       je        near ptr M04_L33
       lea       r10d,[rax+20000000]
       test      r10d,0F0000000
       jne       short M04_L47
       cmp       r9d,1
       jle       short M04_L47
       mov       r10,rdx
       sub       r10,rcx
       cmp       r10,3
       jl        short M04_L47
       mov       r10d,[rcx+3]
       lea       ebx,[r10-8080E0]
       test      ebx,0C0C0F0
       jne       short M04_L47
       test      r10d,200F
       jne       short M04_L48
M04_L47:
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
       jmp       short M04_L49
M04_L48:
       lea       ebx,[r10-200D]
       test      ebx,200F
       je        short M04_L47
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
M04_L49:
       test      eax,eax
       jl        short M04_L50
       test      r9d,r9d
       je        near ptr M04_L33
       jmp       short M04_L51
M04_L50:
       cmp       rcx,rdx
       ja        near ptr M04_L60
       jmp       short M04_L52
M04_L51:
       shr       eax,18
       mov       [r8],ax
       inc       rcx
       add       r8,2
       dec       r9d
       jmp       short M04_L50
M04_L52:
       mov       eax,[rcx]
       lea       r10d,[rax-8080E0]
       test      r10d,0C0C0F0
       je        short M04_L54
M04_L53:
       test      eax,80808080
       jne       near ptr M04_L26
       jmp       near ptr M04_L20
M04_L54:
       test      eax,200F
       je        short M04_L57
       jmp       near ptr M04_L46
M04_L55:
       lea       eax,[rbx*8]
       sub       r9d,eax
       jmp       near ptr M04_L59
M04_L56:
       mov       [r8],r10w
       shr       eax,10
       movzx     r10d,al
       mov       [r8+2],r10w
       shr       eax,8
       mov       [r8+4],ax
       add       rcx,4
       add       r8,6
       add       r9d,0FFFFFFFD
       jmp       near ptr M04_L59
M04_L57:
       mov       eax,3
       jmp       near ptr M04_L70
M04_L58:
       movzx     r10d,ax
       ror       r10d,8
       add       r10d,0FFFFF70
       cmp       r10d,3FFFFFF
       ja        short M04_L57
       cmp       r9d,2
       jl        near ptr M04_L33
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
M04_L59:
       cmp       rcx,rdx
       jbe       near ptr M04_L19
M04_L60:
       sub       edx,ecx
       add       edx,4
       test      edx,edx
       jle       near ptr M04_L68
M04_L61:
       movzx     eax,byte ptr [rcx]
       cmp       eax,7F
       ja        short M04_L63
       test      r9d,r9d
       je        near ptr M04_L33
       mov       [r8],ax
       inc       rcx
       add       r8,2
       dec       edx
M04_L62:
       dec       r9d
       jmp       near ptr M04_L65
M04_L63:
       add       eax,0FFFFFF3E
       cmp       al,1D
       ja        short M04_L64
       cmp       edx,2
       jl        near ptr M04_L69
       movzx     r10d,byte ptr [rcx+1]
       lea       ebx,[r10-80]
       movzx     ebx,bl
       cmp       ebx,3F
       jg        near ptr M04_L57
       test      r9d,r9d
       je        near ptr M04_L33
       shl       eax,6
       add       eax,r10d
       mov       [r8],ax
       add       rcx,2
       add       r8,2
       add       edx,0FFFFFFFE
       jmp       short M04_L62
M04_L64:
       cmp       al,2D
       ja        near ptr M04_L67
       cmp       edx,3
       jl        near ptr M04_L66
       movzx     r10d,byte ptr [rcx+1]
       movzx     ebx,byte ptr [rcx+2]
       lea       esi,[r10-80]
       movzx     esi,sil
       cmp       esi,3F
       jg        near ptr M04_L57
       lea       esi,[rbx-80]
       movzx     esi,sil
       cmp       esi,3F
       jg        near ptr M04_L57
       shl       eax,0C
       shl       r10d,6
       add       eax,r10d
       cmp       eax,20800
       jb        near ptr M04_L57
       add       eax,0FFFD2800
       cmp       eax,800
       jb        near ptr M04_L57
       test      r9d,r9d
       je        near ptr M04_L33
       add       ebx,eax
       add       ebx,0D780
       mov       [r8],bx
       add       rcx,3
       add       r8,2
       add       edx,0FFFFFFFD
       jmp       near ptr M04_L62
M04_L65:
       test      edx,edx
       jg        near ptr M04_L61
       jmp       near ptr M04_L68
M04_L66:
       cmp       edx,2
       jl        near ptr M04_L69
       movzx     edx,byte ptr [rcx+1]
       lea       r10d,[rdx-80]
       movzx     r10d,r10b
       cmp       r10d,3F
       jg        near ptr M04_L57
       shl       eax,6
       add       eax,edx
       cmp       eax,820
       jb        near ptr M04_L57
       add       eax,0FFFFF4A0
       cmp       eax,1F
       ja        short M04_L69
       jmp       near ptr M04_L57
M04_L67:
       cmp       al,32
       ja        near ptr M04_L57
       cmp       edx,2
       jl        short M04_L69
       movzx     r10d,byte ptr [rcx+1]
       lea       r9d,[r10-80]
       movzx     r9d,r9b
       cmp       r9d,3F
       jg        near ptr M04_L57
       shl       eax,6
       lea       eax,[rax+r10-0C10]
       cmp       eax,0FF
       ja        near ptr M04_L57
       cmp       edx,3
       jl        short M04_L69
       movzx     eax,byte ptr [rcx+2]
       add       eax,0FFFFFF80
       movzx     eax,al
       cmp       eax,3F
       jg        near ptr M04_L57
       cmp       edx,4
       jl        short M04_L69
       movzx     eax,byte ptr [rcx+3]
       add       eax,0FFFFFF80
       movzx     eax,al
       cmp       eax,3F
       jle       near ptr M04_L33
       jmp       near ptr M04_L57
M04_L68:
       xor       eax,eax
       jmp       short M04_L70
M04_L69:
       mov       eax,2
M04_L70:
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
; SharpFFI.Benchmarks.NullTerminatedScanAndDecodeBenchmarks.Baseline_Marshal_PtrToStringUTF8()
;     public string? Baseline_Marshal_PtrToStringUTF8() => Marshal.PtrToStringUTF8((IntPtr)_cstr.Pointer);
;                                                          ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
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
       mov       rbx,[rcx+28]
       test      rbx,0FFFFFFFFFFFF0000
       je        near ptr M00_L04
       mov       rcx,rbx
       call      qword ptr [7FFF5884D0B0]; System.SpanHelpers.IndexOfNullByte(Byte*)
       mov       esi,eax
       mov       r8,1FFAE000108
       mov       rdi,[r8]
       test      rbx,rbx
       je        near ptr M00_L05
       test      esi,esi
       jl        near ptr M00_L06
       lea       r8,[rbp-40]
       lea       r9,[rbp-48]
       mov       rcx,rbx
       mov       edx,esi
       call      qword ptr [7FFF5895D770]; System.Text.Unicode.Utf8Utility.GetPointerToFirstInvalidByte(Byte*, Int32, Int32 ByRef, Int32 ByRef)
       mov       r9d,eax
       sub       r9d,ebx
       mov       r14d,r9d
       add       r14d,[rbp-40]
       cmp       r9d,esi
       jne       near ptr M00_L07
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
       je        near ptr M00_L08
       mov       ecx,esi
       or        ecx,r14d
       jl        near ptr M00_L09
       lea       rcx,[rbp-50]
       mov       [rsp+20],rcx
       lea       rcx,[rbp-58]
       mov       [rsp+28],rcx
       mov       rcx,rbx
       mov       edx,esi
       mov       r8,r13
       mov       r9d,r14d
       call      qword ptr [7FFF58844E70]; System.Text.Unicode.Utf8Utility.TranscodeToUtf16(Byte*, Int32, Char*, Int32, Byte* ByRef, Char* ByRef)
       mov       ecx,[rbp-50]
       sub       ecx,ebx
       mov       rdx,[rbp-58]
       sub       rdx,r13
       mov       r8,rdx
       shr       r8,3F
       add       rdx,r8
       sar       rdx,1
       cmp       ecx,esi
       jne       near ptr M00_L10
M00_L01:
       xor       ecx,ecx
       mov       [rbp-38],rcx
       jmp       short M00_L03
M00_L02:
       mov       r15,1FFA41B0008
M00_L03:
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
M00_L04:
       xor       r15d,r15d
       jmp       short M00_L03
M00_L05:
       mov       ecx,0A
       mov       edx,31
       call      qword ptr [7FFF58A76040]
       int       3
M00_L06:
       mov       ecx,1B
       mov       edx,0D
       call      qword ptr [7FFF589F5920]
       int       3
M00_L07:
       mov       rcx,rdi
       mov       rdx,rbx
       mov       r8d,esi
       call      qword ptr [7FFF58A76898]
       add       r14d,eax
       jns       near ptr M00_L00
       call      qword ptr [7FFF58A768B0]
       int       3
M00_L08:
       mov       ecx,0E
       mov       edx,31
       call      qword ptr [7FFF58A76040]
       int       3
M00_L09:
       mov       ecx,10
       mov       edx,0D
       call      qword ptr [7FFF589F5920]
       int       3
M00_L10:
       mov       [rsp+20],r14d
       mov       [rsp+28],ecx
       mov       [rsp+30],edx
       mov       dword ptr [rsp+38],1
       mov       rcx,rdi
       mov       rdx,rbx
       mov       r8d,esi
       mov       r9,r13
       call      qword ptr [7FFF58A76058]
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
       call      qword ptr [7FFF58A76910]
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
       vptest    xmm0,xmmword ptr [7FFF586EDEE0]
       jne       near ptr M02_L02
       lea       rbx,[r11+r10-10]
       lea       rax,[r11+10]
       and       rax,0FFFFFFFFFFFFFFF0
       vmovdqa   xmm0,xmmword ptr [rax]
       vptest    xmm0,xmmword ptr [7FFF586EDEE0]
       jne       near ptr M02_L01
M02_L10:
       add       rax,10
       cmp       rax,rbx
       ja        near ptr M02_L01
       vmovdqa   xmm0,xmmword ptr [rax]
       vptest    xmm0,xmmword ptr [7FFF586EDEE0]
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
       vbroadcastss zmm1,dword ptr [7FFF586ECEA0]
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
       vptest    ymm0,ymmword ptr [7FFF586ECEC0]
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
       vptest    ymm0,ymmword ptr [7FFF586ECEC0]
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
       vptest    xmm0,xmmword ptr [7FFF586ECEC0]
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
       vptest    xmm0,xmmword ptr [7FFF586ECEC0]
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
; SharpFFI.Benchmarks.NullTerminatedScanAndDecodeBenchmarks.Utf16CString_ToString()
;     public string Utf16CString_ToString() => _utf16Cstr.ToString();
;                                              ^^^^^^^^^^^^^^^^^^^^^
       push      rbx
       sub       rsp,30
       xor       eax,eax
       mov       [rsp+20],rax
       add       rcx,30
       mov       rbx,[rcx]
       test      rbx,rbx
       je        short M00_L01
       cmp       word ptr [rbx],0
       je        short M00_L01
       mov       rcx,rbx
       call      qword ptr [7FFF58696658]; System.SpanHelpers.IndexOfNullCharacter(Char*)
       test      eax,eax
       jl        short M00_L02
       test      eax,eax
       je        short M00_L03
       mov       [rsp+20],rbx
       mov       [rsp+28],eax
       lea       rcx,[rsp+20]
       call      System.String.Ctor(System.ReadOnlySpan`1<Char>)
M00_L00:
       nop
       add       rsp,30
       pop       rbx
       ret
M00_L01:
       mov       rax,135A41B0008
       jmp       short M00_L00
M00_L02:
       call      qword ptr [7FFF58867D50]
       int       3
M00_L03:
       mov       rax,135A41B0008
       jmp       short M00_L00
; Total bytes of code 104
```
```assembly
; System.SpanHelpers.IndexOfNullCharacter(Char*)
       push      rbx
       sub       rsp,20
       xor       ebx,ebx
       mov       eax,7FFFFFFF
       test      cl,1
       jne       near ptr M01_L07
       mov       eax,ecx
       neg       eax
       mov       edx,eax
       shr       edx,1F
       add       eax,edx
       sar       eax,1
       and       rax,7
       cmp       rax,4
       jge       near ptr M01_L06
M01_L00:
       test      rax,rax
       jg        near ptr M01_L08
       cmp       rbx,7FFFFFFF
       jge       near ptr M01_L18
       lea       rax,[rcx+rbx*2]
       test      al,1F
       jne       near ptr M01_L09
M01_L01:
       lea       rax,[rcx+rbx*2]
       test      al,3F
       jne       near ptr M01_L10
M01_L02:
       mov       rax,rbx
       neg       rax
       add       rax,7FFFFFFF
       and       rax,0FFFFFFFFFFFFFFE0
       jle       near ptr M01_L11
       vmovups   zmm0,[rcx+rbx*2]
       vptestnmw k1,zmm0,zmm0
       kortestd  k1,k1
       jne       short M01_L04
M01_L03:
       add       rbx,20
       add       rax,0FFFFFFFFFFFFFFE0
       test      rax,rax
       jle       near ptr M01_L11
       vmovups   zmm0,[rcx+rbx*2]
       vptestnmw k1,zmm0,zmm0
       kortestd  k1,k1
       je        short M01_L03
M01_L04:
       vptestnmw k1,zmm0,zmm0
       kmovd     ecx,k1
       xor       eax,eax
       tzcnt     rax,rcx
       mov       eax,eax
       add       eax,ebx
M01_L05:
       vzeroupper
       add       rsp,20
       pop       rbx
       ret
M01_L06:
       cmp       word ptr [rcx+rbx*2],0
       je        near ptr M01_L22
       cmp       word ptr [rcx+rbx*2+2],0
       je        near ptr M01_L21
       cmp       word ptr [rcx+rbx*2+4],0
       je        near ptr M01_L20
       cmp       word ptr [rcx+rbx*2+6],0
       je        near ptr M01_L19
       add       rbx,4
       add       rax,0FFFFFFFFFFFFFFFC
M01_L07:
       cmp       rax,4
       jge       short M01_L06
       jmp       near ptr M01_L00
M01_L08:
       cmp       word ptr [rcx+rbx*2],0
       je        near ptr M01_L22
       inc       rbx
       dec       rax
       jmp       near ptr M01_L00
M01_L09:
       vxorps    xmm0,xmm0,xmm0
       vpcmpeqw  xmm0,xmm0,[rcx+rbx*2]
       vpmovmskb eax,xmm0
       test      eax,eax
       jne       near ptr M01_L14
       add       rbx,8
       jmp       near ptr M01_L01
M01_L10:
       vxorps    ymm0,ymm0,ymm0
       vpcmpeqw  ymm0,ymm0,[rcx+rbx*2]
       vpmovmskb eax,ymm0
       test      eax,eax
       jne       near ptr M01_L15
       add       rbx,10
       jmp       near ptr M01_L02
M01_L11:
       mov       rax,rbx
       neg       rax
       add       rax,7FFFFFFF
       and       rax,0FFFFFFFFFFFFFFF0
       jle       short M01_L12
       vxorps    ymm0,ymm0,ymm0
       vpcmpeqw  ymm0,ymm0,[rcx+rbx*2]
       vpmovmskb eax,ymm0
       test      eax,eax
       jne       short M01_L16
       add       rbx,10
M01_L12:
       mov       rax,rbx
       neg       rax
       add       rax,7FFFFFFF
       and       rax,0FFFFFFFFFFFFFFF8
       jle       short M01_L13
       vxorps    xmm0,xmm0,xmm0
       vpcmpeqw  xmm0,xmm0,[rcx+rbx*2]
       vpmovmskb eax,xmm0
       test      eax,eax
       jne       short M01_L17
       add       rbx,8
M01_L13:
       cmp       rbx,7FFFFFFF
       jge       short M01_L18
       mov       rax,rbx
       neg       rax
       add       rax,7FFFFFFF
       jmp       near ptr M01_L07
M01_L14:
       tzcnt     eax,eax
       shr       eax,1
       add       eax,ebx
       jmp       near ptr M01_L05
M01_L15:
       tzcnt     eax,eax
       shr       eax,1
       add       eax,ebx
       jmp       near ptr M01_L05
M01_L16:
       xor       ecx,ecx
       tzcnt     ecx,eax
       shr       ecx,1
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M01_L05
M01_L17:
       xor       ecx,ecx
       tzcnt     ecx,eax
       shr       ecx,1
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M01_L05
M01_L18:
       call      qword ptr [7FFF58A963E8]
       int       3
M01_L19:
       lea       eax,[rbx+3]
       jmp       near ptr M01_L05
M01_L20:
       lea       eax,[rbx+2]
       jmp       near ptr M01_L05
M01_L21:
       lea       eax,[rbx+1]
       jmp       near ptr M01_L05
M01_L22:
       mov       eax,ebx
       jmp       near ptr M01_L05
; Total bytes of code 553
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
       call      qword ptr [7FFF58695818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rdi
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M02_L00:
       mov       rax,135A41B0008
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 88
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M03_L08
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M03_L08
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       jbe       near ptr M03_L05
       cmp       r8,40
       jbe       short M03_L02
       cmp       r8,800
       ja        near ptr M03_L09
       cmp       r8,100
       jb        short M03_L00
       mov       r9,rcx
       and       r9,3F
       neg       r9
       add       r9,40
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rdx,r9
       add       rcx,r9
       sub       r8,r9
M03_L00:
       mov       r9,r8
       shr       r9,6
M03_L01:
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M03_L01
       and       r8,3F
       cmp       r8,10
       jbe       short M03_L03
M03_L02:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       jbe       short M03_L03
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       jbe       short M03_L03
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
M03_L03:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
M03_L04:
       vzeroupper
       ret
M03_L05:
       test      r8b,18
       je        short M03_L06
       mov       rdx,[rdx]
       mov       [rcx],rdx
       mov       rcx,[rax-8]
       mov       [r10-8],rcx
       jmp       short M03_L04
M03_L06:
       test      r8b,4
       je        short M03_L07
       mov       edx,[rdx]
       mov       [rcx],edx
       mov       ecx,[rax-4]
       mov       [r10-4],ecx
       jmp       short M03_L04
M03_L07:
       test      r8,r8
       je        short M03_L04
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M03_L04
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       short M03_L04
M03_L08:
       cmp       rcx,rdx
       jne       short M03_L09
       cmp       [rdx],dl
       jmp       short M03_L04
M03_L09:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFF586966E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 299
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

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.NullTerminatedScanAndDecodeBenchmarks.Baseline_Marshal_PtrToStringUni()
;     public string? Baseline_Marshal_PtrToStringUni() => Marshal.PtrToStringUni((IntPtr)_utf16Cstr.Pointer);
;                                                         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       sub       rsp,28
       mov       rcx,[rcx+30]
       test      rcx,0FFFFFFFFFFFF0000
       je        short M00_L01
       call      System.String.Ctor(Char*)
M00_L00:
       nop
       add       rsp,28
       ret
M00_L01:
       xor       eax,eax
       jmp       short M00_L00
; Total bytes of code 32
```
```assembly
; System.String.Ctor(Char*)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       test      rbx,rbx
       je        short M01_L00
       mov       rcx,rbx
       call      qword ptr [7FFF58696658]; System.SpanHelpers.IndexOfNullCharacter(Char*)
       test      eax,eax
       je        short M01_L00
       movsxd    rdx,eax
       mov       rcx,offset MT_System.String
       call      00007FFFB83150F0
       mov       rsi,rax
       lea       rcx,[rsi+0C]
       mov       r8d,[rsi+8]
       add       r8,r8
       mov       rdx,rbx
       call      qword ptr [7FFF58695818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M01_L00:
       mov       rax,230A41B0008
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 95
```
```assembly
; System.SpanHelpers.IndexOfNullCharacter(Char*)
       push      rbx
       sub       rsp,20
       xor       ebx,ebx
       mov       eax,7FFFFFFF
       test      cl,1
       jne       near ptr M02_L07
       mov       eax,ecx
       neg       eax
       mov       edx,eax
       shr       edx,1F
       add       eax,edx
       sar       eax,1
       and       rax,7
       cmp       rax,4
       jge       near ptr M02_L06
M02_L00:
       test      rax,rax
       jg        near ptr M02_L08
       cmp       rbx,7FFFFFFF
       jge       near ptr M02_L17
       lea       rax,[rcx+rbx*2]
       test      al,1F
       je        short M02_L01
       vxorps    xmm0,xmm0,xmm0
       vpcmpeqw  xmm0,xmm0,[rcx+rbx*2]
       vpmovmskb eax,xmm0
       test      eax,eax
       jne       near ptr M02_L13
       add       rbx,8
M02_L01:
       lea       rax,[rcx+rbx*2]
       test      al,3F
       jne       near ptr M02_L09
M02_L02:
       mov       rax,rbx
       neg       rax
       add       rax,7FFFFFFF
       and       rax,0FFFFFFFFFFFFFFE0
       jle       near ptr M02_L10
       vmovups   zmm0,[rcx+rbx*2]
       vptestnmw k1,zmm0,zmm0
       kortestd  k1,k1
       jne       short M02_L04
M02_L03:
       add       rbx,20
       add       rax,0FFFFFFFFFFFFFFE0
       test      rax,rax
       jle       near ptr M02_L10
       vmovups   zmm0,[rcx+rbx*2]
       vptestnmw k1,zmm0,zmm0
       kortestd  k1,k1
       je        short M02_L03
M02_L04:
       vptestnmw k1,zmm0,zmm0
       kmovd     ecx,k1
       xor       eax,eax
       tzcnt     rax,rcx
       mov       eax,eax
       add       eax,ebx
M02_L05:
       vzeroupper
       add       rsp,20
       pop       rbx
       ret
M02_L06:
       cmp       word ptr [rcx+rbx*2],0
       je        near ptr M02_L21
       cmp       word ptr [rcx+rbx*2+2],0
       je        near ptr M02_L20
       cmp       word ptr [rcx+rbx*2+4],0
       je        near ptr M02_L19
       cmp       word ptr [rcx+rbx*2+6],0
       je        near ptr M02_L18
       add       rbx,4
       add       rax,0FFFFFFFFFFFFFFFC
M02_L07:
       cmp       rax,4
       jge       short M02_L06
       jmp       near ptr M02_L00
M02_L08:
       cmp       word ptr [rcx+rbx*2],0
       je        near ptr M02_L21
       inc       rbx
       dec       rax
       jmp       near ptr M02_L00
M02_L09:
       vxorps    ymm0,ymm0,ymm0
       vpcmpeqw  ymm0,ymm0,[rcx+rbx*2]
       vpmovmskb eax,ymm0
       test      eax,eax
       jne       near ptr M02_L14
       add       rbx,10
       jmp       near ptr M02_L02
M02_L10:
       mov       rax,rbx
       neg       rax
       add       rax,7FFFFFFF
       and       rax,0FFFFFFFFFFFFFFF0
       jle       short M02_L11
       vxorps    ymm0,ymm0,ymm0
       vpcmpeqw  ymm0,ymm0,[rcx+rbx*2]
       vpmovmskb eax,ymm0
       test      eax,eax
       jne       short M02_L15
       add       rbx,10
M02_L11:
       mov       rax,rbx
       neg       rax
       add       rax,7FFFFFFF
       and       rax,0FFFFFFFFFFFFFFF8
       jle       short M02_L12
       vxorps    xmm0,xmm0,xmm0
       vpcmpeqw  xmm0,xmm0,[rcx+rbx*2]
       vpmovmskb eax,xmm0
       test      eax,eax
       jne       short M02_L16
       add       rbx,8
M02_L12:
       cmp       rbx,7FFFFFFF
       jge       short M02_L17
       mov       rax,rbx
       neg       rax
       add       rax,7FFFFFFF
       jmp       near ptr M02_L07
M02_L13:
       xor       ecx,ecx
       tzcnt     ecx,eax
       shr       ecx,1
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M02_L05
M02_L14:
       tzcnt     eax,eax
       shr       eax,1
       add       eax,ebx
       jmp       near ptr M02_L05
M02_L15:
       xor       ecx,ecx
       tzcnt     ecx,eax
       shr       ecx,1
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M02_L05
M02_L16:
       xor       ecx,ecx
       tzcnt     ecx,eax
       shr       ecx,1
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M02_L05
M02_L17:
       call      qword ptr [7FFF58A96148]
       int       3
M02_L18:
       lea       eax,[rbx+3]
       jmp       near ptr M02_L05
M02_L19:
       lea       eax,[rbx+2]
       jmp       near ptr M02_L05
M02_L20:
       lea       eax,[rbx+1]
       jmp       near ptr M02_L05
M02_L21:
       mov       eax,ebx
       jmp       near ptr M02_L05
; Total bytes of code 548
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M03_L08
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M03_L08
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       jbe       near ptr M03_L05
       cmp       r8,40
       jbe       short M03_L02
       cmp       r8,800
       ja        near ptr M03_L09
       cmp       r8,100
       jb        short M03_L00
       mov       r9,rcx
       and       r9,3F
       neg       r9
       add       r9,40
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rdx,r9
       add       rcx,r9
       sub       r8,r9
M03_L00:
       mov       r9,r8
       shr       r9,6
M03_L01:
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M03_L01
       and       r8,3F
       cmp       r8,10
       jbe       short M03_L03
M03_L02:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       jbe       short M03_L03
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       jbe       short M03_L03
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
M03_L03:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
M03_L04:
       vzeroupper
       ret
M03_L05:
       test      r8b,18
       je        short M03_L06
       mov       rdx,[rdx]
       mov       [rcx],rdx
       mov       rcx,[rax-8]
       mov       [r10-8],rcx
       jmp       short M03_L04
M03_L06:
       test      r8b,4
       je        short M03_L07
       mov       edx,[rdx]
       mov       [rcx],edx
       mov       ecx,[rax-4]
       mov       [r10-4],ecx
       jmp       short M03_L04
M03_L07:
       test      r8,r8
       je        short M03_L04
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M03_L04
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       short M03_L04
M03_L08:
       cmp       rcx,rdx
       jne       short M03_L09
       cmp       [rdx],dl
       jmp       short M03_L04
M03_L09:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFF586966E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 299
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

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.NullTerminatedScanAndDecodeBenchmarks.Utf8CString_AsReadOnlyView()
;     public int Utf8CString_AsReadOnlyView() => _cstr.AsReadOnlyView().Length;
;                                                ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       sub       rsp,28
       mov       rcx,[rcx+28]
       test      rcx,rcx
       je        short M00_L01
       call      qword ptr [7FFF5887D0B0]; System.SpanHelpers.IndexOfNullByte(Byte*)
       test      eax,eax
       jl        short M00_L02
M00_L00:
       add       rsp,28
       ret
M00_L01:
       xor       eax,eax
       jmp       short M00_L00
M00_L02:
       call      qword ptr [7FFF58877D50]
       int       3
; Total bytes of code 39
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
       call      qword ptr [7FFF58AA6220]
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

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.NullTerminatedScanAndDecodeBenchmarks.Utf16CString_AsReadOnlyView()
;     public int Utf16CString_AsReadOnlyView() => _utf16Cstr.AsReadOnlyView().Length;
;                                                 ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       sub       rsp,28
       mov       rcx,[rcx+30]
       test      rcx,rcx
       je        short M00_L01
       call      qword ptr [7FFF58696658]; System.SpanHelpers.IndexOfNullCharacter(Char*)
       test      eax,eax
       jl        short M00_L02
M00_L00:
       add       rsp,28
       ret
M00_L01:
       xor       eax,eax
       jmp       short M00_L00
M00_L02:
       call      qword ptr [7FFF58867D50]
       int       3
; Total bytes of code 39
```
```assembly
; System.SpanHelpers.IndexOfNullCharacter(Char*)
       push      rbx
       sub       rsp,20
       xor       ebx,ebx
       mov       eax,7FFFFFFF
       test      cl,1
       jne       near ptr M01_L07
       mov       eax,ecx
       neg       eax
       mov       edx,eax
       shr       edx,1F
       add       eax,edx
       sar       eax,1
       and       rax,7
       cmp       rax,4
       jge       near ptr M01_L06
M01_L00:
       test      rax,rax
       jg        near ptr M01_L08
       cmp       rbx,7FFFFFFF
       jge       near ptr M01_L17
       lea       rax,[rcx+rbx*2]
       test      al,1F
       je        short M01_L01
       vxorps    xmm0,xmm0,xmm0
       vpcmpeqw  xmm0,xmm0,[rcx+rbx*2]
       vpmovmskb eax,xmm0
       test      eax,eax
       jne       near ptr M01_L13
       add       rbx,8
M01_L01:
       lea       rax,[rcx+rbx*2]
       test      al,3F
       jne       near ptr M01_L09
M01_L02:
       mov       rax,rbx
       neg       rax
       add       rax,7FFFFFFF
       and       rax,0FFFFFFFFFFFFFFE0
       jle       near ptr M01_L10
       vmovups   zmm0,[rcx+rbx*2]
       vptestnmw k1,zmm0,zmm0
       kortestd  k1,k1
       jne       short M01_L04
M01_L03:
       add       rbx,20
       add       rax,0FFFFFFFFFFFFFFE0
       test      rax,rax
       jle       near ptr M01_L10
       vmovups   zmm0,[rcx+rbx*2]
       vptestnmw k1,zmm0,zmm0
       kortestd  k1,k1
       je        short M01_L03
M01_L04:
       vptestnmw k1,zmm0,zmm0
       kmovd     ecx,k1
       xor       eax,eax
       tzcnt     rax,rcx
       mov       eax,eax
       add       eax,ebx
M01_L05:
       vzeroupper
       add       rsp,20
       pop       rbx
       ret
M01_L06:
       cmp       word ptr [rcx+rbx*2],0
       je        near ptr M01_L21
       cmp       word ptr [rcx+rbx*2+2],0
       je        near ptr M01_L20
       cmp       word ptr [rcx+rbx*2+4],0
       je        near ptr M01_L19
       cmp       word ptr [rcx+rbx*2+6],0
       je        near ptr M01_L18
       add       rbx,4
       add       rax,0FFFFFFFFFFFFFFFC
M01_L07:
       cmp       rax,4
       jge       short M01_L06
       jmp       near ptr M01_L00
M01_L08:
       cmp       word ptr [rcx+rbx*2],0
       je        near ptr M01_L21
       inc       rbx
       dec       rax
       jmp       near ptr M01_L00
M01_L09:
       vxorps    ymm0,ymm0,ymm0
       vpcmpeqw  ymm0,ymm0,[rcx+rbx*2]
       vpmovmskb eax,ymm0
       test      eax,eax
       jne       near ptr M01_L14
       add       rbx,10
       jmp       near ptr M01_L02
M01_L10:
       mov       rax,rbx
       neg       rax
       add       rax,7FFFFFFF
       and       rax,0FFFFFFFFFFFFFFF0
       jle       short M01_L11
       vxorps    ymm0,ymm0,ymm0
       vpcmpeqw  ymm0,ymm0,[rcx+rbx*2]
       vpmovmskb eax,ymm0
       test      eax,eax
       jne       short M01_L15
       add       rbx,10
M01_L11:
       mov       rax,rbx
       neg       rax
       add       rax,7FFFFFFF
       and       rax,0FFFFFFFFFFFFFFF8
       jle       short M01_L12
       vxorps    xmm0,xmm0,xmm0
       vpcmpeqw  xmm0,xmm0,[rcx+rbx*2]
       vpmovmskb eax,xmm0
       test      eax,eax
       jne       short M01_L16
       add       rbx,8
M01_L12:
       cmp       rbx,7FFFFFFF
       jge       short M01_L17
       mov       rax,rbx
       neg       rax
       add       rax,7FFFFFFF
       jmp       near ptr M01_L07
M01_L13:
       xor       ecx,ecx
       tzcnt     ecx,eax
       shr       ecx,1
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M01_L05
M01_L14:
       tzcnt     eax,eax
       shr       eax,1
       add       eax,ebx
       jmp       near ptr M01_L05
M01_L15:
       xor       ecx,ecx
       tzcnt     ecx,eax
       shr       ecx,1
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M01_L05
M01_L16:
       xor       ecx,ecx
       tzcnt     ecx,eax
       shr       ecx,1
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M01_L05
M01_L17:
       call      qword ptr [7FFF58A961F0]
       int       3
M01_L18:
       lea       eax,[rbx+3]
       jmp       near ptr M01_L05
M01_L19:
       lea       eax,[rbx+2]
       jmp       near ptr M01_L05
M01_L20:
       lea       eax,[rbx+1]
       jmp       near ptr M01_L05
M01_L21:
       mov       eax,ebx
       jmp       near ptr M01_L05
; Total bytes of code 548
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.NullTerminatedScanAndDecodeBenchmarks.Utf8CString_ToString_UnknownLength()
;     public string Utf8CString_ToString_UnknownLength() => _cstr.ToString();
;                                                           ^^^^^^^^^^^^^^^^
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
       mov       [rbp-40],rax
       add       rcx,28
       mov       rbx,[rcx]
       test      rbx,rbx
       je        near ptr M00_L04
       cmp       byte ptr [rbx],0
       je        near ptr M00_L04
       mov       rcx,rbx
       call      qword ptr [7FFF5886D0B0]; System.SpanHelpers.IndexOfNullByte(Byte*)
       mov       esi,eax
       test      esi,esi
       jl        near ptr M00_L05
       test      esi,esi
       je        near ptr M00_L11
       mov       r8,2878C800108
       mov       rdi,[r8]
       mov       [rbp-38],rbx
       test      rbx,rbx
       je        near ptr M00_L06
       lea       r8,[rbp-48]
       lea       r9,[rbp-50]
       mov       rcx,rbx
       mov       edx,esi
       call      qword ptr [7FFF5897D770]; System.Text.Unicode.Utf8Utility.GetPointerToFirstInvalidByte(Byte*, Int32, Int32 ByRef, Int32 ByRef)
       mov       r9d,eax
       sub       r9d,ebx
       mov       r14d,r9d
       add       r14d,[rbp-48]
       cmp       r9d,esi
       jne       near ptr M00_L07
M00_L00:
       test      r14d,r14d
       je        near ptr M00_L02
       movsxd    rdx,r14d
       mov       rcx,offset MT_System.String
       call      00007FFFB83150F0
       mov       r15,rax
       cmp       [r15],r15b
       lea       rcx,[r15+0C]
       mov       [rbp-40],rcx
       mov       r13,[rbp-40]
       test      r13,r13
       je        near ptr M00_L08
       mov       ecx,esi
       or        ecx,r14d
       jl        near ptr M00_L09
       lea       rcx,[rbp-58]
       mov       [rsp+20],rcx
       lea       rcx,[rbp-60]
       mov       [rsp+28],rcx
       mov       rcx,rbx
       mov       edx,esi
       mov       r8,r13
       mov       r9d,r14d
       call      qword ptr [7FFF58864E70]; System.Text.Unicode.Utf8Utility.TranscodeToUtf16(Byte*, Int32, Char*, Int32, Byte* ByRef, Char* ByRef)
       mov       ecx,[rbp-58]
       sub       ecx,ebx
       mov       rdx,[rbp-60]
       sub       rdx,r13
       mov       r8,rdx
       shr       r8,3F
       add       rdx,r8
       sar       rdx,1
       cmp       ecx,esi
       jne       near ptr M00_L10
M00_L01:
       xor       ecx,ecx
       mov       [rbp-40],rcx
       jmp       short M00_L03
M00_L02:
       mov       r15,2973B800008
M00_L03:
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
M00_L04:
       mov       r15,2973B800008
       jmp       short M00_L03
M00_L05:
       call      qword ptr [7FFF58867D50]
       int       3
M00_L06:
       mov       ecx,0A
       mov       edx,31
       call      qword ptr [7FFF58A96178]
       int       3
M00_L07:
       mov       rcx,rdi
       mov       rdx,rbx
       mov       r8d,esi
       call      qword ptr [7FFF58A96B50]
       add       r14d,eax
       jns       near ptr M00_L00
       call      qword ptr [7FFF58A96B68]
       int       3
M00_L08:
       mov       ecx,0E
       mov       edx,31
       call      qword ptr [7FFF58A96178]
       int       3
M00_L09:
       mov       ecx,10
       mov       edx,0D
       call      qword ptr [7FFF58A15920]
       int       3
M00_L10:
       mov       [rsp+20],r14d
       mov       [rsp+28],ecx
       mov       [rsp+30],edx
       mov       dword ptr [rsp+38],1
       mov       rcx,rdi
       mov       rdx,rbx
       mov       r8d,esi
       mov       r9,r13
       call      qword ptr [7FFF58A96190]
       jmp       near ptr M00_L01
M00_L11:
       mov       r15,2973B800008
       jmp       near ptr M00_L03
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
       call      qword ptr [7FFF58A96A48]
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
       vptest    xmm0,xmmword ptr [7FFF5870EA80]
       jne       near ptr M02_L02
       lea       rbx,[r11+r10-10]
       lea       rax,[r11+10]
       and       rax,0FFFFFFFFFFFFFFF0
       vmovdqa   xmm0,xmmword ptr [rax]
       vptest    xmm0,xmmword ptr [7FFF5870EA80]
       jne       near ptr M02_L01
M02_L10:
       add       rax,10
       cmp       rax,rbx
       ja        near ptr M02_L01
       vmovdqa   xmm0,xmmword ptr [rax]
       vptest    xmm0,xmmword ptr [7FFF5870EA80]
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
       push      rbp
       push      rbx
       mov       r10,[rsp+48]
       mov       r11,[rsp+50]
       cmp       edx,r9d
       mov       eax,r9d
       cmovle    eax,edx
       xor       ebx,ebx
       cmp       rax,10
       jb        near ptr M03_L02
       cmp       rax,40
       jb        near ptr M03_L08
       lea       rsi,[rax-40]
       vmovups   zmm0,[rcx]
       vbroadcastss zmm1,dword ptr [7FFF5870D580]
       vptestmd  k1,zmm0,zmm1
       kortestw  k1,k1
       jne       near ptr M03_L02
       vmovaps   zmm2,zmm0
       vpmovzxbw zmm2,ymm2
       vextracti32x8 ymm0,zmm0,1
       vpmovzxbw zmm0,ymm0
       vmovups   [r8],zmm2
       vmovups   [r8+40],zmm0
       lea       rdi,[r8+80]
       test      dil,1
       jne       near ptr M03_L04
       and       rdi,0FFFFFFFFFFFFFFC0
       mov       rbx,rdi
       sub       rbx,r8
       shr       rbx,1
M03_L00:
       cmp       rbx,rsi
       ja        short M03_L02
M03_L01:
       vmovups   zmm0,[rcx+rbx]
       vptestmd  k1,zmm0,zmm1
       kortestw  k1,k1
       jne       short M03_L02
       vmovaps   zmm2,zmm0
       vpmovzxbw zmm2,ymm2
       vextracti32x8 ymm0,zmm0,1
       vpmovzxbw zmm0,ymm0
       vmovups   [rdi],zmm2
       vmovups   [rdi+40],zmm0
       add       rbx,40
       add       rdi,80
       cmp       rbx,rsi
       jbe       short M03_L01
M03_L02:
       sub       rax,rbx
       cmp       rax,4
       jb        short M03_L05
       lea       rsi,[rbx+rax-4]
       mov       edi,[rcx+rbx]
       test      edi,80808080
       jne       near ptr M03_L17
M03_L03:
       lea       rbp,[r8+rbx*2]
       vmovd     xmm0,edi
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [rbp],xmm0
       add       rbx,4
       cmp       rbx,rsi
       ja        short M03_L05
       mov       edi,[rcx+rbx]
       test      edi,80808080
       jne       near ptr M03_L17
       jmp       short M03_L03
M03_L04:
       mov       ebx,40
       jmp       near ptr M03_L00
M03_L05:
       test      al,2
       je        short M03_L06
       movzx     edi,word ptr [rcx+rbx]
       test      edi,80808080
       jne       near ptr M03_L17
       movzx     esi,dil
       mov       [r8+rbx*2],si
       shr       edi,8
       mov       [r8+rbx*2+2],di
       add       rbx,2
M03_L06:
       test      al,1
       jne       near ptr M03_L16
M03_L07:
       add       rcx,rbx
       lea       r8,[r8+rbx*2]
       cmp       ebx,edx
       jne       near ptr M03_L18
       mov       [r10],rcx
       mov       [r11],r8
       xor       eax,eax
       vzeroupper
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M03_L08:
       cmp       rax,20
       jb        near ptr M03_L12
       lea       rsi,[rax-20]
       vmovups   ymm0,[rcx]
       vptest    ymm0,ymmword ptr [7FFF5870D5A0]
       jne       near ptr M03_L02
       vmovaps   ymm1,ymm0
       vpmovzxbw ymm1,xmm1
       vextracti128 xmm0,ymm0,1
       vpmovzxbw ymm0,xmm0
       vmovups   [r8],ymm1
       vmovups   [r8+20],ymm0
       lea       rdi,[r8+40]
       test      dil,1
       jne       short M03_L09
       and       rdi,0FFFFFFFFFFFFFFE0
       mov       rbx,rdi
       sub       rbx,r8
       shr       rbx,1
       jmp       short M03_L11
M03_L09:
       mov       ebx,20
       cmp       rbx,rsi
       ja        near ptr M03_L02
M03_L10:
       vmovups   ymm0,[rcx+rbx]
       vptest    ymm0,ymmword ptr [7FFF5870D5A0]
       jne       near ptr M03_L02
       vmovaps   ymm1,ymm0
       vpmovzxbw ymm1,xmm1
       vextracti128 xmm0,ymm0,1
       vpmovzxbw ymm0,xmm0
       vmovups   [rdi],ymm1
       vmovups   [rdi+20],ymm0
       add       rbx,20
       add       rdi,40
M03_L11:
       cmp       rbx,rsi
       jbe       short M03_L10
       jmp       near ptr M03_L02
M03_L12:
       lea       rsi,[rax-10]
       vmovups   xmm0,[rcx]
       vptest    xmm0,xmmword ptr [7FFF5870D5A0]
       jne       near ptr M03_L02
       vpmovzxbw xmm1,xmm0
       vpsrldq   xmm0,xmm0,8
       vpmovzxbw xmm0,xmm0
       vmovups   [r8],xmm1
       vmovups   [r8+10],xmm0
       lea       rdi,[r8+20]
       test      dil,1
       jne       short M03_L13
       and       rdi,0FFFFFFFFFFFFFFF0
       mov       rbx,rdi
       sub       rbx,r8
       shr       rbx,1
       jmp       short M03_L15
M03_L13:
       mov       ebx,10
       cmp       rbx,rsi
       ja        near ptr M03_L02
M03_L14:
       vmovups   xmm0,[rcx+rbx]
       vptest    xmm0,xmmword ptr [7FFF5870D5A0]
       jne       near ptr M03_L02
       vpmovzxbw xmm1,xmm0
       vpsrldq   xmm0,xmm0,8
       vpmovzxbw xmm0,xmm0
       vmovups   [rdi],xmm1
       vmovups   [rdi+10],xmm0
       add       rbx,10
       add       rdi,20
M03_L15:
       cmp       rbx,rsi
       jbe       short M03_L14
       jmp       near ptr M03_L02
M03_L16:
       movzx     edi,byte ptr [rcx+rbx]
       test      dil,80
       jne       near ptr M03_L07
       mov       [r8+rbx*2],di
       inc       rbx
       jmp       near ptr M03_L07
M03_L17:
       movzx     eax,dil
       test      al,80
       jne       near ptr M03_L07
       movzx     eax,dil
       mov       [r8+rbx*2],ax
       inc       rbx
       shr       edi,8
       jmp       short M03_L17
M03_L18:
       sub       edx,ebx
       sub       r9d,ebx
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
       mov       eax,edx
       sub       eax,ecx
       add       eax,4
       cmp       eax,r9d
       jbe       short M03_L21
       mov       eax,r9d
M03_L21:
       shr       eax,3
       xor       ebx,ebx
       jmp       short M03_L23
M03_L22:
       mov       esi,[rcx]
       mov       edi,[rcx+4]
       mov       ebp,esi
       or        ebp,edi
       test      ebp,80808080
       jne       short M03_L24
       add       rcx,8
       vmovd     xmm0,esi
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       vmovd     xmm0,edi
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8+8],xmm0
       add       r8,10
       inc       ebx
M03_L23:
       cmp       ebx,eax
       jb        short M03_L22
       jmp       near ptr M03_L55
M03_L24:
       test      esi,80808080
       jne       short M03_L25
       vmovd     xmm0,esi
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       mov       esi,edi
       add       rcx,4
       add       r8,8
       add       r9d,0FFFFFFFC
M03_L25:
       lea       eax,[rbx*8]
       sub       r9d,eax
M03_L26:
       test      sil,80
       jne       short M03_L27
       cmp       r9d,3
       jl        short M03_L30
       jmp       short M03_L28
M03_L27:
       lea       eax,[rsi-80C0]
       test      eax,0C0E0
       je        near ptr M03_L35
       jmp       near ptr M03_L34
M03_L28:
       mov       eax,1
       movzx     ebx,sil
       mov       [r8],bx
       test      esi,8000
       jne       short M03_L29
       mov       eax,2
       mov       ebx,esi
       shr       ebx,8
       movzx     edi,bl
       mov       [r8+2],di
       test      esi,800000
       jne       short M03_L29
       mov       eax,3
       shr       ebx,8
       movzx     esi,bl
       mov       [r8+4],si
M03_L29:
       add       rcx,rax
       lea       r8,[r8+rax*2]
       sub       r9d,eax
       jmp       short M03_L31
M03_L30:
       test      r9d,r9d
       je        short M03_L33
       inc       rcx
       mov       rax,r8
       lea       r8,[rax+2]
       movzx     ebx,sil
       mov       [rax],bx
       dec       r9d
       test      esi,8000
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
       mov       r9d,esi
       shr       r9d,8
       mov       rax,r8
       lea       r8,[rax+2]
       movzx     r9d,r9b
       mov       [rax],r9w
       test      esi,800000
       je        short M03_L33
       xor       r9d,r9d
       jmp       short M03_L31
M03_L33:
       mov       eax,1
       jmp       near ptr M03_L70
M03_L34:
       lea       eax,[rsi-8080E0]
       test      eax,0C0C0F0
       je        near ptr M03_L54
       jmp       near ptr M03_L45
M03_L35:
       cmp       sil,0C2
       jb        near ptr M03_L57
       jmp       short M03_L38
M03_L36:
       mov       eax,esi
       shr       eax,8
       movzx     eax,al
       movzx     ebx,sil
       shl       ebx,6
       lea       eax,[rax+rbx-3080]
       test      esi,800000
       je        short M03_L40
       jmp       short M03_L39
M03_L37:
       cmp       r9d,2
       jl        near ptr M03_L60
       mov       eax,esi
       and       eax,3F003F00
       shr       eax,8
       and       esi,1F001F
       shl       esi,6
       or        eax,esi
       mov       [r8],eax
       add       rcx,4
       add       r8,4
       add       r9d,0FFFFFFFE
       cmp       rcx,rdx
       ja        near ptr M03_L60
       mov       esi,[rcx]
       mov       eax,esi
       and       eax,0C0FF
       add       eax,0FFFF7F3E
       cmp       eax,1D
       jbe       short M03_L38
       mov       eax,esi
       jmp       near ptr M03_L53
M03_L38:
       mov       eax,esi
       and       eax,0C0FF0000
       add       eax,7F3E0000
       cmp       eax,1D0000
       jbe       short M03_L37
       jmp       near ptr M03_L36
M03_L39:
       test      r9d,r9d
       je        near ptr M03_L60
       jmp       short M03_L44
M03_L40:
       test      esi,esi
       jge       short M03_L41
       cmp       r9d,2
       jl        near ptr M03_L60
       jmp       short M03_L42
M03_L41:
       cmp       r9d,3
       jl        near ptr M03_L60
       jmp       near ptr M03_L56
M03_L42:
       mov       [r8],ax
       mov       eax,esi
       shr       eax,10
       movzx     eax,al
       mov       [r8+2],ax
       add       rcx,3
       add       r8,4
       add       r9d,0FFFFFFFE
       cmp       rdx,rcx
       jb        near ptr M03_L60
M03_L43:
       mov       esi,[rcx]
       jmp       near ptr M03_L27
M03_L44:
       mov       [r8],ax
       add       rcx,2
       add       r8,2
       dec       r9d
       cmp       rdx,rcx
       jb        near ptr M03_L60
       mov       esi,[rcx]
       jmp       near ptr M03_L34
M03_L45:
       lea       eax,[rsi+7F7F7F10]
       test      eax,0C0C0C0F8
       je        near ptr M03_L58
       jmp       near ptr M03_L57
M03_L46:
       lea       eax,[rsi-200D]
       test      eax,200F
       je        near ptr M03_L57
       test      r9d,r9d
       je        near ptr M03_L33
       lea       eax,[rsi+20000000]
       test      eax,0F0000000
       jne       short M03_L47
       cmp       r9d,1
       jle       short M03_L47
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,3
       jl        short M03_L47
       mov       eax,[rcx+3]
       lea       ebx,[rax-8080E0]
       test      ebx,0C0C0F0
       jne       short M03_L47
       test      eax,200F
       jne       short M03_L48
M03_L47:
       mov       eax,esi
       and       eax,3F0000
       shr       eax,10
       mov       ebx,esi
       and       ebx,3F00
       shr       ebx,2
       or        eax,ebx
       mov       ebx,esi
       and       ebx,0F
       shl       ebx,0C
       or        eax,ebx
       mov       [r8],ax
       add       rcx,3
       add       r8,2
       dec       r9d
       jmp       short M03_L49
M03_L48:
       lea       ebx,[rax-200D]
       test      ebx,200F
       je        short M03_L47
       mov       ebx,esi
       and       ebx,3F0000
       shr       ebx,10
       mov       edi,esi
       and       edi,3F00
       shr       edi,2
       or        ebx,edi
       mov       edi,esi
       and       edi,0F
       shl       edi,0C
       or        ebx,edi
       mov       [r8],bx
       mov       ebx,eax
       and       ebx,3F0000
       shr       ebx,10
       mov       edi,eax
       and       edi,3F00
       shr       edi,2
       or        ebx,edi
       and       eax,0F
       shl       eax,0C
       or        eax,ebx
       mov       [r8+2],ax
       add       rcx,6
       add       r8,4
       add       r9d,0FFFFFFFE
M03_L49:
       test      esi,esi
       jl        short M03_L50
       test      r9d,r9d
       je        near ptr M03_L33
       jmp       short M03_L51
M03_L50:
       cmp       rcx,rdx
       ja        near ptr M03_L60
       jmp       short M03_L52
M03_L51:
       mov       eax,esi
       shr       eax,18
       mov       [r8],ax
       inc       rcx
       add       r8,2
       dec       r9d
       jmp       short M03_L50
M03_L52:
       mov       esi,[rcx]
       lea       eax,[rsi-8080E0]
       test      eax,0C0C0F0
       je        short M03_L54
       mov       eax,esi
M03_L53:
       test      eax,80808080
       je        near ptr M03_L20
       mov       esi,eax
       jmp       near ptr M03_L26
M03_L54:
       test      esi,200F
       je        short M03_L57
       jmp       near ptr M03_L46
M03_L55:
       lea       eax,[rbx*8]
       sub       r9d,eax
       jmp       near ptr M03_L59
M03_L56:
       mov       [r8],ax
       shr       esi,10
       movzx     eax,sil
       mov       [r8+2],ax
       mov       eax,esi
       shr       eax,8
       mov       [r8+4],ax
       add       rcx,4
       add       r8,6
       add       r9d,0FFFFFFFD
       jmp       short M03_L59
M03_L57:
       mov       eax,3
       jmp       near ptr M03_L70
M03_L58:
       movzx     eax,si
       ror       eax,8
       add       eax,0FFFFF70
       cmp       eax,3FFFFFF
       ja        short M03_L57
       cmp       r9d,2
       jl        near ptr M03_L33
       movzx     eax,sil
       shl       eax,8
       mov       ebx,esi
       and       ebx,3F00
       shr       ebx,6
       or        eax,ebx
       mov       ebx,esi
       and       ebx,300000
       shr       ebx,14
       or        eax,ebx
       mov       ebx,esi
       and       ebx,3F000000
       shr       ebx,8
       or        eax,ebx
       mov       ebx,esi
       and       ebx,0F0000
       shl       ebx,6
       or        eax,ebx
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
       movzx     ebx,byte ptr [rcx+1]
       lea       esi,[rbx-80]
       movzx     esi,sil
       cmp       esi,3F
       jg        near ptr M03_L57
       test      r9d,r9d
       je        near ptr M03_L33
       shl       eax,6
       add       eax,ebx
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
       movzx     ebx,byte ptr [rcx+1]
       movzx     esi,byte ptr [rcx+2]
       lea       edi,[rbx-80]
       movzx     edi,dil
       cmp       edi,3F
       jg        near ptr M03_L57
       lea       edi,[rsi-80]
       movzx     edi,dil
       cmp       edi,3F
       jg        near ptr M03_L57
       shl       eax,0C
       shl       ebx,6
       add       eax,ebx
       cmp       eax,20800
       jb        near ptr M03_L57
       add       eax,0FFFD2800
       cmp       eax,800
       jb        near ptr M03_L57
       test      r9d,r9d
       je        near ptr M03_L33
       add       esi,eax
       add       esi,0D780
       mov       [r8],si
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
       lea       r9d,[rdx-80]
       movzx     r9d,r9b
       cmp       r9d,3F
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
       movzx     r9d,byte ptr [rcx+1]
       lea       ebx,[r9-80]
       movzx     ebx,bl
       cmp       ebx,3F
       jg        near ptr M03_L57
       shl       eax,6
       lea       eax,[rax+r9-0C10]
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
       mov       [r10],rcx
       mov       [r11],r8
       vzeroupper
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 2455
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.NullTerminatedScanAndDecodeBenchmarks.NativeUtf8CString_ToString_KnownLength()
;     public string NativeUtf8CString_ToString_KnownLength() => _nativeStr.ToString();
;                                                               ^^^^^^^^^^^^^^^^^^^^^
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,50
       xor       eax,eax
       mov       [rsp+48],rax
       mov       [rsp+40],rax
       mov       r8,[rcx+8]
       mov       ebx,[r8+10]
       test      ebx,ebx
       je        near ptr M00_L06
       mov       r9,203C9000108
       mov       rsi,[r9]
       mov       rdi,[r8+8]
       test      ebx,ebx
       jl        near ptr M00_L03
       mov       [rsp+48],rdi
       test      rdi,rdi
       je        near ptr M00_L04
       lea       r8,[rsp+38]
       lea       r9,[rsp+30]
       mov       rcx,rdi
       mov       edx,ebx
       call      qword ptr [7FFF5895D770]; System.Text.Unicode.Utf8Utility.GetPointerToFirstInvalidByte(Byte*, Int32, Int32 ByRef, Int32 ByRef)
       mov       r9d,eax
       sub       r9d,edi
       mov       ebp,r9d
       add       ebp,[rsp+38]
       cmp       r9d,ebx
       jne       short M00_L05
M00_L00:
       test      ebp,ebp
       je        short M00_L01
       movsxd    rcx,ebp
       call      qword ptr [7FFF58676670]; System.String.FastAllocateString(IntPtr)
       mov       r14,rax
       cmp       [r14],r14b
       lea       r9,[r14+0C]
       mov       [rsp+40],r9
       mov       r9,[rsp+40]
       mov       [rsp+20],ebp
       mov       rdx,rdi
       mov       r8d,ebx
       mov       rcx,rsi
       call      qword ptr [7FFF5877CCF8]; System.Text.UTF8Encoding.GetChars(Byte*, Int32, Char*, Int32)
       xor       ecx,ecx
       mov       [rsp+40],rcx
       mov       rax,r14
       jmp       short M00_L02
M00_L01:
       mov       rax,203A41B0008
M00_L02:
       add       rsp,50
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M00_L03:
       call      qword ptr [7FFF58847D50]
       int       3
M00_L04:
       mov       ecx,0A
       mov       edx,31
       call      qword ptr [7FFF58A760B8]
       int       3
M00_L05:
       mov       rcx,rsi
       mov       rdx,rdi
       mov       r8d,ebx
       call      qword ptr [7FFF58A76A18]
       add       ebp,eax
       jns       short M00_L00
       call      qword ptr [7FFF58A76A30]
       int       3
M00_L06:
       mov       rax,203A41B0008
       jmp       short M00_L02
; Total bytes of code 263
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
       jb        near ptr M01_L09
       vmovups   zmm0,[rax]
       vpmovb2m  k1,zmm0
       kmovq     rbx,k1
       test      rbx,rbx
       jne       short M01_L02
       lea       rbx,[r11+r10-40]
       add       r11,40
       mov       rax,r11
       and       rax,0FFFFFFFFFFFFFFC0
       vmovdqa32 zmm0,[rax]
       vpmovb2m  k1,zmm0
       kmovq     r11,k1
       test      r11,r11
       jne       short M01_L01
M01_L00:
       add       rax,40
       cmp       rax,rbx
       ja        short M01_L01
       vmovdqa32 zmm0,[rax]
       vpmovb2m  k1,zmm0
       kmovq     r11,k1
       test      r11,r11
       je        short M01_L00
M01_L01:
       sub       r10,rax
       add       r10,rcx
M01_L02:
       cmp       r10,8
       jb        short M01_L04
M01_L03:
       mov       r11d,[rax]
       mov       ebx,[rax+4]
       mov       esi,r11d
       or        esi,ebx
       test      esi,80808080
       jne       near ptr M01_L13
       add       rax,8
       add       r10,0FFFFFFFFFFFFFFF8
       cmp       r10,8
       jae       short M01_L03
M01_L04:
       test      r10b,4
       je        short M01_L05
       mov       r11d,[rax]
       test      r11d,80808080
       jne       near ptr M01_L14
       add       rax,4
M01_L05:
       test      r10b,2
       je        short M01_L06
       movzx     r11d,word ptr [rax]
       test      r11d,80808080
       jne       near ptr M01_L14
       add       rax,2
M01_L06:
       test      r10b,1
       je        short M01_L07
       lea       r11,[rax+1]
       cmp       byte ptr [rax],0
       cmovge    rax,r11
M01_L07:
       sub       rax,rcx
       add       rcx,rax
       sub       edx,eax
       jne       near ptr M01_L16
       xor       edx,edx
       mov       [r8],edx
       mov       [r9],edx
M01_L08:
       mov       rax,rcx
       vzeroupper
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M01_L09:
       cmp       r10,40
       jae       short M01_L11
       cmp       r10,20
       jb        near ptr M01_L02
       vmovups   xmm0,[rax]
       vptest    xmm0,xmmword ptr [7FFF586EDCE0]
       jne       near ptr M01_L02
       lea       rbx,[r11+r10-10]
       lea       rax,[r11+10]
       and       rax,0FFFFFFFFFFFFFFF0
       vmovdqa   xmm0,xmmword ptr [rax]
       vptest    xmm0,xmmword ptr [7FFF586EDCE0]
       jne       near ptr M01_L01
M01_L10:
       add       rax,10
       cmp       rax,rbx
       ja        near ptr M01_L01
       vmovdqa   xmm0,xmmword ptr [rax]
       vptest    xmm0,xmmword ptr [7FFF586EDCE0]
       jne       near ptr M01_L01
       jmp       short M01_L10
M01_L11:
       vmovups   ymm0,[rax]
       vpmovmskb ebx,ymm0
       test      ebx,ebx
       jne       near ptr M01_L02
       lea       rbx,[r11+r10-20]
       lea       rax,[r11+20]
       and       rax,0FFFFFFFFFFFFFFE0
       vmovdqa   ymm0,ymmword ptr [rax]
       vpmovmskb r11d,ymm0
       test      r11d,r11d
       jne       near ptr M01_L01
M01_L12:
       add       rax,20
       cmp       rax,rbx
       ja        near ptr M01_L01
       vmovdqa   ymm0,ymmword ptr [rax]
       vpmovmskb r11d,ymm0
       test      r11d,r11d
       jne       near ptr M01_L01
       jmp       short M01_L12
M01_L13:
       test      r11d,80808080
       je        short M01_L15
M01_L14:
       and       r11d,80808080
       xor       r10d,r10d
       tzcnt     r10d,r11d
       shr       r10d,3
       add       rax,r10
       jmp       near ptr M01_L07
M01_L15:
       mov       r11d,ebx
       add       rax,4
       jmp       short M01_L14
M01_L16:
       xor       eax,eax
       xor       r10d,r10d
       cmp       edx,4
       jl        near ptr M01_L44
       mov       edx,edx
       lea       rdx,[rcx+rdx-4]
       cmp       rcx,rdx
       ja        near ptr M01_L43
M01_L17:
       mov       r11d,[rcx]
       jmp       near ptr M01_L38
M01_L18:
       add       rcx,4
       mov       r11,rdx
       sub       r11,rcx
       cmp       r11,10
       jl        near ptr M01_L40
       mov       r11d,[rcx]
       test      r11d,80808080
       jne       short M01_L21
       add       rcx,4
       and       rcx,0FFFFFFFFFFFFFFFC
       lea       r11,[rdx-0C]
M01_L19:
       vmovups   xmm0,[rcx]
       vpmovmskb ebx,xmm0
       test      ebx,ebx
       jne       short M01_L20
       add       rcx,10
       cmp       rcx,r11
       jbe       short M01_L19
       jmp       near ptr M01_L40
M01_L20:
       xor       r11d,r11d
       tzcnt     r11d,ebx
       add       rcx,r11
       cmp       rcx,rdx
       ja        near ptr M01_L43
       jmp       near ptr M01_L29
M01_L21:
       and       r11d,80808080
       tzcnt     r11d,r11d
       shr       r11d,3
       add       rcx,r11
       cmp       rdx,rcx
       jb        near ptr M01_L43
       jmp       near ptr M01_L29
M01_L22:
       cmp       r11b,2
       jb        near ptr M01_L52
       jmp       short M01_L25
M01_L23:
       dec       eax
       test      r11d,800000
       je        short M01_L27
       jmp       short M01_L26
M01_L24:
       add       rcx,4
       add       eax,0FFFFFFFE
       cmp       rcx,rdx
       ja        near ptr M01_L43
       mov       r11d,[rcx]
       mov       ebx,r11d
       and       ebx,0C0FF
       add       ebx,0FFFF7F3E
       cmp       ebx,1D
       ja        near ptr M01_L38
M01_L25:
       mov       ebx,r11d
       and       ebx,0C0FF0000
       add       ebx,7F3E0000
       cmp       ebx,1D0000
       jbe       short M01_L24
       jmp       short M01_L23
M01_L26:
       add       rcx,2
       jmp       near ptr M01_L40
M01_L27:
       test      r11d,r11d
       jge       short M01_L28
       add       rcx,3
       cmp       rcx,rdx
       ja        near ptr M01_L40
       jmp       short M01_L29
M01_L28:
       add       rcx,4
       jmp       near ptr M01_L40
M01_L29:
       mov       r11d,[rcx]
       add       r11d,0FFFF7F40
       test      r11d,0C0E0
       je        near ptr M01_L22
       add       r11d,0FF7FFFE0
       test      r11d,0C0C0F0
       jne       near ptr M01_L42
       jmp       near ptr M01_L39
M01_L30:
       lea       ebx,[r11-200D]
       test      ebx,200F
       je        near ptr M01_L52
M01_L31:
       sar       r11d,1F
       movsxd    r11,r11d
       lea       rcx,[rcx+r11+4]
       add       eax,0FFFFFFFE
M01_L32:
       mov       r11,rdx
       sub       r11,rcx
       cmp       r11,5
       jl        near ptr M01_L37
       mov       r11,[rcx]
       mov       ebx,r11d
       mov       rsi,0C0F0C0C0F0C0C0F0
       and       rsi,r11
       mov       rdi,80E08080E08080E0
       cmp       rsi,rdi
       jne       near ptr M01_L34
       cmp       byte ptr [rcx+8],0C0
       jge       near ptr M01_L34
       test      r11d,200F
       je        near ptr M01_L52
       lea       esi,[r11-200D]
       test      esi,200F
       je        near ptr M01_L52
       shr       r11,18
       test      r11d,200F
       je        short M01_L33
       mov       ebp,ebx
       mov       rbx,r11
       mov       r11d,ebp
       lea       esi,[rbx-200D]
       test      esi,200F
       je        near ptr M01_L31
       shr       rbx,18
       test      ebx,200F
       je        near ptr M01_L31
       add       ebx,0FFFFDFF3
       test      ebx,200F
       je        near ptr M01_L31
       add       rcx,9
       add       eax,0FFFFFFFA
       jmp       near ptr M01_L32
M01_L33:
       mov       r11d,ebx
       jmp       near ptr M01_L31
M01_L34:
       mov       rsi,0C0C0F0C0C0F0
       and       rsi,r11
       mov       rdi,8080E08080E0
       cmp       rsi,rdi
       jne       short M01_L36
       test      r11d,200F
       je        near ptr M01_L52
       lea       esi,[r11-200D]
       test      esi,200F
       je        near ptr M01_L52
       shr       r11,18
       test      r11d,200F
       je        short M01_L35
       mov       ebp,ebx
       mov       rbx,r11
       mov       r11d,ebp
       add       ebx,0FFFFDFF3
       test      ebx,200F
       je        near ptr M01_L31
       jmp       short M01_L41
M01_L35:
       mov       r11d,ebx
       jmp       near ptr M01_L31
M01_L36:
       lea       r11d,[rbx-8080E0]
       test      r11d,0C0C0F0
       mov       r11d,ebx
       je        short M01_L39
       jmp       short M01_L38
M01_L37:
       cmp       rcx,rdx
       ja        near ptr M01_L43
       mov       ebx,[rcx]
       lea       r11d,[rbx-8080E0]
       test      r11d,0C0C0F0
       mov       r11d,ebx
       je        short M01_L39
M01_L38:
       test      r11d,80808080
       jne       near ptr M01_L21
       jmp       near ptr M01_L18
M01_L39:
       test      r11d,200F
       je        near ptr M01_L52
       jmp       near ptr M01_L30
M01_L40:
       cmp       rcx,rdx
       jbe       near ptr M01_L17
       jmp       short M01_L43
M01_L41:
       add       rcx,6
       add       eax,0FFFFFFFC
       jmp       short M01_L40
M01_L42:
       and       r11d,0C0C0FFFF
       cmp       r11d,80003FFF
       jg        near ptr M01_L52
       ror       r11d,8
       add       r11d,0EF7FFFF0
       cmp       r11d,3FFFFFF
       ja        near ptr M01_L52
       add       rcx,4
       add       eax,0FFFFFFFE
       dec       r10d
       jmp       short M01_L40
M01_L43:
       sub       rdx,rcx
       add       rdx,4
       jmp       near ptr M01_L51
M01_L44:
       mov       edx,edx
       test      rdx,rdx
       je        near ptr M01_L52
M01_L45:
       movzx     r11d,byte ptr [rcx]
       cmp       r11d,80
       jae       short M01_L46
       inc       rcx
       dec       rdx
       jmp       near ptr M01_L51
M01_L46:
       cmp       rdx,2
       jb        near ptr M01_L52
       movzx     ebx,byte ptr [rcx+1]
       cmp       r11d,0E0
       jae       short M01_L47
       cmp       r11d,0C2
       jb        near ptr M01_L52
       add       ebx,0FFFFFF80
       movzx     r11d,bl
       cmp       r11d,3F
       jg        short M01_L52
       add       rcx,2
       dec       eax
       add       rdx,0FFFFFFFFFFFFFFFE
       jmp       short M01_L51
M01_L47:
       cmp       rdx,3
       jb        short M01_L52
       cmp       r11d,0F0
       jae       short M01_L52
       cmp       r11d,0E0
       jne       short M01_L48
       lea       r11d,[rbx-0A0]
       cmp       r11d,1F
       jbe       short M01_L50
       jmp       short M01_L52
M01_L48:
       cmp       r11d,0ED
       jne       short M01_L49
       lea       r11d,[rbx-80]
       cmp       r11d,1F
       jbe       short M01_L50
       jmp       short M01_L52
M01_L49:
       lea       r11d,[rbx-80]
       movzx     r11d,r11b
       cmp       r11d,3F
       jg        short M01_L52
M01_L50:
       cmp       byte ptr [rcx+2],0C0
       jge       short M01_L52
       add       rcx,3
       add       eax,0FFFFFFFE
       add       rdx,0FFFFFFFFFFFFFFFD
M01_L51:
       test      rdx,rdx
       jne       near ptr M01_L45
M01_L52:
       mov       [r8],eax
       mov       [r9],r10d
       jmp       near ptr M01_L08
; Total bytes of code 1552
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
       je        short M03_L01
       test      rdi,rdi
       je        short M03_L03
       mov       ecx,esi
       or        ecx,r15d
       jl        short M03_L04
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
       jne       short M03_L05
M03_L00:
       add       rsp,58
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       pop       rbp
       ret
M03_L01:
       mov       ecx,0A
M03_L02:
       mov       edx,31
       call      qword ptr [7FFF58A760B8]
       int       3
M03_L03:
       mov       ecx,0E
       jmp       short M03_L02
M03_L04:
       mov       ecx,0C
       mov       edx,10
       test      esi,esi
       cmovge    ecx,edx
       mov       edx,0D
       call      qword ptr [7FFF589F5920]
       int       3
M03_L05:
       mov       [rsp+20],r15d
       mov       [rsp+28],ecx
       mov       [rsp+30],eax
       mov       dword ptr [rsp+38],1
       mov       rcx,r14
       mov       rdx,rbx
       mov       r8d,esi
       mov       r9,rdi
       call      qword ptr [7FFF58A760D0]
       jmp       short M03_L00
; Total bytes of code 225
```
```assembly
; System.Text.Unicode.Utf8Utility.TranscodeToUtf16(Byte*, Int32, Char*, Int32, Byte* ByRef, Char* ByRef)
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
       cmp       rax,10
       jb        near ptr M04_L02
       cmp       rax,40
       jb        near ptr M04_L08
       lea       rsi,[rax-40]
       vmovups   zmm0,[rcx]
       vbroadcastss zmm1,dword ptr [7FFF586ECE40]
       vptestmd  k1,zmm0,zmm1
       kortestw  k1,k1
       jne       near ptr M04_L02
       vmovaps   zmm2,zmm0
       vpmovzxbw zmm2,ymm2
       vextracti32x8 ymm0,zmm0,1
       vpmovzxbw zmm0,ymm0
       vmovups   [r8],zmm2
       vmovups   [r8+40],zmm0
       lea       rdi,[r8+80]
       test      dil,1
       jne       near ptr M04_L04
       and       rdi,0FFFFFFFFFFFFFFC0
       mov       rbx,rdi
       sub       rbx,r8
       shr       rbx,1
M04_L00:
       cmp       rbx,rsi
       ja        short M04_L02
M04_L01:
       vmovups   zmm0,[rcx+rbx]
       vptestmd  k1,zmm0,zmm1
       kortestw  k1,k1
       jne       short M04_L02
       vmovaps   zmm2,zmm0
       vpmovzxbw zmm2,ymm2
       vextracti32x8 ymm0,zmm0,1
       vpmovzxbw zmm0,ymm0
       vmovups   [rdi],zmm2
       vmovups   [rdi+40],zmm0
       add       rbx,40
       add       rdi,80
       cmp       rbx,rsi
       jbe       short M04_L01
M04_L02:
       sub       rax,rbx
       cmp       rax,4
       jb        short M04_L05
       lea       rsi,[rbx+rax-4]
       mov       edi,[rcx+rbx]
       test      edi,80808080
       jne       near ptr M04_L17
M04_L03:
       lea       rbp,[r8+rbx*2]
       vmovd     xmm0,edi
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [rbp],xmm0
       add       rbx,4
       cmp       rbx,rsi
       ja        short M04_L05
       mov       edi,[rcx+rbx]
       test      edi,80808080
       jne       near ptr M04_L17
       jmp       short M04_L03
M04_L04:
       mov       ebx,40
       jmp       near ptr M04_L00
M04_L05:
       test      al,2
       je        short M04_L06
       movzx     edi,word ptr [rcx+rbx]
       test      edi,80808080
       jne       near ptr M04_L17
       movzx     esi,dil
       mov       [r8+rbx*2],si
       shr       edi,8
       mov       [r8+rbx*2+2],di
       add       rbx,2
M04_L06:
       test      al,1
       jne       near ptr M04_L16
M04_L07:
       add       rcx,rbx
       lea       r8,[r8+rbx*2]
       cmp       ebx,edx
       jne       near ptr M04_L18
       mov       [r10],rcx
       mov       [r11],r8
       xor       eax,eax
       vzeroupper
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M04_L08:
       cmp       rax,20
       jb        near ptr M04_L12
       lea       rsi,[rax-20]
       vmovups   ymm0,[rcx]
       vptest    ymm0,ymmword ptr [7FFF586ECE60]
       jne       near ptr M04_L02
       vmovaps   ymm1,ymm0
       vpmovzxbw ymm1,xmm1
       vextracti128 xmm0,ymm0,1
       vpmovzxbw ymm0,xmm0
       vmovups   [r8],ymm1
       vmovups   [r8+20],ymm0
       lea       rdi,[r8+40]
       test      dil,1
       jne       short M04_L09
       and       rdi,0FFFFFFFFFFFFFFE0
       mov       rbx,rdi
       sub       rbx,r8
       shr       rbx,1
       jmp       short M04_L11
M04_L09:
       mov       ebx,20
       cmp       rbx,rsi
       ja        near ptr M04_L02
M04_L10:
       vmovups   ymm0,[rcx+rbx]
       vptest    ymm0,ymmword ptr [7FFF586ECE60]
       jne       near ptr M04_L02
       vmovaps   ymm1,ymm0
       vpmovzxbw ymm1,xmm1
       vextracti128 xmm0,ymm0,1
       vpmovzxbw ymm0,xmm0
       vmovups   [rdi],ymm1
       vmovups   [rdi+20],ymm0
       add       rbx,20
       add       rdi,40
M04_L11:
       cmp       rbx,rsi
       jbe       short M04_L10
       jmp       near ptr M04_L02
M04_L12:
       lea       rsi,[rax-10]
       vmovups   xmm0,[rcx]
       vptest    xmm0,xmmword ptr [7FFF586ECE60]
       jne       near ptr M04_L02
       vpmovzxbw xmm1,xmm0
       vpsrldq   xmm0,xmm0,8
       vpmovzxbw xmm0,xmm0
       vmovups   [r8],xmm1
       vmovups   [r8+10],xmm0
       lea       rdi,[r8+20]
       test      dil,1
       jne       short M04_L13
       and       rdi,0FFFFFFFFFFFFFFF0
       mov       rbx,rdi
       sub       rbx,r8
       shr       rbx,1
       jmp       short M04_L15
M04_L13:
       mov       ebx,10
       cmp       rbx,rsi
       ja        near ptr M04_L02
M04_L14:
       vmovups   xmm0,[rcx+rbx]
       vptest    xmm0,xmmword ptr [7FFF586ECE60]
       jne       near ptr M04_L02
       vpmovzxbw xmm1,xmm0
       vpsrldq   xmm0,xmm0,8
       vpmovzxbw xmm0,xmm0
       vmovups   [rdi],xmm1
       vmovups   [rdi+10],xmm0
       add       rbx,10
       add       rdi,20
M04_L15:
       cmp       rbx,rsi
       jbe       short M04_L14
       jmp       near ptr M04_L02
M04_L16:
       movzx     edi,byte ptr [rcx+rbx]
       test      dil,80
       jne       near ptr M04_L07
       mov       [r8+rbx*2],di
       inc       rbx
       jmp       near ptr M04_L07
M04_L17:
       movzx     eax,dil
       test      al,80
       jne       near ptr M04_L07
       movzx     eax,dil
       mov       [r8+rbx*2],ax
       inc       rbx
       shr       edi,8
       jmp       short M04_L17
M04_L18:
       sub       edx,ebx
       sub       r9d,ebx
       cmp       edx,4
       jl        near ptr M04_L65
       lea       rdx,[rcx+rdx-4]
M04_L19:
       mov       eax,[rcx]
       jmp       near ptr M04_L53
M04_L20:
       cmp       r9d,4
       jl        near ptr M04_L60
       vmovd     xmm0,eax
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       add       rcx,4
       add       r8,8
       add       r9d,0FFFFFFFC
       mov       eax,edx
       sub       eax,ecx
       add       eax,4
       cmp       eax,r9d
       jbe       short M04_L21
       mov       eax,r9d
M04_L21:
       shr       eax,3
       xor       ebx,ebx
       jmp       short M04_L23
M04_L22:
       mov       esi,[rcx]
       mov       edi,[rcx+4]
       mov       ebp,esi
       or        ebp,edi
       test      ebp,80808080
       jne       short M04_L24
       add       rcx,8
       vmovd     xmm0,esi
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       vmovd     xmm0,edi
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8+8],xmm0
       add       r8,10
       inc       ebx
M04_L23:
       cmp       ebx,eax
       jb        short M04_L22
       jmp       near ptr M04_L55
M04_L24:
       test      esi,80808080
       jne       short M04_L25
       vmovd     xmm0,esi
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       mov       esi,edi
       add       rcx,4
       add       r8,8
       add       r9d,0FFFFFFFC
M04_L25:
       lea       eax,[rbx*8]
       sub       r9d,eax
M04_L26:
       test      sil,80
       jne       short M04_L27
       cmp       r9d,3
       jl        short M04_L30
       jmp       short M04_L28
M04_L27:
       lea       eax,[rsi-80C0]
       test      eax,0C0E0
       je        near ptr M04_L35
       jmp       near ptr M04_L34
M04_L28:
       mov       eax,1
       movzx     ebx,sil
       mov       [r8],bx
       test      esi,8000
       jne       short M04_L29
       mov       eax,2
       mov       ebx,esi
       shr       ebx,8
       movzx     edi,bl
       mov       [r8+2],di
       test      esi,800000
       jne       short M04_L29
       mov       eax,3
       shr       ebx,8
       movzx     esi,bl
       mov       [r8+4],si
M04_L29:
       add       rcx,rax
       lea       r8,[r8+rax*2]
       sub       r9d,eax
       jmp       short M04_L31
M04_L30:
       test      r9d,r9d
       je        short M04_L33
       inc       rcx
       mov       rax,r8
       lea       r8,[rax+2]
       movzx     ebx,sil
       mov       [rax],bx
       dec       r9d
       test      esi,8000
       jne       short M04_L31
       test      r9d,r9d
       je        short M04_L33
       jmp       short M04_L32
M04_L31:
       cmp       rcx,rdx
       ja        near ptr M04_L60
       jmp       near ptr M04_L43
M04_L32:
       inc       rcx
       mov       r9d,esi
       shr       r9d,8
       mov       rax,r8
       lea       r8,[rax+2]
       movzx     r9d,r9b
       mov       [rax],r9w
       test      esi,800000
       je        short M04_L33
       xor       r9d,r9d
       jmp       short M04_L31
M04_L33:
       mov       eax,1
       jmp       near ptr M04_L70
M04_L34:
       lea       eax,[rsi-8080E0]
       test      eax,0C0C0F0
       je        near ptr M04_L54
       jmp       near ptr M04_L45
M04_L35:
       cmp       sil,0C2
       jb        near ptr M04_L57
       jmp       short M04_L38
M04_L36:
       mov       eax,esi
       shr       eax,8
       movzx     eax,al
       movzx     ebx,sil
       shl       ebx,6
       lea       eax,[rax+rbx-3080]
       test      esi,800000
       je        short M04_L40
       jmp       short M04_L39
M04_L37:
       cmp       r9d,2
       jl        near ptr M04_L60
       mov       eax,esi
       and       eax,3F003F00
       shr       eax,8
       and       esi,1F001F
       shl       esi,6
       or        eax,esi
       mov       [r8],eax
       add       rcx,4
       add       r8,4
       add       r9d,0FFFFFFFE
       cmp       rcx,rdx
       ja        near ptr M04_L60
       mov       esi,[rcx]
       mov       eax,esi
       and       eax,0C0FF
       add       eax,0FFFF7F3E
       cmp       eax,1D
       jbe       short M04_L38
       mov       eax,esi
       jmp       near ptr M04_L53
M04_L38:
       mov       eax,esi
       and       eax,0C0FF0000
       add       eax,7F3E0000
       cmp       eax,1D0000
       jbe       short M04_L37
       jmp       near ptr M04_L36
M04_L39:
       test      r9d,r9d
       je        near ptr M04_L60
       jmp       short M04_L44
M04_L40:
       test      esi,esi
       jge       short M04_L41
       cmp       r9d,2
       jl        near ptr M04_L60
       jmp       short M04_L42
M04_L41:
       cmp       r9d,3
       jl        near ptr M04_L60
       jmp       near ptr M04_L56
M04_L42:
       mov       [r8],ax
       mov       eax,esi
       shr       eax,10
       movzx     eax,al
       mov       [r8+2],ax
       add       rcx,3
       add       r8,4
       add       r9d,0FFFFFFFE
       cmp       rdx,rcx
       jb        near ptr M04_L60
M04_L43:
       mov       esi,[rcx]
       jmp       near ptr M04_L27
M04_L44:
       mov       [r8],ax
       add       rcx,2
       add       r8,2
       dec       r9d
       cmp       rdx,rcx
       jb        near ptr M04_L60
       mov       esi,[rcx]
       jmp       near ptr M04_L34
M04_L45:
       lea       eax,[rsi+7F7F7F10]
       test      eax,0C0C0C0F8
       je        near ptr M04_L58
       jmp       near ptr M04_L57
M04_L46:
       lea       eax,[rsi-200D]
       test      eax,200F
       je        near ptr M04_L57
       test      r9d,r9d
       je        near ptr M04_L33
       lea       eax,[rsi+20000000]
       test      eax,0F0000000
       jne       short M04_L47
       cmp       r9d,1
       jle       short M04_L47
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,3
       jl        short M04_L47
       mov       eax,[rcx+3]
       lea       ebx,[rax-8080E0]
       test      ebx,0C0C0F0
       jne       short M04_L47
       test      eax,200F
       jne       short M04_L48
M04_L47:
       mov       eax,esi
       and       eax,3F0000
       shr       eax,10
       mov       ebx,esi
       and       ebx,3F00
       shr       ebx,2
       or        eax,ebx
       mov       ebx,esi
       and       ebx,0F
       shl       ebx,0C
       or        eax,ebx
       mov       [r8],ax
       add       rcx,3
       add       r8,2
       dec       r9d
       jmp       short M04_L49
M04_L48:
       lea       ebx,[rax-200D]
       test      ebx,200F
       je        short M04_L47
       mov       ebx,esi
       and       ebx,3F0000
       shr       ebx,10
       mov       edi,esi
       and       edi,3F00
       shr       edi,2
       or        ebx,edi
       mov       edi,esi
       and       edi,0F
       shl       edi,0C
       or        ebx,edi
       mov       [r8],bx
       mov       ebx,eax
       and       ebx,3F0000
       shr       ebx,10
       mov       edi,eax
       and       edi,3F00
       shr       edi,2
       or        ebx,edi
       and       eax,0F
       shl       eax,0C
       or        eax,ebx
       mov       [r8+2],ax
       add       rcx,6
       add       r8,4
       add       r9d,0FFFFFFFE
M04_L49:
       test      esi,esi
       jl        short M04_L50
       test      r9d,r9d
       je        near ptr M04_L33
       jmp       short M04_L51
M04_L50:
       cmp       rcx,rdx
       ja        near ptr M04_L60
       jmp       short M04_L52
M04_L51:
       mov       eax,esi
       shr       eax,18
       mov       [r8],ax
       inc       rcx
       add       r8,2
       dec       r9d
       jmp       short M04_L50
M04_L52:
       mov       esi,[rcx]
       lea       eax,[rsi-8080E0]
       test      eax,0C0C0F0
       je        short M04_L54
       mov       eax,esi
M04_L53:
       test      eax,80808080
       je        near ptr M04_L20
       mov       esi,eax
       jmp       near ptr M04_L26
M04_L54:
       test      esi,200F
       je        short M04_L57
       jmp       near ptr M04_L46
M04_L55:
       lea       eax,[rbx*8]
       sub       r9d,eax
       jmp       near ptr M04_L59
M04_L56:
       mov       [r8],ax
       shr       esi,10
       movzx     eax,sil
       mov       [r8+2],ax
       mov       eax,esi
       shr       eax,8
       mov       [r8+4],ax
       add       rcx,4
       add       r8,6
       add       r9d,0FFFFFFFD
       jmp       short M04_L59
M04_L57:
       mov       eax,3
       jmp       near ptr M04_L70
M04_L58:
       movzx     eax,si
       ror       eax,8
       add       eax,0FFFFF70
       cmp       eax,3FFFFFF
       ja        short M04_L57
       cmp       r9d,2
       jl        near ptr M04_L33
       movzx     eax,sil
       shl       eax,8
       mov       ebx,esi
       and       ebx,3F00
       shr       ebx,6
       or        eax,ebx
       mov       ebx,esi
       and       ebx,300000
       shr       ebx,14
       or        eax,ebx
       mov       ebx,esi
       and       ebx,3F000000
       shr       ebx,8
       or        eax,ebx
       mov       ebx,esi
       and       ebx,0F0000
       shl       ebx,6
       or        eax,ebx
       add       eax,0DBFFE7C0
       mov       [r8],eax
       add       rcx,4
       add       r8,4
       add       r9d,0FFFFFFFE
M04_L59:
       cmp       rcx,rdx
       jbe       near ptr M04_L19
M04_L60:
       sub       edx,ecx
       add       edx,4
       test      edx,edx
       jle       near ptr M04_L68
M04_L61:
       movzx     eax,byte ptr [rcx]
       cmp       eax,7F
       ja        short M04_L63
       test      r9d,r9d
       je        near ptr M04_L33
       mov       [r8],ax
       inc       rcx
       add       r8,2
       dec       edx
M04_L62:
       dec       r9d
       jmp       near ptr M04_L65
M04_L63:
       add       eax,0FFFFFF3E
       cmp       al,1D
       ja        short M04_L64
       cmp       edx,2
       jl        near ptr M04_L69
       movzx     ebx,byte ptr [rcx+1]
       lea       esi,[rbx-80]
       movzx     esi,sil
       cmp       esi,3F
       jg        near ptr M04_L57
       test      r9d,r9d
       je        near ptr M04_L33
       shl       eax,6
       add       eax,ebx
       mov       [r8],ax
       add       rcx,2
       add       r8,2
       add       edx,0FFFFFFFE
       jmp       short M04_L62
M04_L64:
       cmp       al,2D
       ja        near ptr M04_L67
       cmp       edx,3
       jl        near ptr M04_L66
       movzx     ebx,byte ptr [rcx+1]
       movzx     esi,byte ptr [rcx+2]
       lea       edi,[rbx-80]
       movzx     edi,dil
       cmp       edi,3F
       jg        near ptr M04_L57
       lea       edi,[rsi-80]
       movzx     edi,dil
       cmp       edi,3F
       jg        near ptr M04_L57
       shl       eax,0C
       shl       ebx,6
       add       eax,ebx
       cmp       eax,20800
       jb        near ptr M04_L57
       add       eax,0FFFD2800
       cmp       eax,800
       jb        near ptr M04_L57
       test      r9d,r9d
       je        near ptr M04_L33
       add       esi,eax
       add       esi,0D780
       mov       [r8],si
       add       rcx,3
       add       r8,2
       add       edx,0FFFFFFFD
       jmp       near ptr M04_L62
M04_L65:
       test      edx,edx
       jg        near ptr M04_L61
       jmp       near ptr M04_L68
M04_L66:
       cmp       edx,2
       jl        near ptr M04_L69
       movzx     edx,byte ptr [rcx+1]
       lea       r9d,[rdx-80]
       movzx     r9d,r9b
       cmp       r9d,3F
       jg        near ptr M04_L57
       shl       eax,6
       add       eax,edx
       cmp       eax,820
       jb        near ptr M04_L57
       add       eax,0FFFFF4A0
       cmp       eax,1F
       ja        short M04_L69
       jmp       near ptr M04_L57
M04_L67:
       cmp       al,32
       ja        near ptr M04_L57
       cmp       edx,2
       jl        short M04_L69
       movzx     r9d,byte ptr [rcx+1]
       lea       ebx,[r9-80]
       movzx     ebx,bl
       cmp       ebx,3F
       jg        near ptr M04_L57
       shl       eax,6
       lea       eax,[rax+r9-0C10]
       cmp       eax,0FF
       ja        near ptr M04_L57
       cmp       edx,3
       jl        short M04_L69
       movzx     eax,byte ptr [rcx+2]
       add       eax,0FFFFFF80
       movzx     eax,al
       cmp       eax,3F
       jg        near ptr M04_L57
       cmp       edx,4
       jl        short M04_L69
       movzx     eax,byte ptr [rcx+3]
       add       eax,0FFFFFF80
       movzx     eax,al
       cmp       eax,3F
       jle       near ptr M04_L33
       jmp       near ptr M04_L57
M04_L68:
       xor       eax,eax
       jmp       short M04_L70
M04_L69:
       mov       eax,2
M04_L70:
       mov       [r10],rcx
       mov       [r11],r8
       vzeroupper
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 2455
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.NullTerminatedScanAndDecodeBenchmarks.Baseline_Marshal_PtrToStringUTF8()
;     public string? Baseline_Marshal_PtrToStringUTF8() => Marshal.PtrToStringUTF8((IntPtr)_cstr.Pointer);
;                                                          ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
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
       mov       rbx,[rcx+28]
       test      rbx,0FFFFFFFFFFFF0000
       je        near ptr M00_L04
       mov       rcx,rbx
       call      qword ptr [7FFF5885D0B0]; System.SpanHelpers.IndexOfNullByte(Byte*)
       mov       esi,eax
       mov       r8,1978D400108
       mov       rdi,[r8]
       test      rbx,rbx
       je        near ptr M00_L05
       test      esi,esi
       jl        near ptr M00_L06
       lea       r8,[rbp-40]
       lea       r9,[rbp-48]
       mov       rcx,rbx
       mov       edx,esi
       call      qword ptr [7FFF5896D770]; System.Text.Unicode.Utf8Utility.GetPointerToFirstInvalidByte(Byte*, Int32, Int32 ByRef, Int32 ByRef)
       mov       r9d,eax
       sub       r9d,ebx
       mov       r14d,r9d
       add       r14d,[rbp-40]
       cmp       r9d,esi
       jne       near ptr M00_L07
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
       je        near ptr M00_L08
       mov       ecx,esi
       or        ecx,r14d
       jl        near ptr M00_L09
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
       jne       near ptr M00_L10
M00_L01:
       xor       ecx,ecx
       mov       [rbp-38],rcx
       jmp       short M00_L03
M00_L02:
       mov       r15,1A73C1F0008
M00_L03:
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
M00_L04:
       xor       r15d,r15d
       jmp       short M00_L03
M00_L05:
       mov       ecx,0A
       mov       edx,31
       call      qword ptr [7FFF58A86058]
       int       3
M00_L06:
       mov       ecx,1B
       mov       edx,0D
       call      qword ptr [7FFF58A05920]
       int       3
M00_L07:
       mov       rcx,rdi
       mov       rdx,rbx
       mov       r8d,esi
       call      qword ptr [7FFF58A868B0]
       add       r14d,eax
       jns       near ptr M00_L00
       call      qword ptr [7FFF58A868C8]
       int       3
M00_L08:
       mov       ecx,0E
       mov       edx,31
       call      qword ptr [7FFF58A86058]
       int       3
M00_L09:
       mov       ecx,10
       mov       edx,0D
       call      qword ptr [7FFF58A05920]
       int       3
M00_L10:
       mov       [rsp+20],r14d
       mov       [rsp+28],ecx
       mov       [rsp+30],edx
       mov       dword ptr [rsp+38],1
       mov       rcx,rdi
       mov       rdx,rbx
       mov       r8d,esi
       mov       r9,r13
       call      qword ptr [7FFF58A86070]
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
       call      qword ptr [7FFF58A86928]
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
       vptest    xmm0,xmmword ptr [7FFF586FDE80]
       jne       near ptr M02_L02
       lea       rbx,[r11+r10-10]
       lea       rax,[r11+10]
       and       rax,0FFFFFFFFFFFFFFF0
       vmovdqa   xmm0,xmmword ptr [rax]
       vptest    xmm0,xmmword ptr [7FFF586FDE80]
       jne       near ptr M02_L01
M02_L10:
       add       rax,10
       cmp       rax,rbx
       ja        near ptr M02_L01
       vmovdqa   xmm0,xmmword ptr [rax]
       vptest    xmm0,xmmword ptr [7FFF586FDE80]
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
       push      rbp
       push      rbx
       mov       r10,[rsp+48]
       mov       r11,[rsp+50]
       cmp       edx,r9d
       mov       eax,r9d
       cmovle    eax,edx
       xor       ebx,ebx
       cmp       rax,10
       jb        near ptr M03_L02
       cmp       rax,40
       jb        near ptr M03_L08
       lea       rsi,[rax-40]
       vmovups   zmm0,[rcx]
       vbroadcastss zmm1,dword ptr [7FFF586FCE40]
       vptestmd  k1,zmm0,zmm1
       kortestw  k1,k1
       jne       near ptr M03_L02
       vmovaps   zmm2,zmm0
       vpmovzxbw zmm2,ymm2
       vextracti32x8 ymm0,zmm0,1
       vpmovzxbw zmm0,ymm0
       vmovups   [r8],zmm2
       vmovups   [r8+40],zmm0
       lea       rdi,[r8+80]
       test      dil,1
       jne       near ptr M03_L04
       and       rdi,0FFFFFFFFFFFFFFC0
       mov       rbx,rdi
       sub       rbx,r8
       shr       rbx,1
M03_L00:
       cmp       rbx,rsi
       ja        short M03_L02
M03_L01:
       vmovups   zmm0,[rcx+rbx]
       vptestmd  k1,zmm0,zmm1
       kortestw  k1,k1
       jne       short M03_L02
       vmovaps   zmm2,zmm0
       vpmovzxbw zmm2,ymm2
       vextracti32x8 ymm0,zmm0,1
       vpmovzxbw zmm0,ymm0
       vmovups   [rdi],zmm2
       vmovups   [rdi+40],zmm0
       add       rbx,40
       add       rdi,80
       cmp       rbx,rsi
       jbe       short M03_L01
M03_L02:
       sub       rax,rbx
       cmp       rax,4
       jb        short M03_L05
       lea       rsi,[rbx+rax-4]
       mov       edi,[rcx+rbx]
       test      edi,80808080
       jne       near ptr M03_L17
M03_L03:
       lea       rbp,[r8+rbx*2]
       vmovd     xmm0,edi
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [rbp],xmm0
       add       rbx,4
       cmp       rbx,rsi
       ja        short M03_L05
       mov       edi,[rcx+rbx]
       test      edi,80808080
       jne       near ptr M03_L17
       jmp       short M03_L03
M03_L04:
       mov       ebx,40
       jmp       near ptr M03_L00
M03_L05:
       test      al,2
       je        short M03_L06
       movzx     edi,word ptr [rcx+rbx]
       test      edi,80808080
       jne       near ptr M03_L17
       movzx     esi,dil
       mov       [r8+rbx*2],si
       shr       edi,8
       mov       [r8+rbx*2+2],di
       add       rbx,2
M03_L06:
       test      al,1
       jne       near ptr M03_L16
M03_L07:
       add       rcx,rbx
       lea       r8,[r8+rbx*2]
       cmp       ebx,edx
       jne       near ptr M03_L18
       mov       [r10],rcx
       mov       [r11],r8
       xor       eax,eax
       vzeroupper
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M03_L08:
       cmp       rax,20
       jb        near ptr M03_L12
       lea       rsi,[rax-20]
       vmovups   ymm0,[rcx]
       vptest    ymm0,ymmword ptr [7FFF586FCE60]
       jne       near ptr M03_L02
       vmovaps   ymm1,ymm0
       vpmovzxbw ymm1,xmm1
       vextracti128 xmm0,ymm0,1
       vpmovzxbw ymm0,xmm0
       vmovups   [r8],ymm1
       vmovups   [r8+20],ymm0
       lea       rdi,[r8+40]
       test      dil,1
       jne       short M03_L09
       and       rdi,0FFFFFFFFFFFFFFE0
       mov       rbx,rdi
       sub       rbx,r8
       shr       rbx,1
       jmp       short M03_L11
M03_L09:
       mov       ebx,20
       cmp       rbx,rsi
       ja        near ptr M03_L02
M03_L10:
       vmovups   ymm0,[rcx+rbx]
       vptest    ymm0,ymmword ptr [7FFF586FCE60]
       jne       near ptr M03_L02
       vmovaps   ymm1,ymm0
       vpmovzxbw ymm1,xmm1
       vextracti128 xmm0,ymm0,1
       vpmovzxbw ymm0,xmm0
       vmovups   [rdi],ymm1
       vmovups   [rdi+20],ymm0
       add       rbx,20
       add       rdi,40
M03_L11:
       cmp       rbx,rsi
       jbe       short M03_L10
       jmp       near ptr M03_L02
M03_L12:
       lea       rsi,[rax-10]
       vmovups   xmm0,[rcx]
       vptest    xmm0,xmmword ptr [7FFF586FCE60]
       jne       near ptr M03_L02
       vpmovzxbw xmm1,xmm0
       vpsrldq   xmm0,xmm0,8
       vpmovzxbw xmm0,xmm0
       vmovups   [r8],xmm1
       vmovups   [r8+10],xmm0
       lea       rdi,[r8+20]
       test      dil,1
       jne       short M03_L13
       and       rdi,0FFFFFFFFFFFFFFF0
       mov       rbx,rdi
       sub       rbx,r8
       shr       rbx,1
       jmp       short M03_L15
M03_L13:
       mov       ebx,10
       cmp       rbx,rsi
       ja        near ptr M03_L02
M03_L14:
       vmovups   xmm0,[rcx+rbx]
       vptest    xmm0,xmmword ptr [7FFF586FCE60]
       jne       near ptr M03_L02
       vpmovzxbw xmm1,xmm0
       vpsrldq   xmm0,xmm0,8
       vpmovzxbw xmm0,xmm0
       vmovups   [rdi],xmm1
       vmovups   [rdi+10],xmm0
       add       rbx,10
       add       rdi,20
M03_L15:
       cmp       rbx,rsi
       jbe       short M03_L14
       jmp       near ptr M03_L02
M03_L16:
       movzx     edi,byte ptr [rcx+rbx]
       test      dil,80
       jne       near ptr M03_L07
       mov       [r8+rbx*2],di
       inc       rbx
       jmp       near ptr M03_L07
M03_L17:
       movzx     eax,dil
       test      al,80
       jne       near ptr M03_L07
       movzx     eax,dil
       mov       [r8+rbx*2],ax
       inc       rbx
       shr       edi,8
       jmp       short M03_L17
M03_L18:
       sub       edx,ebx
       sub       r9d,ebx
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
       mov       eax,edx
       sub       eax,ecx
       add       eax,4
       cmp       eax,r9d
       jbe       short M03_L21
       mov       eax,r9d
M03_L21:
       shr       eax,3
       xor       ebx,ebx
       jmp       short M03_L23
M03_L22:
       mov       esi,[rcx]
       mov       edi,[rcx+4]
       mov       ebp,esi
       or        ebp,edi
       test      ebp,80808080
       jne       short M03_L24
       add       rcx,8
       vmovd     xmm0,esi
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       vmovd     xmm0,edi
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8+8],xmm0
       add       r8,10
       inc       ebx
M03_L23:
       cmp       ebx,eax
       jb        short M03_L22
       jmp       near ptr M03_L55
M03_L24:
       test      esi,80808080
       jne       short M03_L25
       vmovd     xmm0,esi
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       mov       esi,edi
       add       rcx,4
       add       r8,8
       add       r9d,0FFFFFFFC
M03_L25:
       lea       eax,[rbx*8]
       sub       r9d,eax
M03_L26:
       test      sil,80
       jne       short M03_L27
       cmp       r9d,3
       jl        short M03_L30
       jmp       short M03_L28
M03_L27:
       lea       eax,[rsi-80C0]
       test      eax,0C0E0
       je        near ptr M03_L35
       jmp       near ptr M03_L34
M03_L28:
       mov       eax,1
       movzx     ebx,sil
       mov       [r8],bx
       test      esi,8000
       jne       short M03_L29
       mov       eax,2
       mov       ebx,esi
       shr       ebx,8
       movzx     edi,bl
       mov       [r8+2],di
       test      esi,800000
       jne       short M03_L29
       mov       eax,3
       shr       ebx,8
       movzx     esi,bl
       mov       [r8+4],si
M03_L29:
       add       rcx,rax
       lea       r8,[r8+rax*2]
       sub       r9d,eax
       jmp       short M03_L31
M03_L30:
       test      r9d,r9d
       je        short M03_L33
       inc       rcx
       mov       rax,r8
       lea       r8,[rax+2]
       movzx     ebx,sil
       mov       [rax],bx
       dec       r9d
       test      esi,8000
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
       mov       r9d,esi
       shr       r9d,8
       mov       rax,r8
       lea       r8,[rax+2]
       movzx     r9d,r9b
       mov       [rax],r9w
       test      esi,800000
       je        short M03_L33
       xor       r9d,r9d
       jmp       short M03_L31
M03_L33:
       mov       eax,1
       jmp       near ptr M03_L70
M03_L34:
       lea       eax,[rsi-8080E0]
       test      eax,0C0C0F0
       je        near ptr M03_L54
       jmp       near ptr M03_L45
M03_L35:
       cmp       sil,0C2
       jb        near ptr M03_L57
       jmp       short M03_L38
M03_L36:
       mov       eax,esi
       shr       eax,8
       movzx     eax,al
       movzx     ebx,sil
       shl       ebx,6
       lea       eax,[rax+rbx-3080]
       test      esi,800000
       je        short M03_L40
       jmp       short M03_L39
M03_L37:
       cmp       r9d,2
       jl        near ptr M03_L60
       mov       eax,esi
       and       eax,3F003F00
       shr       eax,8
       and       esi,1F001F
       shl       esi,6
       or        eax,esi
       mov       [r8],eax
       add       rcx,4
       add       r8,4
       add       r9d,0FFFFFFFE
       cmp       rcx,rdx
       ja        near ptr M03_L60
       mov       esi,[rcx]
       mov       eax,esi
       and       eax,0C0FF
       add       eax,0FFFF7F3E
       cmp       eax,1D
       jbe       short M03_L38
       mov       eax,esi
       jmp       near ptr M03_L53
M03_L38:
       mov       eax,esi
       and       eax,0C0FF0000
       add       eax,7F3E0000
       cmp       eax,1D0000
       jbe       short M03_L37
       jmp       near ptr M03_L36
M03_L39:
       test      r9d,r9d
       je        near ptr M03_L60
       jmp       short M03_L44
M03_L40:
       test      esi,esi
       jge       short M03_L41
       cmp       r9d,2
       jl        near ptr M03_L60
       jmp       short M03_L42
M03_L41:
       cmp       r9d,3
       jl        near ptr M03_L60
       jmp       near ptr M03_L56
M03_L42:
       mov       [r8],ax
       mov       eax,esi
       shr       eax,10
       movzx     eax,al
       mov       [r8+2],ax
       add       rcx,3
       add       r8,4
       add       r9d,0FFFFFFFE
       cmp       rdx,rcx
       jb        near ptr M03_L60
M03_L43:
       mov       esi,[rcx]
       jmp       near ptr M03_L27
M03_L44:
       mov       [r8],ax
       add       rcx,2
       add       r8,2
       dec       r9d
       cmp       rdx,rcx
       jb        near ptr M03_L60
       mov       esi,[rcx]
       jmp       near ptr M03_L34
M03_L45:
       lea       eax,[rsi+7F7F7F10]
       test      eax,0C0C0C0F8
       je        near ptr M03_L58
       jmp       near ptr M03_L57
M03_L46:
       lea       eax,[rsi-200D]
       test      eax,200F
       je        near ptr M03_L57
       test      r9d,r9d
       je        near ptr M03_L33
       lea       eax,[rsi+20000000]
       test      eax,0F0000000
       jne       short M03_L47
       cmp       r9d,1
       jle       short M03_L47
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,3
       jl        short M03_L47
       mov       eax,[rcx+3]
       lea       ebx,[rax-8080E0]
       test      ebx,0C0C0F0
       jne       short M03_L47
       test      eax,200F
       jne       short M03_L48
M03_L47:
       mov       eax,esi
       and       eax,3F0000
       shr       eax,10
       mov       ebx,esi
       and       ebx,3F00
       shr       ebx,2
       or        eax,ebx
       mov       ebx,esi
       and       ebx,0F
       shl       ebx,0C
       or        eax,ebx
       mov       [r8],ax
       add       rcx,3
       add       r8,2
       dec       r9d
       jmp       short M03_L49
M03_L48:
       lea       ebx,[rax-200D]
       test      ebx,200F
       je        short M03_L47
       mov       ebx,esi
       and       ebx,3F0000
       shr       ebx,10
       mov       edi,esi
       and       edi,3F00
       shr       edi,2
       or        ebx,edi
       mov       edi,esi
       and       edi,0F
       shl       edi,0C
       or        ebx,edi
       mov       [r8],bx
       mov       ebx,eax
       and       ebx,3F0000
       shr       ebx,10
       mov       edi,eax
       and       edi,3F00
       shr       edi,2
       or        ebx,edi
       and       eax,0F
       shl       eax,0C
       or        eax,ebx
       mov       [r8+2],ax
       add       rcx,6
       add       r8,4
       add       r9d,0FFFFFFFE
M03_L49:
       test      esi,esi
       jl        short M03_L50
       test      r9d,r9d
       je        near ptr M03_L33
       jmp       short M03_L51
M03_L50:
       cmp       rcx,rdx
       ja        near ptr M03_L60
       jmp       short M03_L52
M03_L51:
       mov       eax,esi
       shr       eax,18
       mov       [r8],ax
       inc       rcx
       add       r8,2
       dec       r9d
       jmp       short M03_L50
M03_L52:
       mov       esi,[rcx]
       lea       eax,[rsi-8080E0]
       test      eax,0C0C0F0
       je        short M03_L54
       mov       eax,esi
M03_L53:
       test      eax,80808080
       je        near ptr M03_L20
       mov       esi,eax
       jmp       near ptr M03_L26
M03_L54:
       test      esi,200F
       je        short M03_L57
       jmp       near ptr M03_L46
M03_L55:
       lea       eax,[rbx*8]
       sub       r9d,eax
       jmp       near ptr M03_L59
M03_L56:
       mov       [r8],ax
       shr       esi,10
       movzx     eax,sil
       mov       [r8+2],ax
       mov       eax,esi
       shr       eax,8
       mov       [r8+4],ax
       add       rcx,4
       add       r8,6
       add       r9d,0FFFFFFFD
       jmp       short M03_L59
M03_L57:
       mov       eax,3
       jmp       near ptr M03_L70
M03_L58:
       movzx     eax,si
       ror       eax,8
       add       eax,0FFFFF70
       cmp       eax,3FFFFFF
       ja        short M03_L57
       cmp       r9d,2
       jl        near ptr M03_L33
       movzx     eax,sil
       shl       eax,8
       mov       ebx,esi
       and       ebx,3F00
       shr       ebx,6
       or        eax,ebx
       mov       ebx,esi
       and       ebx,300000
       shr       ebx,14
       or        eax,ebx
       mov       ebx,esi
       and       ebx,3F000000
       shr       ebx,8
       or        eax,ebx
       mov       ebx,esi
       and       ebx,0F0000
       shl       ebx,6
       or        eax,ebx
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
       movzx     ebx,byte ptr [rcx+1]
       lea       esi,[rbx-80]
       movzx     esi,sil
       cmp       esi,3F
       jg        near ptr M03_L57
       test      r9d,r9d
       je        near ptr M03_L33
       shl       eax,6
       add       eax,ebx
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
       movzx     ebx,byte ptr [rcx+1]
       movzx     esi,byte ptr [rcx+2]
       lea       edi,[rbx-80]
       movzx     edi,dil
       cmp       edi,3F
       jg        near ptr M03_L57
       lea       edi,[rsi-80]
       movzx     edi,dil
       cmp       edi,3F
       jg        near ptr M03_L57
       shl       eax,0C
       shl       ebx,6
       add       eax,ebx
       cmp       eax,20800
       jb        near ptr M03_L57
       add       eax,0FFFD2800
       cmp       eax,800
       jb        near ptr M03_L57
       test      r9d,r9d
       je        near ptr M03_L33
       add       esi,eax
       add       esi,0D780
       mov       [r8],si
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
       lea       r9d,[rdx-80]
       movzx     r9d,r9b
       cmp       r9d,3F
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
       movzx     r9d,byte ptr [rcx+1]
       lea       ebx,[r9-80]
       movzx     ebx,bl
       cmp       ebx,3F
       jg        near ptr M03_L57
       shl       eax,6
       lea       eax,[rax+r9-0C10]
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
       mov       [r10],rcx
       mov       [r11],r8
       vzeroupper
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 2455
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.NullTerminatedScanAndDecodeBenchmarks.Utf16CString_ToString()
;     public string Utf16CString_ToString() => _utf16Cstr.ToString();
;                                              ^^^^^^^^^^^^^^^^^^^^^
       push      rbx
       sub       rsp,30
       xor       eax,eax
       mov       [rsp+20],rax
       add       rcx,30
       mov       rbx,[rcx]
       test      rbx,rbx
       je        short M00_L01
       cmp       word ptr [rbx],0
       je        short M00_L01
       mov       rcx,rbx
       call      qword ptr [7FFF58686658]; System.SpanHelpers.IndexOfNullCharacter(Char*)
       test      eax,eax
       jl        short M00_L02
       test      eax,eax
       je        short M00_L03
       mov       [rsp+20],rbx
       mov       [rsp+28],eax
       lea       rcx,[rsp+20]
       call      System.String.Ctor(System.ReadOnlySpan`1<Char>)
M00_L00:
       nop
       add       rsp,30
       pop       rbx
       ret
M00_L01:
       mov       rax,1BB241B0008
       jmp       short M00_L00
M00_L02:
       call      qword ptr [7FFF58857D50]
       int       3
M00_L03:
       mov       rax,1BB241B0008
       jmp       short M00_L00
; Total bytes of code 104
```
```assembly
; System.SpanHelpers.IndexOfNullCharacter(Char*)
       push      rbx
       sub       rsp,20
       xor       ebx,ebx
       mov       eax,7FFFFFFF
       test      cl,1
       jne       near ptr M01_L07
       mov       eax,ecx
       neg       eax
       mov       edx,eax
       shr       edx,1F
       add       eax,edx
       sar       eax,1
       and       rax,7
       cmp       rax,4
       jge       near ptr M01_L06
M01_L00:
       test      rax,rax
       jg        near ptr M01_L08
       cmp       rbx,7FFFFFFF
       jge       near ptr M01_L18
       lea       rax,[rcx+rbx*2]
       test      al,1F
       jne       near ptr M01_L09
M01_L01:
       lea       rax,[rcx+rbx*2]
       test      al,3F
       jne       near ptr M01_L10
M01_L02:
       mov       rax,rbx
       neg       rax
       add       rax,7FFFFFFF
       and       rax,0FFFFFFFFFFFFFFE0
       jle       near ptr M01_L11
       vmovups   zmm0,[rcx+rbx*2]
       vptestnmw k1,zmm0,zmm0
       kortestd  k1,k1
       jne       short M01_L04
M01_L03:
       add       rbx,20
       add       rax,0FFFFFFFFFFFFFFE0
       test      rax,rax
       jle       near ptr M01_L11
       vmovups   zmm0,[rcx+rbx*2]
       vptestnmw k1,zmm0,zmm0
       kortestd  k1,k1
       je        short M01_L03
M01_L04:
       vptestnmw k1,zmm0,zmm0
       kmovd     ecx,k1
       xor       eax,eax
       tzcnt     rax,rcx
       mov       eax,eax
       add       eax,ebx
M01_L05:
       vzeroupper
       add       rsp,20
       pop       rbx
       ret
M01_L06:
       cmp       word ptr [rcx+rbx*2],0
       je        near ptr M01_L22
       cmp       word ptr [rcx+rbx*2+2],0
       je        near ptr M01_L21
       cmp       word ptr [rcx+rbx*2+4],0
       je        near ptr M01_L20
       cmp       word ptr [rcx+rbx*2+6],0
       je        near ptr M01_L19
       add       rbx,4
       add       rax,0FFFFFFFFFFFFFFFC
M01_L07:
       cmp       rax,4
       jge       short M01_L06
       jmp       near ptr M01_L00
M01_L08:
       cmp       word ptr [rcx+rbx*2],0
       je        near ptr M01_L22
       inc       rbx
       dec       rax
       jmp       near ptr M01_L00
M01_L09:
       vxorps    xmm0,xmm0,xmm0
       vpcmpeqw  xmm0,xmm0,[rcx+rbx*2]
       vpmovmskb eax,xmm0
       test      eax,eax
       jne       near ptr M01_L14
       add       rbx,8
       jmp       near ptr M01_L01
M01_L10:
       vxorps    ymm0,ymm0,ymm0
       vpcmpeqw  ymm0,ymm0,[rcx+rbx*2]
       vpmovmskb eax,ymm0
       test      eax,eax
       jne       near ptr M01_L15
       add       rbx,10
       jmp       near ptr M01_L02
M01_L11:
       mov       rax,rbx
       neg       rax
       add       rax,7FFFFFFF
       and       rax,0FFFFFFFFFFFFFFF0
       jle       short M01_L12
       vxorps    ymm0,ymm0,ymm0
       vpcmpeqw  ymm0,ymm0,[rcx+rbx*2]
       vpmovmskb eax,ymm0
       test      eax,eax
       jne       short M01_L16
       add       rbx,10
M01_L12:
       mov       rax,rbx
       neg       rax
       add       rax,7FFFFFFF
       and       rax,0FFFFFFFFFFFFFFF8
       jle       short M01_L13
       vxorps    xmm0,xmm0,xmm0
       vpcmpeqw  xmm0,xmm0,[rcx+rbx*2]
       vpmovmskb eax,xmm0
       test      eax,eax
       jne       short M01_L17
       add       rbx,8
M01_L13:
       cmp       rbx,7FFFFFFF
       jge       short M01_L18
       mov       rax,rbx
       neg       rax
       add       rax,7FFFFFFF
       jmp       near ptr M01_L07
M01_L14:
       tzcnt     eax,eax
       shr       eax,1
       add       eax,ebx
       jmp       near ptr M01_L05
M01_L15:
       tzcnt     eax,eax
       shr       eax,1
       add       eax,ebx
       jmp       near ptr M01_L05
M01_L16:
       xor       ecx,ecx
       tzcnt     ecx,eax
       shr       ecx,1
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M01_L05
M01_L17:
       xor       ecx,ecx
       tzcnt     ecx,eax
       shr       ecx,1
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M01_L05
M01_L18:
       call      qword ptr [7FFF58A86238]
       int       3
M01_L19:
       lea       eax,[rbx+3]
       jmp       near ptr M01_L05
M01_L20:
       lea       eax,[rbx+2]
       jmp       near ptr M01_L05
M01_L21:
       lea       eax,[rbx+1]
       jmp       near ptr M01_L05
M01_L22:
       mov       eax,ebx
       jmp       near ptr M01_L05
; Total bytes of code 553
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
       call      qword ptr [7FFF58685818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rdi
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M02_L00:
       mov       rax,1BB241B0008
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 88
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M03_L11
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M03_L11
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       jbe       short M03_L02
       cmp       r8,40
       jbe       short M03_L01
       cmp       r8,800
       jbe       near ptr M03_L07
M03_L00:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFF586866E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
M03_L01:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       jbe       near ptr M03_L10
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       jbe       near ptr M03_L10
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       near ptr M03_L10
M03_L02:
       test      r8b,18
       je        short M03_L03
       mov       rdx,[rdx]
       mov       [rcx],rdx
       mov       rcx,[rax-8]
       mov       [r10-8],rcx
       jmp       short M03_L05
M03_L03:
       test      r8b,4
       je        short M03_L04
       mov       edx,[rdx]
       mov       [rcx],edx
       mov       ecx,[rax-4]
       mov       [r10-4],ecx
       jmp       short M03_L05
M03_L04:
       test      r8,r8
       jne       short M03_L06
M03_L05:
       vzeroupper
       ret
M03_L06:
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M03_L05
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       short M03_L05
M03_L07:
       cmp       r8,100
       jb        short M03_L08
       mov       r9,rcx
       and       r9,3F
       neg       r9
       add       r9,40
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rdx,r9
       add       rcx,r9
       sub       r8,r9
M03_L08:
       mov       r9,r8
       shr       r9,6
M03_L09:
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M03_L09
       and       r8,3F
       cmp       r8,10
       ja        near ptr M03_L01
M03_L10:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
       jmp       near ptr M03_L05
M03_L11:
       cmp       rcx,rdx
       jne       near ptr M03_L00
       cmp       [rdx],dl
       jmp       near ptr M03_L05
; Total bytes of code 324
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
       sub       rsp,68
       vzeroupper
       lea       rbp,[rsp+0A0]
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rdi,r8
       lea       rcx,[rbp-80]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       r14,rax
       mov       rcx,rsp
       mov       [rbp-68],rcx
       mov       rcx,rbp
       mov       [rbp-58],rcx
       mov       [rbp-40],rbx
       mov       [rbp-48],rsi
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8,rdi
       mov       rax,7FFF586C3B98
       mov       [rbp-70],rax
       lea       rax,[M04_L00]
       mov       [rbp-60],rax
       lea       rax,[rbp-80]
       mov       [r14+8],rax
       mov       byte ptr [r14+4],0
       mov       rax,7FFFB8329FD0
       call      rax
M04_L00:
       mov       byte ptr [r14+4],1
       cmp       dword ptr [7FFFB85D3A90],0
       je        short M04_L01
       call      qword ptr [7FFFB85C2648]; CORINFO_HELP_STOP_FOR_GC
M04_L01:
       mov       rax,[rbp-78]
       mov       [r14+8],rax
       xor       eax,eax
       mov       [rbp-48],rax
       mov       [rbp-40],rax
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
; Total bytes of code 184
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.NullTerminatedScanAndDecodeBenchmarks.Baseline_Marshal_PtrToStringUni()
;     public string? Baseline_Marshal_PtrToStringUni() => Marshal.PtrToStringUni((IntPtr)_utf16Cstr.Pointer);
;                                                         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       sub       rsp,28
       mov       rcx,[rcx+30]
       test      rcx,0FFFFFFFFFFFF0000
       je        short M00_L01
       call      System.String.Ctor(Char*)
M00_L00:
       nop
       add       rsp,28
       ret
M00_L01:
       xor       eax,eax
       jmp       short M00_L00
; Total bytes of code 32
```
```assembly
; System.String.Ctor(Char*)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       test      rbx,rbx
       je        short M01_L00
       mov       rcx,rbx
       call      qword ptr [7FFF58696658]; System.SpanHelpers.IndexOfNullCharacter(Char*)
       test      eax,eax
       je        short M01_L00
       movsxd    rdx,eax
       mov       rcx,offset MT_System.String
       call      00007FFFB83150F0
       mov       rsi,rax
       lea       rcx,[rsi+0C]
       mov       r8d,[rsi+8]
       add       r8,r8
       mov       rdx,rbx
       call      qword ptr [7FFF58695818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M01_L00:
       mov       rax,2C1A4320008
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 95
```
```assembly
; System.SpanHelpers.IndexOfNullCharacter(Char*)
       push      rbx
       sub       rsp,20
       xor       ebx,ebx
       mov       eax,7FFFFFFF
       test      cl,1
       jne       near ptr M02_L07
       mov       eax,ecx
       neg       eax
       mov       edx,eax
       shr       edx,1F
       add       eax,edx
       sar       eax,1
       and       rax,7
       cmp       rax,4
       jge       near ptr M02_L06
M02_L00:
       test      rax,rax
       jg        near ptr M02_L08
       cmp       rbx,7FFFFFFF
       jge       near ptr M02_L17
       lea       rax,[rcx+rbx*2]
       test      al,1F
       je        short M02_L01
       vxorps    xmm0,xmm0,xmm0
       vpcmpeqw  xmm0,xmm0,[rcx+rbx*2]
       vpmovmskb eax,xmm0
       test      eax,eax
       jne       near ptr M02_L13
       add       rbx,8
M02_L01:
       lea       rax,[rcx+rbx*2]
       test      al,3F
       jne       near ptr M02_L09
M02_L02:
       mov       rax,rbx
       neg       rax
       add       rax,7FFFFFFF
       and       rax,0FFFFFFFFFFFFFFE0
       jle       near ptr M02_L10
       vmovups   zmm0,[rcx+rbx*2]
       vptestnmw k1,zmm0,zmm0
       kortestd  k1,k1
       jne       short M02_L04
M02_L03:
       add       rbx,20
       add       rax,0FFFFFFFFFFFFFFE0
       test      rax,rax
       jle       near ptr M02_L10
       vmovups   zmm0,[rcx+rbx*2]
       vptestnmw k1,zmm0,zmm0
       kortestd  k1,k1
       je        short M02_L03
M02_L04:
       vptestnmw k1,zmm0,zmm0
       kmovd     ecx,k1
       xor       eax,eax
       tzcnt     rax,rcx
       mov       eax,eax
       add       eax,ebx
M02_L05:
       vzeroupper
       add       rsp,20
       pop       rbx
       ret
M02_L06:
       cmp       word ptr [rcx+rbx*2],0
       je        near ptr M02_L21
       cmp       word ptr [rcx+rbx*2+2],0
       je        near ptr M02_L20
       cmp       word ptr [rcx+rbx*2+4],0
       je        near ptr M02_L19
       cmp       word ptr [rcx+rbx*2+6],0
       je        near ptr M02_L18
       add       rbx,4
       add       rax,0FFFFFFFFFFFFFFFC
M02_L07:
       cmp       rax,4
       jge       short M02_L06
       jmp       near ptr M02_L00
M02_L08:
       cmp       word ptr [rcx+rbx*2],0
       je        near ptr M02_L21
       inc       rbx
       dec       rax
       jmp       near ptr M02_L00
M02_L09:
       vxorps    ymm0,ymm0,ymm0
       vpcmpeqw  ymm0,ymm0,[rcx+rbx*2]
       vpmovmskb eax,ymm0
       test      eax,eax
       jne       near ptr M02_L14
       add       rbx,10
       jmp       near ptr M02_L02
M02_L10:
       mov       rax,rbx
       neg       rax
       add       rax,7FFFFFFF
       and       rax,0FFFFFFFFFFFFFFF0
       jle       short M02_L11
       vxorps    ymm0,ymm0,ymm0
       vpcmpeqw  ymm0,ymm0,[rcx+rbx*2]
       vpmovmskb eax,ymm0
       test      eax,eax
       jne       short M02_L15
       add       rbx,10
M02_L11:
       mov       rax,rbx
       neg       rax
       add       rax,7FFFFFFF
       and       rax,0FFFFFFFFFFFFFFF8
       jle       short M02_L12
       vxorps    xmm0,xmm0,xmm0
       vpcmpeqw  xmm0,xmm0,[rcx+rbx*2]
       vpmovmskb eax,xmm0
       test      eax,eax
       jne       short M02_L16
       add       rbx,8
M02_L12:
       cmp       rbx,7FFFFFFF
       jge       short M02_L17
       mov       rax,rbx
       neg       rax
       add       rax,7FFFFFFF
       jmp       near ptr M02_L07
M02_L13:
       xor       ecx,ecx
       tzcnt     ecx,eax
       shr       ecx,1
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M02_L05
M02_L14:
       tzcnt     eax,eax
       shr       eax,1
       add       eax,ebx
       jmp       near ptr M02_L05
M02_L15:
       xor       ecx,ecx
       tzcnt     ecx,eax
       shr       ecx,1
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M02_L05
M02_L16:
       xor       ecx,ecx
       tzcnt     ecx,eax
       shr       ecx,1
       mov       eax,ecx
       add       eax,ebx
       jmp       near ptr M02_L05
M02_L17:
       call      qword ptr [7FFF58A96160]
       int       3
M02_L18:
       lea       eax,[rbx+3]
       jmp       near ptr M02_L05
M02_L19:
       lea       eax,[rbx+2]
       jmp       near ptr M02_L05
M02_L20:
       lea       eax,[rbx+1]
       jmp       near ptr M02_L05
M02_L21:
       mov       eax,ebx
       jmp       near ptr M02_L05
; Total bytes of code 548
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M03_L11
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M03_L11
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       jbe       short M03_L02
       cmp       r8,40
       jbe       short M03_L01
       cmp       r8,800
       jbe       near ptr M03_L07
M03_L00:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFF586966E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
M03_L01:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       jbe       near ptr M03_L10
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       jbe       near ptr M03_L10
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       near ptr M03_L10
M03_L02:
       test      r8b,18
       je        short M03_L03
       mov       rdx,[rdx]
       mov       [rcx],rdx
       mov       rcx,[rax-8]
       mov       [r10-8],rcx
       jmp       short M03_L05
M03_L03:
       test      r8b,4
       je        short M03_L04
       mov       edx,[rdx]
       mov       [rcx],edx
       mov       ecx,[rax-4]
       mov       [r10-4],ecx
       jmp       short M03_L05
M03_L04:
       test      r8,r8
       jne       short M03_L06
M03_L05:
       vzeroupper
       ret
M03_L06:
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M03_L05
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       short M03_L05
M03_L07:
       cmp       r8,100
       jb        short M03_L08
       mov       r9,rcx
       and       r9,3F
       neg       r9
       add       r9,40
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rdx,r9
       add       rcx,r9
       sub       r8,r9
M03_L08:
       mov       r9,r8
       shr       r9,6
M03_L09:
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M03_L09
       and       r8,3F
       cmp       r8,10
       ja        near ptr M03_L01
M03_L10:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
       jmp       near ptr M03_L05
M03_L11:
       cmp       rcx,rdx
       jne       near ptr M03_L00
       cmp       [rdx],dl
       jmp       near ptr M03_L05
; Total bytes of code 324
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
       sub       rsp,68
       vzeroupper
       lea       rbp,[rsp+0A0]
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rdi,r8
       lea       rcx,[rbp-80]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       r14,rax
       mov       rcx,rsp
       mov       [rbp-68],rcx
       mov       rcx,rbp
       mov       [rbp-58],rcx
       mov       [rbp-40],rbx
       mov       [rbp-48],rsi
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8,rdi
       mov       rax,7FFF586D3B98
       mov       [rbp-70],rax
       lea       rax,[M04_L00]
       mov       [rbp-60],rax
       lea       rax,[rbp-80]
       mov       [r14+8],rax
       mov       byte ptr [r14+4],0
       mov       rax,7FFFB8329FD0
       call      rax
M04_L00:
       mov       byte ptr [r14+4],1
       cmp       dword ptr [7FFFB85D3A90],0
       je        short M04_L01
       call      qword ptr [7FFFB85C2648]; CORINFO_HELP_STOP_FOR_GC
M04_L01:
       mov       rax,[rbp-78]
       mov       [r14+8],rax
       xor       eax,eax
       mov       [rbp-48],rax
       mov       [rbp-40],rax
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
; Total bytes of code 184
```

