## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.StringViewExtensionsBenchmarks.Utf8_Trim_AsciiWhitespace()
;         => ReadOnlyUtf8StringView.FromUtf8Span(_utf8AsciiTrimInput).Trim().Length;
;            ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,190
       vxorps    xmm4,xmm4,xmm4
       vmovdqu32 [rsp+70],zmm4
       vmovdqu32 [rsp+0B0],zmm4
       vmovdqu32 [rsp+0F0],zmm4
       vmovdqu32 [rsp+130],zmm4
       vmovdqu   ymmword ptr [rsp+170],ymm4
       mov       rcx,[rcx+8]
       test      rcx,rcx
       je        near ptr M00_L09
       lea       rbx,[rcx+10]
       mov       esi,[rcx+8]
M00_L00:
       mov       rcx,1711D801338
       mov       rdi,[rcx]
       mov       rcx,rdi
       mov       rdx,rbx
       mov       r8d,esi
       add       rcx,8
       mov       rax,rdx
       cmp       r8d,8
       jl        near ptr M00_L10
       cmp       r8d,10
       jle       near ptr M00_L17
       vmovups   ymm0,[rcx]
       cmp       r8d,20
       jle       near ptr M00_L14
       add       r8d,0FFFFFFE0
       movsxd    rcx,r8d
       add       rdx,rcx
M00_L01:
       vmovups   ymm1,[rax]
       vpshufb   ymm2,ymm0,ymm1
       vpcmpnequb k1,ymm2,ymm1
       vpmovm2b  ymm1,k1
       vptest    ymm1,ymm1
       je        near ptr M00_L13
       mov       rbp,rax
       sub       rbp,rbx
       vpmovmskb eax,ymm1
       xor       r14d,r14d
       tzcnt     r14d,eax
       add       ebp,r14d
M00_L02:
       test      ebp,ebp
       jl        near ptr M00_L23
       cmp       ebp,esi
       jae       near ptr M00_L42
       mov       ecx,ebp
       cmp       byte ptr [rbx+rcx],80
       jae       near ptr M00_L22
M00_L03:
       mov       edx,ebp
M00_L04:
       test      edx,edx
       jl        near ptr M00_L24
       cmp       edx,esi
       ja        near ptr M00_L25
       mov       r8d,edx
       add       r8,rbx
       sub       esi,edx
       mov       [rsp+170],r8
       mov       [rsp+178],esi
       vmovdqu32 xmm0,[rsp+170]
       vmovdqu32 [rsp+150],xmm0
       mov       rbx,[rsp+150]
       mov       esi,[rsp+158]
       mov       rbp,rbx
       add       rdi,8
       cmp       esi,8
       jl        near ptr M00_L26
       mov       r14d,esi
       add       r14,rbp
       cmp       esi,10
       jle       near ptr M00_L32
       vmovups   ymm0,[rdi]
       vmovups   [rsp+0E0],ymm0
       cmp       esi,20
       jle       near ptr M00_L30
       lea       rdi,[rbp+20]
M00_L05:
       add       r14,0FFFFFFFFFFFFFFE0
       vmovups   ymm0,[r14]
       vmovups   [rsp+40],ymm0
       vmovups   ymm0,[rsp+0E0]
       vmovups   [rsp+20],ymm0
       lea       rdx,[rsp+40]
       lea       r8,[rsp+20]
       lea       rcx,[rsp+80]
       call      qword ptr [7FFF58E14CA8]; System.Buffers.IndexOfAnyAsciiSearcher.IndexOfAnyLookupCore[[System.Buffers.SearchValues+TrueConst, System.Private.CoreLib]](System.Runtime.Intrinsics.Vector256`1<Byte>, System.Runtime.Intrinsics.Vector256`1<Byte>)
       vxorps    ymm0,ymm0,ymm0
       vpcmpeqb  ymm0,ymm0,[rsp+80]
       vptest    ymm0,ymm0
       je        near ptr M00_L29
       vpmovmskb edx,ymm0
       lzcnt     edx,edx
       neg       edx
       mov       rcx,r14
       sub       rcx,rbp
       lea       r9d,[rdx+rcx+1F]
M00_L06:
       test      r9d,r9d
       jl        near ptr M00_L41
       cmp       r9d,[rsp+158]
       jae       near ptr M00_L42
       mov       rcx,[rsp+150]
       mov       edx,r9d
       cmp       byte ptr [rcx+rdx],80
       jae       near ptr M00_L35
       inc       r9d
M00_L07:
       lea       rcx,[rsp+170]
       lea       rdx,[rsp+180]
       xor       r8d,r8d
       call      qword ptr [7FFF58E14198]; System.ReadOnlySpan`1[[System.Byte, System.Private.CoreLib]].Slice(Int32, Int32)
M00_L08:
       mov       eax,[rsp+188]
       vzeroupper
       add       rsp,190
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M00_L09:
       xor       ebx,ebx
       xor       esi,esi
       jmp       near ptr M00_L00
M00_L10:
       mov       r8d,esi
       add       r8,rdx
       cmp       rax,r8
       je        near ptr M00_L16
M00_L11:
       movzx     edx,byte ptr [rax]
       cmp       [rcx],cl
       mov       r10d,edx
       sar       r10d,5
       mov       r10d,[rcx+r10*4+20]
       bt        r10d,edx
       jae       short M00_L12
       inc       rax
       cmp       rax,r8
       jne       short M00_L11
       jmp       short M00_L16
M00_L12:
       mov       rbp,rax
       sub       rbp,rbx
       jmp       near ptr M00_L02
M00_L13:
       add       rax,20
       cmp       rax,rdx
       jb        near ptr M00_L01
M00_L14:
       lea       ecx,[rsi-10]
       movsxd    rbp,ecx
       add       rbp,rbx
       cmp       rax,rbp
       cmova     rax,rbp
       vmovdqu   xmm1,xmmword ptr [rax]
       vinserti128 ymm1,ymm1,xmmword ptr [rbp],1
       vpshufb   ymm0,ymm0,ymm1
       vpcmpnequb k1,ymm0,ymm1
       vpmovm2b  ymm0,k1
       vptest    ymm0,ymm0
       je        short M00_L16
       vpmovmskb ecx,ymm0
       tzcnt     ecx,ecx
       cmp       ecx,10
       jl        short M00_L15
       mov       rax,rbp
       add       ecx,0FFFFFFF0
M00_L15:
       sub       rax,rbx
       lea       ebp,[rax+rcx]
       jmp       near ptr M00_L02
M00_L16:
       mov       ebp,0FFFFFFFF
       jmp       near ptr M00_L02
M00_L17:
       vmovups   xmm0,[rcx]
       lea       ecx,[rsi-8]
       movsxd    rbp,ecx
       add       rbp,rbx
       cmp       rbx,rbp
       mov       rcx,rbx
       cmova     rcx,rbp
       vmovq     xmm1,qword ptr [rcx]
       vpinsrq   xmm1,xmm1,qword ptr [rbp],1
       vpshufb   xmm0,xmm0,xmm1
       vpcmpnequb k1,xmm0,xmm1
       vpmovm2b  xmm0,k1
       vptest    xmm0,xmm0
       je        short M00_L16
       vpmovmskb edx,xmm0
       tzcnt     edx,edx
       cmp       edx,8
       jl        short M00_L18
       mov       rcx,rbp
       add       edx,0FFFFFFF8
M00_L18:
       sub       rcx,rbx
       lea       ebp,[rcx+rdx]
       jmp       near ptr M00_L02
M00_L19:
       cmp       ebp,esi
       jae       near ptr M00_L42
       mov       ecx,ebp
       movzx     ecx,byte ptr [rbx+rcx]
       cmp       ecx,80
       jge       short M00_L21
       cmp       ecx,20
       je        short M00_L20
       add       ecx,0FFFFFFF7
       cmp       ecx,4
       ja        near ptr M00_L03
M00_L20:
       inc       ebp
       jmp       short M00_L22
M00_L21:
       cmp       ebp,esi
       ja        short M00_L25
       mov       ecx,ebp
       add       rcx,rbx
       mov       edx,esi
       sub       edx,ebp
       mov       [rsp+70],rcx
       mov       [rsp+78],edx
       lea       rcx,[rsp+70]
       lea       rdx,[rsp+168]
       lea       r8,[rsp+160]
       call      qword ptr [7FFF58E14210]
       test      eax,eax
       jne       near ptr M00_L03
       mov       ecx,[rsp+168]
       call      qword ptr [7FFF58E14228]
       test      eax,eax
       je        near ptr M00_L03
       add       ebp,[rsp+160]
M00_L22:
       cmp       ebp,esi
       jl        near ptr M00_L19
M00_L23:
       mov       edx,0FFFFFFFF
       jmp       near ptr M00_L04
M00_L24:
       vxorps    xmm0,xmm0,xmm0
       vmovdqu32 [rsp+180],xmm0
       jmp       near ptr M00_L08
M00_L25:
       call      qword ptr [7FFF58BF7D50]
       int       3
M00_L26:
       dec       esi
       js        near ptr M00_L31
M00_L27:
       mov       r9d,esi
       movzx     ecx,byte ptr [r9+rbp]
       cmp       [rdi],dil
       mov       edx,ecx
       sar       edx,5
       mov       edx,[rdi+rdx*4+20]
       bt        edx,ecx
       jae       short M00_L28
       dec       esi
       jns       short M00_L27
       jmp       near ptr M00_L31
M00_L28:
       mov       r9d,esi
       jmp       near ptr M00_L06
M00_L29:
       cmp       r14,rdi
       ja        near ptr M00_L05
M00_L30:
       lea       rdx,[rbp+10]
       lea       rbx,[r14-10]
       cmp       r14,rdx
       cmovbe    rbx,rbp
       vmovdqu   xmm0,xmmword ptr [rbp]
       vinserti128 ymm0,ymm0,xmmword ptr [rbx],1
       vmovups   [rsp+40],ymm0
       lea       rdx,[rsp+40]
       lea       rcx,[rsp+0C0]
       lea       r8,[rsp+0E0]
       call      qword ptr [7FFF58E14CA8]; System.Buffers.IndexOfAnyAsciiSearcher.IndexOfAnyLookupCore[[System.Buffers.SearchValues+TrueConst, System.Private.CoreLib]](System.Runtime.Intrinsics.Vector256`1<Byte>, System.Runtime.Intrinsics.Vector256`1<Byte>)
       vxorps    ymm0,ymm0,ymm0
       vpcmpeqb  ymm0,ymm0,[rsp+0C0]
       vmovups   [rsp+0A0],ymm0
       vmovups   ymm0,[rsp+0A0]
       vptest    ymm0,ymmword ptr [rsp+0A0]
       je        short M00_L31
       lea       r8,[rsp+0A0]
       mov       rcx,rbp
       mov       rdx,rbx
       call      qword ptr [7FFF58E14F90]
       mov       r9d,eax
       jmp       near ptr M00_L06
M00_L31:
       mov       r9d,0FFFFFFFF
       jmp       near ptr M00_L06
M00_L32:
       vmovups   xmm0,[rdi]
       vmovaps   [rsp+120],xmm0
       lea       rdx,[rbx+8]
       lea       rsi,[r14-8]
       cmp       r14,rdx
       cmovbe    rsi,rbx
       vmovq     xmm0,qword ptr [rbx]
       vpinsrq   xmm0,xmm0,qword ptr [rsi],1
       vmovaps   [rsp+60],xmm0
       lea       rdx,[rsp+60]
       lea       rcx,[rsp+110]
       lea       r8,[rsp+120]
       call      qword ptr [7FFF58E14C18]
       vxorps    xmm0,xmm0,xmm0
       vpcmpeqb  xmm0,xmm0,[rsp+110]
       vptest    xmm0,xmm0
       je        short M00_L31
       vpmovmskb ecx,xmm0
       movzx     ecx,cx
       lzcnt     ecx,ecx
       mov       r9d,ecx
       neg       r9d
       add       r9d,1F
       cmp       r9d,8
       jge       short M00_L33
       jmp       short M00_L34
M00_L33:
       sub       rsi,rbx
       lea       r9d,[rsi+r9-8]
M00_L34:
       jmp       near ptr M00_L06
M00_L35:
       lea       ebx,[r9+1]
       test      ebx,ebx
       jle       near ptr M00_L41
M00_L36:
       lea       ecx,[rbx-1]
       cmp       ecx,[rsp+158]
       jae       near ptr M00_L42
       mov       rcx,[rsp+150]
       lea       edx,[rbx-1]
       movzx     ecx,byte ptr [rcx+rdx]
       cmp       ecx,80
       jge       short M00_L38
       cmp       ecx,20
       je        short M00_L37
       add       ecx,0FFFFFFF7
       cmp       ecx,4
       ja        short M00_L40
M00_L37:
       dec       ebx
       jmp       short M00_L39
M00_L38:
       lea       rcx,[rsp+150]
       lea       rdx,[rsp+130]
       mov       r9d,ebx
       xor       r8d,r8d
       call      qword ptr [7FFF58E14198]; System.ReadOnlySpan`1[[System.Byte, System.Private.CoreLib]].Slice(Int32, Int32)
       lea       rcx,[rsp+130]
       lea       rdx,[rsp+148]
       lea       r8,[rsp+140]
       call      qword ptr [7FFF58E14EB8]
       test      eax,eax
       jne       short M00_L40
       mov       ecx,[rsp+148]
       call      qword ptr [7FFF58E14228]
       test      eax,eax
       je        short M00_L40
       sub       ebx,[rsp+140]
M00_L39:
       test      ebx,ebx
       jg        near ptr M00_L36
       jmp       short M00_L41
M00_L40:
       mov       r9d,ebx
       jmp       near ptr M00_L07
M00_L41:
       xor       r9d,r9d
       jmp       near ptr M00_L07
M00_L42:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1515
```
```assembly
; System.Buffers.IndexOfAnyAsciiSearcher.IndexOfAnyLookupCore[[System.Buffers.SearchValues+TrueConst, System.Private.CoreLib]](System.Runtime.Intrinsics.Vector256`1<Byte>, System.Runtime.Intrinsics.Vector256`1<Byte>)
       vmovups   ymm0,[rdx]
       vmovups   ymm1,[r8]
       vpshufb   ymm1,ymm1,ymm0
       vpcmpeqb  ymm0,ymm1,ymm0
       vmovups   [rcx],ymm0
       mov       rax,rcx
       vzeroupper
       ret
; Total bytes of code 29
```
```assembly
; System.ReadOnlySpan`1[[System.Byte, System.Private.CoreLib]].Slice(Int32, Int32)
       sub       rsp,28
       mov       eax,r8d
       mov       r8d,r9d
       add       r8,rax
       mov       r10d,[rcx+8]
       cmp       r8,r10
       ja        short M02_L00
       add       rax,[rcx]
       mov       [rdx],rax
       mov       [rdx+8],r9d
       mov       rax,rdx
       add       rsp,28
       ret
M02_L00:
       call      qword ptr [7FFF58BF7D50]
       int       3
; Total bytes of code 47
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.StringViewExtensionsBenchmarks.Utf8_Trim_UnicodeWhitespace()
;         => ReadOnlyUtf8StringView.FromUtf8Span(_utf8UnicodeTrimInput).Trim().Length;
;            ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rbx
       sub       rsp,40
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   xmmword ptr [rsp+28],xmm4
       xor       eax,eax
       mov       [rsp+38],rax
       mov       rcx,[rcx+10]
       test      rcx,rcx
       je        near ptr M00_L13
       lea       rdx,[rcx+10]
       mov       ebx,[rcx+8]
M00_L00:
       mov       rcx,rdx
       mov       eax,ebx
       mov       r8,139ED401338
       mov       r8,[r8]
       mov       r10,rcx
       mov       r9d,eax
       add       r8,8
       cmp       r9d,8
       jl        near ptr M00_L14
       cmp       r9d,10
       jle       near ptr M00_L21
       vmovups   ymm0,[r8]
       cmp       ebx,20
       jle       near ptr M00_L18
       lea       r8d,[rbx-20]
       movsxd    rax,r8d
       add       rax,rdx
M00_L01:
       vmovups   ymm1,[r10]
       vpshufb   ymm2,ymm0,ymm1
       vpcmpnequb k1,ymm2,ymm1
       vpmovm2b  ymm1,k1
       vptest    ymm1,ymm1
       je        near ptr M00_L17
       mov       rax,r10
       sub       rax,rdx
       vpmovmskb r10d,ymm1
       xor       r8d,r8d
       tzcnt     r8d,r10d
       add       eax,r8d
M00_L02:
       test      eax,eax
       jl        near ptr M00_L30
       cmp       eax,ebx
       jae       near ptr M00_L33
       mov       ecx,eax
       cmp       byte ptr [rdx+rcx],80
       jb        near ptr M00_L10
M00_L03:
       cmp       eax,ebx
       jge       near ptr M00_L30
       cmp       eax,ebx
       jae       near ptr M00_L33
       mov       ecx,eax
       movzx     ecx,byte ptr [rdx+rcx]
       cmp       ecx,80
       jl        near ptr M00_L08
       cmp       eax,ebx
       ja        near ptr M00_L32
       mov       ecx,eax
       add       rcx,rdx
       mov       r8d,ebx
       sub       r8d,eax
       xor       r10d,r10d
       test      r8d,r8d
       je        near ptr M00_L26
       movzx     r9d,byte ptr [rcx]
       cmp       r9d,7F
       jbe       near ptr M00_L24
       mov       r10d,1
       add       r9d,0FFFFFF3E
       cmp       r9d,32
       ja        near ptr M00_L27
       shl       r9d,6
       cmp       r8d,1
       jle       near ptr M00_L26
       cmp       r8d,1
       jbe       near ptr M00_L33
       movzx     r11d,byte ptr [rcx+1]
       movsx     r11,r11b
       cmp       r11d,0FFFFFFC0
       jge       near ptr M00_L27
       lea       r9d,[r9+r11+100]
       cmp       r9d,800
       jb        near ptr M00_L04
       lea       r11d,[r9-820]
       cmp       r11d,4EF
       ja        near ptr M00_L27
       lea       r11d,[r9-0B60]
       cmp       r11d,1F
       jbe       near ptr M00_L27
       lea       r11d,[r9-0C00]
       cmp       r11d,0F
       jbe       near ptr M00_L27
       mov       r10d,2
       cmp       r8d,2
       jle       near ptr M00_L26
       cmp       r8d,2
       jbe       near ptr M00_L33
       movzx     r11d,byte ptr [rcx+2]
       movsx     r11,r11b
       cmp       r11d,0FFFFFFC0
       jge       near ptr M00_L27
       shl       r9d,6
       lea       r9d,[r9+r11-1FF80]
       cmp       r9d,0FFFF
       ja        near ptr M00_L25
M00_L04:
       inc       r10d
M00_L05:
       mov       ecx,r9d
M00_L06:
       cmp       ecx,7F
       jbe       near ptr M00_L29
       cmp       ecx,0FFFF
       ja        near ptr M00_L10
       movzx     ecx,cx
       mov       r8d,ecx
       shr       r8d,9
       mov       r9,7FFFB58C7308
       movzx     r8d,byte ptr [r9+r8]
       shl       r8d,6
       mov       r9d,ecx
       shr       r9d,3
       and       r9d,3E
       add       r8d,r9d
       mov       r9,7FFFB58C4E10
       movzx     r8d,word ptr [r9+r8]
       shl       r8d,4
       and       ecx,0F
       add       ecx,r8d
       mov       r8,7FFFB58CD0E8
       movzx     ecx,byte ptr [r8+rcx]
       mov       r8,7FFFB58D5BC0
       cmp       byte ptr [r8+rcx],0
       jge       short M00_L10
M00_L07:
       add       eax,r10d
       jmp       near ptr M00_L03
M00_L08:
       cmp       ecx,20
       jne       near ptr M00_L23
M00_L09:
       inc       eax
       jmp       near ptr M00_L03
M00_L10:
       mov       ecx,eax
M00_L11:
       test      ecx,ecx
       jl        near ptr M00_L31
       cmp       ecx,ebx
       ja        near ptr M00_L32
       mov       eax,ecx
       add       rdx,rax
       sub       ebx,ecx
       mov       [rsp+28],rdx
       mov       [rsp+30],ebx
       lea       rcx,[rsp+28]
       lea       rdx,[rsp+38]
       call      qword ptr [7FFF58E34180]; SharpFFI.Primitives.Utf8.Utf8StringViewExtensions.FindLastNonWhiteSpace(System.ReadOnlySpan`1<Byte>, Int32 ByRef)
       mov       eax,[rsp+38]
       cmp       eax,ebx
       ja        near ptr M00_L32
M00_L12:
       vzeroupper
       add       rsp,40
       pop       rbx
       ret
M00_L13:
       xor       edx,edx
       xor       ebx,ebx
       jmp       near ptr M00_L00
M00_L14:
       mov       eax,ebx
       add       rax,rdx
       cmp       r10,rax
       je        near ptr M00_L20
M00_L15:
       movzx     ecx,byte ptr [r10]
       cmp       [r8],r8b
       mov       r9d,ecx
       sar       r9d,5
       mov       r9d,[r8+r9*4+20]
       bt        r9d,ecx
       jae       short M00_L16
       inc       r10
       cmp       r10,rax
       jne       short M00_L15
       jmp       short M00_L20
M00_L16:
       mov       rax,r10
       sub       rax,rdx
       jmp       near ptr M00_L02
M00_L17:
       add       r10,20
       cmp       r10,rax
       jb        near ptr M00_L01
M00_L18:
       lea       eax,[rbx-10]
       cdqe
       add       rax,rdx
       cmp       r10,rax
       mov       rcx,r10
       cmova     rcx,rax
       vmovdqu   xmm1,xmmword ptr [rcx]
       vinserti128 ymm1,ymm1,xmmword ptr [rax],1
       vpshufb   ymm0,ymm0,ymm1
       vpcmpnequb k1,ymm0,ymm1
       vpmovm2b  ymm0,k1
       vptest    ymm0,ymm0
       je        short M00_L20
       vpmovmskb r10d,ymm0
       xor       r8d,r8d
       tzcnt     r8d,r10d
       cmp       r8d,10
       jl        short M00_L19
       mov       rcx,rax
       add       r8d,0FFFFFFF0
M00_L19:
       sub       rcx,rdx
       lea       eax,[rcx+r8]
       jmp       near ptr M00_L02
M00_L20:
       mov       eax,0FFFFFFFF
       jmp       near ptr M00_L02
M00_L21:
       vmovups   xmm0,[r8]
       add       eax,0FFFFFFF8
       cdqe
       add       rax,rcx
       cmp       rcx,rax
       mov       r8,rcx
       cmova     r8,rax
       vmovq     xmm1,qword ptr [r8]
       vpinsrq   xmm1,xmm1,qword ptr [rax],1
       vpshufb   xmm0,xmm0,xmm1
       vpcmpnequb k1,xmm0,xmm1
       vpmovm2b  xmm0,k1
       vptest    xmm0,xmm0
       je        short M00_L20
       vpmovmskb ecx,xmm0
       tzcnt     ecx,ecx
       cmp       ecx,8
       jl        short M00_L22
       mov       r8,rax
       add       ecx,0FFFFFFF8
M00_L22:
       sub       r8,rdx
       lea       eax,[r8+rcx]
       jmp       near ptr M00_L02
M00_L23:
       add       ecx,0FFFFFFF7
       cmp       ecx,4
       ja        near ptr M00_L10
       jmp       near ptr M00_L09
M00_L24:
       mov       r10d,1
       jmp       near ptr M00_L05
M00_L25:
       mov       r10d,3
       cmp       r8d,3
       jle       short M00_L26
       cmp       r8d,3
       jbe       near ptr M00_L33
       movzx     r11d,byte ptr [rcx+3]
       movsx     r11,r11b
       cmp       r11d,0FFFFFFC0
       jge       short M00_L27
       shl       r9d,6
       lea       r9d,[r9+r11-3FFF80]
       jmp       near ptr M00_L04
M00_L26:
       mov       ecx,0FFFD
       mov       r8d,2
       jmp       short M00_L28
M00_L27:
       mov       ecx,0FFFD
       mov       r8d,3
M00_L28:
       test      r8d,r8d
       jne       near ptr M00_L10
       jmp       near ptr M00_L06
M00_L29:
       cmp       ecx,80
       jae       short M00_L33
       mov       ecx,ecx
       mov       r8,7FFFB58C7188
       test      byte ptr [r8+rcx],80
       setne     cl
       movzx     ecx,cl
       test      ecx,ecx
       je        near ptr M00_L10
       jmp       near ptr M00_L07
M00_L30:
       mov       ecx,0FFFFFFFF
       jmp       near ptr M00_L11
M00_L31:
       xor       eax,eax
       jmp       near ptr M00_L12
M00_L32:
       call      qword ptr [7FFF58C17D50]
       int       3
M00_L33:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1175
```
```assembly
; SharpFFI.Primitives.Utf8.Utf8StringViewExtensions.FindLastNonWhiteSpace(System.ReadOnlySpan`1<Byte>, Int32 ByRef)
;         var idx = span.LastIndexOfAnyExcept(AsciiWhiteSpace);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         if (idx < 0)
;         ^^^^^^^^^^^^
;             trimEndLength = 0;
;             ^^^^^^^^^^^^^^^^^^
;         if (span[idx] < 0x80)
;         ^^^^^^^^^^^^^^^^^^^^^
;             trimEndLength = idx + 1;
;             ^^^^^^^^^^^^^^^^^^^^^^^^
;             return idx;
;             ^^^^^^^^^^^
;         var end = idx + 1;
;         ^^^^^^^^^^^^^^^^^^
;             var b = span[end - 1];
;             ^^^^^^^^^^^^^^^^^^^^^^
;             if (b < 0x80)
;             ^^^^^^^^^^^^^
;                 if (b != (byte)' ' && (uint)(b - (byte)'\t') > ((byte)'\r' - (byte)'\t'))
;                 ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;                     trimEndLength = end;
;                     ^^^^^^^^^^^^^^^^^^^^
;                     return end - 1;
;                     ^^^^^^^^^^^^^^^
;                 end--;
;                 ^^^^^^
;                 var status = Rune.DecodeLastFromUtf8(span[..end], out var rune, out var consumed);
;                 ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;                 if (status != OperationStatus.Done || !Rune.IsWhiteSpace(rune))
;                 ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;                     trimEndLength = end;
;                     ^^^^^^^^^^^^^^^^^^^^
;                     return end - consumed;
;                     ^^^^^^^^^^^^^^^^^^^^^^
;                 end -= consumed;
;                 ^^^^^^^^^^^^^^^^
;         while (end > 0)
;         ^^^^^^^^^^^^^^^
;         trimEndLength = 0;
;         ^^^^^^^^^^^^^^^^^^
       push      r15
       push      r14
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
       mov       rbx,rdx
       mov       rsi,[rcx]
       mov       edi,[rcx+8]
       mov       rcx,139ED401338
       mov       rcx,[rcx]
       mov       rdx,rsi
       add       rcx,8
       cmp       edi,8
       jl        near ptr M01_L16
       mov       r8d,edi
       add       r8,rdx
       cmp       edi,10
       jle       near ptr M01_L24
       vmovups   ymm0,[rcx]
       cmp       edi,20
       jle       near ptr M01_L20
       add       rdx,20
M01_L00:
       add       r8,0FFFFFFFFFFFFFFE0
       vmovups   ymm1,[r8]
       vpshufb   ymm2,ymm0,ymm1
       vpcmpnequb k1,ymm2,ymm1
       vpmovm2b  ymm1,k1
       vptest    ymm1,ymm1
       je        near ptr M01_L19
       vpmovmskb ecx,ymm1
       lzcnt     ecx,ecx
       neg       ecx
       sub       r8,rsi
       lea       ebp,[rcx+r8+1F]
M01_L01:
       test      ebp,ebp
       jl        near ptr M01_L40
       cmp       ebp,edi
       jae       near ptr M01_L41
       mov       ecx,ebp
       cmp       byte ptr [rsi+rcx],80
       jb        near ptr M01_L27
       inc       ebp
       test      ebp,ebp
       jg        near ptr M01_L10
       jmp       near ptr M01_L40
M01_L02:
       cmp       r14d,ebp
       ja        near ptr M01_L39
       mov       ecx,r14d
       add       rcx,rsi
       mov       edx,ebp
       sub       edx,r14d
       xor       r8d,r8d
       test      edx,edx
       je        near ptr M01_L34
       movzx     eax,byte ptr [rcx]
       cmp       eax,7F
       jbe       near ptr M01_L32
       mov       r8d,1
       add       eax,0FFFFFF3E
       cmp       eax,32
       ja        near ptr M01_L35
       shl       eax,6
       cmp       edx,1
       jle       near ptr M01_L34
       cmp       edx,1
       jbe       near ptr M01_L41
       movzx     r10d,byte ptr [rcx+1]
       movsx     r10,r10b
       cmp       r10d,0FFFFFFC0
       jge       near ptr M01_L35
       lea       eax,[rax+r10+100]
       cmp       eax,800
       jb        short M01_L03
       lea       r10d,[rax-820]
       cmp       r10d,4EF
       ja        near ptr M01_L35
       lea       r10d,[rax-0B60]
       cmp       r10d,1F
       jbe       near ptr M01_L35
       lea       r10d,[rax-0C00]
       cmp       r10d,0F
       jbe       near ptr M01_L35
       mov       r8d,2
       cmp       edx,2
       jle       near ptr M01_L34
       cmp       edx,2
       jbe       near ptr M01_L41
       movzx     r10d,byte ptr [rcx+2]
       movsx     r10,r10b
       cmp       r10d,0FFFFFFC0
       jge       near ptr M01_L35
       shl       eax,6
       lea       eax,[rax+r10-1FF80]
       cmp       eax,0FFFF
       ja        near ptr M01_L33
M01_L03:
       inc       r8d
M01_L04:
       mov       ecx,eax
       xor       r15d,r15d
M01_L05:
       cmp       r8d,edx
       jne       near ptr M01_L31
       mov       [rsp+38],edx
       mov       [rsp+40],ecx
M01_L06:
       test      r15d,r15d
       jne       near ptr M01_L14
M01_L07:
       mov       eax,[rsp+40]
       cmp       eax,7F
       jbe       near ptr M01_L37
       cmp       eax,0FFFF
       ja        near ptr M01_L14
       movzx     eax,ax
       mov       ecx,eax
       shr       ecx,9
       mov       rdx,7FFFB58C7308
       movzx     ecx,byte ptr [rdx+rcx]
       shl       ecx,6
       mov       edx,eax
       shr       edx,3
       and       edx,3E
       add       ecx,edx
       mov       rdx,7FFFB58C4E10
       movzx     ecx,word ptr [rdx+rcx]
       shl       ecx,4
       and       eax,0F
       add       eax,ecx
       mov       rcx,7FFFB58CD0E8
       movzx     eax,byte ptr [rcx+rax]
       mov       rcx,7FFFB58D5BC0
       cmp       byte ptr [rcx+rax],0
       jge       near ptr M01_L14
M01_L08:
       sub       ebp,[rsp+38]
M01_L09:
       test      ebp,ebp
       jle       near ptr M01_L40
M01_L10:
       lea       r14d,[rbp-1]
       cmp       r14d,edi
       jae       near ptr M01_L41
       mov       ecx,r14d
       movzx     eax,byte ptr [rsi+rcx]
       mov       r15d,eax
       cmp       r15d,80
       jl        short M01_L12
       cmp       ebp,edi
       ja        near ptr M01_L39
       mov       ecx,ebp
       cmp       r14d,ecx
       jae       near ptr M01_L36
       cmp       eax,7F
       jbe       near ptr M01_L29
       test      al,40
       jne       near ptr M01_L30
       mov       ecx,3
       dec       r14d
       cmp       r14d,ebp
       jae       near ptr M01_L31
       xchg      ax,ax
M01_L11:
       cmp       r14d,ebp
       jae       near ptr M01_L41
       mov       edx,r14d
       movzx     edx,byte ptr [rsi+rdx]
       movsx     rdx,dl
       cmp       edx,0FFFFFFC0
       jge       near ptr M01_L02
       dec       ecx
       test      ecx,ecx
       jle       near ptr M01_L31
       dec       r14d
       cmp       r14d,ebp
       jae       near ptr M01_L31
       jmp       short M01_L11
M01_L12:
       cmp       r15d,20
       jne       near ptr M01_L28
M01_L13:
       mov       ebp,r14d
       jmp       near ptr M01_L09
M01_L14:
       mov       [rbx],ebp
       mov       eax,ebp
       sub       eax,[rsp+38]
M01_L15:
       vzeroupper
       add       rsp,48
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M01_L16:
       lea       edx,[rdi-1]
       test      edx,edx
       jl        near ptr M01_L23
M01_L17:
       mov       r8d,edx
       movzx     r8d,byte ptr [rsi+r8]
       cmp       [rcx],cl
       mov       eax,r8d
       sar       eax,5
       mov       eax,[rcx+rax*4+20]
       bt        eax,r8d
       jae       short M01_L18
       dec       edx
       jns       short M01_L17
       jmp       short M01_L23
M01_L18:
       mov       ebp,edx
       jmp       near ptr M01_L01
M01_L19:
       cmp       r8,rdx
       ja        near ptr M01_L00
M01_L20:
       lea       rcx,[rsi+10]
       lea       rdx,[r8-10]
       cmp       r8,rcx
       cmovbe    rdx,rsi
       vmovdqu   xmm1,xmmword ptr [rsi]
       vinserti128 ymm1,ymm1,xmmword ptr [rdx],1
       vpshufb   ymm0,ymm0,ymm1
       vpcmpnequb k1,ymm0,ymm1
       vpmovm2b  ymm0,k1
       vptest    ymm0,ymm0
       je        short M01_L23
       vpmovmskb r8d,ymm0
       xor       ecx,ecx
       lzcnt     ecx,r8d
       mov       ebp,ecx
       neg       ebp
       add       ebp,1F
       cmp       ebp,10
       jge       short M01_L21
       jmp       short M01_L22
M01_L21:
       sub       rdx,rsi
       lea       ebp,[rdx+rbp-10]
M01_L22:
       jmp       near ptr M01_L01
M01_L23:
       mov       ebp,0FFFFFFFF
       jmp       near ptr M01_L01
M01_L24:
       vmovups   xmm0,[rcx]
       lea       rcx,[rsi+8]
       lea       rdx,[r8-8]
       cmp       r8,rcx
       cmovbe    rdx,rsi
       vmovq     xmm1,qword ptr [rsi]
       vpinsrq   xmm1,xmm1,qword ptr [rdx],1
       vpshufb   xmm0,xmm0,xmm1
       vpcmpnequb k1,xmm0,xmm1
       vpmovm2b  xmm0,k1
       vptest    xmm0,xmm0
       je        short M01_L23
       vpmovmskb ecx,xmm0
       movzx     ecx,cx
       lzcnt     ecx,ecx
       mov       ebp,ecx
       neg       ebp
       add       ebp,1F
       cmp       ebp,8
       jge       short M01_L25
       jmp       short M01_L26
M01_L25:
       sub       rdx,rsi
       lea       ebp,[rdx+rbp-8]
M01_L26:
       jmp       near ptr M01_L01
M01_L27:
       lea       eax,[rbp+1]
       mov       [rbx],eax
       mov       eax,ebp
       jmp       near ptr M01_L15
M01_L28:
       add       r15d,0FFFFFFF7
       cmp       r15d,4
       jbe       near ptr M01_L13
       jmp       near ptr M01_L38
M01_L29:
       mov       dword ptr [rsp+38],1
       mov       [rsp+40],eax
       jmp       near ptr M01_L07
M01_L30:
       mov       ecx,r14d
       add       rcx,rsi
       mov       edx,ebp
       sub       edx,r14d
       mov       [rsp+28],rcx
       mov       [rsp+30],edx
       lea       rcx,[rsp+28]
       lea       rdx,[rsp+40]
       lea       r8,[rsp+38]
       call      qword ptr [7FFF58E34210]; System.Text.Rune.DecodeFromUtf8(System.ReadOnlySpan`1<Byte>, System.Text.Rune ByRef, Int32 ByRef)
       mov       r15d,eax
       jmp       near ptr M01_L06
M01_L31:
       mov       dword ptr [rsp+40],0FFFD
       mov       dword ptr [rsp+38],1
       jmp       near ptr M01_L14
M01_L32:
       mov       r8d,1
       jmp       near ptr M01_L04
M01_L33:
       mov       r8d,3
       cmp       edx,3
       jle       short M01_L34
       cmp       edx,3
       jbe       near ptr M01_L41
       movzx     r10d,byte ptr [rcx+3]
       movsx     r10,r10b
       cmp       r10d,0FFFFFFC0
       jge       short M01_L35
       shl       eax,6
       lea       eax,[rax+r10-3FFF80]
       jmp       near ptr M01_L03
M01_L34:
       mov       ecx,0FFFD
       mov       r15d,2
       jmp       near ptr M01_L05
M01_L35:
       mov       ecx,0FFFD
       mov       r15d,3
       jmp       near ptr M01_L05
M01_L36:
       mov       dword ptr [rsp+40],0FFFD
       xor       eax,eax
       mov       [rsp+38],eax
       jmp       near ptr M01_L14
M01_L37:
       cmp       eax,80
       jae       short M01_L41
       mov       eax,eax
       mov       rcx,7FFFB58C7188
       test      byte ptr [rcx+rax],80
       setne     al
       movzx     eax,al
       test      eax,eax
       jne       near ptr M01_L08
       jmp       near ptr M01_L14
M01_L38:
       mov       [rbx],ebp
       mov       eax,r14d
       jmp       near ptr M01_L15
M01_L39:
       call      qword ptr [7FFF58C17D50]
       int       3
M01_L40:
       xor       eax,eax
       mov       [rbx],eax
       mov       eax,0FFFFFFFF
       vzeroupper
       add       rsp,48
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M01_L41:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1351
```
```assembly
; System.Text.Rune.DecodeFromUtf8(System.ReadOnlySpan`1<Byte>, System.Text.Rune ByRef, Int32 ByRef)
       mov       rax,[rcx]
       mov       ecx,[rcx+8]
       xor       r10d,r10d
       test      ecx,ecx
       je        near ptr M02_L04
       movzx     r9d,byte ptr [rax]
       cmp       r9d,7F
       jbe       near ptr M02_L02
       mov       r10d,1
       add       r9d,0FFFFFF3E
       cmp       r9d,32
       ja        near ptr M02_L05
       shl       r9d,6
       cmp       ecx,1
       jle       near ptr M02_L04
       movzx     r11d,byte ptr [rax+1]
       movsx     r11,r11b
       cmp       r11d,0FFFFFFC0
       jge       near ptr M02_L05
       lea       r9d,[r9+r11+100]
       cmp       r9d,800
       jb        short M02_L00
       lea       r11d,[r9-820]
       cmp       r11d,4EF
       ja        near ptr M02_L05
       lea       r11d,[r9-0B60]
       cmp       r11d,1F
       jbe       near ptr M02_L05
       lea       r11d,[r9-0C00]
       cmp       r11d,0F
       jbe       short M02_L05
       mov       r10d,2
       cmp       ecx,2
       jle       short M02_L04
       movzx     r11d,byte ptr [rax+2]
       movsx     r11,r11b
       cmp       r11d,0FFFFFFC0
       jge       short M02_L05
       shl       r9d,6
       lea       r9d,[r9+r11-1FF80]
       cmp       r9d,0FFFF
       ja        short M02_L03
M02_L00:
       inc       r10d
       mov       [r8],r10d
M02_L01:
       mov       [rdx],r9d
       xor       eax,eax
       ret
M02_L02:
       mov       dword ptr [r8],1
       jmp       short M02_L01
M02_L03:
       mov       r10d,3
       cmp       ecx,3
       jle       short M02_L04
       movzx     r11d,byte ptr [rax+3]
       movsx     r11,r11b
       cmp       r11d,0FFFFFFC0
       jge       short M02_L05
       shl       r9d,6
       lea       r9d,[r9+r11-3FFF80]
       jmp       short M02_L00
M02_L04:
       mov       [r8],r10d
       mov       dword ptr [rdx],0FFFD
       mov       eax,2
       ret
M02_L05:
       mov       [r8],r10d
       mov       dword ptr [rdx],0FFFD
       mov       eax,3
       ret
; Total bytes of code 291
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.StringViewExtensionsBenchmarks.Utf16_Trim_UnicodeWhitespace()
;         => ReadOnlyUtf16StringView.FromUtf16Span(_utf16UnicodeTrimInput).Trim().Length;
;            ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rsi
       push      rbx
       sub       rsp,48
       xor       eax,eax
       mov       [rsp+28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rsp+30],xmm4
       mov       [rsp+40],rax
       mov       rcx,[rcx+20]
       test      rcx,rcx
       jne       short M00_L03
       xor       ebx,ebx
       xor       esi,esi
M00_L00:
       test      esi,esi
       je        short M00_L06
       movzx     ecx,word ptr [rbx]
       cmp       ecx,100
       jge       short M00_L04
       mov       rax,7FFFB58C6C20
       test      byte ptr [rax+rcx],80
       je        short M00_L05
M00_L01:
       mov       [rsp+28],rbx
       mov       [rsp+30],esi
       lea       rdx,[rsp+28]
       lea       rcx,[rsp+38]
       call      qword ptr [7FFF58E24138]; System.MemoryExtensions.<Trim>g__TrimFallback|273_0(System.ReadOnlySpan`1<Char>)
M00_L02:
       mov       eax,[rsp+40]
       add       rsp,48
       pop       rbx
       pop       rsi
       ret
M00_L03:
       lea       rbx,[rcx+0C]
       mov       esi,[rcx+8]
       jmp       short M00_L00
M00_L04:
       call      qword ptr [7FFF58E24150]; System.Globalization.CharUnicodeInfo.GetIsWhiteSpace(Char)
       test      eax,eax
       jne       short M00_L01
M00_L05:
       lea       ecx,[rsi-1]
       movzx     ecx,word ptr [rbx+rcx*2]
       call      qword ptr [7FFF58E25F20]
       test      eax,eax
       jne       short M00_L01
M00_L06:
       mov       [rsp+38],rbx
       mov       [rsp+40],esi
       jmp       short M00_L02
; Total bytes of code 155
```
```assembly
; System.MemoryExtensions.<Trim>g__TrimFallback|273_0(System.ReadOnlySpan`1<Char>)
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rsi,[rdx]
       mov       edi,[rdx+8]
       xor       ebp,ebp
       xor       r14d,r14d
       test      edi,edi
       jle       short M01_L03
M01_L00:
       movzx     ecx,word ptr [rsi+r14*2]
       cmp       ecx,100
       jge       near ptr M01_L09
       mov       rax,7FFFB58C6C20
       test      byte ptr [rax+rcx],80
       je        short M01_L02
M01_L01:
       inc       r14d
       cmp       r14d,edi
       jl        short M01_L00
M01_L02:
       mov       ebp,r14d
M01_L03:
       lea       r14d,[rdi-1]
       cmp       r14d,ebp
       jle       short M01_L06
       mov       ecx,r14d
       or        ecx,ebp
       jl        short M01_L07
       cmp       r14d,edi
       jge       short M01_L07
M01_L04:
       mov       ecx,r14d
       movzx     ecx,word ptr [rsi+rcx*2]
       cmp       ecx,100
       jge       near ptr M01_L10
       mov       rax,7FFFB58C6C20
       test      byte ptr [rax+rcx],80
       je        short M01_L06
M01_L05:
       dec       r14d
       cmp       r14d,ebp
       jg        short M01_L04
M01_L06:
       mov       eax,r14d
       sub       eax,ebp
       inc       eax
       mov       ecx,ebp
       mov       edx,eax
       add       rcx,rdx
       mov       edx,edi
       cmp       rcx,rdx
       ja        short M01_L12
       mov       ecx,ebp
       lea       rcx,[rsi+rcx*2]
       mov       [rbx],rcx
       mov       [rbx+8],eax
       mov       rax,rbx
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M01_L07:
       cmp       r14d,edi
       jae       short M01_L13
       mov       ecx,r14d
       movzx     ecx,word ptr [rsi+rcx*2]
       cmp       ecx,100
       jge       short M01_L11
       mov       rax,7FFFB58C6C20
       test      byte ptr [rax+rcx],80
       je        short M01_L06
M01_L08:
       dec       r14d
       cmp       r14d,ebp
       jg        short M01_L07
       jmp       short M01_L06
M01_L09:
       call      qword ptr [7FFF58E24150]; System.Globalization.CharUnicodeInfo.GetIsWhiteSpace(Char)
       test      eax,eax
       je        near ptr M01_L02
       jmp       near ptr M01_L01
M01_L10:
       call      qword ptr [7FFF58E24150]; System.Globalization.CharUnicodeInfo.GetIsWhiteSpace(Char)
       test      eax,eax
       je        short M01_L06
       jmp       near ptr M01_L05
M01_L11:
       call      qword ptr [7FFF58E24150]; System.Globalization.CharUnicodeInfo.GetIsWhiteSpace(Char)
       test      eax,eax
       je        near ptr M01_L06
       jmp       short M01_L08
M01_L12:
       call      qword ptr [7FFF58C07D50]
       int       3
M01_L13:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 292
```
```assembly
; System.Globalization.CharUnicodeInfo.GetIsWhiteSpace(Char)
       movzx     eax,cx
       mov       ecx,eax
       shr       ecx,9
       mov       rdx,7FFFB58C7308
       movzx     ecx,byte ptr [rdx+rcx]
       shl       ecx,6
       mov       edx,eax
       shr       edx,3
       and       edx,3E
       add       ecx,edx
       mov       rdx,7FFFB58C4E10
       movzx     ecx,word ptr [rdx+rcx]
       shl       ecx,4
       and       eax,0F
       add       eax,ecx
       mov       rcx,7FFFB58CD0E8
       movzx     eax,byte ptr [rcx+rax]
       mov       rcx,7FFFB58D5BC0
       cmp       byte ptr [rcx+rax],0
       setl      al
       movzx     eax,al
       ret
; Total bytes of code 92
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.StringViewExtensionsBenchmarks.Baseline_SpanChar_Trim_AsciiWhitespace()
;         => _utf16AsciiTrimInput.AsSpan().Trim().Length;
;            ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rsi
       push      rbx
       sub       rsp,48
       xor       eax,eax
       mov       [rsp+28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rsp+30],xmm4
       mov       [rsp+40],rax
       mov       rcx,[rcx+18]
       test      rcx,rcx
       jne       short M00_L03
       xor       ebx,ebx
       xor       esi,esi
M00_L00:
       test      esi,esi
       je        short M00_L06
       movzx     ecx,word ptr [rbx]
       cmp       ecx,100
       jge       short M00_L04
       mov       rax,7FFFB58C6C20
       test      byte ptr [rax+rcx],80
       je        short M00_L05
M00_L01:
       mov       [rsp+28],rbx
       mov       [rsp+30],esi
       lea       rdx,[rsp+28]
       lea       rcx,[rsp+38]
       call      qword ptr [7FFF58E34090]; System.MemoryExtensions.<Trim>g__TrimFallback|273_0(System.ReadOnlySpan`1<Char>)
M00_L02:
       mov       eax,[rsp+40]
       add       rsp,48
       pop       rbx
       pop       rsi
       ret
M00_L03:
       lea       rbx,[rcx+0C]
       mov       esi,[rcx+8]
       jmp       short M00_L00
M00_L04:
       call      qword ptr [7FFF58E35E30]
       test      eax,eax
       jne       short M00_L01
M00_L05:
       lea       ecx,[rsi-1]
       movzx     ecx,word ptr [rbx+rcx*2]
       call      qword ptr [7FFF58E35E60]
       test      eax,eax
       jne       short M00_L01
M00_L06:
       mov       [rsp+38],rbx
       mov       [rsp+40],esi
       jmp       short M00_L02
; Total bytes of code 155
```
```assembly
; System.MemoryExtensions.<Trim>g__TrimFallback|273_0(System.ReadOnlySpan`1<Char>)
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rsi,[rdx]
       mov       edi,[rdx+8]
       xor       ebp,ebp
       xor       r14d,r14d
       test      edi,edi
       jle       short M01_L03
M01_L00:
       movzx     ecx,word ptr [rsi+r14*2]
       cmp       ecx,100
       jge       near ptr M01_L09
       mov       rax,7FFFB58C6C20
       test      byte ptr [rax+rcx],80
       je        short M01_L02
M01_L01:
       inc       r14d
       cmp       r14d,edi
       jl        short M01_L00
M01_L02:
       mov       ebp,r14d
M01_L03:
       lea       r14d,[rdi-1]
       cmp       r14d,ebp
       jle       short M01_L06
       mov       ecx,r14d
       or        ecx,ebp
       jl        short M01_L07
       cmp       r14d,edi
       jge       short M01_L07
M01_L04:
       mov       ecx,r14d
       movzx     ecx,word ptr [rsi+rcx*2]
       cmp       ecx,100
       jge       near ptr M01_L10
       mov       rax,7FFFB58C6C20
       test      byte ptr [rax+rcx],80
       je        short M01_L06
M01_L05:
       dec       r14d
       cmp       r14d,ebp
       jg        short M01_L04
M01_L06:
       mov       eax,r14d
       sub       eax,ebp
       inc       eax
       mov       ecx,ebp
       mov       edx,eax
       add       rcx,rdx
       mov       edx,edi
       cmp       rcx,rdx
       ja        short M01_L12
       mov       ecx,ebp
       lea       rcx,[rsi+rcx*2]
       mov       [rbx],rcx
       mov       [rbx+8],eax
       mov       rax,rbx
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M01_L07:
       cmp       r14d,edi
       jae       short M01_L13
       mov       ecx,r14d
       movzx     ecx,word ptr [rsi+rcx*2]
       cmp       ecx,100
       jge       short M01_L11
       mov       rax,7FFFB58C6C20
       test      byte ptr [rax+rcx],80
       je        short M01_L06
M01_L08:
       dec       r14d
       cmp       r14d,ebp
       jg        short M01_L07
       jmp       short M01_L06
M01_L09:
       call      qword ptr [7FFF58E35E30]
       test      eax,eax
       je        near ptr M01_L02
       jmp       near ptr M01_L01
M01_L10:
       call      qword ptr [7FFF58E35E30]
       test      eax,eax
       je        short M01_L06
       jmp       near ptr M01_L05
M01_L11:
       call      qword ptr [7FFF58E35E30]
       test      eax,eax
       je        near ptr M01_L06
       jmp       short M01_L08
M01_L12:
       call      qword ptr [7FFF58C17D50]
       int       3
M01_L13:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 292
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.StringViewExtensionsBenchmarks.Baseline_SpanChar_Trim_UnicodeWhitespace()
;         => _utf16UnicodeTrimInput.AsSpan().Trim().Length;
;            ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rsi
       push      rbx
       sub       rsp,48
       xor       eax,eax
       mov       [rsp+28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rsp+30],xmm4
       mov       [rsp+40],rax
       mov       rcx,[rcx+20]
       test      rcx,rcx
       jne       short M00_L03
       xor       ebx,ebx
       xor       esi,esi
M00_L00:
       test      esi,esi
       je        short M00_L06
       movzx     ecx,word ptr [rbx]
       cmp       ecx,100
       jge       short M00_L04
       mov       rax,7FFFB58C6C20
       test      byte ptr [rax+rcx],80
       je        short M00_L05
M00_L01:
       mov       [rsp+28],rbx
       mov       [rsp+30],esi
       lea       rdx,[rsp+28]
       lea       rcx,[rsp+38]
       call      qword ptr [7FFF58E340A8]; System.MemoryExtensions.<Trim>g__TrimFallback|273_0(System.ReadOnlySpan`1<Char>)
M00_L02:
       mov       eax,[rsp+40]
       add       rsp,48
       pop       rbx
       pop       rsi
       ret
M00_L03:
       lea       rbx,[rcx+0C]
       mov       esi,[rcx+8]
       jmp       short M00_L00
M00_L04:
       call      qword ptr [7FFF58E340C0]; System.Globalization.CharUnicodeInfo.GetIsWhiteSpace(Char)
       test      eax,eax
       jne       short M00_L01
M00_L05:
       lea       ecx,[rsi-1]
       movzx     ecx,word ptr [rbx+rcx*2]
       call      qword ptr [7FFF58E35E78]
       test      eax,eax
       jne       short M00_L01
M00_L06:
       mov       [rsp+38],rbx
       mov       [rsp+40],esi
       jmp       short M00_L02
; Total bytes of code 155
```
```assembly
; System.MemoryExtensions.<Trim>g__TrimFallback|273_0(System.ReadOnlySpan`1<Char>)
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rsi,[rdx]
       mov       edi,[rdx+8]
       xor       ebp,ebp
       xor       r14d,r14d
       test      edi,edi
       jle       short M01_L03
M01_L00:
       movzx     ecx,word ptr [rsi+r14*2]
       cmp       ecx,100
       jge       near ptr M01_L09
       mov       rax,7FFFB58C6C20
       test      byte ptr [rax+rcx],80
       je        short M01_L02
M01_L01:
       inc       r14d
       cmp       r14d,edi
       jl        short M01_L00
M01_L02:
       mov       ebp,r14d
M01_L03:
       lea       r14d,[rdi-1]
       cmp       r14d,ebp
       jle       short M01_L06
       mov       ecx,r14d
       or        ecx,ebp
       jl        short M01_L07
       cmp       r14d,edi
       jge       short M01_L07
M01_L04:
       mov       ecx,r14d
       movzx     ecx,word ptr [rsi+rcx*2]
       cmp       ecx,100
       jge       near ptr M01_L10
       mov       rax,7FFFB58C6C20
       test      byte ptr [rax+rcx],80
       je        short M01_L06
M01_L05:
       dec       r14d
       cmp       r14d,ebp
       jg        short M01_L04
M01_L06:
       mov       eax,r14d
       sub       eax,ebp
       inc       eax
       mov       ecx,ebp
       mov       edx,eax
       add       rcx,rdx
       mov       edx,edi
       cmp       rcx,rdx
       ja        short M01_L12
       mov       ecx,ebp
       lea       rcx,[rsi+rcx*2]
       mov       [rbx],rcx
       mov       [rbx+8],eax
       mov       rax,rbx
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M01_L07:
       cmp       r14d,edi
       jae       short M01_L13
       mov       ecx,r14d
       movzx     ecx,word ptr [rsi+rcx*2]
       cmp       ecx,100
       jge       short M01_L11
       mov       rax,7FFFB58C6C20
       test      byte ptr [rax+rcx],80
       je        short M01_L06
M01_L08:
       dec       r14d
       cmp       r14d,ebp
       jg        short M01_L07
       jmp       short M01_L06
M01_L09:
       call      qword ptr [7FFF58E340C0]; System.Globalization.CharUnicodeInfo.GetIsWhiteSpace(Char)
       test      eax,eax
       je        near ptr M01_L02
       jmp       near ptr M01_L01
M01_L10:
       call      qword ptr [7FFF58E340C0]; System.Globalization.CharUnicodeInfo.GetIsWhiteSpace(Char)
       test      eax,eax
       je        short M01_L06
       jmp       near ptr M01_L05
M01_L11:
       call      qword ptr [7FFF58E340C0]; System.Globalization.CharUnicodeInfo.GetIsWhiteSpace(Char)
       test      eax,eax
       je        near ptr M01_L06
       jmp       short M01_L08
M01_L12:
       call      qword ptr [7FFF58C17D50]
       int       3
M01_L13:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 292
```
```assembly
; System.Globalization.CharUnicodeInfo.GetIsWhiteSpace(Char)
       movzx     eax,cx
       mov       ecx,eax
       shr       ecx,9
       mov       rdx,7FFFB58C7308
       movzx     ecx,byte ptr [rdx+rcx]
       shl       ecx,6
       mov       edx,eax
       shr       edx,3
       and       edx,3E
       add       ecx,edx
       mov       rdx,7FFFB58C4E10
       movzx     ecx,word ptr [rdx+rcx]
       shl       ecx,4
       and       eax,0F
       add       eax,ecx
       mov       rcx,7FFFB58CD0E8
       movzx     eax,byte ptr [rcx+rax]
       mov       rcx,7FFFB58D5BC0
       cmp       byte ptr [rcx+rax],0
       setl      al
       movzx     eax,al
       ret
; Total bytes of code 92
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.StringViewExtensionsBenchmarks.Utf8_SequenceEqual_Ascii()
;         => ReadOnlyUtf8StringView.FromUtf8Span(_utf8AsciiA).SequenceEqual(_utf8AsciiBEqual);
;            ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rcx+28]
       test      rax,rax
       je        near ptr M00_L06
       lea       rdx,[rax+10]
       mov       eax,[rax+8]
M00_L00:
       mov       rcx,[rcx+30]
       test      rcx,rcx
       je        near ptr M00_L07
       lea       r8,[rcx+10]
       mov       ecx,[rcx+8]
M00_L01:
       cmp       eax,ecx
       jne       near ptr M00_L22
       mov       rax,rdx
       mov       r10,r8
       mov       ecx,ecx
       cmp       rcx,8
       jb        short M00_L08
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
       ja        near ptr M00_L13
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
       jmp       short M00_L05
M00_L13:
       vmovups   zmm0,[rax+rdx]
       vpcmpnequb k1,zmm0,[r10+rdx]
       kortestq  k1,k1
       jne       near ptr M00_L21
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
       jmp       near ptr M00_L12
M00_L21:
       xor       eax,eax
       jmp       near ptr M00_L05
M00_L22:
       xor       eax,eax
       jmp       near ptr M00_L05
; Total bytes of code 470
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.StringViewExtensionsBenchmarks.Utf8_Equals_Ordinal_Ascii()
;         => ReadOnlyUtf8StringView.FromUtf8Span(_utf8AsciiA).Equals(_utf8AsciiBEqual, StringComparison.Ordinal);
;            ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rcx+28]
       test      rax,rax
       je        near ptr M00_L06
       lea       rdx,[rax+10]
       mov       eax,[rax+8]
M00_L00:
       mov       rcx,[rcx+30]
       test      rcx,rcx
       je        near ptr M00_L07
       lea       r8,[rcx+10]
       mov       ecx,[rcx+8]
M00_L01:
       cmp       eax,ecx
       jne       near ptr M00_L22
       mov       rax,rdx
       mov       r10,r8
       mov       ecx,ecx
       cmp       rcx,8
       jb        short M00_L08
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
       ja        near ptr M00_L13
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
       jmp       short M00_L05
M00_L13:
       vmovups   zmm0,[rax+rdx]
       vpcmpnequb k1,zmm0,[r10+rdx]
       kortestq  k1,k1
       jne       near ptr M00_L21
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
       jmp       near ptr M00_L12
M00_L21:
       xor       eax,eax
       jmp       near ptr M00_L05
M00_L22:
       xor       eax,eax
       jmp       near ptr M00_L05
; Total bytes of code 470
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.StringViewExtensionsBenchmarks.Utf8_Equals_OrdinalIgnoreCase_Ascii()
;         => ReadOnlyUtf8StringView.FromUtf8Span(_utf8AsciiA).Equals(_utf8AsciiBIgnoreCase, StringComparison.OrdinalIgnoreCase);
;            ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       sub       rsp,48
       xor       eax,eax
       mov       [rsp+28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rsp+30],xmm4
       mov       [rsp+40],rax
       mov       rdx,[rcx+28]
       test      rdx,rdx
       je        short M00_L02
       lea       r8,[rdx+10]
       mov       edx,[rdx+8]
M00_L00:
       mov       rcx,[rcx+38]
       test      rcx,rcx
       je        short M00_L03
       lea       rax,[rcx+10]
       mov       ecx,[rcx+8]
M00_L01:
       mov       [rsp+38],r8
       mov       [rsp+40],edx
       mov       [rsp+28],rax
       mov       [rsp+30],ecx
       lea       rcx,[rsp+38]
       lea       rdx,[rsp+28]
       mov       r8d,5
       call      qword ptr [7FFF58E04108]; SharpFFI.Primitives.Utf8.Utf8StringViewExtensions.EqualsCore(System.ReadOnlySpan`1<Byte>, System.ReadOnlySpan`1<Byte>, System.StringComparison)
       nop
       add       rsp,48
       ret
M00_L02:
       xor       r8d,r8d
       xor       edx,edx
       jmp       short M00_L00
M00_L03:
       xor       eax,eax
       xor       ecx,ecx
       jmp       short M00_L01
; Total bytes of code 117
```
```assembly
; SharpFFI.Primitives.Utf8.Utf8StringViewExtensions.EqualsCore(System.ReadOnlySpan`1<Byte>, System.ReadOnlySpan`1<Byte>, System.StringComparison)
;         if (comparisonType == StringComparison.Ordinal)
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             return span.SequenceEqual(other);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         if ((uint)comparisonType > (uint)StringComparison.OrdinalIgnoreCase)
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             ThrowInvalidStringComparison(comparisonType);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         if (comparisonType == StringComparison.OrdinalIgnoreCase && Ascii.IsValid(span) && Ascii.IsValid(other))
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             return Ascii.EqualsIgnoreCase(span, other);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         char[]? rentedA = null;
;         ^^^^^^^^^^^^^^^^^^^^^^^
;         char[]? rentedB = null;
;         ^^^^^^^^^^^^^^^^^^^^^^^
;         var stackA = span.Length <= 256 ? stackalloc char[256] : default;
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         var stackB = other.Length <= 256 ? stackalloc char[256] : default;
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             var bufA = span.Length <= 256 ? stackA : (rentedA = ArrayPool<char>.Shared.Rent(span.Length));
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             var bufB = other.Length <= 256 ? stackB : (rentedB = ArrayPool<char>.Shared.Rent(other.Length));
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             var charsA = bufA[..Encoding.UTF8.GetChars(span, bufA)];
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;     }
;     ^
;             if (rentedA is not null) ArrayPool<char>.Shared.Return(rentedA);
;             ^^^^^^^^^^^^^^^^^^^^^^^^
;             if (rentedB is not null) ArrayPool<char>.Shared.Return(rentedB);
;             ^^^^^^^^^^^^^^^^^^^^^^^^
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
       lea       rbp,[rsp+20]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu32 [rbp+30],zmm4
       xor       eax,eax
       mov       [rbp+70],rax
       mov       rax,0CAB97318A529
       mov       [rbp+8],rax
       mov       ebx,r8d
       mov       rsi,[rdx]
       mov       edi,[rdx+8]
       mov       r14,[rcx]
       mov       r15d,[rcx+8]
       cmp       ebx,4
       je        short M01_L02
       cmp       ebx,5
       ja        near ptr M01_L08
       cmp       ebx,5
       jne       near ptr M01_L10
       mov       rcx,r14
       mov       edx,r15d
       call      qword ptr [7FFF58E041E0]; System.Text.Ascii.IsValidCore[[System.Byte, System.Private.CoreLib]](Byte ByRef, Int32)
       test      eax,eax
       je        near ptr M01_L10
       mov       rcx,rsi
       mov       edx,edi
       call      qword ptr [7FFF58E041E0]; System.Text.Ascii.IsValidCore[[System.Byte, System.Private.CoreLib]](Byte ByRef, Int32)
       test      eax,eax
       je        near ptr M01_L10
       cmp       r15d,edi
       jne       near ptr M01_L09
       mov       r8d,edi
       mov       rcx,r14
       mov       rdx,rsi
       call      qword ptr [7FFF58E041F8]; System.Text.Ascii.EqualsIgnoreCase[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib],[System.Text.Ascii+PlainLoader`1[[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](Byte ByRef, Byte ByRef, UIntPtr)
M01_L00:
       mov       r8,0CAB97318A529
       cmp       [rbp+8],r8
       je        short M01_L01
       call      CORINFO_HELP_FAIL_FAST
M01_L01:
       nop
       lea       rsp,[rbp+78]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L02:
       cmp       r15d,edi
       jne       short M01_L05
       mov       r8d,edi
       cmp       r8,4
       jne       short M01_L03
       mov       eax,[r14]
       cmp       eax,[rsi]
       sete      al
       movzx     eax,al
       jmp       short M01_L04
M01_L03:
       mov       rcx,r14
       mov       rdx,rsi
       call      qword ptr [7FFF58A1C330]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
M01_L04:
       jmp       short M01_L06
M01_L05:
       xor       eax,eax
M01_L06:
       mov       r8,0CAB97318A529
       cmp       [rbp+8],r8
       je        short M01_L07
       call      CORINFO_HELP_FAIL_FAST
M01_L07:
       nop
       lea       rsp,[rbp+78]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L08:
       mov       ecx,ebx
       call      qword ptr [7FFF58E04138]
       int       3
M01_L09:
       xor       eax,eax
       jmp       near ptr M01_L00
M01_L10:
       xor       ecx,ecx
       mov       [rbp+28],rcx
       mov       [rbp+20],rcx
       cmp       r15d,100
       jg        short M01_L11
       test      [rsp],esp
       sub       rsp,200
       lea       rcx,[rsp+20]
       vxorps    ymm0,ymm0,ymm0
       vmovdqu32 [rcx],zmm0
       vmovdqu32 [rcx+40],zmm0
       vmovdqu32 [rcx+80],zmm0
       vmovdqu32 [rcx+0C0],zmm0
       vmovdqu32 [rcx+100],zmm0
       vmovdqu32 [rcx+140],zmm0
       vmovdqu32 [rcx+180],zmm0
       vmovdqu32 [rcx+1C0],zmm0
       mov       r13,rcx
       mov       r12d,100
       jmp       short M01_L12
M01_L11:
       xor       r13d,r13d
       xor       r12d,r12d
M01_L12:
       cmp       edi,100
       jg        short M01_L13
       test      [rsp],esp
       sub       rsp,200
       lea       rcx,[rsp+20]
       vxorps    ymm0,ymm0,ymm0
       vmovdqu32 [rcx],zmm0
       vmovdqu32 [rcx+40],zmm0
       vmovdqu32 [rcx+80],zmm0
       vmovdqu32 [rcx+0C0],zmm0
       vmovdqu32 [rcx+100],zmm0
       vmovdqu32 [rcx+140],zmm0
       vmovdqu32 [rcx+180],zmm0
       vmovdqu32 [rcx+1C0],zmm0
       mov       rax,rcx
       mov       r8d,100
       jmp       short M01_L14
M01_L13:
       xor       eax,eax
       mov       [rbp+18],rax
       xor       r8d,r8d
       mov       [rbp+54],r8d
       mov       rax,[rbp+18]
       mov       r8d,[rbp+54]
M01_L14:
       cmp       r15d,100
       jle       short M01_L17
       mov       [rbp+18],rax
       mov       [rbp+54],r8d
       mov       rcx,2126D8002B0
       mov       rcx,[rcx]
       mov       edx,r15d
       call      qword ptr [7FFF58C09838]; Precode of System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Rent(Int32)
       mov       [rbp+28],rax
       test      rax,rax
       jne       short M01_L15
       xor       r12d,r12d
       xor       r13d,r13d
       jmp       short M01_L16
M01_L15:
       lea       r12,[rax+10]
       mov       r13d,[rax+8]
M01_L16:
       mov       rcx,r12
       mov       r12d,r13d
       mov       r13,rcx
       mov       rax,[rbp+18]
       mov       r8d,[rbp+54]
M01_L17:
       cmp       edi,100
       jle       short M01_L20
       mov       rcx,2126D8002B0
       mov       rcx,[rcx]
       mov       edx,edi
       call      qword ptr [7FFF58C09838]; Precode of System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Rent(Int32)
       mov       [rbp+20],rax
       test      rax,rax
       jne       short M01_L18
       xor       r10d,r10d
       xor       eax,eax
       jmp       short M01_L19
M01_L18:
       lea       r10,[rax+10]
       mov       eax,[rax+8]
M01_L19:
       mov       [rbp+10],r10
       mov       [rbp+50],eax
       jmp       short M01_L21
M01_L20:
       mov       [rbp+10],rax
       mov       [rbp+50],r8d
M01_L21:
       mov       [rbp+40],r14
       mov       [rbp+48],r15d
       mov       [rbp+30],r13
       mov       [rbp+38],r12d
       lea       rdx,[rbp+40]
       lea       r8,[rbp+30]
       mov       rcx,2126D800108
       mov       rcx,[rcx]
       call      qword ptr [7FFF58B1CD00]
       mov       r15d,eax
       cmp       r15d,r12d
       ja        short M01_L22
       mov       [rbp+40],rsi
       mov       [rbp+48],edi
       mov       rdi,[rbp+10]
       mov       [rbp+30],rdi
       mov       r14d,[rbp+50]
       mov       [rbp+38],r14d
       lea       rdx,[rbp+40]
       lea       r8,[rbp+30]
       mov       rcx,2126D800108
       mov       rcx,[rcx]
       call      qword ptr [7FFF58B1CD00]
       mov       esi,eax
       cmp       esi,r14d
       jbe       short M01_L23
M01_L22:
       call      qword ptr [7FFF58BE7D50]
       int       3
M01_L23:
       mov       [rbp+30],r13
       mov       [rbp+38],r15d
       lea       rdx,[rbp+30]
       lea       rcx,[rbp+68]
       call      qword ptr [7FFF58E041B0]
       mov       [rbp+30],rdi
       mov       [rbp+38],esi
       lea       rdx,[rbp+30]
       lea       rcx,[rbp+58]
       call      qword ptr [7FFF58E041B0]
       lea       rcx,[rbp+68]
       lea       rdx,[rbp+58]
       mov       r8d,ebx
       call      qword ptr [7FFF58BEFA80]; System.MemoryExtensions.Equals(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>, System.StringComparison)
       mov       ebx,eax
       cmp       qword ptr [rbp+28],0
       je        short M01_L24
       mov       rcx,2126D8002B0
       mov       rcx,[rcx]
       mov       rdx,[rbp+28]
       xor       r8d,r8d
       call      qword ptr [7FFF58C09840]; Precode of System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Return(Char[], Boolean)
M01_L24:
       cmp       qword ptr [rbp+20],0
       je        short M01_L25
       mov       rcx,2126D8002B0
       mov       rcx,[rcx]
       mov       rdx,[rbp+20]
       xor       r8d,r8d
       call      qword ptr [7FFF58C09840]; Precode of System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Return(Char[], Boolean)
M01_L25:
       mov       eax,ebx
       mov       r8,0CAB97318A529
       cmp       [rbp+8],r8
       je        short M01_L26
       call      CORINFO_HELP_FAIL_FAST
M01_L26:
       nop
       lea       rsp,[rbp+78]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
       sub       rsp,28
       cmp       qword ptr [rbp+28],0
       je        short M01_L27
       mov       rcx,2126D8002B0
       mov       rcx,[rcx]
       mov       rdx,[rbp+28]
       xor       r8d,r8d
       call      qword ptr [7FFF58C09840]; Precode of System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Return(Char[], Boolean)
M01_L27:
       cmp       qword ptr [rbp+20],0
       je        short M01_L28
       mov       rcx,2126D8002B0
       mov       rcx,[rcx]
       mov       rdx,[rbp+20]
       xor       r8d,r8d
       call      qword ptr [7FFF58C09840]; Precode of System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Return(Char[], Boolean)
M01_L28:
       nop
       add       rsp,28
       ret
; Total bytes of code 1031
```
```assembly
; System.Text.Ascii.IsValidCore[[System.Byte, System.Private.CoreLib]](Byte ByRef, Int32)
       cmp       edx,10
       jl        short M02_L02
       mov       eax,edx
       add       rax,rcx
       cmp       edx,20
       jle       near ptr M02_L07
       cmp       edx,40
       jle       near ptr M02_L08
       cmp       edx,80
       jg        near ptr M02_L09
M02_L00:
       vmovups   ymm0,[rcx]
       vmovups   ymm1,[rcx+20]
       vpternlogd ymm0,ymm1,[rax-40],0FE
       vpor      ymm0,ymm0,[rax-20]
       vptest    ymm0,ymmword ptr [7FFF58A8BFC0]
       sete      dl
       movzx     edx,dl
M02_L01:
       movzx     eax,dl
       vzeroupper
       ret
M02_L02:
       movsxd    rax,edx
       cmp       rax,8
       jge       short M02_L06
       cmp       edx,4
       jl        short M02_L03
       mov       eax,[rcx]
       add       edx,0FFFFFFFC
       movsxd    rdx,edx
       or        eax,[rcx+rdx]
       test      eax,80808080
       sete      dl
       movzx     edx,dl
       jmp       short M02_L01
M02_L03:
       xor       eax,eax
       jmp       short M02_L05
M02_L04:
       cmp       byte ptr [rcx+rax],7F
       ja        near ptr M02_L12
       inc       rax
M02_L05:
       mov       r8d,edx
       cmp       rax,r8
       jb        short M02_L04
       mov       eax,1
       vzeroupper
       ret
M02_L06:
       mov       rax,[rcx]
       movsxd    rdx,edx
       or        rax,[rcx+rdx-8]
       mov       rcx,8080808080808080
       test      rcx,rax
       sete      dl
       movzx     edx,dl
       jmp       short M02_L01
M02_L07:
       vmovups   xmm0,[rcx]
       vmovups   xmm1,[rax-10]
       vpternlogd xmm0,xmm1,dword bcst [7FFF58A8BFC0],0A8
       vptest    xmm0,xmm0
       sete      dl
       movzx     edx,dl
       jmp       near ptr M02_L01
M02_L08:
       vmovups   ymm0,[rcx]
       vmovups   ymm1,[rax-20]
       vpternlogd ymm0,ymm1,dword bcst [7FFF58A8BFC0],0A8
       vptest    ymm0,ymm0
       sete      dl
       movzx     edx,dl
       jmp       near ptr M02_L01
M02_L09:
       vmovups   ymm0,[rcx]
       vmovups   ymm1,[rcx+20]
       vpternlogd ymm0,ymm1,[rcx+40],0FE
       vpor      ymm0,ymm0,[rcx+60]
       vptest    ymm0,ymmword ptr [7FFF58A8BFC0]
       jne       short M02_L12
       mov       r8,rcx
       and       r8,1F
       neg       r8
       add       r8,80
       mov       edx,edx
       add       rdx,0FFFFFFFFFFFFFF80
       jmp       short M02_L11
M02_L10:
       lea       r10,[rcx+r8]
       vmovups   ymm0,[r10]
       vmovups   ymm1,[r10+20]
       vpternlogd ymm0,ymm1,[r10+40],0FE
       vpor      ymm0,ymm0,[r10+60]
       vptest    ymm0,ymmword ptr [7FFF58A8BFC0]
       jne       short M02_L12
       add       r8,80
M02_L11:
       cmp       r8,rdx
       jb        short M02_L10
       jmp       short M02_L13
M02_L12:
       xor       eax,eax
       vzeroupper
       ret
M02_L13:
       add       rcx,rdx
       jmp       near ptr M02_L00
; Total bytes of code 386
```
```assembly
; System.Text.Ascii.EqualsIgnoreCase[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib],[System.Text.Ascii+PlainLoader`1[[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](Byte ByRef, Byte ByRef, UIntPtr)
       cmp       r8,10
       jb        near ptr M03_L04
       cmp       r8,40
       jb        near ptr M03_L08
       lea       rax,[r8-40]
       lea       r10,[rcx+rax]
       add       rax,rdx
       vbroadcastss zmm0,dword ptr [7FFF58A8C9F0]
       vbroadcastss zmm1,dword ptr [7FFF58A8C9F4]
       vbroadcastss zmm2,dword ptr [7FFF58A8C9F8]
       vmovups   zmm3,[rcx]
       vmovups   zmm4,[rdx]
       vpord     zmm5,zmm3,zmm4
       vpmovb2m  k1,zmm5
       kmovq     r9,k1
       test      r9,r9
       jne       near ptr M03_L14
M03_L00:
       vpcmpnequb k1,zmm3,zmm4
       vpmovm2b  zmm5,k1
       vptestmb  k1,zmm5,zmm5
       kortestq  k1,k1
       je        short M03_L01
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
       jne       near ptr M03_L14
M03_L01:
       add       rdx,40
       add       rcx,40
       cmp       rdx,rax
       ja        short M03_L02
       vmovups   zmm3,[rcx]
       vmovups   zmm4,[rdx]
       vpord     zmm5,zmm3,zmm4
       vpmovb2m  k1,zmm5
       kmovq     r9,k1
       test      r9,r9
       jne       near ptr M03_L14
       jmp       near ptr M03_L00
M03_L02:
       test      r8b,3F
       jne       short M03_L07
M03_L03:
       mov       eax,1
       vzeroupper
       ret
M03_L04:
       xor       eax,eax
       cmp       rax,r8
       jae       short M03_L03
M03_L05:
       movzx     r10d,byte ptr [rcx+rax]
       movzx     r9d,byte ptr [rdx+rax]
       mov       r11d,r10d
       or        r11d,r9d
       cmp       r11d,7F
       ja        near ptr M03_L14
       cmp       r10d,r9d
       je        short M03_L06
       or        r10d,20
       lea       r11d,[r10-61]
       cmp       r11d,19
       ja        near ptr M03_L14
       or        r9d,20
       cmp       r10d,r9d
       jne       near ptr M03_L14
M03_L06:
       inc       rax
       cmp       rax,r8
       jb        short M03_L05
       jmp       short M03_L03
M03_L07:
       vmovups   zmm3,[r10]
       vmovups   zmm4,[rax]
       vpord     zmm5,zmm3,zmm4
       vpmovb2m  k1,zmm5
       kmovq     r8,k1
       test      r8,r8
       jne       near ptr M03_L14
       vpcmpnequb k1,zmm3,zmm4
       vpmovm2b  zmm5,k1
       vptestmb  k1,zmm5,zmm5
       kortestq  k1,k1
       je        near ptr M03_L03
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
       je        near ptr M03_L03
       jmp       near ptr M03_L14
M03_L08:
       cmp       r8,20
       jb        near ptr M03_L11
       lea       rax,[rcx+r8-20]
       lea       r10,[rdx+r8-20]
       vbroadcastss ymm0,dword ptr [7FFF58A8C9F0]
       vbroadcastss ymm1,dword ptr [7FFF58A8C9F4]
       vbroadcastss ymm2,dword ptr [7FFF58A8C9F8]
M03_L09:
       vmovups   ymm3,[rcx]
       vmovups   ymm4,[rdx]
       vmovaps   ymm5,ymm3
       vpternlogd ymm5,ymm4,dword bcst [7FFF58A8C9FC],0A8
       vptest    ymm5,ymm5
       jne       near ptr M03_L14
       vpcmpnequb k1,ymm3,ymm4
       vpmovm2b  ymm5,k1
       vptest    ymm5,ymm5
       je        short M03_L10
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
       jne       near ptr M03_L14
M03_L10:
       add       rdx,20
       add       rcx,20
       cmp       rdx,r10
       jbe       near ptr M03_L09
       test      r8b,1F
       je        near ptr M03_L03
       vmovups   ymm3,[rax]
       vmovups   ymm4,[r10]
       vmovaps   ymm5,ymm3
       vpternlogd ymm5,ymm4,dword bcst [7FFF58A8C9FC],0A8
       vptest    ymm5,ymm5
       jne       near ptr M03_L14
       vpcmpnequb k1,ymm3,ymm4
       vpmovm2b  ymm5,k1
       vptest    ymm5,ymm5
       je        near ptr M03_L03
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
       je        near ptr M03_L03
       jmp       near ptr M03_L14
M03_L11:
       lea       rax,[rcx+r8-10]
       lea       r10,[rdx+r8-10]
       vbroadcastss xmm0,dword ptr [7FFF58A8C9F0]
       vbroadcastss xmm1,dword ptr [7FFF58A8C9F4]
       vbroadcastss xmm2,dword ptr [7FFF58A8C9F8]
M03_L12:
       vmovups   xmm3,[rcx]
       vmovups   xmm4,[rdx]
       vmovaps   xmm5,xmm3
       vpternlogd xmm5,xmm4,dword bcst [7FFF58A8C9FC],0A8
       vptest    xmm5,xmm5
       jne       near ptr M03_L14
       vpcmpnequb k1,xmm3,xmm4
       vpmovm2b  xmm5,k1
       vptest    xmm5,xmm5
       je        short M03_L13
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
       jne       near ptr M03_L14
M03_L13:
       add       rdx,10
       add       rcx,10
       cmp       rdx,r10
       jbe       near ptr M03_L12
       test      r8b,0F
       je        near ptr M03_L03
       vmovups   xmm3,[rax]
       vmovups   xmm4,[r10]
       vmovaps   xmm5,xmm3
       vpternlogd xmm5,xmm4,dword bcst [7FFF58A8C9FC],0A8
       vptest    xmm5,xmm5
       jne       short M03_L14
       vpcmpnequb k1,xmm3,xmm4
       vpmovm2b  xmm5,k1
       vptest    xmm5,xmm5
       je        near ptr M03_L03
       vpor      xmm3,xmm3,xmm0
       vpor      xmm4,xmm4,xmm0
       vpsubb    xmm0,xmm3,xmm1
       vpand     xmm0,xmm0,xmm5
       vpcmpnleub k1,xmm0,xmm2
       kortestw  k1,k1
       setne     r8b
       movzx     r8d,r8b
       vpcmpnequb k1,xmm3,xmm4
       kortestw  k1,k1
       setne     al
       movzx     eax,al
       or        eax,r8d
       je        near ptr M03_L03
M03_L14:
       xor       eax,eax
       vzeroupper
       ret
; Total bytes of code 1120
```
```assembly
; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       cmp       r8,8
       jb        short M04_L06
       cmp       rcx,rdx
       je        short M04_L04
       cmp       r8,10
       jae       short M04_L01
       add       r8,0FFFFFFFFFFFFFFF8
       mov       rax,[rcx]
       sub       rax,[rdx]
       mov       rcx,[rcx+r8]
       sub       rcx,[rdx+r8]
       or        rax,rcx
       sete      al
       movzx     eax,al
M04_L00:
       ret
M04_L01:
       xor       eax,eax
       add       r8,0FFFFFFFFFFFFFFF0
       je        short M04_L03
       movups    xmm0,[rcx]
       movups    xmm1,[rdx]
       pcmpeqb   xmm0,xmm1
       pmovmskb  r10d,xmm0
       cmp       r10d,0FFFF
       jne       short M04_L05
M04_L02:
       add       rax,10
       cmp       r8,rax
       ja        short M04_L10
M04_L03:
       movups    xmm0,[rcx+r8]
       movups    xmm1,[rdx+r8]
       pcmpeqb   xmm0,xmm1
       pmovmskb  eax,xmm0
       cmp       eax,0FFFF
       jne       short M04_L05
M04_L04:
       mov       eax,1
       ret
M04_L05:
       xor       eax,eax
       ret
M04_L06:
       cmp       r8,4
       jb        short M04_L07
       add       r8,0FFFFFFFFFFFFFFFC
       mov       eax,[rcx]
       sub       eax,[rdx]
       mov       ecx,[rcx+r8]
       sub       ecx,[rdx+r8]
       or        eax,ecx
       sete      al
       movzx     eax,al
       jmp       short M04_L00
M04_L07:
       xor       eax,eax
       mov       r10,r8
       and       r10,2
       je        short M04_L08
       movzx     eax,word ptr [rcx]
       movzx     r9d,word ptr [rdx]
       sub       eax,r9d
M04_L08:
       test      r8b,1
       je        short M04_L09
       movzx     ecx,byte ptr [rcx+r10]
       movzx     edx,byte ptr [rdx+r10]
       sub       ecx,edx
       or        eax,ecx
M04_L09:
       test      eax,eax
       sete      al
       movzx     eax,al
       jmp       near ptr M04_L00
M04_L10:
       movups    xmm0,[rcx+rax]
       movups    xmm1,[rdx+rax]
       pcmpeqb   xmm0,xmm1
       pmovmskb  r10d,xmm0
       cmp       r10d,0FFFF
       jne       short M04_L05
       jmp       near ptr M04_L02
; Total bytes of code 237
```
```assembly
; System.MemoryExtensions.Equals(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>, System.StringComparison)
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rsi,rdx
       mov       edi,r8d
M05_L00:
       cmp       edi,5
       ja        near ptr M05_L09
       cmp       edi,4
       jbe       short M05_L04
       mov       rcx,[rbx]
       mov       r8d,[rbx+8]
       mov       rdx,[rsi]
       mov       r10d,[rsi+8]
       cmp       r8d,r10d
       je        short M05_L02
       xor       eax,eax
M05_L01:
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M05_L02:
       test      r10d,r10d
       je        near ptr M05_L10
       cmp       r10d,8
       jl        short M05_L03
       mov       r8d,r10d
       lea       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       jmp       qword ptr [rax]
M05_L03:
       mov       r8d,r10d
       lea       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       jmp       qword ptr [rax]
M05_L04:
       mov       ecx,edi
       lea       rdx,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       edx,[rdx+rcx*4]
       lea       r8,[M05_L00]
       add       rdx,r8
       jmp       rdx
       mov       rcx,[rbx]
       mov       edx,[rbx+8]
       mov       rax,[rsi]
       mov       r8d,[rsi+8]
       cmp       edx,r8d
       jne       short M05_L08
       test      r8d,r8d
       je        short M05_L07
       mov       r8d,r8d
       add       r8,r8
       cmp       r8,0A
       je        short M05_L05
       mov       rdx,rax
       call      qword ptr [7FFFB654D908]; Precode of System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       short M05_L06
M05_L05:
       mov       rdx,[rcx]
       mov       rcx,[rcx+2]
       mov       r8,[rax]
       xor       rdx,r8
       xor       rcx,[rax+2]
       or        rcx,rdx
       sete      al
       movzx     eax,al
M05_L06:
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M05_L07:
       mov       eax,1
       jmp       short M05_L06
M05_L08:
       xor       eax,eax
       jmp       short M05_L06
M05_L09:
       mov       ecx,1B
       mov       edx,29
       call      qword ptr [7FFFB654F3B8]
       int       3
       call      qword ptr [7FFFB6550958]; Precode of System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       lea       r11,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       cmp       [rcx],ecx
       call      qword ptr [r11]
       mov       rcx,rax
       mov       r9d,edi
       and       r9d,1
       mov       rdx,rbx
       mov       r8,rsi
       cmp       [rcx],ecx
       call      qword ptr [7FFFB6550288]; Precode of System.Globalization.CompareInfo.Compare(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>, System.Globalization.CompareOptions)
       test      eax,eax
       sete      al
       movzx     eax,al
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
       call      qword ptr [7FFFB65397D0]
       mov       rcx,[rax]
       mov       r9d,edi
       and       r9d,1
       mov       rdx,rbx
       mov       r8,rsi
       cmp       [rcx],ecx
       call      qword ptr [7FFFB6550288]; Precode of System.Globalization.CompareInfo.Compare(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>, System.Globalization.CompareOptions)
       test      eax,eax
       sete      al
       movzx     eax,al
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M05_L10:
       mov       eax,1
       jmp       near ptr M05_L01
; Total bytes of code 363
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
       je        short M06_L00
       mov       rcx,rsi
       cmp       [r8],rcx
       je        short M06_L00
       mov       rdx,rax
       call      qword ptr [7FFFB6539090]; Precode of System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       mov       r8,rax
M06_L00:
       mov       rax,r8
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 88
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.StringViewExtensionsBenchmarks.Utf8_Equals_OrdinalIgnoreCase_Cyrillic()
;         => ReadOnlyUtf8StringView.FromUtf8Span(_utf8CyrillicA).Equals(_utf8CyrillicBIgnoreCase, StringComparison.OrdinalIgnoreCase);
;            ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       sub       rsp,48
       xor       eax,eax
       mov       [rsp+28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rsp+30],xmm4
       mov       [rsp+40],rax
       mov       rdx,[rcx+68]
       test      rdx,rdx
       je        short M00_L02
       lea       r8,[rdx+10]
       mov       edx,[rdx+8]
M00_L00:
       mov       rcx,[rcx+70]
       test      rcx,rcx
       je        short M00_L03
       lea       rax,[rcx+10]
       mov       ecx,[rcx+8]
M00_L01:
       mov       [rsp+38],r8
       mov       [rsp+40],edx
       mov       [rsp+28],rax
       mov       [rsp+30],ecx
       lea       rcx,[rsp+38]
       lea       rdx,[rsp+28]
       mov       r8d,5
       call      qword ptr [7FFF58E14120]; SharpFFI.Primitives.Utf8.Utf8StringViewExtensions.EqualsCore(System.ReadOnlySpan`1<Byte>, System.ReadOnlySpan`1<Byte>, System.StringComparison)
       nop
       add       rsp,48
       ret
M00_L02:
       xor       r8d,r8d
       xor       edx,edx
       jmp       short M00_L00
M00_L03:
       xor       eax,eax
       xor       ecx,ecx
       jmp       short M00_L01
; Total bytes of code 117
```
```assembly
; SharpFFI.Primitives.Utf8.Utf8StringViewExtensions.EqualsCore(System.ReadOnlySpan`1<Byte>, System.ReadOnlySpan`1<Byte>, System.StringComparison)
;         if (comparisonType == StringComparison.Ordinal)
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             return span.SequenceEqual(other);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         if ((uint)comparisonType > (uint)StringComparison.OrdinalIgnoreCase)
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             ThrowInvalidStringComparison(comparisonType);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         if (comparisonType == StringComparison.OrdinalIgnoreCase && Ascii.IsValid(span) && Ascii.IsValid(other))
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             return Ascii.EqualsIgnoreCase(span, other);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         char[]? rentedA = null;
;         ^^^^^^^^^^^^^^^^^^^^^^^
;         char[]? rentedB = null;
;         ^^^^^^^^^^^^^^^^^^^^^^^
;         var stackA = span.Length <= 256 ? stackalloc char[256] : default;
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         var stackB = other.Length <= 256 ? stackalloc char[256] : default;
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             var bufA = span.Length <= 256 ? stackA : (rentedA = ArrayPool<char>.Shared.Rent(span.Length));
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             var bufB = other.Length <= 256 ? stackB : (rentedB = ArrayPool<char>.Shared.Rent(other.Length));
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             var charsA = bufA[..Encoding.UTF8.GetChars(span, bufA)];
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;     }
;     ^
;             if (rentedA is not null) ArrayPool<char>.Shared.Return(rentedA);
;             ^^^^^^^^^^^^^^^^^^^^^^^^
;             if (rentedB is not null) ArrayPool<char>.Shared.Return(rentedB);
;             ^^^^^^^^^^^^^^^^^^^^^^^^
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
       sub       rsp,118
       lea       rbp,[rsp+40]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu32 [rbp+40],zmm4
       vmovdqu32 [rbp+80],zmm4
       vmovdqa32 [rbp+0C0],xmm4
       xor       eax,eax
       mov       [rbp+0D0],rax
       mov       rax,0CABE32CB80BF
       mov       [rbp+8],rax
       mov       ebx,r8d
       mov       rsi,[rdx]
       mov       edi,[rdx+8]
       mov       r14,[rcx]
       mov       r15d,[rcx+8]
       cmp       ebx,4
       je        near ptr M01_L20
       cmp       ebx,5
       ja        near ptr M01_L26
       cmp       ebx,5
       jne       short M01_L00
       mov       rcx,r14
       mov       edx,r15d
       call      qword ptr [7FFF58E141F8]; System.Text.Ascii.IsValidCore[[System.Byte, System.Private.CoreLib]](Byte ByRef, Int32)
       test      eax,eax
       jne       near ptr M01_L27
M01_L00:
       xor       ecx,ecx
       mov       [rbp+38],rcx
       mov       [rbp+30],rcx
       cmp       r15d,100
       jg        near ptr M01_L29
       test      [rsp],esp
       sub       rsp,200
       lea       rcx,[rsp+40]
       vxorps    ymm0,ymm0,ymm0
       vmovdqu32 [rcx],zmm0
       vmovdqu32 [rcx+40],zmm0
       vmovdqu32 [rcx+80],zmm0
       vmovdqu32 [rcx+0C0],zmm0
       vmovdqu32 [rcx+100],zmm0
       vmovdqu32 [rcx+140],zmm0
       vmovdqu32 [rcx+180],zmm0
       vmovdqu32 [rcx+1C0],zmm0
       mov       r13,rcx
       mov       r12d,100
M01_L01:
       cmp       edi,100
       jg        near ptr M01_L30
       test      [rsp],esp
       sub       rsp,200
       lea       rcx,[rsp+40]
       vxorps    ymm0,ymm0,ymm0
       vmovdqu32 [rcx],zmm0
       vmovdqu32 [rcx+40],zmm0
       vmovdqu32 [rcx+80],zmm0
       vmovdqu32 [rcx+0C0],zmm0
       vmovdqu32 [rcx+100],zmm0
       vmovdqu32 [rcx+140],zmm0
       vmovdqu32 [rcx+180],zmm0
       vmovdqu32 [rcx+1C0],zmm0
       mov       rax,rcx
       mov       r8d,100
M01_L02:
       cmp       r15d,100
       jg        near ptr M01_L07
M01_L03:
       cmp       edi,100
       jg        near ptr M01_L10
       mov       [rbp+18],rax
       mov       [rbp+90],r8d
M01_L04:
       mov       rcx,16330C00108
       mov       r10,[rcx]
       mov       [rbp+10],r10
       mov       [rbp+28],r10
       mov       [rbp+0D0],r14
       mov       [rbp+0C8],r13
       mov       r9,r13
       mov       [rbp+88],r9
       lea       rcx,[rbp+0C0]
       mov       [rsp+20],rcx
       lea       rcx,[rbp+0B8]
       mov       [rsp+28],rcx
       mov       rcx,r14
       mov       edx,r15d
       mov       r8,r9
       mov       r9d,r12d
       call      qword ptr [7FFF58BF4E70]; System.Text.Unicode.Utf8Utility.TranscodeToUtf16(Byte*, Int32, Char*, Int32, Byte* ByRef, Char* ByRef)
       mov       ecx,[rbp+0C0]
       sub       ecx,r14d
       mov       rax,[rbp+0B8]
       mov       r9,[rbp+88]
       sub       rax,r9
       mov       r10,rax
       shr       r10,3F
       add       rax,r10
       sar       rax,1
       cmp       ecx,r15d
       jne       near ptr M01_L13
       mov       r15d,eax
M01_L05:
       xor       ecx,ecx
       mov       [rbp+0D0],rcx
       mov       [rbp+0C8],rcx
       cmp       r15d,r12d
       ja        near ptr M01_L15
       mov       r14,[rbp+10]
       mov       [rbp+0B0],rsi
       mov       r12,[rbp+18]
       mov       [rbp+0A8],r12
       mov       rax,r12
       mov       [rbp+80],rax
       lea       rcx,[rbp+0A0]
       mov       [rsp+20],rcx
       lea       rcx,[rbp+98]
       mov       [rsp+28],rcx
       mov       rcx,rsi
       mov       edx,edi
       mov       r8,rax
       mov       r9d,[rbp+90]
       call      qword ptr [7FFF58BF4E70]; System.Text.Unicode.Utf8Utility.TranscodeToUtf16(Byte*, Int32, Char*, Int32, Byte* ByRef, Char* ByRef)
       mov       ecx,[rbp+0A0]
       sub       ecx,esi
       mov       rax,[rbp+98]
       mov       r9,[rbp+80]
       sub       rax,r9
       mov       r10,rax
       shr       r10,3F
       add       rax,r10
       sar       rax,1
       cmp       ecx,edi
       jne       near ptr M01_L14
M01_L06:
       xor       ecx,ecx
       mov       [rbp+0B0],rcx
       mov       [rbp+0A8],rcx
       cmp       eax,[rbp+90]
       ja        near ptr M01_L15
       mov       [rbp+70],r13
       mov       [rbp+78],r15d
       mov       [rbp+60],r12
       mov       [rbp+68],eax
       lea       rcx,[rbp+70]
       lea       rdx,[rbp+60]
       mov       r8d,ebx
       call      qword ptr [7FFF58BFFA80]; System.MemoryExtensions.Equals(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>, System.StringComparison)
       mov       ebx,eax
       jmp       near ptr M01_L16
M01_L07:
       mov       [rbp+20],rax
       mov       [rbp+94],r8d
       mov       rcx,16330C002B0
       mov       rcx,[rcx]
       mov       edx,r15d
       call      qword ptr [7FFF58C19838]; Precode of System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Rent(Int32)
       mov       [rbp+38],rax
       test      rax,rax
       je        short M01_L09
       lea       r13,[rax+10]
       mov       r12d,[rax+8]
M01_L08:
       mov       rax,[rbp+20]
       mov       r8d,[rbp+94]
       jmp       near ptr M01_L03
M01_L09:
       xor       r13d,r13d
       xor       r12d,r12d
       jmp       short M01_L08
M01_L10:
       mov       rcx,16330C002B0
       mov       rcx,[rcx]
       mov       edx,edi
       call      qword ptr [7FFF58C19838]; Precode of System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Rent(Int32)
       mov       [rbp+30],rax
       test      rax,rax
       jne       short M01_L11
       xor       ecx,ecx
       xor       r8d,r8d
       jmp       short M01_L12
M01_L11:
       lea       rcx,[rax+10]
       mov       r8d,[rax+8]
M01_L12:
       mov       [rbp+18],rcx
       mov       [rbp+90],r8d
       jmp       near ptr M01_L04
M01_L13:
       mov       [rsp+20],r12d
       mov       [rsp+28],ecx
       mov       [rsp+30],eax
       mov       dword ptr [rsp+38],1
       mov       rcx,[rbp+28]
       mov       rdx,r14
       mov       r8d,r15d
       call      qword ptr [7FFF58E169B8]
       mov       r15d,eax
       jmp       near ptr M01_L05
M01_L14:
       mov       r10d,[rbp+90]
       mov       [rsp+20],r10d
       mov       [rsp+28],ecx
       mov       [rsp+30],eax
       mov       dword ptr [rsp+38],1
       mov       rcx,r14
       mov       rdx,rsi
       mov       r8d,edi
       call      qword ptr [7FFF58E169B8]
       jmp       near ptr M01_L06
M01_L15:
       call      qword ptr [7FFF58BF7D50]
       int       3
M01_L16:
       cmp       qword ptr [rbp+38],0
       jne       near ptr M01_L31
M01_L17:
       cmp       qword ptr [rbp+30],0
       jne       near ptr M01_L32
M01_L18:
       mov       eax,ebx
       mov       r8,0CABE32CB80BF
       cmp       [rbp+8],r8
       je        short M01_L19
       call      CORINFO_HELP_FAIL_FAST
M01_L19:
       nop
       lea       rsp,[rbp+0D8]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L20:
       cmp       r15d,edi
       jne       short M01_L23
       mov       r8d,edi
       cmp       r8,4
       jne       short M01_L21
       mov       eax,[r14]
       cmp       eax,[rsi]
       sete      al
       movzx     eax,al
       jmp       short M01_L22
M01_L21:
       mov       rcx,r14
       mov       rdx,rsi
       call      qword ptr [7FFF58A2C330]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
M01_L22:
       jmp       short M01_L24
M01_L23:
       xor       eax,eax
M01_L24:
       mov       r8,0CABE32CB80BF
       cmp       [rbp+8],r8
       je        short M01_L25
       call      CORINFO_HELP_FAIL_FAST
M01_L25:
       nop
       lea       rsp,[rbp+0D8]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L26:
       mov       ecx,ebx
       call      qword ptr [7FFF58E14150]
       int       3
M01_L27:
       mov       rcx,rsi
       mov       edx,edi
       call      qword ptr [7FFF58E141F8]; System.Text.Ascii.IsValidCore[[System.Byte, System.Private.CoreLib]](Byte ByRef, Int32)
       test      eax,eax
       je        near ptr M01_L00
       mov       [rbp+50],r14
       mov       [rbp+58],r15d
       mov       [rbp+40],rsi
       mov       [rbp+48],edi
       lea       rcx,[rbp+50]
       lea       rdx,[rbp+40]
       call      qword ptr [7FFF58E14180]
       mov       r8,0CABE32CB80BF
       cmp       [rbp+8],r8
       je        short M01_L28
       call      CORINFO_HELP_FAIL_FAST
M01_L28:
       nop
       lea       rsp,[rbp+0D8]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L29:
       xor       r13d,r13d
       xor       r12d,r12d
       jmp       near ptr M01_L01
M01_L30:
       xor       eax,eax
       mov       [rbp+20],rax
       xor       r8d,r8d
       mov       [rbp+94],r8d
       mov       rax,[rbp+20]
       mov       r8d,[rbp+94]
       jmp       near ptr M01_L02
M01_L31:
       mov       rcx,16330C002B0
       mov       rcx,[rcx]
       mov       rdx,[rbp+38]
       xor       r8d,r8d
       call      qword ptr [7FFF58C19840]; Precode of System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Return(Char[], Boolean)
       jmp       near ptr M01_L17
M01_L32:
       mov       rcx,16330C002B0
       mov       rcx,[rcx]
       mov       rdx,[rbp+30]
       xor       r8d,r8d
       call      qword ptr [7FFF58C19840]; Precode of System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Return(Char[], Boolean)
       jmp       near ptr M01_L18
       sub       rsp,48
       cmp       qword ptr [rbp+38],0
       je        short M01_L33
       mov       rcx,16330C002B0
       mov       rcx,[rcx]
       mov       rdx,[rbp+38]
       xor       r8d,r8d
       call      qword ptr [7FFF58C19840]; Precode of System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Return(Char[], Boolean)
M01_L33:
       cmp       qword ptr [rbp+30],0
       je        short M01_L34
       mov       rcx,16330C002B0
       mov       rcx,[rcx]
       mov       rdx,[rbp+30]
       xor       r8d,r8d
       call      qword ptr [7FFF58C19840]; Precode of System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Return(Char[], Boolean)
M01_L34:
       nop
       add       rsp,48
       ret
; Total bytes of code 1387
```
```assembly
; System.Text.Ascii.IsValidCore[[System.Byte, System.Private.CoreLib]](Byte ByRef, Int32)
       cmp       edx,10
       jl        short M02_L01
       mov       eax,edx
       add       rax,rcx
       cmp       edx,20
       jle       near ptr M02_L06
       cmp       edx,40
       jle       near ptr M02_L07
       cmp       edx,80
       jle       near ptr M02_L11
       vmovups   ymm0,[rcx]
       vmovups   ymm1,[rcx+20]
       vpternlogd ymm0,ymm1,[rcx+40],0FE
       vpor      ymm0,ymm0,[rcx+60]
       vptest    ymm0,ymmword ptr [7FFF58AA0F80]
       je        near ptr M02_L08
M02_L00:
       xor       eax,eax
       vzeroupper
       ret
M02_L01:
       movsxd    rax,edx
       cmp       rax,8
       jge       short M02_L05
       cmp       edx,4
       jl        short M02_L02
       mov       eax,[rcx]
       add       edx,0FFFFFFFC
       movsxd    rdx,edx
       or        eax,[rcx+rdx]
       test      eax,80808080
       sete      dl
       movzx     edx,dl
       jmp       near ptr M02_L12
M02_L02:
       xor       eax,eax
       jmp       short M02_L04
M02_L03:
       cmp       byte ptr [rcx+rax],7F
       ja        short M02_L00
       inc       rax
M02_L04:
       mov       r8d,edx
       cmp       rax,r8
       jb        short M02_L03
       mov       eax,1
       vzeroupper
       ret
M02_L05:
       mov       rax,[rcx]
       movsxd    rdx,edx
       or        rax,[rcx+rdx-8]
       mov       rcx,8080808080808080
       test      rcx,rax
       sete      dl
       movzx     edx,dl
       jmp       near ptr M02_L12
M02_L06:
       vmovups   xmm0,[rcx]
       vmovups   xmm1,[rax-10]
       vpternlogd xmm0,xmm1,dword bcst [7FFF58AA0F80],0A8
       vptest    xmm0,xmm0
       sete      dl
       movzx     edx,dl
       jmp       near ptr M02_L12
M02_L07:
       vmovups   ymm0,[rcx]
       vmovups   ymm1,[rax-20]
       vpternlogd ymm0,ymm1,dword bcst [7FFF58AA0F80],0A8
       vptest    ymm0,ymm0
       sete      dl
       movzx     edx,dl
       jmp       short M02_L12
M02_L08:
       mov       r8,rcx
       and       r8,1F
       neg       r8
       add       r8,80
       mov       edx,edx
       add       rdx,0FFFFFFFFFFFFFF80
       jmp       short M02_L10
M02_L09:
       lea       r10,[rcx+r8]
       vmovups   ymm0,[r10]
       vmovups   ymm1,[r10+20]
       vpternlogd ymm0,ymm1,[r10+40],0FE
       vpor      ymm0,ymm0,[r10+60]
       vptest    ymm0,ymmword ptr [7FFF58AA0F80]
       jne       near ptr M02_L00
       add       r8,80
M02_L10:
       cmp       r8,rdx
       jb        short M02_L09
       add       rcx,rdx
M02_L11:
       vmovups   ymm0,[rcx]
       vmovups   ymm1,[rcx+20]
       vpternlogd ymm0,ymm1,[rax-40],0FE
       vpor      ymm0,ymm0,[rax-20]
       vptest    ymm0,ymmword ptr [7FFF58AA0F80]
       sete      dl
       movzx     edx,dl
M02_L12:
       movzx     eax,dl
       vzeroupper
       ret
; Total bytes of code 386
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
       jb        near ptr M03_L02
       cmp       rax,40
       jb        near ptr M03_L35
       lea       r11,[rax-40]
       vmovups   zmm0,[rcx]
       vbroadcastss zmm1,dword ptr [7FFF58A9E720]
       vptestmd  k1,zmm0,zmm1
       kortestw  k1,k1
       jne       near ptr M03_L02
       vmovaps   zmm2,zmm0
       vpmovzxbw zmm2,ymm2
       vextracti32x8 ymm0,zmm0,1
       vpmovzxbw zmm0,ymm0
       vmovups   [r8],zmm2
       vmovups   [r8+40],zmm0
       lea       rbx,[r8+80]
       test      bl,1
       jne       near ptr M03_L15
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
       jb        near ptr M03_L16
       lea       r11,[r10+rax-4]
M03_L03:
       mov       ebx,[rcx+r10]
       test      ebx,80808080
       je        near ptr M03_L43
M03_L04:
       movzx     eax,bl
       test      al,80
       je        near ptr M03_L46
M03_L05:
       add       rcx,r10
       lea       r8,[r8+r10*2]
       cmp       r10d,edx
       je        near ptr M03_L47
       sub       edx,r10d
       sub       r9d,r10d
       cmp       edx,4
       jl        near ptr M03_L62
       mov       edx,edx
       lea       rdx,[rcx+rdx-4]
M03_L06:
       mov       eax,[rcx]
M03_L07:
       test      eax,80808080
       je        near ptr M03_L48
M03_L08:
       test      al,80
       jne       short M03_L12
       cmp       r9d,3
       jl        near ptr M03_L18
       mov       r10d,1
       movzx     r11d,al
       mov       [r8],r11w
       test      eax,8000
       je        near ptr M03_L17
M03_L09:
       add       rcx,r10
       lea       r8,[r8+r10*2]
       sub       r9d,r10d
M03_L10:
       cmp       rcx,rdx
       ja        near ptr M03_L27
M03_L11:
       mov       eax,[rcx]
M03_L12:
       lea       r10d,[rax-80C0]
       test      r10d,0C0E0
       jne       near ptr M03_L22
       cmp       al,0C2
       jb        near ptr M03_L34
       mov       r10d,eax
       and       r10d,0C0FF0000
       add       r10d,7F3E0000
       cmp       r10d,1D0000
       ja        short M03_L14
M03_L13:
       cmp       r9d,2
       jl        near ptr M03_L27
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
       ja        near ptr M03_L27
       mov       eax,[rcx]
       mov       r10d,eax
       and       r10d,0C0FF
       add       r10d,0FFFF7F3E
       cmp       r10d,1D
       ja        near ptr M03_L07
       mov       r10d,eax
       and       r10d,0C0FF0000
       add       r10d,7F3E0000
       cmp       r10d,1D0000
       jbe       short M03_L13
M03_L14:
       mov       r10d,eax
       shr       r10d,8
       movzx     r10d,r10b
       movzx     r11d,al
       shl       r11d,6
       lea       r10d,[r10+r11-3080]
       test      eax,800000
       jne       near ptr M03_L21
       test      eax,eax
       jge       near ptr M03_L31
       cmp       r9d,2
       jl        near ptr M03_L27
       mov       [r8],r10w
       shr       eax,10
       movzx     r10d,al
       mov       [r8+2],r10w
       add       rcx,3
       add       r8,4
       add       r9d,0FFFFFFFE
       cmp       rdx,rcx
       jb        near ptr M03_L27
       jmp       near ptr M03_L11
M03_L15:
       mov       r10d,40
       jmp       near ptr M03_L00
M03_L16:
       test      al,2
       je        near ptr M03_L45
       movzx     ebx,word ptr [rcx+r10]
       test      ebx,80808080
       jne       near ptr M03_L04
       jmp       near ptr M03_L44
M03_L17:
       mov       r10d,2
       mov       r11d,eax
       shr       r11d,8
       movzx     ebx,r11b
       mov       [r8+2],bx
       test      eax,800000
       jne       near ptr M03_L09
       mov       r10d,3
       shr       r11d,8
       movzx     eax,r11b
       mov       [r8+4],ax
       jmp       near ptr M03_L09
M03_L18:
       test      r9d,r9d
       je        short M03_L19
       inc       rcx
       mov       r10,r8
       lea       r8,[r10+2]
       movzx     r11d,al
       mov       [r10],r11w
       dec       r9d
       test      eax,8000
       jne       near ptr M03_L10
       test      r9d,r9d
       je        short M03_L19
       inc       rcx
       mov       r9d,eax
       shr       r9d,8
       mov       r10,r8
       lea       r8,[r10+2]
       movzx     r9d,r9b
       mov       [r10],r9w
       test      eax,800000
       jne       short M03_L20
M03_L19:
       mov       eax,1
       jmp       near ptr M03_L29
M03_L20:
       xor       r9d,r9d
       jmp       near ptr M03_L10
M03_L21:
       test      r9d,r9d
       je        near ptr M03_L27
       mov       [r8],r10w
       add       rcx,2
       add       r8,2
       dec       r9d
       cmp       rdx,rcx
       jb        near ptr M03_L27
       mov       eax,[rcx]
M03_L22:
       lea       r10d,[rax-8080E0]
       test      r10d,0C0C0F0
       jne       near ptr M03_L33
M03_L23:
       test      eax,200F
       je        near ptr M03_L34
       lea       r10d,[rax-200D]
       test      r10d,200F
       je        near ptr M03_L34
       test      r9d,r9d
       je        short M03_L19
       lea       r10d,[rax+20000000]
       test      r10d,0F0000000
       je        near ptr M03_L54
M03_L24:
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
M03_L25:
       test      eax,eax
       jge       short M03_L30
M03_L26:
       cmp       rcx,rdx
       jbe       near ptr M03_L55
M03_L27:
       sub       edx,ecx
       add       edx,4
       test      edx,edx
       jg        near ptr M03_L58
M03_L28:
       xor       eax,eax
M03_L29:
       mov       rdx,[rsp+38]
       mov       [rdx],rcx
       mov       r10,[rsp+40]
       mov       [r10],r8
       vzeroupper
       pop       rbx
       pop       rsi
       ret
M03_L30:
       test      r9d,r9d
       je        near ptr M03_L19
       shr       eax,18
       mov       [r8],ax
       inc       rcx
       add       r8,2
       dec       r9d
       jmp       short M03_L26
M03_L31:
       cmp       r9d,3
       jl        short M03_L27
       mov       [r8],r10w
       shr       eax,10
       movzx     r10d,al
       mov       [r8+2],r10w
       shr       eax,8
       mov       [r8+4],ax
       add       rcx,4
       add       r8,6
       add       r9d,0FFFFFFFD
M03_L32:
       cmp       rcx,rdx
       jbe       near ptr M03_L06
       jmp       short M03_L27
M03_L33:
       lea       r10d,[rax+7F7F7F10]
       test      r10d,0C0C0C0F8
       je        near ptr M03_L57
M03_L34:
       mov       eax,3
       jmp       near ptr M03_L29
M03_L35:
       cmp       rax,20
       jb        near ptr M03_L39
       lea       r11,[rax-20]
       vmovups   ymm0,[rcx]
       vptest    ymm0,ymmword ptr [7FFF58A9E740]
       jne       near ptr M03_L02
       vmovaps   ymm1,ymm0
       vpmovzxbw ymm1,xmm1
       vextracti128 xmm0,ymm0,1
       vpmovzxbw ymm0,xmm0
       vmovups   [r8],ymm1
       vmovups   [r8+20],ymm0
       lea       rbx,[r8+40]
       test      bl,1
       jne       short M03_L36
       and       rbx,0FFFFFFFFFFFFFFE0
       mov       r10,rbx
       sub       r10,r8
       shr       r10,1
       jmp       short M03_L38
M03_L36:
       mov       r10d,20
       cmp       r10,r11
       ja        near ptr M03_L02
M03_L37:
       vmovups   ymm0,[rcx+r10]
       vptest    ymm0,ymmword ptr [7FFF58A9E740]
       jne       near ptr M03_L02
       vmovaps   ymm1,ymm0
       vpmovzxbw ymm1,xmm1
       vextracti128 xmm0,ymm0,1
       vpmovzxbw ymm0,xmm0
       vmovups   [rbx],ymm1
       vmovups   [rbx+20],ymm0
       add       r10,20
       add       rbx,40
M03_L38:
       cmp       r10,r11
       jbe       short M03_L37
       jmp       near ptr M03_L02
M03_L39:
       lea       r11,[rax-10]
       vmovups   xmm0,[rcx]
       vptest    xmm0,xmmword ptr [7FFF58A9E740]
       jne       near ptr M03_L02
       vpmovzxbw xmm1,xmm0
       vpsrldq   xmm0,xmm0,8
       vpmovzxbw xmm0,xmm0
       vmovups   [r8],xmm1
       vmovups   [r8+10],xmm0
       lea       rbx,[r8+20]
       test      bl,1
       jne       short M03_L40
       and       rbx,0FFFFFFFFFFFFFFF0
       mov       r10,rbx
       sub       r10,r8
       shr       r10,1
       jmp       short M03_L42
M03_L40:
       mov       r10d,10
       cmp       r10,r11
       ja        near ptr M03_L02
M03_L41:
       vmovups   xmm0,[rcx+r10]
       vptest    xmm0,xmmword ptr [7FFF58A9E740]
       jne       near ptr M03_L02
       vpmovzxbw xmm1,xmm0
       vpsrldq   xmm0,xmm0,8
       vpmovzxbw xmm0,xmm0
       vmovups   [rbx],xmm1
       vmovups   [rbx+10],xmm0
       add       r10,10
       add       rbx,20
M03_L42:
       cmp       r10,r11
       jbe       short M03_L41
       jmp       near ptr M03_L02
M03_L43:
       lea       rsi,[r8+r10*2]
       vmovd     xmm0,ebx
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [rsi],xmm0
       add       r10,4
       cmp       r10,r11
       jbe       near ptr M03_L03
       jmp       near ptr M03_L16
M03_L44:
       movzx     r11d,bl
       mov       [r8+r10*2],r11w
       mov       r11d,ebx
       shr       r11d,8
       mov       [r8+r10*2+2],r11w
       add       r10,2
M03_L45:
       test      al,1
       je        near ptr M03_L05
       movzx     ebx,byte ptr [rcx+r10]
       test      bl,80
       jne       near ptr M03_L05
       mov       [r8+r10*2],bx
       inc       r10
       jmp       near ptr M03_L05
M03_L46:
       movzx     eax,bl
       mov       [r8+r10*2],ax
       inc       r10
       shr       ebx,8
       jmp       near ptr M03_L04
M03_L47:
       mov       rdx,[rsp+38]
       mov       [rdx],rcx
       mov       r10,[rsp+40]
       mov       [r10],r8
       xor       eax,eax
       vzeroupper
       pop       rbx
       pop       rsi
       ret
M03_L48:
       cmp       r9d,4
       jl        near ptr M03_L27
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
       jbe       short M03_L49
       mov       r10d,r9d
M03_L49:
       shr       r10d,3
       xor       r11d,r11d
       jmp       short M03_L51
M03_L50:
       mov       eax,[rcx]
       mov       ebx,[rcx+4]
       mov       esi,eax
       or        esi,ebx
       test      esi,80808080
       jne       short M03_L52
       add       rcx,8
       vmovd     xmm0,eax
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       vmovd     xmm0,ebx
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8+8],xmm0
       add       r8,10
       inc       r11d
M03_L51:
       cmp       r11d,r10d
       jb        short M03_L50
       jmp       near ptr M03_L56
M03_L52:
       test      eax,80808080
       jne       short M03_L53
       vmovd     xmm0,eax
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       mov       eax,ebx
       add       rcx,4
       add       r8,8
       add       r9d,0FFFFFFFC
M03_L53:
       shl       r11d,3
       sub       r9d,r11d
       jmp       near ptr M03_L08
M03_L54:
       cmp       r9d,1
       jle       near ptr M03_L24
       mov       r10,rdx
       sub       r10,rcx
       cmp       r10,3
       jl        near ptr M03_L24
       mov       r10d,[rcx+3]
       lea       r11d,[r10-8080E0]
       test      r11d,0C0C0F0
       jne       near ptr M03_L24
       test      r10d,200F
       je        near ptr M03_L24
       lea       r11d,[r10-200D]
       test      r11d,200F
       je        near ptr M03_L24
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
       jmp       near ptr M03_L25
M03_L55:
       mov       eax,[rcx]
       lea       r10d,[rax-8080E0]
       test      r10d,0C0C0F0
       je        near ptr M03_L23
       jmp       near ptr M03_L07
M03_L56:
       lea       eax,[r11*8]
       sub       r9d,eax
       jmp       near ptr M03_L32
M03_L57:
       movzx     r10d,ax
       ror       r10d,8
       add       r10d,0FFFFF70
       cmp       r10d,3FFFFFF
       ja        near ptr M03_L34
       cmp       r9d,2
       jl        near ptr M03_L19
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
       jmp       near ptr M03_L32
M03_L58:
       movzx     eax,byte ptr [rcx]
       cmp       eax,7F
       ja        short M03_L60
       test      r9d,r9d
       je        near ptr M03_L19
       mov       [r8],ax
       inc       rcx
       add       r8,2
       dec       edx
M03_L59:
       dec       r9d
       jmp       near ptr M03_L62
M03_L60:
       add       eax,0FFFFFF3E
       cmp       al,1D
       ja        short M03_L61
       cmp       edx,2
       jl        near ptr M03_L65
       movzx     r10d,byte ptr [rcx+1]
       lea       r11d,[r10-80]
       movzx     r11d,r11b
       cmp       r11d,3F
       jg        near ptr M03_L34
       test      r9d,r9d
       je        near ptr M03_L19
       shl       eax,6
       add       eax,r10d
       mov       [r8],ax
       add       rcx,2
       add       r8,2
       add       edx,0FFFFFFFE
       jmp       short M03_L59
M03_L61:
       cmp       al,2D
       ja        near ptr M03_L64
       cmp       edx,3
       jl        near ptr M03_L63
       movzx     r10d,byte ptr [rcx+1]
       movzx     r11d,byte ptr [rcx+2]
       lea       ebx,[r10-80]
       movzx     ebx,bl
       cmp       ebx,3F
       jg        near ptr M03_L34
       lea       ebx,[r11-80]
       movzx     ebx,bl
       cmp       ebx,3F
       jg        near ptr M03_L34
       shl       eax,0C
       shl       r10d,6
       add       eax,r10d
       cmp       eax,20800
       jb        near ptr M03_L34
       add       eax,0FFFD2800
       cmp       eax,800
       jb        near ptr M03_L34
       test      r9d,r9d
       je        near ptr M03_L19
       add       r11d,eax
       add       r11d,0D780
       mov       [r8],r11w
       add       rcx,3
       add       r8,2
       add       edx,0FFFFFFFD
       jmp       near ptr M03_L59
M03_L62:
       test      edx,edx
       jg        near ptr M03_L58
       jmp       near ptr M03_L28
M03_L63:
       cmp       edx,2
       jl        near ptr M03_L65
       movzx     edx,byte ptr [rcx+1]
       lea       r10d,[rdx-80]
       movzx     r10d,r10b
       cmp       r10d,3F
       jg        near ptr M03_L34
       shl       eax,6
       add       eax,edx
       cmp       eax,820
       jb        near ptr M03_L34
       add       eax,0FFFFF4A0
       cmp       eax,1F
       ja        short M03_L65
       jmp       near ptr M03_L34
M03_L64:
       cmp       al,32
       ja        near ptr M03_L34
       cmp       edx,2
       jl        short M03_L65
       movzx     r10d,byte ptr [rcx+1]
       lea       r9d,[r10-80]
       movzx     r9d,r9b
       cmp       r9d,3F
       jg        near ptr M03_L34
       shl       eax,6
       lea       eax,[rax+r10-0C10]
       cmp       eax,0FF
       ja        near ptr M03_L34
       cmp       edx,3
       jl        short M03_L65
       movzx     eax,byte ptr [rcx+2]
       add       eax,0FFFFFF80
       movzx     eax,al
       cmp       eax,3F
       jg        near ptr M03_L34
       cmp       edx,4
       jl        short M03_L65
       movzx     eax,byte ptr [rcx+3]
       add       eax,0FFFFFF80
       movzx     eax,al
       cmp       eax,3F
       jle       near ptr M03_L19
       jmp       near ptr M03_L34
M03_L65:
       mov       eax,2
       jmp       near ptr M03_L29
; Total bytes of code 2604
```
```assembly
; System.MemoryExtensions.Equals(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>, System.StringComparison)
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rsi,rdx
       mov       edi,r8d
M04_L00:
       cmp       edi,5
       ja        near ptr M04_L06
       cmp       edi,4
       jbe       near ptr M04_L07
       mov       rcx,[rbx]
       mov       edx,[rbx+8]
       mov       rax,[rsi]
       mov       r8d,[rsi+8]
       cmp       edx,r8d
       je        short M04_L02
       xor       eax,eax
M04_L01:
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M04_L02:
       test      r8d,r8d
       je        near ptr M04_L12
       cmp       r8d,8
       jl        short M04_L05
       cmp       r8d,20
       jge       short M04_L04
       cmp       r8d,10
       jl        short M04_L03
       mov       rdx,rax
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       jmp       qword ptr [7FFF58E16AD8]
M04_L03:
       mov       rdx,rax
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       jmp       qword ptr [7FFF58E14210]; System.Globalization.Ordinal.EqualsIgnoreCase_Vector[[System.Runtime.Intrinsics.Vector128`1[[System.UInt16, System.Private.CoreLib]], System.Private.CoreLib]](Char ByRef, Char ByRef, Int32)
M04_L04:
       mov       rdx,rax
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       jmp       qword ptr [7FFF58E16AC0]; System.Globalization.Ordinal.EqualsIgnoreCase_Vector[[System.Runtime.Intrinsics.Vector512`1[[System.UInt16, System.Private.CoreLib]], System.Private.CoreLib]](Char ByRef, Char ByRef, Int32)
M04_L05:
       mov       rdx,rax
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       jmp       qword ptr [7FFF58E16B08]
M04_L06:
       mov       ecx,1B
       mov       edx,29
       call      qword ptr [7FFF58E16AF0]
       int       3
M04_L07:
       mov       ecx,edi
       lea       rdx,[7FFF58A9EE18]
       mov       edx,[rdx+rcx*4]
       lea       r8,[M04_L00]
       add       rdx,r8
       jmp       rdx
       call      qword ptr [7FFF58A2D308]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rcx,rax
       mov       r9d,edi
       and       r9d,1
       mov       rdx,rbx
       mov       r8,rsi
       cmp       [rcx],ecx
       call      qword ptr [7FFF58CFF0A8]; System.Globalization.CompareInfo.Compare(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>, System.Globalization.CompareOptions)
       test      eax,eax
       sete      al
       movzx     eax,al
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
       mov       rcx,offset MT_System.Globalization.CompareInfo
       call      qword ptr [7FFF58A25728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,16330C01378
       mov       rcx,[rcx]
       mov       r9d,edi
       and       r9d,1
       mov       rdx,rbx
       mov       r8,rsi
       cmp       [rcx],ecx
       call      qword ptr [7FFF58CFF0A8]; System.Globalization.CompareInfo.Compare(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>, System.Globalization.CompareOptions)
       test      eax,eax
       sete      al
       movzx     eax,al
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
       mov       rcx,[rbx]
       mov       edx,[rbx+8]
       mov       rax,[rsi]
       mov       r8d,[rsi+8]
       cmp       edx,r8d
       je        short M04_L08
       xor       eax,eax
       jmp       short M04_L11
M04_L08:
       test      r8d,r8d
       jne       short M04_L09
       mov       eax,1
       jmp       short M04_L11
M04_L09:
       mov       r8d,r8d
       add       r8,r8
       cmp       r8,0A
       jne       short M04_L10
       mov       rdx,[rcx]
       mov       rcx,[rcx+2]
       mov       r8,[rax]
       xor       rdx,r8
       xor       rcx,[rax+2]
       or        rcx,rdx
       sete      al
       movzx     eax,al
       jmp       short M04_L11
M04_L10:
       mov       rdx,rax
       call      qword ptr [7FFF58A2C330]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
M04_L11:
       nop
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M04_L12:
       mov       eax,1
       jmp       near ptr M04_L01
; Total bytes of code 421
```
```assembly
; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       cmp       r8,8
       jb        short M05_L06
       cmp       rcx,rdx
       je        short M05_L04
       cmp       r8,10
       jae       short M05_L01
       add       r8,0FFFFFFFFFFFFFFF8
       mov       rax,[rcx]
       sub       rax,[rdx]
       mov       rcx,[rcx+r8]
       sub       rcx,[rdx+r8]
       or        rax,rcx
       sete      al
       movzx     eax,al
M05_L00:
       ret
M05_L01:
       xor       eax,eax
       add       r8,0FFFFFFFFFFFFFFF0
       je        short M05_L03
       movups    xmm0,[rcx]
       movups    xmm1,[rdx]
       pcmpeqb   xmm0,xmm1
       pmovmskb  r10d,xmm0
       cmp       r10d,0FFFF
       jne       short M05_L05
M05_L02:
       add       rax,10
       cmp       r8,rax
       ja        short M05_L10
M05_L03:
       movups    xmm0,[rcx+r8]
       movups    xmm1,[rdx+r8]
       pcmpeqb   xmm0,xmm1
       pmovmskb  eax,xmm0
       cmp       eax,0FFFF
       jne       short M05_L05
M05_L04:
       mov       eax,1
       ret
M05_L05:
       xor       eax,eax
       ret
M05_L06:
       cmp       r8,4
       jb        short M05_L07
       add       r8,0FFFFFFFFFFFFFFFC
       mov       eax,[rcx]
       sub       eax,[rdx]
       mov       ecx,[rcx+r8]
       sub       ecx,[rdx+r8]
       or        eax,ecx
       sete      al
       movzx     eax,al
       jmp       short M05_L00
M05_L07:
       xor       eax,eax
       mov       r10,r8
       and       r10,2
       je        short M05_L08
       movzx     eax,word ptr [rcx]
       movzx     r9d,word ptr [rdx]
       sub       eax,r9d
M05_L08:
       test      r8b,1
       je        short M05_L09
       movzx     ecx,byte ptr [rcx+r10]
       movzx     edx,byte ptr [rdx+r10]
       sub       ecx,edx
       or        eax,ecx
M05_L09:
       test      eax,eax
       sete      al
       movzx     eax,al
       jmp       near ptr M05_L00
M05_L10:
       movups    xmm0,[rcx+rax]
       movups    xmm1,[rdx+rax]
       pcmpeqb   xmm0,xmm1
       pmovmskb  r10d,xmm0
       cmp       r10d,0FFFF
       jne       short M05_L05
       jmp       near ptr M05_L02
; Total bytes of code 237
```
```assembly
; System.Globalization.Ordinal.EqualsIgnoreCase_Vector[[System.Runtime.Intrinsics.Vector128`1[[System.UInt16, System.Private.CoreLib]], System.Private.CoreLib]](Char ByRef, Char ByRef, Int32)
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,1C0
       vmovaps   [rsp+1B0],xmm6
       vmovaps   [rsp+1A0],xmm7
       vmovaps   [rsp+190],xmm8
       vmovaps   [rsp+180],xmm9
       vmovaps   [rsp+170],xmm10
       vmovaps   [rsp+160],xmm11
       mov       rbx,rcx
       mov       rsi,rdx
       movsxd    rdi,r8d
       lea       rbp,[rdi-8]
       xor       r14d,r14d
       vbroadcastss xmm6,dword ptr [7FFF58A9C940]
       vbroadcastss xmm7,dword ptr [7FFF58A9C944]
       vbroadcastss xmm8,dword ptr [7FFF58A9C948]
       vbroadcastss xmm9,dword ptr [7FFF58A9C94C]
M06_L00:
       vmovups   xmm10,[rbx+r14*2]
       vmovups   xmm11,[rsi+r14*2]
       vmovaps   xmm0,xmm10
       vpternlogd xmm0,xmm9,xmm11,0C8
       vmovaps   [rsp+150],xmm0
       vxorps    xmm0,xmm0,xmm0
       vmovaps   [rsp+140],xmm0
       mov       rcx,[rsp+150]
       mov       [rsp+128],rcx
       mov       rcx,[rsp+140]
       mov       [rsp+120],rcx
       xor       ecx,ecx
       movzx     eax,word ptr [rsp+128]
       cmp       ax,[rsp+120]
       jne       short M06_L02
M06_L01:
       inc       ecx
       cmp       ecx,4
       jge       near ptr M06_L08
       lea       rax,[rsp+128]
       movsxd    rdx,ecx
       movzx     eax,word ptr [rax+rdx*2]
       lea       r8,[rsp+120]
       cmp       ax,[r8+rdx*2]
       je        short M06_L01
M06_L02:
       vpand     xmm0,xmm9,xmm10
       vmovaps   [rsp+0B0],xmm0
       vxorps    xmm0,xmm0,xmm0
       vmovaps   [rsp+0A0],xmm0
       mov       rcx,[rsp+0B0]
       mov       [rsp+88],rcx
       mov       rcx,[rsp+0A0]
       mov       [rsp+80],rcx
       xor       ecx,ecx
       movzx     eax,word ptr [rsp+88]
       cmp       ax,[rsp+80]
       jne       short M06_L04
M06_L03:
       inc       ecx
       cmp       ecx,4
       jge       near ptr M06_L25
       lea       rax,[rsp+88]
       movsxd    rdx,ecx
       movzx     eax,word ptr [rax+rdx*2]
       lea       r8,[rsp+80]
       cmp       ax,[r8+rdx*2]
       je        short M06_L03
M06_L04:
       vbroadcastss xmm9,dword ptr [7FFF58A9C94C]
       vpand     xmm0,xmm9,xmm11
       vmovaps   [rsp+60],xmm0
       vxorps    xmm0,xmm0,xmm0
       vmovaps   [rsp+50],xmm0
       mov       rcx,[rsp+60]
       mov       [rsp+38],rcx
       mov       rcx,[rsp+50]
       mov       [rsp+30],rcx
       movzx     ecx,word ptr [rsp+38]
       cmp       cx,[rsp+30]
       jne       near ptr M06_L29
       movzx     ecx,word ptr [rsp+3A]
       cmp       cx,[rsp+32]
       jne       near ptr M06_L29
       movzx     ecx,word ptr [rsp+3C]
       cmp       cx,[rsp+34]
       jne       near ptr M06_L29
       movzx     ecx,word ptr [rsp+3E]
       cmp       cx,[rsp+36]
       jne       near ptr M06_L29
       vxorps    xmm0,xmm0,xmm0
       vmovaps   [rsp+40],xmm0
       mov       rcx,[rsp+68]
       mov       [rsp+28],rcx
       mov       rcx,[rsp+48]
       mov       [rsp+20],rcx
       movzx     ecx,word ptr [rsp+28]
       cmp       cx,[rsp+20]
       jne       near ptr M06_L28
       movzx     ecx,word ptr [rsp+2A]
       cmp       cx,[rsp+22]
       jne       near ptr M06_L28
       movzx     ecx,word ptr [rsp+2C]
       cmp       cx,[rsp+24]
       jne       near ptr M06_L28
       movzx     ecx,word ptr [rsp+2E]
       cmp       cx,[rsp+26]
       jne       near ptr M06_L28
       mov       ecx,1
M06_L05:
       test      ecx,ecx
       je        near ptr M06_L29
       mov       rcx,7FFF58E6D810
       call      CORINFO_HELP_COUNTPROFILE32
M06_L06:
       mov       rcx,7FFF58E6D814
       call      CORINFO_HELP_COUNTPROFILE32
M06_L07:
       xor       eax,eax
       vmovaps   xmm6,[rsp+1B0]
       vmovaps   xmm7,[rsp+1A0]
       vmovaps   xmm8,[rsp+190]
       vmovaps   xmm9,[rsp+180]
       vmovaps   xmm10,[rsp+170]
       vmovaps   xmm11,[rsp+160]
       add       rsp,1C0
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M06_L08:
       vxorps    xmm0,xmm0,xmm0
       vmovaps   [rsp+130],xmm0
       mov       rcx,[rsp+158]
       mov       [rsp+118],rcx
       mov       rcx,[rsp+138]
       mov       [rsp+110],rcx
       xor       ecx,ecx
       movzx     eax,word ptr [rsp+118]
       cmp       ax,[rsp+110]
       jne       short M06_L10
M06_L09:
       inc       ecx
       cmp       ecx,4
       jge       near ptr M06_L13
       lea       rax,[rsp+118]
       movsxd    rdx,ecx
       movzx     eax,word ptr [rax+rdx*2]
       lea       r8,[rsp+110]
       cmp       ax,[r8+rdx*2]
       je        short M06_L09
M06_L10:
       xor       ecx,ecx
M06_L11:
       test      ecx,ecx
       je        near ptr M06_L02
       vpcmpnequw k1,xmm10,xmm11
       vpmovm2w  xmm0,k1
       vptest    xmm0,xmm0
       je        short M06_L15
       vpor      xmm10,xmm10,xmm6
       vpor      xmm11,xmm11,xmm6
       vpsubw    xmm1,xmm10,xmm7
       vpand     xmm0,xmm1,xmm0
       vpcmpnleuw k1,xmm0,xmm8
       kortestb  k1,k1
       jne       short M06_L12
       vpcmpeqw  k1,xmm10,xmm11
       kortestb  k1,k1
       jb        short M06_L14
       mov       rcx,7FFF58E6D7E8
       call      CORINFO_HELP_COUNTPROFILE32
M06_L12:
       mov       rcx,7FFF58E6D7EC
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M06_L07
M06_L13:
       mov       ecx,1
       jmp       short M06_L11
M06_L14:
       mov       rcx,7FFF58E6D7F0
       call      CORINFO_HELP_COUNTPROFILE32
M06_L15:
       add       r14,8
       cmp       r14,rbp
       jbe       near ptr M06_L30
       cmp       r14,rdi
       je        near ptr M06_L22
       lea       r14,[rdi-8]
       vmovups   xmm10,[rbx+r14*2]
       vmovups   xmm11,[rsi+r14*2]
       vmovaps   xmm0,xmm10
       vpternlogd xmm0,xmm9,xmm11,0C8
       vmovaps   [rsp+100],xmm0
       vxorps    xmm0,xmm0,xmm0
       vmovaps   [rsp+0F0],xmm0
       mov       rcx,[rsp+100]
       mov       [rsp+0D8],rcx
       mov       rcx,[rsp+0F0]
       mov       [rsp+0D0],rcx
       xor       ecx,ecx
       movzx     eax,word ptr [rsp+0D8]
       cmp       ax,[rsp+0D0]
       jne       short M06_L17
M06_L16:
       inc       ecx
       cmp       ecx,4
       jge       short M06_L18
       lea       rax,[rsp+0D8]
       movsxd    rdx,ecx
       movzx     eax,word ptr [rax+rdx*2]
       lea       rdx,[rsp+0D0]
       movsxd    r8,ecx
       cmp       ax,[rdx+r8*2]
       je        short M06_L16
M06_L17:
       mov       rcx,7FFF58E6D804
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M06_L02
M06_L18:
       vxorps    xmm0,xmm0,xmm0
       vmovaps   [rsp+0E0],xmm0
       mov       rcx,[rsp+108]
       mov       [rsp+0C8],rcx
       mov       rcx,[rsp+0E8]
       mov       [rsp+0C0],rcx
       xor       ecx,ecx
       movzx     eax,word ptr [rsp+0C8]
       cmp       ax,[rsp+0C0]
       jne       short M06_L20
M06_L19:
       inc       ecx
       cmp       ecx,4
       jge       near ptr M06_L23
       lea       rax,[rsp+0C8]
       movsxd    rdx,ecx
       movzx     eax,word ptr [rax+rdx*2]
       lea       r8,[rsp+0C0]
       cmp       ax,[r8+rdx*2]
       je        short M06_L19
M06_L20:
       xor       ecx,ecx
M06_L21:
       test      ecx,ecx
       je        near ptr M06_L17
       vpcmpnequw k1,xmm10,xmm11
       vpmovm2w  xmm9,k1
       vptest    xmm9,xmm9
       jne       short M06_L24
       mov       rcx,7FFF58E6D800
       call      CORINFO_HELP_COUNTPROFILE32
M06_L22:
       mov       rcx,7FFF58E6D80C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       eax,1
       vmovaps   xmm6,[rsp+1B0]
       vmovaps   xmm7,[rsp+1A0]
       vmovaps   xmm8,[rsp+190]
       vmovaps   xmm9,[rsp+180]
       vmovaps   xmm10,[rsp+170]
       vmovaps   xmm11,[rsp+160]
       add       rsp,1C0
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M06_L23:
       mov       ecx,1
       jmp       near ptr M06_L21
M06_L24:
       vpor      xmm10,xmm10,xmm6
       vpor      xmm11,xmm11,xmm6
       vpsubw    xmm0,xmm10,xmm7
       vpand     xmm0,xmm0,xmm9
       vpcmpnleuw k1,xmm0,xmm8
       kortestb  k1,k1
       jne       near ptr M06_L32
       vpcmpeqw  k1,xmm10,xmm11
       kortestb  k1,k1
       jae       near ptr M06_L31
       mov       rcx,7FFF58E6D7FC
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M06_L22
M06_L25:
       vxorps    xmm0,xmm0,xmm0
       vmovaps   [rsp+90],xmm0
       mov       rcx,[rsp+0B8]
       mov       [rsp+78],rcx
       mov       rcx,[rsp+98]
       mov       [rsp+70],rcx
       movzx     ecx,word ptr [rsp+78]
       cmp       cx,[rsp+70]
       jne       short M06_L27
       movzx     ecx,word ptr [rsp+7A]
       cmp       cx,[rsp+72]
       jne       short M06_L27
       movzx     ecx,word ptr [rsp+7C]
       cmp       cx,[rsp+74]
       jne       short M06_L27
       movzx     ecx,word ptr [rsp+7E]
       cmp       cx,[rsp+76]
       jne       short M06_L27
       mov       ecx,1
M06_L26:
       test      ecx,ecx
       jne       near ptr M06_L06
       jmp       near ptr M06_L04
M06_L27:
       xor       ecx,ecx
       jmp       short M06_L26
M06_L28:
       xor       ecx,ecx
       jmp       near ptr M06_L05
M06_L29:
       mov       rcx,7FFF58E6D818
       call      CORINFO_HELP_COUNTPROFILE32
       lea       rcx,[rbx+r14*2]
       lea       r8,[rsi+r14*2]
       mov       r9d,edi
       sub       r9d,r14d
       mov       edx,r9d
       call      qword ptr [7FFF58E14228]; System.Globalization.Ordinal.CompareStringIgnoreCase(Char ByRef, Int32, Char ByRef, Int32)
       test      eax,eax
       sete      al
       movzx     eax,al
       vmovaps   xmm6,[rsp+1B0]
       vmovaps   xmm7,[rsp+1A0]
       vmovaps   xmm8,[rsp+190]
       vmovaps   xmm9,[rsp+180]
       vmovaps   xmm10,[rsp+170]
       vmovaps   xmm11,[rsp+160]
       add       rsp,1C0
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M06_L30:
       mov       rcx,7FFF58E6D808
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M06_L00
M06_L31:
       mov       rcx,7FFF58E6D7F4
       call      CORINFO_HELP_COUNTPROFILE32
M06_L32:
       mov       rcx,7FFF58E6D7F8
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M06_L07
; Total bytes of code 1688
```
```assembly
; System.Globalization.Ordinal.EqualsIgnoreCase_Vector[[System.Runtime.Intrinsics.Vector512`1[[System.UInt16, System.Private.CoreLib]], System.Private.CoreLib]](Char ByRef, Char ByRef, Int32)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0C8
       vmovaps   [rsp+0B0],xmm6
       lea       rbp,[rsp+100]
       xor       eax,eax
       mov       [rbp-60],rax
       mov       [rbp-70],rax
       mov       rbx,rcx
       mov       rsi,rdx
       mov       edi,r8d
       lea       rcx,[rbp-0A8]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       r14,rax
       mov       rcx,rsp
       mov       [rbp-90],rcx
       mov       rcx,rbp
       mov       [rbp-80],rcx
       movsxd    rdi,edi
       lea       rcx,[rdi-20]
       xor       edx,edx
       vbroadcastss zmm0,dword ptr [7FFF58AA18D0]
       vbroadcastss zmm1,dword ptr [7FFF58AA18D4]
       vbroadcastss zmm2,dword ptr [7FFF58AA18D8]
       vbroadcastss zmm3,dword ptr [7FFF58AA18DC]
M07_L00:
       vmovups   zmm4,[rbx+rdx*2]
       vmovups   zmm5,[rsi+rdx*2]
       vmovaps   zmm16,zmm4
       vpternlogd zmm16,zmm3,zmm5,0C8
       vmovaps   zmm6,zmm16
       vptest    ymm6,ymm6
       jne       short M07_L01
       vextractf32x8 ymm6,zmm16,1
       vptest    ymm6,ymm6
       sete      al
       movzx     eax,al
       test      eax,eax
       jne       near ptr M07_L26
M07_L01:
       vpandd    zmm0,zmm3,zmm4
       vmovaps   zmm1,zmm0
       vptest    ymm1,ymm1
       jne       short M07_L02
       vextractf32x8 ymm0,zmm0,1
       vptest    ymm0,ymm0
       sete      al
       movzx     eax,al
       test      eax,eax
       jne       near ptr M07_L28
M07_L02:
       vpandd    zmm0,zmm3,zmm5
       vmovaps   zmm1,zmm0
       vptest    ymm1,ymm1
       jne       short M07_L03
       vextractf32x8 ymm0,zmm0,1
       vptest    ymm0,ymm0
       sete      cl
       movzx     ecx,cl
       test      ecx,ecx
       jne       near ptr M07_L28
M07_L03:
       mov       ecx,edi
       sub       ecx,edx
       sub       edi,edx
       mov       eax,ecx
       lea       r8,[rbx+rdx*2]
       lea       rdx,[rsi+rdx*2]
       test      ecx,ecx
       je        short M07_L05
M07_L04:
       cmp       word ptr [r8],7F
       jbe       near ptr M07_L33
M07_L05:
       test      eax,eax
       je        near ptr M07_L37
       sub       ecx,eax
       mov       ebx,edi
       sub       ebx,ecx
       sub       edi,ecx
       mov       rsi,r8
       mov       r15,rdx
       xor       r13d,r13d
       cmp       r13d,ebx
       jl        near ptr M07_L16
M07_L06:
       xor       ebx,ebx
M07_L07:
       test      ebx,ebx
       sete      al
       movzx     eax,al
M07_L08:
       movzx     eax,al
       vzeroupper
       vmovaps   xmm6,[rsp+0B0]
       add       rsp,0C8
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M07_L09:
       jmp       near ptr M07_L22
M07_L10:
       mov       rdx,16330C01348
       mov       rax,[rdx]
       cmp       r12d,100
       jae       near ptr M07_L48
       mov       edx,r12d
       movzx     r12d,word ptr [rax+rdx*2+10]
       jmp       near ptr M07_L22
M07_L11:
       mov       ecx,[rbp-54]
       mov       eax,ecx
       jmp       short M07_L13
M07_L12:
       mov       rax,16330C01348
       mov       rax,[rax]
       mov       ecx,[rbp-54]
       cmp       ecx,100
       jae       near ptr M07_L48
       movzx     eax,word ptr [rax+rcx*2+10]
M07_L13:
       cmp       r12d,eax
       jne       near ptr M07_L43
M07_L14:
       inc       r13d
       add       rsi,2
       add       r15,2
M07_L15:
       cmp       r13d,ebx
       jge       near ptr M07_L06
M07_L16:
       movzx     r12d,word ptr [rsi]
       movzx     ecx,word ptr [r15]
       mov       [rbp-54],ecx
       lea       edx,[r12-0D800]
       cmp       edx,3FF
       jbe       near ptr M07_L38
M07_L17:
       lea       edx,[rcx-0D800]
       cmp       edx,3FF
       jbe       near ptr M07_L39
M07_L18:
       cmp       ecx,r12d
       je        short M07_L14
       mov       eax,r12d
       sar       eax,8
       mov       [rbp-58],eax
       test      eax,eax
       je        near ptr M07_L10
       mov       rdx,16330C01350
       mov       r8,[rdx]
       mov       edx,eax
       mov       [rbp-0D8],r8
       mov       r10,[r8+rdx*8+10]
       mov       rdx,163241B8E40
       cmp       r10,rdx
       je        near ptr M07_L09
       test      r10,r10
       jne       near ptr M07_L21
       mov       [rbp-0C0],r15
       mov       [rbp-0B8],rsi
       mov       r9,offset MT_System.UInt16[]
       mov       [rbp-0B0],r9
       mov       rcx,r9
       mov       edx,100
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r10,rax
       mov       [rbp-0C8],r10
       mov       [rbp-60],r10
       lea       rdx,[r10+10]
       mov       ecx,[rbp-58]
       mov       rax,7FFF58BB50C0
       mov       [rbp-98],rax
       lea       rax,[M07_L19]
       mov       [rbp-88],rax
       lea       rax,[rbp-0A8]
       mov       [r14+8],rax
       mov       byte ptr [r14+4],0
       mov       rax,7FFFB88B1AE0
       vzeroupper
       call      rax
M07_L19:
       mov       byte ptr [r14+4],1
       cmp       dword ptr [7FFFB8983A90],0
       je        short M07_L20
       call      qword ptr [7FFFB8972648]; CORINFO_HELP_STOP_FOR_GC
M07_L20:
       mov       rcx,[rbp-0A0]
       mov       [r14+8],rcx
       xor       ecx,ecx
       mov       [rbp-60],rcx
       mov       rcx,[rbp-0D8]
       mov       edx,[rbp-58]
       mov       r8,[rbp-0B0]
       call      qword ptr [7FFF58A257D0]; System.Runtime.CompilerServices.CastHelpers.LdelemaRef(System.Object[], IntPtr, Void*)
       mov       rcx,rax
       mov       rdx,[rbp-0C8]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       rsi,[rbp-0C8]
       mov       r10,rsi
       mov       rsi,[rbp-0B8]
       mov       r15,[rbp-0C0]
M07_L21:
       movzx     edx,r12b
       cmp       edx,[r10+8]
       jae       near ptr M07_L48
       movzx     edx,r12b
       movzx     r12d,word ptr [r10+rdx*2+10]
M07_L22:
       mov       ecx,[rbp-54]
       mov       eax,ecx
       sar       eax,8
       mov       [rbp-64],eax
       test      eax,eax
       je        near ptr M07_L12
       mov       rdx,16330C01350
       mov       rdx,[rdx]
       mov       r8,rdx
       mov       edx,eax
       mov       [rbp-0D8],r8
       mov       r10,[r8+rdx*8+10]
       mov       rdx,163241B8E40
       cmp       r10,rdx
       je        near ptr M07_L11
       test      r10,r10
       jne       near ptr M07_L25
       mov       [rbp-0C0],r15
       mov       [rbp-0B8],rsi
       mov       rdx,offset MT_System.UInt16[]
       mov       r10,rdx
       mov       [rbp-0B0],r10
       mov       rcx,r10
       mov       edx,100
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r10,rax
       mov       [rbp-0D0],r10
       mov       [rbp-70],r10
       lea       rdx,[r10+10]
       mov       ecx,[rbp-64]
       mov       rax,7FFF58BB50C0
       mov       [rbp-98],rax
       lea       rax,[M07_L23]
       mov       [rbp-88],rax
       lea       rax,[rbp-0A8]
       mov       [r14+8],rax
       mov       byte ptr [r14+4],0
       mov       rax,7FFFB88B1AE0
       vzeroupper
       call      rax
M07_L23:
       mov       byte ptr [r14+4],1
       cmp       dword ptr [7FFFB8983A90],0
       je        short M07_L24
       call      qword ptr [7FFFB8972648]; CORINFO_HELP_STOP_FOR_GC
M07_L24:
       mov       rcx,[rbp-0A0]
       mov       [r14+8],rcx
       xor       ecx,ecx
       mov       [rbp-70],rcx
       mov       rcx,[rbp-0D8]
       mov       edx,[rbp-64]
       mov       r8,[rbp-0B0]
       call      qword ptr [7FFF58A257D0]; System.Runtime.CompilerServices.CastHelpers.LdelemaRef(System.Object[], IntPtr, Void*)
       mov       rcx,rax
       mov       rdx,[rbp-0D0]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       rsi,[rbp-0D0]
       mov       r10,rsi
       mov       rsi,[rbp-0B8]
       mov       r15,[rbp-0C0]
M07_L25:
       mov       ecx,[rbp-54]
       movzx     eax,cl
       cmp       eax,[r10+8]
       jae       near ptr M07_L48
       movzx     ecx,cl
       movzx     eax,word ptr [r10+rcx*2+10]
       jmp       near ptr M07_L13
M07_L26:
       vpcmpnequw k1,zmm4,zmm5
       vpmovm2w  zmm16,k1
       vptestmw  k1,zmm16,zmm16
       kortestd  k1,k1
       je        short M07_L27
       vpord     zmm4,zmm4,zmm0
       vpord     zmm5,zmm5,zmm0
       vpsubw    zmm17,zmm4,zmm1
       vpandd    zmm16,zmm17,zmm16
       vpcmpnleuw k1,zmm16,zmm2
       kortestd  k1,k1
       jne       short M07_L28
       vpcmpeqw  k1,zmm4,zmm5
       kortestd  k1,k1
       jae       short M07_L28
M07_L27:
       add       rdx,20
       cmp       rdx,rcx
       jbe       near ptr M07_L00
       jmp       short M07_L29
M07_L28:
       xor       eax,eax
       jmp       near ptr M07_L08
M07_L29:
       cmp       rdx,rdi
       je        near ptr M07_L30
       lea       rdx,[rdi-20]
       vmovups   zmm4,[rbx+rdx*2]
       vmovups   zmm5,[rsi+rdx*2]
       vmovaps   zmm16,zmm4
       vpternlogd zmm16,zmm3,zmm5,0C8
       vmovaps   zmm6,zmm16
       vptest    ymm6,ymm6
       jne       near ptr M07_L01
       vextractf32x8 ymm6,zmm16,1
       vptest    ymm6,ymm6
       sete      cl
       movzx     ecx,cl
       test      ecx,ecx
       je        near ptr M07_L01
       vpcmpnequw k1,zmm4,zmm5
       vpmovm2w  zmm3,k1
       vptestmw  k1,zmm3,zmm3
       kortestd  k1,k1
       je        short M07_L30
       vpord     zmm4,zmm4,zmm0
       vpord     zmm5,zmm5,zmm0
       vpsubw    zmm0,zmm4,zmm1
       vpandd    zmm0,zmm0,zmm3
       vpcmpnleuw k1,zmm0,zmm2
       kortestd  k1,k1
       jne       near ptr M07_L28
       vpcmpeqw  k1,zmm4,zmm5
       kortestd  k1,k1
       jae       near ptr M07_L28
M07_L30:
       mov       eax,1
       jmp       near ptr M07_L08
M07_L31:
       movzx     r10d,word ptr [r8]
       cmp       r10w,[rdx]
       je        short M07_L32
       movzx     r10d,word ptr [r8]
       or        r10d,20
       movzx     r9d,word ptr [rdx]
       or        r9d,20
       cmp       r10d,r9d
       jne       short M07_L34
       movzx     r10d,word ptr [r8]
       or        r10d,20
       add       r10d,0FFFFFF9F
       cmp       r10d,19
       ja        short M07_L34
M07_L32:
       dec       eax
       add       r8,2
       add       rdx,2
       test      eax,eax
       je        near ptr M07_L05
       jmp       near ptr M07_L04
M07_L33:
       cmp       word ptr [rdx],7F
       jbe       short M07_L31
       jmp       near ptr M07_L05
M07_L34:
       movzx     eax,word ptr [r8]
       movzx     ecx,word ptr [rdx]
       movzx     r8d,word ptr [r8]
       add       r8d,0FFFFFF9F
       cmp       r8d,19
       ja        short M07_L35
       add       eax,0FFFFFFE0
M07_L35:
       movzx     edx,word ptr [rdx]
       add       edx,0FFFFFF9F
       cmp       edx,19
       ja        short M07_L36
       add       ecx,0FFFFFFE0
M07_L36:
       mov       ebx,eax
       sub       ebx,ecx
       jmp       near ptr M07_L07
M07_L37:
       xor       ebx,ebx
       jmp       near ptr M07_L07
M07_L38:
       lea       edx,[rdi-1]
       cmp       r13d,edx
       jge       near ptr M07_L17
       movzx     edx,word ptr [rsi+2]
       lea       eax,[rdx-0DC00]
       cmp       eax,3FF
       jbe       short M07_L40
       jmp       near ptr M07_L17
M07_L39:
       lea       edx,[rbx-1]
       cmp       r13d,edx
       jge       near ptr M07_L18
       mov       [rbp-0C0],r15
       movzx     edx,word ptr [r15+2]
       add       edx,0FFFF2400
       cmp       edx,3FF
       mov       r15,[rbp-0C0]
       jbe       near ptr M07_L44
       jmp       near ptr M07_L18
M07_L40:
       lea       eax,[rcx-0D800]
       cmp       eax,3FF
       ja        near ptr M07_L45
       movzx     eax,word ptr [r15+2]
       lea       r8d,[rax-0DC00]
       cmp       r8d,3FF
       ja        near ptr M07_L45
       cmp       r12d,ecx
       jne       short M07_L42
       cmp       edx,eax
       jne       short M07_L42
M07_L41:
       add       r13d,2
       add       rsi,4
       mov       [rbp-0B8],rsi
       add       r15,4
       mov       rsi,[rbp-0B8]
       jmp       near ptr M07_L15
M07_L42:
       shl       r12d,0A
       lea       r8d,[r12+rdx-35FDC00]
       cmp       r8d,10FFFF
       ja        near ptr M07_L46
       mov       edx,r8d
       shr       edx,9
       mov       r10,7FFFB58C7308
       movzx     edx,byte ptr [r10+rdx]
       shl       edx,6
       mov       r10d,r8d
       shr       r10d,3
       and       r10d,3E
       add       edx,r10d
       mov       r10,7FFFB58C4E10
       movzx     edx,word ptr [r10+rdx]
       shl       edx,4
       mov       r10d,r8d
       and       r10d,0F
       add       edx,r10d
       mov       r10,7FFFB58CD0E8
       movzx     edx,byte ptr [r10+rdx]
       mov       r10,7FFFB58C6958
       movzx     edx,word ptr [r10+rdx*2]
       add       edx,r8d
       movzx     r10d,dx
       and       r8d,0FFFF0000
       or        r8d,r10d
       shl       ecx,0A
       lea       eax,[rcx+rax-35FDC00]
       cmp       eax,10FFFF
       ja        near ptr M07_L46
       mov       ecx,eax
       shr       ecx,9
       mov       rdx,7FFFB58C7308
       movzx     ecx,byte ptr [rdx+rcx]
       shl       ecx,6
       mov       edx,eax
       shr       edx,3
       and       edx,3E
       add       ecx,edx
       mov       rdx,7FFFB58C4E10
       movzx     ecx,word ptr [rdx+rcx]
       shl       ecx,4
       mov       edx,eax
       and       edx,0F
       add       ecx,edx
       mov       rdx,7FFFB58CD0E8
       movzx     ecx,byte ptr [rdx+rcx]
       mov       rdx,7FFFB58C6958
       movzx     ecx,word ptr [rdx+rcx*2]
       add       ecx,eax
       movzx     r10d,cx
       and       eax,0FFFF0000
       or        eax,r10d
       cmp       r8d,eax
       je        near ptr M07_L41
       jmp       short M07_L47
M07_L43:
       mov       ebx,r12d
       sub       ebx,eax
       jmp       near ptr M07_L07
M07_L44:
       mov       ebx,0FFFFFFFF
       jmp       near ptr M07_L07
M07_L45:
       mov       ebx,1
       jmp       near ptr M07_L07
M07_L46:
       mov       ecx,51
       call      qword ptr [7FFF58A2F348]
       int       3
M07_L47:
       sub       r8d,eax
       mov       ebx,r8d
       jmp       near ptr M07_L07
M07_L48:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 2137
```
```assembly
; System.Globalization.CultureInfo.get_CurrentCulture()
       sub       rsp,28
       call      qword ptr [7FFFB653AEB0]
       mov       rax,[rax+10]
       test      rax,rax
       je        short M08_L01
M08_L00:
       add       rsp,28
       ret
M08_L01:
       call      qword ptr [7FFFB65397E8]
       mov       rcx,[rax+20]
       test      rcx,rcx
       jne       short M08_L02
       mov       rcx,[rax]
       test      rcx,rcx
       mov       rax,rcx
       jne       short M08_L00
       lea       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       add       rsp,28
       jmp       qword ptr [rax]
M08_L02:
       mov       rax,rcx
       jmp       short M08_L00
; Total bytes of code 69
```
```assembly
; System.Globalization.CompareInfo.Compare(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>, System.Globalization.CompareOptions)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0D8
       lea       rbp,[rsp+110]
       xorps     xmm4,xmm4
       movaps    [rbp-0C0],xmm4
       movaps    [rbp-0B0],xmm4
       mov       rax,0FFFFFFFFFFFFFFA0
M09_L00:
       movaps    [rbp+rax-40],xmm4
       movaps    [rbp+rax-30],xmm4
       movaps    [rbp+rax-20],xmm4
       add       rax,30
       jne       short M09_L00
       mov       [rbp-40],rax
       mov       rsi,rcx
       mov       ebx,r9d
       mov       rdi,[r8]
       mov       r14d,[r8+8]
       mov       r15,[rdx]
       mov       r13d,[rdx+8]
       cmp       r13d,r14d
       je        near ptr M09_L03
M09_L01:
       test      ebx,0DFFFFFC0
       jne       near ptr M09_L09
       call      qword ptr [7FFFB6539488]
       cmp       byte ptr [rax],0
       jne       near ptr M09_L06
       call      qword ptr [7FFFB6539480]
       cmp       byte ptr [rax],0
       jne       near ptr M09_L05
       mov       [rbp-40],r15
       mov       rdx,r15
       mov       [rbp-48],rdi
       mov       rcx,[rsi+20]
       mov       r9,rdi
       mov       [rsp+20],r14d
       mov       [rsp+28],ebx
       mov       [rbp-0CC],rcx
       mov       [rbp-0D4],r9
       mov       r8d,r13d
       mov       [rbp-0C4],r8d
       mov       [rbp-0DC],rdx
       lea       rcx,[rbp-0A0]
       call      qword ptr [7FFFB6539030]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rcx,[rbp-0CC]
       mov       r9,[rbp-0D4]
       mov       r8d,[rbp-0C4]
       mov       rdx,[rbp-0DC]
       call      qword ptr [rax]
       mov       r12d,eax
       lea       rcx,[rbp-0A0]
       call      qword ptr [7FFFB6539038]; CORINFO_HELP_JIT_PINVOKE_END
M09_L02:
       mov       eax,r12d
       add       rsp,0D8
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M09_L03:
       cmp       r15,rdi
       jne       near ptr M09_L01
       test      ebx,0DFFFFFC0
       je        short M09_L04
       cmp       ebx,40000000
       je        short M09_L04
       cmp       ebx,10000000
       jne       near ptr M09_L10
M09_L04:
       xor       r12d,r12d
       jmp       short M09_L02
M09_L05:
       mov       [rbp-0B0],r15
       mov       [rbp-0A8],r13d
       mov       [rbp-0C0],rdi
       mov       [rbp-0B8],r14d
       lea       rdx,[rbp-0B0]
       lea       r8,[rbp-0C0]
       mov       rcx,rsi
       mov       r9d,ebx
       call      qword ptr [7FFFB6550460]
       mov       r12d,eax
       jmp       short M09_L02
M09_L06:
       test      bl,1
       jne       short M09_L08
M09_L07:
       mov       rcx,r15
       mov       edx,r13d
       mov       r8,rdi
       mov       r9d,r14d
       call      qword ptr [7FFFB654D960]
       mov       r12d,eax
       jmp       near ptr M09_L02
M09_L08:
       mov       rcx,r15
       mov       edx,r13d
       mov       r8,rdi
       mov       r9d,r14d
       call      qword ptr [7FFFB6551288]; Precode of System.Globalization.Ordinal.CompareStringIgnoreCase(Char ByRef, Int32, Char ByRef, Int32)
       mov       r12d,eax
       jmp       near ptr M09_L02
M09_L09:
       cmp       ebx,40000000
       je        short M09_L07
       cmp       ebx,10000000
       je        short M09_L08
M09_L10:
       mov       ecx,ebx
       call      qword ptr [7FFFB6550290]
       int       3
; Total bytes of code 480
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M10_L00
       ret
M10_L00:
       jmp       qword ptr [7FFF58A25C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.StringViewExtensionsBenchmarks.Utf16_Equals_OrdinalIgnoreCase_Cyrillic()
;         => ReadOnlyUtf16StringView.FromUtf16Span(_strCyrillicA).Equals(_strCyrillicBIgnoreCase.AsSpan(), StringComparison.OrdinalIgnoreCase);
;            ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rdx,[rcx+58]
       test      rdx,rdx
       jne       short M00_L03
       xor       eax,eax
       xor       r8d,r8d
M00_L00:
       mov       rcx,[rcx+60]
       test      rcx,rcx
       jne       short M00_L04
       xor       edx,edx
       xor       r10d,r10d
M00_L01:
       cmp       r8d,r10d
       je        short M00_L05
       xor       eax,eax
M00_L02:
       ret
M00_L03:
       lea       rax,[rdx+0C]
       mov       r8d,[rdx+8]
       jmp       short M00_L00
M00_L04:
       lea       rdx,[rcx+0C]
       mov       r10d,[rcx+8]
       jmp       short M00_L01
M00_L05:
       test      r10d,r10d
       je        short M00_L09
       cmp       r10d,8
       jl        short M00_L08
       cmp       r10d,20
       jge       short M00_L07
       cmp       r10d,10
       jl        short M00_L06
       mov       rcx,rax
       mov       r8d,r10d
       jmp       qword ptr [7FFF58E26130]
M00_L06:
       mov       rcx,rax
       mov       r8d,r10d
       jmp       qword ptr [7FFF58E24120]; System.Globalization.Ordinal.EqualsIgnoreCase_Vector[[System.Runtime.Intrinsics.Vector128`1[[System.UInt16, System.Private.CoreLib]], System.Private.CoreLib]](Char ByRef, Char ByRef, Int32)
M00_L07:
       mov       rcx,rax
       mov       r8d,r10d
       jmp       qword ptr [7FFF58E26118]; System.Globalization.Ordinal.EqualsIgnoreCase_Vector[[System.Runtime.Intrinsics.Vector512`1[[System.UInt16, System.Private.CoreLib]], System.Private.CoreLib]](Char ByRef, Char ByRef, Int32)
M00_L08:
       mov       rcx,rax
       mov       r8d,r10d
       jmp       qword ptr [7FFF58E26160]
M00_L09:
       mov       eax,1
       jmp       short M00_L02
; Total bytes of code 134
```
```assembly
; System.Globalization.Ordinal.EqualsIgnoreCase_Vector[[System.Runtime.Intrinsics.Vector128`1[[System.UInt16, System.Private.CoreLib]], System.Private.CoreLib]](Char ByRef, Char ByRef, Int32)
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,1C0
       vmovaps   [rsp+1B0],xmm6
       vmovaps   [rsp+1A0],xmm7
       vmovaps   [rsp+190],xmm8
       vmovaps   [rsp+180],xmm9
       vmovaps   [rsp+170],xmm10
       vmovaps   [rsp+160],xmm11
       mov       rbx,rcx
       mov       rsi,rdx
       movsxd    rdi,r8d
       lea       rbp,[rdi-8]
       xor       r14d,r14d
       vbroadcastss xmm6,dword ptr [7FFF58AAB020]
       vbroadcastss xmm7,dword ptr [7FFF58AAB024]
       vbroadcastss xmm8,dword ptr [7FFF58AAB028]
       vbroadcastss xmm9,dword ptr [7FFF58AAB02C]
M01_L00:
       vmovups   xmm10,[rbx+r14*2]
       vmovups   xmm11,[rsi+r14*2]
       vmovaps   xmm0,xmm10
       vpternlogd xmm0,xmm9,xmm11,0C8
       vmovaps   [rsp+150],xmm0
       vxorps    xmm0,xmm0,xmm0
       vmovaps   [rsp+140],xmm0
       mov       rcx,[rsp+150]
       mov       [rsp+128],rcx
       mov       rcx,[rsp+140]
       mov       [rsp+120],rcx
       xor       ecx,ecx
       movzx     eax,word ptr [rsp+128]
       cmp       ax,[rsp+120]
       jne       short M01_L02
M01_L01:
       inc       ecx
       cmp       ecx,4
       jge       near ptr M01_L08
       lea       rax,[rsp+128]
       movsxd    rdx,ecx
       movzx     eax,word ptr [rax+rdx*2]
       lea       r8,[rsp+120]
       cmp       ax,[r8+rdx*2]
       je        short M01_L01
M01_L02:
       vpand     xmm0,xmm9,xmm10
       vmovaps   [rsp+0B0],xmm0
       vxorps    xmm0,xmm0,xmm0
       vmovaps   [rsp+0A0],xmm0
       mov       rcx,[rsp+0B0]
       mov       [rsp+88],rcx
       mov       rcx,[rsp+0A0]
       mov       [rsp+80],rcx
       xor       ecx,ecx
       movzx     eax,word ptr [rsp+88]
       cmp       ax,[rsp+80]
       jne       short M01_L04
M01_L03:
       inc       ecx
       cmp       ecx,4
       jge       near ptr M01_L25
       lea       rax,[rsp+88]
       movsxd    rdx,ecx
       movzx     eax,word ptr [rax+rdx*2]
       lea       r8,[rsp+80]
       cmp       ax,[r8+rdx*2]
       je        short M01_L03
M01_L04:
       vbroadcastss xmm9,dword ptr [7FFF58AAB02C]
       vpand     xmm0,xmm9,xmm11
       vmovaps   [rsp+60],xmm0
       vxorps    xmm0,xmm0,xmm0
       vmovaps   [rsp+50],xmm0
       mov       rcx,[rsp+60]
       mov       [rsp+38],rcx
       mov       rcx,[rsp+50]
       mov       [rsp+30],rcx
       movzx     ecx,word ptr [rsp+38]
       cmp       cx,[rsp+30]
       jne       near ptr M01_L29
       movzx     ecx,word ptr [rsp+3A]
       cmp       cx,[rsp+32]
       jne       near ptr M01_L29
       movzx     ecx,word ptr [rsp+3C]
       cmp       cx,[rsp+34]
       jne       near ptr M01_L29
       movzx     ecx,word ptr [rsp+3E]
       cmp       cx,[rsp+36]
       jne       near ptr M01_L29
       vxorps    xmm0,xmm0,xmm0
       vmovaps   [rsp+40],xmm0
       mov       rcx,[rsp+68]
       mov       [rsp+28],rcx
       mov       rcx,[rsp+48]
       mov       [rsp+20],rcx
       movzx     ecx,word ptr [rsp+28]
       cmp       cx,[rsp+20]
       jne       near ptr M01_L28
       movzx     ecx,word ptr [rsp+2A]
       cmp       cx,[rsp+22]
       jne       near ptr M01_L28
       movzx     ecx,word ptr [rsp+2C]
       cmp       cx,[rsp+24]
       jne       near ptr M01_L28
       movzx     ecx,word ptr [rsp+2E]
       cmp       cx,[rsp+26]
       jne       near ptr M01_L28
       mov       ecx,1
M01_L05:
       test      ecx,ecx
       je        near ptr M01_L29
       mov       rcx,7FFF58E66740
       call      CORINFO_HELP_COUNTPROFILE32
M01_L06:
       mov       rcx,7FFF58E66744
       call      CORINFO_HELP_COUNTPROFILE32
M01_L07:
       xor       eax,eax
       vmovaps   xmm6,[rsp+1B0]
       vmovaps   xmm7,[rsp+1A0]
       vmovaps   xmm8,[rsp+190]
       vmovaps   xmm9,[rsp+180]
       vmovaps   xmm10,[rsp+170]
       vmovaps   xmm11,[rsp+160]
       add       rsp,1C0
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M01_L08:
       vxorps    xmm0,xmm0,xmm0
       vmovaps   [rsp+130],xmm0
       mov       rcx,[rsp+158]
       mov       [rsp+118],rcx
       mov       rcx,[rsp+138]
       mov       [rsp+110],rcx
       xor       ecx,ecx
       movzx     eax,word ptr [rsp+118]
       cmp       ax,[rsp+110]
       jne       short M01_L10
M01_L09:
       inc       ecx
       cmp       ecx,4
       jge       near ptr M01_L13
       lea       rax,[rsp+118]
       movsxd    rdx,ecx
       movzx     eax,word ptr [rax+rdx*2]
       lea       r8,[rsp+110]
       cmp       ax,[r8+rdx*2]
       je        short M01_L09
M01_L10:
       xor       ecx,ecx
M01_L11:
       test      ecx,ecx
       je        near ptr M01_L02
       vpcmpnequw k1,xmm10,xmm11
       vpmovm2w  xmm0,k1
       vptest    xmm0,xmm0
       je        short M01_L15
       vpor      xmm10,xmm10,xmm6
       vpor      xmm11,xmm11,xmm6
       vpsubw    xmm1,xmm10,xmm7
       vpand     xmm0,xmm1,xmm0
       vpcmpnleuw k1,xmm0,xmm8
       kortestb  k1,k1
       jne       short M01_L12
       vpcmpeqw  k1,xmm10,xmm11
       kortestb  k1,k1
       jb        short M01_L14
       mov       rcx,7FFF58E66718
       call      CORINFO_HELP_COUNTPROFILE32
M01_L12:
       mov       rcx,7FFF58E6671C
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M01_L07
M01_L13:
       mov       ecx,1
       jmp       short M01_L11
M01_L14:
       mov       rcx,7FFF58E66720
       call      CORINFO_HELP_COUNTPROFILE32
M01_L15:
       add       r14,8
       cmp       r14,rbp
       jbe       near ptr M01_L30
       cmp       r14,rdi
       je        near ptr M01_L22
       lea       r14,[rdi-8]
       vmovups   xmm10,[rbx+r14*2]
       vmovups   xmm11,[rsi+r14*2]
       vmovaps   xmm0,xmm10
       vpternlogd xmm0,xmm9,xmm11,0C8
       vmovaps   [rsp+100],xmm0
       vxorps    xmm0,xmm0,xmm0
       vmovaps   [rsp+0F0],xmm0
       mov       rcx,[rsp+100]
       mov       [rsp+0D8],rcx
       mov       rcx,[rsp+0F0]
       mov       [rsp+0D0],rcx
       xor       ecx,ecx
       movzx     eax,word ptr [rsp+0D8]
       cmp       ax,[rsp+0D0]
       jne       short M01_L17
M01_L16:
       inc       ecx
       cmp       ecx,4
       jge       short M01_L18
       lea       rax,[rsp+0D8]
       movsxd    rdx,ecx
       movzx     eax,word ptr [rax+rdx*2]
       lea       rdx,[rsp+0D0]
       movsxd    r8,ecx
       cmp       ax,[rdx+r8*2]
       je        short M01_L16
M01_L17:
       mov       rcx,7FFF58E66734
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M01_L02
M01_L18:
       vxorps    xmm0,xmm0,xmm0
       vmovaps   [rsp+0E0],xmm0
       mov       rcx,[rsp+108]
       mov       [rsp+0C8],rcx
       mov       rcx,[rsp+0E8]
       mov       [rsp+0C0],rcx
       xor       ecx,ecx
       movzx     eax,word ptr [rsp+0C8]
       cmp       ax,[rsp+0C0]
       jne       short M01_L20
M01_L19:
       inc       ecx
       cmp       ecx,4
       jge       near ptr M01_L23
       lea       rax,[rsp+0C8]
       movsxd    rdx,ecx
       movzx     eax,word ptr [rax+rdx*2]
       lea       r8,[rsp+0C0]
       cmp       ax,[r8+rdx*2]
       je        short M01_L19
M01_L20:
       xor       ecx,ecx
M01_L21:
       test      ecx,ecx
       je        near ptr M01_L17
       vpcmpnequw k1,xmm10,xmm11
       vpmovm2w  xmm9,k1
       vptest    xmm9,xmm9
       jne       short M01_L24
       mov       rcx,7FFF58E66730
       call      CORINFO_HELP_COUNTPROFILE32
M01_L22:
       mov       rcx,7FFF58E6673C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       eax,1
       vmovaps   xmm6,[rsp+1B0]
       vmovaps   xmm7,[rsp+1A0]
       vmovaps   xmm8,[rsp+190]
       vmovaps   xmm9,[rsp+180]
       vmovaps   xmm10,[rsp+170]
       vmovaps   xmm11,[rsp+160]
       add       rsp,1C0
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M01_L23:
       mov       ecx,1
       jmp       near ptr M01_L21
M01_L24:
       vpor      xmm10,xmm10,xmm6
       vpor      xmm11,xmm11,xmm6
       vpsubw    xmm0,xmm10,xmm7
       vpand     xmm0,xmm0,xmm9
       vpcmpnleuw k1,xmm0,xmm8
       kortestb  k1,k1
       jne       near ptr M01_L32
       vpcmpeqw  k1,xmm10,xmm11
       kortestb  k1,k1
       jae       near ptr M01_L31
       mov       rcx,7FFF58E6672C
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M01_L22
M01_L25:
       vxorps    xmm0,xmm0,xmm0
       vmovaps   [rsp+90],xmm0
       mov       rcx,[rsp+0B8]
       mov       [rsp+78],rcx
       mov       rcx,[rsp+98]
       mov       [rsp+70],rcx
       movzx     ecx,word ptr [rsp+78]
       cmp       cx,[rsp+70]
       jne       short M01_L27
       movzx     ecx,word ptr [rsp+7A]
       cmp       cx,[rsp+72]
       jne       short M01_L27
       movzx     ecx,word ptr [rsp+7C]
       cmp       cx,[rsp+74]
       jne       short M01_L27
       movzx     ecx,word ptr [rsp+7E]
       cmp       cx,[rsp+76]
       jne       short M01_L27
       mov       ecx,1
M01_L26:
       test      ecx,ecx
       jne       near ptr M01_L06
       jmp       near ptr M01_L04
M01_L27:
       xor       ecx,ecx
       jmp       short M01_L26
M01_L28:
       xor       ecx,ecx
       jmp       near ptr M01_L05
M01_L29:
       mov       rcx,7FFF58E66748
       call      CORINFO_HELP_COUNTPROFILE32
       lea       rcx,[rbx+r14*2]
       lea       r8,[rsi+r14*2]
       mov       r9d,edi
       sub       r9d,r14d
       mov       edx,r9d
       call      qword ptr [7FFF58E24138]; System.Globalization.Ordinal.CompareStringIgnoreCase(Char ByRef, Int32, Char ByRef, Int32)
       test      eax,eax
       sete      al
       movzx     eax,al
       vmovaps   xmm6,[rsp+1B0]
       vmovaps   xmm7,[rsp+1A0]
       vmovaps   xmm8,[rsp+190]
       vmovaps   xmm9,[rsp+180]
       vmovaps   xmm10,[rsp+170]
       vmovaps   xmm11,[rsp+160]
       add       rsp,1C0
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M01_L30:
       mov       rcx,7FFF58E66738
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M01_L00
M01_L31:
       mov       rcx,7FFF58E66724
       call      CORINFO_HELP_COUNTPROFILE32
M01_L32:
       mov       rcx,7FFF58E66728
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M01_L07
; Total bytes of code 1688
```
```assembly
; System.Globalization.Ordinal.EqualsIgnoreCase_Vector[[System.Runtime.Intrinsics.Vector512`1[[System.UInt16, System.Private.CoreLib]], System.Private.CoreLib]](Char ByRef, Char ByRef, Int32)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0C8
       vmovaps   [rsp+0B0],xmm6
       lea       rbp,[rsp+100]
       xor       eax,eax
       mov       [rbp-60],rax
       mov       [rbp-70],rax
       mov       rbx,rcx
       mov       rsi,rdx
       mov       edi,r8d
       lea       rcx,[rbp-0A8]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       r14,rax
       mov       rcx,rsp
       mov       [rbp-90],rcx
       mov       rcx,rbp
       mov       [rbp-80],rcx
       movsxd    rdi,edi
       lea       rcx,[rdi-20]
       xor       edx,edx
       vbroadcastss zmm0,dword ptr [7FFF58AAE1F0]
       vbroadcastss zmm1,dword ptr [7FFF58AAE1F4]
       vbroadcastss zmm2,dword ptr [7FFF58AAE1F8]
       vbroadcastss zmm3,dword ptr [7FFF58AAE1FC]
M02_L00:
       vmovups   zmm4,[rbx+rdx*2]
       vmovups   zmm5,[rsi+rdx*2]
       vmovaps   zmm16,zmm4
       vpternlogd zmm16,zmm3,zmm5,0C8
       vmovaps   zmm6,zmm16
       vptest    ymm6,ymm6
       jne       short M02_L01
       vextractf32x8 ymm6,zmm16,1
       vptest    ymm6,ymm6
       sete      al
       movzx     eax,al
       test      eax,eax
       jne       near ptr M02_L26
M02_L01:
       vpandd    zmm0,zmm3,zmm4
       vmovaps   zmm1,zmm0
       vptest    ymm1,ymm1
       jne       short M02_L02
       vextractf32x8 ymm0,zmm0,1
       vptest    ymm0,ymm0
       sete      al
       movzx     eax,al
       test      eax,eax
       jne       near ptr M02_L28
M02_L02:
       vpandd    zmm0,zmm3,zmm5
       vmovaps   zmm1,zmm0
       vptest    ymm1,ymm1
       jne       short M02_L03
       vextractf32x8 ymm0,zmm0,1
       vptest    ymm0,ymm0
       sete      cl
       movzx     ecx,cl
       test      ecx,ecx
       jne       near ptr M02_L28
M02_L03:
       mov       ecx,edi
       sub       ecx,edx
       sub       edi,edx
       mov       eax,ecx
       lea       r8,[rbx+rdx*2]
       lea       rdx,[rsi+rdx*2]
       test      ecx,ecx
       je        short M02_L05
M02_L04:
       cmp       word ptr [r8],7F
       jbe       near ptr M02_L33
M02_L05:
       test      eax,eax
       je        near ptr M02_L37
       sub       ecx,eax
       mov       ebx,edi
       sub       ebx,ecx
       sub       edi,ecx
       mov       rsi,r8
       mov       r15,rdx
       xor       r13d,r13d
       cmp       r13d,ebx
       jl        near ptr M02_L16
M02_L06:
       xor       ebx,ebx
M02_L07:
       test      ebx,ebx
       sete      al
       movzx     eax,al
M02_L08:
       movzx     eax,al
       vzeroupper
       vmovaps   xmm6,[rsp+0B0]
       add       rsp,0C8
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M02_L09:
       jmp       near ptr M02_L22
M02_L10:
       mov       rdx,23EE0C01338
       mov       rax,[rdx]
       cmp       r12d,100
       jae       near ptr M02_L48
       mov       edx,r12d
       movzx     r12d,word ptr [rax+rdx*2+10]
       jmp       near ptr M02_L22
M02_L11:
       mov       ecx,[rbp-54]
       mov       eax,ecx
       jmp       short M02_L13
M02_L12:
       mov       rax,23EE0C01338
       mov       rax,[rax]
       mov       ecx,[rbp-54]
       cmp       ecx,100
       jae       near ptr M02_L48
       movzx     eax,word ptr [rax+rcx*2+10]
M02_L13:
       cmp       r12d,eax
       jne       near ptr M02_L43
M02_L14:
       inc       r13d
       add       rsi,2
       add       r15,2
M02_L15:
       cmp       r13d,ebx
       jge       near ptr M02_L06
M02_L16:
       movzx     r12d,word ptr [rsi]
       movzx     ecx,word ptr [r15]
       mov       [rbp-54],ecx
       lea       edx,[r12-0D800]
       cmp       edx,3FF
       jbe       near ptr M02_L38
M02_L17:
       lea       edx,[rcx-0D800]
       cmp       edx,3FF
       jbe       near ptr M02_L39
M02_L18:
       cmp       ecx,r12d
       je        short M02_L14
       mov       eax,r12d
       sar       eax,8
       mov       [rbp-58],eax
       test      eax,eax
       je        near ptr M02_L10
       mov       rdx,23EE0C01340
       mov       r8,[rdx]
       mov       edx,eax
       mov       [rbp-0D8],r8
       mov       r10,[r8+rdx*8+10]
       mov       rdx,23EA41B8E40
       cmp       r10,rdx
       je        near ptr M02_L09
       test      r10,r10
       jne       near ptr M02_L21
       mov       [rbp-0C0],r15
       mov       [rbp-0B8],rsi
       mov       r9,offset MT_System.UInt16[]
       mov       [rbp-0B0],r9
       mov       rcx,r9
       mov       edx,100
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r10,rax
       mov       [rbp-0C8],r10
       mov       [rbp-60],r10
       lea       rdx,[r10+10]
       mov       ecx,[rbp-58]
       mov       rax,7FFF58BC50C0
       mov       [rbp-98],rax
       lea       rax,[M02_L19]
       mov       [rbp-88],rax
       lea       rax,[rbp-0A8]
       mov       [r14+8],rax
       mov       byte ptr [r14+4],0
       mov       rax,7FFFB88B1AE0
       vzeroupper
       call      rax
M02_L19:
       mov       byte ptr [r14+4],1
       cmp       dword ptr [7FFFB8983A90],0
       je        short M02_L20
       call      qword ptr [7FFFB8972648]; CORINFO_HELP_STOP_FOR_GC
M02_L20:
       mov       rcx,[rbp-0A0]
       mov       [r14+8],rcx
       xor       ecx,ecx
       mov       [rbp-60],rcx
       mov       rcx,[rbp-0D8]
       mov       edx,[rbp-58]
       mov       r8,[rbp-0B0]
       call      qword ptr [7FFF58A357D0]; System.Runtime.CompilerServices.CastHelpers.LdelemaRef(System.Object[], IntPtr, Void*)
       mov       rcx,rax
       mov       rdx,[rbp-0C8]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       rsi,[rbp-0C8]
       mov       r10,rsi
       mov       rsi,[rbp-0B8]
       mov       r15,[rbp-0C0]
M02_L21:
       movzx     edx,r12b
       cmp       edx,[r10+8]
       jae       near ptr M02_L48
       movzx     edx,r12b
       movzx     r12d,word ptr [r10+rdx*2+10]
M02_L22:
       mov       ecx,[rbp-54]
       mov       eax,ecx
       sar       eax,8
       mov       [rbp-64],eax
       test      eax,eax
       je        near ptr M02_L12
       mov       rdx,23EE0C01340
       mov       rdx,[rdx]
       mov       r8,rdx
       mov       edx,eax
       mov       [rbp-0D8],r8
       mov       r10,[r8+rdx*8+10]
       mov       rdx,23EA41B8E40
       cmp       r10,rdx
       je        near ptr M02_L11
       test      r10,r10
       jne       near ptr M02_L25
       mov       [rbp-0C0],r15
       mov       [rbp-0B8],rsi
       mov       rdx,offset MT_System.UInt16[]
       mov       r10,rdx
       mov       [rbp-0B0],r10
       mov       rcx,r10
       mov       edx,100
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r10,rax
       mov       [rbp-0D0],r10
       mov       [rbp-70],r10
       lea       rdx,[r10+10]
       mov       ecx,[rbp-64]
       mov       rax,7FFF58BC50C0
       mov       [rbp-98],rax
       lea       rax,[M02_L23]
       mov       [rbp-88],rax
       lea       rax,[rbp-0A8]
       mov       [r14+8],rax
       mov       byte ptr [r14+4],0
       mov       rax,7FFFB88B1AE0
       vzeroupper
       call      rax
M02_L23:
       mov       byte ptr [r14+4],1
       cmp       dword ptr [7FFFB8983A90],0
       je        short M02_L24
       call      qword ptr [7FFFB8972648]; CORINFO_HELP_STOP_FOR_GC
M02_L24:
       mov       rcx,[rbp-0A0]
       mov       [r14+8],rcx
       xor       ecx,ecx
       mov       [rbp-70],rcx
       mov       rcx,[rbp-0D8]
       mov       edx,[rbp-64]
       mov       r8,[rbp-0B0]
       call      qword ptr [7FFF58A357D0]; System.Runtime.CompilerServices.CastHelpers.LdelemaRef(System.Object[], IntPtr, Void*)
       mov       rcx,rax
       mov       rdx,[rbp-0D0]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       rsi,[rbp-0D0]
       mov       r10,rsi
       mov       rsi,[rbp-0B8]
       mov       r15,[rbp-0C0]
M02_L25:
       mov       ecx,[rbp-54]
       movzx     eax,cl
       cmp       eax,[r10+8]
       jae       near ptr M02_L48
       movzx     ecx,cl
       movzx     eax,word ptr [r10+rcx*2+10]
       jmp       near ptr M02_L13
M02_L26:
       vpcmpnequw k1,zmm4,zmm5
       vpmovm2w  zmm16,k1
       vptestmw  k1,zmm16,zmm16
       kortestd  k1,k1
       je        short M02_L27
       vpord     zmm4,zmm4,zmm0
       vpord     zmm5,zmm5,zmm0
       vpsubw    zmm17,zmm4,zmm1
       vpandd    zmm16,zmm17,zmm16
       vpcmpnleuw k1,zmm16,zmm2
       kortestd  k1,k1
       jne       short M02_L28
       vpcmpeqw  k1,zmm4,zmm5
       kortestd  k1,k1
       jae       short M02_L28
M02_L27:
       add       rdx,20
       cmp       rdx,rcx
       jbe       near ptr M02_L00
       jmp       short M02_L29
M02_L28:
       xor       eax,eax
       jmp       near ptr M02_L08
M02_L29:
       cmp       rdx,rdi
       je        near ptr M02_L30
       lea       rdx,[rdi-20]
       vmovups   zmm4,[rbx+rdx*2]
       vmovups   zmm5,[rsi+rdx*2]
       vmovaps   zmm16,zmm4
       vpternlogd zmm16,zmm3,zmm5,0C8
       vmovaps   zmm6,zmm16
       vptest    ymm6,ymm6
       jne       near ptr M02_L01
       vextractf32x8 ymm6,zmm16,1
       vptest    ymm6,ymm6
       sete      cl
       movzx     ecx,cl
       test      ecx,ecx
       je        near ptr M02_L01
       vpcmpnequw k1,zmm4,zmm5
       vpmovm2w  zmm3,k1
       vptestmw  k1,zmm3,zmm3
       kortestd  k1,k1
       je        short M02_L30
       vpord     zmm4,zmm4,zmm0
       vpord     zmm5,zmm5,zmm0
       vpsubw    zmm0,zmm4,zmm1
       vpandd    zmm0,zmm0,zmm3
       vpcmpnleuw k1,zmm0,zmm2
       kortestd  k1,k1
       jne       near ptr M02_L28
       vpcmpeqw  k1,zmm4,zmm5
       kortestd  k1,k1
       jae       near ptr M02_L28
M02_L30:
       mov       eax,1
       jmp       near ptr M02_L08
M02_L31:
       movzx     r10d,word ptr [r8]
       cmp       r10w,[rdx]
       je        short M02_L32
       movzx     r10d,word ptr [r8]
       or        r10d,20
       movzx     r9d,word ptr [rdx]
       or        r9d,20
       cmp       r10d,r9d
       jne       short M02_L34
       movzx     r10d,word ptr [r8]
       or        r10d,20
       add       r10d,0FFFFFF9F
       cmp       r10d,19
       ja        short M02_L34
M02_L32:
       dec       eax
       add       r8,2
       add       rdx,2
       test      eax,eax
       je        near ptr M02_L05
       jmp       near ptr M02_L04
M02_L33:
       cmp       word ptr [rdx],7F
       jbe       short M02_L31
       jmp       near ptr M02_L05
M02_L34:
       movzx     eax,word ptr [r8]
       movzx     ecx,word ptr [rdx]
       movzx     r8d,word ptr [r8]
       add       r8d,0FFFFFF9F
       cmp       r8d,19
       ja        short M02_L35
       add       eax,0FFFFFFE0
M02_L35:
       movzx     edx,word ptr [rdx]
       add       edx,0FFFFFF9F
       cmp       edx,19
       ja        short M02_L36
       add       ecx,0FFFFFFE0
M02_L36:
       mov       ebx,eax
       sub       ebx,ecx
       jmp       near ptr M02_L07
M02_L37:
       xor       ebx,ebx
       jmp       near ptr M02_L07
M02_L38:
       lea       edx,[rdi-1]
       cmp       r13d,edx
       jge       near ptr M02_L17
       movzx     edx,word ptr [rsi+2]
       lea       eax,[rdx-0DC00]
       cmp       eax,3FF
       jbe       short M02_L40
       jmp       near ptr M02_L17
M02_L39:
       lea       edx,[rbx-1]
       cmp       r13d,edx
       jge       near ptr M02_L18
       mov       [rbp-0C0],r15
       movzx     edx,word ptr [r15+2]
       add       edx,0FFFF2400
       cmp       edx,3FF
       mov       r15,[rbp-0C0]
       jbe       near ptr M02_L44
       jmp       near ptr M02_L18
M02_L40:
       lea       eax,[rcx-0D800]
       cmp       eax,3FF
       ja        near ptr M02_L45
       movzx     eax,word ptr [r15+2]
       lea       r8d,[rax-0DC00]
       cmp       r8d,3FF
       ja        near ptr M02_L45
       cmp       r12d,ecx
       jne       short M02_L42
       cmp       edx,eax
       jne       short M02_L42
M02_L41:
       add       r13d,2
       add       rsi,4
       mov       [rbp-0B8],rsi
       add       r15,4
       mov       rsi,[rbp-0B8]
       jmp       near ptr M02_L15
M02_L42:
       shl       r12d,0A
       lea       r8d,[r12+rdx-35FDC00]
       cmp       r8d,10FFFF
       ja        near ptr M02_L46
       mov       edx,r8d
       shr       edx,9
       mov       r10,7FFFB58C7308
       movzx     edx,byte ptr [r10+rdx]
       shl       edx,6
       mov       r10d,r8d
       shr       r10d,3
       and       r10d,3E
       add       edx,r10d
       mov       r10,7FFFB58C4E10
       movzx     edx,word ptr [r10+rdx]
       shl       edx,4
       mov       r10d,r8d
       and       r10d,0F
       add       edx,r10d
       mov       r10,7FFFB58CD0E8
       movzx     edx,byte ptr [r10+rdx]
       mov       r10,7FFFB58C6958
       movzx     edx,word ptr [r10+rdx*2]
       add       edx,r8d
       movzx     r10d,dx
       and       r8d,0FFFF0000
       or        r8d,r10d
       shl       ecx,0A
       lea       eax,[rcx+rax-35FDC00]
       cmp       eax,10FFFF
       ja        near ptr M02_L46
       mov       ecx,eax
       shr       ecx,9
       mov       rdx,7FFFB58C7308
       movzx     ecx,byte ptr [rdx+rcx]
       shl       ecx,6
       mov       edx,eax
       shr       edx,3
       and       edx,3E
       add       ecx,edx
       mov       rdx,7FFFB58C4E10
       movzx     ecx,word ptr [rdx+rcx]
       shl       ecx,4
       mov       edx,eax
       and       edx,0F
       add       ecx,edx
       mov       rdx,7FFFB58CD0E8
       movzx     ecx,byte ptr [rdx+rcx]
       mov       rdx,7FFFB58C6958
       movzx     ecx,word ptr [rdx+rcx*2]
       add       ecx,eax
       movzx     r10d,cx
       and       eax,0FFFF0000
       or        eax,r10d
       cmp       r8d,eax
       je        near ptr M02_L41
       jmp       short M02_L47
M02_L43:
       mov       ebx,r12d
       sub       ebx,eax
       jmp       near ptr M02_L07
M02_L44:
       mov       ebx,0FFFFFFFF
       jmp       near ptr M02_L07
M02_L45:
       mov       ebx,1
       jmp       near ptr M02_L07
M02_L46:
       mov       ecx,51
       call      qword ptr [7FFF58A3F348]
       int       3
M02_L47:
       sub       r8d,eax
       mov       ebx,r8d
       jmp       near ptr M02_L07
M02_L48:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 2137
```
```assembly
; System.Globalization.Ordinal.CompareStringIgnoreCase(Char ByRef, Int32, Char ByRef, Int32)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0B8
       vzeroupper
       lea       rbp,[rsp+0F0]
       xor       eax,eax
       mov       [rbp-50],rax
       mov       [rbp-60],rax
       mov       rdi,rcx
       mov       ebx,edx
       mov       r14,r8
       mov       esi,r9d
       lea       rcx,[rbp-98]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       r15,rax
       mov       rcx,rsp
       mov       [rbp-80],rcx
       mov       rcx,rbp
       mov       [rbp-70],rcx
       cmp       ebx,esi
       mov       ecx,esi
       cmovle    ecx,ebx
       mov       edx,ecx
       test      edx,edx
       je        short M03_L01
M03_L00:
       cmp       word ptr [rdi],7F
       jbe       near ptr M03_L23
M03_L01:
       test      ecx,ecx
       je        near ptr M03_L27
       sub       edx,ecx
       sub       ebx,edx
       sub       esi,edx
       cmp       ebx,esi
       mov       r13d,esi
       cmovle    r13d,ebx
       xor       r12d,r12d
       cmp       r12d,r13d
       jl        near ptr M03_L11
M03_L02:
       mov       eax,ebx
       sub       eax,esi
M03_L03:
       add       rsp,0B8
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M03_L04:
       mov       ecx,[rbp-3C]
       mov       eax,ecx
       jmp       near ptr M03_L17
M03_L05:
       mov       rax,23EE0C01338
       mov       rax,[rax]
       mov       ecx,[rbp-3C]
       cmp       ecx,100
       jae       near ptr M03_L38
       movzx     eax,word ptr [rax+rcx*2+10]
       mov       [rbp-44],eax
       mov       eax,[rbp-44]
       jmp       near ptr M03_L17
M03_L06:
       mov       edx,[rbp-40]
       jmp       short M03_L08
M03_L07:
       mov       rcx,23EE0C01338
       mov       rcx,[rcx]
       mov       edx,[rbp-40]
       cmp       edx,100
       jae       near ptr M03_L38
       movzx     edx,word ptr [rcx+rdx*2+10]
M03_L08:
       cmp       eax,edx
       jne       near ptr M03_L33
M03_L09:
       inc       r12d
       add       rdi,2
       add       r14,2
M03_L10:
       cmp       r12d,r13d
       jge       near ptr M03_L02
M03_L11:
       movzx     ecx,word ptr [rdi]
       mov       [rbp-3C],ecx
       movzx     edx,word ptr [r14]
       mov       [rbp-40],edx
       lea       eax,[rcx-0D800]
       cmp       eax,3FF
       jbe       near ptr M03_L28
M03_L12:
       lea       eax,[rdx-0D800]
       cmp       eax,3FF
       jbe       near ptr M03_L29
M03_L13:
       cmp       edx,ecx
       je        short M03_L09
       mov       eax,ecx
       sar       eax,8
       mov       [rbp-48],eax
       test      eax,eax
       je        near ptr M03_L05
       mov       r8,23EE0C01340
       mov       r8,[r8]
       mov       r10d,eax
       mov       [rbp-0C8],r8
       mov       r10,[r8+r10*8+10]
       mov       r9,23EA41B8E40
       cmp       r10,r9
       je        near ptr M03_L04
       test      r10,r10
       jne       near ptr M03_L16
       mov       [rbp-0B0],r14
       mov       [rbp-0A8],rdi
       mov       r9,offset MT_System.UInt16[]
       mov       [rbp-0A0],r9
       mov       rcx,r9
       mov       edx,100
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r10,rax
       mov       [rbp-0B8],r10
       mov       [rbp-50],r10
       lea       rdx,[r10+10]
       mov       ecx,[rbp-48]
       mov       rax,7FFF58BC50C0
       mov       [rbp-88],rax
       lea       rax,[M03_L14]
       mov       [rbp-78],rax
       lea       rax,[rbp-98]
       mov       [r15+8],rax
       mov       byte ptr [r15+4],0
       mov       rax,7FFFB88B1AE0
       call      rax
M03_L14:
       mov       byte ptr [r15+4],1
       cmp       dword ptr [7FFFB8983A90],0
       je        short M03_L15
       call      qword ptr [7FFFB8972648]; CORINFO_HELP_STOP_FOR_GC
M03_L15:
       mov       rcx,[rbp-90]
       mov       [r15+8],rcx
       xor       ecx,ecx
       mov       [rbp-50],rcx
       mov       rcx,[rbp-0C8]
       mov       edx,[rbp-48]
       mov       r8,[rbp-0A0]
       call      qword ptr [7FFF58A357D0]; System.Runtime.CompilerServices.CastHelpers.LdelemaRef(System.Object[], IntPtr, Void*)
       mov       rcx,rax
       mov       rdx,[rbp-0B8]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       rdi,[rbp-0B8]
       mov       r10,rdi
       mov       rdi,[rbp-0A8]
       mov       r14,[rbp-0B0]
M03_L16:
       mov       ecx,[rbp-3C]
       movzx     eax,cl
       cmp       eax,[r10+8]
       jae       near ptr M03_L38
       movzx     ecx,cl
       movzx     eax,word ptr [r10+rcx*2+10]
M03_L17:
       mov       edx,[rbp-40]
       mov       r8d,edx
       sar       r8d,8
       mov       [rbp-54],r8d
       test      r8d,r8d
       je        near ptr M03_L07
       mov       rcx,23EE0C01340
       mov       rcx,[rcx]
       mov       r10,rcx
       mov       ecx,r8d
       mov       [rbp-0C8],r10
       mov       r9,[r10+rcx*8+10]
       mov       rcx,23EA41B8E40
       cmp       r9,rcx
       je        near ptr M03_L06
       test      r9,r9
       jne       near ptr M03_L20
       mov       [rbp-0B0],r14
       mov       [rbp-0A8],rdi
       mov       [rbp-44],eax
       mov       rcx,offset MT_System.UInt16[]
       mov       r9,rcx
       mov       [rbp-0A0],r9
       mov       rcx,r9
       mov       edx,100
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r9,rax
       mov       [rbp-0C0],r9
       mov       [rbp-60],r9
       lea       rdx,[r9+10]
       mov       ecx,[rbp-54]
       mov       rax,7FFF58BC50C0
       mov       [rbp-88],rax
       lea       rax,[M03_L18]
       mov       [rbp-78],rax
       lea       rax,[rbp-98]
       mov       [r15+8],rax
       mov       byte ptr [r15+4],0
       mov       rax,7FFFB88B1AE0
       call      rax
M03_L18:
       mov       byte ptr [r15+4],1
       cmp       dword ptr [7FFFB8983A90],0
       je        short M03_L19
       call      qword ptr [7FFFB8972648]; CORINFO_HELP_STOP_FOR_GC
M03_L19:
       mov       rcx,[rbp-90]
       mov       [r15+8],rcx
       xor       ecx,ecx
       mov       [rbp-60],rcx
       mov       rcx,[rbp-0C8]
       mov       edx,[rbp-54]
       mov       r8,[rbp-0A0]
       call      qword ptr [7FFF58A357D0]; System.Runtime.CompilerServices.CastHelpers.LdelemaRef(System.Object[], IntPtr, Void*)
       mov       rcx,rax
       mov       rdx,[rbp-0C0]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       rdi,[rbp-0C0]
       mov       r9,rdi
       mov       eax,[rbp-44]
       mov       rdi,[rbp-0A8]
       mov       r14,[rbp-0B0]
M03_L20:
       mov       edx,[rbp-40]
       movzx     ecx,dl
       cmp       ecx,[r9+8]
       jae       near ptr M03_L38
       movzx     edx,dl
       mov       ecx,edx
       movzx     edx,word ptr [r9+rcx*2+10]
       jmp       near ptr M03_L08
M03_L21:
       movzx     eax,word ptr [rdi]
       cmp       ax,[r14]
       je        short M03_L22
       movzx     eax,word ptr [rdi]
       or        eax,20
       movzx     r8d,word ptr [r14]
       or        r8d,20
       cmp       eax,r8d
       jne       short M03_L24
       movzx     eax,word ptr [rdi]
       or        eax,20
       add       eax,0FFFFFF9F
       cmp       eax,19
       ja        short M03_L24
M03_L22:
       dec       ecx
       add       rdi,2
       add       r14,2
       test      ecx,ecx
       je        near ptr M03_L01
       jmp       near ptr M03_L00
M03_L23:
       cmp       word ptr [r14],7F
       jbe       short M03_L21
       jmp       near ptr M03_L01
M03_L24:
       movzx     ecx,word ptr [rdi]
       movzx     edx,word ptr [r14]
       movzx     eax,word ptr [rdi]
       add       eax,0FFFFFF9F
       cmp       eax,19
       ja        short M03_L25
       add       ecx,0FFFFFFE0
M03_L25:
       movzx     eax,word ptr [r14]
       add       eax,0FFFFFF9F
       cmp       eax,19
       ja        short M03_L26
       add       edx,0FFFFFFE0
M03_L26:
       mov       eax,ecx
       sub       eax,edx
       jmp       near ptr M03_L03
M03_L27:
       mov       eax,ebx
       sub       eax,esi
       jmp       near ptr M03_L03
M03_L28:
       lea       eax,[rbx-1]
       cmp       r12d,eax
       jge       near ptr M03_L12
       movzx     eax,word ptr [rdi+2]
       lea       r8d,[rax-0DC00]
       cmp       r8d,3FF
       jbe       short M03_L30
       jmp       near ptr M03_L12
M03_L29:
       lea       eax,[rsi-1]
       cmp       r12d,eax
       jge       near ptr M03_L13
       mov       [rbp-0B0],r14
       movzx     eax,word ptr [r14+2]
       add       eax,0FFFF2400
       cmp       eax,3FF
       mov       r14,[rbp-0B0]
       jbe       near ptr M03_L34
       jmp       near ptr M03_L13
M03_L30:
       lea       r8d,[rdx-0D800]
       cmp       r8d,3FF
       ja        near ptr M03_L35
       lea       r8d,[rsi-1]
       cmp       r12d,r8d
       jge       near ptr M03_L35
       movzx     r8d,word ptr [r14+2]
       lea       r10d,[r8-0DC00]
       cmp       r10d,3FF
       ja        near ptr M03_L35
       cmp       ecx,edx
       jne       short M03_L32
       cmp       eax,r8d
       jne       short M03_L32
M03_L31:
       add       r12d,2
       add       rdi,4
       mov       [rbp-0A8],rdi
       add       r14,4
       mov       rdi,[rbp-0A8]
       jmp       near ptr M03_L10
M03_L32:
       shl       ecx,0A
       lea       eax,[rcx+rax-35FDC00]
       cmp       eax,10FFFF
       ja        near ptr M03_L36
       mov       ecx,eax
       shr       ecx,9
       mov       r10,7FFFB58C7308
       movzx     ecx,byte ptr [r10+rcx]
       shl       ecx,6
       mov       r10d,eax
       shr       r10d,3
       and       r10d,3E
       add       ecx,r10d
       mov       r10,7FFFB58C4E10
       movzx     ecx,word ptr [r10+rcx]
       shl       ecx,4
       mov       r10d,eax
       and       r10d,0F
       add       ecx,r10d
       mov       r10,7FFFB58CD0E8
       movzx     ecx,byte ptr [r10+rcx]
       mov       r10,7FFFB58C6958
       movzx     ecx,word ptr [r10+rcx*2]
       add       ecx,eax
       movzx     r10d,cx
       and       eax,0FFFF0000
       or        eax,r10d
       shl       edx,0A
       lea       r8d,[rdx+r8-35FDC00]
       cmp       r8d,10FFFF
       ja        near ptr M03_L36
       mov       ecx,r8d
       shr       ecx,9
       mov       rdx,7FFFB58C7308
       movzx     ecx,byte ptr [rdx+rcx]
       shl       ecx,6
       mov       edx,r8d
       shr       edx,3
       and       edx,3E
       add       ecx,edx
       mov       rdx,7FFFB58C4E10
       movzx     ecx,word ptr [rdx+rcx]
       shl       ecx,4
       mov       edx,r8d
       and       edx,0F
       add       ecx,edx
       mov       rdx,7FFFB58CD0E8
       movzx     ecx,byte ptr [rdx+rcx]
       mov       rdx,7FFFB58C6958
       movzx     ecx,word ptr [rdx+rcx*2]
       add       ecx,r8d
       movzx     r10d,cx
       and       r8d,0FFFF0000
       or        r8d,r10d
       cmp       eax,r8d
       je        near ptr M03_L31
       jmp       short M03_L37
M03_L33:
       mov       ebx,eax
       mov       eax,ebx
       sub       eax,edx
       jmp       near ptr M03_L03
M03_L34:
       mov       eax,0FFFFFFFF
       jmp       near ptr M03_L03
M03_L35:
       mov       eax,1
       jmp       near ptr M03_L03
M03_L36:
       mov       ecx,51
       call      qword ptr [7FFF58A3F348]
       int       3
M03_L37:
       sub       eax,r8d
       jmp       near ptr M03_L03
M03_L38:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1637
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.LdelemaRef(System.Object[], IntPtr, Void*)
       sub       rsp,28
       mov       eax,[rcx+8]
       cmp       rax,rdx
       jbe       short M04_L00
       lea       rax,[rcx+rdx*8+10]
       mov       rcx,[rcx]
       cmp       [rcx+30],r8
       jne       short M04_L01
       add       rsp,28
       ret
M04_L00:
       call      qword ptr [7FFFB6554D08]
       int       3
M04_L01:
       call      qword ptr [7FFFB6554D10]
       int       3
; Total bytes of code 45
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.StringViewExtensionsBenchmarks.Utf8_CompareTo_OrdinalIgnoreCase_Ascii()
;         => ReadOnlyUtf8StringView.FromUtf8Span(_utf8AsciiA).CompareTo(_utf8AsciiBIgnoreCase, StringComparison.OrdinalIgnoreCase);
;            ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       sub       rsp,48
       xor       eax,eax
       mov       [rsp+28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rsp+30],xmm4
       mov       [rsp+40],rax
       mov       rdx,[rcx+28]
       test      rdx,rdx
       je        short M00_L02
       lea       r8,[rdx+10]
       mov       edx,[rdx+8]
M00_L00:
       mov       rcx,[rcx+38]
       test      rcx,rcx
       je        short M00_L03
       lea       rax,[rcx+10]
       mov       ecx,[rcx+8]
M00_L01:
       mov       [rsp+38],r8
       mov       [rsp+40],edx
       mov       [rsp+28],rax
       mov       [rsp+30],ecx
       lea       rcx,[rsp+38]
       lea       rdx,[rsp+28]
       mov       r8d,5
       call      qword ptr [7FFF58E44108]; SharpFFI.Primitives.Utf8.Utf8StringViewExtensions.CompareToCore(System.ReadOnlySpan`1<Byte>, System.ReadOnlySpan`1<Byte>, System.StringComparison)
       nop
       add       rsp,48
       ret
M00_L02:
       xor       r8d,r8d
       xor       edx,edx
       jmp       short M00_L00
M00_L03:
       xor       eax,eax
       xor       ecx,ecx
       jmp       short M00_L01
; Total bytes of code 117
```
```assembly
; SharpFFI.Primitives.Utf8.Utf8StringViewExtensions.CompareToCore(System.ReadOnlySpan`1<Byte>, System.ReadOnlySpan`1<Byte>, System.StringComparison)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0F8
       lea       rbp,[rsp+40]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu32 [rbp+40],zmm4
       vmovdqu32 [rbp+70],zmm4
       xor       eax,eax
       mov       [rbp+0B0],rax
       mov       rax,6D4D63AF6F3
       mov       [rbp+8],rax
       mov       ebx,r8d
       mov       rsi,[rdx]
       mov       edi,[rdx+8]
       mov       r14,[rcx]
       mov       r15d,[rcx+8]
;         if (comparisonType == StringComparison.Ordinal)
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       cmp       ebx,4
       je        near ptr M01_L30
;         if ((uint)comparisonType > (uint)StringComparison.OrdinalIgnoreCase)
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       cmp       ebx,5
       ja        near ptr M01_L32
;         if (comparisonType == StringComparison.OrdinalIgnoreCase && Ascii.IsValid(span) && Ascii.IsValid(other))
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       cmp       ebx,5
       jne       near ptr M01_L09
       mov       rcx,r14
       mov       edx,r15d
       call      qword ptr [7FFF58E44240]; System.Text.Ascii.IsValidCore[[System.Byte, System.Private.CoreLib]](Byte ByRef, Int32)
       test      eax,eax
       je        near ptr M01_L09
       mov       rcx,rsi
       mov       edx,edi
       call      qword ptr [7FFF58E44240]; System.Text.Ascii.IsValidCore[[System.Byte, System.Private.CoreLib]](Byte ByRef, Int32)
       test      eax,eax
       je        near ptr M01_L09
;             var minLen = Math.Min(span.Length, other.Length);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       cmp       r15d,edi
       mov       eax,edi
       cmovle    eax,r15d
;             for (var i = 0; i < minLen; i++)
;                  ^^^^^^^^^
       xor       ecx,ecx
       test      eax,eax
       jle       short M01_L05
       cmp       eax,r15d
       jg        near ptr M01_L33
       cmp       eax,edi
       jg        near ptr M01_L33
       jmp       short M01_L04
;                 if (c1 - 'a' <= 'z' - 'a') c1 -= 0x20;
;                                            ^^^^^^^^^^^
M01_L00:
       add       edx,0FFFFFFE0
;                 if (c2 - 'a' <= 'z' - 'a') c2 -= 0x20;
;                 ^^^^^^^^^^^^^^^^^^^^^^^^^^
M01_L01:
       lea       r10d,[r8-61]
       cmp       r10d,19
       ja        short M01_L02
       add       r8d,0FFFFFFE0
;                 if (c1 != c2)
;                 ^^^^^^^^^^^^^
M01_L02:
       cmp       edx,r8d
       jne       short M01_L07
M01_L03:
       inc       ecx
       cmp       ecx,eax
       jge       short M01_L05
;                 uint c1 = span[i];
;                 ^^^^^^^^^^^^^^^^^^
M01_L04:
       mov       edx,ecx
       movzx     edx,byte ptr [r14+rdx]
;                 uint c2 = other[i];
;                 ^^^^^^^^^^^^^^^^^^^
       mov       r8d,ecx
       movzx     r8d,byte ptr [rsi+r8]
;                 if (c1 == c2)
;                 ^^^^^^^^^^^^^
       cmp       edx,r8d
       je        short M01_L03
       lea       r10d,[rdx-61]
       cmp       r10d,19
       ja        short M01_L01
       jmp       short M01_L00
;             return span.Length - other.Length;
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
M01_L05:
       mov       eax,r15d
       sub       eax,edi
       mov       r8,6D4D63AF6F3
       cmp       [rbp+8],r8
       je        short M01_L06
       call      CORINFO_HELP_FAIL_FAST
M01_L06:
       nop
       lea       rsp,[rbp+0B8]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
;                     return (int)c1 - (int)c2;
;                     ^^^^^^^^^^^^^^^^^^^^^^^^^
M01_L07:
       mov       eax,edx
       sub       eax,r8d
       mov       r8,6D4D63AF6F3
       cmp       [rbp+8],r8
       je        short M01_L08
       call      CORINFO_HELP_FAIL_FAST
M01_L08:
       nop
       lea       rsp,[rbp+0B8]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
;         char[]? rentedA = null;
;         ^^^^^^^^^^^^^^^^^^^^^^^
M01_L09:
       xor       ecx,ecx
       mov       [rbp+38],rcx
;         char[]? rentedB = null;
;         ^^^^^^^^^^^^^^^^^^^^^^^
       mov       [rbp+30],rcx
;         var stackA = span.Length <= 256 ? stackalloc char[256] : default;
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       cmp       r15d,100
       jg        near ptr M01_L11
       test      [rsp],esp
       sub       rsp,200
       lea       rcx,[rsp+40]
       vxorps    ymm0,ymm0,ymm0
       vmovdqu32 [rcx],zmm0
       vmovdqu32 [rcx+40],zmm0
       vmovdqu32 [rcx+80],zmm0
       vmovdqu32 [rcx+0C0],zmm0
       vmovdqu32 [rcx+100],zmm0
       vmovdqu32 [rcx+140],zmm0
       vmovdqu32 [rcx+180],zmm0
       vmovdqu32 [rcx+1C0],zmm0
       mov       r13,rcx
       mov       r12d,100
M01_L10:
       cmp       edi,100
       jg        short M01_L12
;         var stackB = other.Length <= 256 ? stackalloc char[256] : default;
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       test      [rsp],esp
       sub       rsp,200
       lea       rcx,[rsp+40]
       vxorps    ymm0,ymm0,ymm0
       vmovdqu32 [rcx],zmm0
       vmovdqu32 [rcx+40],zmm0
       vmovdqu32 [rcx+80],zmm0
       vmovdqu32 [rcx+0C0],zmm0
       vmovdqu32 [rcx+100],zmm0
       vmovdqu32 [rcx+140],zmm0
       vmovdqu32 [rcx+180],zmm0
       vmovdqu32 [rcx+1C0],zmm0
       mov       rax,rcx
       mov       r8d,100
       jmp       short M01_L13
M01_L11:
       xor       r13d,r13d
       xor       r12d,r12d
       jmp       short M01_L10
M01_L12:
       xor       eax,eax
       mov       [rbp+20],rax
       xor       r8d,r8d
       mov       [rbp+74],r8d
       mov       rax,[rbp+20]
       mov       r8d,[rbp+74]
;             var bufA = span.Length <= 256 ? stackA : (rentedA = ArrayPool<char>.Shared.Rent(span.Length));
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
M01_L13:
       cmp       r15d,100
       jle       near ptr M01_L19
       mov       [rbp+20],rax
       mov       [rbp+74],r8d
       mov       rcx,25777C002B0
       mov       rcx,[rcx]
       mov       edx,r15d
       call      qword ptr [7FFF58C49838]; Precode of System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Rent(Int32)
       mov       [rbp+38],rax
       test      rax,rax
       je        near ptr M01_L21
       lea       r12,[rax+10]
       mov       r13d,[rax+8]
;             var bufB = other.Length <= 256 ? stackB : (rentedB = ArrayPool<char>.Shared.Rent(other.Length));
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
M01_L14:
       cmp       edi,100
       jle       near ptr M01_L20
       mov       rcx,25777C002B0
       mov       rcx,[rcx]
       mov       edx,edi
       call      qword ptr [7FFF58C49838]; Precode of System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Rent(Int32)
       mov       [rbp+30],rax
       test      rax,rax
       je        near ptr M01_L22
       lea       r10,[rax+10]
       mov       eax,[rax+8]
M01_L15:
       mov       [rbp+18],r10
       mov       [rbp+70],eax
;             var charsA = bufA[..Encoding.UTF8.GetChars(span, bufA)];
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
M01_L16:
       mov       rcx,25777C00108
       mov       r11,[rcx]
       mov       [rbp+10],r11
       mov       [rbp+28],r11
       mov       [rbp+0B0],r14
       mov       [rbp+0A8],r12
       mov       r8,r12
       mov       [rbp+68],r8
       lea       rcx,[rbp+0A0]
       mov       [rsp+20],rcx
       lea       rcx,[rbp+98]
       mov       [rsp+28],rcx
       mov       rcx,r14
       mov       edx,r15d
       mov       r9d,r13d
       call      qword ptr [7FFF58C24E70]; System.Text.Unicode.Utf8Utility.TranscodeToUtf16(Byte*, Int32, Char*, Int32, Byte* ByRef, Char* ByRef)
       mov       ecx,[rbp+0A0]
       sub       ecx,r14d
       mov       rax,[rbp+98]
       mov       r9,[rbp+68]
       sub       rax,r9
       mov       r10,rax
       shr       r10,3F
       add       rax,r10
       sar       rax,1
       cmp       ecx,r15d
       jne       near ptr M01_L23
       mov       r15d,eax
M01_L17:
       xor       ecx,ecx
       mov       [rbp+0B0],rcx
       mov       [rbp+0A8],rcx
       cmp       r15d,r13d
       ja        near ptr M01_L25
       mov       r14,[rbp+10]
       mov       [rbp+90],rsi
       mov       r13,[rbp+18]
       mov       [rbp+88],r13
       mov       rax,r13
       mov       [rbp+60],rax
       lea       rcx,[rbp+80]
       mov       [rsp+20],rcx
       lea       rcx,[rbp+78]
       mov       [rsp+28],rcx
       mov       rcx,rsi
       mov       edx,edi
       mov       r8,rax
       mov       r9d,[rbp+70]
       call      qword ptr [7FFF58C24E70]; System.Text.Unicode.Utf8Utility.TranscodeToUtf16(Byte*, Int32, Char*, Int32, Byte* ByRef, Char* ByRef)
       mov       ecx,[rbp+80]
       sub       ecx,esi
       mov       rax,[rbp+78]
       mov       r9,[rbp+60]
       sub       rax,r9
       mov       r10,rax
       shr       r10,3F
       add       rax,r10
       sar       rax,1
       cmp       ecx,edi
       jne       near ptr M01_L24
M01_L18:
       xor       ecx,ecx
       mov       [rbp+90],rcx
       mov       [rbp+88],rcx
       cmp       eax,[rbp+70]
       ja        near ptr M01_L25
       mov       [rbp+50],r12
       mov       [rbp+58],r15d
       mov       [rbp+40],r13
       mov       [rbp+48],eax
       lea       rcx,[rbp+50]
       lea       rdx,[rbp+40]
       mov       r8d,ebx
       call      qword ptr [7FFF58E44300]
       mov       ebx,eax
       jmp       near ptr M01_L26
M01_L19:
       mov       [rbp+20],rax
       mov       [rbp+74],r8d
       mov       ecx,r12d
       mov       r12,r13
       mov       r13d,ecx
       jmp       near ptr M01_L14
M01_L20:
       mov       rax,[rbp+20]
       mov       [rbp+18],rax
       mov       r8d,[rbp+74]
       mov       [rbp+70],r8d
       jmp       near ptr M01_L16
M01_L21:
       xor       r12d,r12d
       xor       r13d,r13d
       jmp       near ptr M01_L14
M01_L22:
       xor       r10d,r10d
       xor       eax,eax
       jmp       near ptr M01_L15
M01_L23:
       mov       [rsp+20],r13d
       mov       [rsp+28],ecx
       mov       [rsp+30],eax
       mov       dword ptr [rsp+38],1
       mov       rcx,[rbp+28]
       mov       rdx,r14
       mov       r8d,r15d
       call      qword ptr [7FFF58E442E8]
       mov       r15d,eax
       jmp       near ptr M01_L17
M01_L24:
       mov       r10d,[rbp+70]
       mov       [rsp+20],r10d
       mov       [rsp+28],ecx
       mov       [rsp+30],eax
       mov       dword ptr [rsp+38],1
       mov       rcx,r14
       mov       rdx,rsi
       mov       r8d,edi
       call      qword ptr [7FFF58E442E8]
       jmp       near ptr M01_L18
M01_L25:
       call      qword ptr [7FFF58C27D50]
       int       3
;             if (rentedA is not null) ArrayPool<char>.Shared.Return(rentedA);
;             ^^^^^^^^^^^^^^^^^^^^^^^^
M01_L26:
       cmp       qword ptr [rbp+38],0
       je        short M01_L27
       mov       rcx,25777C002B0
       mov       rcx,[rcx]
       mov       rdx,[rbp+38]
       xor       r8d,r8d
       call      qword ptr [7FFF58C49840]; Precode of System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Return(Char[], Boolean)
;             if (rentedB is not null) ArrayPool<char>.Shared.Return(rentedB);
;             ^^^^^^^^^^^^^^^^^^^^^^^^
M01_L27:
       cmp       qword ptr [rbp+30],0
       je        short M01_L28
       mov       rcx,25777C002B0
       mov       rcx,[rcx]
       mov       rdx,[rbp+30]
       xor       r8d,r8d
       call      qword ptr [7FFF58C49840]; Precode of System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Return(Char[], Boolean)
;     }
;     ^
M01_L28:
       mov       eax,ebx
       mov       r8,6D4D63AF6F3
       cmp       [rbp+8],r8
       je        short M01_L29
       call      CORINFO_HELP_FAIL_FAST
M01_L29:
       nop
       lea       rsp,[rbp+0B8]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
;             return span.SequenceCompareTo(other);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
M01_L30:
       mov       rcx,r14
       mov       edx,r15d
       mov       r8,rsi
       mov       r9d,edi
       call      qword ptr [7FFF58A5D728]; System.SpanHelpers.SequenceCompareTo(Byte ByRef, Int32, Byte ByRef, Int32)
       mov       r8,6D4D63AF6F3
       cmp       [rbp+8],r8
       je        short M01_L31
       call      CORINFO_HELP_FAIL_FAST
M01_L31:
       nop
       lea       rsp,[rbp+0B8]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
;             ThrowInvalidStringComparison(comparisonType);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
M01_L32:
       mov       ecx,ebx
       call      qword ptr [7FFF58E442D0]
       int       3
M01_L33:
       cmp       ecx,r15d
       jae       short M01_L37
       mov       r8d,ecx
       movzx     edx,byte ptr [r14+r8]
       cmp       ecx,edi
       jae       short M01_L37
       movzx     r8d,byte ptr [rsi+r8]
       cmp       edx,r8d
       je        short M01_L36
       lea       r10d,[rdx-61]
       cmp       r10d,19
       ja        short M01_L34
       add       edx,0FFFFFFE0
M01_L34:
       lea       r10d,[r8-61]
       cmp       r10d,19
       ja        short M01_L35
       add       r8d,0FFFFFFE0
M01_L35:
       cmp       edx,r8d
       jne       near ptr M01_L07
M01_L36:
       inc       ecx
       cmp       ecx,eax
       jl        short M01_L33
       jmp       near ptr M01_L05
M01_L37:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
       sub       rsp,48
       cmp       qword ptr [rbp+38],0
       je        short M01_L38
       mov       rcx,25777C002B0
       mov       rcx,[rcx]
       mov       rdx,[rbp+38]
       xor       r8d,r8d
       call      qword ptr [7FFF58C49840]; Precode of System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Return(Char[], Boolean)
M01_L38:
       cmp       qword ptr [rbp+30],0
       je        short M01_L39
       mov       rcx,25777C002B0
       mov       rcx,[rcx]
       mov       rdx,[rbp+30]
       xor       r8d,r8d
       call      qword ptr [7FFF58C49840]; Precode of System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Return(Char[], Boolean)
;         }
;         ^
M01_L39:
       nop
       add       rsp,48
       ret
; Total bytes of code 1512
```
```assembly
; System.Text.Ascii.IsValidCore[[System.Byte, System.Private.CoreLib]](Byte ByRef, Int32)
       cmp       edx,10
       jl        short M02_L02
       mov       eax,edx
       add       rax,rcx
       cmp       edx,20
       jle       near ptr M02_L07
       cmp       edx,40
       jle       near ptr M02_L08
       cmp       edx,80
       jg        near ptr M02_L09
M02_L00:
       vmovups   ymm0,[rcx]
       vmovups   ymm1,[rcx+20]
       vpternlogd ymm0,ymm1,[rax-40],0FE
       vpor      ymm0,ymm0,[rax-20]
       vptest    ymm0,ymmword ptr [7FFF58ACAE20]
       sete      dl
       movzx     edx,dl
M02_L01:
       movzx     eax,dl
       vzeroupper
       ret
M02_L02:
       movsxd    rax,edx
       cmp       rax,8
       jge       short M02_L06
       cmp       edx,4
       jl        short M02_L03
       mov       eax,[rcx]
       add       edx,0FFFFFFFC
       movsxd    rdx,edx
       or        eax,[rcx+rdx]
       test      eax,80808080
       sete      dl
       movzx     edx,dl
       jmp       short M02_L01
M02_L03:
       xor       eax,eax
       jmp       short M02_L05
M02_L04:
       cmp       byte ptr [rcx+rax],7F
       ja        near ptr M02_L12
       inc       rax
M02_L05:
       mov       r8d,edx
       cmp       rax,r8
       jb        short M02_L04
       mov       eax,1
       vzeroupper
       ret
M02_L06:
       mov       rax,[rcx]
       movsxd    rdx,edx
       or        rax,[rcx+rdx-8]
       mov       rcx,8080808080808080
       test      rcx,rax
       sete      dl
       movzx     edx,dl
       jmp       short M02_L01
M02_L07:
       vmovups   xmm0,[rcx]
       vmovups   xmm1,[rax-10]
       vpternlogd xmm0,xmm1,dword bcst [7FFF58ACAE20],0A8
       vptest    xmm0,xmm0
       sete      dl
       movzx     edx,dl
       jmp       near ptr M02_L01
M02_L08:
       vmovups   ymm0,[rcx]
       vmovups   ymm1,[rax-20]
       vpternlogd ymm0,ymm1,dword bcst [7FFF58ACAE20],0A8
       vptest    ymm0,ymm0
       sete      dl
       movzx     edx,dl
       jmp       near ptr M02_L01
M02_L09:
       vmovups   ymm0,[rcx]
       vmovups   ymm1,[rcx+20]
       vpternlogd ymm0,ymm1,[rcx+40],0FE
       vpor      ymm0,ymm0,[rcx+60]
       vptest    ymm0,ymmword ptr [7FFF58ACAE20]
       jne       short M02_L12
       mov       r8,rcx
       and       r8,1F
       neg       r8
       add       r8,80
       mov       edx,edx
       add       rdx,0FFFFFFFFFFFFFF80
       jmp       short M02_L11
M02_L10:
       lea       r10,[rcx+r8]
       vmovups   ymm0,[r10]
       vmovups   ymm1,[r10+20]
       vpternlogd ymm0,ymm1,[r10+40],0FE
       vpor      ymm0,ymm0,[r10+60]
       vptest    ymm0,ymmword ptr [7FFF58ACAE20]
       jne       short M02_L12
       add       r8,80
M02_L11:
       cmp       r8,rdx
       jb        short M02_L10
       jmp       short M02_L13
M02_L12:
       xor       eax,eax
       vzeroupper
       ret
M02_L13:
       add       rcx,rdx
       jmp       near ptr M02_L00
; Total bytes of code 386
```
```assembly
; System.Text.Unicode.Utf8Utility.TranscodeToUtf16(Byte*, Int32, Char*, Int32, Byte* ByRef, Char* ByRef)
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       ebp,edx
       mov       rsi,r8
       mov       edi,r9d
       cmp       ebp,edi
       mov       r8d,edi
       cmovle    r8d,ebp
       mov       rcx,rbx
       mov       rdx,rsi
       call      qword ptr [7FFFB6553870]; Precode of System.Text.Ascii.WidenAsciiToUtf16(Byte*, Char*, UIntPtr)
       add       rbx,rax
       lea       rsi,[rsi+rax*2]
       cmp       eax,ebp
       jne       short M03_L00
       mov       r14,[rsp+80]
       mov       [r14],rbx
       mov       r15,[rsp+88]
       mov       [r15],rsi
       xor       eax,eax
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M03_L00:
       sub       ebp,eax
       sub       edi,eax
       cmp       ebp,4
       jl        near ptr M03_L31
       mov       eax,ebp
       lea       rbp,[rbx+rax-4]
M03_L01:
       mov       eax,[rbx]
M03_L02:
       test      eax,80808080
       je        near ptr M03_L10
M03_L03:
       test      al,80
       jne       short M03_L07
       cmp       edi,3
       jl        near ptr M03_L35
       mov       ecx,1
       movzx     edx,al
       mov       [rsi],dx
       test      eax,8000
       je        near ptr M03_L15
M03_L04:
       add       rbx,rcx
       lea       rsi,[rsi+rcx*2]
       sub       edi,ecx
M03_L05:
       cmp       rbx,rbp
       ja        near ptr M03_L26
M03_L06:
       mov       eax,[rbx]
M03_L07:
       lea       ecx,[rax-80C0]
       test      ecx,0C0E0
       jne       near ptr M03_L17
       cmp       al,0C2
       jb        near ptr M03_L41
       mov       ecx,eax
       and       ecx,0C0FF0000
       add       ecx,7F3E0000
       cmp       ecx,1D0000
       ja        short M03_L09
M03_L08:
       cmp       edi,2
       jl        near ptr M03_L26
       mov       ecx,eax
       and       ecx,3F003F00
       shr       ecx,8
       and       eax,1F001F
       shl       eax,6
       or        eax,ecx
       mov       [rsi],eax
       add       rbx,4
       add       rsi,4
       add       edi,0FFFFFFFE
       cmp       rbx,rbp
       ja        near ptr M03_L26
       mov       eax,[rbx]
       mov       ecx,eax
       and       ecx,0C0FF
       add       ecx,0FFFF7F3E
       cmp       ecx,1D
       ja        near ptr M03_L02
       mov       ecx,eax
       and       ecx,0C0FF0000
       add       ecx,7F3E0000
       cmp       ecx,1D0000
       jbe       short M03_L08
M03_L09:
       mov       ecx,eax
       shr       ecx,8
       movzx     ecx,cl
       movzx     edx,al
       shl       edx,6
       lea       ecx,[rcx+rdx-3080]
       test      eax,800000
       jne       near ptr M03_L16
       test      eax,eax
       jge       near ptr M03_L24
       cmp       edi,2
       jl        near ptr M03_L26
       mov       [rsi],cx
       shr       eax,10
       movzx     ecx,al
       mov       [rsi+2],cx
       add       rbx,3
       add       rsi,4
       add       edi,0FFFFFFFE
       cmp       rbp,rbx
       jb        near ptr M03_L26
       jmp       near ptr M03_L06
M03_L10:
       cmp       edi,4
       jl        near ptr M03_L26
       movd      xmm0,eax
       pmovzxbw  xmm0,xmm0
       movq      qword ptr [rsi],xmm0
       add       rbx,4
       add       rsi,8
       add       edi,0FFFFFFFC
       mov       ecx,ebp
       sub       ecx,ebx
       add       ecx,4
       cmp       ecx,edi
       ja        near ptr M03_L34
M03_L11:
       shr       ecx,3
       xor       edx,edx
       test      ecx,ecx
       je        near ptr M03_L37
M03_L12:
       mov       eax,[rbx]
       mov       r8d,[rbx+4]
       mov       r10d,eax
       or        r10d,r8d
       test      r10d,80808080
       jne       short M03_L13
       add       rbx,8
       movd      xmm0,eax
       pmovzxbw  xmm0,xmm0
       movq      qword ptr [rsi],xmm0
       movd      xmm0,r8d
       pmovzxbw  xmm0,xmm0
       movq      qword ptr [rsi+8],xmm0
       add       rsi,10
       inc       edx
       cmp       edx,ecx
       jb        short M03_L12
       jmp       near ptr M03_L37
M03_L13:
       test      eax,80808080
       jne       short M03_L14
       movd      xmm0,eax
       pmovzxbw  xmm0,xmm0
       movq      qword ptr [rsi],xmm0
       mov       eax,r8d
       add       rbx,4
       add       rsi,8
       add       edi,0FFFFFFFC
M03_L14:
       shl       edx,3
       sub       edi,edx
       jmp       near ptr M03_L03
M03_L15:
       mov       ecx,2
       mov       edx,eax
       shr       edx,8
       movzx     r8d,dl
       mov       [rsi+2],r8w
       test      eax,800000
       jne       near ptr M03_L04
       mov       ecx,3
       shr       edx,8
       movzx     eax,dl
       mov       [rsi+4],ax
       jmp       near ptr M03_L04
M03_L16:
       test      edi,edi
       je        near ptr M03_L26
       mov       [rsi],cx
       add       rbx,2
       add       rsi,2
       dec       edi
       cmp       rbp,rbx
       jb        near ptr M03_L26
       mov       eax,[rbx]
M03_L17:
       lea       ecx,[rax-8080E0]
       test      ecx,0C0C0F0
       je        near ptr M03_L21
       jmp       near ptr M03_L38
M03_L18:
       test      ecx,200F
       je        near ptr M03_L22
       lea       edx,[rcx-200D]
       test      edx,200F
       je        near ptr M03_L22
       mov       edx,eax
       and       edx,3F0000
       shr       edx,10
       mov       r8d,eax
       and       r8d,3F00
       shr       r8d,2
       or        edx,r8d
       mov       r8d,eax
       and       r8d,0F
       shl       r8d,0C
       or        edx,r8d
       mov       [rsi],dx
       mov       edx,ecx
       and       edx,3F0000
       shr       edx,10
       mov       r8d,ecx
       and       r8d,3F00
       shr       r8d,2
       or        edx,r8d
       and       ecx,0F
       shl       ecx,0C
       or        ecx,edx
       mov       [rsi+2],cx
       add       rbx,6
       add       rsi,4
       add       edi,0FFFFFFFE
M03_L19:
       test      eax,eax
       jge       near ptr M03_L23
M03_L20:
       cmp       rbx,rbp
       ja        near ptr M03_L26
       mov       eax,[rbx]
       lea       ecx,[rax-8080E0]
       test      ecx,0C0C0F0
       jne       near ptr M03_L02
M03_L21:
       test      eax,200F
       je        near ptr M03_L41
       lea       ecx,[rax-200D]
       test      ecx,200F
       je        near ptr M03_L41
       test      edi,edi
       je        near ptr M03_L36
       lea       ecx,[rax+20000000]
       test      ecx,0F0000000
       jne       short M03_L22
       cmp       edi,1
       jle       short M03_L22
       mov       rcx,rbp
       sub       rcx,rbx
       cmp       rcx,3
       jl        short M03_L22
       mov       ecx,[rbx+3]
       lea       edx,[rcx-8080E0]
       test      edx,0C0C0F0
       je        near ptr M03_L18
M03_L22:
       mov       ecx,eax
       and       ecx,3F0000
       shr       ecx,10
       mov       edx,eax
       and       edx,3F00
       shr       edx,2
       or        ecx,edx
       mov       edx,eax
       and       edx,0F
       shl       edx,0C
       or        ecx,edx
       mov       [rsi],cx
       add       rbx,3
       add       rsi,2
       dec       edi
       jmp       near ptr M03_L19
M03_L23:
       test      edi,edi
       je        near ptr M03_L36
       shr       eax,18
       mov       [rsi],ax
       inc       rbx
       add       rsi,2
       dec       edi
       jmp       near ptr M03_L20
M03_L24:
       cmp       edi,3
       jl        short M03_L26
       mov       [rsi],cx
       shr       eax,10
       movzx     ecx,al
       mov       [rsi+2],cx
       shr       eax,8
       mov       [rsi+4],ax
       add       rbx,4
       add       rsi,6
       add       edi,0FFFFFFFD
M03_L25:
       cmp       rbx,rbp
       jbe       near ptr M03_L01
M03_L26:
       sub       ebp,ebx
       add       ebp,4
       test      ebp,ebp
       jle       near ptr M03_L32
M03_L27:
       movzx     eax,byte ptr [rbx]
       cmp       eax,7F
       jbe       near ptr M03_L29
       add       eax,0FFFFFF3E
       movzx     ecx,al
       cmp       ecx,1D
       jle       near ptr M03_L28
       cmp       ecx,2D
       jg        near ptr M03_L40
       cmp       ebp,3
       jl        near ptr M03_L39
       movzx     ecx,byte ptr [rbx+1]
       movzx     edx,byte ptr [rbx+2]
       lea       r8d,[rcx-80]
       movzx     r8d,r8b
       cmp       r8d,3F
       jg        near ptr M03_L41
       lea       r8d,[rdx-80]
       movzx     r8d,r8b
       cmp       r8d,3F
       jg        near ptr M03_L41
       shl       eax,0C
       shl       ecx,6
       add       eax,ecx
       cmp       eax,20800
       jb        near ptr M03_L41
       add       eax,0FFFD2800
       cmp       eax,800
       jb        near ptr M03_L41
       test      edi,edi
       je        near ptr M03_L36
       add       edx,eax
       add       edx,0D780
       mov       [rsi],dx
       add       rbx,3
       add       rsi,2
       add       ebp,0FFFFFFFD
       jmp       short M03_L30
M03_L28:
       cmp       ebp,2
       jl        near ptr M03_L42
       movzx     ecx,byte ptr [rbx+1]
       lea       edx,[rcx-80]
       movzx     edx,dl
       cmp       edx,3F
       jg        near ptr M03_L41
       test      edi,edi
       je        near ptr M03_L36
       shl       eax,6
       add       eax,ecx
       mov       [rsi],ax
       add       rbx,2
       add       rsi,2
       add       ebp,0FFFFFFFE
       jmp       short M03_L30
M03_L29:
       test      edi,edi
       je        near ptr M03_L36
       mov       [rsi],ax
       inc       rbx
       add       rsi,2
       dec       ebp
M03_L30:
       dec       edi
M03_L31:
       test      ebp,ebp
       jg        near ptr M03_L27
M03_L32:
       xor       eax,eax
M03_L33:
       mov       r14,[rsp+80]
       mov       [r14],rbx
       mov       r15,[rsp+88]
       mov       [r15],rsi
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M03_L34:
       mov       ecx,edi
       jmp       near ptr M03_L11
M03_L35:
       test      edi,edi
       je        short M03_L36
       inc       rbx
       mov       rcx,rsi
       lea       rsi,[rcx+2]
       movzx     edx,al
       mov       [rcx],dx
       dec       edi
       test      eax,8000
       jne       near ptr M03_L05
       test      edi,edi
       je        short M03_L36
       inc       rbx
       mov       ecx,eax
       shr       ecx,8
       mov       rdx,rsi
       lea       rsi,[rdx+2]
       movzx     ecx,cl
       mov       [rdx],cx
       test      eax,800000
       je        short M03_L36
       xor       edi,edi
       jmp       near ptr M03_L05
M03_L36:
       mov       eax,1
       jmp       short M03_L33
M03_L37:
       lea       eax,[rdx*8]
       sub       edi,eax
       jmp       near ptr M03_L25
M03_L38:
       lea       ecx,[rax+7F7F7F10]
       test      ecx,0C0C0C0F8
       jne       near ptr M03_L41
       movzx     ecx,ax
       ror       ecx,8
       add       ecx,0FFFFF70
       cmp       ecx,3FFFFFF
       ja        near ptr M03_L41
       cmp       edi,2
       jl        short M03_L36
       movzx     ecx,al
       shl       ecx,8
       mov       edx,eax
       and       edx,3F00
       shr       edx,6
       or        ecx,edx
       mov       edx,eax
       and       edx,300000
       shr       edx,14
       or        ecx,edx
       mov       edx,eax
       and       edx,3F000000
       shr       edx,8
       or        ecx,edx
       and       eax,0F0000
       shl       eax,6
       or        eax,ecx
       add       eax,0DBFFE7C0
       mov       [rsi],eax
       add       rbx,4
       add       rsi,4
       add       edi,0FFFFFFFE
       jmp       near ptr M03_L25
M03_L39:
       cmp       ebp,2
       jl        near ptr M03_L42
       movzx     ecx,byte ptr [rbx+1]
       lea       edx,[rcx-80]
       movzx     edx,dl
       cmp       edx,3F
       jg        short M03_L41
       shl       eax,6
       add       eax,ecx
       cmp       eax,820
       jb        short M03_L41
       add       eax,0FFFFF4A0
       cmp       eax,1F
       ja        short M03_L42
       jmp       short M03_L41
M03_L40:
       cmp       ecx,32
       jg        short M03_L41
       cmp       ebp,2
       jl        short M03_L42
       movzx     ecx,byte ptr [rbx+1]
       lea       edx,[rcx-80]
       movzx     edx,dl
       cmp       edx,3F
       jg        short M03_L41
       shl       eax,6
       lea       eax,[rax+rcx-0C10]
       cmp       eax,0FF
       ja        short M03_L41
       cmp       ebp,3
       jl        short M03_L42
       movzx     eax,byte ptr [rbx+2]
       add       eax,0FFFFFF80
       movzx     eax,al
       cmp       eax,3F
       jg        short M03_L41
       cmp       ebp,4
       jl        short M03_L42
       movzx     eax,byte ptr [rbx+3]
       add       eax,0FFFFFF80
       movzx     eax,al
       cmp       eax,3F
       jle       near ptr M03_L36
M03_L41:
       mov       eax,3
       jmp       near ptr M03_L33
M03_L42:
       mov       eax,2
       jmp       near ptr M03_L33
; Total bytes of code 1747
```
```assembly
; System.SpanHelpers.SequenceCompareTo(Byte ByRef, Int32, Byte ByRef, Int32)
       push      rbx
       cmp       rcx,r8
       je        short M04_L02
       cmp       edx,r9d
       mov       eax,r9d
       cmovb     eax,edx
       xor       r10d,r10d
       cmp       rax,10
       jb        short M04_L03
       lea       r11,[rax-10]
       test      r11,r11
       je        short M04_L01
M04_L00:
       movups    xmm0,[rcx+r10]
       movups    xmm1,[r8+r10]
       pcmpeqb   xmm0,xmm1
       pmovmskb  ebx,xmm0
       cmp       ebx,0FFFF
       jne       short M04_L04
       add       r10,10
       cmp       r11,r10
       ja        short M04_L00
M04_L01:
       mov       r10,r11
       movups    xmm0,[rcx+r10]
       movups    xmm1,[r8+r10]
       pcmpeqb   xmm0,xmm1
       pmovmskb  r11d,xmm0
       cmp       r11d,0FFFF
       jne       short M04_L04
M04_L02:
       mov       eax,edx
       sub       eax,r9d
       pop       rbx
       ret
M04_L03:
       cmp       rax,8
       ja        short M04_L07
M04_L04:
       cmp       rax,r10
       jbe       short M04_L02
M04_L05:
       movzx     r11d,byte ptr [rcx+r10]
       movzx     ebx,byte ptr [r8+r10]
       sub       r11d,ebx
       jne       short M04_L06
       inc       r10
       cmp       rax,r10
       ja        short M04_L05
       jmp       short M04_L02
M04_L06:
       mov       eax,r11d
       pop       rbx
       ret
M04_L07:
       lea       r11,[rax-8]
       test      r11,r11
       je        short M04_L04
M04_L08:
       mov       rbx,[rcx+r10]
       cmp       rbx,[r8+r10]
       jne       short M04_L04
       add       r10,8
       cmp       r11,r10
       ja        short M04_L08
       jmp       short M04_L04
; Total bytes of code 177
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.StringViewExtensionsBenchmarks.Utf8_StartsWith_OrdinalIgnoreCase_Ascii()
;         => ReadOnlyUtf8StringView.FromUtf8Span(_utf8AsciiA).StartsWith(_utf8AsciiPrefixUpper, StringComparison.OrdinalIgnoreCase);
;            ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       sub       rsp,48
       xor       eax,eax
       mov       [rsp+28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rsp+30],xmm4
       mov       [rsp+40],rax
       mov       rdx,[rcx+28]
       test      rdx,rdx
       je        short M00_L02
       lea       r8,[rdx+10]
       mov       edx,[rdx+8]
M00_L00:
       mov       rcx,[rcx+40]
       test      rcx,rcx
       je        short M00_L03
       lea       rax,[rcx+10]
       mov       ecx,[rcx+8]
M00_L01:
       mov       [rsp+38],r8
       mov       [rsp+40],edx
       mov       [rsp+28],rax
       mov       [rsp+30],ecx
       lea       rcx,[rsp+38]
       lea       rdx,[rsp+28]
       mov       r8d,5
       call      qword ptr [7FFF58E04108]; SharpFFI.Primitives.Utf8.Utf8StringViewExtensions.StartsWithCore(System.ReadOnlySpan`1<Byte>, System.ReadOnlySpan`1<Byte>, System.StringComparison)
       nop
       add       rsp,48
       ret
M00_L02:
       xor       r8d,r8d
       xor       edx,edx
       jmp       short M00_L00
M00_L03:
       xor       eax,eax
       xor       ecx,ecx
       jmp       short M00_L01
; Total bytes of code 117
```
```assembly
; SharpFFI.Primitives.Utf8.Utf8StringViewExtensions.StartsWithCore(System.ReadOnlySpan`1<Byte>, System.ReadOnlySpan`1<Byte>, System.StringComparison)
;         if (comparisonType == StringComparison.Ordinal)
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             return span.StartsWith(value);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         if ((uint)comparisonType > (uint)StringComparison.OrdinalIgnoreCase)
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             ThrowInvalidStringComparison(comparisonType);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         if (comparisonType == StringComparison.OrdinalIgnoreCase && Ascii.IsValid(span) && Ascii.IsValid(value))
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             return value.Length <= span.Length && Ascii.EqualsIgnoreCase(span[..value.Length], value);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         char[]? rentedA = null;
;         ^^^^^^^^^^^^^^^^^^^^^^^
;         char[]? rentedB = null;
;         ^^^^^^^^^^^^^^^^^^^^^^^
;         var stackA = span.Length <= 256 ? stackalloc char[256] : default;
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         var stackB = value.Length <= 256 ? stackalloc char[256] : default;
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             var bufA = span.Length <= 256 ? stackA : (rentedA = ArrayPool<char>.Shared.Rent(span.Length));
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             var bufB = value.Length <= 256 ? stackB : (rentedB = ArrayPool<char>.Shared.Rent(value.Length));
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             var charsA = bufA[..Encoding.UTF8.GetChars(span, bufA)];
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;     }
;     ^
;             if (rentedA is not null) ArrayPool<char>.Shared.Return(rentedA);
;             ^^^^^^^^^^^^^^^^^^^^^^^^
;             if (rentedB is not null) ArrayPool<char>.Shared.Return(rentedB);
;             ^^^^^^^^^^^^^^^^^^^^^^^^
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
       lea       rbp,[rsp+20]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu32 [rbp+30],zmm4
       xor       eax,eax
       mov       [rbp+70],rax
       mov       rax,60EE3EE3AA10
       mov       [rbp+8],rax
       mov       ebx,r8d
       mov       rsi,[rdx]
       mov       edi,[rdx+8]
       mov       r14,[rcx]
       mov       r15d,[rcx+8]
       cmp       ebx,4
       je        short M01_L01
       cmp       ebx,5
       ja        near ptr M01_L07
       cmp       ebx,5
       jne       near ptr M01_L10
       mov       rcx,r14
       mov       edx,r15d
       call      qword ptr [7FFF58E04210]; System.Text.Ascii.IsValidCore[[System.Byte, System.Private.CoreLib]](Byte ByRef, Int32)
       test      eax,eax
       je        near ptr M01_L10
       mov       rcx,rsi
       mov       edx,edi
       call      qword ptr [7FFF58E04210]; System.Text.Ascii.IsValidCore[[System.Byte, System.Private.CoreLib]](Byte ByRef, Int32)
       test      eax,eax
       je        near ptr M01_L10
       cmp       edi,r15d
       jg        near ptr M01_L08
       mov       r8d,edi
       mov       rcx,r14
       mov       rdx,rsi
       call      qword ptr [7FFF58E04228]; System.Text.Ascii.EqualsIgnoreCase[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib],[System.Text.Ascii+PlainLoader`1[[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](Byte ByRef, Byte ByRef, UIntPtr)
       mov       r8,60EE3EE3AA10
       cmp       [rbp+8],r8
       je        short M01_L00
       call      CORINFO_HELP_FAIL_FAST
M01_L00:
       nop
       lea       rsp,[rbp+78]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L01:
       cmp       edi,r15d
       jg        short M01_L04
       mov       r8d,edi
       cmp       r8,4
       jne       short M01_L02
       mov       eax,[r14]
       cmp       eax,[rsi]
       sete      al
       movzx     eax,al
       jmp       short M01_L03
M01_L02:
       mov       rcx,r14
       mov       rdx,rsi
       call      qword ptr [7FFF58A1C330]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
M01_L03:
       jmp       short M01_L05
M01_L04:
       xor       eax,eax
M01_L05:
       mov       r8,60EE3EE3AA10
       cmp       [rbp+8],r8
       je        short M01_L06
       call      CORINFO_HELP_FAIL_FAST
M01_L06:
       nop
       lea       rsp,[rbp+78]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L07:
       mov       ecx,ebx
       call      qword ptr [7FFF58E04138]
       int       3
M01_L08:
       xor       eax,eax
       mov       r8,60EE3EE3AA10
       cmp       [rbp+8],r8
       je        short M01_L09
       call      CORINFO_HELP_FAIL_FAST
M01_L09:
       nop
       lea       rsp,[rbp+78]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L10:
       xor       ecx,ecx
       mov       [rbp+28],rcx
       mov       [rbp+20],rcx
       cmp       r15d,100
       jg        short M01_L11
       test      [rsp],esp
       sub       rsp,200
       lea       rcx,[rsp+20]
       vxorps    ymm0,ymm0,ymm0
       vmovdqu32 [rcx],zmm0
       vmovdqu32 [rcx+40],zmm0
       vmovdqu32 [rcx+80],zmm0
       vmovdqu32 [rcx+0C0],zmm0
       vmovdqu32 [rcx+100],zmm0
       vmovdqu32 [rcx+140],zmm0
       vmovdqu32 [rcx+180],zmm0
       vmovdqu32 [rcx+1C0],zmm0
       mov       r13,rcx
       mov       r12d,100
       jmp       short M01_L12
M01_L11:
       xor       r13d,r13d
       xor       r12d,r12d
M01_L12:
       cmp       edi,100
       jg        short M01_L13
       test      [rsp],esp
       sub       rsp,200
       lea       rcx,[rsp+20]
       vxorps    ymm0,ymm0,ymm0
       vmovdqu32 [rcx],zmm0
       vmovdqu32 [rcx+40],zmm0
       vmovdqu32 [rcx+80],zmm0
       vmovdqu32 [rcx+0C0],zmm0
       vmovdqu32 [rcx+100],zmm0
       vmovdqu32 [rcx+140],zmm0
       vmovdqu32 [rcx+180],zmm0
       vmovdqu32 [rcx+1C0],zmm0
       mov       rax,rcx
       mov       r8d,100
       jmp       short M01_L14
M01_L13:
       xor       eax,eax
       mov       [rbp+18],rax
       xor       r8d,r8d
       mov       [rbp+54],r8d
       mov       rax,[rbp+18]
       mov       r8d,[rbp+54]
M01_L14:
       cmp       r15d,100
       jle       short M01_L17
       mov       [rbp+18],rax
       mov       [rbp+54],r8d
       mov       rcx,1F9DFC002B0
       mov       rcx,[rcx]
       mov       edx,r15d
       call      qword ptr [7FFF58C09838]; Precode of System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Rent(Int32)
       mov       [rbp+28],rax
       test      rax,rax
       jne       short M01_L15
       xor       r12d,r12d
       xor       r13d,r13d
       jmp       short M01_L16
M01_L15:
       lea       r12,[rax+10]
       mov       r13d,[rax+8]
M01_L16:
       mov       rcx,r12
       mov       r12d,r13d
       mov       r13,rcx
       mov       rax,[rbp+18]
       mov       r8d,[rbp+54]
M01_L17:
       cmp       edi,100
       jle       short M01_L20
       mov       rcx,1F9DFC002B0
       mov       rcx,[rcx]
       mov       edx,edi
       call      qword ptr [7FFF58C09838]; Precode of System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Rent(Int32)
       mov       [rbp+20],rax
       test      rax,rax
       jne       short M01_L18
       xor       r10d,r10d
       xor       eax,eax
       jmp       short M01_L19
M01_L18:
       lea       r10,[rax+10]
       mov       eax,[rax+8]
M01_L19:
       mov       [rbp+10],r10
       mov       [rbp+50],eax
       jmp       short M01_L21
M01_L20:
       mov       [rbp+10],rax
       mov       [rbp+50],r8d
M01_L21:
       mov       [rbp+40],r14
       mov       [rbp+48],r15d
       mov       [rbp+30],r13
       mov       [rbp+38],r12d
       lea       rdx,[rbp+40]
       lea       r8,[rbp+30]
       mov       rcx,1F9DFC00108
       mov       rcx,[rcx]
       call      qword ptr [7FFF58B1CD00]
       mov       r15d,eax
       cmp       r15d,r12d
       ja        short M01_L22
       mov       [rbp+40],rsi
       mov       [rbp+48],edi
       mov       rdi,[rbp+10]
       mov       [rbp+30],rdi
       mov       r14d,[rbp+50]
       mov       [rbp+38],r14d
       lea       rdx,[rbp+40]
       lea       r8,[rbp+30]
       mov       rcx,1F9DFC00108
       mov       rcx,[rcx]
       call      qword ptr [7FFF58B1CD00]
       mov       esi,eax
       cmp       esi,r14d
       jbe       short M01_L23
M01_L22:
       call      qword ptr [7FFF58BE7D50]
       int       3
M01_L23:
       mov       [rbp+30],r13
       mov       [rbp+38],r15d
       lea       rdx,[rbp+30]
       lea       rcx,[rbp+68]
       call      qword ptr [7FFF58E041C8]
       mov       [rbp+30],rdi
       mov       [rbp+38],esi
       lea       rdx,[rbp+30]
       lea       rcx,[rbp+58]
       call      qword ptr [7FFF58E041C8]
       lea       rcx,[rbp+68]
       lea       rdx,[rbp+58]
       mov       r8d,ebx
       call      qword ptr [7FFF58E041E0]
       mov       ebx,eax
       cmp       qword ptr [rbp+28],0
       je        short M01_L24
       mov       rcx,1F9DFC002B0
       mov       rcx,[rcx]
       mov       rdx,[rbp+28]
       xor       r8d,r8d
       call      qword ptr [7FFF58C09840]; Precode of System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Return(Char[], Boolean)
M01_L24:
       cmp       qword ptr [rbp+20],0
       je        short M01_L25
       mov       rcx,1F9DFC002B0
       mov       rcx,[rcx]
       mov       rdx,[rbp+20]
       xor       r8d,r8d
       call      qword ptr [7FFF58C09840]; Precode of System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Return(Char[], Boolean)
M01_L25:
       mov       eax,ebx
       mov       r8,60EE3EE3AA10
       cmp       [rbp+8],r8
       je        short M01_L26
       call      CORINFO_HELP_FAIL_FAST
M01_L26:
       nop
       lea       rsp,[rbp+78]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
       sub       rsp,28
       cmp       qword ptr [rbp+28],0
       je        short M01_L27
       mov       rcx,1F9DFC002B0
       mov       rcx,[rcx]
       mov       rdx,[rbp+28]
       xor       r8d,r8d
       call      qword ptr [7FFF58C09840]; Precode of System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Return(Char[], Boolean)
M01_L27:
       cmp       qword ptr [rbp+20],0
       je        short M01_L28
       mov       rcx,1F9DFC002B0
       mov       rcx,[rcx]
       mov       rdx,[rbp+20]
       xor       r8d,r8d
       call      qword ptr [7FFF58C09840]; Precode of System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Return(Char[], Boolean)
M01_L28:
       nop
       add       rsp,28
       ret
; Total bytes of code 1065
```
```assembly
; System.Text.Ascii.IsValidCore[[System.Byte, System.Private.CoreLib]](Byte ByRef, Int32)
       cmp       edx,10
       jge       short M02_L01
       movsxd    rax,edx
       cmp       rax,8
       jl        short M02_L03
       mov       rax,[rcx]
       movsxd    rdx,edx
       or        rax,[rcx+rdx-8]
       mov       rcx,8080808080808080
       test      rcx,rax
       sete      cl
       movzx     ecx,cl
M02_L00:
       movzx     eax,cl
       vzeroupper
       ret
M02_L01:
       mov       r8d,edx
       add       r8,rcx
       cmp       edx,20
       jle       near ptr M02_L07
       cmp       edx,40
       jle       near ptr M02_L08
       cmp       edx,80
       jg        near ptr M02_L09
M02_L02:
       vmovups   ymm0,[rcx]
       vmovups   ymm1,[rcx+20]
       vpternlogd ymm0,ymm1,[r8-40],0FE
       vpor      ymm0,ymm0,[r8-20]
       vptest    ymm0,ymmword ptr [7FFF58A8C120]
       sete      cl
       movzx     ecx,cl
       jmp       short M02_L00
M02_L03:
       cmp       edx,4
       jl        short M02_L04
       mov       eax,[rcx]
       add       edx,0FFFFFFFC
       movsxd    rdx,edx
       or        eax,[rcx+rdx]
       test      eax,80808080
       sete      cl
       movzx     ecx,cl
       jmp       short M02_L00
M02_L04:
       xor       eax,eax
       jmp       short M02_L06
M02_L05:
       cmp       byte ptr [rcx+rax],7F
       ja        near ptr M02_L12
       inc       rax
M02_L06:
       mov       r8d,edx
       cmp       rax,r8
       jb        short M02_L05
       mov       eax,1
       vzeroupper
       ret
M02_L07:
       vmovups   xmm0,[rcx]
       vmovups   xmm1,[r8-10]
       vpternlogd xmm0,xmm1,dword bcst [7FFF58A8C120],0A8
       vptest    xmm0,xmm0
       sete      cl
       movzx     ecx,cl
       jmp       near ptr M02_L00
M02_L08:
       vmovups   ymm0,[rcx]
       vmovups   ymm1,[r8-20]
       vpternlogd ymm0,ymm1,dword bcst [7FFF58A8C120],0A8
       vptest    ymm0,ymm0
       sete      cl
       movzx     ecx,cl
       jmp       near ptr M02_L00
M02_L09:
       vmovups   ymm0,[rcx]
       vmovups   ymm1,[rcx+20]
       vpternlogd ymm0,ymm1,[rcx+40],0FE
       vpor      ymm0,ymm0,[rcx+60]
       vptest    ymm0,ymmword ptr [7FFF58A8C120]
       jne       short M02_L12
       mov       rax,rcx
       and       rax,1F
       neg       rax
       add       rax,80
       mov       edx,edx
       add       rdx,0FFFFFFFFFFFFFF80
       jmp       short M02_L11
M02_L10:
       lea       r10,[rcx+rax]
       vmovups   ymm0,[r10]
       vmovups   ymm1,[r10+20]
       vpternlogd ymm0,ymm1,[r10+40],0FE
       vpor      ymm0,ymm0,[r10+60]
       vptest    ymm0,ymmword ptr [7FFF58A8C120]
       jne       short M02_L12
       add       rax,80
M02_L11:
       cmp       rax,rdx
       jb        short M02_L10
       jmp       short M02_L13
M02_L12:
       xor       eax,eax
       vzeroupper
       ret
M02_L13:
       add       rcx,rdx
       jmp       near ptr M02_L02
; Total bytes of code 388
```
```assembly
; System.Text.Ascii.EqualsIgnoreCase[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib],[System.Text.Ascii+PlainLoader`1[[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](Byte ByRef, Byte ByRef, UIntPtr)
       cmp       r8,10
       jae       short M03_L03
       xor       eax,eax
       test      r8,r8
       je        short M03_L02
M03_L00:
       movzx     r10d,byte ptr [rcx+rax]
       movzx     r9d,byte ptr [rdx+rax]
       mov       r11d,r10d
       or        r11d,r9d
       cmp       r11d,7F
       ja        near ptr M03_L12
       cmp       r10d,r9d
       je        short M03_L01
       or        r10d,20
       lea       r11d,[r10-61]
       cmp       r11d,19
       ja        near ptr M03_L12
       or        r9d,20
       cmp       r10d,r9d
       jne       near ptr M03_L12
M03_L01:
       inc       rax
       cmp       rax,r8
       jb        short M03_L00
M03_L02:
       mov       eax,1
       vzeroupper
       ret
M03_L03:
       cmp       r8,40
       jb        near ptr M03_L06
       lea       rax,[rcx+r8-40]
       lea       r10,[rdx+r8-40]
       vbroadcastss zmm0,dword ptr [7FFF58A8CB88]
       vbroadcastss zmm1,dword ptr [7FFF58A8CB8C]
       vbroadcastss zmm2,dword ptr [7FFF58A8CB90]
M03_L04:
       vmovups   zmm3,[rcx]
       vmovups   zmm4,[rdx]
       vpord     zmm5,zmm3,zmm4
       vpmovb2m  k1,zmm5
       kmovq     r9,k1
       test      r9,r9
       jne       near ptr M03_L12
       vpcmpnequb k1,zmm3,zmm4
       vpmovm2b  zmm5,k1
       vptestmb  k1,zmm5,zmm5
       kortestq  k1,k1
       je        short M03_L05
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
       jne       near ptr M03_L12
M03_L05:
       add       rdx,40
       add       rcx,40
       cmp       rdx,r10
       jbe       near ptr M03_L04
       test      r8b,3F
       je        near ptr M03_L02
       vmovups   zmm3,[rax]
       vmovups   zmm4,[r10]
       vpord     zmm5,zmm3,zmm4
       vpmovb2m  k1,zmm5
       kmovq     r8,k1
       test      r8,r8
       jne       near ptr M03_L12
       vpcmpnequb k1,zmm3,zmm4
       vpmovm2b  zmm5,k1
       vptestmb  k1,zmm5,zmm5
       kortestq  k1,k1
       je        near ptr M03_L02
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
       je        near ptr M03_L02
       jmp       near ptr M03_L12
M03_L06:
       cmp       r8,20
       jb        near ptr M03_L09
       lea       rax,[rcx+r8-20]
       lea       r10,[rdx+r8-20]
       vbroadcastss ymm0,dword ptr [7FFF58A8CB88]
       vbroadcastss ymm1,dword ptr [7FFF58A8CB8C]
       vbroadcastss ymm2,dword ptr [7FFF58A8CB90]
M03_L07:
       vmovups   ymm3,[rcx]
       vmovups   ymm4,[rdx]
       vmovaps   ymm5,ymm3
       vpternlogd ymm5,ymm4,dword bcst [7FFF58A8CB94],0A8
       vptest    ymm5,ymm5
       jne       near ptr M03_L12
       vpcmpnequb k1,ymm3,ymm4
       vpmovm2b  ymm5,k1
       vptest    ymm5,ymm5
       je        short M03_L08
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
       jne       near ptr M03_L12
M03_L08:
       add       rdx,20
       add       rcx,20
       cmp       rdx,r10
       jbe       near ptr M03_L07
       test      r8b,1F
       je        near ptr M03_L02
       vmovups   ymm3,[rax]
       vmovups   ymm4,[r10]
       vmovaps   ymm5,ymm3
       vpternlogd ymm5,ymm4,dword bcst [7FFF58A8CB94],0A8
       vptest    ymm5,ymm5
       jne       near ptr M03_L12
       vpcmpnequb k1,ymm3,ymm4
       vpmovm2b  ymm5,k1
       vptest    ymm5,ymm5
       je        near ptr M03_L02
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
       je        near ptr M03_L02
       jmp       near ptr M03_L12
M03_L09:
       mov       rax,rcx
       lea       rcx,[rax+r8-10]
       lea       r10,[rdx+r8-10]
       vbroadcastss xmm0,dword ptr [7FFF58A8CB88]
       vbroadcastss xmm1,dword ptr [7FFF58A8CB8C]
       vbroadcastss xmm2,dword ptr [7FFF58A8CB90]
M03_L10:
       vmovups   xmm3,[rax]
       vmovups   xmm4,[rdx]
       vmovaps   xmm5,xmm3
       vpternlogd xmm5,xmm4,dword bcst [7FFF58A8CB94],0A8
       vptest    xmm5,xmm5
       jne       near ptr M03_L12
       vpcmpnequb k1,xmm3,xmm4
       vpmovm2b  xmm5,k1
       vptest    xmm5,xmm5
       je        short M03_L11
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
       jne       near ptr M03_L12
M03_L11:
       add       rdx,10
       add       rax,10
       cmp       rdx,r10
       jbe       near ptr M03_L10
       test      r8b,0F
       je        near ptr M03_L02
       vmovups   xmm3,[rcx]
       vmovups   xmm4,[r10]
       vmovaps   xmm5,xmm3
       vpternlogd xmm5,xmm4,dword bcst [7FFF58A8CB94],0A8
       vptest    xmm5,xmm5
       jne       short M03_L12
       vpcmpnequb k1,xmm3,xmm4
       vpmovm2b  xmm5,k1
       vptest    xmm5,xmm5
       je        near ptr M03_L02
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
       je        near ptr M03_L02
M03_L12:
       xor       eax,eax
       vzeroupper
       ret
; Total bytes of code 1078
```
```assembly
; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       cmp       r8,8
       jb        short M04_L06
       cmp       rcx,rdx
       je        short M04_L04
       cmp       r8,10
       jae       short M04_L01
       add       r8,0FFFFFFFFFFFFFFF8
       mov       rax,[rcx]
       sub       rax,[rdx]
       mov       rcx,[rcx+r8]
       sub       rcx,[rdx+r8]
       or        rax,rcx
       sete      al
       movzx     eax,al
M04_L00:
       ret
M04_L01:
       xor       eax,eax
       add       r8,0FFFFFFFFFFFFFFF0
       je        short M04_L03
       movups    xmm0,[rcx]
       movups    xmm1,[rdx]
       pcmpeqb   xmm0,xmm1
       pmovmskb  r10d,xmm0
       cmp       r10d,0FFFF
       jne       short M04_L05
M04_L02:
       add       rax,10
       cmp       r8,rax
       ja        short M04_L10
M04_L03:
       movups    xmm0,[rcx+r8]
       movups    xmm1,[rdx+r8]
       pcmpeqb   xmm0,xmm1
       pmovmskb  eax,xmm0
       cmp       eax,0FFFF
       jne       short M04_L05
M04_L04:
       mov       eax,1
       ret
M04_L05:
       xor       eax,eax
       ret
M04_L06:
       cmp       r8,4
       jb        short M04_L07
       add       r8,0FFFFFFFFFFFFFFFC
       mov       eax,[rcx]
       sub       eax,[rdx]
       mov       ecx,[rcx+r8]
       sub       ecx,[rdx+r8]
       or        eax,ecx
       sete      al
       movzx     eax,al
       jmp       short M04_L00
M04_L07:
       xor       eax,eax
       mov       r10,r8
       and       r10,2
       je        short M04_L08
       movzx     eax,word ptr [rcx]
       movzx     r9d,word ptr [rdx]
       sub       eax,r9d
M04_L08:
       test      r8b,1
       je        short M04_L09
       movzx     ecx,byte ptr [rcx+r10]
       movzx     edx,byte ptr [rdx+r10]
       sub       ecx,edx
       or        eax,ecx
M04_L09:
       test      eax,eax
       sete      al
       movzx     eax,al
       jmp       near ptr M04_L00
M04_L10:
       movups    xmm0,[rcx+rax]
       movups    xmm1,[rdx+rax]
       pcmpeqb   xmm0,xmm1
       pmovmskb  r10d,xmm0
       cmp       r10d,0FFFF
       jne       short M04_L05
       jmp       near ptr M04_L02
; Total bytes of code 237
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.StringViewExtensionsBenchmarks.Utf8_StartsWith_OrdinalIgnoreCase_Cyrillic()
;         => ReadOnlyUtf8StringView.FromUtf8Span(_utf8CyrillicA).StartsWith(_utf8CyrillicPrefixUpper, StringComparison.OrdinalIgnoreCase);
;            ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       sub       rsp,48
       xor       eax,eax
       mov       [rsp+28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rsp+30],xmm4
       mov       [rsp+40],rax
       mov       rdx,[rcx+68]
       test      rdx,rdx
       je        short M00_L02
       lea       r8,[rdx+10]
       mov       edx,[rdx+8]
M00_L00:
       mov       rcx,[rcx+78]
       test      rcx,rcx
       je        short M00_L03
       lea       rax,[rcx+10]
       mov       ecx,[rcx+8]
M00_L01:
       mov       [rsp+38],r8
       mov       [rsp+40],edx
       mov       [rsp+28],rax
       mov       [rsp+30],ecx
       lea       rcx,[rsp+38]
       lea       rdx,[rsp+28]
       mov       r8d,5
       call      qword ptr [7FFF58E04120]; SharpFFI.Primitives.Utf8.Utf8StringViewExtensions.StartsWithCore(System.ReadOnlySpan`1<Byte>, System.ReadOnlySpan`1<Byte>, System.StringComparison)
       nop
       add       rsp,48
       ret
M00_L02:
       xor       r8d,r8d
       xor       edx,edx
       jmp       short M00_L00
M00_L03:
       xor       eax,eax
       xor       ecx,ecx
       jmp       short M00_L01
; Total bytes of code 117
```
```assembly
; SharpFFI.Primitives.Utf8.Utf8StringViewExtensions.StartsWithCore(System.ReadOnlySpan`1<Byte>, System.ReadOnlySpan`1<Byte>, System.StringComparison)
;         if (comparisonType == StringComparison.Ordinal)
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             return span.StartsWith(value);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         if ((uint)comparisonType > (uint)StringComparison.OrdinalIgnoreCase)
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             ThrowInvalidStringComparison(comparisonType);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         if (comparisonType == StringComparison.OrdinalIgnoreCase && Ascii.IsValid(span) && Ascii.IsValid(value))
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             return value.Length <= span.Length && Ascii.EqualsIgnoreCase(span[..value.Length], value);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         char[]? rentedA = null;
;         ^^^^^^^^^^^^^^^^^^^^^^^
;         char[]? rentedB = null;
;         ^^^^^^^^^^^^^^^^^^^^^^^
;         var stackA = span.Length <= 256 ? stackalloc char[256] : default;
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         var stackB = value.Length <= 256 ? stackalloc char[256] : default;
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             var bufA = span.Length <= 256 ? stackA : (rentedA = ArrayPool<char>.Shared.Rent(span.Length));
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             var bufB = value.Length <= 256 ? stackB : (rentedB = ArrayPool<char>.Shared.Rent(value.Length));
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             var charsA = bufA[..Encoding.UTF8.GetChars(span, bufA)];
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;     }
;     ^
;             if (rentedA is not null) ArrayPool<char>.Shared.Return(rentedA);
;             ^^^^^^^^^^^^^^^^^^^^^^^^
;             if (rentedB is not null) ArrayPool<char>.Shared.Return(rentedB);
;             ^^^^^^^^^^^^^^^^^^^^^^^^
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
       sub       rsp,118
       lea       rbp,[rsp+40]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu32 [rbp+40],zmm4
       vmovdqu32 [rbp+80],zmm4
       vmovdqa32 [rbp+0C0],xmm4
       xor       eax,eax
       mov       [rbp+0D0],rax
       mov       rax,16253BE024D5
       mov       [rbp+8],rax
       mov       ebx,r8d
       mov       rsi,[rdx]
       mov       edi,[rdx+8]
       mov       r14,[rcx]
       mov       r15d,[rcx+8]
       cmp       ebx,4
       je        near ptr M01_L20
       cmp       ebx,5
       ja        near ptr M01_L26
       cmp       ebx,5
       jne       short M01_L00
       mov       rcx,r14
       mov       edx,r15d
       call      qword ptr [7FFF58E04228]; System.Text.Ascii.IsValidCore[[System.Byte, System.Private.CoreLib]](Byte ByRef, Int32)
       test      eax,eax
       jne       near ptr M01_L27
M01_L00:
       xor       ecx,ecx
       mov       [rbp+38],rcx
       mov       [rbp+30],rcx
       cmp       r15d,100
       jg        near ptr M01_L31
       test      [rsp],esp
       sub       rsp,200
       lea       rcx,[rsp+40]
       vxorps    ymm0,ymm0,ymm0
       vmovdqu32 [rcx],zmm0
       vmovdqu32 [rcx+40],zmm0
       vmovdqu32 [rcx+80],zmm0
       vmovdqu32 [rcx+0C0],zmm0
       vmovdqu32 [rcx+100],zmm0
       vmovdqu32 [rcx+140],zmm0
       vmovdqu32 [rcx+180],zmm0
       vmovdqu32 [rcx+1C0],zmm0
       mov       r13,rcx
       mov       r12d,100
M01_L01:
       cmp       edi,100
       jg        near ptr M01_L32
       test      [rsp],esp
       sub       rsp,200
       lea       rcx,[rsp+40]
       vxorps    ymm0,ymm0,ymm0
       vmovdqu32 [rcx],zmm0
       vmovdqu32 [rcx+40],zmm0
       vmovdqu32 [rcx+80],zmm0
       vmovdqu32 [rcx+0C0],zmm0
       vmovdqu32 [rcx+100],zmm0
       vmovdqu32 [rcx+140],zmm0
       vmovdqu32 [rcx+180],zmm0
       vmovdqu32 [rcx+1C0],zmm0
       mov       rax,rcx
       mov       r8d,100
M01_L02:
       cmp       r15d,100
       jg        near ptr M01_L07
M01_L03:
       cmp       edi,100
       jg        near ptr M01_L09
       mov       [rbp+18],rax
       mov       [rbp+90],r8d
M01_L04:
       mov       rcx,1A6BF000108
       mov       r10,[rcx]
       mov       [rbp+10],r10
       mov       [rbp+28],r10
       mov       [rbp+0D0],r14
       mov       [rbp+0C8],r13
       mov       r9,r13
       mov       [rbp+88],r9
       lea       rcx,[rbp+0C0]
       mov       [rsp+20],rcx
       lea       rcx,[rbp+0B8]
       mov       [rsp+28],rcx
       mov       rcx,r14
       mov       edx,r15d
       mov       r8,r9
       mov       r9d,r12d
       call      qword ptr [7FFF58BE4E70]; System.Text.Unicode.Utf8Utility.TranscodeToUtf16(Byte*, Int32, Char*, Int32, Byte* ByRef, Char* ByRef)
       mov       ecx,[rbp+0C0]
       sub       ecx,r14d
       mov       rax,[rbp+0B8]
       mov       r9,[rbp+88]
       sub       rax,r9
       mov       r10,rax
       shr       r10,3F
       add       rax,r10
       sar       rax,1
       cmp       ecx,r15d
       jne       near ptr M01_L13
       mov       r15d,eax
M01_L05:
       xor       ecx,ecx
       mov       [rbp+0D0],rcx
       mov       [rbp+0C8],rcx
       cmp       r15d,r12d
       ja        near ptr M01_L15
       mov       r14,[rbp+10]
       mov       [rbp+0B0],rsi
       mov       r12,[rbp+18]
       mov       [rbp+0A8],r12
       mov       rax,r12
       mov       [rbp+80],rax
       lea       rcx,[rbp+0A0]
       mov       [rsp+20],rcx
       lea       rcx,[rbp+98]
       mov       [rsp+28],rcx
       mov       rcx,rsi
       mov       edx,edi
       mov       r8,rax
       mov       r9d,[rbp+90]
       call      qword ptr [7FFF58BE4E70]; System.Text.Unicode.Utf8Utility.TranscodeToUtf16(Byte*, Int32, Char*, Int32, Byte* ByRef, Char* ByRef)
       mov       ecx,[rbp+0A0]
       sub       ecx,esi
       mov       rax,[rbp+98]
       mov       r9,[rbp+80]
       sub       rax,r9
       mov       r10,rax
       shr       r10,3F
       add       rax,r10
       sar       rax,1
       cmp       ecx,edi
       jne       near ptr M01_L14
M01_L06:
       xor       ecx,ecx
       mov       [rbp+0B0],rcx
       mov       [rbp+0A8],rcx
       cmp       eax,[rbp+90]
       ja        near ptr M01_L15
       mov       [rbp+70],r13
       mov       [rbp+78],r15d
       mov       [rbp+60],r12
       mov       [rbp+68],eax
       lea       rcx,[rbp+70]
       lea       rdx,[rbp+60]
       mov       r8d,ebx
       call      qword ptr [7FFF58E041F8]; System.MemoryExtensions.StartsWith(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>, System.StringComparison)
       mov       ebx,eax
       jmp       near ptr M01_L16
M01_L07:
       mov       [rbp+20],rax
       mov       [rbp+94],r8d
       mov       rcx,1A6BF0002B0
       mov       rcx,[rcx]
       mov       edx,r15d
       call      qword ptr [7FFF58C09838]; Precode of System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Rent(Int32)
       mov       [rbp+38],rax
       test      rax,rax
       je        short M01_L11
       lea       r13,[rax+10]
       mov       r12d,[rax+8]
M01_L08:
       mov       rax,[rbp+20]
       mov       r8d,[rbp+94]
       jmp       near ptr M01_L03
M01_L09:
       mov       rcx,1A6BF0002B0
       mov       rcx,[rcx]
       mov       edx,edi
       call      qword ptr [7FFF58C09838]; Precode of System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Rent(Int32)
       mov       [rbp+30],rax
       test      rax,rax
       je        short M01_L12
       lea       rcx,[rax+10]
       mov       r8d,[rax+8]
M01_L10:
       mov       [rbp+18],rcx
       mov       [rbp+90],r8d
       jmp       near ptr M01_L04
M01_L11:
       xor       r13d,r13d
       xor       r12d,r12d
       jmp       short M01_L08
M01_L12:
       xor       ecx,ecx
       xor       r8d,r8d
       jmp       short M01_L10
M01_L13:
       mov       [rsp+20],r12d
       mov       [rsp+28],ecx
       mov       [rsp+30],eax
       mov       dword ptr [rsp+38],1
       mov       rcx,[rbp+28]
       mov       rdx,r14
       mov       r8d,r15d
       call      qword ptr [7FFF58E069E8]
       mov       r15d,eax
       jmp       near ptr M01_L05
M01_L14:
       mov       r10d,[rbp+90]
       mov       [rsp+20],r10d
       mov       [rsp+28],ecx
       mov       [rsp+30],eax
       mov       dword ptr [rsp+38],1
       mov       rcx,r14
       mov       rdx,rsi
       mov       r8d,edi
       call      qword ptr [7FFF58E069E8]
       jmp       near ptr M01_L06
M01_L15:
       call      qword ptr [7FFF58BE7D50]
       int       3
M01_L16:
       cmp       qword ptr [rbp+38],0
       jne       near ptr M01_L33
M01_L17:
       cmp       qword ptr [rbp+30],0
       jne       near ptr M01_L34
M01_L18:
       mov       eax,ebx
       mov       r8,16253BE024D5
       cmp       [rbp+8],r8
       je        short M01_L19
       call      CORINFO_HELP_FAIL_FAST
M01_L19:
       nop
       lea       rsp,[rbp+0D8]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L20:
       cmp       edi,r15d
       jg        short M01_L23
       mov       r8d,edi
       cmp       r8,4
       jne       short M01_L21
       mov       eax,[r14]
       cmp       eax,[rsi]
       sete      al
       movzx     eax,al
       jmp       short M01_L22
M01_L21:
       mov       rcx,r14
       mov       rdx,rsi
       call      qword ptr [7FFF58A1C330]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
M01_L22:
       jmp       short M01_L24
M01_L23:
       xor       eax,eax
M01_L24:
       mov       r8,16253BE024D5
       cmp       [rbp+8],r8
       je        short M01_L25
       call      CORINFO_HELP_FAIL_FAST
M01_L25:
       nop
       lea       rsp,[rbp+0D8]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L26:
       mov       ecx,ebx
       call      qword ptr [7FFF58E04150]
       int       3
M01_L27:
       mov       rcx,rsi
       mov       edx,edi
       call      qword ptr [7FFF58E04228]; System.Text.Ascii.IsValidCore[[System.Byte, System.Private.CoreLib]](Byte ByRef, Int32)
       test      eax,eax
       je        near ptr M01_L00
       cmp       edi,r15d
       jg        short M01_L29
       mov       [rbp+50],r14
       mov       [rbp+58],edi
       mov       [rbp+40],rsi
       mov       [rbp+48],edi
       lea       rcx,[rbp+50]
       lea       rdx,[rbp+40]
       call      qword ptr [7FFF58E04198]
       mov       r8,16253BE024D5
       cmp       [rbp+8],r8
       je        short M01_L28
       call      CORINFO_HELP_FAIL_FAST
M01_L28:
       nop
       lea       rsp,[rbp+0D8]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L29:
       xor       eax,eax
       mov       r8,16253BE024D5
       cmp       [rbp+8],r8
       je        short M01_L30
       call      CORINFO_HELP_FAIL_FAST
M01_L30:
       nop
       lea       rsp,[rbp+0D8]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L31:
       xor       r13d,r13d
       xor       r12d,r12d
       jmp       near ptr M01_L01
M01_L32:
       xor       eax,eax
       mov       [rbp+20],rax
       xor       r8d,r8d
       mov       [rbp+94],r8d
       mov       rax,[rbp+20]
       mov       r8d,[rbp+94]
       jmp       near ptr M01_L02
M01_L33:
       mov       rcx,1A6BF0002B0
       mov       rcx,[rcx]
       mov       rdx,[rbp+38]
       xor       r8d,r8d
       call      qword ptr [7FFF58C09840]; Precode of System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Return(Char[], Boolean)
       jmp       near ptr M01_L17
M01_L34:
       mov       rcx,1A6BF0002B0
       mov       rcx,[rcx]
       mov       rdx,[rbp+30]
       xor       r8d,r8d
       call      qword ptr [7FFF58C09840]; Precode of System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Return(Char[], Boolean)
       jmp       near ptr M01_L18
       sub       rsp,48
       cmp       qword ptr [rbp+38],0
       je        short M01_L35
       mov       rcx,1A6BF0002B0
       mov       rcx,[rcx]
       mov       rdx,[rbp+38]
       xor       r8d,r8d
       call      qword ptr [7FFF58C09840]; Precode of System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Return(Char[], Boolean)
M01_L35:
       cmp       qword ptr [rbp+30],0
       je        short M01_L36
       mov       rcx,1A6BF0002B0
       mov       rcx,[rcx]
       mov       rdx,[rbp+30]
       xor       r8d,r8d
       call      qword ptr [7FFF58C09840]; Precode of System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Return(Char[], Boolean)
M01_L36:
       nop
       add       rsp,48
       ret
; Total bytes of code 1435
```
```assembly
; System.Text.Ascii.IsValidCore[[System.Byte, System.Private.CoreLib]](Byte ByRef, Int32)
       cmp       edx,10
       jl        short M02_L01
       mov       eax,edx
       add       rax,rcx
       cmp       edx,20
       jle       near ptr M02_L06
       cmp       edx,40
       jle       near ptr M02_L07
       cmp       edx,80
       jle       near ptr M02_L11
       vmovups   ymm0,[rcx]
       vmovups   ymm1,[rcx+20]
       vpternlogd ymm0,ymm1,[rcx+40],0FE
       vpor      ymm0,ymm0,[rcx+60]
       vptest    ymm0,ymmword ptr [7FFF58A90960]
       je        near ptr M02_L08
M02_L00:
       xor       eax,eax
       vzeroupper
       ret
M02_L01:
       movsxd    rax,edx
       cmp       rax,8
       jge       short M02_L05
       cmp       edx,4
       jl        short M02_L02
       mov       eax,[rcx]
       add       edx,0FFFFFFFC
       movsxd    rdx,edx
       or        eax,[rcx+rdx]
       test      eax,80808080
       sete      dl
       movzx     edx,dl
       jmp       near ptr M02_L12
M02_L02:
       xor       eax,eax
       jmp       short M02_L04
M02_L03:
       cmp       byte ptr [rcx+rax],7F
       ja        short M02_L00
       inc       rax
M02_L04:
       mov       r8d,edx
       cmp       rax,r8
       jb        short M02_L03
       mov       eax,1
       vzeroupper
       ret
M02_L05:
       mov       rax,[rcx]
       movsxd    rdx,edx
       or        rax,[rcx+rdx-8]
       mov       rcx,8080808080808080
       test      rcx,rax
       sete      dl
       movzx     edx,dl
       jmp       near ptr M02_L12
M02_L06:
       vmovups   xmm0,[rcx]
       vmovups   xmm1,[rax-10]
       vpternlogd xmm0,xmm1,dword bcst [7FFF58A90960],0A8
       vptest    xmm0,xmm0
       sete      dl
       movzx     edx,dl
       jmp       near ptr M02_L12
M02_L07:
       vmovups   ymm0,[rcx]
       vmovups   ymm1,[rax-20]
       vpternlogd ymm0,ymm1,dword bcst [7FFF58A90960],0A8
       vptest    ymm0,ymm0
       sete      dl
       movzx     edx,dl
       jmp       short M02_L12
M02_L08:
       mov       r8,rcx
       and       r8,1F
       neg       r8
       add       r8,80
       mov       edx,edx
       add       rdx,0FFFFFFFFFFFFFF80
       jmp       short M02_L10
M02_L09:
       lea       r10,[rcx+r8]
       vmovups   ymm0,[r10]
       vmovups   ymm1,[r10+20]
       vpternlogd ymm0,ymm1,[r10+40],0FE
       vpor      ymm0,ymm0,[r10+60]
       vptest    ymm0,ymmword ptr [7FFF58A90960]
       jne       near ptr M02_L00
       add       r8,80
M02_L10:
       cmp       r8,rdx
       jb        short M02_L09
       add       rcx,rdx
M02_L11:
       vmovups   ymm0,[rcx]
       vmovups   ymm1,[rcx+20]
       vpternlogd ymm0,ymm1,[rax-40],0FE
       vpor      ymm0,ymm0,[rax-20]
       vptest    ymm0,ymmword ptr [7FFF58A90960]
       sete      dl
       movzx     edx,dl
M02_L12:
       movzx     eax,dl
       vzeroupper
       ret
; Total bytes of code 386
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
       jb        near ptr M03_L05
       cmp       rax,40
       jb        near ptr M03_L03
       lea       r11,[rax-40]
       vmovups   zmm0,[rcx]
       vbroadcastss zmm1,dword ptr [7FFF58A8E200]
       vptestmd  k1,zmm0,zmm1
       kortestw  k1,k1
       jne       near ptr M03_L05
       vmovaps   zmm2,zmm0
       vpmovzxbw zmm2,ymm2
       vextracti32x8 ymm0,zmm0,1
       vpmovzxbw zmm0,ymm0
       vmovups   [r8],zmm2
       vmovups   [r8+40],zmm0
       lea       rbx,[r8+80]
       test      bl,1
       jne       short M03_L02
       and       rbx,0FFFFFFFFFFFFFFC0
       mov       r10,rbx
       sub       r10,r8
       shr       r10,1
M03_L00:
       cmp       r10,r11
       ja        near ptr M03_L05
M03_L01:
       vmovups   zmm0,[rcx+r10]
       vptestmd  k1,zmm0,zmm1
       kortestw  k1,k1
       jne       near ptr M03_L05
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
       jmp       short M03_L05
M03_L02:
       mov       r10d,40
       jmp       short M03_L00
M03_L03:
       cmp       rax,20
       jae       near ptr M03_L38
       lea       r11,[rax-10]
       vmovups   xmm0,[rcx]
       vptest    xmm0,xmmword ptr [7FFF58A8E210]
       jne       short M03_L05
       vpmovzxbw xmm1,xmm0
       vpsrldq   xmm0,xmm0,8
       vpmovzxbw xmm0,xmm0
       vmovups   [r8],xmm1
       vmovups   [r8+10],xmm0
       lea       rbx,[r8+20]
       test      bl,1
       jne       near ptr M03_L42
       and       rbx,0FFFFFFFFFFFFFFF0
       mov       r10,rbx
       sub       r10,r8
       shr       r10,1
M03_L04:
       cmp       r10,r11
       jbe       near ptr M03_L31
M03_L05:
       sub       rax,r10
       cmp       rax,4
       jb        near ptr M03_L32
       lea       r11,[r10+rax-4]
M03_L06:
       mov       ebx,[rcx+r10]
       test      ebx,80808080
       je        near ptr M03_L43
M03_L07:
       movzx     eax,bl
       test      al,80
       je        near ptr M03_L46
M03_L08:
       add       rcx,r10
       lea       r8,[r8+r10*2]
       cmp       r10d,edx
       je        near ptr M03_L47
       sub       edx,r10d
       sub       r9d,r10d
       cmp       edx,4
       jl        near ptr M03_L62
       mov       edx,edx
       lea       rdx,[rcx+rdx-4]
M03_L09:
       mov       eax,[rcx]
M03_L10:
       test      eax,80808080
       je        near ptr M03_L48
M03_L11:
       test      al,80
       jne       short M03_L15
       cmp       r9d,3
       jl        near ptr M03_L19
       mov       r10d,1
       movzx     r11d,al
       mov       [r8],r11w
       test      eax,8000
       je        near ptr M03_L18
M03_L12:
       add       rcx,r10
       lea       r8,[r8+r10*2]
       sub       r9d,r10d
M03_L13:
       cmp       rcx,rdx
       ja        near ptr M03_L28
M03_L14:
       mov       eax,[rcx]
M03_L15:
       lea       r10d,[rax-80C0]
       test      r10d,0C0E0
       jne       near ptr M03_L23
       cmp       al,0C2
       jb        near ptr M03_L37
       mov       r10d,eax
       and       r10d,0C0FF0000
       add       r10d,7F3E0000
       cmp       r10d,1D0000
       ja        short M03_L17
M03_L16:
       cmp       r9d,2
       jl        near ptr M03_L28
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
       ja        near ptr M03_L28
       mov       eax,[rcx]
       mov       r10d,eax
       and       r10d,0C0FF
       add       r10d,0FFFF7F3E
       cmp       r10d,1D
       ja        near ptr M03_L10
       mov       r10d,eax
       and       r10d,0C0FF0000
       add       r10d,7F3E0000
       cmp       r10d,1D0000
       jbe       short M03_L16
M03_L17:
       mov       r10d,eax
       shr       r10d,8
       movzx     r10d,r10b
       movzx     r11d,al
       shl       r11d,6
       lea       r10d,[r10+r11-3080]
       test      eax,800000
       jne       near ptr M03_L22
       test      eax,eax
       jge       near ptr M03_L34
       cmp       r9d,2
       jl        near ptr M03_L28
       mov       [r8],r10w
       shr       eax,10
       movzx     r10d,al
       mov       [r8+2],r10w
       add       rcx,3
       add       r8,4
       add       r9d,0FFFFFFFE
       cmp       rdx,rcx
       jb        near ptr M03_L28
       jmp       near ptr M03_L14
M03_L18:
       mov       r10d,2
       mov       r11d,eax
       shr       r11d,8
       movzx     ebx,r11b
       mov       [r8+2],bx
       test      eax,800000
       jne       near ptr M03_L12
       mov       r10d,3
       shr       r11d,8
       movzx     eax,r11b
       mov       [r8+4],ax
       jmp       near ptr M03_L12
M03_L19:
       test      r9d,r9d
       je        short M03_L20
       inc       rcx
       mov       r10,r8
       lea       r8,[r10+2]
       movzx     r11d,al
       mov       [r10],r11w
       dec       r9d
       test      eax,8000
       jne       near ptr M03_L13
       test      r9d,r9d
       je        short M03_L20
       inc       rcx
       mov       r9d,eax
       shr       r9d,8
       mov       r10,r8
       lea       r8,[r10+2]
       movzx     r9d,r9b
       mov       [r10],r9w
       test      eax,800000
       jne       short M03_L21
M03_L20:
       mov       eax,1
       jmp       near ptr M03_L30
M03_L21:
       xor       r9d,r9d
       jmp       near ptr M03_L13
M03_L22:
       test      r9d,r9d
       je        near ptr M03_L28
       mov       [r8],r10w
       add       rcx,2
       add       r8,2
       dec       r9d
       cmp       rdx,rcx
       jb        near ptr M03_L28
       mov       eax,[rcx]
M03_L23:
       lea       r10d,[rax-8080E0]
       test      r10d,0C0C0F0
       jne       near ptr M03_L36
M03_L24:
       test      eax,200F
       je        near ptr M03_L37
       lea       r10d,[rax-200D]
       test      r10d,200F
       je        near ptr M03_L37
       test      r9d,r9d
       je        short M03_L20
       lea       r10d,[rax+20000000]
       test      r10d,0F0000000
       je        near ptr M03_L54
M03_L25:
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
M03_L26:
       test      eax,eax
       jge       near ptr M03_L33
M03_L27:
       cmp       rcx,rdx
       jbe       near ptr M03_L55
M03_L28:
       sub       edx,ecx
       add       edx,4
       test      edx,edx
       jg        near ptr M03_L58
M03_L29:
       xor       eax,eax
M03_L30:
       mov       rdx,[rsp+38]
       mov       [rdx],rcx
       mov       r10,[rsp+40]
       mov       [r10],r8
       vzeroupper
       pop       rbx
       pop       rsi
       ret
M03_L31:
       vmovups   xmm0,[rcx+r10]
       vptest    xmm0,xmmword ptr [7FFF58A8E210]
       jne       near ptr M03_L05
       vpmovzxbw xmm1,xmm0
       vpsrldq   xmm0,xmm0,8
       vpmovzxbw xmm0,xmm0
       vmovups   [rbx],xmm1
       vmovups   [rbx+10],xmm0
       add       r10,10
       add       rbx,20
       cmp       r10,r11
       jbe       short M03_L31
       jmp       near ptr M03_L05
M03_L32:
       test      al,2
       je        near ptr M03_L45
       movzx     ebx,word ptr [rcx+r10]
       test      ebx,80808080
       jne       near ptr M03_L07
       jmp       near ptr M03_L44
M03_L33:
       test      r9d,r9d
       je        near ptr M03_L20
       shr       eax,18
       mov       [r8],ax
       inc       rcx
       add       r8,2
       dec       r9d
       jmp       near ptr M03_L27
M03_L34:
       cmp       r9d,3
       jl        near ptr M03_L28
       mov       [r8],r10w
       shr       eax,10
       movzx     r10d,al
       mov       [r8+2],r10w
       shr       eax,8
       mov       [r8+4],ax
       add       rcx,4
       add       r8,6
       add       r9d,0FFFFFFFD
M03_L35:
       cmp       rcx,rdx
       jbe       near ptr M03_L09
       jmp       near ptr M03_L28
M03_L36:
       lea       r10d,[rax+7F7F7F10]
       test      r10d,0C0C0C0F8
       je        near ptr M03_L57
M03_L37:
       mov       eax,3
       jmp       near ptr M03_L30
M03_L38:
       lea       r11,[rax-20]
       vmovups   ymm0,[rcx]
       vptest    ymm0,ymmword ptr [7FFF58A8E220]
       jne       near ptr M03_L05
       vmovaps   ymm1,ymm0
       vpmovzxbw ymm1,xmm1
       vextracti128 xmm0,ymm0,1
       vpmovzxbw ymm0,xmm0
       vmovups   [r8],ymm1
       vmovups   [r8+20],ymm0
       lea       rbx,[r8+40]
       test      bl,1
       jne       short M03_L39
       and       rbx,0FFFFFFFFFFFFFFE0
       mov       r10,rbx
       sub       r10,r8
       shr       r10,1
       jmp       short M03_L41
M03_L39:
       mov       r10d,20
       cmp       r10,r11
       ja        near ptr M03_L05
M03_L40:
       vmovups   ymm0,[rcx+r10]
       vptest    ymm0,ymmword ptr [7FFF58A8E220]
       jne       near ptr M03_L05
       vmovaps   ymm1,ymm0
       vpmovzxbw ymm1,xmm1
       vextracti128 xmm0,ymm0,1
       vpmovzxbw ymm0,xmm0
       vmovups   [rbx],ymm1
       vmovups   [rbx+20],ymm0
       add       r10,20
       add       rbx,40
M03_L41:
       cmp       r10,r11
       jbe       short M03_L40
       jmp       near ptr M03_L05
M03_L42:
       mov       r10d,10
       jmp       near ptr M03_L04
M03_L43:
       lea       rsi,[r8+r10*2]
       vmovd     xmm0,ebx
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [rsi],xmm0
       add       r10,4
       cmp       r10,r11
       jbe       near ptr M03_L06
       jmp       near ptr M03_L32
M03_L44:
       movzx     r11d,bl
       mov       [r8+r10*2],r11w
       mov       r11d,ebx
       shr       r11d,8
       mov       [r8+r10*2+2],r11w
       add       r10,2
M03_L45:
       test      al,1
       je        near ptr M03_L08
       movzx     ebx,byte ptr [rcx+r10]
       test      bl,80
       jne       near ptr M03_L08
       mov       [r8+r10*2],bx
       inc       r10
       jmp       near ptr M03_L08
M03_L46:
       movzx     eax,bl
       mov       [r8+r10*2],ax
       inc       r10
       shr       ebx,8
       jmp       near ptr M03_L07
M03_L47:
       mov       rdx,[rsp+38]
       mov       [rdx],rcx
       mov       r10,[rsp+40]
       mov       [r10],r8
       xor       eax,eax
       vzeroupper
       pop       rbx
       pop       rsi
       ret
M03_L48:
       cmp       r9d,4
       jl        near ptr M03_L28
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
       jbe       short M03_L49
       mov       r10d,r9d
M03_L49:
       shr       r10d,3
       xor       r11d,r11d
       jmp       short M03_L51
M03_L50:
       mov       eax,[rcx]
       mov       ebx,[rcx+4]
       mov       esi,eax
       or        esi,ebx
       test      esi,80808080
       jne       short M03_L52
       add       rcx,8
       vmovd     xmm0,eax
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       vmovd     xmm0,ebx
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8+8],xmm0
       add       r8,10
       inc       r11d
M03_L51:
       cmp       r11d,r10d
       jb        short M03_L50
       jmp       near ptr M03_L56
M03_L52:
       test      eax,80808080
       jne       short M03_L53
       vmovd     xmm0,eax
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       mov       eax,ebx
       add       rcx,4
       add       r8,8
       add       r9d,0FFFFFFFC
M03_L53:
       shl       r11d,3
       sub       r9d,r11d
       jmp       near ptr M03_L11
M03_L54:
       cmp       r9d,1
       jle       near ptr M03_L25
       mov       r10,rdx
       sub       r10,rcx
       cmp       r10,3
       jl        near ptr M03_L25
       mov       r10d,[rcx+3]
       lea       r11d,[r10-8080E0]
       test      r11d,0C0C0F0
       jne       near ptr M03_L25
       test      r10d,200F
       je        near ptr M03_L25
       lea       r11d,[r10-200D]
       test      r11d,200F
       je        near ptr M03_L25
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
       jmp       near ptr M03_L26
M03_L55:
       mov       eax,[rcx]
       lea       r10d,[rax-8080E0]
       test      r10d,0C0C0F0
       je        near ptr M03_L24
       jmp       near ptr M03_L10
M03_L56:
       lea       eax,[r11*8]
       sub       r9d,eax
       jmp       near ptr M03_L35
M03_L57:
       movzx     r10d,ax
       ror       r10d,8
       add       r10d,0FFFFF70
       cmp       r10d,3FFFFFF
       ja        near ptr M03_L37
       cmp       r9d,2
       jl        near ptr M03_L20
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
       jmp       near ptr M03_L35
M03_L58:
       movzx     eax,byte ptr [rcx]
       cmp       eax,7F
       ja        short M03_L60
       test      r9d,r9d
       je        near ptr M03_L20
       mov       [r8],ax
       inc       rcx
       add       r8,2
       dec       edx
M03_L59:
       dec       r9d
       jmp       near ptr M03_L62
M03_L60:
       add       eax,0FFFFFF3E
       cmp       al,1D
       ja        short M03_L61
       cmp       edx,2
       jl        near ptr M03_L65
       movzx     r10d,byte ptr [rcx+1]
       lea       r11d,[r10-80]
       movzx     r11d,r11b
       cmp       r11d,3F
       jg        near ptr M03_L37
       test      r9d,r9d
       je        near ptr M03_L20
       shl       eax,6
       add       eax,r10d
       mov       [r8],ax
       add       rcx,2
       add       r8,2
       add       edx,0FFFFFFFE
       jmp       short M03_L59
M03_L61:
       cmp       al,2D
       ja        near ptr M03_L64
       cmp       edx,3
       jl        near ptr M03_L63
       movzx     r10d,byte ptr [rcx+1]
       movzx     r11d,byte ptr [rcx+2]
       lea       ebx,[r10-80]
       movzx     ebx,bl
       cmp       ebx,3F
       jg        near ptr M03_L37
       lea       ebx,[r11-80]
       movzx     ebx,bl
       cmp       ebx,3F
       jg        near ptr M03_L37
       shl       eax,0C
       shl       r10d,6
       add       eax,r10d
       cmp       eax,20800
       jb        near ptr M03_L37
       add       eax,0FFFD2800
       cmp       eax,800
       jb        near ptr M03_L37
       test      r9d,r9d
       je        near ptr M03_L20
       add       r11d,eax
       add       r11d,0D780
       mov       [r8],r11w
       add       rcx,3
       add       r8,2
       add       edx,0FFFFFFFD
       jmp       near ptr M03_L59
M03_L62:
       test      edx,edx
       jg        near ptr M03_L58
       jmp       near ptr M03_L29
M03_L63:
       cmp       edx,2
       jl        near ptr M03_L65
       movzx     edx,byte ptr [rcx+1]
       lea       r10d,[rdx-80]
       movzx     r10d,r10b
       cmp       r10d,3F
       jg        near ptr M03_L37
       shl       eax,6
       add       eax,edx
       cmp       eax,820
       jb        near ptr M03_L37
       add       eax,0FFFFF4A0
       cmp       eax,1F
       ja        short M03_L65
       jmp       near ptr M03_L37
M03_L64:
       cmp       al,32
       ja        near ptr M03_L37
       cmp       edx,2
       jl        short M03_L65
       movzx     r10d,byte ptr [rcx+1]
       lea       r9d,[r10-80]
       movzx     r9d,r9b
       cmp       r9d,3F
       jg        near ptr M03_L37
       shl       eax,6
       lea       eax,[rax+r10-0C10]
       cmp       eax,0FF
       ja        near ptr M03_L37
       cmp       edx,3
       jl        short M03_L65
       movzx     eax,byte ptr [rcx+2]
       add       eax,0FFFFFF80
       movzx     eax,al
       cmp       eax,3F
       jg        near ptr M03_L37
       cmp       edx,4
       jl        short M03_L65
       movzx     eax,byte ptr [rcx+3]
       add       eax,0FFFFFF80
       movzx     eax,al
       cmp       eax,3F
       jle       near ptr M03_L20
       jmp       near ptr M03_L37
M03_L65:
       mov       eax,2
       jmp       near ptr M03_L30
; Total bytes of code 2624
```
```assembly
; System.MemoryExtensions.StartsWith(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>, System.StringComparison)
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rsi,rdx
       mov       edi,r8d
M04_L00:
       cmp       edi,5
       ja        short M04_L04
       cmp       edi,4
       jbe       short M04_L05
       mov       rcx,[rbx]
       mov       edx,[rbx+8]
       mov       rax,[rsi]
       mov       r8d,[rsi+8]
       cmp       r8d,edx
       jg        near ptr M04_L08
       cmp       r8d,8
       jl        short M04_L03
       cmp       r8d,20
       jge       short M04_L02
       cmp       r8d,10
       jl        short M04_L01
       mov       rdx,rax
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       jmp       qword ptr [7FFF58E06B08]
M04_L01:
       mov       rdx,rax
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       jmp       qword ptr [7FFF58E04240]; System.Globalization.Ordinal.EqualsIgnoreCase_Vector[[System.Runtime.Intrinsics.Vector128`1[[System.UInt16, System.Private.CoreLib]], System.Private.CoreLib]](Char ByRef, Char ByRef, Int32)
M04_L02:
       mov       rdx,rax
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       jmp       qword ptr [7FFF58E06AF0]
M04_L03:
       mov       rdx,rax
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       jmp       qword ptr [7FFF58E06B38]
M04_L04:
       mov       ecx,1B
       mov       edx,29
       call      qword ptr [7FFF58E06B20]
       int       3
M04_L05:
       mov       r8d,edi
       lea       rcx,[7FFF58A8E8A0]
       mov       ecx,[rcx+r8*4]
       lea       rdx,[M04_L00]
       add       rcx,rdx
       jmp       rcx
       call      qword ptr [7FFF58A1D308]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rcx,rax
       mov       r9d,edi
       and       r9d,1
       mov       rdx,rbx
       mov       r8,rsi
       cmp       [rcx],ecx
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       jmp       qword ptr [7FFF58CE6028]; System.Globalization.CompareInfo.IsPrefix(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>, System.Globalization.CompareOptions)
       mov       rcx,offset MT_System.Globalization.CompareInfo
       call      qword ptr [7FFF58A15728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,1A6BF001378
       mov       rcx,[rcx]
       mov       r9d,edi
       and       r9d,1
       mov       rdx,rbx
       mov       r8,rsi
       cmp       [rcx],ecx
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       jmp       qword ptr [7FFF58CE6028]; System.Globalization.CompareInfo.IsPrefix(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>, System.Globalization.CompareOptions)
       mov       rcx,[rbx]
       mov       r8d,[rbx+8]
       mov       rdx,[rsi]
       mov       eax,[rsi+8]
       cmp       eax,r8d
       jg        short M04_L06
       mov       r8d,eax
       add       r8,r8
       call      qword ptr [7FFF58A1C330]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       short M04_L07
M04_L06:
       xor       eax,eax
M04_L07:
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M04_L08:
       xor       eax,eax
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 332
```
```assembly
; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       cmp       r8,8
       jb        short M05_L06
       cmp       rcx,rdx
       je        short M05_L04
       cmp       r8,10
       jae       short M05_L01
       add       r8,0FFFFFFFFFFFFFFF8
       mov       rax,[rcx]
       sub       rax,[rdx]
       mov       rcx,[rcx+r8]
       sub       rcx,[rdx+r8]
       or        rax,rcx
       sete      al
       movzx     eax,al
M05_L00:
       ret
M05_L01:
       xor       eax,eax
       add       r8,0FFFFFFFFFFFFFFF0
       je        short M05_L03
       movups    xmm0,[rcx]
       movups    xmm1,[rdx]
       pcmpeqb   xmm0,xmm1
       pmovmskb  r10d,xmm0
       cmp       r10d,0FFFF
       jne       short M05_L05
M05_L02:
       add       rax,10
       cmp       r8,rax
       ja        short M05_L10
M05_L03:
       movups    xmm0,[rcx+r8]
       movups    xmm1,[rdx+r8]
       pcmpeqb   xmm0,xmm1
       pmovmskb  eax,xmm0
       cmp       eax,0FFFF
       jne       short M05_L05
M05_L04:
       mov       eax,1
       ret
M05_L05:
       xor       eax,eax
       ret
M05_L06:
       cmp       r8,4
       jb        short M05_L07
       add       r8,0FFFFFFFFFFFFFFFC
       mov       eax,[rcx]
       sub       eax,[rdx]
       mov       ecx,[rcx+r8]
       sub       ecx,[rdx+r8]
       or        eax,ecx
       sete      al
       movzx     eax,al
       jmp       short M05_L00
M05_L07:
       xor       eax,eax
       mov       r10,r8
       and       r10,2
       je        short M05_L08
       movzx     eax,word ptr [rcx]
       movzx     r9d,word ptr [rdx]
       sub       eax,r9d
M05_L08:
       test      r8b,1
       je        short M05_L09
       movzx     ecx,byte ptr [rcx+r10]
       movzx     edx,byte ptr [rdx+r10]
       sub       ecx,edx
       or        eax,ecx
M05_L09:
       test      eax,eax
       sete      al
       movzx     eax,al
       jmp       near ptr M05_L00
M05_L10:
       movups    xmm0,[rcx+rax]
       movups    xmm1,[rdx+rax]
       pcmpeqb   xmm0,xmm1
       pmovmskb  r10d,xmm0
       cmp       r10d,0FFFF
       jne       short M05_L05
       jmp       near ptr M05_L02
; Total bytes of code 237
```
```assembly
; System.Globalization.Ordinal.EqualsIgnoreCase_Vector[[System.Runtime.Intrinsics.Vector128`1[[System.UInt16, System.Private.CoreLib]], System.Private.CoreLib]](Char ByRef, Char ByRef, Int32)
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,150
       vmovaps   [rsp+140],xmm6
       movsxd    r9,r8d
       lea       rax,[r9-8]
       xor       r8d,r8d
       vbroadcastss xmm0,dword ptr [7FFF58A8EE50]
       vbroadcastss xmm1,dword ptr [7FFF58A8EE54]
       vbroadcastss xmm2,dword ptr [7FFF58A8EE58]
       vbroadcastss xmm3,dword ptr [7FFF58A8EE5C]
M06_L00:
       vmovups   xmm4,[rcx+r8*2]
       vmovups   xmm5,[rdx+r8*2]
       vmovaps   xmm16,xmm4
       vpternlogd xmm16,xmm3,xmm5,0C8
       vmovaps   [rsp+130],xmm16
       vxorps    xmm16,xmm16,xmm16
       vmovaps   [rsp+120],xmm16
       mov       r10,[rsp+130]
       mov       [rsp+108],r10
       mov       r10,[rsp+120]
       mov       [rsp+100],r10
       xor       r11d,r11d
       movzx     ebx,word ptr [rsp+108]
       cmp       bx,[rsp+100]
       jne       near ptr M06_L06
M06_L01:
       inc       r11d
       cmp       r11d,4
       jge       short M06_L02
       lea       rbx,[rsp+108]
       movsxd    rsi,r11d
       movzx     ebx,word ptr [rbx+rsi*2]
       lea       rdi,[rsp+100]
       cmp       bx,[rdi+rsi*2]
       je        short M06_L01
       jmp       short M06_L06
M06_L02:
       vxorps    xmm16,xmm16,xmm16
       vmovaps   [rsp+110],xmm16
       mov       r11,[rsp+138]
       mov       [rsp+0F8],r11
       mov       r11,[rsp+118]
       mov       [rsp+0F0],r11
       xor       r11d,r11d
       movzx     ebx,word ptr [rsp+0F8]
       cmp       bx,[rsp+0F0]
       jne       short M06_L04
M06_L03:
       inc       r11d
       cmp       r11d,4
       jge       near ptr M06_L08
       lea       rbx,[rsp+0F8]
       movsxd    rsi,r11d
       movzx     ebx,word ptr [rbx+rsi*2]
       lea       rdi,[rsp+0F0]
       cmp       bx,[rdi+rsi*2]
       je        short M06_L03
M06_L04:
       xor       r11d,r11d
M06_L05:
       test      r11d,r11d
       jne       near ptr M06_L25
M06_L06:
       vbroadcastss xmm3,dword ptr [7FFF58A8EE5C]
       vpand     xmm0,xmm3,xmm4
       vmovaps   [rsp+0A0],xmm0
       vxorps    xmm0,xmm0,xmm0
       vmovaps   [rsp+90],xmm0
       mov       rax,[rsp+0A0]
       mov       [rsp+78],rax
       mov       r10,[rsp+90]
       mov       [rsp+70],r10
       xor       eax,eax
       movzx     r11d,word ptr [rsp+78]
       cmp       r11w,[rsp+70]
       jne       near ptr M06_L13
M06_L07:
       inc       eax
       cmp       eax,4
       jge       short M06_L09
       lea       r11,[rsp+78]
       movsxd    rbx,eax
       movzx     r11d,word ptr [r11+rbx*2]
       lea       rsi,[rsp+70]
       cmp       r11w,[rsi+rbx*2]
       je        short M06_L07
       jmp       short M06_L13
M06_L08:
       mov       r11d,1
       jmp       near ptr M06_L05
M06_L09:
       vxorps    xmm0,xmm0,xmm0
       vmovaps   [rsp+80],xmm0
       mov       rax,[rsp+0A8]
       mov       [rsp+68],rax
       mov       rax,[rsp+88]
       mov       [rsp+60],rax
       xor       eax,eax
       movzx     r11d,word ptr [rsp+68]
       cmp       r11w,[rsp+60]
       jne       short M06_L11
M06_L10:
       inc       eax
       cmp       eax,4
       jge       short M06_L15
       lea       r11,[rsp+68]
       movsxd    rbx,eax
       movzx     r11d,word ptr [r11+rbx*2]
       lea       rsi,[rsp+60]
       cmp       r11w,[rsi+rbx*2]
       je        short M06_L10
M06_L11:
       xor       eax,eax
M06_L12:
       test      eax,eax
       jne       near ptr M06_L34
M06_L13:
       vpand     xmm0,xmm3,xmm5
       vmovaps   [rsp+50],xmm0
       mov       rax,[rsp+50]
       mov       [rsp+38],rax
       mov       [rsp+30],r10
       xor       eax,eax
       movzx     r10d,word ptr [rsp+38]
       cmp       r10w,[rsp+30]
       jne       near ptr M06_L20
M06_L14:
       inc       eax
       cmp       eax,4
       jge       short M06_L16
       lea       r10,[rsp+38]
       movsxd    r11,eax
       movzx     r10d,word ptr [r10+r11*2]
       lea       rbx,[rsp+30]
       cmp       r10w,[rbx+r11*2]
       je        short M06_L14
       jmp       short M06_L20
M06_L15:
       mov       eax,1
       jmp       short M06_L12
M06_L16:
       vxorps    xmm0,xmm0,xmm0
       vmovaps   [rsp+40],xmm0
       mov       rax,[rsp+58]
       mov       [rsp+28],rax
       mov       rax,[rsp+48]
       mov       [rsp+20],rax
       xor       eax,eax
       movzx     r10d,word ptr [rsp+28]
       cmp       r10w,[rsp+20]
       jne       short M06_L18
M06_L17:
       inc       eax
       cmp       eax,4
       jge       short M06_L24
       lea       r10,[rsp+28]
       movsxd    r11,eax
       movzx     r10d,word ptr [r10+r11*2]
       lea       rbx,[rsp+20]
       cmp       r10w,[rbx+r11*2]
       je        short M06_L17
M06_L18:
       xor       eax,eax
M06_L19:
       test      eax,eax
       jne       near ptr M06_L34
M06_L20:
       sub       r9d,r8d
       mov       eax,r9d
       mov       r10d,eax
       add       r8,r8
       add       rcx,r8
       add       r8,rdx
       test      eax,eax
       je        short M06_L22
M06_L21:
       cmp       word ptr [rcx],7F
       jbe       near ptr M06_L37
M06_L22:
       test      r10d,r10d
       je        near ptr M06_L41
       sub       eax,r10d
       sub       r9d,eax
       mov       edx,r9d
       call      qword ptr [7FFF58E04288]; System.Globalization.OrdinalCasing.CompareStringIgnoreCase(Char ByRef, Int32, Char ByRef, Int32)
       mov       ebx,eax
M06_L23:
       test      ebx,ebx
       sete      al
       movzx     eax,al
       vmovaps   xmm6,[rsp+140]
       add       rsp,150
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M06_L24:
       mov       eax,1
       jmp       short M06_L19
M06_L25:
       vpcmpnequw k1,xmm4,xmm5
       vpmovm2w  xmm6,k1
       vptest    xmm6,xmm6
       je        short M06_L26
       vpor      xmm4,xmm4,xmm0
       vpor      xmm5,xmm5,xmm0
       vpsubw    xmm16,xmm4,xmm1
       vpandd    xmm16,xmm16,xmm6
       vpcmpnleuw k1,xmm16,xmm2
       kortestb  k1,k1
       jne       near ptr M06_L34
       vpcmpeqw  k1,xmm4,xmm5
       kortestb  k1,k1
       jae       near ptr M06_L34
M06_L26:
       add       r8,8
       cmp       r8,rax
       jbe       near ptr M06_L00
       cmp       r8,r9
       je        near ptr M06_L33
       lea       r8,[r9-8]
       vmovups   xmm4,[rcx+r8*2]
       vmovups   xmm5,[rdx+r8*2]
       vmovaps   xmm16,xmm4
       vpternlogd xmm16,xmm3,xmm5,0C8
       vmovaps   [rsp+0E0],xmm16
       mov       rax,[rsp+0E0]
       mov       [rsp+0C8],rax
       mov       [rsp+0C0],r10
       xor       eax,eax
       cmp       eax,4
       jge       short M06_L28
M06_L27:
       lea       r10,[rsp+0C8]
       movsxd    r11,eax
       movzx     r10d,word ptr [r10+r11*2]
       lea       r11,[rsp+0C0]
       movsxd    rbx,eax
       cmp       r10w,[r11+rbx*2]
       jne       near ptr M06_L06
       inc       eax
       cmp       eax,4
       jl        short M06_L27
M06_L28:
       vxorps    xmm3,xmm3,xmm3
       vmovaps   [rsp+0D0],xmm3
       mov       rax,[rsp+0E8]
       mov       [rsp+0B8],rax
       mov       rax,[rsp+0D8]
       mov       [rsp+0B0],rax
       xor       eax,eax
       cmp       eax,4
       jge       short M06_L31
M06_L29:
       lea       r10,[rsp+0B8]
       movsxd    r11,eax
       movzx     r10d,word ptr [r10+r11*2]
       lea       r11,[rsp+0B0]
       movsxd    rbx,eax
       cmp       r10w,[r11+rbx*2]
       jne       short M06_L30
       inc       eax
       cmp       eax,4
       jl        short M06_L29
       jmp       short M06_L31
M06_L30:
       xor       eax,eax
       jmp       short M06_L32
M06_L31:
       mov       eax,1
M06_L32:
       test      eax,eax
       je        near ptr M06_L06
       vpcmpnequw k1,xmm4,xmm5
       vpmovm2w  xmm3,k1
       vptest    xmm3,xmm3
       je        short M06_L33
       vpor      xmm4,xmm4,xmm0
       vpor      xmm5,xmm5,xmm0
       vpsubw    xmm0,xmm4,xmm1
       vpand     xmm0,xmm0,xmm3
       vpcmpnleuw k1,xmm0,xmm2
       kortestb  k1,k1
       jne       short M06_L34
       vpcmpeqw  k1,xmm4,xmm5
       kortestb  k1,k1
       jae       short M06_L34
M06_L33:
       mov       eax,1
       vmovaps   xmm6,[rsp+140]
       add       rsp,150
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M06_L34:
       xor       eax,eax
       vmovaps   xmm6,[rsp+140]
       add       rsp,150
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M06_L35:
       movzx     edx,word ptr [rcx]
       cmp       dx,[r8]
       je        short M06_L36
       movzx     edx,word ptr [rcx]
       or        edx,20
       movzx     r11d,word ptr [r8]
       or        r11d,20
       cmp       edx,r11d
       jne       short M06_L38
       movzx     edx,word ptr [rcx]
       or        edx,20
       add       edx,0FFFFFF9F
       cmp       edx,19
       ja        short M06_L38
M06_L36:
       dec       r10d
       add       rcx,2
       add       r8,2
       test      r10d,r10d
       je        near ptr M06_L22
       jmp       near ptr M06_L21
M06_L37:
       cmp       word ptr [r8],7F
       jbe       short M06_L35
       jmp       near ptr M06_L22
M06_L38:
       movzx     r10d,word ptr [rcx]
       movzx     eax,word ptr [r8]
       movzx     r9d,word ptr [rcx]
       add       r9d,0FFFFFF9F
       cmp       r9d,19
       ja        short M06_L39
       add       r10d,0FFFFFFE0
M06_L39:
       movzx     ecx,word ptr [r8]
       add       ecx,0FFFFFF9F
       cmp       ecx,19
       ja        short M06_L40
       add       eax,0FFFFFFE0
M06_L40:
       mov       ebx,r10d
       sub       ebx,eax
       jmp       near ptr M06_L23
M06_L41:
       xor       ebx,ebx
       jmp       near ptr M06_L23
; Total bytes of code 1377
```
```assembly
; System.Globalization.CultureInfo.get_CurrentCulture()
       sub       rsp,28
       call      qword ptr [7FFFB653AEB0]
       mov       rax,[rax+10]
       test      rax,rax
       je        short M07_L01
M07_L00:
       add       rsp,28
       ret
M07_L01:
       call      qword ptr [7FFFB65397E8]
       mov       rcx,[rax+20]
       test      rcx,rcx
       jne       short M07_L02
       mov       rcx,[rax]
       test      rcx,rcx
       mov       rax,rcx
       jne       short M07_L00
       lea       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       add       rsp,28
       jmp       qword ptr [rax]
M07_L02:
       mov       rax,rcx
       jmp       short M07_L00
; Total bytes of code 69
```
```assembly
; System.Globalization.CompareInfo.IsPrefix(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>, System.Globalization.CompareOptions)
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,48
       xor       eax,eax
       mov       [rsp+28],rax
       xorps     xmm4,xmm4
       movaps    [rsp+30],xmm4
       mov       [rsp+40],rax
       mov       rsi,rcx
       mov       ebx,r9d
       mov       rdi,[r8]
       mov       ebp,[r8+8]
       mov       r14,[rdx]
       mov       r15d,[rdx+8]
       test      ebp,ebp
       je        short M08_L01
       test      ebx,0FFFFFFE0
       jne       near ptr M08_L07
       call      qword ptr [7FFFB6539488]
       cmp       byte ptr [rax],0
       jne       near ptr M08_L03
       call      qword ptr [7FFFB6539480]
       cmp       byte ptr [rax],0
       jne       short M08_L02
       mov       [rsp+38],r14
       mov       [rsp+40],r15d
       mov       [rsp+28],rdi
       mov       [rsp+30],ebp
       xor       edx,edx
       mov       [rsp+20],rdx
       lea       rdx,[rsp+38]
       lea       r8,[rsp+28]
       mov       rcx,rsi
       mov       r9d,ebx
       call      qword ptr [7FFFB6550390]; Precode of System.Globalization.CompareInfo.IcuStartsWith(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>, System.Globalization.CompareOptions, Int32*)
M08_L00:
       movzx     eax,al
       add       rsp,48
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M08_L01:
       mov       eax,1
       add       rsp,48
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M08_L02:
       mov       [rsp+38],r14
       mov       [rsp+40],r15d
       mov       [rsp+28],rdi
       mov       [rsp+30],ebp
       xor       edx,edx
       mov       [rsp+20],rdx
       lea       rdx,[rsp+38]
       lea       r8,[rsp+28]
       mov       rcx,rsi
       mov       r9d,ebx
       call      qword ptr [7FFFB6550488]
       jmp       short M08_L00
M08_L03:
       test      bl,1
       jne       short M08_L06
       cmp       ebp,r15d
       jg        short M08_L04
       mov       r8d,ebp
       add       r8,r8
       mov       rcx,r14
       mov       rdx,rdi
       call      qword ptr [7FFFB654D908]; Precode of System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       short M08_L05
M08_L04:
       xor       eax,eax
M08_L05:
       jmp       short M08_L00
M08_L06:
       cmp       ebp,r15d
       jg        near ptr M08_L12
       cmp       ebp,8
       jge       short M08_L11
       mov       r8d,ebp
       mov       rcx,r14
       mov       rdx,rdi
       lea       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       add       rsp,48
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       jmp       qword ptr [rax]
M08_L07:
       cmp       ebx,40000000
       jne       short M08_L10
       cmp       ebp,r15d
       jg        short M08_L08
       mov       r8d,ebp
       add       r8,r8
       mov       rcx,r14
       mov       rdx,rdi
       call      qword ptr [7FFFB654D908]; Precode of System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       short M08_L09
M08_L08:
       xor       eax,eax
M08_L09:
       jmp       near ptr M08_L00
M08_L10:
       cmp       ebx,10000000
       jne       short M08_L13
       cmp       ebp,r15d
       jg        short M08_L12
       cmp       ebp,8
       jge       short M08_L11
       mov       r8d,ebp
       mov       rcx,r14
       mov       rdx,rdi
       lea       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       add       rsp,48
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       jmp       qword ptr [rax]
M08_L11:
       mov       r8d,ebp
       mov       rcx,r14
       mov       rdx,rdi
       lea       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       add       rsp,48
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       jmp       qword ptr [rax]
M08_L12:
       xor       eax,eax
       jmp       near ptr M08_L00
M08_L13:
       mov       ecx,ebx
       call      qword ptr [7FFFB6550290]
       int       3
; Total bytes of code 441
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M09_L00
       ret
M09_L00:
       jmp       qword ptr [7FFF58A15C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.StringViewExtensionsBenchmarks.Utf8_IndexOf_Ordinal_Ascii()
;         => ReadOnlyUtf8StringView.FromUtf8Span(_utf8AsciiA).IndexOf(_utf8AsciiNeedleExact, StringComparison.Ordinal);
;            ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rdx,[rcx+28]
       test      rdx,rdx
       je        short M00_L02
       lea       r8,[rdx+10]
       mov       edx,[rdx+8]
M00_L00:
       mov       rcx,[rcx+48]
       test      rcx,rcx
       je        short M00_L03
       lea       r9,[rcx+10]
       mov       eax,[rcx+8]
M00_L01:
       mov       rcx,r8
       mov       r8,r9
       mov       r9d,eax
       jmp       qword ptr [7FFF58E04210]; System.SpanHelpers.IndexOf(Byte ByRef, Int32, Byte ByRef, Int32)
M00_L02:
       xor       r8d,r8d
       xor       edx,edx
       jmp       short M00_L00
M00_L03:
       xor       r9d,r9d
       xor       eax,eax
       jmp       short M00_L01
; Total bytes of code 61
```
```assembly
; System.SpanHelpers.IndexOf(Byte ByRef, Int32, Byte ByRef, Int32)
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,78
       vmovaps   [rsp+60],xmm6
       vmovaps   [rsp+50],xmm7
       vmovaps   [rsp+40],xmm8
       vmovaps   [rsp+30],xmm9
       mov       rdi,rcx
       mov       rbx,r8
       mov       r8d,edx
       mov       esi,r9d
       test      esi,esi
       je        near ptr M01_L07
       lea       ebp,[rsi-1]
       test      ebp,ebp
       je        near ptr M01_L08
       xor       r14d,r14d
       movzx     edx,byte ptr [rbx]
       mov       r15d,edx
       mov       r13d,r8d
       sub       r13d,ebp
       cmp       r13d,10
       jl        near ptr M01_L09
       lea       ecx,[r13-40]
       test      ecx,ecx
       jl        near ptr M01_L31
       movsxd    rcx,ebp
       movzx     ecx,byte ptr [rbx+rcx]
       mov       r8d,ebp
M01_L00:
       cmp       ecx,edx
       je        near ptr M01_L14
M01_L01:
       vpbroadcastb zmm0,edx
       vpbroadcastb zmm1,ecx
       mov       edx,r13d
       add       rdx,0FFFFFFFFFFFFFFC0
M01_L02:
       vpcmpeqb  k1,zmm0,[rdi+r14]
       lea       rcx,[r14+r8]
       vpcmpeqb  k2,zmm1,[rdi+rcx]
       kandq     k1,k1,k2
       vpmovm2b  zmm2,k1
       vptestmb  k1,zmm2,zmm2
       kortestq  k1,k1
       je        near ptr M01_L30
       vpmovb2m  k1,zmm2
       kmovq     rcx,k1
M01_L03:
       xor       eax,eax
       tzcnt     rax,rcx
       cmp       esi,2
       je        short M01_L05
       movsxd    r10,eax
       add       r10,r14
       add       r10,rdi
       mov       r9d,esi
       cmp       r9,8
       jb        near ptr M01_L16
       cmp       r10,rbx
       je        short M01_L05
       cmp       r9,40
       jae       near ptr M01_L20
       cmp       r9,20
       jae       near ptr M01_L23
       cmp       r9,10
       jae       near ptr M01_L26
       add       r9,0FFFFFFFFFFFFFFF8
       mov       r11,[r10]
       sub       r11,[rbx]
       mov       r10,[r10+r9]
       sub       r10,[rbx+r9]
       or        r10,r11
       sete      r10b
       movzx     r10d,r10b
M01_L04:
       test      r10d,r10d
       je        near ptr M01_L29
M01_L05:
       add       eax,r14d
M01_L06:
       vzeroupper
       vmovaps   xmm6,[rsp+60]
       vmovaps   xmm7,[rsp+50]
       vmovaps   xmm8,[rsp+40]
       vmovaps   xmm9,[rsp+30]
       add       rsp,78
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L07:
       xor       eax,eax
       vzeroupper
       vmovaps   xmm6,[rsp+60]
       vmovaps   xmm7,[rsp+50]
       vmovaps   xmm8,[rsp+40]
       vmovaps   xmm9,[rsp+30]
       add       rsp,78
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L08:
       movzx     edx,byte ptr [rbx]
       mov       rcx,rdi
       vzeroupper
       vmovaps   xmm6,[rsp+60]
       vmovaps   xmm7,[rsp+50]
       vmovaps   xmm8,[rsp+40]
       vmovaps   xmm9,[rsp+30]
       add       rsp,78
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFF58E062E0]
M01_L09:
       inc       rbx
       test      r13d,r13d
       jle       short M01_L12
M01_L10:
       lea       rcx,[rdi+r14]
       mov       edx,r15d
       mov       r8d,r13d
       call      qword ptr [7FFF58E062E0]
       test      eax,eax
       jl        short M01_L12
       sub       r13d,eax
       mov       ecx,eax
       add       r14,rcx
       test      r13d,r13d
       jle       short M01_L12
       lea       rcx,[rdi+r14+1]
       mov       r8d,ebp
       mov       rdx,rbx
       call      qword ptr [7FFF58A1C330]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       test      eax,eax
       jne       short M01_L11
       dec       r13d
       inc       r14
       test      r13d,r13d
       jg        short M01_L10
       jmp       short M01_L12
M01_L11:
       mov       eax,r14d
       jmp       near ptr M01_L06
M01_L12:
       mov       eax,0FFFFFFFF
       vzeroupper
       vmovaps   xmm6,[rsp+60]
       vmovaps   xmm7,[rsp+50]
       vmovaps   xmm8,[rsp+40]
       vmovaps   xmm9,[rsp+30]
       add       rsp,78
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L13:
       dec       r8
       movzx     ecx,byte ptr [rbx+r8]
       jmp       near ptr M01_L00
M01_L14:
       cmp       r8,1
       jg        short M01_L13
       jmp       near ptr M01_L01
M01_L15:
       cmp       r14,rdx
       jle       near ptr M01_L02
       mov       r14,rdx
       jmp       near ptr M01_L02
M01_L16:
       cmp       r9,4
       jae       short M01_L19
       xor       r11d,r11d
       mov       rbp,r9
       and       rbp,2
       je        short M01_L17
       movzx     r11d,word ptr [r10]
       movzx     r15d,word ptr [rbx]
       sub       r11d,r15d
M01_L17:
       test      r9b,1
       je        short M01_L18
       movzx     r9d,byte ptr [r10+rbp]
       movzx     r10d,byte ptr [rbx+rbp]
       sub       r9d,r10d
       or        r11d,r9d
M01_L18:
       test      r11d,r11d
       sete      r10b
       movzx     r10d,r10b
       jmp       near ptr M01_L04
M01_L19:
       add       r9,0FFFFFFFFFFFFFFFC
       mov       r11d,[r10]
       sub       r11d,[rbx]
       mov       r10d,[r10+r9]
       sub       r10d,[rbx+r9]
       or        r10d,r11d
       sete      r10b
       movzx     r10d,r10b
       jmp       near ptr M01_L04
M01_L20:
       xor       r11d,r11d
       add       r9,0FFFFFFFFFFFFFFC0
       je        short M01_L22
M01_L21:
       vmovups   zmm2,[r10+r11]
       vpcmpnequb k1,zmm2,[rbx+r11]
       kortestq  k1,k1
       jne       near ptr M01_L29
       add       r11,40
       cmp       r9,r11
       ja        short M01_L21
M01_L22:
       vmovups   zmm2,[r10+r9]
       vpcmpeqb  k1,zmm2,[rbx+r9]
       kortestq  k1,k1
       jae       near ptr M01_L29
       jmp       near ptr M01_L05
M01_L23:
       xor       r11d,r11d
       add       r9,0FFFFFFFFFFFFFFE0
       je        short M01_L25
M01_L24:
       vmovups   ymm2,[r10+r11]
       vpcmpnequb k1,ymm2,[rbx+r11]
       kortestd  k1,k1
       jne       short M01_L29
       add       r11,20
       cmp       r9,r11
       ja        short M01_L24
M01_L25:
       vmovups   ymm2,[r10+r9]
       vpcmpeqb  k1,ymm2,[rbx+r9]
       kortestd  k1,k1
       jae       short M01_L29
       jmp       near ptr M01_L05
M01_L26:
       xor       r11d,r11d
       add       r9,0FFFFFFFFFFFFFFF0
       je        short M01_L28
M01_L27:
       vmovups   xmm2,[r10+r11]
       vpcmpnequb k1,xmm2,[rbx+r11]
       kortestw  k1,k1
       jne       short M01_L29
       add       r11,10
       cmp       r9,r11
       ja        short M01_L27
M01_L28:
       vmovups   xmm2,[r10+r9]
       vpcmpeqb  k1,xmm2,[rbx+r9]
       kortestw  k1,k1
       jb        near ptr M01_L05
M01_L29:
       blsr      rcx,rcx
       jne       near ptr M01_L03
M01_L30:
       add       r14,40
       mov       eax,r13d
       cmp       r14,rax
       je        near ptr M01_L12
       jmp       near ptr M01_L15
M01_L31:
       lea       ecx,[r13-20]
       test      ecx,ecx
       jl        near ptr M01_L41
       movsxd    rcx,ebp
       movzx     ecx,byte ptr [rbx+rcx]
       movsxd    rbp,ebp
       jmp       short M01_L33
M01_L32:
       dec       rbp
       movzx     ecx,byte ptr [rbx+rbp]
M01_L33:
       cmp       ecx,edx
       jne       short M01_L34
       cmp       rbp,1
       jg        short M01_L32
M01_L34:
       vpbroadcastb ymm6,edx
       vpbroadcastb ymm7,ecx
       mov       r15d,r13d
       add       r15,0FFFFFFFFFFFFFFE0
M01_L35:
       vpcmpeqb  ymm0,ymm6,[rdi+r14]
       lea       rcx,[r14+rbp]
       vpcmpeqb  ymm1,ymm7,[rdi+rcx]
       vpand     ymm0,ymm1,ymm0
       vptest    ymm0,ymm0
       jne       short M01_L37
       jmp       short M01_L39
M01_L36:
       cmp       r14,r15
       jle       short M01_L35
       mov       r14,r15
       jmp       short M01_L35
M01_L37:
       vpmovmskb r12d,ymm0
M01_L38:
       xor       eax,eax
       tzcnt     eax,r12d
       mov       [rsp+2C],eax
       cmp       esi,2
       je        short M01_L40
       mov       ecx,eax
       add       rcx,r14
       add       rcx,rdi
       mov       r8d,esi
       mov       rdx,rbx
       vextractf128 xmm8,ymm6,1
       vextractf128 xmm9,ymm7,1
       call      qword ptr [7FFF58A1C330]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       test      eax,eax
       vinsertf128 ymm6,ymm6,xmm8,1
       vinsertf128 ymm7,ymm7,xmm9,1
       mov       eax,[rsp+2C]
       jne       short M01_L40
       blsr      r12d,r12d
       jne       short M01_L38
M01_L39:
       add       r14,20
       mov       ecx,r13d
       cmp       r14,rcx
       je        near ptr M01_L12
       jmp       short M01_L36
M01_L40:
       add       eax,r14d
       jmp       near ptr M01_L06
M01_L41:
       movsxd    rcx,ebp
       movzx     ecx,byte ptr [rbx+rcx]
       jmp       short M01_L43
M01_L42:
       dec       ebp
       movsxd    rcx,ebp
       movzx     ecx,byte ptr [rbx+rcx]
M01_L43:
       cmp       ecx,edx
       jne       short M01_L44
       cmp       ebp,1
       jg        short M01_L42
M01_L44:
       vpbroadcastb xmm6,edx
       vpbroadcastb xmm7,ecx
       mov       r15d,r13d
       add       r15,0FFFFFFFFFFFFFFF0
M01_L45:
       vpcmpeqb  xmm0,xmm6,[rdi+r14]
       movsxd    rcx,ebp
       add       rcx,r14
       vpcmpeqb  xmm1,xmm7,[rdi+rcx]
       vpand     xmm0,xmm1,xmm0
       vptest    xmm0,xmm0
       jne       short M01_L47
       jmp       short M01_L49
M01_L46:
       cmp       r14,r15
       jle       short M01_L45
       mov       r14,r15
       jmp       short M01_L45
M01_L47:
       vpmovmskb r12d,xmm0
M01_L48:
       xor       eax,eax
       tzcnt     eax,r12d
       mov       [rsp+28],eax
       cmp       esi,2
       je        short M01_L50
       mov       ecx,eax
       add       rcx,r14
       add       rcx,rdi
       mov       r8d,esi
       mov       rdx,rbx
       call      qword ptr [7FFF58A1C330]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       test      eax,eax
       mov       eax,[rsp+28]
       jne       short M01_L50
       blsr      r12d,r12d
       jne       short M01_L48
M01_L49:
       add       r14,10
       mov       ecx,r13d
       cmp       r14,rcx
       je        near ptr M01_L12
       jmp       short M01_L46
M01_L50:
       add       eax,r14d
       jmp       near ptr M01_L06
; Total bytes of code 1332
```
```assembly
; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       cmp       r8,8
       jb        short M02_L01
       cmp       rcx,rdx
       je        near ptr M02_L14
       cmp       r8,40
       jae       near ptr M02_L05
       cmp       r8,20
       jae       near ptr M02_L08
       cmp       r8,10
       jae       near ptr M02_L11
       add       r8,0FFFFFFFFFFFFFFF8
       mov       rax,[rcx]
       sub       rax,[rdx]
       mov       rcx,[rcx+r8]
       sub       rcx,[rdx+r8]
       or        rax,rcx
       sete      al
       movzx     eax,al
M02_L00:
       vzeroupper
       ret
M02_L01:
       cmp       r8,4
       jae       short M02_L04
       xor       eax,eax
       mov       r10,r8
       and       r10,2
       je        short M02_L02
       movzx     eax,word ptr [rcx]
       movzx     r9d,word ptr [rdx]
       sub       eax,r9d
M02_L02:
       test      r8b,1
       je        short M02_L03
       movzx     r8d,byte ptr [rcx+r10]
       movzx     ecx,byte ptr [rdx+r10]
       sub       r8d,ecx
       or        eax,r8d
M02_L03:
       test      eax,eax
       sete      al
       movzx     eax,al
       jmp       short M02_L00
M02_L04:
       lea       rax,[r8-4]
       mov       r8d,[rcx]
       sub       r8d,[rdx]
       mov       ecx,[rcx+rax]
       sub       ecx,[rdx+rax]
       or        ecx,r8d
       sete      al
       movzx     eax,al
       jmp       short M02_L00
M02_L05:
       xor       eax,eax
       add       r8,0FFFFFFFFFFFFFFC0
       je        short M02_L07
M02_L06:
       vmovups   zmm0,[rcx+rax]
       vpcmpnequb k1,zmm0,[rdx+rax]
       kortestq  k1,k1
       jne       near ptr M02_L15
       add       rax,40
       cmp       r8,rax
       ja        short M02_L06
M02_L07:
       vmovups   zmm0,[rcx+r8]
       vpcmpeqb  k1,zmm0,[rdx+r8]
       kortestq  k1,k1
       jae       near ptr M02_L15
       jmp       short M02_L14
M02_L08:
       xor       eax,eax
       add       r8,0FFFFFFFFFFFFFFE0
       je        short M02_L10
M02_L09:
       vmovups   ymm0,[rcx+rax]
       vpcmpnequb k1,ymm0,[rdx+rax]
       kortestd  k1,k1
       jne       short M02_L15
       add       rax,20
       cmp       r8,rax
       ja        short M02_L09
M02_L10:
       vmovups   ymm0,[rcx+r8]
       vpcmpeqb  k1,ymm0,[rdx+r8]
       kortestd  k1,k1
       jae       short M02_L15
       jmp       short M02_L14
M02_L11:
       xor       eax,eax
       add       r8,0FFFFFFFFFFFFFFF0
       je        short M02_L13
M02_L12:
       vmovups   xmm0,[rcx+rax]
       vpcmpnequb k1,xmm0,[rdx+rax]
       kortestw  k1,k1
       jne       short M02_L15
       add       rax,10
       cmp       r8,rax
       ja        short M02_L12
M02_L13:
       vmovups   xmm0,[rcx+r8]
       vpcmpeqb  k1,xmm0,[rdx+r8]
       kortestw  k1,k1
       jae       short M02_L15
M02_L14:
       mov       eax,1
       vzeroupper
       ret
M02_L15:
       xor       eax,eax
       vzeroupper
       ret
; Total bytes of code 361
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.StringViewExtensionsBenchmarks.Utf8_IndexOf_OrdinalIgnoreCase_Ascii()
;         => ReadOnlyUtf8StringView.FromUtf8Span(_utf8AsciiA).IndexOf(_utf8AsciiNeedleUpper, StringComparison.OrdinalIgnoreCase);
;            ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       sub       rsp,48
       xor       eax,eax
       mov       [rsp+28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rsp+30],xmm4
       mov       [rsp+40],rax
       mov       rdx,[rcx+28]
       test      rdx,rdx
       je        short M00_L02
       lea       r8,[rdx+10]
       mov       edx,[rdx+8]
M00_L00:
       mov       rcx,[rcx+50]
       test      rcx,rcx
       je        short M00_L03
       lea       rax,[rcx+10]
       mov       ecx,[rcx+8]
M00_L01:
       mov       [rsp+38],r8
       mov       [rsp+40],edx
       mov       [rsp+28],rax
       mov       [rsp+30],ecx
       lea       rcx,[rsp+38]
       lea       rdx,[rsp+28]
       mov       r8d,5
       call      qword ptr [7FFF58E24108]; SharpFFI.Primitives.Utf8.Utf8StringViewExtensions.IndexOfCore(System.ReadOnlySpan`1<Byte>, System.ReadOnlySpan`1<Byte>, System.StringComparison)
       nop
       add       rsp,48
       ret
M00_L02:
       xor       r8d,r8d
       xor       edx,edx
       jmp       short M00_L00
M00_L03:
       xor       eax,eax
       xor       ecx,ecx
       jmp       short M00_L01
; Total bytes of code 117
```
```assembly
; SharpFFI.Primitives.Utf8.Utf8StringViewExtensions.IndexOfCore(System.ReadOnlySpan`1<Byte>, System.ReadOnlySpan`1<Byte>, System.StringComparison)
;         if (comparisonType == StringComparison.Ordinal)
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             return span.IndexOf(value);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         if ((uint)comparisonType > (uint)StringComparison.OrdinalIgnoreCase)
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             ThrowInvalidStringComparison(comparisonType);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         if (comparisonType == StringComparison.OrdinalIgnoreCase && Ascii.IsValid(span) && Ascii.IsValid(value))
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             return IndexOfAsciiIgnoreCase(span, value);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         char[]? rentedA = null;
;         ^^^^^^^^^^^^^^^^^^^^^^^
;         char[]? rentedB = null;
;         ^^^^^^^^^^^^^^^^^^^^^^^
;         var stackA = span.Length <= 256 ? stackalloc char[256] : default;
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         var stackB = value.Length <= 256 ? stackalloc char[256] : default;
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             var bufA = span.Length <= 256 ? stackA : (rentedA = ArrayPool<char>.Shared.Rent(span.Length));
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             var bufB = value.Length <= 256 ? stackB : (rentedB = ArrayPool<char>.Shared.Rent(value.Length));
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             var charsA = bufA[..Encoding.UTF8.GetChars(span, bufA)];
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             return charIdx < 0 ? -1 : CharIndexToUtf8ByteIndex(span, charIdx);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;     }
;     ^
;             if (rentedA is not null) ArrayPool<char>.Shared.Return(rentedA);
;             ^^^^^^^^^^^^^^^^^^^^^^^^
;             if (rentedB is not null) ArrayPool<char>.Shared.Return(rentedB);
;             ^^^^^^^^^^^^^^^^^^^^^^^^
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
       sub       rsp,0A8
       lea       rbp,[rsp+20]
       xor       eax,eax
       mov       [rbp+28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu32 [rbp+30],zmm4
       vmovdqa   xmmword ptr [rbp+70],xmm4
       mov       [rbp+80],rax
       mov       rax,6E0FB8F02151
       mov       [rbp],rax
       mov       ebx,r8d
       mov       rsi,[rdx]
       mov       edi,[rdx+8]
       mov       r14,[rcx]
       mov       r15d,[rcx+8]
       cmp       ebx,4
       je        near ptr M01_L05
       cmp       ebx,5
       ja        near ptr M01_L07
       cmp       ebx,5
       jne       near ptr M01_L13
       mov       rcx,r14
       mov       edx,r15d
       call      qword ptr [7FFF58E24210]; System.Text.Ascii.IsValidCore[[System.Byte, System.Private.CoreLib]](Byte ByRef, Int32)
       test      eax,eax
       je        near ptr M01_L13
       mov       rcx,rsi
       mov       edx,edi
       call      qword ptr [7FFF58E24210]; System.Text.Ascii.IsValidCore[[System.Byte, System.Private.CoreLib]](Byte ByRef, Int32)
       test      eax,eax
       je        near ptr M01_L13
       test      edi,edi
       je        near ptr M01_L08
       mov       ebx,r15d
       sub       ebx,edi
       js        near ptr M01_L12
       movzx     r13d,byte ptr [rsi]
       mov       ecx,r13d
       or        ecx,20
       lea       edx,[rcx-61]
       cmp       edx,19
       setbe     r12b
       movzx     r12d,r12b
       mov       edx,r13d
       and       edx,0FFFFFFDF
       movzx     eax,dl
       mov       [rbp+64],eax
       movzx     r10d,cl
       mov       [rbp+60],r10d
       inc       rsi
       dec       edi
       xor       r11d,r11d
       cmp       r11d,ebx
       jg        near ptr M01_L12
M01_L00:
       mov       r9d,ebx
       sub       r9d,r11d
       inc       r9d
       mov       ecx,r11d
       mov       edx,r9d
       add       rcx,rdx
       mov       edx,r15d
       cmp       rcx,rdx
       ja        near ptr M01_L11
       mov       [rbp+5C],r11d
       mov       ecx,r11d
       add       rcx,r14
       test      r12d,r12d
       je        near ptr M01_L09
       mov       edx,eax
       mov       r8d,r10d
       call      qword ptr [7FFF58E242B8]; System.SpanHelpers.NonPackedIndexOfAnyValueType[[System.Byte, System.Private.CoreLib],[System.SpanHelpers+DontNegate`1[[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](Byte ByRef, Byte, Byte, Int32)
M01_L01:
       test      eax,eax
       jl        near ptr M01_L12
       mov       r10d,[rbp+5C]
       add       eax,r10d
       mov       r10d,eax
       mov       [rbp+58],r10d
       test      edi,edi
       je        short M01_L02
       lea       r8d,[r10+1]
       mov       ecx,edi
       mov       edx,r8d
       add       rcx,rdx
       mov       edx,r15d
       cmp       rcx,rdx
       ja        near ptr M01_L11
       mov       ecx,r8d
       add       rcx,r14
       mov       r8d,edi
       mov       rdx,rsi
       call      qword ptr [7FFF58E242D0]; System.Text.Ascii.EqualsIgnoreCase[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib],[System.Text.Ascii+PlainLoader`1[[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](Byte ByRef, Byte ByRef, UIntPtr)
       test      eax,eax
       je        near ptr M01_L10
       mov       r10d,[rbp+58]
M01_L02:
       mov       eax,r10d
M01_L03:
       mov       r8,6E0FB8F02151
       cmp       [rbp],r8
       je        short M01_L04
       call      CORINFO_HELP_FAIL_FAST
M01_L04:
       nop
       lea       rsp,[rbp+88]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L05:
       mov       rcx,r14
       mov       edx,r15d
       mov       r8,rsi
       mov       r9d,edi
       call      qword ptr [7FFF58E27540]
       mov       r8,6E0FB8F02151
       cmp       [rbp],r8
       je        short M01_L06
       call      CORINFO_HELP_FAIL_FAST
M01_L06:
       nop
       lea       rsp,[rbp+88]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L07:
       mov       ecx,ebx
       call      qword ptr [7FFF58E24138]
       int       3
M01_L08:
       xor       eax,eax
       jmp       short M01_L03
M01_L09:
       mov       edx,r13d
       mov       r8d,r9d
       call      qword ptr [7FFF58E27468]
       jmp       near ptr M01_L01
M01_L10:
       mov       r10d,[rbp+58]
       inc       r10d
       cmp       r10d,ebx
       mov       r11d,r10d
       mov       eax,[rbp+64]
       jg        short M01_L12
       mov       r10d,[rbp+60]
       jmp       near ptr M01_L00
M01_L11:
       call      qword ptr [7FFF58C07D50]
       int       3
M01_L12:
       mov       eax,0FFFFFFFF
       jmp       near ptr M01_L03
M01_L13:
       xor       ecx,ecx
       mov       [rbp+20],rcx
       mov       [rbp+18],rcx
       cmp       r15d,100
       jg        short M01_L14
       test      [rsp],esp
       sub       rsp,200
       lea       rcx,[rsp+20]
       vxorps    ymm0,ymm0,ymm0
       vmovdqu32 [rcx],zmm0
       vmovdqu32 [rcx+40],zmm0
       vmovdqu32 [rcx+80],zmm0
       vmovdqu32 [rcx+0C0],zmm0
       vmovdqu32 [rcx+100],zmm0
       vmovdqu32 [rcx+140],zmm0
       vmovdqu32 [rcx+180],zmm0
       vmovdqu32 [rcx+1C0],zmm0
       mov       r13,rcx
       mov       r12d,100
       jmp       short M01_L15
M01_L14:
       xor       r13d,r13d
       xor       r12d,r12d
M01_L15:
       cmp       edi,100
       jg        short M01_L16
       test      [rsp],esp
       sub       rsp,200
       lea       rcx,[rsp+20]
       vxorps    ymm0,ymm0,ymm0
       vmovdqu32 [rcx],zmm0
       vmovdqu32 [rcx+40],zmm0
       vmovdqu32 [rcx+80],zmm0
       vmovdqu32 [rcx+0C0],zmm0
       vmovdqu32 [rcx+100],zmm0
       vmovdqu32 [rcx+140],zmm0
       vmovdqu32 [rcx+180],zmm0
       vmovdqu32 [rcx+1C0],zmm0
       mov       rax,rcx
       mov       r8d,100
       jmp       short M01_L17
M01_L16:
       xor       eax,eax
       mov       [rbp+10],rax
       xor       r8d,r8d
       mov       [rbp+50],r8d
       mov       rax,[rbp+10]
       mov       r8d,[rbp+50]
M01_L17:
       cmp       r15d,100
       jle       short M01_L20
       mov       [rbp+10],rax
       mov       [rbp+50],r8d
       mov       rcx,279974002B0
       mov       rcx,[rcx]
       mov       edx,r15d
       call      qword ptr [7FFF58C29838]; Precode of System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Rent(Int32)
       mov       [rbp+20],rax
       test      rax,rax
       jne       short M01_L18
       xor       r12d,r12d
       xor       r13d,r13d
       jmp       short M01_L19
M01_L18:
       lea       r12,[rax+10]
       mov       r13d,[rax+8]
M01_L19:
       mov       rcx,r12
       mov       r12d,r13d
       mov       r13,rcx
       mov       rax,[rbp+10]
       mov       r8d,[rbp+50]
M01_L20:
       cmp       edi,100
       jle       short M01_L23
       mov       rcx,279974002B0
       mov       rcx,[rcx]
       mov       edx,edi
       call      qword ptr [7FFF58C29838]; Precode of System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Rent(Int32)
       mov       [rbp+18],rax
       test      rax,rax
       jne       short M01_L21
       xor       r10d,r10d
       xor       eax,eax
       jmp       short M01_L22
M01_L21:
       lea       r10,[rax+10]
       mov       eax,[rax+8]
M01_L22:
       mov       [rbp+8],r10
       mov       [rbp+4C],eax
       jmp       short M01_L24
M01_L23:
       mov       [rbp+8],rax
       mov       [rbp+4C],r8d
M01_L24:
       mov       [rbp+38],r14
       mov       [rbp+40],r15d
       mov       [rbp+28],r13
       mov       [rbp+30],r12d
       lea       rdx,[rbp+38]
       lea       r8,[rbp+28]
       mov       rcx,27997400108
       mov       rcx,[rcx]
       call      qword ptr [7FFF58B3CD00]
       mov       [rbp+54],eax
       cmp       eax,r12d
       ja        short M01_L25
       mov       [rbp+38],rsi
       mov       [rbp+40],edi
       mov       rsi,[rbp+8]
       mov       [rbp+28],rsi
       mov       edi,[rbp+4C]
       mov       [rbp+30],edi
       lea       rdx,[rbp+38]
       lea       r8,[rbp+28]
       mov       rcx,27997400108
       mov       rcx,[rcx]
       call      qword ptr [7FFF58B3CD00]
       mov       r12d,eax
       cmp       r12d,edi
       jbe       short M01_L26
M01_L25:
       call      qword ptr [7FFF58C07D50]
       int       3
M01_L26:
       mov       [rbp+28],r13
       mov       edi,[rbp+54]
       mov       [rbp+30],edi
       lea       rdx,[rbp+28]
       lea       rcx,[rbp+78]
       call      qword ptr [7FFF58E241B0]
       mov       [rbp+28],rsi
       mov       [rbp+30],r12d
       lea       rdx,[rbp+28]
       lea       rcx,[rbp+68]
       call      qword ptr [7FFF58E241B0]
       lea       rcx,[rbp+78]
       lea       rdx,[rbp+68]
       mov       r8d,ebx
       call      qword ptr [7FFF58E241C8]
       test      eax,eax
       jl        short M01_L27
       mov       [rbp+38],r14
       mov       [rbp+40],r15d
       lea       rcx,[rbp+38]
       mov       edx,eax
       call      qword ptr [7FFF58E241E0]
       mov       ebx,eax
       jmp       short M01_L28
M01_L27:
       mov       ebx,0FFFFFFFF
M01_L28:
       cmp       qword ptr [rbp+20],0
       je        short M01_L29
       mov       rcx,279974002B0
       mov       rcx,[rcx]
       mov       rdx,[rbp+20]
       xor       r8d,r8d
       call      qword ptr [7FFF58C29840]; Precode of System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Return(Char[], Boolean)
M01_L29:
       cmp       qword ptr [rbp+18],0
       je        short M01_L30
       mov       rcx,279974002B0
       mov       rcx,[rcx]
       mov       rdx,[rbp+18]
       xor       r8d,r8d
       call      qword ptr [7FFF58C29840]; Precode of System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Return(Char[], Boolean)
M01_L30:
       mov       eax,ebx
       mov       r8,6E0FB8F02151
       cmp       [rbp],r8
       je        short M01_L31
       call      CORINFO_HELP_FAIL_FAST
M01_L31:
       nop
       lea       rsp,[rbp+88]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
       sub       rsp,28
       cmp       qword ptr [rbp+20],0
       je        short M01_L32
       mov       rcx,279974002B0
       mov       rcx,[rcx]
       mov       rdx,[rbp+20]
       xor       r8d,r8d
       call      qword ptr [7FFF58C29840]; Precode of System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Return(Char[], Boolean)
M01_L32:
       cmp       qword ptr [rbp+18],0
       je        short M01_L33
       mov       rcx,279974002B0
       mov       rcx,[rcx]
       mov       rdx,[rbp+18]
       xor       r8d,r8d
       call      qword ptr [7FFF58C29840]; Precode of System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Return(Char[], Boolean)
M01_L33:
       nop
       add       rsp,28
       ret
; Total bytes of code 1321
```
```assembly
; System.Text.Ascii.IsValidCore[[System.Byte, System.Private.CoreLib]](Byte ByRef, Int32)
       cmp       edx,10
       jge       short M02_L01
       movsxd    rax,edx
       cmp       rax,8
       jl        short M02_L03
       mov       rax,[rcx]
       movsxd    rdx,edx
       or        rax,[rcx+rdx-8]
       mov       rcx,8080808080808080
       test      rcx,rax
       sete      cl
       movzx     ecx,cl
M02_L00:
       movzx     eax,cl
       vzeroupper
       ret
M02_L01:
       mov       r8d,edx
       add       r8,rcx
       cmp       edx,20
       jle       near ptr M02_L07
       cmp       edx,40
       jle       near ptr M02_L08
       cmp       edx,80
       jg        near ptr M02_L09
M02_L02:
       vmovups   ymm0,[rcx]
       vmovups   ymm1,[rcx+20]
       vpternlogd ymm0,ymm1,[r8-40],0FE
       vpor      ymm0,ymm0,[r8-20]
       vptest    ymm0,ymmword ptr [7FFF58AAD120]
       sete      cl
       movzx     ecx,cl
       jmp       short M02_L00
M02_L03:
       cmp       edx,4
       jl        short M02_L04
       mov       eax,[rcx]
       add       edx,0FFFFFFFC
       movsxd    rdx,edx
       or        eax,[rcx+rdx]
       test      eax,80808080
       sete      cl
       movzx     ecx,cl
       jmp       short M02_L00
M02_L04:
       xor       eax,eax
       jmp       short M02_L06
M02_L05:
       cmp       byte ptr [rcx+rax],7F
       ja        near ptr M02_L12
       inc       rax
M02_L06:
       mov       r8d,edx
       cmp       rax,r8
       jb        short M02_L05
       mov       eax,1
       vzeroupper
       ret
M02_L07:
       vmovups   xmm0,[rcx]
       vmovups   xmm1,[r8-10]
       vpternlogd xmm0,xmm1,dword bcst [7FFF58AAD120],0A8
       vptest    xmm0,xmm0
       sete      cl
       movzx     ecx,cl
       jmp       near ptr M02_L00
M02_L08:
       vmovups   ymm0,[rcx]
       vmovups   ymm1,[r8-20]
       vpternlogd ymm0,ymm1,dword bcst [7FFF58AAD120],0A8
       vptest    ymm0,ymm0
       sete      cl
       movzx     ecx,cl
       jmp       near ptr M02_L00
M02_L09:
       vmovups   ymm0,[rcx]
       vmovups   ymm1,[rcx+20]
       vpternlogd ymm0,ymm1,[rcx+40],0FE
       vpor      ymm0,ymm0,[rcx+60]
       vptest    ymm0,ymmword ptr [7FFF58AAD120]
       jne       short M02_L12
       mov       rax,rcx
       and       rax,1F
       neg       rax
       add       rax,80
       mov       edx,edx
       add       rdx,0FFFFFFFFFFFFFF80
       jmp       short M02_L11
M02_L10:
       lea       r10,[rcx+rax]
       vmovups   ymm0,[r10]
       vmovups   ymm1,[r10+20]
       vpternlogd ymm0,ymm1,[r10+40],0FE
       vpor      ymm0,ymm0,[r10+60]
       vptest    ymm0,ymmword ptr [7FFF58AAD120]
       jne       short M02_L12
       add       rax,80
M02_L11:
       cmp       rax,rdx
       jb        short M02_L10
       jmp       short M02_L13
M02_L12:
       xor       eax,eax
       vzeroupper
       ret
M02_L13:
       add       rcx,rdx
       jmp       near ptr M02_L02
; Total bytes of code 388
```
```assembly
; System.SpanHelpers.NonPackedIndexOfAnyValueType[[System.Byte, System.Private.CoreLib],[System.SpanHelpers+DontNegate`1[[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](Byte ByRef, Byte, Byte, Int32)
       push      rbx
       cmp       r9d,10
       jl        short M03_L02
       cmp       r9d,40
       jl        near ptr M03_L23
       vpbroadcastb zmm0,edx
       vpbroadcastb zmm1,r8d
       mov       rdx,rcx
       lea       r8d,[r9-40]
       movsxd    rax,r8d
       add       rax,rdx
M03_L00:
       vmovups   zmm2,[rdx]
       vpcmpeqb  k1,zmm2,zmm0
       vpcmpeqb  k2,zmm2,zmm1
       korq      k1,k1,k2
       vpmovm2b  zmm3,k1
       vptestmb  k1,zmm3,zmm3
       kortestq  k1,k1
       je        near ptr M03_L22
       mov       rax,rdx
       sub       rax,rcx
       vpmovb2m  k1,zmm3
       kmovq     r9,k1
       xor       ecx,ecx
       tzcnt     rcx,r9
       add       eax,ecx
M03_L01:
       vzeroupper
       pop       rbx
       ret
M03_L02:
       xor       r10d,r10d
       cmp       r9d,8
       jl        near ptr M03_L12
M03_L03:
       add       r9d,0FFFFFFF8
       lea       rax,[rcx+r10]
       movzx     r11d,byte ptr [rax]
       movzx     ebx,dl
       cmp       r11d,ebx
       je        near ptr M03_L20
       movzx     ebx,r8b
       cmp       r11d,ebx
       sete      r11b
       movzx     r11d,r11b
       test      r11d,r11d
       jne       near ptr M03_L20
       movzx     r11d,byte ptr [rax+1]
       movzx     ebx,dl
       cmp       r11d,ebx
       je        near ptr M03_L13
       movzx     ebx,r8b
       cmp       r11d,ebx
       sete      r11b
       movzx     r11d,r11b
       test      r11d,r11d
       jne       near ptr M03_L13
       movzx     r11d,byte ptr [rax+2]
       movzx     ebx,dl
       cmp       r11d,ebx
       je        near ptr M03_L15
       movzx     ebx,r8b
       cmp       r11d,ebx
       sete      r11b
       movzx     r11d,r11b
       test      r11d,r11d
       jne       near ptr M03_L15
       movzx     r11d,byte ptr [rax+3]
       movzx     ebx,dl
       cmp       r11d,ebx
       je        near ptr M03_L17
       movzx     ebx,r8b
       cmp       r11d,ebx
       sete      r11b
       movzx     r11d,r11b
       test      r11d,r11d
       jne       near ptr M03_L17
       movzx     r11d,byte ptr [rax+4]
       movzx     ebx,dl
       cmp       r11d,ebx
       je        short M03_L04
       movzx     ebx,r8b
       cmp       r11d,ebx
       sete      r11b
       movzx     r11d,r11b
       test      r11d,r11d
       je        short M03_L05
M03_L04:
       lea       eax,[r10+4]
       jmp       near ptr M03_L01
M03_L05:
       movzx     r11d,byte ptr [rax+5]
       movzx     ebx,dl
       cmp       r11d,ebx
       je        short M03_L06
       movzx     ebx,r8b
       cmp       r11d,ebx
       sete      r11b
       movzx     r11d,r11b
       test      r11d,r11d
       je        short M03_L07
M03_L06:
       lea       eax,[r10+5]
       jmp       near ptr M03_L01
M03_L07:
       movzx     r11d,byte ptr [rax+6]
       movzx     ebx,dl
       cmp       r11d,ebx
       je        short M03_L08
       movzx     ebx,r8b
       cmp       r11d,ebx
       sete      r11b
       movzx     r11d,r11b
       test      r11d,r11d
       je        short M03_L09
M03_L08:
       lea       eax,[r10+6]
       jmp       near ptr M03_L01
M03_L09:
       movzx     r11d,byte ptr [rax+7]
       movzx     eax,dl
       cmp       r11d,eax
       je        short M03_L10
       movzx     eax,r8b
       cmp       r11d,eax
       sete      r11b
       movzx     r11d,r11b
       test      r11d,r11d
       je        short M03_L11
M03_L10:
       lea       eax,[r10+7]
       jmp       near ptr M03_L01
M03_L11:
       add       r10,8
       cmp       r9d,8
       jge       near ptr M03_L03
M03_L12:
       cmp       r9d,4
       jl        near ptr M03_L19
       add       r9d,0FFFFFFFC
       lea       rax,[rcx+r10]
       movzx     r11d,byte ptr [rax]
       movzx     ebx,dl
       cmp       r11d,ebx
       je        near ptr M03_L20
       movzx     ebx,r8b
       cmp       r11d,ebx
       sete      r11b
       movzx     r11d,r11b
       test      r11d,r11d
       jne       near ptr M03_L20
       movzx     r11d,byte ptr [rax+1]
       movzx     ebx,dl
       cmp       r11d,ebx
       je        short M03_L13
       movzx     ebx,r8b
       cmp       r11d,ebx
       sete      r11b
       movzx     r11d,r11b
       test      r11d,r11d
       je        short M03_L14
M03_L13:
       lea       eax,[r10+1]
       jmp       near ptr M03_L01
M03_L14:
       movzx     r11d,byte ptr [rax+2]
       movzx     ebx,dl
       cmp       r11d,ebx
       je        short M03_L15
       movzx     ebx,r8b
       cmp       r11d,ebx
       sete      r11b
       movzx     r11d,r11b
       test      r11d,r11d
       je        short M03_L16
M03_L15:
       lea       eax,[r10+2]
       jmp       near ptr M03_L01
M03_L16:
       movzx     r11d,byte ptr [rax+3]
       movzx     eax,dl
       cmp       r11d,eax
       je        short M03_L17
       movzx     eax,r8b
       cmp       r11d,eax
       sete      r11b
       movzx     r11d,r11b
       test      r11d,r11d
       je        short M03_L18
M03_L17:
       lea       eax,[r10+3]
       jmp       near ptr M03_L01
M03_L18:
       add       r10,4
       jmp       near ptr M03_L12
M03_L19:
       test      r9d,r9d
       jle       near ptr M03_L31
       dec       r9d
       movzx     r11d,byte ptr [rcx+r10]
       movzx     eax,dl
       cmp       r11d,eax
       je        short M03_L20
       movzx     eax,r8b
       cmp       r11d,eax
       sete      al
       movzx     eax,al
       test      eax,eax
       je        short M03_L21
M03_L20:
       mov       eax,r10d
       jmp       near ptr M03_L01
M03_L21:
       inc       r10
       jmp       short M03_L19
M03_L22:
       add       rdx,40
       cmp       rdx,rax
       jbe       near ptr M03_L00
       mov       r9d,r9d
       test      r9b,3F
       je        near ptr M03_L31
       vmovups   zmm2,[rax]
       vpcmpeqb  k1,zmm2,zmm0
       vpcmpeqb  k2,zmm2,zmm1
       korq      k1,k1,k2
       vpmovm2b  zmm3,k1
       vptestmb  k1,zmm3,zmm3
       kortestq  k1,k1
       je        near ptr M03_L31
       sub       rax,rcx
       vpmovb2m  k1,zmm3
       kmovq     rcx,k1
       tzcnt     rcx,rcx
       add       eax,ecx
       jmp       near ptr M03_L01
M03_L23:
       cmp       r9d,20
       jl        near ptr M03_L27
       vpbroadcastb ymm0,edx
       vpbroadcastb ymm1,r8d
       mov       rax,rcx
       lea       edx,[r9-20]
       movsxd    r8,edx
       add       r8,rax
M03_L24:
       vmovups   ymm2,[rax]
       vpcmpeqb  ymm3,ymm0,ymm2
       vpcmpeqb  ymm2,ymm1,ymm2
       vpor      ymm2,ymm2,ymm3
       vptest    ymm2,ymm2
       jne       short M03_L25
       add       rax,20
       cmp       rax,r8
       jbe       short M03_L24
       jmp       short M03_L26
M03_L25:
       sub       rax,rcx
       vpmovmskb ecx,ymm2
       xor       r9d,r9d
       tzcnt     r9d,ecx
       add       eax,r9d
       jmp       near ptr M03_L01
M03_L26:
       mov       eax,r9d
       test      al,1F
       je        near ptr M03_L31
       vmovups   ymm2,[r8]
       vpcmpeqb  ymm0,ymm0,ymm2
       vpcmpeqb  ymm1,ymm1,ymm2
       vpor      ymm2,ymm1,ymm0
       vptest    ymm2,ymm2
       je        near ptr M03_L31
       sub       r8,rcx
       vpmovmskb ecx,ymm2
       xor       eax,eax
       tzcnt     eax,ecx
       add       eax,r8d
       jmp       near ptr M03_L01
M03_L27:
       vpbroadcastb xmm0,edx
       vpbroadcastb xmm1,r8d
       mov       rax,rcx
       lea       edx,[r9-10]
       movsxd    r8,edx
       add       r8,rax
M03_L28:
       vmovups   xmm2,[rax]
       vpcmpeqb  xmm3,xmm0,xmm2
       vpcmpeqb  xmm2,xmm1,xmm2
       vpor      xmm2,xmm2,xmm3
       vptest    xmm2,xmm2
       jne       short M03_L29
       add       rax,10
       cmp       rax,r8
       jbe       short M03_L28
       jmp       short M03_L30
M03_L29:
       sub       rax,rcx
       vpmovmskb r9d,xmm2
       xor       ecx,ecx
       tzcnt     ecx,r9d
       add       eax,ecx
       jmp       near ptr M03_L01
M03_L30:
       mov       eax,r9d
       test      al,0F
       je        short M03_L31
       vmovups   xmm2,[r8]
       vpcmpeqb  xmm0,xmm0,xmm2
       vpcmpeqb  xmm1,xmm1,xmm2
       vpor      xmm2,xmm1,xmm0
       vptest    xmm2,xmm2
       je        short M03_L31
       sub       r8,rcx
       vpmovmskb ecx,xmm2
       xor       eax,eax
       tzcnt     eax,ecx
       add       eax,r8d
       jmp       near ptr M03_L01
M03_L31:
       mov       eax,0FFFFFFFF
       vzeroupper
       pop       rbx
       ret
; Total bytes of code 1125
```
```assembly
; System.Text.Ascii.EqualsIgnoreCase[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib],[System.Text.Ascii+PlainLoader`1[[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](Byte ByRef, Byte ByRef, UIntPtr)
       cmp       r8,10
       jae       short M04_L03
       xor       eax,eax
       test      r8,r8
       je        short M04_L02
M04_L00:
       movzx     r10d,byte ptr [rcx+rax]
       movzx     r9d,byte ptr [rdx+rax]
       mov       r11d,r10d
       or        r11d,r9d
       cmp       r11d,7F
       ja        near ptr M04_L12
       cmp       r10d,r9d
       je        short M04_L01
       or        r10d,20
       lea       r11d,[r10-61]
       cmp       r11d,19
       ja        near ptr M04_L12
       or        r9d,20
       cmp       r10d,r9d
       jne       near ptr M04_L12
M04_L01:
       inc       rax
       cmp       rax,r8
       jb        short M04_L00
M04_L02:
       mov       eax,1
       vzeroupper
       ret
M04_L03:
       cmp       r8,40
       jb        near ptr M04_L06
       lea       rax,[rcx+r8-40]
       lea       r10,[rdx+r8-40]
       vbroadcastss zmm0,dword ptr [7FFF58AAE348]
       vbroadcastss zmm1,dword ptr [7FFF58AAE34C]
       vbroadcastss zmm2,dword ptr [7FFF58AAE350]
M04_L04:
       vmovups   zmm3,[rcx]
       vmovups   zmm4,[rdx]
       vpord     zmm5,zmm3,zmm4
       vpmovb2m  k1,zmm5
       kmovq     r9,k1
       test      r9,r9
       jne       near ptr M04_L12
       vpcmpnequb k1,zmm3,zmm4
       vpmovm2b  zmm5,k1
       vptestmb  k1,zmm5,zmm5
       kortestq  k1,k1
       je        short M04_L05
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
       jne       near ptr M04_L12
M04_L05:
       add       rdx,40
       add       rcx,40
       cmp       rdx,r10
       jbe       near ptr M04_L04
       test      r8b,3F
       je        near ptr M04_L02
       vmovups   zmm3,[rax]
       vmovups   zmm4,[r10]
       vpord     zmm5,zmm3,zmm4
       vpmovb2m  k1,zmm5
       kmovq     r8,k1
       test      r8,r8
       jne       near ptr M04_L12
       vpcmpnequb k1,zmm3,zmm4
       vpmovm2b  zmm5,k1
       vptestmb  k1,zmm5,zmm5
       kortestq  k1,k1
       je        near ptr M04_L02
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
       je        near ptr M04_L02
       jmp       near ptr M04_L12
M04_L06:
       cmp       r8,20
       jb        near ptr M04_L09
       lea       rax,[rcx+r8-20]
       lea       r10,[rdx+r8-20]
       vbroadcastss ymm0,dword ptr [7FFF58AAE348]
       vbroadcastss ymm1,dword ptr [7FFF58AAE34C]
       vbroadcastss ymm2,dword ptr [7FFF58AAE350]
M04_L07:
       vmovups   ymm3,[rcx]
       vmovups   ymm4,[rdx]
       vmovaps   ymm5,ymm3
       vpternlogd ymm5,ymm4,dword bcst [7FFF58AAE354],0A8
       vptest    ymm5,ymm5
       jne       near ptr M04_L12
       vpcmpnequb k1,ymm3,ymm4
       vpmovm2b  ymm5,k1
       vptest    ymm5,ymm5
       je        short M04_L08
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
       jne       near ptr M04_L12
M04_L08:
       add       rdx,20
       add       rcx,20
       cmp       rdx,r10
       jbe       near ptr M04_L07
       test      r8b,1F
       je        near ptr M04_L02
       vmovups   ymm3,[rax]
       vmovups   ymm4,[r10]
       vmovaps   ymm5,ymm3
       vpternlogd ymm5,ymm4,dword bcst [7FFF58AAE354],0A8
       vptest    ymm5,ymm5
       jne       near ptr M04_L12
       vpcmpnequb k1,ymm3,ymm4
       vpmovm2b  ymm5,k1
       vptest    ymm5,ymm5
       je        near ptr M04_L02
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
       je        near ptr M04_L02
       jmp       near ptr M04_L12
M04_L09:
       mov       rax,rcx
       lea       rcx,[rax+r8-10]
       lea       r10,[rdx+r8-10]
       vbroadcastss xmm0,dword ptr [7FFF58AAE348]
       vbroadcastss xmm1,dword ptr [7FFF58AAE34C]
       vbroadcastss xmm2,dword ptr [7FFF58AAE350]
M04_L10:
       vmovups   xmm3,[rax]
       vmovups   xmm4,[rdx]
       vmovaps   xmm5,xmm3
       vpternlogd xmm5,xmm4,dword bcst [7FFF58AAE354],0A8
       vptest    xmm5,xmm5
       jne       near ptr M04_L12
       vpcmpnequb k1,xmm3,xmm4
       vpmovm2b  xmm5,k1
       vptest    xmm5,xmm5
       je        short M04_L11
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
       jne       near ptr M04_L12
M04_L11:
       add       rdx,10
       add       rax,10
       cmp       rdx,r10
       jbe       near ptr M04_L10
       test      r8b,0F
       je        near ptr M04_L02
       vmovups   xmm3,[rcx]
       vmovups   xmm4,[r10]
       vmovaps   xmm5,xmm3
       vpternlogd xmm5,xmm4,dword bcst [7FFF58AAE354],0A8
       vptest    xmm5,xmm5
       jne       short M04_L12
       vpcmpnequb k1,xmm3,xmm4
       vpmovm2b  xmm5,k1
       vptest    xmm5,xmm5
       je        near ptr M04_L02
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
       je        near ptr M04_L02
M04_L12:
       xor       eax,eax
       vzeroupper
       ret
; Total bytes of code 1078
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.StringViewExtensionsBenchmarks.Utf8_Contains_OrdinalIgnoreCase_Cyrillic()
;         => ReadOnlyUtf8StringView.FromUtf8Span(_utf8CyrillicA).Contains(_utf8CyrillicNeedleUpper, StringComparison.OrdinalIgnoreCase);
;            ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       sub       rsp,48
       xor       eax,eax
       mov       [rsp+28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rsp+30],xmm4
       mov       [rsp+40],rax
       mov       rdx,[rcx+68]
       test      rdx,rdx
       je        short M00_L02
       lea       r8,[rdx+10]
       mov       edx,[rdx+8]
M00_L00:
       mov       rcx,[rcx+80]
       test      rcx,rcx
       je        short M00_L03
       lea       rax,[rcx+10]
       mov       ecx,[rcx+8]
M00_L01:
       mov       [rsp+38],r8
       mov       [rsp+40],edx
       mov       [rsp+28],rax
       mov       [rsp+30],ecx
       lea       rcx,[rsp+38]
       lea       rdx,[rsp+28]
       mov       r8d,5
       call      qword ptr [7FFF58E44120]; SharpFFI.Primitives.Utf8.Utf8StringViewExtensions.IndexOfCore(System.ReadOnlySpan`1<Byte>, System.ReadOnlySpan`1<Byte>, System.StringComparison)
       not       eax
       shr       eax,1F
       add       rsp,48
       ret
M00_L02:
       xor       r8d,r8d
       xor       edx,edx
       jmp       short M00_L00
M00_L03:
       xor       eax,eax
       xor       ecx,ecx
       jmp       short M00_L01
; Total bytes of code 124
```
```assembly
; SharpFFI.Primitives.Utf8.Utf8StringViewExtensions.IndexOfCore(System.ReadOnlySpan`1<Byte>, System.ReadOnlySpan`1<Byte>, System.StringComparison)
;         if (comparisonType == StringComparison.Ordinal)
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             return span.IndexOf(value);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         if ((uint)comparisonType > (uint)StringComparison.OrdinalIgnoreCase)
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             ThrowInvalidStringComparison(comparisonType);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         if (comparisonType == StringComparison.OrdinalIgnoreCase && Ascii.IsValid(span) && Ascii.IsValid(value))
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             return IndexOfAsciiIgnoreCase(span, value);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         char[]? rentedA = null;
;         ^^^^^^^^^^^^^^^^^^^^^^^
;         char[]? rentedB = null;
;         ^^^^^^^^^^^^^^^^^^^^^^^
;         var stackA = span.Length <= 256 ? stackalloc char[256] : default;
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         var stackB = value.Length <= 256 ? stackalloc char[256] : default;
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             var bufA = span.Length <= 256 ? stackA : (rentedA = ArrayPool<char>.Shared.Rent(span.Length));
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             var bufB = value.Length <= 256 ? stackB : (rentedB = ArrayPool<char>.Shared.Rent(value.Length));
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             var charsA = bufA[..Encoding.UTF8.GetChars(span, bufA)];
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             return charIdx < 0 ? -1 : CharIndexToUtf8ByteIndex(span, charIdx);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;     }
;     ^
;             if (rentedA is not null) ArrayPool<char>.Shared.Return(rentedA);
;             ^^^^^^^^^^^^^^^^^^^^^^^^
;             if (rentedB is not null) ArrayPool<char>.Shared.Return(rentedB);
;             ^^^^^^^^^^^^^^^^^^^^^^^^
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
       sub       rsp,1A8
       vmovaps   [rsp+190],xmm6
       vmovaps   [rsp+180],xmm7
       vmovaps   [rsp+170],xmm8
       vmovaps   [rsp+160],xmm9
       lea       rbp,[rsp+40]
       xor       eax,eax
       mov       [rbp+48],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu32 [rbp+50],zmm4
       vmovdqu32 [rbp+90],zmm4
       vmovdqu32 [rbp+0D0],zmm4
       vmovdqa32 [rbp+110],xmm4
       mov       rax,0C28076DE9870
       mov       [rbp+8],rax
       mov       ebx,r8d
       mov       rsi,[rdx]
       mov       edi,[rdx+8]
       mov       r14,[rcx]
       mov       r15d,[rcx+8]
       cmp       ebx,4
       je        near ptr M01_L73
       cmp       ebx,5
       ja        near ptr M01_L75
       cmp       ebx,5
       jne       short M01_L00
       mov       rcx,r14
       mov       edx,r15d
       call      qword ptr [7FFF58E44228]; System.Text.Ascii.IsValidCore[[System.Byte, System.Private.CoreLib]](Byte ByRef, Int32)
       test      eax,eax
       jne       near ptr M01_L76
M01_L00:
       xor       ecx,ecx
       mov       [rbp+40],rcx
       mov       [rbp+38],rcx
       cmp       r15d,100
       jg        near ptr M01_L78
       test      [rsp],esp
       sub       rsp,200
       lea       rcx,[rsp+40]
       vxorps    ymm0,ymm0,ymm0
       vmovdqu32 [rcx],zmm0
       vmovdqu32 [rcx+40],zmm0
       vmovdqu32 [rcx+80],zmm0
       vmovdqu32 [rcx+0C0],zmm0
       vmovdqu32 [rcx+100],zmm0
       vmovdqu32 [rcx+140],zmm0
       vmovdqu32 [rcx+180],zmm0
       vmovdqu32 [rcx+1C0],zmm0
       mov       r13,rcx
       mov       r12d,100
M01_L01:
       cmp       edi,100
       jg        near ptr M01_L79
       test      [rsp],esp
       sub       rsp,200
       lea       rcx,[rsp+40]
       vxorps    ymm0,ymm0,ymm0
       vmovdqu32 [rcx],zmm0
       vmovdqu32 [rcx+40],zmm0
       vmovdqu32 [rcx+80],zmm0
       vmovdqu32 [rcx+0C0],zmm0
       vmovdqu32 [rcx+100],zmm0
       vmovdqu32 [rcx+140],zmm0
       vmovdqu32 [rcx+180],zmm0
       vmovdqu32 [rcx+1C0],zmm0
       mov       rax,rcx
       mov       r8d,100
M01_L02:
       cmp       r15d,100
       jg        near ptr M01_L13
M01_L03:
       cmp       edi,100
       jg        near ptr M01_L16
       mov       [rbp+18],rax
       mov       [rbp+0A0],r8d
M01_L04:
       mov       rcx,1FF44000108
       mov       r10,[rcx]
       mov       [rbp+10],r10
       mov       [rbp+30],r10
       mov       [rbp+118],r14
       mov       r9,r14
       mov       [rbp+98],r9
       mov       [rbp+110],r13
       mov       [rbp+90],r13
       lea       rcx,[rbp+100]
       mov       [rsp+20],rcx
       lea       rcx,[rbp+0F8]
       mov       [rsp+28],rcx
       mov       rcx,r9
       mov       edx,r15d
       mov       r8,[rbp+90]
       mov       r9d,r12d
       call      qword ptr [7FFF58C24E70]; System.Text.Unicode.Utf8Utility.TranscodeToUtf16(Byte*, Int32, Char*, Int32, Byte* ByRef, Char* ByRef)
       mov       ecx,[rbp+100]
       mov       rdx,[rbp+98]
       sub       ecx,edx
       mov       rax,[rbp+0F8]
       mov       r9,[rbp+90]
       sub       rax,r9
       mov       r10,rax
       shr       r10,3F
       add       rax,r10
       sar       rax,1
       cmp       ecx,r15d
       jne       near ptr M01_L19
       mov       r10d,eax
M01_L05:
       xor       ecx,ecx
       mov       [rbp+118],rcx
       mov       [rbp+110],rcx
       mov       [rbp+10C],r10d
       cmp       r10d,r12d
       ja        near ptr M01_L66
       mov       r12,[rbp+10]
       mov       [rbp+0F0],rsi
       mov       rax,[rbp+18]
       mov       [rbp+0E8],rax
       mov       [rbp+18],rax
       mov       r11,rax
       mov       [rbp+88],r11
       lea       rcx,[rbp+0E0]
       mov       [rsp+20],rcx
       lea       rcx,[rbp+0D8]
       mov       [rsp+28],rcx
       mov       rcx,rsi
       mov       edx,edi
       mov       r8,r11
       mov       r9d,[rbp+0A0]
       call      qword ptr [7FFF58C24E70]; System.Text.Unicode.Utf8Utility.TranscodeToUtf16(Byte*, Int32, Char*, Int32, Byte* ByRef, Char* ByRef)
       mov       ecx,[rbp+0E0]
       sub       ecx,esi
       mov       rax,[rbp+0D8]
       mov       r9,[rbp+88]
       sub       rax,r9
       mov       r10,rax
       shr       r10,3F
       add       rax,r10
       sar       rax,1
       cmp       ecx,edi
       jne       near ptr M01_L20
       mov       edi,eax
M01_L06:
       xor       ecx,ecx
       mov       [rbp+0F0],rcx
       mov       [rbp+0E8],rcx
       cmp       edi,[rbp+0A0]
       ja        near ptr M01_L66
       cmp       ebx,1
       jbe       near ptr M01_L21
       lea       ecx,[rbx-2]
       cmp       ecx,1
       jbe       near ptr M01_L22
       mov       ebx,edi
       test      ebx,ebx
       je        near ptr M01_L23
       mov       esi,[rbp+10C]
       cmp       ebx,esi
       jg        near ptr M01_L36
       mov       r12,[rbp+18]
       mov       rax,r12
       mov       [rbp+28],rax
       movzx     r8d,word ptr [rax]
       cmp       r8d,7F
       jle       near ptr M01_L24
       mov       [rbp+78],r13
       mov       [rbp+80],esi
       mov       [rbp+68],r12
       mov       [rbp+70],edi
       lea       rcx,[rbp+78]
       lea       rdx,[rbp+68]
       call      qword ptr [7FFF58E44258]; System.Globalization.OrdinalCasing.IndexOf(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>)
M01_L07:
       test      eax,eax
       jl        near ptr M01_L68
       xor       ecx,ecx
       xor       edx,edx
M01_L08:
       cmp       edx,eax
       jge       near ptr M01_L12
       cmp       ecx,r15d
       jge       near ptr M01_L12
       ja        near ptr M01_L66
       mov       r8d,ecx
       add       r8,r14
       mov       r10d,r15d
       sub       r10d,ecx
       xor       r9d,r9d
       test      r10d,r10d
       je        near ptr M01_L64
       test      r10d,r10d
       je        near ptr M01_L67
       movzx     r11d,byte ptr [r8]
       cmp       r11d,7F
       jbe       near ptr M01_L62
       mov       r9d,1
       add       r11d,0FFFFFF3E
       cmp       r11d,32
       ja        near ptr M01_L65
       shl       r11d,6
       cmp       r10d,1
       jle       near ptr M01_L64
       cmp       r10d,1
       jbe       near ptr M01_L67
       movzx     ebx,byte ptr [r8+1]
       movsx     rbx,bl
       cmp       ebx,0FFFFFFC0
       jge       near ptr M01_L65
       lea       r11d,[r11+rbx+100]
       cmp       r11d,800
       jae       near ptr M01_L63
M01_L09:
       inc       r9d
M01_L10:
       mov       r8d,r11d
M01_L11:
       add       r8d,1FF0000
       shr       r8d,18
       add       edx,r8d
       add       ecx,r9d
       jmp       near ptr M01_L08
M01_L12:
       mov       ebx,ecx
       jmp       near ptr M01_L69
M01_L13:
       mov       [rbp+20],rax
       mov       [rbp+0A4],r8d
       mov       rcx,1FF440002B0
       mov       rcx,[rcx]
       mov       edx,r15d
       call      qword ptr [7FFF58C49838]; Precode of System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Rent(Int32)
       mov       [rbp+40],rax
       test      rax,rax
       jne       short M01_L14
       xor       r13d,r13d
       xor       r12d,r12d
       jmp       short M01_L15
M01_L14:
       lea       r13,[rax+10]
       mov       r12d,[rax+8]
M01_L15:
       mov       rax,[rbp+20]
       mov       r8d,[rbp+0A4]
       jmp       near ptr M01_L03
M01_L16:
       mov       rcx,1FF440002B0
       mov       rcx,[rcx]
       mov       edx,edi
       call      qword ptr [7FFF58C49838]; Precode of System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Rent(Int32)
       mov       [rbp+38],rax
       test      rax,rax
       jne       short M01_L17
       xor       ecx,ecx
       xor       r8d,r8d
       jmp       short M01_L18
M01_L17:
       lea       rcx,[rax+10]
       mov       r8d,[rax+8]
M01_L18:
       mov       [rbp+18],rcx
       mov       [rbp+0A0],r8d
       jmp       near ptr M01_L04
M01_L19:
       mov       [rsp+20],r12d
       mov       [rsp+28],ecx
       mov       [rsp+30],eax
       mov       dword ptr [rsp+38],1
       mov       rcx,[rbp+30]
       mov       r8d,r15d
       call      qword ptr [7FFF58E46AA8]
       mov       r10d,eax
       jmp       near ptr M01_L05
M01_L20:
       mov       r10d,[rbp+0A0]
       mov       [rsp+20],r10d
       mov       [rsp+28],ecx
       mov       [rsp+30],eax
       mov       dword ptr [rsp+38],1
       mov       rcx,r12
       mov       rdx,rsi
       mov       r8d,edi
       call      qword ptr [7FFF58E46AA8]
       mov       edi,eax
       jmp       near ptr M01_L06
M01_L21:
       call      qword ptr [7FFF58A5D308]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rcx,rax
       mov       [rbp+78],r13
       mov       esi,[rbp+10C]
       mov       [rbp+80],esi
       mov       r12,[rbp+18]
       mov       [rbp+68],r12
       mov       [rbp+70],edi
       lea       rdx,[rbp+78]
       lea       r8,[rbp+68]
       mov       r9d,ebx
       and       r9d,1
       cmp       [rcx],ecx
       call      qword ptr [7FFF58E46B08]
       jmp       near ptr M01_L07
M01_L22:
       mov       rcx,offset MT_System.Globalization.CompareInfo
       call      qword ptr [7FFF58A55728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,1FF44001378
       mov       rcx,[rcx]
       mov       [rbp+78],r13
       mov       esi,[rbp+10C]
       mov       [rbp+80],esi
       mov       r12,[rbp+18]
       mov       [rbp+68],r12
       mov       [rbp+70],edi
       lea       rdx,[rbp+78]
       lea       r8,[rbp+68]
       mov       r9d,ebx
       and       r9d,1
       cmp       [rcx],ecx
       call      qword ptr [7FFF58E46B08]
       jmp       near ptr M01_L07
M01_L23:
       xor       eax,eax
       jmp       near ptr M01_L07
M01_L24:
       lea       r12d,[rbx-1]
       sub       esi,r12d
       xor       edi,edi
       xor       r10d,r10d
       xor       r9d,r9d
       test      r12d,r12d
       je        short M01_L25
       cmp       esi,8
       jl        short M01_L25
       movsxd    rcx,r12d
       movzx     ecx,word ptr [rax+rcx*2]
       cmp       ecx,7F
       jle       near ptr M01_L37
M01_L25:
       mov       edx,r8d
       or        edx,20
       add       edx,0FFFFFF9F
       cmp       edx,19
       ja        short M01_L26
       mov       r9d,r8d
       or        r9d,20
       movzx     edi,r9w
       mov       r9d,1
M01_L26:
       mov       [rbp+0C4],r9d
       test      r9d,r9d
       jne       short M01_L29
       mov       [rbp+0C8],r10
       lea       rcx,[r13+r10*2]
       mov       [rbp+0D4],r8d
       movsx     rdx,r8w
       movzx     r11d,dx
       dec       r11d
       cmp       r11d,0FE
       jae       short M01_L27
       mov       r8d,esi
       call      qword ptr [7FFF58C2C420]; System.PackedSpanHelpers.IndexOf[[System.SpanHelpers+DontNegate`1[[System.Int16, System.Private.CoreLib]], System.Private.CoreLib],[System.PackedSpanHelpers+NopTransform, System.Private.CoreLib]](Int16 ByRef, Int16, Int32)
       jmp       short M01_L28
M01_L27:
       mov       r8d,esi
       call      qword ptr [7FFF58A57288]; System.SpanHelpers.NonPackedIndexOfValueType[[System.Int16, System.Private.CoreLib],[System.SpanHelpers+DontNegate`1[[System.Int16, System.Private.CoreLib]], System.Private.CoreLib]](Int16 ByRef, Int16, Int32)
M01_L28:
       jmp       short M01_L30
M01_L29:
       mov       [rbp+0D4],r8d
       mov       [rbp+0C8],r10
       lea       rcx,[r13+r10*2]
       movsx     rdx,di
       mov       r8d,esi
       call      qword ptr [7FFF58E46E08]
M01_L30:
       test      eax,eax
       jl        near ptr M01_L36
       sub       esi,eax
       test      esi,esi
       jle       near ptr M01_L36
       mov       ecx,eax
       mov       r10,rcx
       add       r10,[rbp+0C8]
       mov       rbx,r10
       test      r12d,r12d
       je        short M01_L35
       lea       rcx,[r13+rbx*2+2]
       mov       rax,[rbp+28]
       lea       rdx,[rax+2]
       cmp       r12d,8
       jge       short M01_L31
       mov       r8d,r12d
       call      qword ptr [7FFF58E47018]
       jmp       short M01_L34
M01_L31:
       cmp       r12d,20
       jl        short M01_L32
       mov       r8d,r12d
       call      qword ptr [7FFF58E46E20]
       jmp       short M01_L34
M01_L32:
       cmp       r12d,10
       jl        short M01_L33
       mov       r8d,r12d
       call      qword ptr [7FFF58E46E38]
       jmp       short M01_L34
M01_L33:
       mov       r8d,r12d
       call      qword ptr [7FFF58E46E50]
M01_L34:
       test      eax,eax
       jne       short M01_L35
       dec       esi
       inc       rbx
       test      esi,esi
       mov       r10,rbx
       mov       rax,[rbp+28]
       mov       r8d,[rbp+0D4]
       mov       r9d,[rbp+0C4]
       jg        near ptr M01_L26
       jmp       short M01_L36
M01_L35:
       mov       eax,ebx
       jmp       near ptr M01_L07
M01_L36:
       mov       eax,0FFFFFFFF
       jmp       near ptr M01_L07
M01_L37:
       or        r8d,20
       movzx     r8d,r8w
       mov       edi,r8d
       or        ecx,20
       movzx     ecx,cx
       movsxd    r12,r12d
       jmp       short M01_L39
M01_L38:
       movzx     edx,word ptr [rax+r12*2-2]
       cmp       edx,7F
       jg        short M01_L40
       dec       r12
       or        edx,20
       movzx     ecx,dx
M01_L39:
       cmp       ecx,edi
       jne       short M01_L40
       cmp       r12,1
       jg        short M01_L38
M01_L40:
       lea       edx,[rsi-10]
       test      edx,edx
       jl        near ptr M01_L51
       vpbroadcastw ymm6,edi
       vpbroadcastw ymm7,ecx
       mov       edi,esi
       add       rdi,0FFFFFFFFFFFFFFF0
M01_L41:
       vmovups   ymm0,[r13+r10*2]
       vpord     ymm0,ymm0,dword bcst [7FFF58AD0DC8]
       vpcmpeqw  ymm0,ymm0,ymm6
       lea       rcx,[r10+r12]
       vmovups   ymm1,[r13+rcx*2]
       vpord     ymm1,ymm1,dword bcst [7FFF58AD0DC8]
       vpcmpeqw  ymm1,ymm1,ymm7
       vpand     ymm0,ymm1,ymm0
       vptest    ymm0,ymm0
       jne       short M01_L43
       jmp       near ptr M01_L49
M01_L42:
       cmp       r10,rdi
       jle       short M01_L41
       mov       r10,rdi
       jmp       short M01_L41
M01_L43:
       vpmovmskb r9d,ymm0
M01_L44:
       mov       [rbp+0B4],r9d
       xor       ecx,ecx
       tzcnt     ecx,r9d
       shr       ecx,1
       mov       r11d,ecx
       mov       [rbp+0A8],r11
       mov       [rbp+0C8],r10
       lea       rcx,[r10+r11]
       lea       rcx,[r13+rcx*2]
       cmp       ebx,8
       jge       short M01_L45
       mov       rdx,rax
       mov       r8d,ebx
       vextractf128 xmm8,ymm6,1
       vextractf128 xmm9,ymm7,1
       call      qword ptr [7FFF58E47018]
       vinsertf128 ymm6,ymm6,xmm8,1
       vinsertf128 ymm7,ymm7,xmm9,1
       jmp       short M01_L48
M01_L45:
       cmp       ebx,20
       jl        short M01_L46
       mov       rdx,rax
       mov       r8d,ebx
       vextractf128 xmm8,ymm6,1
       vextractf128 xmm9,ymm7,1
       call      qword ptr [7FFF58E46E20]
       vinsertf128 ymm6,ymm6,xmm8,1
       vinsertf128 ymm7,ymm7,xmm9,1
       jmp       short M01_L48
M01_L46:
       cmp       ebx,10
       jl        short M01_L47
       mov       rdx,rax
       mov       r8d,ebx
       vextractf128 xmm8,ymm6,1
       vextractf128 xmm9,ymm7,1
       call      qword ptr [7FFF58E46E38]
       vinsertf128 ymm6,ymm6,xmm8,1
       vinsertf128 ymm7,ymm7,xmm9,1
       jmp       short M01_L48
M01_L47:
       mov       rdx,rax
       mov       r8d,ebx
       vextractf128 xmm8,ymm6,1
       vextractf128 xmm9,ymm7,1
       call      qword ptr [7FFF58E46E50]
       vinsertf128 ymm6,ymm6,xmm8,1
       vinsertf128 ymm7,ymm7,xmm9,1
M01_L48:
       test      eax,eax
       jne       short M01_L50
       blsr      ecx,[rbp+0B4]
       blsr      r9d,ecx
       mov       ecx,r9d
       test      ecx,ecx
       mov       r9d,ecx
       mov       rax,[rbp+28]
       mov       r10,[rbp+0C8]
       jne       near ptr M01_L44
M01_L49:
       add       r10,10
       mov       ecx,esi
       cmp       r10,rcx
       je        near ptr M01_L36
       jmp       near ptr M01_L42
M01_L50:
       mov       r10,[rbp+0C8]
       mov       eax,r10d
       add       eax,[rbp+0A8]
       jmp       near ptr M01_L07
M01_L51:
       vpbroadcastw xmm6,edi
       vpbroadcastw xmm7,ecx
       mov       edi,esi
       add       rdi,0FFFFFFFFFFFFFFF8
M01_L52:
       vmovups   xmm0,[r13+r10*2]
       vpord     xmm0,xmm0,dword bcst [7FFF58AD0DC8]
       vpcmpeqw  xmm0,xmm0,xmm6
       lea       rcx,[r10+r12]
       vmovups   xmm1,[r13+rcx*2]
       vpord     xmm1,xmm1,dword bcst [7FFF58AD0DC8]
       vpcmpeqw  xmm1,xmm1,xmm7
       vpand     xmm0,xmm1,xmm0
       vptest    xmm0,xmm0
       jne       short M01_L54
       jmp       near ptr M01_L60
M01_L53:
       cmp       r10,rdi
       jle       short M01_L52
       mov       r10,rdi
       jmp       short M01_L52
M01_L54:
       vpmovmskb r9d,xmm0
M01_L55:
       mov       [rbp+0C0],r9d
       xor       ecx,ecx
       tzcnt     ecx,r9d
       shr       ecx,1
       mov       r11d,ecx
       mov       [rbp+0B8],r11
       mov       [rbp+0C8],r10
       lea       rcx,[r10+r11]
       lea       rcx,[r13+rcx*2]
       cmp       ebx,8
       jge       short M01_L56
       mov       rdx,rax
       mov       r8d,ebx
       call      qword ptr [7FFF58E47018]
       jmp       short M01_L59
M01_L56:
       cmp       ebx,20
       jl        short M01_L57
       mov       rdx,rax
       mov       r8d,ebx
       call      qword ptr [7FFF58E46E20]
       jmp       short M01_L59
M01_L57:
       cmp       ebx,10
       jl        short M01_L58
       mov       rdx,rax
       mov       r8d,ebx
       call      qword ptr [7FFF58E46E38]
       jmp       short M01_L59
M01_L58:
       mov       rdx,rax
       mov       r8d,ebx
       call      qword ptr [7FFF58E46E50]
M01_L59:
       test      eax,eax
       jne       short M01_L61
       blsr      edx,[rbp+0C0]
       blsr      r9d,edx
       mov       edx,r9d
       test      edx,edx
       mov       r9d,edx
       mov       rax,[rbp+28]
       mov       r10,[rbp+0C8]
       jne       near ptr M01_L55
M01_L60:
       add       r10,8
       mov       edx,esi
       cmp       r10,rdx
       je        near ptr M01_L36
       jmp       near ptr M01_L53
M01_L61:
       mov       r10,[rbp+0C8]
       mov       eax,r10d
       add       eax,[rbp+0B8]
       jmp       near ptr M01_L07
M01_L62:
       mov       r9d,1
       jmp       near ptr M01_L10
M01_L63:
       lea       ebx,[r11-820]
       cmp       ebx,4EF
       ja        near ptr M01_L65
       lea       ebx,[r11-0B60]
       cmp       ebx,1F
       jbe       near ptr M01_L65
       lea       ebx,[r11-0C00]
       cmp       ebx,0F
       jbe       short M01_L65
       mov       r9d,2
       cmp       r10d,2
       jle       short M01_L64
       cmp       r10d,2
       jbe       short M01_L67
       movzx     ebx,byte ptr [r8+2]
       movsx     rbx,bl
       cmp       ebx,0FFFFFFC0
       jge       short M01_L65
       shl       r11d,6
       lea       r11d,[r11+rbx-1FF80]
       cmp       r11d,0FFFF
       jbe       near ptr M01_L09
       mov       r9d,3
       cmp       r10d,3
       jle       short M01_L64
       cmp       r10d,3
       jbe       short M01_L67
       movzx     r8d,byte ptr [r8+3]
       movsx     rbx,r8b
       cmp       ebx,0FFFFFFC0
       jge       short M01_L65
       shl       r11d,6
       lea       r11d,[r11+rbx-3FFF80]
       jmp       near ptr M01_L09
M01_L64:
       mov       r8d,0FFFD
       jmp       near ptr M01_L11
M01_L65:
       jmp       short M01_L64
M01_L66:
       call      qword ptr [7FFF58C27D50]
       int       3
M01_L67:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M01_L68:
       mov       ebx,0FFFFFFFF
M01_L69:
       cmp       qword ptr [rbp+40],0
       jne       near ptr M01_L80
M01_L70:
       cmp       qword ptr [rbp+38],0
       jne       near ptr M01_L81
M01_L71:
       mov       eax,ebx
       mov       r8,0C28076DE9870
       cmp       [rbp+8],r8
       je        short M01_L72
       call      CORINFO_HELP_FAIL_FAST
M01_L72:
       nop
       vzeroupper
       vmovaps   xmm6,[rbp+150]
       vmovaps   xmm7,[rbp+140]
       vmovaps   xmm8,[rbp+130]
       vmovaps   xmm9,[rbp+120]
       lea       rsp,[rbp+168]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L73:
       mov       rcx,r14
       mov       edx,r15d
       mov       r8,rsi
       mov       r9d,edi
       call      qword ptr [7FFF58E47648]
       mov       r8,0C28076DE9870
       cmp       [rbp+8],r8
       je        short M01_L74
       call      CORINFO_HELP_FAIL_FAST
M01_L74:
       nop
       vzeroupper
       vmovaps   xmm6,[rbp+150]
       vmovaps   xmm7,[rbp+140]
       vmovaps   xmm8,[rbp+130]
       vmovaps   xmm9,[rbp+120]
       lea       rsp,[rbp+168]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L75:
       mov       ecx,ebx
       call      qword ptr [7FFF58E44150]
       int       3
M01_L76:
       mov       rcx,rsi
       mov       edx,edi
       call      qword ptr [7FFF58E44228]; System.Text.Ascii.IsValidCore[[System.Byte, System.Private.CoreLib]](Byte ByRef, Int32)
       test      eax,eax
       je        near ptr M01_L00
       mov       [rbp+58],r14
       mov       [rbp+60],r15d
       mov       [rbp+48],rsi
       mov       [rbp+50],edi
       lea       rcx,[rbp+58]
       lea       rdx,[rbp+48]
       call      qword ptr [7FFF58E44180]
       mov       r8,0C28076DE9870
       cmp       [rbp+8],r8
       je        short M01_L77
       call      CORINFO_HELP_FAIL_FAST
M01_L77:
       nop
       vzeroupper
       vmovaps   xmm6,[rbp+150]
       vmovaps   xmm7,[rbp+140]
       vmovaps   xmm8,[rbp+130]
       vmovaps   xmm9,[rbp+120]
       lea       rsp,[rbp+168]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L78:
       xor       r13d,r13d
       xor       r12d,r12d
       jmp       near ptr M01_L01
M01_L79:
       xor       eax,eax
       mov       [rbp+20],rax
       xor       r8d,r8d
       mov       [rbp+0A4],r8d
       mov       rax,[rbp+20]
       mov       r8d,[rbp+0A4]
       jmp       near ptr M01_L02
M01_L80:
       mov       rcx,1FF440002B0
       mov       rcx,[rcx]
       mov       rdx,[rbp+40]
       xor       r8d,r8d
       call      qword ptr [7FFF58C49840]; Precode of System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Return(Char[], Boolean)
       jmp       near ptr M01_L70
M01_L81:
       mov       rcx,1FF440002B0
       mov       rcx,[rcx]
       mov       rdx,[rbp+38]
       xor       r8d,r8d
       call      qword ptr [7FFF58C49840]; Precode of System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Return(Char[], Boolean)
       jmp       near ptr M01_L71
       sub       rsp,48
       cmp       qword ptr [rbp+40],0
       je        short M01_L82
       mov       rcx,1FF440002B0
       mov       rcx,[rcx]
       mov       rdx,[rbp+40]
       xor       r8d,r8d
       call      qword ptr [7FFF58C49840]; Precode of System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Return(Char[], Boolean)
M01_L82:
       cmp       qword ptr [rbp+38],0
       je        short M01_L83
       mov       rcx,1FF440002B0
       mov       rcx,[rcx]
       mov       rdx,[rbp+38]
       xor       r8d,r8d
       call      qword ptr [7FFF58C49840]; Precode of System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Return(Char[], Boolean)
M01_L83:
       nop
       vzeroupper
       add       rsp,48
       ret
; Total bytes of code 3235
```
```assembly
; System.Text.Ascii.IsValidCore[[System.Byte, System.Private.CoreLib]](Byte ByRef, Int32)
       cmp       edx,10
       jl        short M02_L01
       mov       eax,edx
       add       rax,rcx
       cmp       edx,20
       jle       near ptr M02_L06
       cmp       edx,40
       jle       near ptr M02_L07
       cmp       edx,80
       jle       near ptr M02_L11
       vmovups   ymm0,[rcx]
       vmovups   ymm1,[rcx+20]
       vpternlogd ymm0,ymm1,[rcx+40],0FE
       vpor      ymm0,ymm0,[rcx+60]
       vptest    ymm0,ymmword ptr [7FFF58AD1000]
       je        near ptr M02_L08
M02_L00:
       xor       eax,eax
       vzeroupper
       ret
M02_L01:
       movsxd    rax,edx
       cmp       rax,8
       jge       short M02_L05
       cmp       edx,4
       jl        short M02_L02
       mov       eax,[rcx]
       add       edx,0FFFFFFFC
       movsxd    rdx,edx
       or        eax,[rcx+rdx]
       test      eax,80808080
       sete      dl
       movzx     edx,dl
       jmp       near ptr M02_L12
M02_L02:
       xor       eax,eax
       jmp       short M02_L04
M02_L03:
       cmp       byte ptr [rcx+rax],7F
       ja        short M02_L00
       inc       rax
M02_L04:
       mov       r8d,edx
       cmp       rax,r8
       jb        short M02_L03
       mov       eax,1
       vzeroupper
       ret
M02_L05:
       mov       rax,[rcx]
       movsxd    rdx,edx
       or        rax,[rcx+rdx-8]
       mov       rcx,8080808080808080
       test      rcx,rax
       sete      dl
       movzx     edx,dl
       jmp       near ptr M02_L12
M02_L06:
       vmovups   xmm0,[rcx]
       vmovups   xmm1,[rax-10]
       vpternlogd xmm0,xmm1,dword bcst [7FFF58AD1000],0A8
       vptest    xmm0,xmm0
       sete      dl
       movzx     edx,dl
       jmp       near ptr M02_L12
M02_L07:
       vmovups   ymm0,[rcx]
       vmovups   ymm1,[rax-20]
       vpternlogd ymm0,ymm1,dword bcst [7FFF58AD1000],0A8
       vptest    ymm0,ymm0
       sete      dl
       movzx     edx,dl
       jmp       short M02_L12
M02_L08:
       mov       r8,rcx
       and       r8,1F
       neg       r8
       add       r8,80
       mov       edx,edx
       add       rdx,0FFFFFFFFFFFFFF80
       jmp       short M02_L10
M02_L09:
       lea       r10,[rcx+r8]
       vmovups   ymm0,[r10]
       vmovups   ymm1,[r10+20]
       vpternlogd ymm0,ymm1,[r10+40],0FE
       vpor      ymm0,ymm0,[r10+60]
       vptest    ymm0,ymmword ptr [7FFF58AD1000]
       jne       near ptr M02_L00
       add       r8,80
M02_L10:
       cmp       r8,rdx
       jb        short M02_L09
       add       rcx,rdx
M02_L11:
       vmovups   ymm0,[rcx]
       vmovups   ymm1,[rcx+20]
       vpternlogd ymm0,ymm1,[rax-40],0FE
       vpor      ymm0,ymm0,[rax-20]
       vptest    ymm0,ymmword ptr [7FFF58AD1000]
       sete      dl
       movzx     edx,dl
M02_L12:
       movzx     eax,dl
       vzeroupper
       ret
; Total bytes of code 386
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
       jb        short M03_L01
       cmp       rax,40
       jae       near ptr M03_L14
       cmp       rax,20
       jae       near ptr M03_L38
       lea       r11,[rax-10]
       vmovups   xmm0,[rcx]
       vptest    xmm0,xmmword ptr [7FFF58ACE660]
       jne       short M03_L01
       vpmovzxbw xmm1,xmm0
       vpsrldq   xmm0,xmm0,8
       vpmovzxbw xmm0,xmm0
       vmovups   [r8],xmm1
       vmovups   [r8+10],xmm0
       lea       rbx,[r8+20]
       test      bl,1
       jne       near ptr M03_L42
       and       rbx,0FFFFFFFFFFFFFFF0
       mov       r10,rbx
       sub       r10,r8
       shr       r10,1
M03_L00:
       cmp       r10,r11
       jbe       near ptr M03_L31
M03_L01:
       sub       rax,r10
       cmp       rax,4
       jb        near ptr M03_L44
       lea       r11,[r10+rax-4]
M03_L02:
       mov       ebx,[rcx+r10]
       test      ebx,80808080
       je        near ptr M03_L43
M03_L03:
       movzx     eax,bl
       test      al,80
       je        near ptr M03_L46
M03_L04:
       add       rcx,r10
       lea       r8,[r8+r10*2]
       cmp       r10d,edx
       je        near ptr M03_L47
       sub       edx,r10d
       sub       r9d,r10d
       cmp       edx,4
       jl        near ptr M03_L37
       mov       edx,edx
       lea       rdx,[rcx+rdx-4]
M03_L05:
       mov       eax,[rcx]
M03_L06:
       test      eax,80808080
       je        near ptr M03_L48
M03_L07:
       test      al,80
       jne       short M03_L11
       cmp       r9d,3
       jl        near ptr M03_L19
       mov       r10d,1
       movzx     r11d,al
       mov       [r8],r11w
       test      eax,8000
       je        near ptr M03_L18
M03_L08:
       add       rcx,r10
       lea       r8,[r8+r10*2]
       sub       r9d,r10d
M03_L09:
       cmp       rcx,rdx
       ja        near ptr M03_L28
M03_L10:
       mov       eax,[rcx]
M03_L11:
       lea       r10d,[rax-80C0]
       test      r10d,0C0E0
       jne       near ptr M03_L23
       cmp       al,0C2
       jb        near ptr M03_L36
       mov       r10d,eax
       and       r10d,0C0FF0000
       add       r10d,7F3E0000
       cmp       r10d,1D0000
       ja        short M03_L13
M03_L12:
       cmp       r9d,2
       jl        near ptr M03_L28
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
       ja        near ptr M03_L28
       mov       eax,[rcx]
       mov       r10d,eax
       and       r10d,0C0FF
       add       r10d,0FFFF7F3E
       cmp       r10d,1D
       ja        near ptr M03_L06
       mov       r10d,eax
       and       r10d,0C0FF0000
       add       r10d,7F3E0000
       cmp       r10d,1D0000
       jbe       short M03_L12
M03_L13:
       mov       r10d,eax
       shr       r10d,8
       movzx     r10d,r10b
       movzx     r11d,al
       shl       r11d,6
       lea       r10d,[r10+r11-3080]
       test      eax,800000
       jne       near ptr M03_L22
       test      eax,eax
       jge       near ptr M03_L33
       cmp       r9d,2
       jl        near ptr M03_L28
       mov       [r8],r10w
       shr       eax,10
       movzx     r10d,al
       mov       [r8+2],r10w
       add       rcx,3
       add       r8,4
       add       r9d,0FFFFFFFE
       cmp       rdx,rcx
       jb        near ptr M03_L28
       jmp       near ptr M03_L10
M03_L14:
       lea       r11,[rax-40]
       vmovups   zmm0,[rcx]
       vbroadcastss zmm1,dword ptr [7FFF58ACE660]
       vptestmd  k1,zmm0,zmm1
       kortestw  k1,k1
       jne       near ptr M03_L01
       vmovaps   zmm2,zmm0
       vpmovzxbw zmm2,ymm2
       vextracti32x8 ymm0,zmm0,1
       vpmovzxbw zmm0,ymm0
       vmovups   [r8],zmm2
       vmovups   [r8+40],zmm0
       lea       rbx,[r8+80]
       test      bl,1
       jne       short M03_L17
       and       rbx,0FFFFFFFFFFFFFFC0
       mov       r10,rbx
       sub       r10,r8
       shr       r10,1
M03_L15:
       cmp       r10,r11
       ja        near ptr M03_L01
M03_L16:
       vmovups   zmm0,[rcx+r10]
       vptestmd  k1,zmm0,zmm1
       kortestw  k1,k1
       jne       near ptr M03_L01
       vmovaps   zmm2,zmm0
       vpmovzxbw zmm2,ymm2
       vextracti32x8 ymm0,zmm0,1
       vpmovzxbw zmm0,ymm0
       vmovups   [rbx],zmm2
       vmovups   [rbx+40],zmm0
       add       r10,40
       add       rbx,80
       cmp       r10,r11
       jbe       short M03_L16
       jmp       near ptr M03_L01
M03_L17:
       mov       r10d,40
       jmp       short M03_L15
M03_L18:
       mov       r10d,2
       mov       r11d,eax
       shr       r11d,8
       movzx     ebx,r11b
       mov       [r8+2],bx
       test      eax,800000
       jne       near ptr M03_L08
       mov       r10d,3
       shr       r11d,8
       movzx     eax,r11b
       mov       [r8+4],ax
       jmp       near ptr M03_L08
M03_L19:
       test      r9d,r9d
       je        short M03_L20
       inc       rcx
       mov       r10,r8
       lea       r8,[r10+2]
       movzx     r11d,al
       mov       [r10],r11w
       dec       r9d
       test      eax,8000
       jne       near ptr M03_L09
       test      r9d,r9d
       je        short M03_L20
       inc       rcx
       mov       r9d,eax
       shr       r9d,8
       mov       r10,r8
       lea       r8,[r10+2]
       movzx     r9d,r9b
       mov       [r10],r9w
       test      eax,800000
       jne       short M03_L21
M03_L20:
       mov       eax,1
       jmp       near ptr M03_L30
M03_L21:
       xor       r9d,r9d
       jmp       near ptr M03_L09
M03_L22:
       test      r9d,r9d
       je        near ptr M03_L28
       mov       [r8],r10w
       add       rcx,2
       add       r8,2
       dec       r9d
       cmp       rdx,rcx
       jb        near ptr M03_L28
       mov       eax,[rcx]
M03_L23:
       lea       r10d,[rax-8080E0]
       test      r10d,0C0C0F0
       jne       near ptr M03_L35
M03_L24:
       test      eax,200F
       je        near ptr M03_L36
       lea       r10d,[rax-200D]
       test      r10d,200F
       je        near ptr M03_L36
       test      r9d,r9d
       je        short M03_L20
       lea       r10d,[rax+20000000]
       test      r10d,0F0000000
       je        near ptr M03_L54
M03_L25:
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
M03_L26:
       test      eax,eax
       jge       short M03_L32
M03_L27:
       cmp       rcx,rdx
       jbe       near ptr M03_L55
M03_L28:
       sub       edx,ecx
       add       edx,4
       test      edx,edx
       jg        near ptr M03_L58
M03_L29:
       xor       eax,eax
M03_L30:
       mov       rdx,[rsp+38]
       mov       [rdx],rcx
       mov       r10,[rsp+40]
       mov       [r10],r8
       vzeroupper
       pop       rbx
       pop       rsi
       ret
M03_L31:
       vmovups   xmm0,[rcx+r10]
       vptest    xmm0,xmmword ptr [7FFF58ACE660]
       jne       near ptr M03_L01
       vpmovzxbw xmm1,xmm0
       vpsrldq   xmm0,xmm0,8
       vpmovzxbw xmm0,xmm0
       vmovups   [rbx],xmm1
       vmovups   [rbx+10],xmm0
       add       r10,10
       add       rbx,20
       cmp       r10,r11
       jbe       short M03_L31
       jmp       near ptr M03_L01
M03_L32:
       test      r9d,r9d
       je        near ptr M03_L20
       shr       eax,18
       mov       [r8],ax
       inc       rcx
       add       r8,2
       dec       r9d
       jmp       near ptr M03_L27
M03_L33:
       cmp       r9d,3
       jl        near ptr M03_L28
       mov       [r8],r10w
       shr       eax,10
       movzx     r10d,al
       mov       [r8+2],r10w
       shr       eax,8
       mov       [r8+4],ax
       add       rcx,4
       add       r8,6
       add       r9d,0FFFFFFFD
M03_L34:
       cmp       rcx,rdx
       jbe       near ptr M03_L05
       jmp       near ptr M03_L28
M03_L35:
       lea       r10d,[rax+7F7F7F10]
       test      r10d,0C0C0C0F8
       je        near ptr M03_L57
M03_L36:
       mov       eax,3
       jmp       near ptr M03_L30
M03_L37:
       test      edx,edx
       jg        near ptr M03_L58
       jmp       near ptr M03_L29
M03_L38:
       lea       r11,[rax-20]
       vmovups   ymm0,[rcx]
       vptest    ymm0,ymmword ptr [7FFF58ACE680]
       jne       near ptr M03_L01
       vmovaps   ymm1,ymm0
       vpmovzxbw ymm1,xmm1
       vextracti128 xmm0,ymm0,1
       vpmovzxbw ymm0,xmm0
       vmovups   [r8],ymm1
       vmovups   [r8+20],ymm0
       lea       rbx,[r8+40]
       test      bl,1
       jne       short M03_L39
       and       rbx,0FFFFFFFFFFFFFFE0
       mov       r10,rbx
       sub       r10,r8
       shr       r10,1
       jmp       short M03_L41
M03_L39:
       mov       r10d,20
       cmp       r10,r11
       ja        near ptr M03_L01
M03_L40:
       vmovups   ymm0,[rcx+r10]
       vptest    ymm0,ymmword ptr [7FFF58ACE680]
       jne       near ptr M03_L01
       vmovaps   ymm1,ymm0
       vpmovzxbw ymm1,xmm1
       vextracti128 xmm0,ymm0,1
       vpmovzxbw ymm0,xmm0
       vmovups   [rbx],ymm1
       vmovups   [rbx+20],ymm0
       add       r10,20
       add       rbx,40
M03_L41:
       cmp       r10,r11
       jbe       short M03_L40
       jmp       near ptr M03_L01
M03_L42:
       mov       r10d,10
       jmp       near ptr M03_L00
M03_L43:
       lea       rsi,[r8+r10*2]
       vmovd     xmm0,ebx
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [rsi],xmm0
       add       r10,4
       cmp       r10,r11
       jbe       near ptr M03_L02
M03_L44:
       test      al,2
       je        short M03_L45
       movzx     ebx,word ptr [rcx+r10]
       test      ebx,80808080
       jne       near ptr M03_L03
       movzx     r11d,bl
       mov       [r8+r10*2],r11w
       mov       r11d,ebx
       shr       r11d,8
       mov       [r8+r10*2+2],r11w
       add       r10,2
M03_L45:
       test      al,1
       je        near ptr M03_L04
       movzx     ebx,byte ptr [rcx+r10]
       test      bl,80
       jne       near ptr M03_L04
       mov       [r8+r10*2],bx
       inc       r10
       jmp       near ptr M03_L04
M03_L46:
       movzx     eax,bl
       mov       [r8+r10*2],ax
       inc       r10
       shr       ebx,8
       jmp       near ptr M03_L03
M03_L47:
       mov       rdx,[rsp+38]
       mov       [rdx],rcx
       mov       r10,[rsp+40]
       mov       [r10],r8
       xor       eax,eax
       vzeroupper
       pop       rbx
       pop       rsi
       ret
M03_L48:
       cmp       r9d,4
       jl        near ptr M03_L28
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
       jbe       short M03_L49
       mov       r10d,r9d
M03_L49:
       shr       r10d,3
       xor       r11d,r11d
       jmp       short M03_L51
M03_L50:
       mov       eax,[rcx]
       mov       ebx,[rcx+4]
       mov       esi,eax
       or        esi,ebx
       test      esi,80808080
       jne       short M03_L52
       add       rcx,8
       vmovd     xmm0,eax
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       vmovd     xmm0,ebx
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8+8],xmm0
       add       r8,10
       inc       r11d
M03_L51:
       cmp       r11d,r10d
       jb        short M03_L50
       jmp       near ptr M03_L56
M03_L52:
       test      eax,80808080
       jne       short M03_L53
       vmovd     xmm0,eax
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       mov       eax,ebx
       add       rcx,4
       add       r8,8
       add       r9d,0FFFFFFFC
M03_L53:
       shl       r11d,3
       sub       r9d,r11d
       jmp       near ptr M03_L07
M03_L54:
       cmp       r9d,1
       jle       near ptr M03_L25
       mov       r10,rdx
       sub       r10,rcx
       cmp       r10,3
       jl        near ptr M03_L25
       mov       r10d,[rcx+3]
       lea       r11d,[r10-8080E0]
       test      r11d,0C0C0F0
       jne       near ptr M03_L25
       test      r10d,200F
       je        near ptr M03_L25
       lea       r11d,[r10-200D]
       test      r11d,200F
       je        near ptr M03_L25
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
       jmp       near ptr M03_L26
M03_L55:
       mov       eax,[rcx]
       lea       r10d,[rax-8080E0]
       test      r10d,0C0C0F0
       je        near ptr M03_L24
       jmp       near ptr M03_L06
M03_L56:
       lea       eax,[r11*8]
       sub       r9d,eax
       jmp       near ptr M03_L34
M03_L57:
       movzx     r10d,ax
       ror       r10d,8
       add       r10d,0FFFFF70
       cmp       r10d,3FFFFFF
       ja        near ptr M03_L36
       cmp       r9d,2
       jl        near ptr M03_L20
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
       jmp       near ptr M03_L34
M03_L58:
       movzx     eax,byte ptr [rcx]
       cmp       eax,7F
       ja        short M03_L60
       test      r9d,r9d
       je        near ptr M03_L20
       mov       [r8],ax
       inc       rcx
       add       r8,2
       dec       edx
M03_L59:
       dec       r9d
       jmp       near ptr M03_L37
M03_L60:
       add       eax,0FFFFFF3E
       cmp       al,1D
       ja        short M03_L61
       cmp       edx,2
       jl        near ptr M03_L64
       movzx     r10d,byte ptr [rcx+1]
       lea       r11d,[r10-80]
       movzx     r11d,r11b
       cmp       r11d,3F
       jg        near ptr M03_L36
       test      r9d,r9d
       je        near ptr M03_L20
       shl       eax,6
       add       eax,r10d
       mov       [r8],ax
       add       rcx,2
       add       r8,2
       add       edx,0FFFFFFFE
       jmp       short M03_L59
M03_L61:
       cmp       al,2D
       ja        near ptr M03_L63
       cmp       edx,3
       jl        short M03_L62
       movzx     r10d,byte ptr [rcx+1]
       movzx     r11d,byte ptr [rcx+2]
       lea       ebx,[r10-80]
       movzx     ebx,bl
       cmp       ebx,3F
       jg        near ptr M03_L36
       lea       ebx,[r11-80]
       movzx     ebx,bl
       cmp       ebx,3F
       jg        near ptr M03_L36
       shl       eax,0C
       shl       r10d,6
       add       eax,r10d
       cmp       eax,20800
       jb        near ptr M03_L36
       add       eax,0FFFD2800
       cmp       eax,800
       jb        near ptr M03_L36
       test      r9d,r9d
       je        near ptr M03_L20
       add       r11d,eax
       add       r11d,0D780
       mov       [r8],r11w
       add       rcx,3
       add       r8,2
       add       edx,0FFFFFFFD
       jmp       near ptr M03_L59
M03_L62:
       cmp       edx,2
       jl        near ptr M03_L64
       movzx     edx,byte ptr [rcx+1]
       lea       r10d,[rdx-80]
       movzx     r10d,r10b
       cmp       r10d,3F
       jg        near ptr M03_L36
       shl       eax,6
       add       eax,edx
       cmp       eax,820
       jb        near ptr M03_L36
       add       eax,0FFFFF4A0
       cmp       eax,1F
       ja        short M03_L64
       jmp       near ptr M03_L36
M03_L63:
       cmp       al,32
       ja        near ptr M03_L36
       cmp       edx,2
       jl        short M03_L64
       movzx     r10d,byte ptr [rcx+1]
       lea       r9d,[r10-80]
       movzx     r9d,r9b
       cmp       r9d,3F
       jg        near ptr M03_L36
       shl       eax,6
       lea       eax,[rax+r10-0C10]
       cmp       eax,0FF
       ja        near ptr M03_L36
       cmp       edx,3
       jl        short M03_L64
       movzx     eax,byte ptr [rcx+2]
       add       eax,0FFFFFF80
       movzx     eax,al
       cmp       eax,3F
       jg        near ptr M03_L36
       cmp       edx,4
       jl        short M03_L64
       movzx     eax,byte ptr [rcx+3]
       add       eax,0FFFFFF80
       movzx     eax,al
       cmp       eax,3F
       jle       near ptr M03_L20
       jmp       near ptr M03_L36
M03_L64:
       mov       eax,2
       jmp       near ptr M03_L30
; Total bytes of code 2601
```
```assembly
; System.Globalization.OrdinalCasing.IndexOf(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0B8
       vzeroupper
       lea       rbp,[rsp+0F0]
       xor       eax,eax
       mov       [rbp-78],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-70],ymm4
       vmovdqa   xmmword ptr [rbp-50],xmm4
       mov       [rbp-40],rax
       mov       rbx,rcx
       mov       rsi,rdx
       lea       rcx,[rbp-0B0]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rdi,rax
       mov       rcx,rsp
       mov       [rbp-98],rcx
       mov       rcx,rbp
       mov       [rbp-88],rcx
       mov       r14,[rsi]
       mov       ecx,[rsi+8]
       mov       rsi,[rbx]
       mov       [rbp-40],rsi
       mov       [rbp-48],r14
       mov       edx,[rbx+8]
       sub       edx,ecx
       movsxd    rdx,edx
       lea       rbx,[rsi+rdx*2]
       lea       r15,[r14+rcx*2-2]
       mov       r13,rsi
       cmp       r13,rbx
       jbe       near ptr M04_L10
       jmp       near ptr M04_L23
M04_L00:
       test      r11,r11
       jne       near ptr M04_L03
       mov       rcx,offset MT_System.UInt16[]
       mov       edx,100
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r11,rax
       mov       [rbp-0B8],r11
       mov       [rbp-68],r11
       lea       rdx,[r11+10]
       mov       ecx,[rbp-5C]
       mov       rax,7FFF58BE50C0
       mov       [rbp-0A0],rax
       lea       rax,[M04_L01]
       mov       [rbp-90],rax
       lea       rax,[rbp-0B0]
       mov       [rdi+8],rax
       mov       byte ptr [rdi+4],0
       mov       rax,7FFFB88B1AE0
       call      rax
M04_L01:
       mov       byte ptr [rdi+4],1
       cmp       dword ptr [7FFFB8983A90],0
       je        short M04_L02
       call      qword ptr [7FFFB8972648]; CORINFO_HELP_STOP_FOR_GC
M04_L02:
       mov       rcx,[rbp-0A8]
       mov       [rdi+8],rcx
       xor       ecx,ecx
       mov       [rbp-68],rcx
       mov       rcx,[rbp-0C8]
       mov       edx,[rbp-5C]
       mov       r8,offset MT_System.UInt16[]
       call      qword ptr [7FFF58A557D0]; System.Runtime.CompilerServices.CastHelpers.LdelemaRef(System.Object[], IntPtr, Void*)
       mov       rcx,rax
       mov       rdx,[rbp-0B8]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       r11,[rbp-0B8]
M04_L03:
       mov       r8d,[rbp-58]
       movzx     ecx,r8b
       cmp       ecx,[r11+8]
       jae       near ptr M04_L24
       movzx     r8d,r8b
       mov       ecx,r8d
       movzx     r8d,word ptr [r11+rcx*2+10]
M04_L04:
       mov       rax,[rbp-50]
       movzx     r10d,word ptr [rax]
       mov       [rbp-6C],r10d
       mov       r9d,r10d
       sar       r9d,8
       mov       [rbp-70],r9d
       test      r9d,r9d
       je        near ptr M04_L15
       mov       rcx,1FF44001350
       mov       rcx,[rcx]
       mov       r11,rcx
       mov       ecx,r9d
       mov       [rbp-0C8],r11
       mov       rdx,[r11+rcx*8+10]
       mov       rcx,1FF241A8E40
       cmp       rdx,rcx
       je        near ptr M04_L14
       test      rdx,rdx
       jne       near ptr M04_L07
       mov       [rbp-54],r8d
       mov       rcx,offset MT_System.UInt16[]
       mov       edx,100
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rdx,rax
       mov       [rbp-0C0],rdx
       mov       [rbp-78],rdx
       lea       rcx,[rdx+10]
       mov       rax,rcx
       mov       ecx,[rbp-70]
       mov       rdx,rax
       mov       rax,7FFF58BE50C0
       mov       [rbp-0A0],rax
       lea       rax,[M04_L05]
       mov       [rbp-90],rax
       lea       rax,[rbp-0B0]
       mov       [rdi+8],rax
       mov       byte ptr [rdi+4],0
       mov       rax,7FFFB88B1AE0
       call      rax
M04_L05:
       mov       byte ptr [rdi+4],1
       cmp       dword ptr [7FFFB8983A90],0
       je        short M04_L06
       call      qword ptr [7FFFB8972648]; CORINFO_HELP_STOP_FOR_GC
M04_L06:
       mov       rcx,[rbp-0A8]
       mov       [rdi+8],rcx
       xor       ecx,ecx
       mov       [rbp-78],rcx
       mov       rcx,[rbp-0C8]
       mov       edx,[rbp-70]
       mov       r8,offset MT_System.UInt16[]
       call      qword ptr [7FFF58A557D0]; System.Runtime.CompilerServices.CastHelpers.LdelemaRef(System.Object[], IntPtr, Void*)
       mov       rcx,rax
       mov       rdx,[rbp-0C0]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       rdx,[rbp-0C0]
       mov       r8d,[rbp-54]
M04_L07:
       mov       r10d,[rbp-6C]
       movzx     ecx,r10b
       cmp       ecx,[rdx+8]
       jae       near ptr M04_L24
       movzx     r10d,r10b
       mov       ecx,r10d
       movzx     r10d,word ptr [rdx+rcx*2+10]
M04_L08:
       cmp       r8d,r10d
       je        near ptr M04_L16
M04_L09:
       add       r13,2
       cmp       r13,rbx
       ja        near ptr M04_L23
M04_L10:
       mov       r12,r14
       mov       rax,r13
       cmp       r12,r15
       ja        near ptr M04_L18
M04_L11:
       movzx     r8d,word ptr [r12]
       lea       ecx,[r8-0D800]
       cmp       ecx,3FF
       jbe       near ptr M04_L20
M04_L12:
       mov       [rbp-50],rax
       movzx     ecx,word ptr [rax]
       cmp       r8d,ecx
       je        near ptr M04_L16
       mov       [rbp-58],r8d
       mov       r10d,r8d
       sar       r10d,8
       mov       [rbp-5C],r10d
       test      r10d,r10d
       je        short M04_L13
       mov       rcx,1FF44001350
       mov       r9,[rcx]
       mov       ecx,r10d
       mov       [rbp-0C8],r9
       mov       r11,[r9+rcx*8+10]
       mov       rcx,1FF241A8E40
       cmp       r11,rcx
       jne       near ptr M04_L00
       mov       r8d,[rbp-58]
       mov       r10d,r8d
       mov       r8d,r10d
       jmp       near ptr M04_L04
M04_L13:
       mov       r10,1FF44001348
       mov       r10,[r10]
       mov       r8d,[rbp-58]
       cmp       r8d,100
       jae       near ptr M04_L24
       mov       ecx,r8d
       movzx     r10d,word ptr [r10+rcx*2+10]
       mov       [rbp-54],r10d
       mov       r8d,[rbp-54]
       jmp       near ptr M04_L04
M04_L14:
       mov       r10d,[rbp-6C]
       jmp       near ptr M04_L08
M04_L15:
       mov       rcx,1FF44001348
       mov       rcx,[rcx]
       mov       r10d,[rbp-6C]
       cmp       r10d,100
       jae       near ptr M04_L24
       mov       edx,r10d
       movzx     r10d,word ptr [rcx+rdx*2+10]
       jmp       near ptr M04_L08
M04_L16:
       add       r12,2
       mov       rax,[rbp-50]
       add       rax,2
M04_L17:
       cmp       r12,r15
       jbe       near ptr M04_L11
M04_L18:
       mov       rax,r13
       sub       rax,rsi
       mov       rcx,rax
       shr       rcx,3F
       add       rax,rcx
       sar       rax,1
M04_L19:
       add       rsp,0B8
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M04_L20:
       cmp       r12,r15
       je        near ptr M04_L12
       movzx     ecx,word ptr [rax]
       add       ecx,0FFFF2800
       cmp       ecx,3FF
       ja        near ptr M04_L21
       movzx     ecx,word ptr [rax+2]
       add       ecx,0FFFF2400
       cmp       ecx,3FF
       ja        near ptr M04_L21
       movzx     ecx,word ptr [r12+2]
       add       ecx,0FFFF2400
       cmp       ecx,3FF
       ja        near ptr M04_L21
       movzx     ecx,word ptr [rax]
       movzx     edx,word ptr [rax+2]
       movzx     r10d,word ptr [r12+2]
       shl       ecx,0A
       lea       ecx,[rcx+rdx-35FDC00]
       cmp       ecx,10FFFF
       ja        near ptr M04_L22
       mov       edx,ecx
       shr       edx,9
       mov       r9,7FFFB58C7308
       movzx     edx,byte ptr [r9+rdx]
       shl       edx,6
       mov       r9d,ecx
       shr       r9d,3
       and       r9d,3E
       add       edx,r9d
       mov       r9,7FFFB58C4E10
       movzx     edx,word ptr [r9+rdx]
       shl       edx,4
       mov       r9d,ecx
       and       r9d,0F
       add       edx,r9d
       mov       r9,7FFFB58CD0E8
       movzx     edx,byte ptr [r9+rdx]
       mov       r9,7FFFB58C6958
       movzx     edx,word ptr [r9+rdx*2]
       add       edx,ecx
       movzx     edx,dx
       and       ecx,0FFFF0000
       or        ecx,edx
       lea       edx,[rcx+35F0000]
       shr       edx,0A
       movzx     edx,dx
       and       ecx,3FF
       add       ecx,0DC00
       movzx     ecx,cx
       shl       r8d,0A
       lea       r8d,[r8+r10-35FDC00]
       cmp       r8d,10FFFF
       ja        near ptr M04_L22
       mov       r10d,r8d
       shr       r10d,9
       mov       r9,7FFFB58C7308
       movzx     r10d,byte ptr [r9+r10]
       shl       r10d,6
       mov       r9d,r8d
       shr       r9d,3
       and       r9d,3E
       add       r10d,r9d
       mov       r9,7FFFB58C4E10
       movzx     r10d,word ptr [r9+r10]
       shl       r10d,4
       mov       r9d,r8d
       and       r9d,0F
       add       r10d,r9d
       mov       r9,7FFFB58CD0E8
       movzx     r10d,byte ptr [r9+r10]
       mov       r9,7FFFB58C6958
       movzx     r10d,word ptr [r9+r10*2]
       add       r10d,r8d
       movzx     r10d,r10w
       and       r8d,0FFFF0000
       or        r8d,r10d
       lea       r10d,[r8+35F0000]
       shr       r10d,0A
       movzx     r10d,r10w
       and       r8d,3FF
       add       r8d,0DC00
       movzx     r8d,r8w
       cmp       edx,r10d
       jne       near ptr M04_L09
       cmp       ecx,r8d
       sete      cl
       movzx     ecx,cl
       test      ecx,ecx
       je        near ptr M04_L09
       add       rax,4
       add       r12,4
       jmp       near ptr M04_L17
M04_L21:
       movzx     ecx,word ptr [rax]
       cmp       r8d,ecx
       jne       near ptr M04_L09
       add       rax,2
       add       r12,2
       jmp       near ptr M04_L17
M04_L22:
       mov       ecx,51
       call      qword ptr [7FFF58A5F348]
       int       3
M04_L23:
       mov       eax,0FFFFFFFF
       jmp       near ptr M04_L19
M04_L24:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1523
```
```assembly
; System.Globalization.CultureInfo.get_CurrentCulture()
       sub       rsp,28
       call      qword ptr [7FFFB653AEB0]
       mov       rax,[rax+10]
       test      rax,rax
       je        short M05_L01
M05_L00:
       add       rsp,28
       ret
M05_L01:
       call      qword ptr [7FFFB65397E8]
       mov       rcx,[rax+20]
       test      rcx,rcx
       jne       short M05_L02
       mov       rcx,[rax]
       test      rcx,rcx
       mov       rax,rcx
       jne       short M05_L00
       lea       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       add       rsp,28
       jmp       qword ptr [rax]
M05_L02:
       mov       rax,rcx
       jmp       short M05_L00
; Total bytes of code 69
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M06_L00
       ret
M06_L00:
       jmp       qword ptr [7FFF58A55C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```
```assembly
; System.PackedSpanHelpers.IndexOf[[System.SpanHelpers+DontNegate`1[[System.Int16, System.Private.CoreLib]], System.Private.CoreLib],[System.PackedSpanHelpers+NopTransform, System.Private.CoreLib]](Int16 ByRef, Int16, Int32)
       cmp       r8d,8
       jl        near ptr M07_L09
       mov       rax,rcx
       movzx     edx,dl
       movd      xmm0,edx
       xorps     xmm1,xmm1
       pshufb    xmm0,xmm1
       cmp       r8d,10
       jle       short M07_L02
       lea       edx,[r8-10]
       movsxd    rdx,edx
       lea       rdx,[rax+rdx*2]
       movups    xmm1,[rcx]
       movups    xmm2,[rcx+10]
       packuswb  xmm1,xmm2
       pcmpeqb   xmm1,xmm0
       ptest     xmm1,xmm1
       jne       short M07_L01
M07_L00:
       add       rax,20
       cmp       rax,rdx
       jae       short M07_L02
       movups    xmm1,[rax]
       movups    xmm2,[rax+10]
       packuswb  xmm1,xmm2
       pcmpeqb   xmm1,xmm0
       ptest     xmm1,xmm1
       je        short M07_L00
M07_L01:
       pmovmskb  r8d,xmm1
       bsf       edx,r8d
       mov       r10d,20
       test      r8d,r8d
       cmove     edx,r10d
       sub       rax,rcx
       shr       rax,1
       add       eax,edx
       jmp       short M07_L04
M07_L02:
       add       r8d,0FFFFFFF8
       movsxd    rdx,r8d
       lea       rdx,[rcx+rdx*2]
       cmp       rax,rdx
       cmova     rax,rdx
       movups    xmm1,[rax]
       movups    xmm2,[rdx]
       packuswb  xmm1,xmm2
       pcmpeqb   xmm0,xmm1
       ptest     xmm0,xmm0
       jne       short M07_L05
M07_L03:
       mov       eax,0FFFFFFFF
M07_L04:
       ret
M07_L05:
       pmovmskb  r8d,xmm0
       test      r8d,r8d
       je        short M07_L06
       bsf       r8d,r8d
       cmp       r8d,8
       jl        short M07_L08
       jmp       short M07_L07
M07_L06:
       mov       r8d,20
M07_L07:
       mov       rax,rdx
       add       r8d,0FFFFFFF8
M07_L08:
       sub       rax,rcx
       shr       rax,1
       add       eax,r8d
       jmp       short M07_L04
M07_L09:
       xor       r10d,r10d
       cmp       r8d,4
       jl        short M07_L10
       add       r8d,0FFFFFFFC
       movsx     r10,word ptr [rcx]
       movsx     r9,dx
       cmp       r10d,r9d
       je        short M07_L13
       movsx     rax,word ptr [rcx+2]
       cmp       eax,r9d
       je        short M07_L14
       movsx     rax,word ptr [rcx+4]
       cmp       eax,r9d
       je        short M07_L15
       movsx     rax,word ptr [rcx+6]
       cmp       eax,r9d
       je        short M07_L16
       mov       r10d,4
M07_L10:
       test      r8d,r8d
       jle       short M07_L03
       movsx     r9,dx
M07_L11:
       dec       r8d
       movsx     rax,word ptr [rcx+r10*2]
       cmp       eax,r9d
       je        short M07_L12
       inc       r10
       test      r8d,r8d
       jg        short M07_L11
       jmp       near ptr M07_L03
M07_L12:
       mov       eax,r10d
       jmp       near ptr M07_L04
M07_L13:
       xor       eax,eax
       ret
M07_L14:
       mov       eax,1
       ret
M07_L15:
       mov       eax,2
       ret
M07_L16:
       mov       eax,3
       jmp       near ptr M07_L04
; Total bytes of code 351
```
```assembly
; System.SpanHelpers.NonPackedIndexOfValueType[[System.Int16, System.Private.CoreLib],[System.SpanHelpers+DontNegate`1[[System.Int16, System.Private.CoreLib]], System.Private.CoreLib]](Int16 ByRef, Int16, Int32)
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,120
       vmovaps   [rsp+110],xmm6
       vmovaps   [rsp+100],xmm7
       mov       rsi,rcx
       mov       edi,edx
       mov       ebx,r8d
       cmp       ebx,8
       jge       near ptr M08_L07
       mov       rcx,7FFF58F30E48
       call      CORINFO_HELP_COUNTPROFILE32
       xor       ebp,ebp
       cmp       ebx,8
       jge       near ptr M08_L12
M08_L00:
       cmp       ebx,4
       jl        short M08_L01
       add       ebx,0FFFFFFFC
       movsx     rcx,word ptr [rsi+rbp*2]
       movsx     r14,di
       cmp       ecx,r14d
       je        near ptr M08_L13
       movsx     rcx,word ptr [rsi+rbp*2+2]
       cmp       ecx,r14d
       je        near ptr M08_L24
       movsx     rcx,word ptr [rsi+rbp*2+4]
       cmp       ecx,r14d
       je        near ptr M08_L23
       movsx     rcx,word ptr [rsi+rbp*2+6]
       cmp       ecx,r14d
       je        near ptr M08_L22
       mov       rcx,7FFF58F30E50
       call      CORINFO_HELP_COUNTPROFILE32
       add       rbp,4
M08_L01:
       test      ebx,ebx
       jle       short M08_L03
       movsx     r14,di
M08_L02:
       dec       ebx
       movsx     rcx,word ptr [rsi+rbp*2]
       cmp       ecx,r14d
       je        short M08_L05
       mov       rcx,7FFF58F30E68
       call      CORINFO_HELP_COUNTPROFILE32
       inc       rbp
       test      ebx,ebx
       jg        short M08_L02
M08_L03:
       mov       rcx,7FFF58F30E6C
       call      CORINFO_HELP_COUNTPROFILE32
M08_L04:
       mov       eax,0FFFFFFFF
       vzeroupper
       vmovaps   xmm6,[rsp+110]
       vmovaps   xmm7,[rsp+100]
       add       rsp,120
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M08_L05:
       mov       rcx,7FFF58F30E8C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       eax,ebp
M08_L06:
       vzeroupper
       vmovaps   xmm6,[rsp+110]
       vmovaps   xmm7,[rsp+100]
       add       rsp,120
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M08_L07:
       cmp       ebx,20
       jl        near ptr M08_L09
       movsx     r14,di
       vpbroadcastw zmm6,r14d
       mov       rdi,rsi
       lea       ecx,[rbx-20]
       movsxd    rcx,ecx
       lea       r14,[rdi+rcx*2]
       vmovups   zmm7,[rsi]
       vpcmpeqw  k1,zmm7,zmm6
       kortestd  k1,k1
       jne       near ptr M08_L25
M08_L08:
       add       rdi,40
       cmp       rdi,r14
       ja        near ptr M08_L26
       mov       rcx,7FFF58F30EA4
       vmovups   [rsp+50],zmm6
       call      CORINFO_HELP_COUNTPROFILE32
       vmovups   zmm7,[rdi]
       vmovups   zmm6,[rsp+50]
       vpcmpeqw  k1,zmm7,zmm6
       kortestd  k1,k1
       je        short M08_L08
       jmp       near ptr M08_L25
M08_L09:
       mov       rcx,7FFF58F30E94
       call      CORINFO_HELP_COUNTPROFILE32
       cmp       ebx,10
       jl        near ptr M08_L31
       jmp       near ptr M08_L29
M08_L10:
       add       rdi,20
       cmp       rdi,r14
       jbe       near ptr M08_L30
       jmp       near ptr M08_L34
M08_L11:
       mov       rcx,7FFF58F30ED0
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M08_L04
M08_L12:
       add       ebx,0FFFFFFF8
       movsx     rcx,word ptr [rsi+rbp*2]
       movsx     r14,di
       cmp       ecx,r14d
       je        near ptr M08_L17
       movsx     rcx,word ptr [rsi+rbp*2+2]
       cmp       ecx,r14d
       je        near ptr M08_L16
       movsx     rcx,word ptr [rsi+rbp*2+4]
       cmp       ecx,r14d
       je        near ptr M08_L15
       movsx     rcx,word ptr [rsi+rbp*2+6]
       cmp       ecx,r14d
       je        short M08_L14
       movsx     rcx,word ptr [rsi+rbp*2+8]
       cmp       ecx,r14d
       je        near ptr M08_L21
       movsx     rcx,word ptr [rsi+rbp*2+0A]
       cmp       ecx,r14d
       je        near ptr M08_L20
       movsx     rcx,word ptr [rsi+rbp*2+0C]
       cmp       ecx,r14d
       je        near ptr M08_L19
       movsx     rcx,word ptr [rsi+rbp*2+0E]
       cmp       ecx,r14d
       je        near ptr M08_L18
       mov       rcx,7FFF58F30E4C
       call      CORINFO_HELP_COUNTPROFILE32
       add       rbp,8
       cmp       ebx,8
       jge       near ptr M08_L12
       jmp       near ptr M08_L00
M08_L13:
       mov       rcx,7FFF58F30E54
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M08_L05
M08_L14:
       mov       rcx,7FFF58F30E58
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M08_L22
M08_L15:
       mov       rcx,7FFF58F30E5C
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M08_L23
M08_L16:
       mov       rcx,7FFF58F30E60
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M08_L24
M08_L17:
       mov       rcx,7FFF58F30E64
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M08_L05
M08_L18:
       mov       rcx,7FFF58F30E70
       call      CORINFO_HELP_COUNTPROFILE32
       lea       eax,[rbp+7]
       jmp       near ptr M08_L06
M08_L19:
       mov       rcx,7FFF58F30E74
       call      CORINFO_HELP_COUNTPROFILE32
       lea       eax,[rbp+6]
       jmp       near ptr M08_L06
M08_L20:
       mov       rcx,7FFF58F30E78
       call      CORINFO_HELP_COUNTPROFILE32
       lea       eax,[rbp+5]
       jmp       near ptr M08_L06
M08_L21:
       mov       rcx,7FFF58F30E7C
       call      CORINFO_HELP_COUNTPROFILE32
       lea       eax,[rbp+4]
       jmp       near ptr M08_L06
M08_L22:
       mov       rcx,7FFF58F30E80
       call      CORINFO_HELP_COUNTPROFILE32
       lea       eax,[rbp+3]
       jmp       near ptr M08_L06
M08_L23:
       mov       rcx,7FFF58F30E84
       call      CORINFO_HELP_COUNTPROFILE32
       lea       eax,[rbp+2]
       jmp       near ptr M08_L06
M08_L24:
       mov       rcx,7FFF58F30E88
       call      CORINFO_HELP_COUNTPROFILE32
       lea       eax,[rbp+1]
       jmp       near ptr M08_L06
M08_L25:
       mov       rcx,7FFF58F30E90
       vmovups   [rsp+90],zmm7
       vmovups   [rsp+50],zmm6
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rdi
       sub       rax,rsi
       shr       rax,1
       vmovups   zmm7,[rsp+90]
       vmovups   zmm6,[rsp+50]
       vpcmpeqw  k1,zmm7,zmm6
       kmovd     ecx,k1
       tzcnt     rcx,rcx
       add       eax,ecx
       jmp       near ptr M08_L06
M08_L26:
       mov       ecx,ebx
       test      cl,1F
       je        short M08_L28
       vmovups   zmm7,[r14]
       vpcmpeqw  k1,zmm7,zmm6
       kmovq     qword ptr [rsp+28],k1
       kortestd  k1,k1
       je        short M08_L27
       mov       rcx,7FFF58F30E98
       call      CORINFO_HELP_COUNTPROFILE32
       sub       r14,rsi
       shr       r14,1
       kmovq     k1,qword ptr [rsp+28]
       kmovd     ecx,k1
       xor       eax,eax
       tzcnt     rax,rcx
       add       eax,r14d
       jmp       near ptr M08_L06
M08_L27:
       mov       rcx,7FFF58F30E9C
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M08_L11
M08_L28:
       mov       rcx,7FFF58F30EA0
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M08_L11
M08_L29:
       movsx     r14,di
       vpbroadcastw ymm6,r14d
       mov       rdi,rsi
       lea       ecx,[rbx-10]
       movsxd    rcx,ecx
       lea       r14,[rdi+rcx*2]
       vpcmpeqw  ymm7,ymm6,[rsi]
       vptest    ymm7,ymm7
       je        near ptr M08_L10
       jmp       short M08_L33
M08_L30:
       mov       rcx,7FFF58F30EBC
       vextractf128 xmm7,ymm6,1
       call      CORINFO_HELP_COUNTPROFILE32
       vinsertf128 ymm6,ymm6,xmm7,1
       vpcmpeqw  ymm0,ymm6,[rdi]
       vptest    ymm0,ymm0
       vmovaps   ymm7,ymm0
       jne       short M08_L33
       jmp       near ptr M08_L10
M08_L31:
       mov       rcx,7FFF58F30EA8
       call      CORINFO_HELP_COUNTPROFILE32
       movsx     r14,di
       vpbroadcastw xmm6,r14d
       mov       rdi,rsi
       lea       ecx,[rbx-8]
       movsxd    rcx,ecx
       lea       rbp,[rdi+rcx*2]
       vpcmpeqw  xmm7,xmm6,[rsi]
       vptest    xmm7,xmm7
       jne       near ptr M08_L38
M08_L32:
       add       rdi,10
       cmp       rdi,rbp
       jbe       near ptr M08_L37
       jmp       near ptr M08_L39
M08_L33:
       mov       rcx,7FFF58F30EAC
       vextractf128 xmm6,ymm7,1
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rdi
       sub       rax,rsi
       shr       rax,1
       vinsertf128 ymm7,ymm7,xmm6,1
       vpmovw2m  k1,ymm7
       kmovw     ecx,k1
       tzcnt     ecx,ecx
       add       eax,ecx
       jmp       near ptr M08_L06
M08_L34:
       mov       ecx,ebx
       test      cl,0F
       je        short M08_L36
       vpcmpeqw  ymm0,ymm6,[r14]
       vmovups   [rsp+30],ymm0
       vptest    ymm0,ymm0
       je        short M08_L35
       mov       rcx,7FFF58F30EB0
       call      CORINFO_HELP_COUNTPROFILE32
       sub       r14,rsi
       shr       r14,1
       vmovups   ymm0,[rsp+30]
       vpmovw2m  k1,ymm0
       kmovw     ecx,k1
       xor       eax,eax
       tzcnt     eax,ecx
       add       eax,r14d
       jmp       near ptr M08_L06
M08_L35:
       mov       rcx,7FFF58F30EB4
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M08_L11
M08_L36:
       mov       rcx,7FFF58F30EB8
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M08_L11
M08_L37:
       mov       rcx,7FFF58F30ECC
       call      CORINFO_HELP_COUNTPROFILE32
       vpcmpeqw  xmm7,xmm6,[rdi]
       vptest    xmm7,xmm7
       je        near ptr M08_L32
M08_L38:
       mov       rcx,7FFF58F30EC0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rdi
       sub       rax,rsi
       shr       rax,1
       vpmovw2m  k1,xmm7
       kmovb     ecx,k1
       tzcnt     ecx,ecx
       add       eax,ecx
       jmp       near ptr M08_L06
M08_L39:
       mov       ecx,ebx
       test      cl,7
       je        near ptr M08_L11
       vpcmpeqw  xmm7,xmm6,[rbp]
       vptest    xmm7,xmm7
       je        short M08_L40
       mov       rcx,7FFF58F30EC4
       call      CORINFO_HELP_COUNTPROFILE32
       sub       rbp,rsi
       shr       rbp,1
       vpmovw2m  k1,xmm7
       kmovb     ecx,k1
       xor       eax,eax
       tzcnt     eax,ecx
       add       eax,ebp
       jmp       near ptr M08_L06
M08_L40:
       mov       rcx,7FFF58F30EC8
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M08_L11
; Total bytes of code 1622
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.LdelemaRef(System.Object[], IntPtr, Void*)
       sub       rsp,28
       mov       eax,[rcx+8]
       cmp       rax,rdx
       jbe       short M09_L00
       lea       rax,[rcx+rdx*8+10]
       mov       rcx,[rcx]
       cmp       [rcx+30],r8
       jne       short M09_L01
       add       rsp,28
       ret
M09_L00:
       call      qword ptr [7FFFB6554D08]
       int       3
M09_L01:
       call      qword ptr [7FFFB6554D10]
       int       3
; Total bytes of code 45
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
       je        short M10_L00
       mov       rcx,rsi
       cmp       [r8],rcx
       je        short M10_L00
       mov       rdx,rax
       call      qword ptr [7FFFB6539090]; Precode of System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       mov       r8,rax
M10_L00:
       mov       rax,r8
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 88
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

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.StringViewExtensionsBenchmarks.Utf8_SplitRanges_TrimAndRemoveEmpty()
;         Span<Range> ranges = stackalloc Range[16];
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         return ReadOnlyUtf8StringView.FromUtf8Span(_utf8CsvInput)
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             .Split(ranges, (byte)',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
;                                                                                                               
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0B8
       lea       rbp,[rsp+20]
       xor       eax,eax
       mov       [rbp+8],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu32 [rbp+10],zmm4
       vmovdqu32 [rbp+50],zmm4
       mov       [rbp+90],rax
       mov       rax,3F2672B14F67
       mov       [rbp],rax
       test      [rsp],esp
       sub       rsp,80
       lea       r8,[rsp+20]
       vxorps    ymm0,ymm0,ymm0
       vmovdqu32 [r8],zmm0
       vmovdqu32 [r8+40],zmm0
       mov       rbx,r8
       mov       rcx,[rcx+88]
       test      rcx,rcx
       je        near ptr M00_L22
       lea       rsi,[rcx+10]
       mov       edi,[rcx+8]
M00_L00:
       xor       r14d,r14d
       xor       r15d,r15d
       jmp       near ptr M00_L06
M00_L01:
       lea       rcx,[rbp+58]
       lea       rdx,[rbp+40]
       mov       r8d,r13d
       call      qword ptr [7FFF58E34288]; System.ReadOnlySpan`1[[System.Byte, System.Private.CoreLib]].Slice(Int32)
       lea       rcx,[rbp+40]
       lea       rdx,[rbp+50]
       call      qword ptr [7FFF58E34408]; SharpFFI.Primitives.Utf8.Utf8StringViewExtensions.FindLastNonWhiteSpace(System.ReadOnlySpan`1<Byte>, Int32 ByRef)
       add       r13d,r15d
       mov       ecx,r13d
       call      qword ptr [7FFF58E37C60]; System.Index.FromStart(Int32)
       mov       [rbp+1C],eax
       mov       ecx,r13d
       add       ecx,[rbp+50]
       xor       edx,edx
       mov       [rbp+38],rdx
       call      qword ptr [7FFF58E37C60]; System.Index.FromStart(Int32)
       mov       r8d,eax
       lea       rcx,[rbp+38]
       mov       edx,[rbp+1C]
       call      qword ptr [7FFF58E34258]; System.Range..ctor(System.Index, System.Index)
       mov       r13d,[rbp+38]
       mov       eax,[rbp+3C]
M00_L02:
       test      eax,eax
       jl        near ptr M00_L23
       mov       ecx,eax
M00_L03:
       test      r13d,r13d
       jl        near ptr M00_L24
       mov       edx,r13d
M00_L04:
       cmp       ecx,edx
       je        short M00_L05
       cmp       r14d,0F
       je        near ptr M00_L46
       lea       ecx,[r14+1]
       mov       r15d,ecx
       cmp       r14d,10
       jae       near ptr M00_L47
       mov       ecx,r14d
       lea       rcx,[rbx+rcx*8]
       mov       [rcx],r13d
       mov       [rcx+4],eax
       mov       r14d,r15d
M00_L05:
       lea       r15d,[r12+1]
M00_L06:
       cmp       r15d,edi
       ja        near ptr M00_L45
       mov       r13d,r15d
       add       r13,rsi
       mov       rcx,r13
       mov       r8d,edi
       sub       r8d,r15d
       mov       edx,2C
       call      qword ptr [7FFF58E343C0]; System.SpanHelpers.NonPackedIndexOfValueType[[System.Byte, System.Private.CoreLib],[System.SpanHelpers+DontNegate`1[[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](Byte ByRef, Byte, Int32)
       test      eax,eax
       jl        near ptr M00_L07
       lea       r12d,[r15+rax]
       vxorps    xmm0,xmm0,xmm0
       vmovdqu   xmmword ptr [rbp+58],xmm0
       xor       edx,edx
       mov       [rbp+50],edx
       mov       r8d,r12d
       sub       r8d,r15d
       mov       edx,r15d
       mov       ecx,r8d
       add       rdx,rcx
       mov       ecx,edi
       cmp       rdx,rcx
       ja        near ptr M00_L45
       vxorps    xmm0,xmm0,xmm0
       vmovdqu   xmmword ptr [rbp+20],xmm0
       mov       rdx,r13
       lea       rcx,[rbp+20]
       call      qword ptr [7FFF58E37C48]; System.ReadOnlySpan`1[[System.Byte, System.Private.CoreLib]]..ctor(Byte ByRef, Int32)
       vmovdqu   xmm0,xmmword ptr [rbp+20]
       vmovdqu   xmmword ptr [rbp+58],xmm0
       vmovdqu   xmm0,xmmword ptr [rbp+58]
       vmovdqu   xmmword ptr [rbp+8],xmm0
       lea       rcx,[rbp+8]
       call      qword ptr [7FFF58E343F0]; SharpFFI.Primitives.Utf8.Utf8StringViewExtensions.IndexOfAnyExceptWhiteSpaceCore(System.ReadOnlySpan`1<Byte>)
       mov       r13d,eax
       test      r13d,r13d
       jge       near ptr M00_L01
       mov       ecx,r12d
       call      qword ptr [7FFF58E37C60]; System.Index.FromStart(Int32)
       mov       r13d,eax
       xor       ecx,ecx
       mov       [rbp+30],rcx
       mov       ecx,r12d
       call      qword ptr [7FFF58E37C60]; System.Index.FromStart(Int32)
       mov       r8d,eax
       lea       rcx,[rbp+30]
       mov       edx,r13d
       call      qword ptr [7FFF58E34258]; System.Range..ctor(System.Index, System.Index)
       mov       r13d,[rbp+30]
       mov       eax,[rbp+34]
       jmp       near ptr M00_L02
M00_L07:
       mov       esi,edi
       sub       esi,r15d
       mov       ecx,r15d
       mov       edx,esi
       add       rcx,rdx
       mov       edx,edi
       cmp       rcx,rdx
       ja        near ptr M00_L45
       xor       ecx,ecx
       mov       [rbp+80],ecx
       mov       [rbp+78],ecx
       mov       rcx,2015DC01338
       mov       r12,[rcx]
       mov       rcx,r12
       add       rcx,8
       mov       rdx,r13
       cmp       esi,8
       jge       near ptr M00_L18
       mov       r8d,esi
       add       r8,r13
       cmp       r13,r8
       je        short M00_L09
M00_L08:
       movzx     eax,byte ptr [rdx]
       cmp       [rcx],cl
       mov       r10d,eax
       sar       r10d,5
       mov       r10d,[rcx+r10*4+20]
       bt        r10d,eax
       jae       short M00_L10
       inc       rdx
       cmp       rdx,r8
       jne       short M00_L08
M00_L09:
       mov       ecx,0FFFFFFFF
       mov       r8d,ecx
       jmp       short M00_L11
M00_L10:
       mov       r8,rdx
       sub       r8,r13
M00_L11:
       mov       ecx,r8d
       test      ecx,ecx
       jl        near ptr M00_L20
       cmp       ecx,esi
       jae       near ptr M00_L47
       mov       edx,ecx
       cmp       byte ptr [rdx+r13],80
       jae       near ptr M00_L34
M00_L12:
       mov       eax,ecx
M00_L13:
       mov       [rbp+8C],eax
       test      eax,eax
       jl        near ptr M00_L21
       cmp       eax,esi
       ja        near ptr M00_L45
       mov       edi,eax
       add       rdi,r13
       sub       esi,eax
       xor       r8d,r8d
       mov       [rbp+70],r8d
       mov       [rbp+68],r8d
       mov       r8,r12
       add       r8,8
       mov       rcx,rdi
       mov       edx,esi
       call      qword ptr [7FFF58E350B0]; System.Buffers.IndexOfAnyAsciiSearcher.LastIndexOfAny[[System.Buffers.IndexOfAnyAsciiSearcher+Negate, System.Private.CoreLib],[System.Buffers.SearchValues+TrueConst, System.Private.CoreLib]](Byte ByRef, Int32, AsciiState ByRef)
       test      eax,eax
       jl        near ptr M00_L43
       cmp       eax,esi
       jae       near ptr M00_L47
       mov       ecx,eax
       cmp       byte ptr [rdi+rcx],80
       jae       near ptr M00_L35
       inc       eax
M00_L14:
       add       r15d,[rbp+8C]
       js        near ptr M00_L44
       add       eax,r15d
       js        near ptr M00_L44
M00_L15:
       mov       ecx,eax
       not       ecx
       test      eax,eax
       cmovge    ecx,eax
       mov       edx,r15d
       not       edx
       test      r15d,r15d
       cmovge    edx,r15d
       cmp       ecx,edx
       jle       short M00_L16
       mov       ecx,r14d
       lea       r14d,[rcx+1]
       cmp       ecx,10
       jae       near ptr M00_L47
       lea       rcx,[rbx+rcx*8]
       mov       [rcx],r15d
       mov       [rcx+4],eax
M00_L16:
       mov       eax,r14d
       mov       r8,3F2672B14F67
       cmp       [rbp],r8
       je        short M00_L17
       call      CORINFO_HELP_FAIL_FAST
M00_L17:
       nop
       vzeroupper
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
M00_L18:
       cmp       esi,10
       jg        near ptr M00_L25
       vmovups   xmm0,[rcx]
       lea       r8d,[rsi-8]
       movsxd    r8,r8d
       add       r8,r13
       cmp       r13,r8
       mov       rcx,r13
       cmova     rcx,r8
       vmovq     xmm1,qword ptr [rcx]
       vpinsrq   xmm1,xmm1,qword ptr [r8],1
       vpshufb   xmm0,xmm0,xmm1
       vpcmpnequb k1,xmm0,xmm1
       vpmovm2b  xmm0,k1
       vptest    xmm0,xmm0
       je        near ptr M00_L09
       vpmovmskb edx,xmm0
       tzcnt     edx,edx
       cmp       edx,8
       jge       near ptr M00_L30
M00_L19:
       sub       rcx,r13
       lea       r8d,[rcx+rdx]
       mov       ecx,r8d
       mov       r8d,ecx
       jmp       near ptr M00_L11
M00_L20:
       mov       eax,0FFFFFFFF
       jmp       near ptr M00_L13
M00_L21:
       mov       r15d,edi
       mov       eax,r15d
       jmp       near ptr M00_L15
M00_L22:
       xor       esi,esi
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L23:
       mov       ecx,eax
       not       ecx
       jmp       near ptr M00_L03
M00_L24:
       mov       edx,r13d
       not       edx
       jmp       near ptr M00_L04
M00_L25:
       vmovups   ymm0,[rcx]
       cmp       esi,20
       jle       short M00_L28
       lea       ecx,[rsi-20]
       movsxd    rcx,ecx
       add       rcx,r13
M00_L26:
       vmovups   ymm1,[rdx]
       vpshufb   ymm2,ymm0,ymm1
       vpcmpnequb k1,ymm2,ymm1
       vpmovm2b  ymm1,k1
       vptest    ymm1,ymm1
       jne       short M00_L27
       add       rdx,20
       cmp       rdx,rcx
       jb        short M00_L26
       jmp       short M00_L28
M00_L27:
       mov       rcx,rdx
       sub       rcx,r13
       vpmovmskb edx,ymm1
       tzcnt     edx,edx
       add       ecx,edx
       mov       r8d,ecx
       jmp       near ptr M00_L11
M00_L28:
       lea       ecx,[rsi-10]
       movsxd    rcx,ecx
       add       rcx,r13
       cmp       rdx,rcx
       cmova     rdx,rcx
       vmovdqu   xmm1,xmmword ptr [rdx]
       vinserti128 ymm1,ymm1,xmmword ptr [rcx],1
       vpshufb   ymm0,ymm0,ymm1
       vpcmpnequb k1,ymm0,ymm1
       vpmovm2b  ymm0,k1
       vptest    ymm0,ymm0
       je        near ptr M00_L09
       vpmovmskb r8d,ymm0
       tzcnt     r8d,r8d
       cmp       r8d,10
       jl        short M00_L29
       mov       rdx,rcx
       add       r8d,0FFFFFFF0
M00_L29:
       sub       rdx,r13
       lea       ecx,[rdx+r8]
       mov       r8d,ecx
       jmp       near ptr M00_L11
M00_L30:
       mov       rcx,r8
       add       edx,0FFFFFFF8
       jmp       near ptr M00_L19
M00_L31:
       cmp       ecx,esi
       jae       near ptr M00_L47
       mov       edx,ecx
       movzx     edx,byte ptr [rdx+r13]
       cmp       edx,80
       jge       short M00_L33
       cmp       edx,20
       je        short M00_L32
       add       edx,0FFFFFFF7
       cmp       edx,4
       ja        near ptr M00_L12
M00_L32:
       inc       ecx
       jmp       short M00_L34
M00_L33:
       cmp       ecx,esi
       ja        near ptr M00_L45
       mov       edx,ecx
       add       rdx,r13
       mov       [rbp+88],ecx
       mov       r8d,esi
       sub       r8d,ecx
       mov       [rbp+8],rdx
       mov       [rbp+10],r8d
       lea       rcx,[rbp+8]
       lea       rdx,[rbp+80]
       lea       r8,[rbp+78]
       call      qword ptr [7FFF58E343A8]
       test      eax,eax
       jne       short M00_L37
       mov       ecx,[rbp+80]
       call      qword ptr [7FFF58E34438]
       test      eax,eax
       je        short M00_L36
       mov       r8d,[rbp+88]
       add       r8d,[rbp+78]
       mov       ecx,r8d
M00_L34:
       cmp       ecx,esi
       jl        near ptr M00_L31
       jmp       near ptr M00_L20
M00_L35:
       lea       r13d,[rax+1]
       test      r13d,r13d
       jg        short M00_L38
       jmp       near ptr M00_L43
M00_L36:
       mov       ecx,[rbp+88]
       jmp       near ptr M00_L12
M00_L37:
       mov       ecx,[rbp+88]
       jmp       near ptr M00_L12
M00_L38:
       lea       ecx,[r13-1]
       cmp       ecx,esi
       jae       near ptr M00_L47
       lea       ecx,[r13-1]
       movzx     ecx,byte ptr [rdi+rcx]
       cmp       ecx,80
       jge       short M00_L40
       cmp       ecx,20
       je        short M00_L39
       add       ecx,0FFFFFFF7
       cmp       ecx,4
       ja        short M00_L42
M00_L39:
       dec       r13d
       jmp       short M00_L41
M00_L40:
       cmp       r13d,esi
       ja        short M00_L45
       mov       [rbp+8],rdi
       mov       [rbp+10],r13d
       lea       rcx,[rbp+8]
       lea       rdx,[rbp+70]
       lea       r8,[rbp+68]
       call      qword ptr [7FFF58E35080]
       test      eax,eax
       jne       short M00_L42
       mov       ecx,[rbp+70]
       call      qword ptr [7FFF58E34438]
       test      eax,eax
       je        short M00_L42
       sub       r13d,[rbp+68]
M00_L41:
       test      r13d,r13d
       jg        short M00_L38
       jmp       short M00_L43
M00_L42:
       mov       eax,r13d
       jmp       near ptr M00_L14
M00_L43:
       xor       eax,eax
       jmp       near ptr M00_L14
M00_L44:
       call      qword ptr [7FFF58E36FB8]
       int       3
M00_L45:
       call      qword ptr [7FFF58C17D50]
       int       3
M00_L46:
       mov       r14d,10
       add       rbx,78
       mov       [rbp+8],rsi
       mov       [rbp+10],edi
       lea       rcx,[rbp+8]
       mov       edx,r15d
       mov       r8d,edi
       call      qword ptr [7FFF58E34270]; SharpFFI.Primitives.Utf8.Utf8StringViewExtensions.TrimRange(System.ReadOnlySpan`1<Byte>, Int32, Int32)
       mov       [rbp+90],rax
       mov       rcx,[rbp+90]
       mov       [rbx],rcx
       jmp       near ptr M00_L16
M00_L47:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1596
```
```assembly
; System.ReadOnlySpan`1[[System.Byte, System.Private.CoreLib]].Slice(Int32)
       sub       rsp,28
       mov       eax,[rcx+8]
       cmp       r8d,eax
       ja        short M01_L00
       mov       r10d,r8d
       add       r10,[rcx]
       sub       eax,r8d
       mov       [rdx],r10
       mov       [rdx+8],eax
       mov       rax,rdx
       add       rsp,28
       ret
M01_L00:
       call      qword ptr [7FFF58C17D50]
       int       3
; Total bytes of code 42
```
```assembly
; SharpFFI.Primitives.Utf8.Utf8StringViewExtensions.FindLastNonWhiteSpace(System.ReadOnlySpan`1<Byte>, Int32 ByRef)
;         var idx = span.LastIndexOfAnyExcept(AsciiWhiteSpace);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         if (idx < 0)
;         ^^^^^^^^^^^^
;             trimEndLength = 0;
;             ^^^^^^^^^^^^^^^^^^
;         if (span[idx] < 0x80)
;         ^^^^^^^^^^^^^^^^^^^^^
;             trimEndLength = idx + 1;
;             ^^^^^^^^^^^^^^^^^^^^^^^^
;             return idx;
;             ^^^^^^^^^^^
;         var end = idx + 1;
;         ^^^^^^^^^^^^^^^^^^
;             var b = span[end - 1];
;             ^^^^^^^^^^^^^^^^^^^^^^
;             if (b < 0x80)
;             ^^^^^^^^^^^^^
;                 if (b != (byte)' ' && (uint)(b - (byte)'\t') > ((byte)'\r' - (byte)'\t'))
;                 ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;                     trimEndLength = end;
;                     ^^^^^^^^^^^^^^^^^^^^
;                     return end - 1;
;                     ^^^^^^^^^^^^^^^
;                 end--;
;                 ^^^^^^
;                 var status = Rune.DecodeLastFromUtf8(span[..end], out var rune, out var consumed);
;                 ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;                 if (status != OperationStatus.Done || !Rune.IsWhiteSpace(rune))
;                 ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;                     trimEndLength = end;
;                     ^^^^^^^^^^^^^^^^^^^^
;                     return end - consumed;
;                     ^^^^^^^^^^^^^^^^^^^^^^
;                 end -= consumed;
;                 ^^^^^^^^^^^^^^^^
;         while (end > 0)
;         ^^^^^^^^^^^^^^^
;         trimEndLength = 0;
;         ^^^^^^^^^^^^^^^^^^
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
       mov       rbx,rdx
       mov       rsi,[rcx]
       mov       edi,[rcx+8]
       mov       rcx,2015DC01338
       mov       rcx,[rcx]
       mov       rdx,rsi
       add       rcx,8
       cmp       edi,8
       jge       short M02_L04
       lea       edx,[rdi-1]
       test      edx,edx
       jl        near ptr M02_L12
M02_L00:
       movsxd    r8,edx
       movzx     r8d,byte ptr [rsi+r8]
       cmp       [rcx],cl
       mov       eax,r8d
       sar       eax,5
       mov       eax,[rcx+rax*4+20]
       bt        eax,r8d
       jae       short M02_L01
       dec       edx
       jns       short M02_L00
       jmp       near ptr M02_L12
M02_L01:
       mov       eax,edx
M02_L02:
       test      eax,eax
       jl        near ptr M02_L22
       cmp       eax,edi
       jae       near ptr M02_L23
       mov       ecx,eax
       cmp       byte ptr [rsi+rcx],80
       jae       near ptr M02_L14
       lea       ecx,[rax+1]
       mov       [rbx],ecx
M02_L03:
       vzeroupper
       add       rsp,48
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M02_L04:
       mov       eax,edi
       add       rax,rdx
       cmp       edi,10
       jg        short M02_L06
       vmovups   xmm0,[rcx]
       lea       rcx,[rsi+8]
       lea       rdx,[rax-8]
       cmp       rax,rcx
       cmovbe    rdx,rsi
       vmovq     xmm1,qword ptr [rsi]
       vpinsrq   xmm1,xmm1,qword ptr [rdx],1
       vpshufb   xmm0,xmm0,xmm1
       vpcmpnequb k1,xmm0,xmm1
       vpmovm2b  xmm0,k1
       vptest    xmm0,xmm0
       je        near ptr M02_L12
       vpmovmskb eax,xmm0
       movzx     ecx,ax
       lzcnt     ecx,ecx
       mov       eax,ecx
       neg       eax
       add       eax,1F
       cmp       eax,8
       jl        near ptr M02_L13
       sub       rdx,rsi
       lea       eax,[rdx+rax-8]
M02_L05:
       jmp       near ptr M02_L02
M02_L06:
       vmovups   ymm0,[rcx]
       cmp       edi,20
       jle       short M02_L09
       add       rdx,20
M02_L07:
       add       rax,0FFFFFFFFFFFFFFE0
       vmovups   ymm1,[rax]
       vpshufb   ymm2,ymm0,ymm1
       vpcmpnequb k1,ymm2,ymm1
       vpmovm2b  ymm1,k1
       vptest    ymm1,ymm1
       jne       short M02_L08
       cmp       rax,rdx
       ja        short M02_L07
       jmp       short M02_L09
M02_L08:
       vpmovmskb ecx,ymm1
       lzcnt     ecx,ecx
       neg       ecx
       sub       rax,rsi
       lea       eax,[rcx+rax+1F]
       jmp       near ptr M02_L02
M02_L09:
       lea       rcx,[rsi+10]
       lea       rdx,[rax-10]
       cmp       rax,rcx
       cmovbe    rdx,rsi
       vmovdqu   xmm1,xmmword ptr [rsi]
       vinserti128 ymm1,ymm1,xmmword ptr [rdx],1
       vpshufb   ymm0,ymm0,ymm1
       vpcmpnequb k1,ymm0,ymm1
       vpmovm2b  ymm0,k1
       vptest    ymm0,ymm0
       je        short M02_L12
       vpmovmskb ecx,ymm0
       lzcnt     ecx,ecx
       mov       eax,ecx
       neg       eax
       add       eax,1F
       cmp       eax,10
       jge       short M02_L10
       jmp       short M02_L11
M02_L10:
       sub       rdx,rsi
       lea       eax,[rdx+rax-10]
M02_L11:
       jmp       near ptr M02_L02
M02_L12:
       mov       eax,0FFFFFFFF
       jmp       near ptr M02_L02
M02_L13:
       jmp       near ptr M02_L05
M02_L14:
       lea       ebp,[rax+1]
       test      ebp,ebp
       jle       near ptr M02_L22
M02_L15:
       lea       ecx,[rbp-1]
       cmp       ecx,edi
       jae       near ptr M02_L23
       lea       ecx,[rbp-1]
       movzx     ecx,byte ptr [rsi+rcx]
       cmp       ecx,80
       jge       short M02_L17
       cmp       ecx,20
       je        short M02_L16
       add       ecx,0FFFFFFF7
       cmp       ecx,4
       ja        short M02_L19
M02_L16:
       dec       ebp
       jmp       short M02_L18
M02_L17:
       cmp       ebp,edi
       ja        short M02_L20
       mov       [rsp+28],rsi
       mov       [rsp+30],ebp
       lea       rcx,[rsp+28]
       lea       rdx,[rsp+40]
       lea       r8,[rsp+38]
       call      qword ptr [7FFF58E35080]
       test      eax,eax
       jne       short M02_L21
       mov       ecx,[rsp+40]
       call      qword ptr [7FFF58E34438]
       test      eax,eax
       je        short M02_L21
       sub       ebp,[rsp+38]
M02_L18:
       test      ebp,ebp
       jg        short M02_L15
       jmp       short M02_L22
M02_L19:
       mov       [rbx],ebp
       lea       eax,[rbp-1]
       jmp       near ptr M02_L03
M02_L20:
       call      qword ptr [7FFF58C17D50]
       int       3
M02_L21:
       mov       [rbx],ebp
       mov       eax,ebp
       sub       eax,[rsp+38]
       jmp       near ptr M02_L03
M02_L22:
       xor       eax,eax
       mov       [rbx],eax
       mov       eax,0FFFFFFFF
       vzeroupper
       add       rsp,48
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M02_L23:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 611
```
```assembly
; System.Index.FromStart(Int32)
       sub       rsp,28
       test      ecx,ecx
       jl        short M03_L00
       mov       eax,ecx
       add       rsp,28
       ret
M03_L00:
       call      qword ptr [7FFF58E36FB8]
       int       3
; Total bytes of code 22
```
```assembly
; System.Range..ctor(System.Index, System.Index)
       mov       [rcx],edx
       mov       [rcx+4],r8d
       ret
; Total bytes of code 7
```
```assembly
; System.SpanHelpers.NonPackedIndexOfValueType[[System.Byte, System.Private.CoreLib],[System.SpanHelpers+DontNegate`1[[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](Byte ByRef, Byte, Int32)
       cmp       r8d,10
       jl        near ptr M05_L06
       cmp       r8d,40
       jge       short M05_L04
       cmp       r8d,20
       jl        short M05_L02
       movzx     eax,dl
       vpbroadcastb ymm0,eax
       mov       rdx,rcx
       lea       eax,[r8-20]
       cdqe
       add       rax,rdx
M05_L00:
       vpcmpeqb  ymm1,ymm0,[rdx]
       vptest    ymm1,ymm1
       je        near ptr M05_L21
       mov       rax,rdx
       sub       rax,rcx
       vpmovmskb r8d,ymm1
       xor       ecx,ecx
       tzcnt     ecx,r8d
       add       eax,ecx
M05_L01:
       vzeroupper
       ret
M05_L02:
       movzx     eax,dl
       vpbroadcastb xmm0,eax
       mov       rdx,rcx
       lea       eax,[r8-10]
       cdqe
       add       rax,rdx
M05_L03:
       vpcmpeqb  xmm1,xmm0,[rdx]
       vptest    xmm1,xmm1
       je        near ptr M05_L22
       mov       rax,rdx
       sub       rax,rcx
       vpmovmskb r8d,xmm1
       xor       ecx,ecx
       tzcnt     ecx,r8d
       add       eax,ecx
       jmp       short M05_L01
M05_L04:
       movzx     eax,dl
       vpbroadcastb zmm0,eax
       mov       rdx,rcx
       lea       eax,[r8-40]
       cdqe
       add       rax,rdx
M05_L05:
       vmovups   zmm1,[rdx]
       vpcmpeqb  k1,zmm0,zmm1
       kortestq  k1,k1
       je        near ptr M05_L20
       mov       rax,rdx
       sub       rax,rcx
       kmovq     r8,k1
       xor       ecx,ecx
       tzcnt     rcx,r8
       add       eax,ecx
       jmp       short M05_L01
M05_L06:
       xor       r10d,r10d
       cmp       r8d,8
       jl        short M05_L08
M05_L07:
       add       r8d,0FFFFFFF8
       movzx     eax,byte ptr [rcx+r10]
       movzx     r9d,dl
       cmp       eax,r9d
       je        near ptr M05_L19
       movzx     eax,byte ptr [rcx+r10+1]
       cmp       eax,r9d
       je        near ptr M05_L18
       movzx     eax,byte ptr [rcx+r10+2]
       cmp       eax,r9d
       je        near ptr M05_L17
       movzx     eax,byte ptr [rcx+r10+3]
       cmp       eax,r9d
       je        near ptr M05_L16
       movzx     eax,byte ptr [rcx+r10+4]
       cmp       eax,r9d
       je        near ptr M05_L15
       movzx     eax,byte ptr [rcx+r10+5]
       cmp       eax,r9d
       je        near ptr M05_L14
       movzx     eax,byte ptr [rcx+r10+6]
       cmp       eax,r9d
       jne       short M05_L12
       lea       eax,[r10+6]
       jmp       near ptr M05_L01
M05_L08:
       cmp       r8d,4
       jl        short M05_L09
       add       r8d,0FFFFFFFC
       movzx     eax,byte ptr [rcx+r10]
       movzx     r9d,dl
       cmp       eax,r9d
       je        near ptr M05_L19
       movzx     eax,byte ptr [rcx+r10+1]
       cmp       eax,r9d
       je        near ptr M05_L18
       movzx     eax,byte ptr [rcx+r10+2]
       cmp       eax,r9d
       je        short M05_L17
       movzx     eax,byte ptr [rcx+r10+3]
       cmp       eax,r9d
       je        short M05_L16
       add       r10,4
M05_L09:
       test      r8d,r8d
       jle       short M05_L11
       movzx     r9d,dl
M05_L10:
       dec       r8d
       movzx     eax,byte ptr [rcx+r10]
       cmp       eax,r9d
       je        short M05_L19
       inc       r10
       test      r8d,r8d
       jg        short M05_L10
M05_L11:
       mov       eax,0FFFFFFFF
       vzeroupper
       ret
M05_L12:
       movzx     eax,byte ptr [rcx+r10+7]
       cmp       eax,r9d
       je        short M05_L13
       add       r10,8
       cmp       r8d,8
       jge       near ptr M05_L07
       jmp       near ptr M05_L08
M05_L13:
       lea       eax,[r10+7]
       jmp       near ptr M05_L01
M05_L14:
       lea       eax,[r10+5]
       jmp       near ptr M05_L01
M05_L15:
       lea       eax,[r10+4]
       jmp       near ptr M05_L01
M05_L16:
       lea       eax,[r10+3]
       jmp       near ptr M05_L01
M05_L17:
       lea       eax,[r10+2]
       jmp       near ptr M05_L01
M05_L18:
       lea       eax,[r10+1]
       jmp       near ptr M05_L01
M05_L19:
       mov       eax,r10d
       jmp       near ptr M05_L01
M05_L20:
       add       rdx,40
       cmp       rdx,rax
       jbe       near ptr M05_L05
       mov       r8d,r8d
       test      r8b,3F
       je        short M05_L11
       vmovups   zmm1,[rax]
       vpcmpeqb  k1,zmm0,zmm1
       kortestq  k1,k1
       je        near ptr M05_L11
       vpcmpeqb  k1,zmm0,zmm1
       kmovq     rdx,k1
       tzcnt     rdx,rdx
       sub       rax,rcx
       add       eax,edx
       jmp       near ptr M05_L01
M05_L21:
       add       rdx,20
       cmp       rdx,rax
       jbe       near ptr M05_L00
       mov       r8d,r8d
       test      r8b,1F
       je        near ptr M05_L11
       vpcmpeqb  ymm1,ymm0,[rax]
       vptest    ymm1,ymm1
       je        near ptr M05_L11
       sub       rax,rcx
       vpmovmskb ecx,ymm1
       tzcnt     ecx,ecx
       add       eax,ecx
       jmp       near ptr M05_L01
M05_L22:
       add       rdx,10
       cmp       rdx,rax
       jbe       near ptr M05_L03
       mov       r8d,r8d
       test      r8b,0F
       je        near ptr M05_L11
       vpcmpeqb  xmm1,xmm0,[rax]
       vptest    xmm1,xmm1
       je        near ptr M05_L11
       sub       rax,rcx
       vpmovmskb ecx,xmm1
       tzcnt     ecx,ecx
       add       eax,ecx
       jmp       near ptr M05_L01
; Total bytes of code 719
```
```assembly
; System.ReadOnlySpan`1[[System.Byte, System.Private.CoreLib]]..ctor(Byte ByRef, Int32)
       mov       [rcx],rdx
       mov       [rcx+8],r8d
       ret
; Total bytes of code 8
```
```assembly
; SharpFFI.Primitives.Utf8.Utf8StringViewExtensions.IndexOfAnyExceptWhiteSpaceCore(System.ReadOnlySpan`1<Byte>)
;         var idx = span.IndexOfAnyExcept(AsciiWhiteSpace);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         if (idx < 0)
;         ^^^^^^^^^^^^
;         if (span[idx] < 0x80)
;         ^^^^^^^^^^^^^^^^^^^^^
;             return idx;
;             ^^^^^^^^^^^
;             var b = span[idx];
;             ^^^^^^^^^^^^^^^^^^
;             if (b < 0x80)
;             ^^^^^^^^^^^^^
;                 if (b != (byte)' ' && (uint)(b - (byte)'\t') > ((byte)'\r' - (byte)'\t'))
;                 ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;                     return idx;
;                     ^^^^^^^^^^^
;                 idx++;
;                 ^^^^^^
;                 if (Rune.DecodeFromUtf8(span[idx..], out var rune, out var consumed) != OperationStatus.Done || !Rune.IsWhiteSpace(rune))
;                 ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;                     return idx;
;                     ^^^^^^^^^^^
;                 idx += consumed;
;                 ^^^^^^^^^^^^^^^^
;         while (idx < span.Length)
;         ^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,40
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+20],ymm4
       mov       rbx,[rcx]
       mov       esi,[rcx+8]
       mov       rcx,2015DC01338
       mov       rcx,[rcx]
       mov       rdx,rbx
       mov       r8d,esi
       add       rcx,8
       mov       rax,rdx
       cmp       r8d,8
       jge       short M07_L05
       mov       r8d,esi
       add       rdx,r8
       cmp       rbx,rdx
       je        short M07_L01
M07_L00:
       movzx     r8d,byte ptr [rax]
       cmp       [rcx],cl
       mov       r10d,r8d
       sar       r10d,5
       mov       r10d,[rcx+r10*4+20]
       bt        r10d,r8d
       jae       short M07_L02
       inc       rax
       cmp       rax,rdx
       jne       short M07_L00
M07_L01:
       mov       edi,0FFFFFFFF
       jmp       short M07_L03
M07_L02:
       mov       rdi,rax
       sub       rdi,rbx
M07_L03:
       test      edi,edi
       jl        near ptr M07_L07
       cmp       edi,esi
       jae       near ptr M07_L19
       mov       ecx,edi
       cmp       byte ptr [rbx+rcx],80
       jae       near ptr M07_L17
M07_L04:
       mov       eax,edi
       vzeroupper
       add       rsp,40
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M07_L05:
       cmp       r8d,10
       jg        short M07_L08
       vmovups   xmm0,[rcx]
       lea       ecx,[rsi-8]
       movsxd    rdi,ecx
       add       rdi,rbx
       cmp       rbx,rdi
       mov       r8,rbx
       cmova     r8,rdi
       vmovq     xmm1,qword ptr [r8]
       vpinsrq   xmm1,xmm1,qword ptr [rdi],1
       vpshufb   xmm0,xmm0,xmm1
       vpcmpnequb k1,xmm0,xmm1
       vpmovm2b  xmm0,k1
       vptest    xmm0,xmm0
       je        short M07_L01
       vpmovmskb edx,xmm0
       xor       eax,eax
       tzcnt     eax,edx
       cmp       eax,8
       jge       near ptr M07_L13
M07_L06:
       sub       r8,rbx
       lea       edi,[r8+rax]
       jmp       near ptr M07_L03
M07_L07:
       mov       eax,0FFFFFFFF
       vzeroupper
       add       rsp,40
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M07_L08:
       vmovups   ymm0,[rcx]
       cmp       r8d,20
       jle       short M07_L11
       add       r8d,0FFFFFFE0
       movsxd    rcx,r8d
       add       rcx,rdx
M07_L09:
       vmovups   ymm1,[rax]
       vpshufb   ymm2,ymm0,ymm1
       vpcmpnequb k1,ymm2,ymm1
       vpmovm2b  ymm1,k1
       vptest    ymm1,ymm1
       jne       short M07_L10
       add       rax,20
       cmp       rax,rcx
       jb        short M07_L09
       jmp       short M07_L11
M07_L10:
       mov       rdi,rax
       sub       rdi,rbx
       vpmovmskb eax,ymm1
       xor       ecx,ecx
       tzcnt     ecx,eax
       add       edi,ecx
       jmp       near ptr M07_L03
M07_L11:
       lea       ecx,[rsi-10]
       movsxd    rdi,ecx
       add       rdi,rbx
       cmp       rax,rdi
       mov       rcx,rax
       cmova     rcx,rdi
       vmovdqu   xmm1,xmmword ptr [rcx]
       vinserti128 ymm1,ymm1,xmmword ptr [rdi],1
       vpshufb   ymm0,ymm0,ymm1
       vpcmpnequb k1,ymm0,ymm1
       vpmovm2b  ymm0,k1
       vptest    ymm0,ymm0
       je        near ptr M07_L01
       vpmovmskb edx,ymm0
       tzcnt     edx,edx
       cmp       edx,10
       jl        short M07_L12
       mov       rcx,rdi
       add       edx,0FFFFFFF0
M07_L12:
       sub       rcx,rbx
       lea       edi,[rcx+rdx]
       jmp       near ptr M07_L03
M07_L13:
       mov       r8,rdi
       add       eax,0FFFFFFF8
       jmp       near ptr M07_L06
M07_L14:
       cmp       edi,esi
       jae       near ptr M07_L19
       mov       ecx,edi
       movzx     ecx,byte ptr [rbx+rcx]
       cmp       ecx,80
       jge       short M07_L16
       cmp       ecx,20
       je        short M07_L15
       add       ecx,0FFFFFFF7
       cmp       ecx,4
       ja        near ptr M07_L04
M07_L15:
       inc       edi
       jmp       short M07_L17
M07_L16:
       cmp       edi,esi
       ja        short M07_L18
       mov       ecx,edi
       add       rcx,rbx
       mov       edx,esi
       sub       edx,edi
       mov       [rsp+20],rcx
       mov       [rsp+28],edx
       lea       rcx,[rsp+20]
       lea       rdx,[rsp+38]
       lea       r8,[rsp+30]
       call      qword ptr [7FFF58E343A8]
       test      eax,eax
       jne       near ptr M07_L04
       mov       ecx,[rsp+38]
       call      qword ptr [7FFF58E34438]
       test      eax,eax
       je        near ptr M07_L04
       add       edi,[rsp+30]
M07_L17:
       cmp       edi,esi
       jl        short M07_L14
       jmp       near ptr M07_L07
M07_L18:
       call      qword ptr [7FFF58C17D50]
       int       3
M07_L19:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 584
```
```assembly
; System.Buffers.IndexOfAnyAsciiSearcher.LastIndexOfAny[[System.Buffers.IndexOfAnyAsciiSearcher+Negate, System.Private.CoreLib],[System.Buffers.SearchValues+TrueConst, System.Private.CoreLib]](Byte ByRef, Int32, AsciiState ByRef)
       cmp       edx,8
       jge       short M08_L03
       dec       edx
       js        near ptr M08_L12
M08_L00:
       movsxd    rax,edx
       movzx     eax,byte ptr [rcx+rax]
       cmp       [r8],r8b
       mov       r10d,eax
       sar       r10d,5
       mov       r10d,[r8+r10*4+20]
       bt        r10d,eax
       jae       short M08_L01
       dec       edx
       jns       short M08_L00
       jmp       near ptr M08_L12
M08_L01:
       mov       eax,edx
M08_L02:
       vzeroupper
       ret
M08_L03:
       mov       eax,edx
       add       rax,rcx
       cmp       edx,10
       jg        short M08_L05
       vmovups   xmm0,[r8]
       lea       r8,[rcx+8]
       lea       rdx,[rax-8]
       cmp       rax,r8
       cmovbe    rdx,rcx
       vmovq     xmm1,qword ptr [rcx]
       vpinsrq   xmm1,xmm1,qword ptr [rdx],1
       vpshufb   xmm0,xmm0,xmm1
       vpcmpnequb k1,xmm0,xmm1
       vpmovm2b  xmm0,k1
       vptest    xmm0,xmm0
       je        near ptr M08_L12
       vpmovmskb eax,xmm0
       movzx     eax,ax
       lzcnt     eax,eax
       neg       eax
       add       eax,1F
       cmp       eax,8
       jl        near ptr M08_L11
       sub       rdx,rcx
       lea       eax,[rdx+rax-8]
M08_L04:
       jmp       short M08_L02
M08_L05:
       vmovups   ymm0,[r8]
       cmp       edx,20
       jle       short M08_L08
       lea       rdx,[rcx+20]
M08_L06:
       add       rax,0FFFFFFFFFFFFFFE0
       vmovups   ymm1,[rax]
       vpshufb   ymm2,ymm0,ymm1
       vpcmpnequb k1,ymm2,ymm1
       vpmovm2b  ymm1,k1
       vptest    ymm1,ymm1
       jne       short M08_L07
       cmp       rax,rdx
       ja        short M08_L06
       jmp       short M08_L08
M08_L07:
       vpmovmskb edx,ymm1
       lzcnt     edx,edx
       neg       edx
       sub       rax,rcx
       lea       eax,[rdx+rax+1F]
       jmp       near ptr M08_L02
M08_L08:
       lea       rdx,[rcx+10]
       lea       r8,[rax-10]
       cmp       rax,rdx
       cmovbe    r8,rcx
       vmovdqu   xmm1,xmmword ptr [rcx]
       vinserti128 ymm1,ymm1,xmmword ptr [r8],1
       vpshufb   ymm0,ymm0,ymm1
       vpcmpnequb k1,ymm0,ymm1
       vpmovm2b  ymm0,k1
       vptest    ymm0,ymm0
       je        short M08_L12
       vpmovmskb eax,ymm0
       lzcnt     eax,eax
       neg       eax
       add       eax,1F
       cmp       eax,10
       jge       short M08_L09
       jmp       short M08_L10
M08_L09:
       sub       r8,rcx
       lea       eax,[r8+rax-10]
M08_L10:
       jmp       near ptr M08_L02
M08_L11:
       jmp       near ptr M08_L04
M08_L12:
       mov       eax,0FFFFFFFF
       vzeroupper
       ret
; Total bytes of code 332
```
```assembly
; SharpFFI.Primitives.Utf8.Utf8StringViewExtensions.TrimRange(System.ReadOnlySpan`1<Byte>, Int32, Int32)
;         var slice = source[start..end];
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         var relStart = IndexOfAnyExceptWhiteSpaceCore(slice);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         if (relStart < 0)
;         ^^^^^^^^^^^^^^^^^
;             return end..end;
;             ^^^^^^^^^^^^^^^^
;         var afterStart = slice[relStart..];
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         var finalStart = start + relStart;
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         return finalStart..(finalStart + len);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,58
       xor       eax,eax
       mov       [rsp+28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+30],ymm4
       mov       [rsp+50],rax
       mov       ebx,edx
       mov       esi,r8d
       mov       edi,esi
       sub       edi,ebx
       mov       edx,ebx
       mov       r8d,edi
       add       rdx,r8
       mov       r8d,[rcx+8]
       cmp       rdx,r8
       ja        near ptr M09_L38
       mov       ebp,ebx
       add       rbp,[rcx]
       mov       rcx,rbp
       mov       edx,edi
       mov       r8,2015DC01338
       mov       r14,[r8]
       mov       r8,r14
       mov       rax,rcx
       mov       r10d,edx
       add       r8,8
       cmp       r10d,8
       jge       near ptr M09_L06
       mov       r10d,edi
       add       r10,rbp
       cmp       rbp,r10
       je        short M09_L01
M09_L00:
       movzx     edx,byte ptr [rax]
       cmp       [r8],r8b
       mov       ecx,edx
       sar       ecx,5
       mov       ecx,[r8+rcx*4+20]
       bt        ecx,edx
       jae       short M09_L02
       inc       rax
       cmp       rax,r10
       jne       short M09_L00
M09_L01:
       mov       r15d,0FFFFFFFF
       jmp       short M09_L03
M09_L02:
       mov       r15,rax
       sub       r15,rbp
M09_L03:
       test      r15d,r15d
       jl        near ptr M09_L08
       cmp       r15d,edi
       jae       near ptr M09_L42
       mov       ecx,r15d
       cmp       byte ptr [rcx+rbp],80
       jae       near ptr M09_L24
M09_L04:
       test      r15d,r15d
       jl        near ptr M09_L14
       cmp       r15d,edi
       ja        near ptr M09_L38
       mov       esi,r15d
       add       rsi,rbp
       sub       edi,r15d
       add       r14,8
       cmp       edi,8
       jge       near ptr M09_L12
       lea       ecx,[rdi-1]
       test      ecx,ecx
       jl        near ptr M09_L31
M09_L05:
       movsxd    rdx,ecx
       movzx     edx,byte ptr [rsi+rdx]
       cmp       [r14],r14b
       mov       r8d,edx
       sar       r8d,5
       mov       r8d,[r14+r8*4+20]
       bt        r8d,edx
       jae       near ptr M09_L09
       dec       ecx
       jns       short M09_L05
       jmp       near ptr M09_L31
M09_L06:
       cmp       r10d,10
       jg        near ptr M09_L15
       vmovups   xmm0,[r8]
       add       edx,0FFFFFFF8
       movsxd    r15,edx
       add       r15,rcx
       cmp       rcx,r15
       mov       r8,rcx
       cmova     r8,r15
       vmovq     xmm1,qword ptr [r8]
       vpinsrq   xmm1,xmm1,qword ptr [r15],1
       vpshufb   xmm0,xmm0,xmm1
       vpcmpnequb k1,xmm0,xmm1
       vpmovm2b  xmm0,k1
       vptest    xmm0,xmm0
       je        near ptr M09_L01
       vpmovmskb eax,xmm0
       xor       ecx,ecx
       tzcnt     ecx,eax
       cmp       ecx,8
       jge       near ptr M09_L20
M09_L07:
       sub       r8,rbp
       lea       r15d,[r8+rcx]
       jmp       near ptr M09_L03
M09_L08:
       mov       r15d,0FFFFFFFF
       jmp       near ptr M09_L04
M09_L09:
       mov       eax,ecx
M09_L10:
       test      eax,eax
       jl        near ptr M09_L40
       cmp       eax,edi
       jae       near ptr M09_L42
       mov       ecx,eax
       cmp       byte ptr [rsi+rcx],80
       jae       near ptr M09_L33
       inc       eax
M09_L11:
       add       ebx,r15d
       js        near ptr M09_L41
       add       eax,ebx
       js        near ptr M09_L41
       shl       rax,20
       mov       ecx,ebx
       or        rax,rcx
       vzeroupper
       add       rsp,58
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M09_L12:
       mov       eax,edi
       add       rax,rsi
       cmp       edi,10
       jg        near ptr M09_L25
       vmovups   xmm0,[r14]
       lea       rcx,[rsi+8]
       lea       rdx,[rax-8]
       cmp       rax,rcx
       cmovbe    rdx,rsi
       vmovq     xmm1,qword ptr [rsi]
       vpinsrq   xmm1,xmm1,qword ptr [rdx],1
       vpshufb   xmm0,xmm0,xmm1
       vpcmpnequb k1,xmm0,xmm1
       vpmovm2b  xmm0,k1
       vptest    xmm0,xmm0
       je        near ptr M09_L31
       vpmovmskb eax,xmm0
       movzx     ecx,ax
       lzcnt     ecx,ecx
       mov       eax,ecx
       neg       eax
       add       eax,1F
       cmp       eax,8
       jl        near ptr M09_L32
       sub       rdx,rsi
       lea       eax,[rdx+rax-8]
M09_L13:
       jmp       near ptr M09_L10
M09_L14:
       test      esi,esi
       jl        near ptr M09_L41
       mov       eax,esi
       shl       rax,20
       mov       ecx,esi
       or        rax,rcx
       vzeroupper
       add       rsp,58
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M09_L15:
       vmovups   ymm0,[r8]
       cmp       edi,20
       jle       short M09_L18
       lea       ecx,[rdi-20]
       movsxd    rcx,ecx
       add       rcx,rbp
M09_L16:
       vmovups   ymm1,[rax]
       vpshufb   ymm2,ymm0,ymm1
       vpcmpnequb k1,ymm2,ymm1
       vpmovm2b  ymm1,k1
       vptest    ymm1,ymm1
       jne       short M09_L17
       add       rax,20
       cmp       rax,rcx
       jb        short M09_L16
       jmp       short M09_L18
M09_L17:
       mov       r15,rax
       sub       r15,rbp
       vpmovmskb eax,ymm1
       xor       ecx,ecx
       tzcnt     ecx,eax
       add       r15d,ecx
       jmp       near ptr M09_L03
M09_L18:
       lea       ecx,[rdi-10]
       movsxd    r15,ecx
       add       r15,rbp
       cmp       rax,r15
       mov       rcx,rax
       cmova     rcx,r15
       vmovdqu   xmm1,xmmword ptr [rcx]
       vinserti128 ymm1,ymm1,xmmword ptr [r15],1
       vpshufb   ymm0,ymm0,ymm1
       vpcmpnequb k1,ymm0,ymm1
       vpmovm2b  ymm0,k1
       vptest    ymm0,ymm0
       je        near ptr M09_L01
       vpmovmskb edx,ymm0
       tzcnt     edx,edx
       cmp       edx,10
       jl        short M09_L19
       mov       rcx,r15
       add       edx,0FFFFFFF0
M09_L19:
       sub       rcx,rbp
       lea       r15d,[rcx+rdx]
       jmp       near ptr M09_L03
M09_L20:
       mov       r8,r15
       add       ecx,0FFFFFFF8
       jmp       near ptr M09_L07
M09_L21:
       cmp       r15d,edi
       jae       near ptr M09_L42
       mov       ecx,r15d
       movzx     ecx,byte ptr [rcx+rbp]
       cmp       ecx,80
       jge       short M09_L23
       cmp       ecx,20
       je        short M09_L22
       add       ecx,0FFFFFFF7
       cmp       ecx,4
       ja        near ptr M09_L04
M09_L22:
       inc       r15d
       jmp       short M09_L24
M09_L23:
       cmp       r15d,edi
       ja        near ptr M09_L38
       mov       ecx,r15d
       add       rcx,rbp
       mov       edx,edi
       sub       edx,r15d
       mov       [rsp+28],rcx
       mov       [rsp+30],edx
       lea       rcx,[rsp+28]
       lea       rdx,[rsp+50]
       lea       r8,[rsp+48]
       call      qword ptr [7FFF58E343A8]
       test      eax,eax
       jne       near ptr M09_L04
       mov       ecx,[rsp+50]
       call      qword ptr [7FFF58E34438]
       test      eax,eax
       je        near ptr M09_L04
       add       r15d,[rsp+48]
M09_L24:
       cmp       r15d,edi
       jl        near ptr M09_L21
       jmp       near ptr M09_L08
M09_L25:
       vmovups   ymm0,[r14]
       cmp       edi,20
       jle       short M09_L28
       lea       rcx,[rsi+20]
M09_L26:
       add       rax,0FFFFFFFFFFFFFFE0
       vmovups   ymm1,[rax]
       vpshufb   ymm2,ymm0,ymm1
       vpcmpnequb k1,ymm2,ymm1
       vpmovm2b  ymm1,k1
       vptest    ymm1,ymm1
       jne       short M09_L27
       cmp       rax,rcx
       ja        short M09_L26
       jmp       short M09_L28
M09_L27:
       vpmovmskb ecx,ymm1
       lzcnt     ecx,ecx
       neg       ecx
       sub       rax,rsi
       lea       eax,[rcx+rax+1F]
       jmp       near ptr M09_L10
M09_L28:
       lea       rcx,[rsi+10]
       lea       rdx,[rax-10]
       cmp       rax,rcx
       cmovbe    rdx,rsi
       vmovdqu   xmm1,xmmword ptr [rsi]
       vinserti128 ymm1,ymm1,xmmword ptr [rdx],1
       vpshufb   ymm0,ymm0,ymm1
       vpcmpnequb k1,ymm0,ymm1
       vpmovm2b  ymm0,k1
       vptest    ymm0,ymm0
       je        short M09_L31
       vpmovmskb ecx,ymm0
       lzcnt     ecx,ecx
       mov       eax,ecx
       neg       eax
       add       eax,1F
       cmp       eax,10
       jge       short M09_L29
       jmp       short M09_L30
M09_L29:
       sub       rdx,rsi
       lea       eax,[rdx+rax-10]
M09_L30:
       jmp       near ptr M09_L10
M09_L31:
       mov       eax,0FFFFFFFF
       jmp       near ptr M09_L10
M09_L32:
       jmp       near ptr M09_L13
M09_L33:
       lea       ebp,[rax+1]
       test      ebp,ebp
       jle       short M09_L40
M09_L34:
       lea       ecx,[rbp-1]
       cmp       ecx,edi
       jae       short M09_L42
       lea       ecx,[rbp-1]
       movzx     ecx,byte ptr [rsi+rcx]
       cmp       ecx,80
       jge       short M09_L36
       cmp       ecx,20
       je        short M09_L35
       add       ecx,0FFFFFFF7
       cmp       ecx,4
       ja        short M09_L39
M09_L35:
       dec       ebp
       jmp       short M09_L37
M09_L36:
       cmp       ebp,edi
       ja        short M09_L38
       mov       [rsp+28],rsi
       mov       [rsp+30],ebp
       lea       rcx,[rsp+28]
       lea       rdx,[rsp+40]
       lea       r8,[rsp+38]
       call      qword ptr [7FFF58E35080]
       test      eax,eax
       jne       short M09_L39
       mov       ecx,[rsp+40]
       call      qword ptr [7FFF58E34438]
       test      eax,eax
       je        short M09_L39
       sub       ebp,[rsp+38]
M09_L37:
       test      ebp,ebp
       jg        short M09_L34
       jmp       short M09_L40
M09_L38:
       call      qword ptr [7FFF58C17D50]
       int       3
M09_L39:
       mov       eax,ebp
       jmp       near ptr M09_L11
M09_L40:
       xor       eax,eax
       jmp       near ptr M09_L11
M09_L41:
       call      qword ptr [7FFF58E36FB8]
       int       3
M09_L42:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1265
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.StringViewExtensionsBenchmarks.Utf8_SplitAnyRanges_Separators()
;         Span<Range> ranges = stackalloc Range[16];
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         return ReadOnlyUtf8StringView.FromUtf8Span(_utf8CsvInput)
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             .SplitAny(ranges, ",;|"u8, StringSplitOptions.RemoveEmptyEntries);
;                                                                               
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,50
       lea       rbp,[rsp+30]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   xmmword ptr [rbp+8],xmm4
       xor       eax,eax
       mov       [rbp+18],rax
       mov       rax,0FAF95B5B7DDE
       mov       [rbp],rax
       test      [rsp],esp
       sub       rsp,80
       lea       rdx,[rsp+30]
       vxorps    ymm0,ymm0,ymm0
       vmovdqu32 [rdx],zmm0
       vmovdqu32 [rdx+40],zmm0
       mov       rbx,rdx
       mov       rcx,[rcx+88]
       test      rcx,rcx
       je        near ptr M00_L06
       lea       rsi,[rcx+10]
       mov       edi,[rcx+8]
M00_L00:
       xor       r14d,r14d
       xor       r15d,r15d
M00_L01:
       cmp       r15d,edi
       ja        near ptr M00_L08
       mov       ecx,r15d
       add       rcx,rsi
       mov       edx,edi
       sub       edx,r15d
       mov       [rsp+20],edx
       mov       edx,2C
       mov       r8d,3B
       mov       r9d,7C
       call      qword ptr [7FFF58E34558]; System.SpanHelpers.NonPackedIndexOfAnyValueType[[System.Byte, System.Private.CoreLib],[System.SpanHelpers+DontNegate`1[[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](Byte ByRef, Byte, Byte, Byte, Int32)
       test      eax,eax
       jl        short M00_L03
       add       eax,r15d
       test      r15d,r15d
       jl        near ptr M00_L10
       test      eax,eax
       jl        near ptr M00_L10
       mov       [rbp+18],r15d
       mov       [rbp+1C],eax
       mov       ecx,[rbp+1C]
       mov       edx,[rbp+18]
       cmp       ecx,edx
       je        near ptr M00_L07
       cmp       r14d,0F
       je        near ptr M00_L09
       lea       ecx,[r14+1]
       mov       r13d,ecx
       cmp       r14d,10
       jae       near ptr M00_L11
       mov       ecx,r14d
       mov       rdx,[rbp+18]
       mov       [rbx+rcx*8],rdx
M00_L02:
       lea       r15d,[rax+1]
       mov       r14d,r13d
       jmp       near ptr M00_L01
M00_L03:
       test      r15d,r15d
       jl        near ptr M00_L10
       mov       [rbp+8],r15d
       mov       [rbp+0C],edi
       mov       eax,[rbp+0C]
       mov       ecx,[rbp+8]
       cmp       eax,ecx
       jle       short M00_L04
       mov       eax,r14d
       lea       r14d,[rax+1]
       cmp       eax,10
       jae       short M00_L11
       mov       rcx,[rbp+8]
       mov       [rbx+rax*8],rcx
M00_L04:
       mov       eax,r14d
       mov       r8,0FAF95B5B7DDE
       cmp       [rbp],r8
       je        short M00_L05
       call      CORINFO_HELP_FAIL_FAST
M00_L05:
       nop
       lea       rsp,[rbp+20]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L06:
       xor       esi,esi
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L07:
       mov       r13d,r14d
       jmp       short M00_L02
M00_L08:
       call      qword ptr [7FFF58C17D50]
       int       3
M00_L09:
       mov       r13d,10
       add       rbx,78
       mov       [rbp+10],r15d
       mov       [rbp+14],edi
       mov       rax,[rbp+10]
       mov       [rbx],rax
       mov       r14d,r13d
       jmp       short M00_L04
M00_L10:
       call      qword ptr [7FFF58E362B0]
       int       3
M00_L11:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 403
```
```assembly
; System.SpanHelpers.NonPackedIndexOfAnyValueType[[System.Byte, System.Private.CoreLib],[System.SpanHelpers+DontNegate`1[[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](Byte ByRef, Byte, Byte, Byte, Int32)
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       mov       eax,[rsp+48]
       cmp       eax,10
       jl        near ptr M01_L06
       cmp       eax,40
       jge       near ptr M01_L04
       cmp       eax,20
       jl        short M01_L02
       movzx     r10d,dl
       vpbroadcastb ymm0,r10d
       movzx     r11d,r8b
       vpbroadcastb ymm1,r11d
       movzx     ebx,r9b
       vpbroadcastb ymm2,ebx
       mov       rdx,rcx
       lea       r10d,[rax-20]
       movsxd    r8,r10d
       add       r8,rdx
M01_L00:
       vmovups   ymm3,[rdx]
       vpcmpeqb  ymm4,ymm3,ymm0
       vpcmpeqb  ymm5,ymm3,ymm1
       vpcmpeqb  ymm3,ymm3,ymm2
       vpternlogd ymm3,ymm5,ymm4,0FE
       vptest    ymm3,ymm3
       je        near ptr M01_L23
       mov       rax,rdx
       sub       rax,rcx
       vpmovmskb r8d,ymm3
       xor       ecx,ecx
       tzcnt     ecx,r8d
       add       eax,ecx
M01_L01:
       vzeroupper
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M01_L02:
       movzx     r10d,dl
       vpbroadcastb xmm0,r10d
       movzx     r11d,r8b
       vpbroadcastb xmm1,r11d
       movzx     ebx,r9b
       vpbroadcastb xmm2,ebx
       mov       rdx,rcx
       lea       r10d,[rax-10]
       movsxd    r8,r10d
       add       r8,rdx
M01_L03:
       vmovups   xmm3,[rdx]
       vpcmpeqb  xmm4,xmm3,xmm0
       vpcmpeqb  xmm5,xmm3,xmm1
       vpcmpeqb  xmm3,xmm3,xmm2
       vpternlogd xmm3,xmm5,xmm4,0FE
       vptest    xmm3,xmm3
       je        near ptr M01_L24
       mov       rax,rdx
       sub       rax,rcx
       vpmovmskb r8d,xmm3
       xor       ecx,ecx
       tzcnt     ecx,r8d
       add       eax,ecx
       jmp       short M01_L01
M01_L04:
       movzx     r10d,dl
       vpbroadcastb zmm0,r10d
       movzx     r11d,r8b
       vpbroadcastb zmm1,r11d
       movzx     ebx,r9b
       vpbroadcastb zmm2,ebx
       mov       rdx,rcx
       lea       r10d,[rax-40]
       movsxd    r8,r10d
       add       r8,rdx
M01_L05:
       vmovups   zmm3,[rdx]
       vpcmpeqb  k1,zmm3,zmm0
       vpcmpeqb  k2,zmm3,zmm1
       korq      k1,k1,k2
       vpcmpeqb  k2,zmm3,zmm2
       korq      k1,k1,k2
       vpmovm2b  zmm4,k1
       vptestmb  k1,zmm4,zmm4
       kortestq  k1,k1
       je        near ptr M01_L22
       mov       rax,rdx
       sub       rax,rcx
       vpmovb2m  k1,zmm4
       kmovq     r8,k1
       xor       ecx,ecx
       tzcnt     rcx,r8
       add       eax,ecx
       jmp       near ptr M01_L01
M01_L06:
       xor       r10d,r10d
       cmp       eax,8
       jl        near ptr M01_L10
M01_L07:
       add       eax,0FFFFFFF8
       lea       rsi,[rcx+r10]
       movzx     edi,byte ptr [rsi]
       movzx     r11d,dl
       cmp       edi,r11d
       je        near ptr M01_L21
       movzx     ebx,r8b
       cmp       edi,ebx
       je        near ptr M01_L21
       movzx     ebp,r9b
       cmp       edi,ebp
       je        near ptr M01_L21
       movzx     edi,byte ptr [rsi+1]
       cmp       edi,r11d
       je        near ptr M01_L18
       cmp       edi,ebx
       je        near ptr M01_L18
       cmp       edi,ebp
       je        near ptr M01_L18
       movzx     edi,byte ptr [rsi+2]
       cmp       edi,r11d
       je        near ptr M01_L19
       cmp       edi,ebx
       je        near ptr M01_L19
       cmp       edi,ebp
       je        near ptr M01_L19
       movzx     edi,byte ptr [rsi+3]
       cmp       edi,r11d
       je        near ptr M01_L20
       cmp       edi,ebx
       je        near ptr M01_L20
       cmp       edi,ebp
       je        near ptr M01_L20
       movzx     edi,byte ptr [rsi+4]
       cmp       edi,r11d
       je        near ptr M01_L13
       cmp       edi,ebx
       je        near ptr M01_L13
       cmp       edi,ebp
       je        near ptr M01_L13
       movzx     edi,byte ptr [rsi+5]
       cmp       edi,r11d
       je        near ptr M01_L14
       cmp       edi,ebx
       je        near ptr M01_L14
       cmp       edi,ebp
       je        near ptr M01_L14
       movzx     edi,byte ptr [rsi+6]
       cmp       edi,r11d
       jne       near ptr M01_L15
M01_L08:
       lea       eax,[r10+6]
       jmp       near ptr M01_L01
M01_L09:
       add       eax,0FFFFFFFC
       lea       r11,[rcx+r10]
       movzx     edi,byte ptr [r11]
       movzx     ebx,dl
       cmp       edi,ebx
       je        near ptr M01_L21
       movzx     ebp,r8b
       cmp       edi,ebp
       je        near ptr M01_L21
       movzx     esi,r9b
       cmp       edi,esi
       je        near ptr M01_L21
       movzx     edi,byte ptr [r11+1]
       cmp       edi,ebx
       je        near ptr M01_L18
       cmp       edi,ebp
       je        near ptr M01_L18
       cmp       edi,esi
       je        near ptr M01_L18
       movzx     edi,byte ptr [r11+2]
       cmp       edi,ebx
       je        near ptr M01_L19
       cmp       edi,ebp
       je        near ptr M01_L19
       cmp       edi,esi
       je        near ptr M01_L19
       movzx     edi,byte ptr [r11+3]
       cmp       edi,ebx
       je        near ptr M01_L20
       cmp       edi,ebp
       je        near ptr M01_L20
       cmp       edi,esi
       je        near ptr M01_L20
       add       r10,4
M01_L10:
       cmp       eax,4
       jge       near ptr M01_L09
       test      eax,eax
       jle       short M01_L12
       movzx     ebx,dl
M01_L11:
       dec       eax
       movzx     edi,byte ptr [rcx+r10]
       cmp       edi,ebx
       je        near ptr M01_L21
       movzx     ebp,r8b
       cmp       edi,ebp
       je        near ptr M01_L21
       movzx     esi,r9b
       cmp       edi,esi
       je        near ptr M01_L21
       inc       r10
       test      eax,eax
       jg        short M01_L11
M01_L12:
       mov       eax,0FFFFFFFF
       vzeroupper
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M01_L13:
       lea       eax,[r10+4]
       jmp       near ptr M01_L01
M01_L14:
       lea       eax,[r10+5]
       jmp       near ptr M01_L01
M01_L15:
       cmp       edi,ebx
       je        near ptr M01_L08
       cmp       edi,ebp
       je        near ptr M01_L08
       movzx     edi,byte ptr [rsi+7]
       cmp       edi,r11d
       je        short M01_L16
       cmp       edi,ebx
       je        short M01_L16
       cmp       edi,ebp
       sete      r11b
       movzx     r11d,r11b
       test      r11d,r11d
       je        short M01_L17
M01_L16:
       lea       eax,[r10+7]
       jmp       near ptr M01_L01
M01_L17:
       add       r10,8
       cmp       eax,8
       jge       near ptr M01_L07
       jmp       near ptr M01_L10
M01_L18:
       lea       eax,[r10+1]
       jmp       near ptr M01_L01
M01_L19:
       lea       eax,[r10+2]
       jmp       near ptr M01_L01
M01_L20:
       lea       eax,[r10+3]
       jmp       near ptr M01_L01
M01_L21:
       mov       eax,r10d
       jmp       near ptr M01_L01
M01_L22:
       add       rdx,40
       cmp       rdx,r8
       jbe       near ptr M01_L05
       mov       eax,eax
       test      al,3F
       je        near ptr M01_L12
       vmovups   zmm3,[r8]
       vpcmpeqb  k1,zmm3,zmm0
       vpcmpeqb  k2,zmm3,zmm1
       korq      k1,k1,k2
       vpcmpeqb  k2,zmm3,zmm2
       korq      k1,k1,k2
       vpmovm2b  zmm4,k1
       vptestmb  k1,zmm4,zmm4
       kortestq  k1,k1
       je        near ptr M01_L12
       sub       r8,rcx
       vpmovb2m  k1,zmm4
       kmovq     rcx,k1
       xor       eax,eax
       tzcnt     rax,rcx
       add       eax,r8d
       jmp       near ptr M01_L01
M01_L23:
       add       rdx,20
       cmp       rdx,r8
       jbe       near ptr M01_L00
       mov       r11d,eax
       test      r11b,1F
       je        near ptr M01_L12
       vmovups   ymm3,[r8]
       vpcmpeqb  ymm0,ymm3,ymm0
       vpcmpeqb  ymm1,ymm3,ymm1
       vpcmpeqb  ymm3,ymm3,ymm2
       vpternlogd ymm3,ymm1,ymm0,0FE
       vptest    ymm3,ymm3
       je        near ptr M01_L12
       sub       r8,rcx
       vpmovmskb r9d,ymm3
       xor       eax,eax
       tzcnt     eax,r9d
       add       eax,r8d
       jmp       near ptr M01_L01
M01_L24:
       add       rdx,10
       cmp       rdx,r8
       jbe       near ptr M01_L03
       mov       r11d,eax
       test      r11b,0F
       je        near ptr M01_L12
       vmovups   xmm3,[r8]
       vpcmpeqb  xmm0,xmm3,xmm0
       vpcmpeqb  xmm1,xmm3,xmm1
       vpcmpeqb  xmm3,xmm3,xmm2
       vpternlogd xmm3,xmm1,xmm0,0FE
       vptest    xmm3,xmm3
       je        near ptr M01_L12
       sub       r8,rcx
       vpmovmskb r9d,xmm3
       xor       eax,eax
       tzcnt     eax,r9d
       add       eax,r8d
       jmp       near ptr M01_L01
; Total bytes of code 1209
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.StringViewExtensionsBenchmarks.Utf16_SplitRanges_TrimAndRemoveEmpty()
;         Span<Range> ranges = stackalloc Range[16];
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         return ReadOnlyUtf16StringView.FromUtf16Span(_utf16CsvInput)
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             .Split(ranges, ',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
;                                                                                                         
       push      rbp
       sub       rsp,80
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp+8],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp+10],ymm4
       vmovdqa   xmmword ptr [rbp+30],xmm4
       mov       [rbp+40],rax
       mov       rax,8E597F5A9E73
       mov       [rbp],rax
       test      [rsp],esp
       sub       rsp,80
       lea       rdx,[rsp+30]
       vxorps    ymm0,ymm0,ymm0
       vmovdqu32 [rdx],zmm0
       vmovdqu32 [rdx+40],zmm0
       mov       rcx,[rcx+90]
       test      rcx,rcx
       jne       short M00_L02
       xor       r8d,r8d
       xor       r9d,r9d
M00_L00:
       mov       dword ptr [rbp+4C],2C
       mov       [rbp+38],r8
       mov       [rbp+40],r9d
       mov       [rbp+28],rdx
       mov       dword ptr [rbp+30],10
       lea       rcx,[rbp+4C]
       mov       [rbp+18],rcx
       mov       dword ptr [rbp+20],1
       xor       ecx,ecx
       mov       [rbp+8],rcx
       mov       [rbp+10],ecx
       mov       dword ptr [rsp+20],1
       mov       dword ptr [rsp+28],3
       lea       rcx,[rbp+38]
       lea       rdx,[rbp+28]
       lea       r8,[rbp+18]
       lea       r9,[rbp+8]
       call      qword ptr [7FFF58E44210]; System.MemoryExtensions.SplitCore(System.ReadOnlySpan`1<Char>, System.Span`1<System.Range>, System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<System.String>, Boolean, System.StringSplitOptions)
       mov       r8,8E597F5A9E73
       cmp       [rbp],r8
       je        short M00_L01
       call      CORINFO_HELP_FAIL_FAST
M00_L01:
       nop
       lea       rsp,[rbp+50]
       pop       rbp
       ret
M00_L02:
       lea       r8,[rcx+0C]
       mov       r9d,[rcx+8]
       jmp       short M00_L00
; Total bytes of code 227
```
```assembly
; System.MemoryExtensions.SplitCore(System.ReadOnlySpan`1<Char>, System.Span`1<System.Range>, System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<System.String>, Boolean, System.StringSplitOptions)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,3A8
       vmovaps   [rsp+390],xmm6
       vmovaps   [rsp+380],xmm7
       vmovaps   [rsp+370],xmm8
       vmovaps   [rsp+360],xmm9
       vmovaps   [rsp+350],xmm10
       vmovaps   [rsp+340],xmm11
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp+0C8],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqa32 [rbp+0D0],xmm4
       vmovdqa32 [rbp+0E0],xmm4
       mov       rax,0FFFFFFFFFFFFFDF0
M01_L00:
       vmovdqa32 [rbp+rax+300],xmm4
       vmovdqa32 [rbp+rax+310],xmm4
       vmovdqa32 [rbp+rax+320],xmm4
       add       rax,30
       jne       short M01_L00
       mov       rax,8E597F5A9E73
       mov       [rbp+8],rax
       mov       rbx,r8
       mov       rax,r9
       mov       r8d,[rbp+3E8]
       mov       rsi,[rdx]
       mov       [rbp+30],rsi
       mov       edi,[rdx+8]
       mov       [rbp+0F8],edi
       mov       r14,[rcx]
       mov       r15d,[rcx+8]
       test      edi,edi
       je        near ptr M01_L75
       mov       r13d,r8d
       not       r13d
       and       r13d,1
       mov       [rbp+30C],r13d
       test      r8b,2
       setne     r12b
       movzx     r12d,r12b
       mov       [rbp+308],r12d
       test      r15d,r15d
       je        near ptr M01_L70
       xor       r8d,r8d
       mov       [rbp+304],r8d
       cmp       edi,1
       je        near ptr M01_L71
       test      [rsp],esp
       sub       rsp,200
       lea       rcx,[rsp+30]
       xor       edx,edx
       mov       [rbp+2E0],rdx
       mov       [rbp+2E8],edx
       mov       [rbp+2F0],rcx
       mov       dword ptr [rbp+2F8],80
       vxorps    ymm0,ymm0,ymm0
       vmovdqu32 [rbp+2C0],ymm0
       mov       [rbp+2BC],edx
       cmp       dword ptr [rax+8],0
       jne       near ptr M01_L25
       cmp       byte ptr [rbp+3E0],0
       je        near ptr M01_L110
       mov       ecx,r15d
       mov       rax,[rbx]
       mov       [rbp+28],rax
       mov       ebx,[rbx+8]
       test      ebx,ebx
       je        near ptr M01_L77
       cmp       ebx,3
       jg        near ptr M01_L105
       movzx     r9d,word ptr [rax]
       mov       [rbp+28C],r9d
       cmp       ebx,1
       jg        near ptr M01_L81
       mov       edx,r9d
M01_L01:
       movzx     r11d,dx
       mov       [rbp+288],r11d
       cmp       ebx,2
       jg        near ptr M01_L82
       mov       edx,r11d
M01_L02:
       movzx     ebx,dx
       cmp       ecx,10
       jl        near ptr M01_L98
       mov       eax,r15d
       mov       [rbp+280],rax
       xor       edx,edx
       cmp       rax,40
       jb        near ptr M01_L85
       vpbroadcastw zmm6,r9d
       vpbroadcastw zmm7,r11d
       vpbroadcastw zmm8,ebx
M01_L03:
       vmovups   zmm0,[r14+rdx*2]
       vpcmpeqw  k1,zmm0,zmm6
       vpcmpeqw  k2,zmm0,zmm7
       kord      k1,k1,k2
       vpcmpeqw  k2,zmm0,zmm8
       kord      k1,k1,k2
       vpmovm2w  zmm0,k1
       vptestmb  k1,zmm0,zmm0
       kortestq  k1,k1
       je        near ptr M01_L83
       vpmovb2m  k1,zmm0
       kmovq     rcx,k1
       mov       [rbp],rcx
       mov       rcx,5555555555555555
       and       rcx,[rbp]
       jmp       short M01_L05
M01_L04:
       mov       rdx,[rbp+278]
M01_L05:
       mov       [rbp+178],rcx
       xor       edi,edi
       tzcnt     rdi,rcx
       shr       edi,1
       mov       [rbp+278],rdx
       add       edi,edx
       mov       esi,[rbp+2E8]
       mov       r12,[rbp+2F0]
       mov       r13d,[rbp+2F8]
       cmp       esi,r13d
       jae       near ptr M01_L84
       mov       r13d,esi
       mov       [r12+r13*4],edi
       inc       esi
       mov       [rbp+2E8],esi
M01_L06:
       blsr      rcx,[rbp+178]
       jne       short M01_L04
M01_L07:
       mov       rdx,[rbp+278]
       add       rdx,20
       mov       rax,[rbp+280]
       lea       rcx,[rax-20]
       cmp       rdx,rcx
       ja        short M01_L08
       jmp       near ptr M01_L03
M01_L08:
       cmp       rdx,rax
       jae       short M01_L11
M01_L09:
       movzx     ecx,word ptr [r14+rdx*2]
       cmp       ecx,[rbp+28C]
       je        near ptr M01_L24
       cmp       ecx,[rbp+288]
       je        near ptr M01_L24
       cmp       ecx,ebx
       je        near ptr M01_L24
M01_L10:
       inc       rdx
       mov       rax,[rbp+280]
       cmp       rdx,rax
       jb        short M01_L09
M01_L11:
       mov       ebx,1
M01_L12:
       xor       ecx,ecx
       mov       edi,[rbp+0F8]
       lea       eax,[rdi-1]
       cmp       eax,edi
       ja        near ptr M01_L111
       mov       [rbp+0F4],eax
       jmp       near ptr M01_L16
M01_L13:
       mov       edx,[rbp+158]
       mov       edi,edx
       mov       ecx,[rbp+154]
       mov       edx,ecx
       mov       [rbp+304],edi
       mov       r11d,[rbp+2B8]
M01_L14:
       mov       r8d,[rbp+304]
       cmp       r8d,edx
       setne     cl
       movzx     ecx,cl
       mov       r13d,[rbp+30C]
       or        ecx,r13d
       je        short M01_L15
       mov       r10d,[rbp+2BC]
       mov       eax,[rbp+0F4]
       cmp       r10d,eax
       jae       near ptr M01_L117
       mov       ecx,r10d
       mov       rsi,[rbp+30]
       lea       rcx,[rsi+rcx*8]
       test      r8d,r8d
       jl        near ptr M01_L154
       test      edx,edx
       jl        near ptr M01_L154
       mov       [rcx],r8d
       mov       [rcx+4],edx
       inc       r10d
       mov       [rbp+2BC],r10d
M01_L15:
       lea       r8d,[r11+rbx]
       mov       [rbp+304],r8d
       mov       eax,[rbp+0F4]
       mov       rcx,[rbp+0A0]
M01_L16:
       cmp       ecx,[rbp+2E8]
       jge       near ptr M01_L30
       mov       r10d,[rbp+2BC]
       cmp       r10d,eax
       jge       near ptr M01_L118
M01_L17:
       cmp       ecx,[rbp+2F8]
       jae       near ptr M01_L155
       mov       rdx,[rbp+2F0]
       mov       edx,[rdx+rcx*4]
       cmp       ecx,[rbp+2C8]
       jl        near ptr M01_L112
M01_L18:
       inc       ecx
       mov       [rbp+0A0],rcx
       mov       r11d,edx
       mov       [rbp+2B8],r11d
       mov       r12d,[rbp+308]
       test      r12d,r12d
       je        near ptr M01_L14
       mov       r8d,[rbp+304]
       mov       edx,r8d
       mov       [rbp+154],r11d
       cmp       edx,r11d
       jge       near ptr M01_L29
       mov       r8d,edx
       or        r8d,r11d
       jl        near ptr M01_L28
       cmp       r11d,r15d
       jg        near ptr M01_L26
M01_L19:
       mov       [rbp+158],edx
       mov       r8d,edx
       movzx     r8d,word ptr [r14+r8*2]
       cmp       r8d,100
       jge       near ptr M01_L113
       mov       rdi,7FFFB58C6C20
       test      byte ptr [rdi+r8],80
       je        short M01_L21
M01_L20:
       mov       edx,[rbp+158]
       inc       edx
       cmp       edx,[rbp+2B8]
       jl        short M01_L19
       mov       [rbp+158],edx
M01_L21:
       mov       edx,[rbp+158]
       cmp       [rbp+2B8],edx
       jle       near ptr M01_L13
M01_L22:
       mov       ecx,[rbp+154]
       lea       r8d,[rcx-1]
       mov       [rbp+0BC],r8d
       cmp       r8d,r15d
       jae       near ptr M01_L155
       mov       edi,r8d
       movzx     edi,word ptr [r14+rdi*2]
       cmp       edi,100
       jge       near ptr M01_L116
       mov       rsi,7FFFB58C6C20
       test      byte ptr [rsi+rdi],80
       je        near ptr M01_L13
M01_L23:
       mov       r8d,[rbp+0BC]
       mov       edi,r8d
       mov       edx,[rbp+158]
       cmp       edi,edx
       mov       [rbp+158],edx
       mov       [rbp+154],edi
       jle       near ptr M01_L13
       jmp       short M01_L22
M01_L24:
       mov       [rbp+278],rdx
       mov       ecx,edx
       mov       [rbp+160],ecx
       mov       edi,[rbp+2E8]
       mov       [rbp+164],edi
       mov       rdi,[rbp+2F0]
       mov       [rbp+10],rdi
       mov       edi,[rbp+2F8]
       mov       [rbp+0E8],edi
       mov       edi,[rbp+164]
       cmp       edi,[rbp+0E8]
       jae       near ptr M01_L97
       mov       edi,edi
       mov       rsi,[rbp+10]
       mov       [rsi+rdi*4],ecx
       mov       edi,[rbp+164]
       inc       edi
       mov       [rbp+2E8],edi
       mov       rdx,[rbp+278]
       jmp       near ptr M01_L10
M01_L25:
       test      [rsp],esp
       sub       rsp,200
       lea       rcx,[rsp+30]
       xor       r9d,r9d
       mov       [rbp+2C0],r9
       mov       [rbp+2C8],r9d
       mov       [rbp+2D0],rcx
       mov       dword ptr [rbp+2D8],80
       mov       [rbp+0D8],r14
       mov       [rbp+0E0],r15d
       lea       rcx,[rbp+0D8]
       lea       r9,[rbp+2C0]
       lea       r8,[rbp+2E0]
       mov       rdx,rax
       call      qword ptr [7FFF58E461A8]
       mov       ebx,0FFFFFFFF
       jmp       near ptr M01_L12
M01_L26:
       mov       r11d,[rbp+2B8]
       jmp       short M01_L28
M01_L27:
       mov       edx,[rbp+158]
       inc       edx
       cmp       edx,r11d
       jge       near ptr M01_L115
M01_L28:
       cmp       edx,r15d
       jae       near ptr M01_L155
       mov       [rbp+158],edx
       mov       r8d,edx
       movzx     r8d,word ptr [r14+r8*2]
       cmp       r8d,100
       jge       near ptr M01_L114
       mov       [rbp],r8
       mov       r8,7FFFB58C6C20
       mov       rdi,[rbp]
       test      byte ptr [r8+rdi],80
       jne       short M01_L27
       jmp       near ptr M01_L21
M01_L29:
       mov       [rbp+158],edx
       jmp       near ptr M01_L21
M01_L30:
       mov       rbx,[rbp+2E0]
       test      rbx,rbx
       je        near ptr M01_L35
       xor       ecx,ecx
       mov       [rbp+2E0],rcx
       test      byte ptr [7FFF58E77348],1
       je        near ptr M01_L119
M01_L31:
       mov       rcx,22B51C01348
       mov       rax,[rcx]
       mov       [rbp+88],rax
       cmp       [rax],al
       mov       ecx,[rbx+8]
       dec       ecx
       or        ecx,0F
       xor       edx,edx
       lzcnt     edx,ecx
       xor       edx,1F
       add       edx,0FFFFFFFD
       mov       [rbp+150],edx
       mov       rcx,gs:[58]
       mov       rcx,[rcx+48]
       cmp       dword ptr [rcx+238],5
       jle       near ptr M01_L120
       mov       rax,[rbp+88]
       mov       rcx,[rcx+240]
       mov       r9,[rcx+28]
       test      r9,r9
       je        near ptr M01_L120
M01_L32:
       mov       r9,[r9+10]
       test      r9,r9
       je        near ptr M01_L50
M01_L33:
       xor       r11d,r11d
       mov       dword ptr [rbp+148],1
       mov       edx,[rbp+150]
       cmp       [r9+8],edx
       jbe       short M01_L34
       mov       dword ptr [rbp+14C],1
       mov       ecx,10
       shlx      ecx,ecx,edx
       cmp       [rbx+8],ecx
       jne       near ptr M01_L121
       mov       ecx,edx
       shl       rcx,4
       lea       r9,[r9+rcx+10]
       mov       [rbp+80],r9
       mov       rcx,[r9]
       mov       [rbp+78],rcx
       mov       rcx,r9
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       rdx,[rbp+80]
       mov       [rdx+8],ecx
       cmp       qword ptr [rbp+78],0
       jne       near ptr M01_L51
       mov       rax,[rbp+88]
       mov       edx,[rbp+150]
       mov       r11d,[rbp+14C]
M01_L34:
       mov       r9,22B51C002B8
       mov       r9,[r9]
       mov       [rbp+90],r9
       cmp       byte ptr [r9+9D],0
       jne       near ptr M01_L131
M01_L35:
       mov       rbx,[rbp+2C0]
       test      rbx,rbx
       je        near ptr M01_L40
       xor       ecx,ecx
       mov       [rbp+2C0],rcx
       test      byte ptr [7FFF58E77348],1
       je        near ptr M01_L134
M01_L36:
       mov       rcx,22B51C01348
       mov       rax,[rcx]
       mov       [rbp+58],rax
       cmp       [rax],al
       mov       ecx,[rbx+8]
       dec       ecx
       or        ecx,0F
       xor       edx,edx
       lzcnt     edx,ecx
       xor       edx,1F
       add       edx,0FFFFFFFD
       mov       [rbp+124],edx
       mov       rcx,gs:[58]
       mov       rcx,[rcx+48]
       cmp       dword ptr [rcx+238],5
       jle       near ptr M01_L135
       mov       rax,[rbp+58]
       mov       rcx,[rcx+240]
       mov       r9,[rcx+28]
       test      r9,r9
       je        near ptr M01_L135
M01_L37:
       mov       r9,[r9+10]
       test      r9,r9
       je        near ptr M01_L60
M01_L38:
       xor       r11d,r11d
       mov       dword ptr [rbp+11C],1
       mov       edx,[rbp+124]
       cmp       [r9+8],edx
       jbe       short M01_L39
       mov       dword ptr [rbp+120],1
       mov       ecx,10
       shlx      ecx,ecx,edx
       cmp       [rbx+8],ecx
       jne       near ptr M01_L136
       mov       ecx,edx
       shl       rcx,4
       lea       r9,[r9+rcx+10]
       mov       [rbp+50],r9
       mov       rcx,[r9]
       mov       [rbp+48],rcx
       mov       rcx,r9
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       rdx,[rbp+50]
       mov       [rdx+8],ecx
       cmp       qword ptr [rbp+48],0
       jne       near ptr M01_L61
       mov       rax,[rbp+58]
       mov       edx,[rbp+124]
       mov       r11d,[rbp+120]
M01_L39:
       mov       r9,22B51C002B8
       mov       r9,[r9]
       mov       [rbp+60],r9
       cmp       byte ptr [r9+9D],0
       jne       near ptr M01_L146
M01_L40:
       mov       r10d,[rbp+2BC]
       mov       edi,[rbp+0F8]
       cmp       r10d,edi
       jae       near ptr M01_L48
       mov       edx,r15d
       cmp       dword ptr [rbp+308],0
       je        near ptr M01_L47
       mov       r8d,[rbp+304]
       mov       r12d,r8d
       mov       ebx,r15d
       cmp       r12d,r15d
       jge       short M01_L43
       test      r12d,r12d
       jl        near ptr M01_L150
M01_L41:
       mov       ecx,r12d
       movzx     ecx,word ptr [r14+rcx*2]
       cmp       ecx,100
       jge       near ptr M01_L149
       cmp       ecx,100
       jae       near ptr M01_L155
       mov       rax,7FFFB58C6C20
       test      byte ptr [rax+rcx],80
       je        short M01_L43
M01_L42:
       inc       r12d
       cmp       r12d,r15d
       jl        short M01_L41
M01_L43:
       cmp       r15d,r12d
       jle       short M01_L46
M01_L44:
       lea       ecx,[rbx-1]
       cmp       ecx,r15d
       jae       near ptr M01_L155
       lea       ecx,[rbx-1]
       movzx     ecx,word ptr [r14+rcx*2]
       cmp       ecx,100
       jge       near ptr M01_L153
       cmp       ecx,100
       jae       near ptr M01_L155
       mov       rax,7FFFB58C6C20
       test      byte ptr [rax+rcx],80
       je        short M01_L46
M01_L45:
       dec       ebx
       cmp       ebx,r12d
       jg        short M01_L44
M01_L46:
       mov       r14d,r12d
       mov       edx,ebx
       mov       [rbp+304],r14d
M01_L47:
       mov       r8d,[rbp+304]
       cmp       r8d,edx
       setne     al
       movzx     eax,al
       or        eax,[rbp+30C]
       je        short M01_L48
       mov       r10d,[rbp+2BC]
       cmp       r10d,edi
       jae       near ptr M01_L155
       mov       eax,r10d
       mov       rsi,[rbp+30]
       lea       rax,[rsi+rax*8]
       test      r8d,r8d
       jl        near ptr M01_L154
       test      edx,edx
       jl        near ptr M01_L154
       mov       [rax],r8d
       mov       [rax+4],edx
       inc       r10d
       mov       [rbp+2BC],r10d
M01_L48:
       mov       r10d,[rbp+2BC]
       mov       eax,r10d
       mov       r8,8E597F5A9E73
       cmp       [rbp+8],r8
       je        short M01_L49
       call      CORINFO_HELP_FAIL_FAST
M01_L49:
       nop
       vzeroupper
       vmovaps   xmm6,[rbp+360]
       vmovaps   xmm7,[rbp+350]
       vmovaps   xmm8,[rbp+340]
       vmovaps   xmm9,[rbp+330]
       vmovaps   xmm10,[rbp+320]
       vmovaps   xmm11,[rbp+310]
       lea       rsp,[rbp+378]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L50:
       mov       rcx,rax
       call      qword ptr [7FFF58E46610]
       mov       r9,rax
       mov       rax,[rbp+88]
       jmp       near ptr M01_L33
M01_L51:
       mov       r8,[rbp+88]
       mov       rcx,[r8+10]
       mov       r10d,[rbp+150]
       cmp       r10d,[rcx+8]
       jae       near ptr M01_L155
       mov       edx,r10d
       mov       r9,[rcx+rdx*8+10]
       test      r9,r9
       je        near ptr M01_L122
M01_L52:
       mov       rdx,[r9+8]
       mov       [rbp+70],rdx
       test      byte ptr [7FFF58E919D8],1
       je        near ptr M01_L123
M01_L53:
       cmp       byte ptr [7FFF5899B0FC],0
       je        near ptr M01_L124
       call      qword ptr [7FFF58E46658]
       mov       edx,eax
M01_L54:
       test      byte ptr [7FFF58E91868],1
       je        near ptr M01_L126
M01_L55:
       mov       eax,edx
       xor       edx,edx
       div       dword ptr [7FFF5899B0F0]
       mov       eax,edx
       mov       rdx,[rbp+70]
       mov       r8d,[rdx+8]
       mov       [rbp+0C4],r8d
       test      r8d,r8d
       jle       near ptr M01_L130
       mov       [rbp+9C],r8d
M01_L56:
       cmp       eax,r8d
       jae       near ptr M01_L155
       mov       [rbp+138],eax
       mov       ecx,eax
       mov       r9,[rdx+rcx*8+10]
       mov       [rbp+68],r9
       cmp       [r9],r9b
       xor       r11d,r11d
       mov       [rbp+12C],r11d
       mov       rcx,r9
       call      qword ptr [7FFF58D2F9D8]; System.Threading.Monitor.Enter(System.Object)
       mov       rax,[rbp+68]
       mov       rcx,[rax+8]
       mov       r8d,[rax+10]
       mov       [rbp+128],r8d
       cmp       [rcx+8],r8d
       jbe       short M01_L58
       test      r8d,r8d
       je        near ptr M01_L127
M01_L57:
       mov       edx,r8d
       lea       rcx,[rcx+rdx*8+10]
       mov       rdx,[rbp+78]
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rbp+128]
       inc       ecx
       mov       rax,[rbp+68]
       mov       [rax+10],ecx
       mov       dword ptr [rbp+12C],1
M01_L58:
       mov       rcx,rax
       call      qword ptr [7FFF58A56820]; System.Threading.Monitor.Exit(System.Object)
       cmp       dword ptr [rbp+12C],0
       je        near ptr M01_L128
       mov       ecx,1
M01_L59:
       mov       [rbp+148],ecx
       mov       rax,[rbp+88]
       mov       edx,[rbp+150]
       mov       r11d,[rbp+14C]
       jmp       near ptr M01_L34
M01_L60:
       mov       rcx,rax
       call      qword ptr [7FFF58E46610]
       mov       r9,rax
       mov       rax,[rbp+58]
       jmp       near ptr M01_L38
M01_L61:
       mov       r8,[rbp+58]
       mov       rcx,[r8+10]
       mov       r10d,[rbp+124]
       cmp       r10d,[rcx+8]
       jae       near ptr M01_L155
       mov       edx,r10d
       mov       r9,[rcx+rdx*8+10]
       test      r9,r9
       je        near ptr M01_L137
M01_L62:
       mov       rdx,[r9+8]
       mov       [rbp+40],rdx
       test      byte ptr [7FFF58E919D8],1
       je        near ptr M01_L138
M01_L63:
       cmp       byte ptr [7FFF5899B0FC],0
       je        near ptr M01_L139
       call      qword ptr [7FFF58E46658]
       mov       edx,eax
M01_L64:
       test      byte ptr [7FFF58E91868],1
       je        near ptr M01_L141
M01_L65:
       mov       eax,edx
       xor       edx,edx
       div       dword ptr [7FFF5899B0F0]
       mov       eax,edx
       mov       rdx,[rbp+40]
       mov       r8d,[rdx+8]
       mov       [rbp+0C0],r8d
       test      r8d,r8d
       jle       near ptr M01_L145
       mov       [rbp+98],r8d
M01_L66:
       cmp       eax,r8d
       jae       near ptr M01_L155
       mov       [rbp+10C],eax
       mov       ecx,eax
       mov       r9,[rdx+rcx*8+10]
       mov       [rbp+38],r9
       cmp       [r9],r9b
       xor       r11d,r11d
       mov       [rbp+100],r11d
       mov       rcx,r9
       call      qword ptr [7FFF58D2F9D8]; System.Threading.Monitor.Enter(System.Object)
       mov       rax,[rbp+38]
       mov       rcx,[rax+8]
       mov       r8d,[rax+10]
       mov       [rbp+0FC],r8d
       cmp       [rcx+8],r8d
       jbe       short M01_L68
       test      r8d,r8d
       je        near ptr M01_L142
M01_L67:
       movsxd    rdx,r8d
       lea       rcx,[rcx+rdx*8+10]
       mov       rdx,[rbp+48]
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rbp+0FC]
       inc       ecx
       mov       rax,[rbp+38]
       mov       [rax+10],ecx
       mov       dword ptr [rbp+100],1
M01_L68:
       mov       rcx,rax
       call      qword ptr [7FFF58A56820]; System.Threading.Monitor.Exit(System.Object)
       cmp       dword ptr [rbp+100],0
       je        near ptr M01_L143
       mov       ecx,1
M01_L69:
       mov       [rbp+11C],ecx
       mov       rax,[rbp+58]
       mov       edx,[rbp+124]
       mov       r11d,[rbp+120]
       jmp       near ptr M01_L39
M01_L70:
       cmp       dword ptr [rbp+30C],0
       je        near ptr M01_L75
       xor       eax,eax
       mov       rsi,[rbp+30]
       mov       [rsi],rax
       jmp       short M01_L73
M01_L71:
       mov       edx,r15d
       cmp       dword ptr [rbp+308],0
       je        short M01_L72
       mov       [rbp+0D8],r14
       mov       [rbp+0E0],r15d
       lea       rcx,[rbp+0D8]
       mov       r8d,r15d
       xor       edx,edx
       call      qword ptr [7FFF58E442A0]; System.MemoryExtensions.TrimSplitEntry(System.ReadOnlySpan`1<Char>, Int32, Int32)
       mov       [rbp+2B0],rax
       mov       r8d,[rbp+2B0]
       mov       edi,r8d
       mov       edx,[rbp+2B4]
       mov       [rbp+304],edi
M01_L72:
       mov       r8d,[rbp+304]
       cmp       r8d,edx
       setne     al
       movzx     eax,al
       or        eax,[rbp+30C]
       je        short M01_L75
       test      r8d,r8d
       jl        near ptr M01_L154
       test      edx,edx
       jl        near ptr M01_L154
       mov       rsi,[rbp+30]
       mov       [rsi],r8d
       mov       [rsi+4],edx
M01_L73:
       mov       eax,1
       mov       r8,8E597F5A9E73
       cmp       [rbp+8],r8
       je        short M01_L74
       call      CORINFO_HELP_FAIL_FAST
M01_L74:
       nop
       vzeroupper
       vmovaps   xmm6,[rbp+360]
       vmovaps   xmm7,[rbp+350]
       vmovaps   xmm8,[rbp+340]
       vmovaps   xmm9,[rbp+330]
       vmovaps   xmm10,[rbp+320]
       vmovaps   xmm11,[rbp+310]
       lea       rsp,[rbp+378]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L75:
       xor       eax,eax
       mov       r8,8E597F5A9E73
       cmp       [rbp+8],r8
       je        short M01_L76
       call      CORINFO_HELP_FAIL_FAST
M01_L76:
       nop
       vzeroupper
       vmovaps   xmm6,[rbp+360]
       vmovaps   xmm7,[rbp+350]
       vmovaps   xmm8,[rbp+340]
       vmovaps   xmm9,[rbp+330]
       vmovaps   xmm10,[rbp+320]
       vmovaps   xmm11,[rbp+310]
       lea       rsp,[rbp+378]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L77:
       xor       ebx,ebx
       cmp       ebx,r15d
       jge       near ptr M01_L11
M01_L78:
       movzx     ecx,word ptr [r14+rbx*2]
       call      qword ptr [7FFF58E465E0]
       test      eax,eax
       je        short M01_L80
       mov       ecx,[rbp+2E8]
       mov       rdx,[rbp+2F0]
       mov       eax,[rbp+2F8]
       cmp       ecx,eax
       jae       short M01_L79
       mov       eax,ecx
       mov       [rdx+rax*4],ebx
       inc       ecx
       mov       [rbp+2E8],ecx
       jmp       short M01_L80
M01_L79:
       lea       rcx,[rbp+2E0]
       mov       edx,ebx
       call      qword ptr [7FFF58E46250]
M01_L80:
       inc       ebx
       cmp       ebx,r15d
       jl        short M01_L78
       jmp       near ptr M01_L11
M01_L81:
       movzx     edx,word ptr [rax+2]
       jmp       near ptr M01_L01
M01_L82:
       movzx     edx,word ptr [rax+4]
       jmp       near ptr M01_L02
M01_L83:
       mov       [rbp+278],rdx
       jmp       near ptr M01_L07
M01_L84:
       lea       rcx,[rbp+2E0]
       mov       edx,edi
       vmovups   [rbp+200],zmm6
       vmovups   [rbp+1C0],zmm7
       vmovups   [rbp+180],zmm8
       call      qword ptr [7FFF58E46250]
       vmovups   zmm6,[rbp+200]
       vmovups   zmm7,[rbp+1C0]
       vmovups   zmm8,[rbp+180]
       jmp       near ptr M01_L06
M01_L85:
       cmp       qword ptr [rbp+280],20
       jb        near ptr M01_L91
       vpbroadcastw ymm6,r9d
       vpbroadcastw ymm7,r11d
       vpbroadcastw ymm8,ebx
M01_L86:
       vmovups   ymm0,[r14+rdx*2]
       vpcmpeqw  ymm1,ymm0,ymm6
       vpcmpeqw  ymm2,ymm0,ymm7
       vpcmpeqw  ymm0,ymm0,ymm8
       vpternlogd ymm0,ymm2,ymm1,0FE
       vptest    ymm0,ymm0
       je        near ptr M01_L90
       vpmovmskb ecx,ymm0
       and       ecx,55555555
M01_L87:
       mov       [rbp+270],ecx
       tzcnt     ecx,ecx
       shr       ecx,1
       mov       [rbp+278],rdx
       add       ecx,edx
       mov       [rbp+170],ecx
       mov       ecx,[rbp+2E8]
       mov       [rbp+174],ecx
       mov       rcx,[rbp+2F0]
       mov       [rbp+20],rcx
       mov       ecx,[rbp+2F8]
       mov       [rbp+0F0],ecx
       mov       ecx,[rbp+174]
       cmp       ecx,[rbp+0F0]
       jae       short M01_L88
       mov       rdi,[rbp+20]
       mov       esi,[rbp+170]
       mov       [rdi+rcx*4],esi
       mov       ecx,[rbp+174]
       inc       ecx
       mov       [rbp+2E8],ecx
       jmp       short M01_L89
M01_L88:
       lea       rcx,[rbp+2E0]
       mov       edx,[rbp+170]
       vextractf128 xmm9,ymm6,1
       vextractf128 xmm10,ymm7,1
       vextractf128 xmm11,ymm8,1
       call      qword ptr [7FFF58E46250]
       vinsertf128 ymm6,ymm6,xmm9,1
       vinsertf128 ymm7,ymm7,xmm10,1
       vinsertf128 ymm8,ymm8,xmm11,1
M01_L89:
       blsr      ecx,[rbp+270]
       mov       rdx,[rbp+278]
       jne       near ptr M01_L87
M01_L90:
       add       rdx,10
       mov       rax,[rbp+280]
       lea       rcx,[rax-10]
       cmp       rdx,rcx
       jbe       near ptr M01_L86
       mov       rax,[rbp+280]
       jmp       near ptr M01_L08
M01_L91:
       vpbroadcastw xmm6,r9d
       vpbroadcastw xmm7,r11d
       vpbroadcastw xmm8,ebx
M01_L92:
       vmovups   xmm0,[r14+rdx*2]
       vpcmpeqw  xmm1,xmm0,xmm6
       vpcmpeqw  xmm2,xmm0,xmm7
       vpcmpeqw  xmm0,xmm0,xmm8
       vpternlogd xmm0,xmm2,xmm1,0FE
       vptest    xmm0,xmm0
       je        near ptr M01_L96
       vpmovmskb ecx,xmm0
       and       ecx,5555
M01_L93:
       mov       [rbp+274],ecx
       tzcnt     ecx,ecx
       shr       ecx,1
       mov       [rbp+278],rdx
       add       ecx,edx
       mov       [rbp+168],ecx
       mov       ecx,[rbp+2E8]
       mov       [rbp+16C],ecx
       mov       rcx,[rbp+2F0]
       mov       [rbp+18],rcx
       mov       ecx,[rbp+2F8]
       mov       [rbp+0EC],ecx
       mov       ecx,[rbp+16C]
       cmp       ecx,[rbp+0EC]
       jae       short M01_L94
       mov       rdi,[rbp+18]
       mov       esi,[rbp+168]
       mov       [rdi+rcx*4],esi
       mov       ecx,[rbp+16C]
       inc       ecx
       mov       [rbp+2E8],ecx
       jmp       short M01_L95
M01_L94:
       lea       rcx,[rbp+2E0]
       mov       edx,[rbp+168]
       call      qword ptr [7FFF58E46250]
M01_L95:
       blsr      ecx,[rbp+274]
       mov       rdx,[rbp+278]
       jne       near ptr M01_L93
M01_L96:
       add       rdx,8
       mov       rax,[rbp+280]
       lea       rcx,[rax-8]
       cmp       rdx,rcx
       jbe       short M01_L99
       jmp       near ptr M01_L08
M01_L97:
       lea       rcx,[rbp+2E0]
       mov       edx,[rbp+160]
       call      qword ptr [7FFF58E46250]
       mov       rdx,[rbp+278]
       jmp       near ptr M01_L10
M01_L98:
       xor       eax,eax
       cmp       eax,r15d
       jl        short M01_L100
       jmp       near ptr M01_L11
M01_L99:
       jmp       near ptr M01_L92
M01_L100:
       mov       [rbp+0A8],rax
       movzx     ecx,word ptr [r14+rax*2]
       cmp       ecx,r9d
       je        short M01_L101
       cmp       ecx,r11d
       je        short M01_L102
       cmp       ecx,ebx
       jne       short M01_L104
       mov       r11d,[rbp+288]
M01_L101:
       mov       ecx,[rbp+2E8]
       mov       [rbp+15C],ecx
       mov       rdx,[rbp+2F0]
       mov       eax,[rbp+2F8]
       cmp       ecx,eax
       jae       short M01_L103
       mov       eax,ecx
       mov       rcx,[rbp+0A8]
       mov       [rdx+rax*4],ecx
       mov       edx,[rbp+15C]
       inc       edx
       mov       [rbp+2E8],edx
       jmp       short M01_L104
M01_L102:
       mov       r11d,[rbp+288]
       jmp       short M01_L101
M01_L103:
       lea       rcx,[rbp+2E0]
       mov       rdx,[rbp+0A8]
       call      qword ptr [7FFF58E46250]
M01_L104:
       mov       rax,[rbp+0A8]
       inc       eax
       mov       rdx,rax
       cmp       edx,r15d
       mov       rax,rdx
       mov       r9d,[rbp+28C]
       mov       r11d,[rbp+288]
       jl        near ptr M01_L100
       jmp       near ptr M01_L11
M01_L105:
       mov       [rbp+0D8],rax
       mov       [rbp+0E0],ebx
       lea       rdx,[rbp+0D8]
       lea       rcx,[rbp+290]
       call      qword ptr [7FFF58E46268]
       xor       eax,eax
       cmp       eax,r15d
       jge       near ptr M01_L11
M01_L106:
       mov       [rbp+0B0],rax
       movzx     edx,word ptr [r14+rax*2]
       movzx     ecx,dl
       lea       r8,[rbp+290]
       mov       r10d,ecx
       and       r10d,1F
       movzx     r8d,byte ptr [r8+r10]
       sar       ecx,5
       bt        r8d,ecx
       jae       short M01_L107
       mov       ecx,edx
       sar       ecx,8
       movzx     ecx,cl
       lea       r8,[rbp+290]
       mov       r10d,ecx
       and       r10d,1F
       movzx     r8d,byte ptr [r8+r10]
       sar       ecx,5
       bt        r8d,ecx
       jae       short M01_L107
       movsx     rdx,dx
       mov       rcx,[rbp+28]
       mov       r8d,ebx
       call      qword ptr [7FFF58C2FA08]; System.SpanHelpers.NonPackedContainsValueType[[System.Int16, System.Private.CoreLib]](Int16 ByRef, Int16, Int32)
       test      eax,eax
       jne       short M01_L108
M01_L107:
       mov       rax,[rbp+0B0]
       inc       eax
       mov       rcx,rax
       cmp       ecx,r15d
       mov       rax,rcx
       jl        short M01_L106
       jmp       near ptr M01_L11
M01_L108:
       mov       ecx,[rbp+2E8]
       mov       rdx,[rbp+2F0]
       mov       eax,[rbp+2F8]
       cmp       ecx,eax
       jae       short M01_L109
       mov       eax,ecx
       mov       r8,[rbp+0B0]
       mov       [rdx+rax*4],r8d
       inc       ecx
       mov       [rbp+2E8],ecx
       mov       [rbp+0B0],r8
       jmp       short M01_L107
M01_L109:
       mov       r8,[rbp+0B0]
       lea       rcx,[rbp+2E0]
       mov       [rbp+0B0],r8
       mov       edx,r8d
       call      qword ptr [7FFF58E46250]
       jmp       short M01_L107
M01_L110:
       mov       [rbp+0D8],r14
       mov       [rbp+0E0],r15d
       vmovdqu   xmm0,xmmword ptr [rbx]
       vmovdqu   xmmword ptr [rbp+0C8],xmm0
       lea       rcx,[rbp+0D8]
       lea       rdx,[rbp+0C8]
       lea       r8,[rbp+2E0]
       call      qword ptr [7FFF58E461C0]
       mov       ebx,[rbx+8]
       jmp       near ptr M01_L12
M01_L111:
       call      qword ptr [7FFF58C27D50]
       int       3
M01_L112:
       cmp       ecx,[rbp+2D8]
       jae       near ptr M01_L155
       mov       r9,[rbp+2D0]
       mov       ebx,[r9+rcx*4]
       jmp       near ptr M01_L18
M01_L113:
       mov       ecx,r8d
       call      qword ptr [7FFF58E46040]
       test      eax,eax
       jne       near ptr M01_L20
       jmp       near ptr M01_L21
M01_L114:
       mov       ecx,r8d
       call      qword ptr [7FFF58E46040]
       test      eax,eax
       je        near ptr M01_L21
       mov       r11d,[rbp+2B8]
       jmp       near ptr M01_L27
M01_L115:
       mov       [rbp+158],edx
       jmp       near ptr M01_L21
M01_L116:
       mov       ecx,edi
       call      qword ptr [7FFF58E46040]
       test      eax,eax
       jne       near ptr M01_L23
       jmp       near ptr M01_L13
M01_L117:
       mov       [rbp+304],r8d
       mov       [rbp+2BC],r10d
       jmp       near ptr M01_L30
M01_L118:
       mov       r13d,[rbp+30C]
       test      r13d,r13d
       je        near ptr M01_L17
       jmp       near ptr M01_L30
M01_L119:
       mov       rcx,offset MT_System.Buffers.ArrayPool<System.Int32>
       call      qword ptr [7FFF58A55728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M01_L31
M01_L120:
       mov       ecx,5
       call      qword ptr [7FFF58E465F8]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       mov       r9,rax
       mov       rax,[rbp+88]
       jmp       near ptr M01_L32
M01_L121:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       call      qword ptr [7FFF58E46628]
       mov       r15,rax
       mov       ecx,29B
       mov       rdx,7FFF58994000
       call      qword ptr [7FFF58A5F210]
       mov       r8,rax
       mov       rdx,r15
       mov       rcx,rdi
       call      qword ptr [7FFF58D27EE8]
       mov       rcx,rdi
       call      CORINFO_HELP_THROW
       int       3
M01_L122:
       mov       rcx,r8
       mov       edx,r10d
       call      qword ptr [7FFF58E46640]
       mov       r9,rax
       mov       r8,[rbp+88]
       mov       r10d,[rbp+150]
       jmp       near ptr M01_L52
M01_L123:
       mov       rcx,offset MT_System.Threading.ProcessorIdCache
       call      qword ptr [7FFF58A55740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       r8,[rbp+88]
       mov       r10d,[rbp+150]
       jmp       near ptr M01_L53
M01_L124:
       mov       ecx,6
       call      qword ptr [7FFF58E46670]
       mov       eax,[rax+10]
       mov       [rbp+130],eax
       mov       ecx,6
       call      qword ptr [7FFF58E46670]
       mov       edx,[rbp+130]
       lea       ecx,[rdx-1]
       mov       [rax+10],ecx
       movzx     eax,dx
       test      eax,eax
       jne       short M01_L125
       call      qword ptr [7FFF58E46688]
       mov       edx,eax
       jmp       near ptr M01_L54
M01_L125:
       sar       edx,10
       mov       [rbp+134],edx
       mov       edx,[rbp+134]
       jmp       near ptr M01_L54
M01_L126:
       mov       [rbp+134],edx
       mov       rcx,offset MT_System.Buffers.SharedArrayPoolStatics
       call      qword ptr [7FFF58A55740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       edx,[rbp+134]
       jmp       near ptr M01_L55
M01_L127:
       xor       edx,edx
       mov       [rax+14],edx
       jmp       near ptr M01_L57
M01_L128:
       mov       eax,[rbp+138]
       inc       eax
       mov       ecx,eax
       mov       r8d,[rbp+0C4]
       cmp       r8d,ecx
       jne       short M01_L129
       xor       ecx,ecx
M01_L129:
       mov       r10d,[rbp+9C]
       dec       r10d
       mov       [rbp+9C],r10d
       mov       eax,ecx
       mov       rdx,[rbp+70]
       jne       near ptr M01_L56
M01_L130:
       xor       ecx,ecx
       jmp       near ptr M01_L59
M01_L131:
       cmp       dword ptr [rbx+8],0
       mov       [rbp+14C],r11d
       je        near ptr M01_L35
       mov       rcx,rbx
       call      qword ptr [7FFF58E466A0]
       mov       [rbp+144],eax
       mov       edx,[rbx+8]
       mov       [rbp+140],edx
       mov       rcx,[rbp+88]
       call      qword ptr [7FFF58E466A0]
       mov       [rsp+20],eax
       mov       rcx,[rbp+90]
       mov       r8d,[rbp+144]
       mov       r9d,[rbp+140]
       mov       edx,3
       call      qword ptr [7FFF58E466B8]
       mov       eax,[rbp+14C]
       test      [rbp+148],eax
       jne       near ptr M01_L35
       mov       rcx,rbx
       call      qword ptr [7FFF58E466A0]
       mov       [rbp+13C],eax
       mov       ebx,[rbx+8]
       mov       rcx,[rbp+88]
       call      qword ptr [7FFF58E466A0]
       mov       r9d,eax
       cmp       dword ptr [rbp+14C],0
       jne       short M01_L132
       mov       ecx,0FFFFFFFF
       mov       edx,1
       jmp       short M01_L133
M01_L132:
       mov       ecx,[rbp+150]
       xor       edx,edx
M01_L133:
       mov       [rsp+20],ecx
       mov       [rsp+28],edx
       mov       rcx,[rbp+90]
       mov       edx,[rbp+13C]
       mov       r8d,ebx
       call      qword ptr [7FFF58E466D0]
       jmp       near ptr M01_L35
M01_L134:
       mov       rcx,offset MT_System.Buffers.ArrayPool<System.Int32>
       call      qword ptr [7FFF58A55728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M01_L36
M01_L135:
       mov       ecx,5
       call      qword ptr [7FFF58E465F8]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       mov       r9,rax
       mov       rax,[rbp+58]
       jmp       near ptr M01_L37
M01_L136:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       call      qword ptr [7FFF58E46628]
       mov       r15,rax
       mov       ecx,29B
       mov       rdx,7FFF58994000
       call      qword ptr [7FFF58A5F210]
       mov       r8,rax
       mov       rdx,r15
       mov       rcx,rdi
       call      qword ptr [7FFF58D27EE8]
       mov       rcx,rdi
       call      CORINFO_HELP_THROW
       int       3
M01_L137:
       mov       rcx,r8
       mov       edx,r10d
       call      qword ptr [7FFF58E46640]
       mov       r9,rax
       mov       r8,[rbp+58]
       mov       r10d,[rbp+124]
       jmp       near ptr M01_L62
M01_L138:
       mov       rcx,offset MT_System.Threading.ProcessorIdCache
       call      qword ptr [7FFF58A55740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       r8,[rbp+58]
       mov       r10d,[rbp+124]
       jmp       near ptr M01_L63
M01_L139:
       mov       ecx,6
       call      qword ptr [7FFF58E46670]
       mov       eax,[rax+10]
       mov       [rbp+104],eax
       mov       ecx,6
       call      qword ptr [7FFF58E46670]
       mov       edx,[rbp+104]
       lea       ecx,[rdx-1]
       mov       [rax+10],ecx
       movzx     eax,dx
       test      eax,eax
       jne       short M01_L140
       call      qword ptr [7FFF58E46688]
       mov       edx,eax
       jmp       near ptr M01_L64
M01_L140:
       sar       edx,10
       mov       [rbp+108],edx
       mov       edx,[rbp+108]
       jmp       near ptr M01_L64
M01_L141:
       mov       [rbp+108],edx
       mov       rcx,offset MT_System.Buffers.SharedArrayPoolStatics
       call      qword ptr [7FFF58A55740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       edx,[rbp+108]
       jmp       near ptr M01_L65
M01_L142:
       xor       edx,edx
       mov       [rax+14],edx
       jmp       near ptr M01_L67
M01_L143:
       mov       eax,[rbp+10C]
       inc       eax
       mov       ecx,eax
       mov       r8d,[rbp+0C0]
       cmp       r8d,ecx
       jne       short M01_L144
       xor       ecx,ecx
M01_L144:
       mov       r10d,[rbp+98]
       dec       r10d
       mov       [rbp+98],r10d
       mov       eax,ecx
       mov       rdx,[rbp+40]
       jne       near ptr M01_L66
M01_L145:
       xor       ecx,ecx
       jmp       near ptr M01_L69
M01_L146:
       cmp       dword ptr [rbx+8],0
       mov       [rbp+120],r11d
       je        near ptr M01_L40
       mov       rcx,rbx
       call      qword ptr [7FFF58E466A0]
       mov       [rbp+118],eax
       mov       edx,[rbx+8]
       mov       [rbp+114],edx
       mov       rcx,[rbp+58]
       call      qword ptr [7FFF58E466A0]
       mov       [rsp+20],eax
       mov       rcx,[rbp+60]
       mov       r8d,[rbp+118]
       mov       r9d,[rbp+114]
       mov       edx,3
       call      qword ptr [7FFF58E466B8]
       mov       eax,[rbp+120]
       test      [rbp+11C],eax
       jne       near ptr M01_L40
       mov       rcx,rbx
       call      qword ptr [7FFF58E466A0]
       mov       [rbp+110],eax
       mov       ebx,[rbx+8]
       mov       rcx,[rbp+58]
       call      qword ptr [7FFF58E466A0]
       mov       r9d,eax
       cmp       dword ptr [rbp+120],0
       jne       short M01_L147
       mov       ecx,0FFFFFFFF
       mov       edx,1
       jmp       short M01_L148
M01_L147:
       mov       ecx,[rbp+124]
       xor       edx,edx
M01_L148:
       mov       [rsp+20],ecx
       mov       [rsp+28],edx
       mov       rcx,[rbp+60]
       mov       edx,[rbp+110]
       mov       r8d,ebx
       call      qword ptr [7FFF58E466D0]
       jmp       near ptr M01_L40
M01_L149:
       call      qword ptr [7FFF58E46040]
       test      eax,eax
       jne       near ptr M01_L42
       jmp       near ptr M01_L43
M01_L150:
       cmp       r12d,ebx
       jae       short M01_L155
       mov       ecx,r12d
       movzx     ecx,word ptr [r14+rcx*2]
       cmp       ecx,100
       jl        short M01_L151
       call      qword ptr [7FFF58E46040]
       test      eax,eax
       jne       short M01_L152
       jmp       near ptr M01_L43
M01_L151:
       cmp       ecx,100
       jae       short M01_L155
       mov       ecx,ecx
       mov       rax,7FFFB58C6C20
       test      byte ptr [rax+rcx],80
       je        near ptr M01_L43
M01_L152:
       inc       r12d
       cmp       r12d,r15d
       jge       near ptr M01_L43
       jmp       short M01_L150
M01_L153:
       call      qword ptr [7FFF58E46040]
       test      eax,eax
       jne       near ptr M01_L45
       jmp       near ptr M01_L46
M01_L154:
       call      qword ptr [7FFF58E461D8]
       int       3
M01_L155:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 6257
```
```assembly
; System.Threading.Monitor.Enter(System.Object)
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       test      rbx,rbx
       je        short M02_L01
       mov       rcx,rbx
       call      qword ptr [7FFFB6551BE0]
       test      eax,eax
       je        short M02_L00
       add       rsp,20
       pop       rbx
       ret
M02_L00:
       mov       rcx,rbx
       lea       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       add       rsp,20
       pop       rbx
       jmp       qword ptr [rax]
M02_L01:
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
       je        short M03_L00
       mov       rcx,rbx
       call      00007FFFB86CDE90
       test      eax,eax
       jne       short M03_L01
       add       rsp,20
       pop       rbx
       ret
M03_L00:
       xor       ecx,ecx
       call      qword ptr [7FFF58E46880]
       int       3
M03_L01:
       mov       ecx,eax
       mov       rdx,rbx
       add       rsp,20
       pop       rbx
       jmp       qword ptr [7FFF58E46898]
; Total bytes of code 56
```
```assembly
; System.MemoryExtensions.TrimSplitEntry(System.ReadOnlySpan`1<Char>, Int32, Int32)
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,20
       mov       ebx,edx
       mov       esi,r8d
       mov       rdi,[rcx]
       mov       ebp,[rcx+8]
       cmp       ebx,esi
       jge       short M04_L02
       mov       ecx,ebx
       or        ecx,esi
       jl        short M04_L06
       cmp       esi,ebp
       jg        short M04_L06
M04_L00:
       mov       ecx,ebx
       movzx     ecx,word ptr [rdi+rcx*2]
       cmp       ecx,100
       jge       near ptr M04_L08
       mov       rax,7FFFB58C6C20
       test      byte ptr [rax+rcx],80
       je        short M04_L02
M04_L01:
       inc       ebx
       cmp       ebx,esi
       jl        short M04_L00
M04_L02:
       cmp       esi,ebx
       jle       short M04_L05
M04_L03:
       lea       r14d,[rsi-1]
       cmp       r14d,ebp
       jae       near ptr M04_L11
       mov       ecx,r14d
       movzx     ecx,word ptr [rdi+rcx*2]
       cmp       ecx,100
       jge       short M04_L10
       mov       rax,7FFFB58C6C20
       test      byte ptr [rax+rcx],80
       je        short M04_L05
M04_L04:
       mov       esi,r14d
       cmp       esi,ebx
       jg        short M04_L03
M04_L05:
       mov       eax,esi
       shl       rax,20
       mov       ecx,ebx
       or        rax,rcx
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M04_L06:
       cmp       ebx,ebp
       jae       short M04_L11
       mov       ecx,ebx
       movzx     ecx,word ptr [rdi+rcx*2]
       cmp       ecx,100
       jge       short M04_L09
       mov       rax,7FFFB58C6C20
       test      byte ptr [rax+rcx],80
       je        short M04_L02
M04_L07:
       inc       ebx
       cmp       ebx,esi
       jge       short M04_L02
       jmp       short M04_L06
M04_L08:
       call      qword ptr [7FFF58E46040]
       test      eax,eax
       jne       near ptr M04_L01
       jmp       near ptr M04_L02
M04_L09:
       call      qword ptr [7FFF58E46040]
       test      eax,eax
       jne       short M04_L07
       jmp       near ptr M04_L02
M04_L10:
       call      qword ptr [7FFF58E46040]
       test      eax,eax
       jne       short M04_L04
       jmp       short M04_L05
M04_L11:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 246
```
```assembly
; System.SpanHelpers.NonPackedContainsValueType[[System.Int16, System.Private.CoreLib]](Int16 ByRef, Int16, Int32)
       cmp       r8d,8
       jl        short M05_L02
       movsx     rdx,dx
       movd      xmm0,edx
       punpcklwd xmm0,xmm0
       pshufd    xmm0,xmm0,0
       lea       eax,[r8-8]
       lea       rax,[rcx+rax*2]
       movups    xmm1,[rcx]
       pcmpeqw   xmm1,xmm0
       ptest     xmm1,xmm1
       jne       short M05_L04
M05_L00:
       add       rcx,10
       cmp       rcx,rax
       jbe       near ptr M05_L09
       mov       r8d,r8d
       test      r8b,7
       je        short M05_L01
       movups    xmm1,[rax]
       pcmpeqw   xmm0,xmm1
       ptest     xmm0,xmm0
       jne       short M05_L04
M05_L01:
       xor       eax,eax
       ret
M05_L02:
       xor       eax,eax
       cmp       r8d,8
       jge       short M05_L07
M05_L03:
       cmp       r8d,4
       jl        short M05_L05
       add       r8d,0FFFFFFFC
       movsx     r10,word ptr [rcx+rax*2]
       movsx     r9,dx
       cmp       r10d,r9d
       je        short M05_L04
       movsx     r10,word ptr [rcx+rax*2+2]
       movsx     r9,dx
       cmp       r10d,r9d
       je        short M05_L04
       movsx     r10,word ptr [rcx+rax*2+4]
       movsx     r9,dx
       cmp       r10d,r9d
       je        short M05_L04
       movsx     r10,word ptr [rcx+rax*2+6]
       movsx     r9,dx
       cmp       r10d,r9d
       jne       near ptr M05_L08
M05_L04:
       mov       eax,1
       ret
M05_L05:
       test      r8d,r8d
       jle       short M05_L01
       add       rax,rax
M05_L06:
       dec       r8d
       movsx     r10,word ptr [rcx+rax]
       movsx     r9,dx
       cmp       r10d,r9d
       je        short M05_L04
       add       rax,2
       test      r8d,r8d
       jg        short M05_L06
       jmp       short M05_L01
M05_L07:
       add       r8d,0FFFFFFF8
       movsx     r10,word ptr [rcx+rax*2]
       movsx     r9,dx
       cmp       r10d,r9d
       je        short M05_L04
       movsx     r10,word ptr [rcx+rax*2+2]
       movsx     r9,dx
       cmp       r10d,r9d
       je        short M05_L04
       movsx     r10,word ptr [rcx+rax*2+4]
       movsx     r9,dx
       cmp       r10d,r9d
       je        short M05_L04
       movsx     r10,word ptr [rcx+rax*2+6]
       movsx     r9,dx
       cmp       r10d,r9d
       je        short M05_L04
       movsx     r10,word ptr [rcx+rax*2+8]
       movsx     r9,dx
       cmp       r10d,r9d
       je        short M05_L04
       movsx     r10,word ptr [rcx+rax*2+0A]
       movsx     r9,dx
       cmp       r10d,r9d
       je        near ptr M05_L04
       movsx     r10,word ptr [rcx+rax*2+0C]
       movsx     r9,dx
       cmp       r10d,r9d
       je        near ptr M05_L04
       movsx     r10,word ptr [rcx+rax*2+0E]
       movsx     r9,dx
       cmp       r10d,r9d
       je        near ptr M05_L04
       add       rax,8
       cmp       r8d,8
       jge       near ptr M05_L07
       jmp       near ptr M05_L03
M05_L08:
       add       rax,4
       jmp       near ptr M05_L05
M05_L09:
       movups    xmm1,[rcx]
       pcmpeqw   xmm1,xmm0
       ptest     xmm1,xmm1
       jne       near ptr M05_L04
       jmp       near ptr M05_L00
; Total bytes of code 393
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rcx,[rbx+20]
       mov       rsi,[rcx-18]
       mov       rcx,rsi
       test      cl,1
       jne       short M06_L00
       mov       rcx,7FFF58E9C5BC
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M06_L00:
       mov       rcx,7FFF58E9C5B8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFF58A55C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 80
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
       jne       short M07_L01
       cmp       [rax],ecx
       jle       short M07_L03
       mov       rax,[rax+8]
       cmp       [rax],al
       add       edx,0FFFFFFFE
       movsxd    rcx,edx
       mov       rax,[rax+rcx*8+10]
       test      rax,rax
       je        short M07_L03
M07_L00:
       add       rsp,20
       pop       rbx
       ret
M07_L01:
       mov       ecx,ebx
       sar       ecx,18
       cmp       ecx,2
       jne       short M07_L02
       movsxd    rcx,edx
       add       rax,rcx
       jmp       short M07_L00
M07_L02:
       cmp       [rax+4],edx
       jle       short M07_L03
       mov       rcx,[rax+10]
       movsxd    rax,edx
       mov       rcx,[rcx+rax*8]
       test      rcx,rcx
       je        short M07_L03
       mov       rax,[rcx]
       test      rax,rax
       je        short M07_L03
       jmp       short M07_L00
M07_L03:
       mov       ecx,ebx
       lea       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       add       rsp,20
       pop       rbx
       jmp       qword ptr [rax]
; Total bytes of code 130
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rcx,[rbx+20]
       mov       rsi,[rcx-10]
       mov       rcx,rsi
       test      cl,1
       jne       short M08_L00
       mov       rcx,7FFF58E9FB44
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M08_L00:
       mov       rcx,7FFF58E9FB40
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFF58C2E820]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 80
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
       je        short M09_L00
       mov       rcx,rsi
       cmp       [r8],rcx
       je        short M09_L00
       mov       rdx,rax
       call      qword ptr [7FFFB6539090]; Precode of System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       mov       r8,rax
M09_L00:
       mov       rax,r8
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 88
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

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.StringViewExtensionsBenchmarks.Utf8_ToLowerInvariant_Ascii()
;         => ReadOnlyUtf8StringView.FromUtf8Span(_utf8AsciiA).ToLowerInvariant(_destBytes);
;            ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       sub       rsp,48
       xor       eax,eax
       mov       [rsp+28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rsp+30],xmm4
       mov       [rsp+40],rax
       mov       rdx,[rcx+28]
       test      rdx,rdx
       je        short M00_L02
       lea       r8,[rdx+10]
       mov       edx,[rdx+8]
M00_L00:
       mov       rcx,[rcx+0A8]
       test      rcx,rcx
       je        short M00_L03
       lea       r9,[rcx+10]
       mov       ecx,[rcx+8]
M00_L01:
       mov       [rsp+38],r8
       mov       [rsp+40],edx
       mov       [rsp+28],r9
       mov       [rsp+30],ecx
       mov       dword ptr [rsp+20],1
       lea       rcx,[rsp+38]
       lea       rdx,[rsp+28]
       mov       r8,1B6BE400180
       mov       r8,[r8]
       xor       r9d,r9d
       call      qword ptr [7FFF58E14120]; SharpFFI.Primitives.Utf8.Utf8StringViewExtensions.ChangeCaseCore(System.ReadOnlySpan`1<Byte>, System.Span`1<Byte>, System.Globalization.CultureInfo, Boolean, Boolean)
       nop
       add       rsp,48
       ret
M00_L02:
       xor       r8d,r8d
       xor       edx,edx
       jmp       short M00_L00
M00_L03:
       xor       r9d,r9d
       xor       ecx,ecx
       jmp       short M00_L01
; Total bytes of code 139
```
```assembly
; SharpFFI.Primitives.Utf8.Utf8StringViewExtensions.ChangeCaseCore(System.ReadOnlySpan`1<Byte>, System.Span`1<Byte>, System.Globalization.CultureInfo, Boolean, Boolean)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0B8
       lea       rbp,[rsp+20]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu32 [rbp+20],zmm4
       vmovdqu32 [rbp+50],zmm4
       xor       eax,eax
       mov       [rbp+90],rax
       mov       rax,7DE7649A15AA
       mov       [rbp+8],rax
       mov       rbx,r8
       mov       esi,r9d
       mov       rdi,[rdx]
       mov       r14d,[rdx+8]
       mov       r15,[rcx]
       mov       r13d,[rcx+8]
;         if (source.IsEmpty)
;         ^^^^^^^^^^^^^^^^^^^
       test      r13d,r13d
       je        near ptr M01_L34
;         var canUseAsciiFastPath = invariant ||
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             (Rune.ToUpper(new Rune('i'), culture) == new Rune('I') &&
;                                                                      
;              Rune.ToLower(new Rune('I'), culture) == new Rune('i'));
;                                                                     
       movzx     r12d,byte ptr [rbp+100]
       test      r12d,r12d
       jne       short M01_L00
       test      rbx,rbx
       je        near ptr M01_L37
       mov       rcx,rbx
       mov       rax,[rbx]
       mov       rax,[rax+48]
       call      qword ptr [rax+38]
       mov       rdx,rax
       mov       ecx,69
       mov       r8d,1
       call      qword ptr [7FFF58E145B8]
       cmp       eax,49
       jne       near ptr M01_L10
       mov       rcx,rbx
       mov       rax,[rbx]
       mov       rax,[rax+48]
       call      qword ptr [rax+38]
       mov       rdx,rax
       mov       ecx,49
       xor       r8d,r8d
       call      qword ptr [7FFF58E145B8]
       cmp       eax,69
       jne       near ptr M01_L10
;         if (canUseAsciiFastPath && Ascii.IsValid(source))
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
M01_L00:
       mov       rcx,r15
       mov       edx,r13d
       call      qword ptr [7FFF58E14210]; System.Text.Ascii.IsValidCore[[System.Byte, System.Private.CoreLib]](Byte ByRef, Int32)
       test      eax,eax
       je        near ptr M01_L10
;             if (destination.Length < source.Length)
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       cmp       r14d,r13d
       jl        near ptr M01_L06
;             if (source.Overlaps(destination, out var elementOffset))
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       [rbp+40],r15
       mov       [rbp+48],r13d
       mov       [rbp+30],rdi
       mov       [rbp+38],r14d
       lea       rcx,[rbp+40]
       lea       rdx,[rbp+30]
       lea       r8,[rbp+90]
       call      qword ptr [7FFF58E141C8]; System.MemoryExtensions.Overlaps[[System.Byte, System.Private.CoreLib]](System.ReadOnlySpan`1<Byte>, System.ReadOnlySpan`1<Byte>, Int32 ByRef)
       test      eax,eax
       je        short M01_L04
;                 if (elementOffset != 0)
;                 ^^^^^^^^^^^^^^^^^^^^^^^
       cmp       dword ptr [rbp+90],0
       je        short M01_L01
;                     source.CopyTo(destination);
;                     ^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       r8d,r13d
       mov       rcx,rdi
       mov       rdx,r15
       call      qword ptr [7FFF58A25818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
;                 if (toUpper)
;                 ^^^^^^^^^^^^
M01_L01:
       test      sil,sil
       je        short M01_L03
       mov       [rbp+60],rdi
       mov       rdx,rdi
       mov       r8d,r13d
       mov       rcx,rdx
       call      qword ptr [7FFF58E14330]
       xor       r8d,r8d
       mov       [rbp+60],r8
;                 return source.Length;
;                 ^^^^^^^^^^^^^^^^^^^^^
M01_L02:
       mov       eax,r13d
       jmp       near ptr M01_L32
M01_L03:
       mov       [rbp+58],rdi
       mov       rdx,rdi
       mov       r8d,r13d
       mov       rcx,rdx
       call      qword ptr [7FFF58E14420]; System.Text.Ascii.ChangeCase[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib],[System.Text.Ascii+ToLowerConversion, System.Private.CoreLib]](Byte*, Byte*, UIntPtr)
       xor       ecx,ecx
       mov       [rbp+58],rcx
       jmp       short M01_L02
;             var status = toUpper
;             ^^^^^^^^^^^^^^^^^^^^
;                 ? Ascii.ToUpper(source, destination, out var written)
;                                                                      
;                 : Ascii.ToLower(source, destination, out written);
;                                                                   
M01_L04:
       test      sil,sil
       jne       short M01_L08
       mov       [rbp+40],r15
       mov       [rbp+48],r13d
       mov       [rbp+20],rdi
       mov       [rbp+28],r14d
       lea       rcx,[rbp+40]
       lea       rdx,[rbp+20]
       lea       r8,[rbp+88]
       call      qword ptr [7FFF58E14438]; System.Text.Ascii.ChangeCase[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib],[System.Text.Ascii+ToLowerConversion, System.Private.CoreLib]](System.ReadOnlySpan`1<Byte>, System.Span`1<Byte>, Int32 ByRef)
M01_L05:
       test      eax,eax
       je        short M01_L09
M01_L06:
       mov       eax,0FFFFFFFF
       mov       r8,7DE7649A15AA
       cmp       [rbp+8],r8
       je        short M01_L07
       call      CORINFO_HELP_FAIL_FAST
M01_L07:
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
M01_L08:
       mov       [rbp+40],r15
       mov       [rbp+48],r13d
       mov       [rbp+20],rdi
       mov       [rbp+28],r14d
       lea       rcx,[rbp+40]
       lea       rdx,[rbp+20]
       lea       r8,[rbp+88]
       call      qword ptr [7FFF58E14480]
       jmp       short M01_L05
;             return status == OperationStatus.Done ? written : -1;
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
M01_L09:
       mov       eax,[rbp+88]
       jmp       near ptr M01_L32
;         byte[]? rented = null;
;         ^^^^^^^^^^^^^^^^^^^^^^
M01_L10:
       xor       ecx,ecx
       mov       [rbp+18],rcx
;         scoped var input = source;
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,r15
;         var stackCopy = source.Overlaps(destination) && source.Length <= 256
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             ? stackalloc byte[256]
;                                   
;             : default;
;                       
       test      r14d,r14d
       je        short M01_L12
       mov       rcx,rdi
       sub       rcx,rax
       mov       edx,r13d
       cmp       rcx,rdx
       jb        near ptr M01_L38
       mov       edx,r14d
       neg       rdx
       cmp       rdx,rcx
       jae       short M01_L12
       cmp       r13d,100
       jg        short M01_L12
M01_L11:
       test      [rsp],esp
       sub       rsp,100
       lea       rcx,[rsp+20]
       vxorps    ymm0,ymm0,ymm0
       vmovdqu32 [rcx],zmm0
       vmovdqu32 [rcx+40],zmm0
       vmovdqu32 [rcx+80],zmm0
       vmovdqu32 [rcx+0C0],zmm0
       mov       rdx,rcx
       mov       r8d,100
       jmp       short M01_L13
M01_L12:
       xor       edx,edx
       xor       r8d,r8d
;         if (source.Overlaps(destination))
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       test      r14d,r14d
       je        near ptr M01_L39
M01_L13:
       mov       rcx,rdi
       sub       rcx,rax
       mov       r10d,r13d
       cmp       rcx,r10
       jb        short M01_L14
       mov       r10d,r14d
       neg       r10
       cmp       r10,rcx
       jae       short M01_L17
;             var copySlice = !stackCopy.IsEmpty
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;                 ? stackCopy[..source.Length]
;                                             
;                 : (rented = ArrayPool<byte>.Shared.Rent(source.Length)).AsSpan(0, source.Length);
;                                                                                                  
M01_L14:
       test      r8d,r8d
       jne       near ptr M01_L36
       test      byte ptr [7FFF58E08AC8],1
       je        near ptr M01_L40
M01_L15:
       mov       rcx,1B6BE401348
       mov       rcx,[rcx]
       mov       edx,r13d
       cmp       [rcx],ecx
       call      qword ptr [7FFF58E25908]
       mov       [rbp+18],rax
       test      rax,rax
       je        near ptr M01_L41
       cmp       [rax+8],r13d
       jl        near ptr M01_L41
       add       rax,10
;             source.CopyTo(copySlice);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^
M01_L16:
       mov       r8d,r13d
       mov       [rbp+10],rax
       mov       rcx,rax
       mov       rdx,r15
       call      qword ptr [7FFF58A25818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
;             input = copySlice;
;             ^^^^^^^^^^^^^^^^^^
       mov       r15,[rbp+10]
       mov       rax,r15
;             var remaining = input;
;             ^^^^^^^^^^^^^^^^^^^^^^
M01_L17:
       mov       r15,rax
;             var totalWritten = 0;
;             ^^^^^^^^^^^^^^^^^^^^^
       xor       eax,eax
       mov       [rbp+84],eax
;             while (!remaining.IsEmpty)
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^
       test      r13d,r13d
       jne       near ptr M01_L24
       mov       eax,[rbp+84]
;             return totalWritten;
;             ^^^^^^^^^^^^^^^^^^^^
M01_L18:
       mov       ebx,eax
       jmp       near ptr M01_L29
;                     var converted = invariant
;                     ^^^^^^^^^^^^^^^^^^^^^^^^^
;                         ? (toUpper ? Rune.ToUpperInvariant(rune) : Rune.ToLowerInvariant(rune))
;                                                                                                
;                         : (toUpper ? Rune.ToUpper(rune, culture) : Rune.ToLower(rune, culture));
;                                                                                                 
M01_L19:
       mov       eax,[rbp+78]
       mov       [rbp+50],eax
       test      rbx,rbx
       je        near ptr M01_L27
       mov       rcx,rbx
       mov       rdx,[rbx]
       mov       rdx,[rdx+48]
       call      qword ptr [rdx+38]
       mov       rdx,rax
       mov       ecx,[rbp+50]
       mov       r8d,1
       call      qword ptr [7FFF58E145B8]
       mov       ecx,eax
       jmp       near ptr M01_L25
M01_L20:
       test      sil,sil
       jne       short M01_L21
       mov       ecx,[rbp+78]
       call      qword ptr [7FFF58E145E8]
       mov       ecx,eax
       jmp       near ptr M01_L25
M01_L21:
       mov       ecx,[rbp+78]
       call      qword ptr [7FFF58E14600]
       mov       ecx,eax
       jmp       near ptr M01_L25
;                     if (!remaining[..consumed].TryCopyTo(destination[totalWritten..]))
;                     ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
M01_L22:
       mov       r8d,[rbp+70]
       cmp       r8d,r13d
       ja        near ptr M01_L28
       mov       eax,[rbp+84]
       cmp       eax,r14d
       ja        near ptr M01_L28
       mov       ecx,eax
       add       rcx,rdi
       mov       [rbp+84],eax
       mov       edx,r14d
       sub       edx,eax
       cmp       r8d,edx
       ja        near ptr M01_L26
       mov       r8d,r8d
       mov       rdx,r15
       call      qword ptr [7FFF58A25818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
;                     totalWritten += consumed;
;                     ^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       eax,[rbp+84]
       add       eax,[rbp+70]
;                 remaining = remaining[consumed..];
;                 ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
M01_L23:
       mov       ecx,[rbp+70]
       cmp       ecx,r13d
       ja        near ptr M01_L28
       mov       edx,ecx
       add       r15,rdx
       sub       r13d,ecx
       je        near ptr M01_L18
       mov       [rbp+84],eax
;                 var status = Rune.DecodeFromUtf8(remaining, out var rune, out var consumed);
;                 ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
M01_L24:
       mov       [rbp+40],r15
       mov       [rbp+48],r13d
       lea       rcx,[rbp+40]
       lea       rdx,[rbp+78]
       lea       r8,[rbp+70]
       call      qword ptr [7FFF58E145D0]
       test      eax,eax
       jne       near ptr M01_L22
       test      r12d,r12d
       jne       near ptr M01_L20
       test      sil,sil
       jne       near ptr M01_L19
       mov       eax,[rbp+78]
       mov       [rbp+54],eax
       test      rbx,rbx
       je        short M01_L27
       mov       rcx,rbx
       mov       rdx,[rbx]
       mov       rdx,[rdx+48]
       call      qword ptr [rdx+38]
       mov       rdx,rax
       mov       ecx,[rbp+54]
       xor       r8d,r8d
       call      qword ptr [7FFF58E145B8]
       mov       ecx,eax
;                     if (!converted.TryEncodeToUtf8(destination[totalWritten..], out var encoded))
;                     ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
M01_L25:
       mov       eax,[rbp+84]
       cmp       eax,r14d
       ja        short M01_L28
       mov       edx,eax
       add       rdx,rdi
       mov       [rbp+84],eax
       mov       r8d,r14d
       sub       r8d,eax
       mov       [rbp+20],rdx
       mov       [rbp+28],r8d
       lea       rdx,[rbp+20]
       lea       r8,[rbp+68]
       call      qword ptr [7FFF58E14618]
       test      eax,eax
       je        short M01_L26
;                     totalWritten += encoded;
;                     ^^^^^^^^^^^^^^^^^^^^^^^^
       mov       eax,[rbp+84]
       add       eax,[rbp+68]
       jmp       near ptr M01_L23
;                         return -1;
;                         ^^^^^^^^^^
M01_L26:
       mov       ebx,0FFFFFFFF
       jmp       short M01_L29
M01_L27:
       mov       ecx,24
       call      qword ptr [7FFF58A2FD38]
       int       3
M01_L28:
       call      qword ptr [7FFF58BF7D50]
       int       3
;             if (rented is not null)
;             ^^^^^^^^^^^^^^^^^^^^^^^
M01_L29:
       cmp       qword ptr [rbp+18],0
       je        short M01_L31
;                 ArrayPool<byte>.Shared.Return(rented);
;                 ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       test      byte ptr [7FFF58E08AC8],1
       je        near ptr M01_L42
M01_L30:
       mov       rcx,1B6BE401348
       mov       rcx,[rcx]
       mov       rdx,[rbp+18]
       xor       r8d,r8d
       cmp       [rcx],ecx
       call      qword ptr [7FFF58E25910]
;     }
;     ^
M01_L31:
       mov       eax,ebx
M01_L32:
       mov       r8,7DE7649A15AA
       cmp       [rbp+8],r8
       je        short M01_L33
       call      CORINFO_HELP_FAIL_FAST
M01_L33:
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
M01_L34:
       xor       eax,eax
       mov       r8,7DE7649A15AA
       cmp       [rbp+8],r8
       je        short M01_L35
       call      CORINFO_HELP_FAIL_FAST
M01_L35:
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
M01_L36:
       cmp       r13d,r8d
       jg        short M01_L41
       mov       rax,rdx
       jmp       near ptr M01_L16
M01_L37:
       mov       ecx,24
       call      qword ptr [7FFF58A2FD38]
       int       3
M01_L38:
       cmp       r13d,100
       jg        near ptr M01_L12
       jmp       near ptr M01_L11
M01_L39:
       xor       ecx,ecx
       je        near ptr M01_L17
       jmp       near ptr M01_L14
M01_L40:
       mov       rcx,offset MT_System.Buffers.ArrayPool<System.Byte>
       call      qword ptr [7FFF58A25728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M01_L15
M01_L41:
       call      qword ptr [7FFF58BF7D50]
       int       3
M01_L42:
       mov       rcx,offset MT_System.Buffers.ArrayPool<System.Byte>
       call      qword ptr [7FFF58A25728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M01_L30
       sub       rsp,28
       cmp       qword ptr [rbp+18],0
       je        short M01_L44
       test      byte ptr [7FFF58E08AC8],1
       jne       short M01_L43
       mov       rcx,offset MT_System.Buffers.ArrayPool<System.Byte>
       call      qword ptr [7FFF58A25728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
M01_L43:
       mov       rcx,1B6BE401348
       mov       rcx,[rcx]
       mov       rdx,[rbp+18]
       xor       r8d,r8d
       cmp       [rcx],ecx
       call      qword ptr [7FFF58E25910]
;         }
;         ^
M01_L44:
       nop
       add       rsp,28
       ret
; Total bytes of code 1480
```
```assembly
; System.Text.Ascii.IsValidCore[[System.Byte, System.Private.CoreLib]](Byte ByRef, Int32)
       cmp       edx,10
       jl        short M02_L02
       mov       eax,edx
       add       rax,rcx
       cmp       edx,20
       jle       near ptr M02_L07
       cmp       edx,40
       jle       near ptr M02_L08
       cmp       edx,80
       jg        near ptr M02_L09
M02_L00:
       vmovups   ymm0,[rcx]
       vmovups   ymm1,[rcx+20]
       vpternlogd ymm0,ymm1,[rax-40],0FE
       vpor      ymm0,ymm0,[rax-20]
       vptest    ymm0,ymmword ptr [7FFF58A9B400]
       sete      dl
       movzx     edx,dl
M02_L01:
       movzx     eax,dl
       vzeroupper
       ret
M02_L02:
       movsxd    rax,edx
       cmp       rax,8
       jge       short M02_L06
       cmp       edx,4
       jl        short M02_L03
       mov       eax,[rcx]
       add       edx,0FFFFFFFC
       movsxd    rdx,edx
       or        eax,[rcx+rdx]
       test      eax,80808080
       sete      dl
       movzx     edx,dl
       jmp       short M02_L01
M02_L03:
       xor       eax,eax
       jmp       short M02_L05
M02_L04:
       cmp       byte ptr [rcx+rax],7F
       ja        near ptr M02_L12
       inc       rax
M02_L05:
       mov       r8d,edx
       cmp       rax,r8
       jb        short M02_L04
       mov       eax,1
       vzeroupper
       ret
M02_L06:
       mov       rax,[rcx]
       movsxd    rdx,edx
       or        rax,[rcx+rdx-8]
       mov       rcx,8080808080808080
       test      rcx,rax
       sete      dl
       movzx     edx,dl
       jmp       short M02_L01
M02_L07:
       vmovups   xmm0,[rcx]
       vmovups   xmm1,[rax-10]
       vpternlogd xmm0,xmm1,dword bcst [7FFF58A9B400],0A8
       vptest    xmm0,xmm0
       sete      dl
       movzx     edx,dl
       jmp       near ptr M02_L01
M02_L08:
       vmovups   ymm0,[rcx]
       vmovups   ymm1,[rax-20]
       vpternlogd ymm0,ymm1,dword bcst [7FFF58A9B400],0A8
       vptest    ymm0,ymm0
       sete      dl
       movzx     edx,dl
       jmp       near ptr M02_L01
M02_L09:
       vmovups   ymm0,[rcx]
       vmovups   ymm1,[rcx+20]
       vpternlogd ymm0,ymm1,[rcx+40],0FE
       vpor      ymm0,ymm0,[rcx+60]
       vptest    ymm0,ymmword ptr [7FFF58A9B400]
       jne       short M02_L12
       mov       r8,rcx
       and       r8,1F
       neg       r8
       add       r8,80
       mov       edx,edx
       add       rdx,0FFFFFFFFFFFFFF80
       jmp       short M02_L11
M02_L10:
       lea       r10,[rcx+r8]
       vmovups   ymm0,[r10]
       vmovups   ymm1,[r10+20]
       vpternlogd ymm0,ymm1,[r10+40],0FE
       vpor      ymm0,ymm0,[r10+60]
       vptest    ymm0,ymmword ptr [7FFF58A9B400]
       jne       short M02_L12
       add       r8,80
M02_L11:
       cmp       r8,rdx
       jb        short M02_L10
       jmp       short M02_L13
M02_L12:
       xor       eax,eax
       vzeroupper
       ret
M02_L13:
       add       rcx,rdx
       jmp       near ptr M02_L00
; Total bytes of code 386
```
```assembly
; System.MemoryExtensions.Overlaps[[System.Byte, System.Private.CoreLib]](System.ReadOnlySpan`1<Byte>, System.ReadOnlySpan`1<Byte>, Int32 ByRef)
       mov       rax,[rdx]
       mov       edx,[rdx+8]
       mov       r10,[rcx]
       mov       ecx,[rcx+8]
       test      ecx,ecx
       je        short M03_L00
       test      edx,edx
       je        short M03_L00
       sub       rax,r10
       cmp       rax,rcx
       jb        short M03_L01
       mov       ecx,edx
       neg       rcx
       cmp       rcx,rax
       jb        short M03_L01
M03_L00:
       xor       eax,eax
       mov       [r8],eax
       ret
M03_L01:
       mov       [r8],eax
       mov       eax,1
       ret
; Total bytes of code 53
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M04_L11
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M04_L11
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       ja        short M04_L02
       test      r8b,18
       jne       short M04_L01
       test      r8b,4
       jne       short M04_L00
       test      r8,r8
       je        short M04_L05
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M04_L05
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       short M04_L05
M04_L00:
       mov       edx,[rdx]
       mov       [rcx],edx
       mov       ecx,[rax-4]
       mov       [r10-4],ecx
       jmp       short M04_L05
M04_L01:
       mov       r8,[rdx]
       mov       [rcx],r8
       mov       rcx,[rax-8]
       mov       [r10-8],rcx
       jmp       short M04_L05
M04_L02:
       cmp       r8,40
       ja        short M04_L06
M04_L03:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       ja        short M04_L09
M04_L04:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
M04_L05:
       vzeroupper
       ret
M04_L06:
       cmp       r8,800
       ja        near ptr M04_L12
       cmp       r8,100
       jae       short M04_L10
M04_L07:
       mov       r9,r8
       shr       r9,6
M04_L08:
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M04_L08
       and       r8,3F
       cmp       r8,10
       ja        short M04_L03
       jmp       short M04_L04
M04_L09:
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       jbe       short M04_L04
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       short M04_L04
M04_L10:
       mov       r9,rcx
       and       r9,3F
       neg       r9
       add       r9,40
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rdx,r9
       add       rcx,r9
       sub       r8,r9
       jmp       short M04_L07
M04_L11:
       cmp       rcx,rdx
       jne       short M04_L12
       cmp       [rdx],dl
       jmp       near ptr M04_L05
M04_L12:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFF58A266E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 304
```
```assembly
; System.Text.Ascii.ChangeCase[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib],[System.Text.Ascii+ToLowerConversion, System.Private.CoreLib]](Byte*, Byte*, UIntPtr)
       xor       eax,eax
       cmp       r8,10
       jb        near ptr M05_L05
       vmovups   xmm0,[rcx]
       vbroadcastss xmm1,dword ptr [7FFF58A9B720]
       vptest    xmm1,xmm0
       jne       near ptr M05_L05
       vbroadcastss xmm2,dword ptr [7FFF58A9B724]
       vbroadcastss xmm3,dword ptr [7FFF58A9B728]
       vbroadcastss xmm4,dword ptr [7FFF58A9B72C]
       vpsubb    xmm5,xmm0,xmm2
       vpcmpgtb  xmm5,xmm3,xmm5
       vpternlogd xmm0,xmm5,xmm4,78
       vmovups   [rdx],xmm0
       mov       eax,edx
       and       eax,0F
       neg       eax
       add       eax,10
       nop       dword ptr [rax]
M05_L00:
       mov       r10,r8
       sub       r10,rax
       cmp       r10,10
       jb        short M05_L02
M05_L01:
       vmovups   xmm0,[rcx+rax]
       vptest    xmm1,xmm0
       jne       short M05_L05
       vpsubb    xmm5,xmm0,xmm2
       vpcmpgtb  xmm5,xmm3,xmm5
       vpternlogd xmm0,xmm5,xmm4,78
       vmovups   [rdx+rax],xmm0
       add       rax,10
       jmp       short M05_L00
M05_L02:
       cmp       rax,r8
       jne       short M05_L04
M05_L03:
       ret
M05_L04:
       mov       rax,r8
       sub       rax,10
       jmp       short M05_L01
M05_L05:
       mov       r10,r8
       sub       r10,rax
       cmp       r10,8
       jb        short M05_L06
       mov       r10,[rcx+rax]
       mov       r9,8080808080808080
       test      r9,r10
       jne       short M05_L06
       mov       r9,3F3F3F3F3F3F3F3F
       add       r9,r10
       mov       r11,2525252525252525
       add       r11,r10
       xor       r9,r11
       mov       r11,8080808080808080
       and       r9,r11
       shr       r9,2
       xor       r10,r9
       mov       [rdx+rax],r10
       add       rax,8
M05_L06:
       mov       r10,r8
       sub       r10,rax
       cmp       r10,4
       jb        short M05_L10
       mov       r10d,[rcx+rax]
       test      r10d,80808080
       jne       short M05_L10
       lea       r9d,[r10+3F3F3F3F]
       lea       r11d,[r10+25252525]
       xor       r9d,r11d
       and       r9d,80808080
       shr       r9d,2
       xor       r10d,r9d
       mov       [rdx+rax],r10d
       add       rax,4
       cmp       rax,r8
       jae       near ptr M05_L03
M05_L07:
       movzx     r10d,byte ptr [rcx+rax]
       mov       r9d,r10d
       cmp       r9d,7F
       ja        near ptr M05_L03
       lea       r11d,[r9-41]
       cmp       r11d,19
       jbe       short M05_L09
M05_L08:
       movzx     r10d,r9b
       mov       [rdx+rax],r10b
       inc       rax
       jmp       short M05_L10
M05_L09:
       lea       r9d,[r10+20]
       jmp       short M05_L08
M05_L10:
       cmp       rax,r8
       jb        short M05_L07
       jmp       near ptr M05_L03
; Total bytes of code 379
```
```assembly
; System.Text.Ascii.ChangeCase[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib],[System.Text.Ascii+ToLowerConversion, System.Private.CoreLib]](System.ReadOnlySpan`1<Byte>, System.Span`1<Byte>, Int32 ByRef)
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,38
       xor       eax,eax
       mov       [rsp+30],rax
       mov       [rsp+28],rax
       mov       rbx,r8
       mov       rsi,[rdx]
       mov       edi,[rdx+8]
       mov       rbp,[rcx]
       mov       r14d,[rcx+8]
       test      r14d,r14d
       je        short M06_L00
       test      edi,edi
       je        short M06_L00
       mov       rcx,rsi
       sub       rcx,rbp
       mov       eax,r14d
       cmp       rcx,rax
       jb        short M06_L02
       mov       eax,edi
       neg       rax
       cmp       rax,rcx
       jb        short M06_L02
M06_L00:
       cmp       r14d,edi
       jg        short M06_L03
       mov       r14d,r14d
       xor       r15d,r15d
M06_L01:
       mov       [rsp+30],rbp
       mov       [rsp+28],rsi
       mov       rcx,rbp
       mov       rdx,rsi
       mov       r8,r14
       call      qword ptr [7FFF58E14420]; System.Text.Ascii.ChangeCase[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib],[System.Text.Ascii+ToLowerConversion, System.Private.CoreLib]](Byte*, Byte*, UIntPtr)
       mov       [rbx],eax
       mov       ecx,3
       cmp       r14,rax
       mov       eax,ecx
       cmove     eax,r15d
       add       rsp,38
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M06_L02:
       mov       ecx,48
       call      qword ptr [7FFF58E16A30]
       int       3
M06_L03:
       mov       r14d,edi
       mov       r15d,1
       jmp       short M06_L01
; Total bytes of code 161
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M07_L00
       ret
M07_L00:
       jmp       qword ptr [7FFF58A25C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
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

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.StringViewExtensionsBenchmarks.Utf8_ToUpperInvariant_Cyrillic()
;         => ReadOnlyUtf8StringView.FromUtf8Span(_utf8CyrillicA).ToUpperInvariant(_destBytes);
;            ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       sub       rsp,48
       xor       eax,eax
       mov       [rsp+28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rsp+30],xmm4
       mov       [rsp+40],rax
       mov       rdx,[rcx+68]
       test      rdx,rdx
       je        short M00_L02
       lea       r8,[rdx+10]
       mov       edx,[rdx+8]
M00_L00:
       mov       rcx,[rcx+0A8]
       test      rcx,rcx
       je        short M00_L03
       lea       r9,[rcx+10]
       mov       ecx,[rcx+8]
M00_L01:
       mov       [rsp+38],r8
       mov       [rsp+40],edx
       mov       [rsp+28],r9
       mov       [rsp+30],ecx
       mov       dword ptr [rsp+20],1
       lea       rcx,[rsp+38]
       lea       rdx,[rsp+28]
       mov       r8,2110B800180
       mov       r8,[r8]
       mov       r9d,1
       call      qword ptr [7FFF58E34138]; SharpFFI.Primitives.Utf8.Utf8StringViewExtensions.ChangeCaseCore(System.ReadOnlySpan`1<Byte>, System.Span`1<Byte>, System.Globalization.CultureInfo, Boolean, Boolean)
       nop
       add       rsp,48
       ret
M00_L02:
       xor       r8d,r8d
       xor       edx,edx
       jmp       short M00_L00
M00_L03:
       xor       r9d,r9d
       xor       ecx,ecx
       jmp       short M00_L01
; Total bytes of code 142
```
```assembly
; SharpFFI.Primitives.Utf8.Utf8StringViewExtensions.ChangeCaseCore(System.ReadOnlySpan`1<Byte>, System.Span`1<Byte>, System.Globalization.CultureInfo, Boolean, Boolean)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0B8
       lea       rbp,[rsp+20]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu32 [rbp+20],zmm4
       vmovdqu32 [rbp+50],zmm4
       xor       eax,eax
       mov       [rbp+90],rax
       mov       rax,54DC203DD543
       mov       [rbp+8],rax
       mov       rbx,r8
       mov       esi,r9d
       mov       rdi,[rdx]
       mov       r14d,[rdx+8]
       mov       r15,[rcx]
       mov       r13d,[rcx+8]
;         if (source.IsEmpty)
;         ^^^^^^^^^^^^^^^^^^^
       test      r13d,r13d
       je        near ptr M01_L34
;         var canUseAsciiFastPath = invariant ||
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             (Rune.ToUpper(new Rune('i'), culture) == new Rune('I') &&
;                                                                      
;              Rune.ToLower(new Rune('I'), culture) == new Rune('i'));
;                                                                     
       movzx     r12d,byte ptr [rbp+100]
       test      r12d,r12d
       jne       short M01_L00
       test      rbx,rbx
       je        near ptr M01_L37
       mov       rcx,rbx
       mov       rax,[rbx]
       mov       rax,[rax+48]
       call      qword ptr [rax+38]
       mov       rdx,rax
       mov       ecx,69
       mov       r8d,1
       call      qword ptr [7FFF58E345D0]; System.Text.Rune.ChangeCaseCultureAware(System.Text.Rune, System.Globalization.TextInfo, Boolean)
       cmp       eax,49
       jne       near ptr M01_L10
       mov       rcx,rbx
       mov       rax,[rbx]
       mov       rax,[rax+48]
       call      qword ptr [rax+38]
       mov       rdx,rax
       mov       ecx,49
       xor       r8d,r8d
       call      qword ptr [7FFF58E345D0]; System.Text.Rune.ChangeCaseCultureAware(System.Text.Rune, System.Globalization.TextInfo, Boolean)
       cmp       eax,69
       jne       near ptr M01_L10
;         if (canUseAsciiFastPath && Ascii.IsValid(source))
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
M01_L00:
       mov       rcx,r15
       mov       edx,r13d
       call      qword ptr [7FFF58E34228]; System.Text.Ascii.IsValidCore[[System.Byte, System.Private.CoreLib]](Byte ByRef, Int32)
       test      eax,eax
       je        near ptr M01_L10
;             if (destination.Length < source.Length)
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       cmp       r14d,r13d
       jl        near ptr M01_L06
;             if (source.Overlaps(destination, out var elementOffset))
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       [rbp+40],r15
       mov       [rbp+48],r13d
       mov       [rbp+30],rdi
       mov       [rbp+38],r14d
       lea       rcx,[rbp+40]
       lea       rdx,[rbp+30]
       lea       r8,[rbp+90]
       call      qword ptr [7FFF58E341E0]
       test      eax,eax
       je        short M01_L04
;                 if (elementOffset != 0)
;                 ^^^^^^^^^^^^^^^^^^^^^^^
       cmp       dword ptr [rbp+90],0
       je        short M01_L01
;                     source.CopyTo(destination);
;                     ^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       r8d,r13d
       mov       rcx,rdi
       mov       rdx,r15
       call      qword ptr [7FFF58A45818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
;                 if (toUpper)
;                 ^^^^^^^^^^^^
M01_L01:
       test      sil,sil
       je        short M01_L03
       mov       [rbp+60],rdi
       mov       rdx,rdi
       mov       r8d,r13d
       mov       rcx,rdx
       call      qword ptr [7FFF58E34348]
       xor       r8d,r8d
       mov       [rbp+60],r8
;                 return source.Length;
;                 ^^^^^^^^^^^^^^^^^^^^^
M01_L02:
       mov       eax,r13d
       jmp       near ptr M01_L32
M01_L03:
       mov       [rbp+58],rdi
       mov       rdx,rdi
       mov       r8d,r13d
       mov       rcx,rdx
       call      qword ptr [7FFF58E34438]
       xor       ecx,ecx
       mov       [rbp+58],rcx
       jmp       short M01_L02
;             var status = toUpper
;             ^^^^^^^^^^^^^^^^^^^^
;                 ? Ascii.ToUpper(source, destination, out var written)
;                                                                      
;                 : Ascii.ToLower(source, destination, out written);
;                                                                   
M01_L04:
       test      sil,sil
       jne       short M01_L08
       mov       [rbp+40],r15
       mov       [rbp+48],r13d
       mov       [rbp+20],rdi
       mov       [rbp+28],r14d
       lea       rcx,[rbp+40]
       lea       rdx,[rbp+20]
       lea       r8,[rbp+88]
       call      qword ptr [7FFF58E34450]
M01_L05:
       test      eax,eax
       je        short M01_L09
M01_L06:
       mov       eax,0FFFFFFFF
       mov       r8,54DC203DD543
       cmp       [rbp+8],r8
       je        short M01_L07
       call      CORINFO_HELP_FAIL_FAST
M01_L07:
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
M01_L08:
       mov       [rbp+40],r15
       mov       [rbp+48],r13d
       mov       [rbp+20],rdi
       mov       [rbp+28],r14d
       lea       rcx,[rbp+40]
       lea       rdx,[rbp+20]
       lea       r8,[rbp+88]
       call      qword ptr [7FFF58E34498]
       jmp       short M01_L05
;             return status == OperationStatus.Done ? written : -1;
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
M01_L09:
       mov       eax,[rbp+88]
       jmp       near ptr M01_L32
;         byte[]? rented = null;
;         ^^^^^^^^^^^^^^^^^^^^^^
M01_L10:
       xor       ecx,ecx
       mov       [rbp+18],rcx
;         scoped var input = source;
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,r15
;         var stackCopy = source.Overlaps(destination) && source.Length <= 256
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             ? stackalloc byte[256]
;                                   
;             : default;
;                       
       test      r14d,r14d
       je        short M01_L12
       mov       rcx,rdi
       sub       rcx,rax
       mov       edx,r13d
       cmp       rcx,rdx
       jb        near ptr M01_L38
       mov       edx,r14d
       neg       rdx
       cmp       rdx,rcx
       jae       short M01_L12
       cmp       r13d,100
       jg        short M01_L12
M01_L11:
       test      [rsp],esp
       sub       rsp,100
       lea       rcx,[rsp+20]
       vxorps    ymm0,ymm0,ymm0
       vmovdqu32 [rcx],zmm0
       vmovdqu32 [rcx+40],zmm0
       vmovdqu32 [rcx+80],zmm0
       vmovdqu32 [rcx+0C0],zmm0
       mov       rdx,rcx
       mov       r8d,100
       jmp       short M01_L13
M01_L12:
       xor       edx,edx
       xor       r8d,r8d
;         if (source.Overlaps(destination))
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       test      r14d,r14d
       je        near ptr M01_L39
M01_L13:
       mov       rcx,rdi
       sub       rcx,rax
       mov       r10d,r13d
       cmp       rcx,r10
       jb        short M01_L14
       mov       r10d,r14d
       neg       r10
       cmp       r10,rcx
       jae       short M01_L17
;             var copySlice = !stackCopy.IsEmpty
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;                 ? stackCopy[..source.Length]
;                                             
;                 : (rented = ArrayPool<byte>.Shared.Rent(source.Length)).AsSpan(0, source.Length);
;                                                                                                  
M01_L14:
       test      r8d,r8d
       jne       near ptr M01_L36
       test      byte ptr [7FFF58E28AD8],1
       je        near ptr M01_L40
M01_L15:
       mov       rcx,2110B801348
       mov       rcx,[rcx]
       mov       edx,r13d
       cmp       [rcx],ecx
       call      qword ptr [7FFF58E45908]
       mov       [rbp+18],rax
       test      rax,rax
       je        near ptr M01_L41
       cmp       [rax+8],r13d
       jl        near ptr M01_L41
       add       rax,10
;             source.CopyTo(copySlice);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^
M01_L16:
       mov       r8d,r13d
       mov       [rbp+10],rax
       mov       rcx,rax
       mov       rdx,r15
       call      qword ptr [7FFF58A45818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
;             input = copySlice;
;             ^^^^^^^^^^^^^^^^^^
       mov       r15,[rbp+10]
       mov       rax,r15
;             var remaining = input;
;             ^^^^^^^^^^^^^^^^^^^^^^
M01_L17:
       mov       r15,rax
;             var totalWritten = 0;
;             ^^^^^^^^^^^^^^^^^^^^^
       xor       eax,eax
       mov       [rbp+84],eax
;             while (!remaining.IsEmpty)
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^
       test      r13d,r13d
       jne       near ptr M01_L24
       mov       eax,[rbp+84]
;             return totalWritten;
;             ^^^^^^^^^^^^^^^^^^^^
M01_L18:
       mov       ebx,eax
       jmp       near ptr M01_L29
;                     var converted = invariant
;                     ^^^^^^^^^^^^^^^^^^^^^^^^^
;                         ? (toUpper ? Rune.ToUpperInvariant(rune) : Rune.ToLowerInvariant(rune))
;                                                                                                
;                         : (toUpper ? Rune.ToUpper(rune, culture) : Rune.ToLower(rune, culture));
;                                                                                                 
M01_L19:
       mov       eax,[rbp+78]
       mov       [rbp+50],eax
       test      rbx,rbx
       je        near ptr M01_L27
       mov       rcx,rbx
       mov       rdx,[rbx]
       mov       rdx,[rdx+48]
       call      qword ptr [rdx+38]
       mov       rdx,rax
       mov       ecx,[rbp+50]
       mov       r8d,1
       call      qword ptr [7FFF58E345D0]; System.Text.Rune.ChangeCaseCultureAware(System.Text.Rune, System.Globalization.TextInfo, Boolean)
       mov       ecx,eax
       jmp       near ptr M01_L25
M01_L20:
       test      sil,sil
       jne       short M01_L21
       mov       ecx,[rbp+78]
       call      qword ptr [7FFF58E34600]
       mov       ecx,eax
       jmp       near ptr M01_L25
M01_L21:
       mov       ecx,[rbp+78]
       call      qword ptr [7FFF58E34618]; System.Text.Rune.ToUpperInvariant(System.Text.Rune)
       mov       ecx,eax
       jmp       near ptr M01_L25
;                     if (!remaining[..consumed].TryCopyTo(destination[totalWritten..]))
;                     ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
M01_L22:
       mov       r8d,[rbp+70]
       cmp       r8d,r13d
       ja        near ptr M01_L28
       mov       eax,[rbp+84]
       cmp       eax,r14d
       ja        near ptr M01_L28
       mov       ecx,eax
       add       rcx,rdi
       mov       [rbp+84],eax
       mov       edx,r14d
       sub       edx,eax
       cmp       r8d,edx
       ja        near ptr M01_L26
       mov       r8d,r8d
       mov       rdx,r15
       call      qword ptr [7FFF58A45818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
;                     totalWritten += consumed;
;                     ^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       eax,[rbp+84]
       add       eax,[rbp+70]
;                 remaining = remaining[consumed..];
;                 ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
M01_L23:
       mov       ecx,[rbp+70]
       cmp       ecx,r13d
       ja        near ptr M01_L28
       mov       edx,ecx
       add       r15,rdx
       sub       r13d,ecx
       je        near ptr M01_L18
       mov       [rbp+84],eax
;                 var status = Rune.DecodeFromUtf8(remaining, out var rune, out var consumed);
;                 ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
M01_L24:
       mov       [rbp+40],r15
       mov       [rbp+48],r13d
       lea       rcx,[rbp+40]
       lea       rdx,[rbp+78]
       lea       r8,[rbp+70]
       call      qword ptr [7FFF58E345E8]; System.Text.Rune.DecodeFromUtf8(System.ReadOnlySpan`1<Byte>, System.Text.Rune ByRef, Int32 ByRef)
       test      eax,eax
       jne       near ptr M01_L22
       test      r12d,r12d
       jne       near ptr M01_L20
       test      sil,sil
       jne       near ptr M01_L19
       mov       eax,[rbp+78]
       mov       [rbp+54],eax
       test      rbx,rbx
       je        short M01_L27
       mov       rcx,rbx
       mov       rdx,[rbx]
       mov       rdx,[rdx+48]
       call      qword ptr [rdx+38]
       mov       rdx,rax
       mov       ecx,[rbp+54]
       xor       r8d,r8d
       call      qword ptr [7FFF58E345D0]; System.Text.Rune.ChangeCaseCultureAware(System.Text.Rune, System.Globalization.TextInfo, Boolean)
       mov       ecx,eax
;                     if (!converted.TryEncodeToUtf8(destination[totalWritten..], out var encoded))
;                     ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
M01_L25:
       mov       eax,[rbp+84]
       cmp       eax,r14d
       ja        short M01_L28
       mov       edx,eax
       add       rdx,rdi
       mov       [rbp+84],eax
       mov       r8d,r14d
       sub       r8d,eax
       mov       [rbp+20],rdx
       mov       [rbp+28],r8d
       lea       rdx,[rbp+20]
       lea       r8,[rbp+68]
       call      qword ptr [7FFF58E34630]; System.Text.Rune.TryEncodeToUtf8(System.Text.Rune, System.Span`1<Byte>, Int32 ByRef)
       test      eax,eax
       je        short M01_L26
;                     totalWritten += encoded;
;                     ^^^^^^^^^^^^^^^^^^^^^^^^
       mov       eax,[rbp+84]
       add       eax,[rbp+68]
       jmp       near ptr M01_L23
;                         return -1;
;                         ^^^^^^^^^^
M01_L26:
       mov       ebx,0FFFFFFFF
       jmp       short M01_L29
M01_L27:
       mov       ecx,24
       call      qword ptr [7FFF58A4FD38]
       int       3
M01_L28:
       call      qword ptr [7FFF58C17D50]
       int       3
;             if (rented is not null)
;             ^^^^^^^^^^^^^^^^^^^^^^^
M01_L29:
       cmp       qword ptr [rbp+18],0
       je        short M01_L31
;                 ArrayPool<byte>.Shared.Return(rented);
;                 ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       test      byte ptr [7FFF58E28AD8],1
       je        near ptr M01_L42
M01_L30:
       mov       rcx,2110B801348
       mov       rcx,[rcx]
       mov       rdx,[rbp+18]
       xor       r8d,r8d
       cmp       [rcx],ecx
       call      qword ptr [7FFF58E45910]
;     }
;     ^
M01_L31:
       mov       eax,ebx
M01_L32:
       mov       r8,54DC203DD543
       cmp       [rbp+8],r8
       je        short M01_L33
       call      CORINFO_HELP_FAIL_FAST
M01_L33:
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
M01_L34:
       xor       eax,eax
       mov       r8,54DC203DD543
       cmp       [rbp+8],r8
       je        short M01_L35
       call      CORINFO_HELP_FAIL_FAST
M01_L35:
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
M01_L36:
       cmp       r13d,r8d
       jg        short M01_L41
       mov       rax,rdx
       jmp       near ptr M01_L16
M01_L37:
       mov       ecx,24
       call      qword ptr [7FFF58A4FD38]
       int       3
M01_L38:
       cmp       r13d,100
       jg        near ptr M01_L12
       jmp       near ptr M01_L11
M01_L39:
       xor       ecx,ecx
       je        near ptr M01_L17
       jmp       near ptr M01_L14
M01_L40:
       mov       rcx,offset MT_System.Buffers.ArrayPool<System.Byte>
       call      qword ptr [7FFF58A45728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M01_L15
M01_L41:
       call      qword ptr [7FFF58C17D50]
       int       3
M01_L42:
       mov       rcx,offset MT_System.Buffers.ArrayPool<System.Byte>
       call      qword ptr [7FFF58A45728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M01_L30
       sub       rsp,28
       cmp       qword ptr [rbp+18],0
       je        short M01_L44
       test      byte ptr [7FFF58E28AD8],1
       jne       short M01_L43
       mov       rcx,offset MT_System.Buffers.ArrayPool<System.Byte>
       call      qword ptr [7FFF58A45728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
M01_L43:
       mov       rcx,2110B801348
       mov       rcx,[rcx]
       mov       rdx,[rbp+18]
       xor       r8d,r8d
       cmp       [rcx],ecx
       call      qword ptr [7FFF58E45910]
;         }
;         ^
M01_L44:
       nop
       add       rsp,28
       ret
; Total bytes of code 1480
```
```assembly
; System.Text.Rune.ChangeCaseCultureAware(System.Text.Rune, System.Globalization.TextInfo, Boolean)
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0C8
       vxorps    xmm4,xmm4,xmm4
       vmovdqu32 [rsp+40],zmm4
       vmovdqu32 [rsp+80],zmm4
       mov       rax,54DC203DD543
       mov       [rsp+0C0],rax
       mov       ebx,ecx
       mov       rsi,rdx
       lea       rdi,[rsp+38]
       lea       rbp,[rsp+30]
       cmp       ebx,0FFFF
       jbe       short M02_L00
       lea       rcx,[rdi+2]
       lea       eax,[rbx+35F0000]
       shr       eax,0A
       mov       [rdi],ax
       mov       eax,ebx
       and       eax,3FF
       add       eax,0DC00
       mov       [rcx],ax
       mov       r14d,2
       cmp       r14d,2
       jbe       short M02_L01
       jmp       near ptr M02_L08
M02_L00:
       mov       [rdi],bx
       mov       r14d,1
       cmp       r14d,2
       ja        near ptr M02_L08
M02_L01:
       test      r8b,r8b
       je        near ptr M02_L11
       cmp       [rsi],sil
       test      r14d,r14d
       je        near ptr M02_L04
       xor       ecx,ecx
       mov       [rsp+0A8],ecx
       cmp       byte ptr [rsi+31],0
       je        near ptr M02_L09
M02_L02:
       cmp       byte ptr [rsi+31],2
       jne       near ptr M02_L10
       imul      ecx,r14d,2
       jo        near ptr M02_L18
       test      ecx,ecx
       je        short M02_L03
       mov       rdx,rbp
       sub       rdx,rdi
       movsxd    r8,ecx
       cmp       rdx,r8
       jb        near ptr M02_L07
       movsxd    rcx,ecx
       neg       rcx
       cmp       rcx,rdx
       jb        near ptr M02_L07
M02_L03:
       mov       r15d,r14d
       mov       [rsp+90],rdi
       mov       [rsp+88],rbp
       mov       rcx,rdi
       mov       rdx,rbp
       mov       r8,r15
       call      qword ptr [7FFF58DA6D48]; System.Text.Ascii.ChangeCase[[System.UInt16, System.Private.CoreLib],[System.UInt16, System.Private.CoreLib],[System.Text.Ascii+ToUpperConversion, System.Private.CoreLib]](UInt16*, UInt16*, UIntPtr)
       mov       [rsp+0A8],eax
       xor       ecx,ecx
       mov       edx,3
       cmp       r15,rax
       cmovne    ecx,edx
       xor       eax,eax
       mov       [rsp+90],rax
       mov       [rsp+88],rax
       cmp       ecx,3
       je        short M02_L10
M02_L04:
       xor       edx,edx
       mov       [rsp+0A0],rdx
       mov       [rsp+98],rdx
M02_L05:
       cmp       ebx,0FFFF
       ja        near ptr M02_L15
       test      r14d,r14d
       je        near ptr M02_L17
       movzx     eax,word ptr [rbp]
       mov       r8,54DC203DD543
       cmp       [rsp+0C0],r8
       je        short M02_L06
       call      CORINFO_HELP_FAIL_FAST
M02_L06:
       nop
       add       rsp,0C8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M02_L07:
       mov       ecx,48
       call      qword ptr [7FFF58E36658]
       int       3
M02_L08:
       call      qword ptr [7FFF58C17D50]
       int       3
M02_L09:
       mov       rcx,rsi
       call      qword ptr [7FFF58E371C8]
       jmp       near ptr M02_L02
M02_L10:
       mov       [rsp+0A0],rdi
       mov       [rsp+98],rbp
       movsxd    rdx,dword ptr [rsp+0A8]
       lea       rdx,[rdi+rdx*2]
       mov       r8d,r14d
       sub       r8d,[rsp+0A8]
       mov       r9,rbp
       movsxd    rcx,dword ptr [rsp+0A8]
       lea       r9,[r9+rcx*2]
       mov       ecx,r14d
       sub       ecx,[rsp+0A8]
       mov       [rsp+20],ecx
       mov       dword ptr [rsp+28],1
       mov       rcx,rsi
       call      qword ptr [7FFF58E34660]; System.Globalization.TextInfo.ChangeCaseCore(Char*, Int32, Char*, Int32, Boolean)
       xor       edx,edx
       mov       [rsp+98],rdx
       mov       [rsp+0A0],rdx
       jmp       near ptr M02_L04
M02_L11:
       mov       [rsp+60],rdi
       mov       [rsp+68],r14d
       lea       rdx,[rsp+60]
       lea       rcx,[rsp+0B0]
       call      qword ptr [7FFF58E37630]
       cmp       [rsi],sil
       mov       edi,[rsp+0B8]
       test      edi,edi
       je        near ptr M02_L14
       xor       ecx,ecx
       mov       [rsp+80],ecx
       cmp       byte ptr [rsi+31],0
       jne       short M02_L12
       mov       rcx,rsi
       call      qword ptr [7FFF58E371C8]
M02_L12:
       cmp       byte ptr [rsi+31],2
       jne       short M02_L13
       mov       rcx,[rsp+0B0]
       mov       [rsp+50],rcx
       mov       [rsp+58],edi
       mov       [rsp+40],rbp
       mov       [rsp+48],r14d
       lea       rcx,[rsp+50]
       lea       rdx,[rsp+40]
       lea       r8,[rsp+80]
       call      qword ptr [7FFF58E36FA0]
       cmp       eax,3
       jne       short M02_L14
M02_L13:
       mov       rdx,[rsp+0B0]
       mov       [rsp+78],rdx
       mov       [rsp+70],rbp
       movsxd    r8,dword ptr [rsp+80]
       lea       rdx,[rdx+r8*2]
       mov       r8d,edi
       sub       r8d,[rsp+80]
       mov       r9,rbp
       movsxd    rcx,dword ptr [rsp+80]
       lea       r9,[r9+rcx*2]
       mov       ecx,r14d
       sub       ecx,[rsp+80]
       mov       [rsp+20],ecx
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       call      qword ptr [7FFF58E34660]; System.Globalization.TextInfo.ChangeCaseCore(Char*, Int32, Char*, Int32, Boolean)
       xor       eax,eax
       mov       [rsp+70],rax
       mov       [rsp+78],rax
M02_L14:
       xor       eax,eax
       mov       [rsp+78],rax
       mov       [rsp+70],rax
       jmp       near ptr M02_L05
M02_L15:
       test      r14d,r14d
       je        short M02_L17
       movzx     eax,word ptr [rbp]
       shl       eax,0A
       cmp       r14d,1
       jbe       short M02_L17
       movzx     ecx,word ptr [rbp+2]
       lea       eax,[rax+rcx-35FDC00]
       mov       r8,54DC203DD543
       cmp       [rsp+0C0],r8
       je        short M02_L16
       call      CORINFO_HELP_FAIL_FAST
M02_L16:
       nop
       add       rsp,0C8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M02_L17:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M02_L18:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 873
```
```assembly
; System.Text.Ascii.IsValidCore[[System.Byte, System.Private.CoreLib]](Byte ByRef, Int32)
       cmp       edx,10
       jl        short M03_L01
       mov       eax,edx
       add       rax,rcx
       cmp       edx,20
       jle       near ptr M03_L06
       cmp       edx,40
       jle       near ptr M03_L07
       cmp       edx,80
       jle       near ptr M03_L11
       vmovups   ymm0,[rcx]
       vmovups   ymm1,[rcx+20]
       vpternlogd ymm0,ymm1,[rcx+40],0FE
       vpor      ymm0,ymm0,[rcx+60]
       vptest    ymm0,ymmword ptr [7FFF58ABCE60]
       je        near ptr M03_L08
M03_L00:
       xor       eax,eax
       vzeroupper
       ret
M03_L01:
       movsxd    rax,edx
       cmp       rax,8
       jge       short M03_L05
       cmp       edx,4
       jl        short M03_L02
       mov       eax,[rcx]
       add       edx,0FFFFFFFC
       movsxd    rdx,edx
       or        eax,[rcx+rdx]
       test      eax,80808080
       sete      dl
       movzx     edx,dl
       jmp       near ptr M03_L12
M03_L02:
       xor       eax,eax
       jmp       short M03_L04
M03_L03:
       cmp       byte ptr [rcx+rax],7F
       ja        short M03_L00
       inc       rax
M03_L04:
       mov       r8d,edx
       cmp       rax,r8
       jb        short M03_L03
       mov       eax,1
       vzeroupper
       ret
M03_L05:
       mov       rax,[rcx]
       movsxd    rdx,edx
       or        rax,[rcx+rdx-8]
       mov       rcx,8080808080808080
       test      rcx,rax
       sete      dl
       movzx     edx,dl
       jmp       near ptr M03_L12
M03_L06:
       vmovups   xmm0,[rcx]
       vmovups   xmm1,[rax-10]
       vpternlogd xmm0,xmm1,dword bcst [7FFF58ABCE60],0A8
       vptest    xmm0,xmm0
       sete      dl
       movzx     edx,dl
       jmp       near ptr M03_L12
M03_L07:
       vmovups   ymm0,[rcx]
       vmovups   ymm1,[rax-20]
       vpternlogd ymm0,ymm1,dword bcst [7FFF58ABCE60],0A8
       vptest    ymm0,ymm0
       sete      dl
       movzx     edx,dl
       jmp       short M03_L12
M03_L08:
       mov       r8,rcx
       and       r8,1F
       neg       r8
       add       r8,80
       mov       edx,edx
       add       rdx,0FFFFFFFFFFFFFF80
       jmp       short M03_L10
M03_L09:
       lea       r10,[rcx+r8]
       vmovups   ymm0,[r10]
       vmovups   ymm1,[r10+20]
       vpternlogd ymm0,ymm1,[r10+40],0FE
       vpor      ymm0,ymm0,[r10+60]
       vptest    ymm0,ymmword ptr [7FFF58ABCE60]
       jne       near ptr M03_L00
       add       r8,80
M03_L10:
       cmp       r8,rdx
       jb        short M03_L09
       add       rcx,rdx
M03_L11:
       vmovups   ymm0,[rcx]
       vmovups   ymm1,[rcx+20]
       vpternlogd ymm0,ymm1,[rax-40],0FE
       vpor      ymm0,ymm0,[rax-20]
       vptest    ymm0,ymmword ptr [7FFF58ABCE60]
       sete      dl
       movzx     edx,dl
M03_L12:
       movzx     eax,dl
       vzeroupper
       ret
; Total bytes of code 386
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M04_L11
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M04_L11
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       ja        short M04_L02
       test      r8b,18
       jne       short M04_L01
       test      r8b,4
       je        short M04_L00
       mov       r8d,[rdx]
       mov       [rcx],r8d
       mov       edx,[rax-4]
       mov       [r10-4],edx
       jmp       short M04_L05
M04_L00:
       test      r8,r8
       je        short M04_L05
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M04_L05
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       short M04_L05
M04_L01:
       mov       r8,[rdx]
       mov       [rcx],r8
       mov       rcx,[rax-8]
       mov       [r10-8],rcx
       jmp       short M04_L05
M04_L02:
       cmp       r8,40
       ja        short M04_L06
M04_L03:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       ja        short M04_L09
M04_L04:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
M04_L05:
       vzeroupper
       ret
M04_L06:
       cmp       r8,800
       ja        near ptr M04_L12
       cmp       r8,100
       jae       short M04_L10
M04_L07:
       mov       r9,r8
       shr       r9,6
M04_L08:
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M04_L08
       and       r8,3F
       cmp       r8,10
       ja        short M04_L03
       jmp       short M04_L04
M04_L09:
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       jbe       short M04_L04
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       short M04_L04
M04_L10:
       mov       r9,rcx
       and       r9,3F
       neg       r9
       add       r9,40
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rdx,r9
       add       rcx,r9
       sub       r8,r9
       jmp       short M04_L07
M04_L11:
       cmp       rcx,rdx
       jne       short M04_L12
       cmp       [rdx],dl
       jmp       near ptr M04_L05
M04_L12:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFF58A466E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 306
```
```assembly
; System.Text.Rune.ToUpperInvariant(System.Text.Rune)
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,78
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+40],ymm4
       mov       rax,54DC203DD543
       mov       [rsp+70],rax
       mov       ebx,ecx
       cmp       ebx,7F
       jbe       near ptr M05_L08
       lea       rsi,[rsp+38]
       lea       rdi,[rsp+30]
       cmp       ebx,0FFFF
       jbe       short M05_L00
       lea       rcx,[rsi+2]
       lea       eax,[rbx+35F0000]
       shr       eax,0A
       mov       [rsi],ax
       mov       eax,ebx
       and       eax,3FF
       add       eax,0DC00
       mov       [rcx],ax
       mov       ebp,2
       cmp       ebp,2
       jbe       short M05_L01
       jmp       near ptr M05_L10
M05_L00:
       mov       [rsi],bx
       mov       ebp,1
       cmp       ebp,2
       ja        near ptr M05_L10
M05_L01:
       mov       rcx,2110B8009F0
       mov       r14,[rcx]
       test      ebp,ebp
       je        near ptr M05_L04
       xor       ecx,ecx
       mov       [rsp+60],ecx
       cmp       byte ptr [r14+31],0
       je        near ptr M05_L11
M05_L02:
       cmp       byte ptr [r14+31],2
       jne       near ptr M05_L12
       imul      ecx,ebp,2
       jo        near ptr M05_L15
       test      ecx,ecx
       je        short M05_L03
       mov       rdx,rdi
       sub       rdx,rsi
       movsxd    r8,ecx
       cmp       rdx,r8
       jb        near ptr M05_L07
       movsxd    rcx,ecx
       neg       rcx
       cmp       rcx,rdx
       jb        near ptr M05_L07
M05_L03:
       mov       r15d,ebp
       mov       [rsp+48],rsi
       mov       [rsp+40],rdi
       mov       rcx,rsi
       mov       rdx,rdi
       mov       r8,r15
       call      qword ptr [7FFF58DA6D48]; System.Text.Ascii.ChangeCase[[System.UInt16, System.Private.CoreLib],[System.UInt16, System.Private.CoreLib],[System.Text.Ascii+ToUpperConversion, System.Private.CoreLib]](UInt16*, UInt16*, UIntPtr)
       mov       [rsp+60],eax
       xor       ecx,ecx
       mov       edx,3
       cmp       r15,rax
       cmovne    ecx,edx
       xor       eax,eax
       mov       [rsp+48],rax
       mov       [rsp+40],rax
       cmp       ecx,3
       je        near ptr M05_L12
M05_L04:
       xor       eax,eax
       mov       [rsp+58],rax
       mov       [rsp+50],rax
       cmp       ebx,0FFFF
       ja        near ptr M05_L13
       test      ebp,ebp
       je        near ptr M05_L14
       movzx     eax,word ptr [rdi]
M05_L05:
       mov       r8,54DC203DD543
       cmp       [rsp+70],r8
       je        short M05_L06
       call      CORINFO_HELP_FAIL_FAST
M05_L06:
       nop
       add       rsp,78
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M05_L07:
       mov       ecx,48
       call      qword ptr [7FFF58E36658]
       int       3
M05_L08:
       lea       eax,[rbx+1F001F]
       lea       ecx,[rbx+50005]
       xor       eax,ecx
       and       eax,800080
       shr       eax,2
       xor       eax,ebx
       mov       r8,54DC203DD543
       cmp       [rsp+70],r8
       je        short M05_L09
       call      CORINFO_HELP_FAIL_FAST
M05_L09:
       nop
       add       rsp,78
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M05_L10:
       call      qword ptr [7FFF58C17D50]
       int       3
M05_L11:
       mov       rcx,r14
       call      qword ptr [7FFF58E371C8]
       jmp       near ptr M05_L02
M05_L12:
       mov       [rsp+58],rsi
       mov       [rsp+50],rdi
       movsxd    rdx,dword ptr [rsp+60]
       lea       rdx,[rsi+rdx*2]
       mov       r8d,ebp
       sub       r8d,[rsp+60]
       mov       r9,rdi
       movsxd    rcx,dword ptr [rsp+60]
       lea       r9,[r9+rcx*2]
       mov       ecx,ebp
       sub       ecx,[rsp+60]
       mov       [rsp+20],ecx
       mov       dword ptr [rsp+28],1
       mov       rcx,r14
       call      qword ptr [7FFF58E34660]; System.Globalization.TextInfo.ChangeCaseCore(Char*, Int32, Char*, Int32, Boolean)
       xor       eax,eax
       mov       [rsp+50],rax
       mov       [rsp+58],rax
       jmp       near ptr M05_L04
M05_L13:
       test      ebp,ebp
       je        short M05_L14
       movzx     eax,word ptr [rdi]
       shl       eax,0A
       cmp       ebp,1
       jbe       short M05_L14
       movzx     ecx,word ptr [rdi+2]
       lea       eax,[rax+rcx-35FDC00]
       jmp       near ptr M05_L05
M05_L14:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M05_L15:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 580
```
```assembly
; System.Text.Rune.DecodeFromUtf8(System.ReadOnlySpan`1<Byte>, System.Text.Rune ByRef, Int32 ByRef)
       mov       rax,[rcx]
       mov       ecx,[rcx+8]
       xor       r10d,r10d
       test      ecx,ecx
       je        near ptr M06_L04
       movzx     r9d,byte ptr [rax]
       cmp       r9d,7F
       jbe       short M06_L02
       mov       r10d,1
       add       r9d,0FFFFFF3E
       cmp       r9d,32
       ja        near ptr M06_L05
       shl       r9d,6
       cmp       ecx,1
       jle       near ptr M06_L04
       movzx     r11d,byte ptr [rax+1]
       movsx     r11,r11b
       cmp       r11d,0FFFFFFC0
       jge       near ptr M06_L05
       lea       r9d,[r9+r11+100]
       cmp       r9d,800
       jae       short M06_L03
M06_L00:
       inc       r10d
       mov       [r8],r10d
M06_L01:
       mov       [rdx],r9d
       xor       eax,eax
       ret
M06_L02:
       mov       dword ptr [r8],1
       jmp       short M06_L01
M06_L03:
       lea       r11d,[r9-820]
       cmp       r11d,4EF
       ja        near ptr M06_L05
       lea       r11d,[r9-0B60]
       cmp       r11d,1F
       jbe       short M06_L05
       lea       r11d,[r9-0C00]
       cmp       r11d,0F
       jbe       short M06_L05
       mov       r10d,2
       cmp       ecx,2
       jle       short M06_L04
       movzx     r11d,byte ptr [rax+2]
       movsx     r11,r11b
       cmp       r11d,0FFFFFFC0
       jge       short M06_L05
       shl       r9d,6
       lea       r9d,[r9+r11-1FF80]
       cmp       r9d,0FFFF
       jbe       short M06_L00
       mov       r10d,3
       cmp       ecx,3
       jle       short M06_L04
       movzx     r11d,byte ptr [rax+3]
       movsx     r11,r11b
       cmp       r11d,0FFFFFFC0
       jge       short M06_L05
       shl       r9d,6
       lea       r9d,[r9+r11-3FFF80]
       jmp       near ptr M06_L00
M06_L04:
       mov       [r8],r10d
       mov       dword ptr [rdx],0FFFD
       mov       eax,2
       ret
M06_L05:
       mov       [r8],r10d
       mov       dword ptr [rdx],0FFFD
       mov       eax,3
       ret
; Total bytes of code 286
```
```assembly
; System.Text.Rune.TryEncodeToUtf8(System.Text.Rune, System.Span`1<Byte>, Int32 ByRef)
       mov       rax,[rdx]
       mov       edx,[rdx+8]
       test      edx,edx
       je        near ptr M07_L04
       cmp       ecx,7F
       jbe       short M07_L01
       cmp       edx,1
       jle       near ptr M07_L04
       movsxd    r10,ecx
       cmp       r10,7FF
       jg        short M07_L02
       lea       edx,[rcx+3000]
       shr       edx,6
       mov       [rax],dl
       and       ecx,3F
       add       ecx,80
       mov       [rax+1],cl
       mov       dword ptr [r8],2
M07_L00:
       mov       eax,1
       ret
M07_L01:
       mov       [rax],cl
       mov       dword ptr [r8],1
       jmp       short M07_L00
M07_L02:
       cmp       edx,2
       jle       near ptr M07_L04
       movsxd    r10,ecx
       cmp       r10,0FFFF
       jg        short M07_L03
       lea       edx,[rcx+0E0000]
       shr       edx,0C
       mov       [rax],dl
       mov       edx,ecx
       and       edx,0FC0
       shr       edx,6
       add       edx,80
       mov       [rax+1],dl
       and       ecx,3F
       add       ecx,80
       mov       [rax+2],cl
       mov       dword ptr [r8],3
       jmp       short M07_L00
M07_L03:
       cmp       edx,3
       jle       short M07_L04
       lea       edx,[rcx+3C00000]
       shr       edx,12
       mov       [rax],dl
       mov       edx,ecx
       and       edx,3F000
       shr       edx,0C
       add       edx,80
       mov       [rax+1],dl
       mov       edx,ecx
       and       edx,0FC0
       shr       edx,6
       add       edx,80
       mov       [rax+2],dl
       and       ecx,3F
       add       ecx,80
       mov       [rax+3],cl
       mov       dword ptr [r8],4
       jmp       near ptr M07_L00
M07_L04:
       xor       eax,eax
       mov       [r8],eax
       ret
; Total bytes of code 246
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M08_L00
       ret
M08_L00:
       jmp       qword ptr [7FFF58A45C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```
```assembly
; System.Text.Ascii.ChangeCase[[System.UInt16, System.Private.CoreLib],[System.UInt16, System.Private.CoreLib],[System.Text.Ascii+ToUpperConversion, System.Private.CoreLib]](UInt16*, UInt16*, UIntPtr)
       xor       eax,eax
       cmp       r8,8
       jae       short M09_L05
M09_L00:
       mov       r10,r8
       sub       r10,rax
       cmp       r10,4
       jae       near ptr M09_L08
M09_L01:
       mov       r10,r8
       sub       r10,rax
       cmp       r10,2
       jae       near ptr M09_L09
M09_L02:
       cmp       rax,r8
       jae       short M09_L04
M09_L03:
       movzx     r10d,word ptr [rcx+rax*2]
       mov       r9d,r10d
       cmp       r9d,7F
       jbe       near ptr M09_L10
M09_L04:
       ret
M09_L05:
       vmovups   xmm0,[rcx]
       vptest    xmm0,xmmword ptr [7FFF58ABBFF0]
       jne       short M09_L00
       vbroadcastss xmm1,dword ptr [7FFF58ABC000]
       vbroadcastss xmm2,dword ptr [7FFF58ABC004]
       vbroadcastss xmm3,dword ptr [7FFF58ABC008]
       vpsubw    xmm4,xmm0,xmm1
       vpcmpgtw  xmm4,xmm2,xmm4
       vpternlogd xmm0,xmm4,xmm3,78
       vmovups   [rdx],xmm0
       mov       eax,edx
       and       eax,0F
       shr       eax,1
       neg       eax
       add       eax,8
M09_L06:
       mov       r10,r8
       sub       r10,rax
       cmp       r10,8
       jae       short M09_L07
       cmp       rax,r8
       je        short M09_L04
       mov       rax,r8
       sub       rax,8
M09_L07:
       vmovups   xmm0,[rcx+rax*2]
       vptest    xmm0,xmmword ptr [7FFF58ABBFF0]
       jne       near ptr M09_L00
       vpsubw    xmm4,xmm0,xmm1
       vpcmpgtw  xmm4,xmm2,xmm4
       vpternlogd xmm0,xmm4,xmm3,78
       vmovups   [rdx+rax*2],xmm0
       add       rax,8
       jmp       short M09_L06
M09_L08:
       mov       r10,[rcx+rax*2]
       mov       r9,0FF80FF80FF80FF80
       test      r9,r10
       jne       near ptr M09_L01
       mov       r9,1F001F001F001F
       add       r9,r10
       mov       r11,5000500050005
       add       r11,r10
       xor       r9,r11
       mov       r11,80008000800080
       and       r9,r11
       shr       r9,2
       xor       r10,r9
       mov       [rdx+rax*2],r10
       add       rax,4
       jmp       near ptr M09_L01
M09_L09:
       mov       r10d,[rcx+rax*2]
       test      r10d,0FF80FF80
       jne       near ptr M09_L02
       lea       r9d,[r10+1F001F]
       lea       r11d,[r10+50005]
       xor       r9d,r11d
       and       r9d,800080
       shr       r9d,2
       xor       r10d,r9d
       mov       [rdx+rax*2],r10d
       add       rax,2
       jmp       near ptr M09_L02
M09_L10:
       lea       r11d,[r9-61]
       cmp       r11d,19
       ja        short M09_L11
       lea       r9d,[r10-20]
M09_L11:
       movzx     r10d,r9w
       mov       [rdx+rax*2],r10w
       inc       rax
       cmp       rax,r8
       jb        near ptr M09_L03
       jmp       near ptr M09_L04
; Total bytes of code 393
```
```assembly
; System.Globalization.TextInfo.ChangeCaseCore(Char*, Int32, Char*, Int32, Boolean)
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
       mov       edi,r8d
       mov       r14,r9
       lea       rcx,[rbp-70]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       r15,rax
       mov       rcx,rsp
       mov       [rbp-58],rcx
       mov       rcx,rbp
       mov       [rbp-48],rcx
       mov       rcx,[rbx+8]
       cmp       dword ptr [rcx+8],0
       jne       short M10_L03
       cmp       byte ptr [rbp+38],0
       setne     cl
       movzx     ecx,cl
       mov       [rsp+20],ecx
       mov       rcx,rsi
       mov       edx,edi
       mov       r8,r14
       mov       r9d,[rbp+30]
       mov       rax,7FFF58BD5700
       mov       [rbp-60],rax
       lea       rax,[M10_L00]
       mov       [rbp-50],rax
       lea       rax,[rbp-70]
       mov       [r15+8],rax
       mov       byte ptr [r15+4],0
       mov       rax,7FFFB86BBCF0
       call      rax
M10_L00:
       mov       byte ptr [r15+4],1
       cmp       dword ptr [7FFFB8983A90],0
       je        short M10_L01
       call      qword ptr [7FFFB8972648]; CORINFO_HELP_STOP_FOR_GC
M10_L01:
       mov       rcx,[rbp-68]
       mov       [r15+8],rcx
M10_L02:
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
M10_L03:
       cmp       byte ptr [rbx+32],0
       jne       short M10_L04
       mov       rcx,[rbx+18]
       call      qword ptr [7FFF58E36EC8]
       mov       ecx,2
       mov       edx,1
       test      eax,eax
       cmove     ecx,edx
       mov       [rbx+32],cl
M10_L04:
       cmp       byte ptr [rbx+32],2
       jne       short M10_L05
       movzx     ecx,byte ptr [rbp+38]
       mov       [rsp+20],ecx
       mov       rcx,rsi
       mov       edx,edi
       mov       r8,r14
       mov       r9d,[rbp+30]
       call      qword ptr [7FFF58E37600]
       jmp       short M10_L02
M10_L05:
       movzx     ecx,byte ptr [rbp+38]
       mov       [rsp+20],ecx
       mov       rcx,rsi
       mov       edx,edi
       mov       r8,r14
       mov       r9d,[rbp+30]
       call      qword ptr [7FFF58E37618]
       jmp       short M10_L02
; Total bytes of code 292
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

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.StringViewExtensionsBenchmarks.Utf8_Replace_CopyByte()
;         var dest = _destBytes.AsSpan(0, _utf8CsvInput.Length);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         ReadOnlyUtf8StringView.FromUtf8Span(_utf8CsvInput).Replace(dest, (byte)',', (byte)';');
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         return dest[6];
;         ^^^^^^^^^^^^^^^
       push      rbx
       sub       rsp,20
       mov       rax,[rcx+0A8]
       mov       rbx,[rcx+88]
       mov       ecx,[rbx+8]
       test      rax,rax
       je        near ptr M00_L05
       cmp       [rax+8],ecx
       jb        near ptr M00_L06
       add       rax,10
M00_L00:
       test      rbx,rbx
       je        near ptr M00_L07
       lea       rdx,[rbx+10]
       mov       r8d,[rbx+8]
M00_L01:
       mov       ebx,r8d
       test      rbx,rbx
       je        near ptr M00_L04
       mov       r10d,ecx
       cmp       rbx,r10
       ja        near ptr M00_L08
       mov       r10,rax
       sub       r10,rdx
       je        short M00_L02
       mov       r8d,r8d
       cmp       r10,r8
       jb        near ptr M00_L09
       mov       r8d,ecx
       neg       r8
       cmp       r8,r10
       jb        near ptr M00_L09
M00_L02:
       cmp       rbx,10
       jb        near ptr M00_L10
       xor       r8d,r8d
       cmp       rbx,20
       jb        near ptr M00_L14
       cmp       rbx,40
       jb        near ptr M00_L16
       add       rbx,0FFFFFFFFFFFFFFC0
       vbroadcastss zmm0,dword ptr [7FFF58AAACE8]
       vbroadcastss zmm1,dword ptr [7FFF58AAACEC]
M00_L03:
       vmovups   zmm2,[rdx+r8]
       vpcmpeqb  k1,zmm2,zmm0
       vpblendmb zmm2{k1},zmm2,zmm1
       vmovups   [rax+r8],zmm2
       add       r8,40
       cmp       r8,rbx
       jb        short M00_L03
       vmovups   zmm2,[rdx+rbx]
       vpcmpeqb  k1,zmm2,zmm0
       vpblendmb zmm0{k1},zmm2,zmm1
       vmovups   [rax+rbx],zmm0
M00_L04:
       cmp       ecx,6
       jbe       near ptr M00_L18
       movzx     eax,byte ptr [rax+6]
       vzeroupper
       add       rsp,20
       pop       rbx
       ret
M00_L05:
       test      ecx,ecx
       jne       short M00_L06
       xor       eax,eax
       xor       ecx,ecx
       jmp       near ptr M00_L00
M00_L06:
       call      qword ptr [7FFF58C07D50]
       int       3
M00_L07:
       xor       edx,edx
       xor       r8d,r8d
       jmp       near ptr M00_L01
M00_L08:
       call      qword ptr [7FFF58E24330]
       int       3
M00_L09:
       mov       ecx,48
       call      qword ptr [7FFF58E24348]
       int       3
M00_L10:
       xor       r8d,r8d
       cmp       r8,rbx
       jae       short M00_L04
M00_L11:
       movzx     r10d,byte ptr [rdx+r8]
       lea       r9,[rax+r8]
       cmp       r10d,2C
       je        short M00_L12
       jmp       short M00_L13
M00_L12:
       mov       r10d,3B
M00_L13:
       mov       [r9],r10b
       inc       r8
       cmp       r8,rbx
       jb        short M00_L11
       jmp       short M00_L04
M00_L14:
       lea       r10,[rbx-10]
       vbroadcastss xmm0,dword ptr [7FFF58AAACE8]
       vbroadcastss xmm1,dword ptr [7FFF58AAACEC]
M00_L15:
       vmovups   xmm2,[rdx+r8]
       vpcmpeqb  xmm3,xmm0,xmm2
       vpblendvb xmm2,xmm2,xmm1,xmm3
       vmovups   [rax+r8],xmm2
       add       r8,10
       cmp       r8,r10
       jb        short M00_L15
       vmovups   xmm2,[rdx+r10]
       vpcmpeqb  xmm0,xmm0,xmm2
       vpblendvb xmm0,xmm2,xmm1,xmm0
       vmovups   [rax+r10],xmm0
       jmp       near ptr M00_L04
M00_L16:
       lea       r10,[rbx-20]
       vbroadcastss ymm0,dword ptr [7FFF58AAACE8]
       vbroadcastss ymm1,dword ptr [7FFF58AAACEC]
M00_L17:
       vmovups   ymm2,[rdx+r8]
       vpcmpeqb  ymm3,ymm0,ymm2
       vpblendvb ymm2,ymm2,ymm1,ymm3
       vmovups   [rax+r8],ymm2
       add       r8,20
       cmp       r8,r10
       jb        short M00_L17
       vmovups   ymm2,[rdx+r10]
       vpcmpeqb  ymm0,ymm0,ymm2
       vpblendvb ymm0,ymm2,ymm1,ymm0
       vmovups   [rax+r10],ymm0
       jmp       near ptr M00_L04
M00_L18:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 519
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.StringViewExtensionsBenchmarks.Utf8_ReplaceAny_SearchValues()
;         var dest = _destBytes.AsSpan(0, _utf8CsvInput.Length);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         ReadOnlyUtf8StringView.FromUtf8Span(_utf8CsvInput).ReplaceAny(dest, SeparatorsSearchValues, (byte)'_');
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         return dest[6];
;         ^^^^^^^^^^^^^^^
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,30
       mov       rbx,[rcx+0A8]
       mov       rcx,[rcx+88]
       mov       esi,[rcx+8]
       test      rbx,rbx
       je        near ptr M00_L05
       cmp       [rbx+8],esi
       jb        near ptr M00_L09
       add       rbx,10
M00_L00:
       test      rcx,rcx
       je        near ptr M00_L06
       lea       rdx,[rcx+10]
       mov       edi,[rcx+8]
M00_L01:
       cmp       edi,esi
       jg        near ptr M00_L08
       cmp       rdx,rbx
       je        short M00_L02
       test      edi,edi
       je        short M00_L02
       test      esi,esi
       je        short M00_L02
       mov       rcx,rbx
       sub       rcx,rdx
       mov       eax,edi
       cmp       rcx,rax
       jb        near ptr M00_L07
       mov       eax,esi
       neg       rax
       cmp       rax,rcx
       jb        near ptr M00_L07
M00_L02:
       mov       r8d,edi
       mov       rcx,rbx
       call      qword ptr [7FFF58A25818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rbp,rbx
       mov       r9,1BD7D4003E0
       mov       r14,[r9]
M00_L03:
       mov       r8,r14
       mov       [rsp+20],edi
       movzx     r9d,byte ptr [r8+0A]
       movzx     edx,byte ptr [r8+8]
       movzx     r8d,byte ptr [r8+9]
       mov       rcx,rbp
       call      qword ptr [7FFF58E14B28]; System.SpanHelpers.NonPackedIndexOfAnyValueType[[System.Byte, System.Private.CoreLib],[System.SpanHelpers+DontNegate`1[[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](Byte ByRef, Byte, Byte, Byte, Int32)
       test      eax,eax
       jl        short M00_L04
       cmp       eax,edi
       jae       short M00_L10
       mov       ecx,eax
       mov       byte ptr [rcx+rbp],5F
       inc       eax
       cmp       eax,edi
       ja        short M00_L09
       mov       ecx,eax
       add       rbp,rcx
       sub       edi,eax
       jmp       short M00_L03
M00_L04:
       cmp       esi,6
       jbe       short M00_L10
       movzx     eax,byte ptr [rbx+6]
       add       rsp,30
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M00_L05:
       test      esi,esi
       jne       short M00_L09
       xor       ebx,ebx
       xor       esi,esi
       jmp       near ptr M00_L00
M00_L06:
       xor       edx,edx
       xor       edi,edi
       jmp       near ptr M00_L01
M00_L07:
       mov       ecx,48
       call      qword ptr [7FFF58E14A38]
       int       3
M00_L08:
       call      qword ptr [7FFF58E14A08]
       int       3
M00_L09:
       call      qword ptr [7FFF58BF7D50]
       int       3
M00_L10:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 279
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
       jbe       near ptr M01_L05
       cmp       r8,40
       jbe       short M01_L04
       cmp       r8,800
       ja        near ptr M01_L10
       cmp       r8,100
       jae       near ptr M01_L08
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
       ja        short M01_L04
M01_L02:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
M01_L03:
       vzeroupper
       ret
M01_L04:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       jbe       short M01_L02
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       jbe       short M01_L02
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       short M01_L02
M01_L05:
       test      r8b,18
       je        short M01_L06
       mov       rdx,[rdx]
       mov       [rcx],rdx
       mov       rcx,[rax-8]
       mov       [r10-8],rcx
       jmp       short M01_L03
M01_L06:
       test      r8b,4
       je        short M01_L07
       mov       edx,[rdx]
       mov       [rcx],edx
       mov       ecx,[rax-4]
       mov       [r10-4],ecx
       jmp       short M01_L03
M01_L07:
       test      r8,r8
       je        short M01_L03
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M01_L03
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       short M01_L03
M01_L08:
       mov       r9,rcx
       and       r9,3F
       neg       r9
       add       r9,40
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rdx,r9
       add       rcx,r9
       sub       r8,r9
       jmp       near ptr M01_L00
M01_L09:
       cmp       rcx,rdx
       jne       short M01_L10
       cmp       [rdx],dl
       jmp       near ptr M01_L03
M01_L10:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFF58A266E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 313
```
```assembly
; System.SpanHelpers.NonPackedIndexOfAnyValueType[[System.Byte, System.Private.CoreLib],[System.SpanHelpers+DontNegate`1[[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](Byte ByRef, Byte, Byte, Byte, Int32)
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       mov       eax,[rsp+48]
       cmp       eax,10
       jl        near ptr M02_L06
       cmp       eax,40
       jge       near ptr M02_L04
       cmp       eax,20
       jl        short M02_L02
       movzx     r10d,dl
       vpbroadcastb ymm0,r10d
       movzx     r11d,r8b
       vpbroadcastb ymm1,r11d
       movzx     ebx,r9b
       vpbroadcastb ymm2,ebx
       mov       rdx,rcx
       lea       r10d,[rax-20]
       movsxd    r8,r10d
       add       r8,rdx
M02_L00:
       vmovups   ymm3,[rdx]
       vpcmpeqb  ymm4,ymm3,ymm0
       vpcmpeqb  ymm5,ymm3,ymm1
       vpcmpeqb  ymm3,ymm3,ymm2
       vpternlogd ymm3,ymm5,ymm4,0FE
       vptest    ymm3,ymm3
       je        near ptr M02_L23
       mov       rax,rdx
       sub       rax,rcx
       vpmovmskb r8d,ymm3
       xor       ecx,ecx
       tzcnt     ecx,r8d
       add       eax,ecx
M02_L01:
       vzeroupper
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M02_L02:
       movzx     r10d,dl
       vpbroadcastb xmm0,r10d
       movzx     r11d,r8b
       vpbroadcastb xmm1,r11d
       movzx     ebx,r9b
       vpbroadcastb xmm2,ebx
       mov       rdx,rcx
       lea       r10d,[rax-10]
       movsxd    r8,r10d
       add       r8,rdx
M02_L03:
       vmovups   xmm3,[rdx]
       vpcmpeqb  xmm4,xmm3,xmm0
       vpcmpeqb  xmm5,xmm3,xmm1
       vpcmpeqb  xmm3,xmm3,xmm2
       vpternlogd xmm3,xmm5,xmm4,0FE
       vptest    xmm3,xmm3
       je        near ptr M02_L24
       mov       rax,rdx
       sub       rax,rcx
       vpmovmskb r8d,xmm3
       xor       ecx,ecx
       tzcnt     ecx,r8d
       add       eax,ecx
       jmp       short M02_L01
M02_L04:
       movzx     r10d,dl
       vpbroadcastb zmm0,r10d
       movzx     r11d,r8b
       vpbroadcastb zmm1,r11d
       movzx     ebx,r9b
       vpbroadcastb zmm2,ebx
       mov       rdx,rcx
       lea       r10d,[rax-40]
       movsxd    r8,r10d
       add       r8,rdx
M02_L05:
       vmovups   zmm3,[rdx]
       vpcmpeqb  k1,zmm3,zmm0
       vpcmpeqb  k2,zmm3,zmm1
       korq      k1,k1,k2
       vpcmpeqb  k2,zmm3,zmm2
       korq      k1,k1,k2
       vpmovm2b  zmm4,k1
       vptestmb  k1,zmm4,zmm4
       kortestq  k1,k1
       je        near ptr M02_L22
       mov       rax,rdx
       sub       rax,rcx
       vpmovb2m  k1,zmm4
       kmovq     r8,k1
       xor       ecx,ecx
       tzcnt     rcx,r8
       add       eax,ecx
       jmp       near ptr M02_L01
M02_L06:
       xor       r10d,r10d
       cmp       eax,8
       jl        near ptr M02_L10
M02_L07:
       add       eax,0FFFFFFF8
       lea       rsi,[rcx+r10]
       movzx     edi,byte ptr [rsi]
       movzx     r11d,dl
       cmp       edi,r11d
       je        near ptr M02_L21
       movzx     ebx,r8b
       cmp       edi,ebx
       je        near ptr M02_L21
       movzx     ebp,r9b
       cmp       edi,ebp
       je        near ptr M02_L21
       movzx     edi,byte ptr [rsi+1]
       cmp       edi,r11d
       je        near ptr M02_L18
       cmp       edi,ebx
       je        near ptr M02_L18
       cmp       edi,ebp
       je        near ptr M02_L18
       movzx     edi,byte ptr [rsi+2]
       cmp       edi,r11d
       je        near ptr M02_L19
       cmp       edi,ebx
       je        near ptr M02_L19
       cmp       edi,ebp
       je        near ptr M02_L19
       movzx     edi,byte ptr [rsi+3]
       cmp       edi,r11d
       je        near ptr M02_L20
       cmp       edi,ebx
       je        near ptr M02_L20
       cmp       edi,ebp
       je        near ptr M02_L20
       movzx     edi,byte ptr [rsi+4]
       cmp       edi,r11d
       je        near ptr M02_L13
       cmp       edi,ebx
       je        near ptr M02_L13
       cmp       edi,ebp
       je        near ptr M02_L13
       movzx     edi,byte ptr [rsi+5]
       cmp       edi,r11d
       je        near ptr M02_L14
       cmp       edi,ebx
       je        near ptr M02_L14
       cmp       edi,ebp
       je        near ptr M02_L14
       movzx     edi,byte ptr [rsi+6]
       cmp       edi,r11d
       jne       near ptr M02_L15
M02_L08:
       lea       eax,[r10+6]
       jmp       near ptr M02_L01
M02_L09:
       add       eax,0FFFFFFFC
       lea       r11,[rcx+r10]
       movzx     edi,byte ptr [r11]
       movzx     ebx,dl
       cmp       edi,ebx
       je        near ptr M02_L21
       movzx     ebp,r8b
       cmp       edi,ebp
       je        near ptr M02_L21
       movzx     esi,r9b
       cmp       edi,esi
       je        near ptr M02_L21
       movzx     edi,byte ptr [r11+1]
       cmp       edi,ebx
       je        near ptr M02_L18
       cmp       edi,ebp
       je        near ptr M02_L18
       cmp       edi,esi
       je        near ptr M02_L18
       movzx     edi,byte ptr [r11+2]
       cmp       edi,ebx
       je        near ptr M02_L19
       cmp       edi,ebp
       je        near ptr M02_L19
       cmp       edi,esi
       je        near ptr M02_L19
       movzx     edi,byte ptr [r11+3]
       cmp       edi,ebx
       je        near ptr M02_L20
       cmp       edi,ebp
       je        near ptr M02_L20
       cmp       edi,esi
       je        near ptr M02_L20
       add       r10,4
M02_L10:
       cmp       eax,4
       jge       near ptr M02_L09
       test      eax,eax
       jle       short M02_L12
       movzx     ebx,dl
M02_L11:
       dec       eax
       movzx     edi,byte ptr [rcx+r10]
       cmp       edi,ebx
       je        near ptr M02_L21
       movzx     ebp,r8b
       cmp       edi,ebp
       je        near ptr M02_L21
       movzx     esi,r9b
       cmp       edi,esi
       je        near ptr M02_L21
       inc       r10
       test      eax,eax
       jg        short M02_L11
M02_L12:
       mov       eax,0FFFFFFFF
       vzeroupper
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M02_L13:
       lea       eax,[r10+4]
       jmp       near ptr M02_L01
M02_L14:
       lea       eax,[r10+5]
       jmp       near ptr M02_L01
M02_L15:
       cmp       edi,ebx
       je        near ptr M02_L08
       cmp       edi,ebp
       je        near ptr M02_L08
       movzx     edi,byte ptr [rsi+7]
       cmp       edi,r11d
       je        short M02_L16
       cmp       edi,ebx
       je        short M02_L16
       cmp       edi,ebp
       sete      r11b
       movzx     r11d,r11b
       test      r11d,r11d
       je        short M02_L17
M02_L16:
       lea       eax,[r10+7]
       jmp       near ptr M02_L01
M02_L17:
       add       r10,8
       cmp       eax,8
       jge       near ptr M02_L07
       jmp       near ptr M02_L10
M02_L18:
       lea       eax,[r10+1]
       jmp       near ptr M02_L01
M02_L19:
       lea       eax,[r10+2]
       jmp       near ptr M02_L01
M02_L20:
       lea       eax,[r10+3]
       jmp       near ptr M02_L01
M02_L21:
       mov       eax,r10d
       jmp       near ptr M02_L01
M02_L22:
       add       rdx,40
       cmp       rdx,r8
       jbe       near ptr M02_L05
       mov       eax,eax
       test      al,3F
       je        near ptr M02_L12
       vmovups   zmm3,[r8]
       vpcmpeqb  k1,zmm3,zmm0
       vpcmpeqb  k2,zmm3,zmm1
       korq      k1,k1,k2
       vpcmpeqb  k2,zmm3,zmm2
       korq      k1,k1,k2
       vpmovm2b  zmm4,k1
       vptestmb  k1,zmm4,zmm4
       kortestq  k1,k1
       je        near ptr M02_L12
       sub       r8,rcx
       vpmovb2m  k1,zmm4
       kmovq     rcx,k1
       xor       eax,eax
       tzcnt     rax,rcx
       add       eax,r8d
       jmp       near ptr M02_L01
M02_L23:
       add       rdx,20
       cmp       rdx,r8
       jbe       near ptr M02_L00
       mov       r11d,eax
       test      r11b,1F
       je        near ptr M02_L12
       vmovups   ymm3,[r8]
       vpcmpeqb  ymm0,ymm3,ymm0
       vpcmpeqb  ymm1,ymm3,ymm1
       vpcmpeqb  ymm3,ymm3,ymm2
       vpternlogd ymm3,ymm1,ymm0,0FE
       vptest    ymm3,ymm3
       je        near ptr M02_L12
       sub       r8,rcx
       vpmovmskb r9d,ymm3
       xor       eax,eax
       tzcnt     eax,r9d
       add       eax,r8d
       jmp       near ptr M02_L01
M02_L24:
       add       rdx,10
       cmp       rdx,r8
       jbe       near ptr M02_L03
       mov       r11d,eax
       test      r11b,0F
       je        near ptr M02_L12
       vmovups   xmm3,[r8]
       vpcmpeqb  xmm0,xmm3,xmm0
       vpcmpeqb  xmm1,xmm3,xmm1
       vpcmpeqb  xmm3,xmm3,xmm2
       vpternlogd xmm3,xmm1,xmm0,0FE
       vptest    xmm3,xmm3
       je        near ptr M02_L12
       sub       r8,rcx
       vpmovmskb r9d,xmm3
       xor       eax,eax
       tzcnt     eax,r9d
       add       eax,r8d
       jmp       near ptr M02_L01
; Total bytes of code 1209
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

