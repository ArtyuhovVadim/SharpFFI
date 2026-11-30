## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.Utf8StringBenchmarks.FromString()
;     public Utf8String FromString() => Utf8String.FromString(_str);
;                                       ^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,78
       lea       rbp,[rsp+0B0]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-60],ymm4
       xor       eax,eax
       mov       [rbp-40],rax
       mov       r8,[rcx+8]
       test      r8,r8
       je        near ptr M00_L05
       lea       rbx,[r8+0C]
       mov       esi,[r8+8]
       test      esi,esi
       je        near ptr M00_L06
       mov       r8,22FB4400108
       mov       rdi,[r8]
       mov       r14,rdi
       mov       [rbp-40],rbx
       mov       r15,rbx
       lea       r8,[rbp-48]
       lea       r9,[rbp-50]
       mov       rcx,r15
       mov       edx,esi
       call      qword ptr [7FFF58687AE0]; System.Text.Unicode.Utf16Utility.GetPointerToFirstInvalidChar(Char*, Int32, Int64 ByRef, Int32 ByRef)
       sub       rax,r15
       mov       r9,rax
       shr       r9,3F
       add       r9,rax
       sar       r9,1
       movsxd    r13,r9d
       add       r13,[rbp-48]
       cmp       r13,7FFFFFFF
       ja        near ptr M00_L08
       cmp       r9d,esi
       jne       near ptr M00_L07
M00_L00:
       xor       edx,edx
       mov       [rbp-40],rdx
       lea       ecx,[r13+1]
       cmp       ecx,800
       jge       near ptr M00_L09
       movsxd    rdx,ecx
       mov       rcx,offset MT_System.Byte[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r14,rax
M00_L01:
       test      r14,r14
       je        near ptr M00_L10
       cmp       [r14+8],r13d
       jb        near ptr M00_L11
       lea       r15,[r14+10]
       mov       r12d,r13d
M00_L02:
       mov       [rbp-58],rbx
       mov       [rbp-60],r15
       lea       rcx,[rbp-68]
       mov       [rsp+20],rcx
       lea       rcx,[rbp-70]
       mov       [rsp+28],rcx
       mov       rcx,rbx
       mov       edx,esi
       mov       r8,r15
       mov       r9d,r12d
       call      qword ptr [7FFF58687C00]; System.Text.Unicode.Utf8Utility.TranscodeToUtf8(Char*, Int32, Byte*, Int32, Char* ByRef, Byte* ByRef)
       mov       rcx,[rbp-68]
       sub       rcx,rbx
       mov       rdx,rcx
       shr       rdx,3F
       add       rcx,rdx
       sar       rcx,1
       mov       edx,[rbp-70]
       sub       edx,r15d
       cmp       ecx,esi
       jne       near ptr M00_L12
M00_L03:
       xor       eax,eax
       mov       [rbp-58],rax
       mov       [rbp-60],rax
       cmp       r13d,[r14+8]
       jae       near ptr M00_L13
       mov       eax,r13d
       mov       byte ptr [r14+rax+10],0
M00_L04:
       mov       rax,r14
       add       rsp,78
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L05:
       mov       ecx,1
       mov       rdx,7FFF588C8A48
       call      qword ptr [7FFF5868F210]
       mov       rcx,rax
       call      qword ptr [7FFF58A86790]
       int       3
M00_L06:
       call      qword ptr [7FFF589F6CB8]
       mov       r14,rax
       jmp       short M00_L04
M00_L07:
       mov       rcx,r14
       mov       rdx,r15
       mov       r8d,esi
       call      qword ptr [7FFF58A867A8]
       add       r13d,eax
       jns       near ptr M00_L00
M00_L08:
       call      qword ptr [7FFF58A867C0]
       int       3
M00_L09:
       xor       edx,edx
       call      qword ptr [7FFF58A86640]
       mov       r14,rax
       jmp       near ptr M00_L01
M00_L10:
       test      r13d,r13d
       jne       short M00_L11
       xor       r15d,r15d
       xor       r12d,r12d
       jmp       near ptr M00_L02
M00_L11:
       call      qword ptr [7FFF58857D50]
       int       3
M00_L12:
       mov       [rsp+20],r12d
       mov       [rsp+28],ecx
       mov       [rsp+30],edx
       mov       dword ptr [rsp+38],1
       mov       rcx,rdi
       mov       rdx,rbx
       mov       r8d,esi
       mov       r9,r15
       call      qword ptr [7FFF58A86778]
       jmp       near ptr M00_L03
M00_L13:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 512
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
       vbroadcastss zmm0,dword ptr [7FFF586FBB40]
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
       vbroadcastss xmm0,dword ptr [7FFF586FBB40]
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
       vbroadcastss ymm0,dword ptr [7FFF586FBB40]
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
       vbroadcastss xmm0,dword ptr [7FFF586FBB44]
       lea       rdx,[r11-10]
M01_L18:
       vmovups   xmm1,[rcx]
       add       rcx,10
       vpaddusw  xmm2,xmm1,xmm0
       vpminuw   xmm3,xmm1,[7FFF586FBB50]
       vpor      xmm2,xmm2,xmm3
       vpmovmskb ebx,xmm2
       popcnt    ebx,ebx
       vpaddw    xmm2,xmm1,[7FFF586FBB60]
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
       jae       near ptr M02_L05
M02_L00:
       sub       rax,r10
       cmp       rax,4
       jb        short M02_L02
       lea       r11,[r10+rax-4]
       mov       rbx,[rcx+r10*2]
       mov       rsi,0FF80FF80FF80FF80
       test      rsi,rbx
       jne       near ptr M02_L28
       xchg      ax,ax
M02_L01:
       vmovq     xmm0,rbx
       vpackuswb xmm0,xmm0,xmm0
       vmovd     dword ptr [r8+r10],xmm0
       add       r10,4
       cmp       r10,r11
       ja        short M02_L02
       mov       rbx,[rcx+r10*2]
       mov       rsi,0FF80FF80FF80FF80
       test      rsi,rbx
       jne       near ptr M02_L28
       jmp       short M02_L01
M02_L02:
       test      al,2
       jne       near ptr M02_L26
M02_L03:
       test      al,1
       jne       near ptr M02_L27
M02_L04:
       lea       rcx,[rcx+r10*2]
       add       r8,r10
       cmp       r10d,edx
       jne       near ptr M02_L32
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
M02_L05:
       mov       r11,[rcx]
       mov       rbx,0FF80FF80FF80FF80
       test      rbx,r11
       mov       rbx,r11
       jne       near ptr M02_L28
       cmp       rax,80
       jb        near ptr M02_L12
       mov       r10,rcx
       vmovups   zmm0,[r10]
       vptestmd  k1,zmm0,dword bcst [7FFF586FC900]
       kortestw  k1,k1
       je        short M02_L06
       xor       r10d,r10d
       jmp       near ptr M02_L11
M02_L06:
       mov       r11,r8
       vpackuswb zmm0,zmm0,zmm0
       vmovups   zmm1,[7FFF586FC940]
       vpermq    zmm0,zmm1,zmm0
       vmovups   [r11],ymm0
       mov       ebx,20
       test      r8b,20
       jne       short M02_L07
       vmovups   zmm0,[r10+40]
       vptestmd  k1,zmm0,dword bcst [7FFF586FC900]
       kortestw  k1,k1
       jne       near ptr M02_L09
       vpackuswb zmm0,zmm0,zmm0
       vmovups   zmm1,[7FFF586FC940]
       vpermq    zmm0,zmm1,zmm0
       vmovups   [r11+20],ymm0
M02_L07:
       mov       rbx,r8
       and       rbx,3F
       neg       rbx
       add       rbx,40
       lea       rsi,[rax-40]
M02_L08:
       vmovups   zmm0,[r10+rbx*2]
       vmovups   zmm1,[r10+rbx*2+40]
       vmovaps   zmm2,zmm0
       vpternlogd zmm2,zmm1,dword bcst [7FFF586FC900],0A8
       vptestmw  k1,zmm2,zmm2
       kortestd  k1,k1
       jne       short M02_L10
       vpackuswb zmm0,zmm0,zmm1
       vmovups   zmm1,[7FFF586FC940]
       vpermq    zmm0,zmm1,zmm0
       vmovups   [r11+rbx],zmm0
       add       rbx,40
       cmp       rbx,rsi
       jbe       short M02_L08
M02_L09:
       mov       r10,rbx
       jmp       short M02_L11
M02_L10:
       vptestmd  k1,zmm0,dword bcst [7FFF586FC900]
       kortestw  k1,k1
       jne       short M02_L09
       vpackuswb zmm0,zmm0,zmm0
       vmovups   zmm1,[7FFF586FC940]
       vpermq    zmm0,zmm1,zmm0
       vmovups   [r11+rbx],ymm0
       add       rbx,20
       jmp       short M02_L09
M02_L11:
       jmp       near ptr M02_L00
M02_L12:
       cmp       rax,40
       jb        near ptr M02_L19
       mov       r10,rcx
       vmovups   ymm0,[r10]
       vptest    ymm0,ymmword ptr [7FFF586FC980]
       je        short M02_L13
       xor       r10d,r10d
       jmp       near ptr M02_L18
M02_L13:
       mov       r11,r8
       vpackuswb ymm0,ymm0,ymm0
       vpermq    ymm0,ymm0,0D8
       vmovups   [r11],xmm0
       mov       ebx,10
       test      r8b,10
       jne       short M02_L14
       vmovups   ymm0,[r10+20]
       vptest    ymm0,ymmword ptr [7FFF586FC980]
       jne       short M02_L16
       vpackuswb ymm0,ymm0,ymm0
       vpermq    ymm0,ymm0,0D8
       vmovups   [r11+10],xmm0
M02_L14:
       mov       rbx,r8
       and       rbx,1F
       neg       rbx
       add       rbx,20
       lea       rsi,[rax-20]
M02_L15:
       vmovups   ymm0,[r10+rbx*2]
       vmovups   ymm1,[r10+rbx*2+20]
       vmovaps   ymm2,ymm0
       vpternlogd ymm2,ymm1,dword bcst [7FFF586FC900],0A8
       vptest    ymm2,ymm2
       jne       short M02_L17
       vpackuswb ymm0,ymm0,ymm1
       vpermq    ymm0,ymm0,0D8
       vmovups   [r11+rbx],ymm0
       add       rbx,20
       cmp       rbx,rsi
       jbe       short M02_L15
M02_L16:
       mov       r10,rbx
       jmp       short M02_L18
M02_L17:
       vptest    ymm0,ymmword ptr [7FFF586FC980]
       jne       short M02_L16
       vpackuswb ymm0,ymm0,ymm0
       vpermq    ymm0,ymm0,0D8
       vmovups   [r11+rbx],xmm0
       add       rbx,10
       jmp       short M02_L16
M02_L18:
       jmp       near ptr M02_L00
M02_L19:
       mov       r10,rcx
       vmovups   xmm0,[r10]
       vptest    xmm0,xmmword ptr [7FFF586FC980]
       je        short M02_L20
       xor       r10d,r10d
       jmp       near ptr M02_L25
M02_L20:
       mov       r11,r8
       vpackuswb xmm0,xmm0,xmm0
       vmovsd    qword ptr [r11],xmm0
       mov       ebx,8
       test      r8b,8
       jne       short M02_L21
       vmovups   xmm0,[r10+10]
       vptest    xmm0,xmmword ptr [7FFF586FC980]
       jne       short M02_L23
       vpackuswb xmm0,xmm0,xmm0
       vmovsd    qword ptr [r11+8],xmm0
M02_L21:
       mov       rbx,r8
       and       rbx,0F
       neg       rbx
       add       rbx,10
       lea       rsi,[rax-10]
M02_L22:
       vmovups   xmm0,[r10+rbx*2]
       vmovups   xmm1,[r10+rbx*2+10]
       vmovaps   xmm2,xmm0
       vpternlogd xmm2,xmm1,dword bcst [7FFF586FC900],0A8
       vptest    xmm2,xmm2
       jne       short M02_L24
       vpackuswb xmm0,xmm0,xmm1
       vmovups   [r11+rbx],xmm0
       add       rbx,10
       cmp       rbx,rsi
       jbe       short M02_L22
M02_L23:
       mov       r10,rbx
       jmp       short M02_L25
M02_L24:
       vptest    xmm0,xmmword ptr [7FFF586FC980]
       jne       short M02_L23
       vpackuswb xmm0,xmm0,xmm0
       vmovsd    qword ptr [r11+rbx],xmm0
       add       rbx,8
       jmp       short M02_L23
M02_L25:
       jmp       near ptr M02_L00
M02_L26:
       mov       r11d,[rcx+r10*2]
       test      r11d,0FF80FF80
       jne       short M02_L29
       lea       rbx,[r8+r10]
       mov       [rbx],r11b
       shr       r11d,10
       mov       [rbx+1],r11b
       add       r10,2
       jmp       near ptr M02_L03
M02_L27:
       movzx     r11d,word ptr [rcx+r10*2]
       cmp       r11d,7F
       ja        near ptr M02_L04
       jmp       short M02_L30
M02_L28:
       mov       eax,ebx
       test      eax,0FF80FF80
       jne       short M02_L31
       lea       r11,[r8+r10]
       mov       [r11],al
       shr       eax,10
       mov       [r11+1],al
       shr       rbx,20
       mov       eax,ebx
       add       r10,2
       mov       r11d,eax
M02_L29:
       test      r11d,0FF80
       jne       near ptr M02_L04
M02_L30:
       mov       [r8+r10],r11b
       inc       r10
       jmp       near ptr M02_L04
M02_L31:
       mov       r11d,eax
       jmp       short M02_L29
M02_L32:
       sub       edx,r10d
       sub       r9d,r10d
       cmp       edx,2
       jl        near ptr M02_L69
       mov       eax,edx
       lea       rax,[rcx+rax*2-4]
M02_L33:
       mov       r10d,[rcx]
       jmp       near ptr M02_L58
M02_L34:
       cmp       r9d,2
       jl        near ptr M02_L70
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
       jle       short M02_L35
       jmp       short M02_L36
M02_L35:
       mov       rbx,r10
M02_L36:
       mov       r10d,ebx
       shr       r10d,3
       xor       esi,esi
       jmp       short M02_L38
M02_L37:
       vmovups   xmm0,[rcx]
       vptest    xmm0,xmmword ptr [7FFF586FC980]
       jne       short M02_L39
       vpackuswb xmm0,xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       add       rcx,10
       add       r8,8
       inc       esi
M02_L38:
       cmp       esi,r10d
       jb        short M02_L37
       lea       r10d,[rsi*8]
       sub       r9d,r10d
       test      bl,4
       je        near ptr M02_L66
       mov       r10,[rcx]
       mov       rbx,0FF80FF80FF80FF80
       test      rbx,r10
       jne       short M02_L40
       jmp       near ptr M02_L61
M02_L39:
       lea       r10d,[rsi*8]
       sub       r9d,r10d
       vmovq     r10,xmm0
       mov       rsi,0FF80FF80FF80FF80
       test      rsi,r10
       jne       short M02_L40
       vpackuswb xmm1,xmm0,xmm0
       vmovd     dword ptr [r8],xmm1
       add       rcx,8
       add       r8,4
       add       r9d,0FFFFFFFC
       vpextrq   r10,xmm0,1
M02_L40:
       mov       ebx,r10d
       test      ebx,0FF80FF80
       jne       short M02_L41
       mov       esi,ebx
       shr       esi,8
       or        esi,ebx
       mov       [r8],si
       add       rcx,4
       add       r8,2
       add       r9d,0FFFFFFFE
       shr       r10,20
       mov       ebx,r10d
M02_L41:
       test      ebx,0FF80
       jne       short M02_L42
       test      r9d,r9d
       je        near ptr M02_L77
       jmp       short M02_L43
M02_L42:
       test      ebx,0F800
       jne       near ptr M02_L59
       jmp       near ptr M02_L47
M02_L43:
       mov       [r8],bl
       add       rcx,2
       inc       r8
       dec       r9d
       cmp       rcx,rax
       ja        near ptr M02_L68
       mov       ebx,[rcx]
       jmp       short M02_L42
M02_L44:
       cmp       r9d,2
       jl        near ptr M02_L77
       jmp       short M02_L48
M02_L45:
       cmp       r9d,4
       jl        short M02_L46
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
       ja        near ptr M02_L68
       mov       ebx,[rcx]
       lea       r10d,[rbx-80]
       movzx     r10d,r10w
       cmp       r10d,780
       jl        short M02_L47
       mov       r10d,ebx
       jmp       near ptr M02_L58
M02_L46:
       mov       r10d,ebx
       jmp       near ptr M02_L70
M02_L47:
       lea       r10d,[rbx-800000]
       cmp       r10d,77FFFFF
       jbe       short M02_L45
       jmp       short M02_L44
M02_L48:
       lea       r10d,[rbx*4]
       and       r10d,1F00
       mov       esi,ebx
       and       esi,3F
       lea       r10d,[r10+rsi+0C080]
       movbe     [r8],r10w
       cmp       ebx,800000
       jb        short M02_L49
       add       rcx,2
       add       r8,2
       add       r9d,0FFFFFFFE
       cmp       rcx,rax
       ja        near ptr M02_L68
       jmp       short M02_L50
M02_L49:
       cmp       r9d,3
       jl        near ptr M02_L67
       jmp       near ptr M02_L62
M02_L50:
       mov       ebx,[rcx]
       jmp       near ptr M02_L59
M02_L51:
       test      ebx,0F8000000
       jne       short M02_L53
       jmp       short M02_L54
M02_L52:
       lea       r10d,[rbx+23FF2800]
       test      r10d,0FC00FC00
       je        near ptr M02_L64
       jmp       near ptr M02_L63
M02_L53:
       lea       r10d,[rbx+28000000]
       cmp       r10d,8000000
       jb        short M02_L54
       cmp       r9d,6
       jge       short M02_L55
M02_L54:
       cmp       r9d,3
       jl        near ptr M02_L77
       jmp       near ptr M02_L56
M02_L55:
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
       ja        near ptr M02_L68
       mov       ebx,[rcx]
       test      ebx,0F800
       jne       near ptr M02_L59
       mov       r10d,ebx
       jmp       near ptr M02_L58
M02_L56:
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
       jb        short M02_L57
       cmp       rcx,rax
       ja        near ptr M02_L68
       jmp       short M02_L60
M02_L57:
       test      r9d,r9d
       je        near ptr M02_L77
       mov       r10d,ebx
       shr       r10d,10
       mov       [r8],r10b
       add       rcx,2
       inc       r8
       dec       r9d
       cmp       rcx,rax
       ja        near ptr M02_L68
       mov       ebx,[rcx]
       test      ebx,0F800
       jne       short M02_L59
       mov       r10d,ebx
M02_L58:
       test      r10d,0FF80FF80
       je        near ptr M02_L34
       mov       ebx,r10d
       jmp       near ptr M02_L41
M02_L59:
       lea       r10d,[rbx-0D800]
       test      r10d,0F800
       je        near ptr M02_L52
       jmp       near ptr M02_L51
M02_L60:
       mov       ebx,[rcx]
       jmp       near ptr M02_L41
M02_L61:
       vmovq     xmm0,r10
       vpackuswb xmm0,xmm0,xmm0
       vmovd     dword ptr [r8],xmm0
       add       rcx,8
       jmp       short M02_L65
M02_L62:
       mov       r10d,ebx
       shr       r10d,10
       mov       [r8+2],r10b
       add       rcx,4
       add       r8,3
       add       r9d,0FFFFFFFD
       jmp       short M02_L66
M02_L63:
       mov       eax,3
       jmp       near ptr M02_L78
M02_L64:
       cmp       r9d,4
       jl        near ptr M02_L77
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
M02_L65:
       add       r8,4
       add       r9d,0FFFFFFFC
M02_L66:
       cmp       rcx,rax
       jbe       near ptr M02_L33
       jmp       short M02_L68
M02_L67:
       add       rcx,2
       add       r8,2
       jmp       near ptr M02_L77
M02_L68:
       sub       rax,rcx
       mov       rdx,rax
       shr       rdx,3F
       add       rdx,rax
       sar       rdx,1
       add       edx,2
M02_L69:
       test      edx,edx
       je        near ptr M02_L76
       movzx     r10d,word ptr [rcx]
       jmp       short M02_L71
M02_L70:
       movzx     r10d,r10w
M02_L71:
       cmp       r10d,7F
       ja        short M02_L72
       test      r9d,r9d
       je        near ptr M02_L77
       mov       [r8],r10b
       add       rcx,2
       inc       r8
       jmp       near ptr M02_L75
M02_L72:
       cmp       r10d,800
       jae       short M02_L73
       cmp       r9d,2
       jl        near ptr M02_L77
       mov       r9d,r10d
       and       r9d,3F
       or        r9d,0FFFFFF80
       mov       [r8+1],r9b
       shr       r10d,6
       or        r10d,0FFFFFFC0
       mov       [r8],r10b
       add       rcx,2
       add       r8,2
       jmp       short M02_L75
M02_L73:
       lea       eax,[r10-0D800]
       cmp       eax,7FF
       jbe       short M02_L74
       cmp       r9d,3
       jl        short M02_L77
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
       jmp       short M02_L75
M02_L74:
       cmp       r10d,0DBFF
       ja        near ptr M02_L63
       mov       eax,2
       jmp       short M02_L78
M02_L75:
       cmp       edx,1
       jg        short M02_L77
M02_L76:
       xor       eax,eax
       jmp       short M02_L78
M02_L77:
       mov       eax,1
M02_L78:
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

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.Utf8StringBenchmarks.Baseline_EncodingUtf8_GetBytes()
;     public byte[] Baseline_EncodingUtf8_GetBytes() => Encoding.UTF8.GetBytes(_str);
;                                                       ^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rdx,20B89800108
       mov       rax,[rdx]
       mov       rdx,[rcx+8]
       test      rdx,rdx
       je        short M00_L00
       cmp       dword ptr [rdx+8],20
       jg        short M00_L00
       mov       rcx,rax
       jmp       qword ptr [7FFF589F6C88]; System.Text.UTF8Encoding+UTF8EncodingSealed.GetBytesForSmallInput(System.String)
M00_L00:
       mov       rcx,rax
       jmp       qword ptr [7FFF586AF860]; Precode of System.Text.Encoding.GetBytes(System.String)
; Total bytes of code 46
```
```assembly
; System.Text.UTF8Encoding+UTF8EncodingSealed.GetBytesForSmallInput(System.String)
       push      rbp
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,68
       lea       rbp,[rsp+40]
       mov       rax,805D844DFC24
       mov       [rbp+8],rax
       mov       rbx,rcx
       test      [rsp],esp
       sub       rsp,60
       lea       rsi,[rsp+40]
       mov       edi,[rdx+8]
       add       rdx,0C
       mov       [rbp+20],rdx
       mov       r14,[rbp+20]
       cmp       [rbx],bl
       lea       rcx,[rbp+18]
       mov       [rsp+20],rcx
       lea       rcx,[rbp+10]
       mov       [rsp+28],rcx
       mov       rcx,r14
       mov       edx,edi
       mov       r8,rsi
       mov       r9d,60
       call      qword ptr [7FFF58677C00]; System.Text.Unicode.Utf8Utility.TranscodeToUtf8(Char*, Int32, Byte*, Int32, Char* ByRef, Byte* ByRef)
       mov       rcx,[rbp+18]
       sub       rcx,r14
       mov       rdx,rcx
       shr       rdx,3F
       add       rcx,rdx
       sar       rcx,1
       mov       r15d,[rbp+10]
       sub       r15d,esi
       cmp       ecx,edi
       jne       short M01_L03
M01_L00:
       xor       edx,edx
       mov       [rbp+20],rdx
       test      r15d,r15d
       je        near ptr M01_L04
       movsxd    rdx,r15d
       mov       rcx,offset MT_System.Byte[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbx,rax
       mov       r8d,r15d
       lea       rcx,[rbx+10]
       mov       rdx,rsi
       call      qword ptr [7FFF58675818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M01_L01:
       mov       rax,rbx
       mov       r8,805D844DFC24
       cmp       [rbp+8],r8
       je        short M01_L02
       call      CORINFO_HELP_FAIL_FAST
M01_L02:
       nop
       lea       rsp,[rbp+28]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L03:
       mov       dword ptr [rsp+20],60
       mov       [rsp+28],ecx
       mov       [rsp+30],r15d
       mov       dword ptr [rsp+38],1
       mov       rcx,rbx
       mov       rdx,r14
       mov       r8d,edi
       mov       r9,rsi
       call      qword ptr [7FFF58A764F0]
       mov       r15d,eax
       jmp       near ptr M01_L00
M01_L04:
       test      byte ptr [7FFF58A5C398],1
       jne       short M01_L05
       mov       rcx,offset MT_System.Array+EmptyArray<System.Byte>
       call      qword ptr [7FFF58675728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
M01_L05:
       mov       rax,20B89801348
       mov       rbx,[rax]
       jmp       near ptr M01_L01
; Total bytes of code 316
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
       jae       near ptr M02_L05
M02_L00:
       sub       rax,r10
       cmp       rax,4
       jb        short M02_L02
       lea       r11,[r10+rax-4]
       mov       rbx,[rcx+r10*2]
       mov       rsi,0FF80FF80FF80FF80
       test      rsi,rbx
       jne       near ptr M02_L28
       xchg      ax,ax
M02_L01:
       vmovq     xmm0,rbx
       vpackuswb xmm0,xmm0,xmm0
       vmovd     dword ptr [r8+r10],xmm0
       add       r10,4
       cmp       r10,r11
       ja        short M02_L02
       mov       rbx,[rcx+r10*2]
       mov       rsi,0FF80FF80FF80FF80
       test      rsi,rbx
       jne       near ptr M02_L28
       jmp       short M02_L01
M02_L02:
       test      al,2
       jne       near ptr M02_L26
M02_L03:
       test      al,1
       jne       near ptr M02_L27
M02_L04:
       lea       rcx,[rcx+r10*2]
       add       r8,r10
       cmp       r10d,edx
       jne       near ptr M02_L32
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
M02_L05:
       mov       r11,[rcx]
       mov       rbx,0FF80FF80FF80FF80
       test      rbx,r11
       mov       rbx,r11
       jne       near ptr M02_L28
       cmp       rax,80
       jb        near ptr M02_L12
       mov       r10,rcx
       vmovups   zmm0,[r10]
       vptestmd  k1,zmm0,dword bcst [7FFF586EC240]
       kortestw  k1,k1
       je        short M02_L06
       xor       r10d,r10d
       jmp       near ptr M02_L11
M02_L06:
       mov       r11,r8
       vpackuswb zmm0,zmm0,zmm0
       vmovups   zmm1,[7FFF586EC280]
       vpermq    zmm0,zmm1,zmm0
       vmovups   [r11],ymm0
       mov       ebx,20
       test      r8b,20
       jne       short M02_L07
       vmovups   zmm0,[r10+40]
       vptestmd  k1,zmm0,dword bcst [7FFF586EC240]
       kortestw  k1,k1
       jne       near ptr M02_L09
       vpackuswb zmm0,zmm0,zmm0
       vmovups   zmm1,[7FFF586EC280]
       vpermq    zmm0,zmm1,zmm0
       vmovups   [r11+20],ymm0
M02_L07:
       mov       rbx,r8
       and       rbx,3F
       neg       rbx
       add       rbx,40
       lea       rsi,[rax-40]
M02_L08:
       vmovups   zmm0,[r10+rbx*2]
       vmovups   zmm1,[r10+rbx*2+40]
       vmovaps   zmm2,zmm0
       vpternlogd zmm2,zmm1,dword bcst [7FFF586EC240],0A8
       vptestmw  k1,zmm2,zmm2
       kortestd  k1,k1
       jne       short M02_L10
       vpackuswb zmm0,zmm0,zmm1
       vmovups   zmm1,[7FFF586EC280]
       vpermq    zmm0,zmm1,zmm0
       vmovups   [r11+rbx],zmm0
       add       rbx,40
       cmp       rbx,rsi
       jbe       short M02_L08
M02_L09:
       mov       r10,rbx
       jmp       short M02_L11
M02_L10:
       vptestmd  k1,zmm0,dword bcst [7FFF586EC240]
       kortestw  k1,k1
       jne       short M02_L09
       vpackuswb zmm0,zmm0,zmm0
       vmovups   zmm1,[7FFF586EC280]
       vpermq    zmm0,zmm1,zmm0
       vmovups   [r11+rbx],ymm0
       add       rbx,20
       jmp       short M02_L09
M02_L11:
       jmp       near ptr M02_L00
M02_L12:
       cmp       rax,40
       jb        near ptr M02_L19
       mov       r10,rcx
       vmovups   ymm0,[r10]
       vptest    ymm0,ymmword ptr [7FFF586EC2C0]
       je        short M02_L13
       xor       r10d,r10d
       jmp       near ptr M02_L18
M02_L13:
       mov       r11,r8
       vpackuswb ymm0,ymm0,ymm0
       vpermq    ymm0,ymm0,0D8
       vmovups   [r11],xmm0
       mov       ebx,10
       test      r8b,10
       jne       short M02_L14
       vmovups   ymm0,[r10+20]
       vptest    ymm0,ymmword ptr [7FFF586EC2C0]
       jne       short M02_L16
       vpackuswb ymm0,ymm0,ymm0
       vpermq    ymm0,ymm0,0D8
       vmovups   [r11+10],xmm0
M02_L14:
       mov       rbx,r8
       and       rbx,1F
       neg       rbx
       add       rbx,20
       lea       rsi,[rax-20]
M02_L15:
       vmovups   ymm0,[r10+rbx*2]
       vmovups   ymm1,[r10+rbx*2+20]
       vmovaps   ymm2,ymm0
       vpternlogd ymm2,ymm1,dword bcst [7FFF586EC240],0A8
       vptest    ymm2,ymm2
       jne       short M02_L17
       vpackuswb ymm0,ymm0,ymm1
       vpermq    ymm0,ymm0,0D8
       vmovups   [r11+rbx],ymm0
       add       rbx,20
       cmp       rbx,rsi
       jbe       short M02_L15
M02_L16:
       mov       r10,rbx
       jmp       short M02_L18
M02_L17:
       vptest    ymm0,ymmword ptr [7FFF586EC2C0]
       jne       short M02_L16
       vpackuswb ymm0,ymm0,ymm0
       vpermq    ymm0,ymm0,0D8
       vmovups   [r11+rbx],xmm0
       add       rbx,10
       jmp       short M02_L16
M02_L18:
       jmp       near ptr M02_L00
M02_L19:
       mov       r10,rcx
       vmovups   xmm0,[r10]
       vptest    xmm0,xmmword ptr [7FFF586EC2C0]
       je        short M02_L20
       xor       r10d,r10d
       jmp       near ptr M02_L25
M02_L20:
       mov       r11,r8
       vpackuswb xmm0,xmm0,xmm0
       vmovsd    qword ptr [r11],xmm0
       mov       ebx,8
       test      r8b,8
       jne       short M02_L21
       vmovups   xmm0,[r10+10]
       vptest    xmm0,xmmword ptr [7FFF586EC2C0]
       jne       short M02_L23
       vpackuswb xmm0,xmm0,xmm0
       vmovsd    qword ptr [r11+8],xmm0
M02_L21:
       mov       rbx,r8
       and       rbx,0F
       neg       rbx
       add       rbx,10
       lea       rsi,[rax-10]
M02_L22:
       vmovups   xmm0,[r10+rbx*2]
       vmovups   xmm1,[r10+rbx*2+10]
       vmovaps   xmm2,xmm0
       vpternlogd xmm2,xmm1,dword bcst [7FFF586EC240],0A8
       vptest    xmm2,xmm2
       jne       short M02_L24
       vpackuswb xmm0,xmm0,xmm1
       vmovups   [r11+rbx],xmm0
       add       rbx,10
       cmp       rbx,rsi
       jbe       short M02_L22
M02_L23:
       mov       r10,rbx
       jmp       short M02_L25
M02_L24:
       vptest    xmm0,xmmword ptr [7FFF586EC2C0]
       jne       short M02_L23
       vpackuswb xmm0,xmm0,xmm0
       vmovsd    qword ptr [r11+rbx],xmm0
       add       rbx,8
       jmp       short M02_L23
M02_L25:
       jmp       near ptr M02_L00
M02_L26:
       mov       r11d,[rcx+r10*2]
       test      r11d,0FF80FF80
       jne       short M02_L29
       lea       rbx,[r8+r10]
       mov       [rbx],r11b
       shr       r11d,10
       mov       [rbx+1],r11b
       add       r10,2
       jmp       near ptr M02_L03
M02_L27:
       movzx     r11d,word ptr [rcx+r10*2]
       cmp       r11d,7F
       ja        near ptr M02_L04
       jmp       short M02_L30
M02_L28:
       mov       eax,ebx
       test      eax,0FF80FF80
       jne       short M02_L31
       lea       r11,[r8+r10]
       mov       [r11],al
       shr       eax,10
       mov       [r11+1],al
       shr       rbx,20
       mov       eax,ebx
       add       r10,2
       mov       r11d,eax
M02_L29:
       test      r11d,0FF80
       jne       near ptr M02_L04
M02_L30:
       mov       [r8+r10],r11b
       inc       r10
       jmp       near ptr M02_L04
M02_L31:
       mov       r11d,eax
       jmp       short M02_L29
M02_L32:
       sub       edx,r10d
       sub       r9d,r10d
       cmp       edx,2
       jl        near ptr M02_L69
       mov       eax,edx
       lea       rax,[rcx+rax*2-4]
M02_L33:
       mov       r10d,[rcx]
       jmp       near ptr M02_L58
M02_L34:
       cmp       r9d,2
       jl        near ptr M02_L70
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
       jle       short M02_L35
       jmp       short M02_L36
M02_L35:
       mov       rbx,r10
M02_L36:
       mov       r10d,ebx
       shr       r10d,3
       xor       esi,esi
       jmp       short M02_L38
M02_L37:
       vmovups   xmm0,[rcx]
       vptest    xmm0,xmmword ptr [7FFF586EC2C0]
       jne       short M02_L39
       vpackuswb xmm0,xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       add       rcx,10
       add       r8,8
       inc       esi
M02_L38:
       cmp       esi,r10d
       jb        short M02_L37
       lea       r10d,[rsi*8]
       sub       r9d,r10d
       test      bl,4
       je        near ptr M02_L66
       mov       r10,[rcx]
       mov       rbx,0FF80FF80FF80FF80
       test      rbx,r10
       jne       short M02_L40
       jmp       near ptr M02_L61
M02_L39:
       lea       r10d,[rsi*8]
       sub       r9d,r10d
       vmovq     r10,xmm0
       mov       rsi,0FF80FF80FF80FF80
       test      rsi,r10
       jne       short M02_L40
       vpackuswb xmm1,xmm0,xmm0
       vmovd     dword ptr [r8],xmm1
       add       rcx,8
       add       r8,4
       add       r9d,0FFFFFFFC
       vpextrq   r10,xmm0,1
M02_L40:
       mov       ebx,r10d
       test      ebx,0FF80FF80
       jne       short M02_L41
       mov       esi,ebx
       shr       esi,8
       or        esi,ebx
       mov       [r8],si
       add       rcx,4
       add       r8,2
       add       r9d,0FFFFFFFE
       shr       r10,20
       mov       ebx,r10d
M02_L41:
       test      ebx,0FF80
       jne       short M02_L42
       test      r9d,r9d
       je        near ptr M02_L77
       jmp       short M02_L43
M02_L42:
       test      ebx,0F800
       jne       near ptr M02_L59
       jmp       near ptr M02_L47
M02_L43:
       mov       [r8],bl
       add       rcx,2
       inc       r8
       dec       r9d
       cmp       rcx,rax
       ja        near ptr M02_L68
       mov       ebx,[rcx]
       jmp       short M02_L42
M02_L44:
       cmp       r9d,2
       jl        near ptr M02_L77
       jmp       short M02_L48
M02_L45:
       cmp       r9d,4
       jl        short M02_L46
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
       ja        near ptr M02_L68
       mov       ebx,[rcx]
       lea       r10d,[rbx-80]
       movzx     r10d,r10w
       cmp       r10d,780
       jl        short M02_L47
       mov       r10d,ebx
       jmp       near ptr M02_L58
M02_L46:
       mov       r10d,ebx
       jmp       near ptr M02_L70
M02_L47:
       lea       r10d,[rbx-800000]
       cmp       r10d,77FFFFF
       jbe       short M02_L45
       jmp       short M02_L44
M02_L48:
       lea       r10d,[rbx*4]
       and       r10d,1F00
       mov       esi,ebx
       and       esi,3F
       lea       r10d,[r10+rsi+0C080]
       movbe     [r8],r10w
       cmp       ebx,800000
       jb        short M02_L49
       add       rcx,2
       add       r8,2
       add       r9d,0FFFFFFFE
       cmp       rcx,rax
       ja        near ptr M02_L68
       jmp       short M02_L50
M02_L49:
       cmp       r9d,3
       jl        near ptr M02_L67
       jmp       near ptr M02_L62
M02_L50:
       mov       ebx,[rcx]
       jmp       near ptr M02_L59
M02_L51:
       test      ebx,0F8000000
       jne       short M02_L53
       jmp       short M02_L54
M02_L52:
       lea       r10d,[rbx+23FF2800]
       test      r10d,0FC00FC00
       je        near ptr M02_L64
       jmp       near ptr M02_L63
M02_L53:
       lea       r10d,[rbx+28000000]
       cmp       r10d,8000000
       jb        short M02_L54
       cmp       r9d,6
       jge       short M02_L55
M02_L54:
       cmp       r9d,3
       jl        near ptr M02_L77
       jmp       near ptr M02_L56
M02_L55:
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
       ja        near ptr M02_L68
       mov       ebx,[rcx]
       test      ebx,0F800
       jne       near ptr M02_L59
       mov       r10d,ebx
       jmp       near ptr M02_L58
M02_L56:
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
       jb        short M02_L57
       cmp       rcx,rax
       ja        near ptr M02_L68
       jmp       short M02_L60
M02_L57:
       test      r9d,r9d
       je        near ptr M02_L77
       mov       r10d,ebx
       shr       r10d,10
       mov       [r8],r10b
       add       rcx,2
       inc       r8
       dec       r9d
       cmp       rcx,rax
       ja        near ptr M02_L68
       mov       ebx,[rcx]
       test      ebx,0F800
       jne       short M02_L59
       mov       r10d,ebx
M02_L58:
       test      r10d,0FF80FF80
       je        near ptr M02_L34
       mov       ebx,r10d
       jmp       near ptr M02_L41
M02_L59:
       lea       r10d,[rbx-0D800]
       test      r10d,0F800
       je        near ptr M02_L52
       jmp       near ptr M02_L51
M02_L60:
       mov       ebx,[rcx]
       jmp       near ptr M02_L41
M02_L61:
       vmovq     xmm0,r10
       vpackuswb xmm0,xmm0,xmm0
       vmovd     dword ptr [r8],xmm0
       add       rcx,8
       jmp       short M02_L65
M02_L62:
       mov       r10d,ebx
       shr       r10d,10
       mov       [r8+2],r10b
       add       rcx,4
       add       r8,3
       add       r9d,0FFFFFFFD
       jmp       short M02_L66
M02_L63:
       mov       eax,3
       jmp       near ptr M02_L78
M02_L64:
       cmp       r9d,4
       jl        near ptr M02_L77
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
M02_L65:
       add       r8,4
       add       r9d,0FFFFFFFC
M02_L66:
       cmp       rcx,rax
       jbe       near ptr M02_L33
       jmp       short M02_L68
M02_L67:
       add       rcx,2
       add       r8,2
       jmp       near ptr M02_L77
M02_L68:
       sub       rax,rcx
       mov       rdx,rax
       shr       rdx,3F
       add       rdx,rax
       sar       rdx,1
       add       edx,2
M02_L69:
       test      edx,edx
       je        near ptr M02_L76
       movzx     r10d,word ptr [rcx]
       jmp       short M02_L71
M02_L70:
       movzx     r10d,r10w
M02_L71:
       cmp       r10d,7F
       ja        short M02_L72
       test      r9d,r9d
       je        near ptr M02_L77
       mov       [r8],r10b
       add       rcx,2
       inc       r8
       jmp       near ptr M02_L75
M02_L72:
       cmp       r10d,800
       jae       short M02_L73
       cmp       r9d,2
       jl        near ptr M02_L77
       mov       r9d,r10d
       and       r9d,3F
       or        r9d,0FFFFFF80
       mov       [r8+1],r9b
       shr       r10d,6
       or        r10d,0FFFFFFC0
       mov       [r8],r10b
       add       rcx,2
       add       r8,2
       jmp       short M02_L75
M02_L73:
       lea       eax,[r10-0D800]
       cmp       eax,7FF
       jbe       short M02_L74
       cmp       r9d,3
       jl        short M02_L77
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
       jmp       short M02_L75
M02_L74:
       cmp       r10d,0DBFF
       ja        near ptr M02_L63
       mov       eax,2
       jmp       short M02_L78
M02_L75:
       cmp       edx,1
       jg        short M02_L77
M02_L76:
       xor       eax,eax
       jmp       short M02_L78
M02_L77:
       mov       eax,1
M02_L78:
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
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M03_L09
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M03_L09
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       ja        short M03_L01
       test      r8b,18
       je        short M03_L03
       mov       r8,[rdx]
       mov       [rcx],r8
       mov       rdx,[rax-8]
       mov       [r10-8],rdx
M03_L00:
       vzeroupper
       ret
M03_L01:
       cmp       r8,40
       ja        short M03_L05
M03_L02:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       jbe       near ptr M03_L08
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       jbe       near ptr M03_L08
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       near ptr M03_L08
M03_L03:
       test      r8b,4
       je        short M03_L04
       mov       r8d,[rdx]
       mov       [rcx],r8d
       mov       ecx,[rax-4]
       mov       [r10-4],ecx
       jmp       short M03_L00
M03_L04:
       test      r8,r8
       je        short M03_L00
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M03_L00
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       short M03_L00
M03_L05:
       cmp       r8,800
       ja        short M03_L10
       cmp       r8,100
       jb        short M03_L06
       mov       r9,rcx
       and       r9,3F
       neg       r9
       add       r9,40
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rdx,r9
       add       rcx,r9
       sub       r8,r9
M03_L06:
       mov       r9,r8
       shr       r9,6
M03_L07:
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M03_L07
       and       r8,3F
       cmp       r8,10
       ja        near ptr M03_L02
M03_L08:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
       jmp       near ptr M03_L00
M03_L09:
       cmp       rcx,rdx
       jne       short M03_L10
       cmp       [rdx],dl
       jmp       near ptr M03_L00
M03_L10:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFF586766E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 316
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M04_L00
       ret
M04_L00:
       jmp       qword ptr [7FFF58675C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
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
; SharpFFI.Benchmarks.Utf8StringBenchmarks.FromUtf8Span()
;     public Utf8String FromUtf8Span() => Utf8String.FromUtf8Span(_utf8Bytes);
;                                         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rdx,[rcx+20]
       test      rdx,rdx
       je        short M00_L03
       lea       rbx,[rdx+10]
       mov       esi,[rdx+8]
M00_L00:
       test      esi,esi
       je        short M00_L04
       lea       ecx,[rsi+1]
       cmp       ecx,800
       jge       short M00_L05
       movsxd    rdx,ecx
       mov       rcx,offset MT_System.Byte[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rdi,rax
M00_L01:
       test      rdi,rdi
       je        short M00_L06
       lea       rcx,[rdi+10]
       mov       r8d,[rdi+8]
M00_L02:
       cmp       esi,r8d
       jg        short M00_L07
       mov       r8d,esi
       mov       rdx,rbx
       call      qword ptr [7FFF58675818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       cmp       esi,[rdi+8]
       jae       short M00_L08
       mov       eax,esi
       mov       byte ptr [rdi+rax+10],0
       mov       rax,rdi
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M00_L03:
       xor       ebx,ebx
       xor       esi,esi
       jmp       short M00_L00
M00_L04:
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       jmp       qword ptr [7FFF589E6CB8]
M00_L05:
       xor       edx,edx
       call      qword ptr [7FFF58A76130]
       mov       rdi,rax
       jmp       short M00_L01
M00_L06:
       xor       ecx,ecx
       xor       r8d,r8d
       jmp       short M00_L02
M00_L07:
       call      qword ptr [7FFF58A76220]
       int       3
M00_L08:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 164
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
; SharpFFI.Benchmarks.Utf8StringBenchmarks.FromPointer()
;     public Utf8String FromPointer() => Utf8String.FromPointer(_nullTermPtr);
;                                        ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rbx,[rcx+28]
       test      rbx,rbx
       je        near ptr M00_L06
       mov       rcx,rbx
       call      qword ptr [7FFF5884D068]; System.SpanHelpers.IndexOfNullByte(Byte*)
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
       call      qword ptr [7FFF58A76298]
       mov       rdi,rax
       jmp       short M00_L00
M00_L04:
       xor       ecx,ecx
       xor       r8d,r8d
       jmp       short M00_L01
M00_L05:
       call      qword ptr [7FFF58A76388]
       int       3
M00_L06:
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       jmp       qword ptr [7FFF589E6CB8]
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
       call      qword ptr [7FFF58A76280]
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
; SharpFFI.Benchmarks.Utf8StringBenchmarks.Create_SpanAction()
;         => Utf8String.Create(_utf8Bytes.Length, _utf8Bytes, static (span, src) => src.AsSpan().CopyTo(span));
;            ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,30
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,[rcx+20]
       mov       esi,[rbx+8]
       mov       rcx,14F26C01330
       mov       rdi,[rcx]
       test      rdi,rdi
       je        short M00_L03
M00_L00:
       test      esi,esi
       je        near ptr M00_L04
       lea       ebp,[rsi+1]
       movsxd    rdx,ebp
       mov       rcx,offset MT_System.Byte[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r14,rax
       cmp       ebp,esi
       jb        near ptr M00_L05
       lea       rcx,[r14+10]
       mov       r8,offset SharpFFI.Benchmarks.Utf8StringBenchmarks+<>c.<Create_SpanAction>b__17_0(System.Span`1<Byte>, Byte[])
       cmp       [rdi+18],r8
       jne       near ptr M00_L08
       test      rbx,rbx
       je        near ptr M00_L06
       lea       rdx,[rbx+10]
       mov       r8d,[rbx+8]
M00_L01:
       cmp       r8d,esi
       ja        near ptr M00_L07
       mov       r8d,r8d
       call      qword ptr [7FFF58675818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M00_L02:
       mov       rax,r14
       add       rsp,30
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M00_L03:
       mov       rcx,offset MT_System.Buffers.SpanAction<System.Byte, System.Byte[]>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rdx,14F26C01328
       mov       rdx,[rdx]
       mov       rcx,rdi
       mov       r8,offset SharpFFI.Benchmarks.Utf8StringBenchmarks+<>c.<Create_SpanAction>b__17_0(System.Span`1<Byte>, Byte[])
       call      qword ptr [7FFF58676BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,14F26C01330
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L04:
       call      qword ptr [7FFF589E6CB8]
       mov       r14,rax
       jmp       short M00_L02
M00_L05:
       call      qword ptr [7FFF58847D50]
       int       3
M00_L06:
       xor       edx,edx
       xor       r8d,r8d
       jmp       near ptr M00_L01
M00_L07:
       call      qword ptr [7FFF58A76178]
       int       3
M00_L08:
       mov       [rsp+20],rcx
       mov       [rsp+28],esi
       lea       rdx,[rsp+20]
       mov       r8,rbx
       mov       rcx,[rdi+8]
       call      qword ptr [rdi+18]
       jmp       near ptr M00_L02
; Total bytes of code 292
```
```assembly
; SharpFFI.Benchmarks.Utf8StringBenchmarks+<>c.<Create_SpanAction>b__17_0(System.Span`1<Byte>, Byte[])
;         => Utf8String.Create(_utf8Bytes.Length, _utf8Bytes, static (span, src) => src.AsSpan().CopyTo(span));
;                                                                                   ^^^^^^^^^^^^^^^^^^^^^^^^^
       sub       rsp,28
       test      r8,r8
       je        short M01_L01
       lea       rax,[r8+10]
       mov       r8d,[r8+8]
M01_L00:
       mov       rcx,[rdx]
       mov       edx,[rdx+8]
       cmp       r8d,edx
       jg        short M01_L02
       mov       r8d,r8d
       mov       rdx,rax
       call      qword ptr [7FFF58675818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       nop
       add       rsp,28
       ret
M01_L01:
       xor       eax,eax
       xor       r8d,r8d
       jmp       short M01_L00
M01_L02:
       call      qword ptr [7FFF58A76178]
       int       3
; Total bytes of code 60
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
; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rdi,r8
       test      rsi,rsi
       je        short M03_L00
       mov       rcx,7FFF58ADD99C
       call      CORINFO_HELP_COUNTPROFILE32
       lea       rcx,[rbx+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rdi
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M03_L00:
       mov       rcx,7FFF58ADD998
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFF58A7D278]
       int       3
; Total bytes of code 82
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
       je        short M05_L00
       mov       rcx,rsi
       cmp       [r8],rcx
       je        short M05_L00
       mov       rdx,rax
       call      qword ptr [7FFFB6539090]; Precode of System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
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
; SharpFFI.Benchmarks.Utf8StringBenchmarks.Concat_Utf8String()
;     public Utf8String Concat_Utf8String() => Utf8String.Concat(_halfUtf8A, _halfUtf8B);
;                                              ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rbx,[rcx+50]
       mov       rsi,[rcx+58]
       test      rbx,rbx
       je        near ptr M00_L04
       mov       edi,[rbx+8]
       cmp       edi,1
       jle       near ptr M00_L04
       dec       edi
       mov       edx,edi
       test      edx,edx
       je        near ptr M00_L04
       test      rsi,rsi
       je        near ptr M00_L06
       mov       ebp,[rsi+8]
       cmp       ebp,1
       jle       near ptr M00_L06
       dec       ebp
       mov       edx,ebp
       test      edx,edx
       je        near ptr M00_L06
       add       rbx,10
       add       rsi,10
       mov       r14d,edi
       add       r14d,ebp
       jo        near ptr M00_L13
       lea       ecx,[r14+1]
       cmp       ecx,800
       jge       near ptr M00_L07
       movsxd    rdx,ecx
       mov       rcx,offset MT_System.Byte[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r15,rax
M00_L00:
       test      r15,r15
       je        near ptr M00_L08
       lea       rcx,[r15+10]
       mov       r8d,[r15+8]
M00_L01:
       cmp       edi,r8d
       jg        near ptr M00_L11
       mov       r8d,edi
       mov       rdx,rbx
       call      qword ptr [7FFF58695818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       test      r15,r15
       je        near ptr M00_L09
       cmp       [r15+8],edi
       jl        near ptr M00_L10
       mov       eax,edi
       lea       rcx,[r15+rax+10]
       mov       eax,[r15+8]
       sub       eax,edi
M00_L02:
       cmp       ebp,eax
       jg        near ptr M00_L11
       mov       r8d,ebp
       mov       rdx,rsi
       call      qword ptr [7FFF58695818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       cmp       r14d,[r15+8]
       jae       near ptr M00_L12
       mov       eax,r14d
       mov       byte ptr [r15+rax+10],0
M00_L03:
       mov       rax,r15
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M00_L04:
       test      rsi,rsi
       je        short M00_L05
       mov       ebp,[rsi+8]
       cmp       ebp,1
       jle       short M00_L05
       dec       ebp
       mov       eax,ebp
       test      eax,eax
       je        short M00_L05
       mov       r15,rsi
       jmp       short M00_L03
M00_L05:
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       jmp       qword ptr [7FFF58A06CB8]
M00_L06:
       mov       r15,rbx
       jmp       short M00_L03
M00_L07:
       xor       edx,edx
       call      qword ptr [7FFF58A962C8]
       mov       r15,rax
       jmp       near ptr M00_L00
M00_L08:
       xor       ecx,ecx
       xor       r8d,r8d
       jmp       near ptr M00_L01
M00_L09:
       test      edi,edi
       jne       short M00_L10
       xor       ecx,ecx
       xor       eax,eax
       jmp       near ptr M00_L02
M00_L10:
       call      qword ptr [7FFF58867D50]
       int       3
M00_L11:
       call      qword ptr [7FFF58A962B0]
       int       3
M00_L12:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L13:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 382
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
       jmp       qword ptr [7FFF586966E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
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
; SharpFFI.Benchmarks.Utf8StringBenchmarks.Baseline_StringConcat()
;     public string Baseline_StringConcat() => string.Concat(_halfStrA, _halfStrB);
;                                              ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,20
       mov       rbx,[rcx+10]
       mov       rsi,[rcx+18]
       test      rbx,rbx
       je        near ptr M00_L02
       mov       edi,[rbx+8]
       test      edi,edi
       je        short M00_L02
       test      rsi,rsi
       je        short M00_L01
       mov       ebp,[rsi+8]
       test      ebp,ebp
       je        short M00_L01
       mov       r14d,edi
       lea       edx,[r14+rbp]
       test      edx,edx
       jl        near ptr M00_L05
       movsxd    rdx,edx
       mov       rcx,offset MT_System.String
       call      00007FFFB83150F0
       mov       r15,rax
       cmp       [r15],r15b
       lea       r13,[r15+0C]
       mov       rcx,r13
       mov       r8d,edi
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFF58685818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,r14d
       lea       rcx,[r13+rcx*2]
       mov       r8d,ebp
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFF58685818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M00_L00:
       mov       rax,r15
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M00_L01:
       mov       r15,rbx
       jmp       short M00_L00
M00_L02:
       test      rsi,rsi
       je        short M00_L03
       mov       ebp,[rsi+8]
       test      ebp,ebp
       sete      al
       movzx     eax,al
       test      eax,eax
       je        short M00_L04
M00_L03:
       mov       r15,1E6A41B0008
       jmp       short M00_L00
M00_L04:
       mov       r15,rsi
       jmp       short M00_L00
M00_L05:
       call      qword ptr [7FFF58A86118]
       int       3
; Total bytes of code 203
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
; SharpFFI.Benchmarks.Utf8StringBenchmarks.Span_PropertyAccess()
;         var span = _utf8Str1.Span;
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^
;         return span.Length + span[0];
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       sub       rsp,28
       mov       rax,[rcx+38]
       test      rax,rax
       je        short M00_L01
       mov       ecx,[rax+8]
       cmp       ecx,1
       jle       short M00_L01
       add       rax,10
       dec       ecx
M00_L00:
       test      ecx,ecx
       je        short M00_L02
       movzx     eax,byte ptr [rax]
       add       eax,ecx
       add       rsp,28
       ret
M00_L01:
       xor       eax,eax
       xor       ecx,ecx
       jmp       short M00_L00
M00_L02:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 53
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.Utf8StringBenchmarks.Pin_Fixed_GetPinnableReference()
;         var s = _utf8Str1;
;         ^^^^^^^^^^^^^^^^^^
;         fixed (byte* p = s)
;                ^^^^^^^^^^^
;             return *p + p[s.Length];
;             ^^^^^^^^^^^^^^^^^^^^^^^^
       push      rsi
       push      rbx
       sub       rsp,28
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,[rcx+38]
       mov       rsi,rbx
       test      rsi,rsi
       je        short M00_L02
M00_L00:
       cmp       [rsi],sil
       add       rsi,10
       mov       [rsp+20],rsi
       mov       rax,[rsp+20]
       movzx     ecx,byte ptr [rax]
       test      rbx,rbx
       je        short M00_L03
       mov       edx,[rbx+8]
       cmp       edx,1
       jle       short M00_L03
       dec       edx
M00_L01:
       movsxd    rdx,edx
       movzx     eax,byte ptr [rax+rdx]
       add       eax,ecx
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M00_L02:
       mov       rcx,offset MT_SharpFFI.Primitives.Utf8.Utf8String
       call      qword ptr [7FFF58675728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,1B81AC009E0
       mov       rsi,[rax]
       jmp       short M00_L00
M00_L03:
       xor       edx,edx
       jmp       short M00_L01
; Total bytes of code 111
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M01_L00
       ret
M01_L00:
       jmp       qword ptr [7FFF58675C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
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
; SharpFFI.Benchmarks.Utf8StringBenchmarks.Equals_SameReference()
;     public bool Equals_SameReference() => _utf8Str1.Equals(_utf8StrSameRef);
;                                           ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       sub       rsp,28
       lea       rdx,[rcx+38]
       mov       rcx,[rcx+40]
       cmp       [rdx],rcx
       jne       short M00_L01
       mov       eax,1
M00_L00:
       add       rsp,28
       ret
M00_L01:
       mov       rdx,[rdx]
       test      rdx,rdx
       je        short M00_L02
       cmp       dword ptr [rdx+8],1
       jg        short M00_L03
M00_L02:
       xor       r8d,r8d
       xor       edx,edx
       jmp       short M00_L04
M00_L03:
       lea       r8,[rdx+10]
       mov       edx,[rdx+8]
       dec       edx
M00_L04:
       test      rcx,rcx
       je        short M00_L05
       cmp       dword ptr [rcx+8],1
       jg        short M00_L06
M00_L05:
       xor       eax,eax
       xor       ecx,ecx
       jmp       short M00_L07
M00_L06:
       lea       rax,[rcx+10]
       mov       ecx,[rcx+8]
       dec       ecx
M00_L07:
       cmp       edx,ecx
       jne       short M00_L10
       mov       r10d,ecx
       cmp       r10,4
       jne       short M00_L08
       mov       ecx,[r8]
       cmp       ecx,[rax]
       sete      al
       movzx     eax,al
       jmp       short M00_L09
M00_L08:
       mov       rcx,r8
       mov       rdx,rax
       mov       r8,r10
       call      qword ptr [7FFF5868C330]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
M00_L09:
       jmp       short M00_L11
M00_L10:
       xor       eax,eax
M00_L11:
       jmp       short M00_L00
; Total bytes of code 130
```
```assembly
; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       cmp       r8,8
       jb        short M01_L06
       cmp       rcx,rdx
       je        short M01_L04
       cmp       r8,10
       jae       short M01_L01
       add       r8,0FFFFFFFFFFFFFFF8
       mov       rax,[rcx]
       sub       rax,[rdx]
       mov       rcx,[rcx+r8]
       sub       rcx,[rdx+r8]
       or        rax,rcx
       sete      al
       movzx     eax,al
M01_L00:
       ret
M01_L01:
       xor       eax,eax
       add       r8,0FFFFFFFFFFFFFFF0
       je        short M01_L03
       movups    xmm0,[rcx]
       movups    xmm1,[rdx]
       pcmpeqb   xmm0,xmm1
       pmovmskb  r10d,xmm0
       cmp       r10d,0FFFF
       jne       short M01_L05
M01_L02:
       add       rax,10
       cmp       r8,rax
       ja        short M01_L10
M01_L03:
       movups    xmm0,[rcx+r8]
       movups    xmm1,[rdx+r8]
       pcmpeqb   xmm0,xmm1
       pmovmskb  eax,xmm0
       cmp       eax,0FFFF
       jne       short M01_L05
M01_L04:
       mov       eax,1
       ret
M01_L05:
       xor       eax,eax
       ret
M01_L06:
       cmp       r8,4
       jb        short M01_L07
       add       r8,0FFFFFFFFFFFFFFFC
       mov       eax,[rcx]
       sub       eax,[rdx]
       mov       ecx,[rcx+r8]
       sub       ecx,[rdx+r8]
       or        eax,ecx
       sete      al
       movzx     eax,al
       jmp       short M01_L00
M01_L07:
       xor       eax,eax
       mov       r10,r8
       and       r10,2
       je        short M01_L08
       movzx     eax,word ptr [rcx]
       movzx     r9d,word ptr [rdx]
       sub       eax,r9d
M01_L08:
       test      r8b,1
       je        short M01_L09
       movzx     ecx,byte ptr [rcx+r10]
       movzx     edx,byte ptr [rdx+r10]
       sub       ecx,edx
       or        eax,ecx
M01_L09:
       test      eax,eax
       sete      al
       movzx     eax,al
       jmp       near ptr M01_L00
M01_L10:
       movups    xmm0,[rcx+rax]
       movups    xmm1,[rdx+rax]
       pcmpeqb   xmm0,xmm1
       pmovmskb  r10d,xmm0
       cmp       r10d,0FFFF
       jne       short M01_L05
       jmp       near ptr M01_L02
; Total bytes of code 237
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.Utf8StringBenchmarks.Equals_DifferentReference()
;     public bool Equals_DifferentReference() => _utf8Str1.Equals(_utf8Str2);
;                                                ^^^^^^^^^^^^^^^^^^^^^^^^^^^
       lea       rax,[rcx+38]
       mov       rcx,[rcx+48]
       mov       rax,[rax]
       cmp       rax,rcx
       je        near ptr M00_L22
       test      rax,rax
       je        near ptr M00_L05
       mov       edx,[rax+8]
       cmp       edx,1
       jle       near ptr M00_L05
       add       rax,10
       dec       edx
M00_L00:
       test      rcx,rcx
       je        near ptr M00_L06
       mov       r8d,[rcx+8]
       cmp       r8d,1
       jle       short M00_L06
       add       rcx,10
       dec       r8d
M00_L01:
       cmp       edx,r8d
       jne       near ptr M00_L21
       mov       rdx,rax
       mov       r10,rcx
       mov       r8d,r8d
       cmp       r8,8
       jb        short M00_L07
       cmp       rdx,r10
       je        short M00_L03
       cmp       r8,40
       jae       near ptr M00_L12
       cmp       r8,20
       jae       near ptr M00_L15
       cmp       r8,10
       jb        near ptr M00_L19
       xor       eax,eax
       add       r8,0FFFFFFFFFFFFFFF0
       jne       near ptr M00_L18
M00_L02:
       vmovups   xmm0,[rdx+r8]
       vpcmpeqb  k1,xmm0,[r10+r8]
       kortestw  k1,k1
       jae       near ptr M00_L20
M00_L03:
       mov       eax,1
M00_L04:
       vzeroupper
       ret
M00_L05:
       xor       eax,eax
       xor       edx,edx
       jmp       near ptr M00_L00
M00_L06:
       xor       ecx,ecx
       xor       r8d,r8d
       jmp       short M00_L01
M00_L07:
       cmp       r8,4
       jae       short M00_L10
       xor       edx,edx
       mov       r10,r8
       and       r10,2
       je        short M00_L08
       movzx     edx,word ptr [rax]
       movzx     r9d,word ptr [rcx]
       sub       edx,r9d
M00_L08:
       test      r8b,1
       je        short M00_L09
       movzx     r8d,byte ptr [rax+r10]
       movzx     eax,byte ptr [rcx+r10]
       sub       r8d,eax
       or        edx,r8d
M00_L09:
       test      edx,edx
       sete      dl
       movzx     edx,dl
       jmp       short M00_L11
M00_L10:
       lea       rdx,[r8-4]
       mov       r8d,[rax]
       sub       r8d,[rcx]
       mov       eax,[rax+rdx]
       sub       eax,[rcx+rdx]
       or        eax,r8d
       sete      dl
       movzx     edx,dl
M00_L11:
       mov       eax,edx
       jmp       short M00_L04
M00_L12:
       xor       ecx,ecx
       add       r8,0FFFFFFFFFFFFFFC0
       je        short M00_L14
M00_L13:
       vmovups   zmm0,[rdx+rcx]
       vpcmpnequb k1,zmm0,[r10+rcx]
       kortestq  k1,k1
       jne       near ptr M00_L20
       add       rcx,40
       cmp       r8,rcx
       ja        short M00_L13
M00_L14:
       vmovups   zmm0,[rdx+r8]
       vpcmpeqb  k1,zmm0,[r10+r8]
       kortestq  k1,k1
       jae       near ptr M00_L20
       jmp       near ptr M00_L03
M00_L15:
       xor       eax,eax
       add       r8,0FFFFFFFFFFFFFFE0
       je        short M00_L17
M00_L16:
       vmovups   ymm0,[rdx+rax]
       vpcmpnequb k1,ymm0,[r10+rax]
       kortestd  k1,k1
       jne       short M00_L20
       add       rax,20
       cmp       r8,rax
       ja        short M00_L16
M00_L17:
       vmovups   ymm0,[rdx+r8]
       vpcmpeqb  k1,ymm0,[r10+r8]
       kortestd  k1,k1
       jae       short M00_L20
       jmp       near ptr M00_L03
M00_L18:
       vmovups   xmm0,[rdx+rax]
       vpcmpnequb k1,xmm0,[r10+rax]
       kortestw  k1,k1
       jne       short M00_L20
       add       rax,10
       cmp       r8,rax
       ja        short M00_L18
       jmp       near ptr M00_L02
M00_L19:
       add       r8,0FFFFFFFFFFFFFFF8
       mov       rdx,[rax]
       sub       rdx,[rcx]
       mov       r10,[rax+r8]
       sub       r10,[rcx+r8]
       or        rdx,r10
       sete      dl
       movzx     edx,dl
       jmp       near ptr M00_L11
M00_L20:
       xor       eax,eax
       jmp       near ptr M00_L04
M00_L21:
       xor       eax,eax
       jmp       near ptr M00_L04
M00_L22:
       mov       eax,1
       jmp       near ptr M00_L04
; Total bytes of code 504
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.Utf8StringBenchmarks.GetHashCode_Utf8String()
;     public int GetHashCode_Utf8String() => _utf8Str1.GetHashCode();
;                                            ^^^^^^^^^^^^^^^^^^^^^^^
       sub       rsp,38
       xor       eax,eax
       mov       [rsp+28],rax
       mov       rax,[rcx+38]
       test      rax,rax
       je        near ptr M00_L02
       mov       r8d,[rax+8]
       cmp       r8d,1
       jle       near ptr M00_L02
       add       rax,10
       dec       r8d
M00_L00:
       cmp       r8d,10
       jg        near ptr M00_L03
       cmp       r8d,4
       jl        near ptr M00_L04
       cmp       r8d,8
       jle       near ptr M00_L05
       mov       edx,[rax]
       mov       ecx,[rax+4]
       lea       r10d,[r8-8]
       movsxd    r10,r10d
       mov       r10d,[rax+r10]
       lea       r9d,[r8-4]
       mov       eax,[rax+r9]
       imul      edx,85EBCA77
       add       edx,0BA9E9183
       rol       edx,0D
       imul      edx,9E3779B1
       rol       edx,1
       imul      ecx,85EBCA77
       add       ecx,1C6717D2
       rol       ecx,0D
       imul      ecx,9E3779B1
       rol       ecx,7
       add       edx,ecx
       imul      ecx,r10d,85EBCA77
       add       ecx,967B4D5B
       rol       ecx,0D
       imul      ecx,9E3779B1
       rol       ecx,0C
       add       edx,ecx
       imul      ecx,eax,85EBCA77
       add       ecx,0F843D3AA
       rol       ecx,0D
       imul      ecx,9E3779B1
       rol       ecx,12
       lea       edx,[rdx+rcx+14]
       imul      r8d,0C2B2AE3D
       add       edx,r8d
       rol       edx,11
       imul      edx,27D4EB2F
       mov       ecx,edx
       shr       ecx,0F
       xor       ecx,edx
       imul      edx,ecx,85EBCA77
       mov       ecx,edx
       shr       ecx,0D
       xor       ecx,edx
       imul      edx,ecx,0C2B2AE3D
       mov       eax,edx
       shr       eax,10
       xor       eax,edx
M00_L01:
       add       rsp,38
       ret
M00_L02:
       xor       eax,eax
       xor       r8d,r8d
       jmp       near ptr M00_L00
M00_L03:
       mov       [rsp+28],rax
       mov       [rsp+30],r8d
       lea       rcx,[rsp+28]
       call      qword ptr [7FFF58A843A8]
       jmp       short M00_L01
M00_L04:
       test      r8d,r8d
       je        short M00_L06
       movzx     ecx,byte ptr [rax]
       mov       edx,r8d
       sar       edx,1
       movsxd    rdx,edx
       movzx     edx,byte ptr [rax+rdx]
       shl       edx,8
       or        ecx,edx
       lea       edx,[r8-1]
       movsxd    rdx,edx
       movzx     eax,byte ptr [rax+rdx]
       shl       eax,10
       or        ecx,eax
       shl       r8d,18
       or        ecx,r8d
       add       rsp,38
       jmp       qword ptr [7FFF58A84330]
M00_L05:
       lea       edx,[r8-4]
       movsxd    rdx,edx
       mov       edx,[rax+rdx]
       mov       ecx,[rax]
       add       rsp,38
       jmp       qword ptr [7FFF58A84378]
M00_L06:
       xor       ecx,ecx
       add       rsp,38
       jmp       qword ptr [7FFF58A84330]
; Total bytes of code 385
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.Utf8StringBenchmarks.FromString()
;     public Utf8String FromString() => Utf8String.FromString(_str);
;                                       ^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,78
       lea       rbp,[rsp+0B0]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-60],ymm4
       xor       eax,eax
       mov       [rbp-40],rax
       mov       r8,[rcx+8]
       test      r8,r8
       je        near ptr M00_L05
       lea       rbx,[r8+0C]
       mov       esi,[r8+8]
       test      esi,esi
       je        near ptr M00_L06
       mov       r8,26A8F400108
       mov       rdi,[r8]
       mov       r14,rdi
       mov       [rbp-40],rbx
       mov       r15,rbx
       lea       r8,[rbp-48]
       lea       r9,[rbp-50]
       mov       rcx,r15
       mov       edx,esi
       call      qword ptr [7FFF58667AE0]; System.Text.Unicode.Utf16Utility.GetPointerToFirstInvalidChar(Char*, Int32, Int64 ByRef, Int32 ByRef)
       sub       rax,r15
       mov       r9,rax
       shr       r9,3F
       add       r9,rax
       sar       r9,1
       movsxd    r13,r9d
       add       r13,[rbp-48]
       cmp       r13,7FFFFFFF
       ja        near ptr M00_L08
       cmp       r9d,esi
       jne       near ptr M00_L07
M00_L00:
       xor       edx,edx
       mov       [rbp-40],rdx
       lea       ecx,[r13+1]
       cmp       ecx,800
       jge       near ptr M00_L09
       movsxd    rdx,ecx
       mov       rcx,offset MT_System.Byte[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r14,rax
M00_L01:
       test      r14,r14
       je        near ptr M00_L10
       cmp       [r14+8],r13d
       jb        near ptr M00_L11
       lea       r15,[r14+10]
       mov       r12d,r13d
M00_L02:
       mov       [rbp-58],rbx
       mov       [rbp-60],r15
       lea       rcx,[rbp-68]
       mov       [rsp+20],rcx
       lea       rcx,[rbp-70]
       mov       [rsp+28],rcx
       mov       rcx,rbx
       mov       edx,esi
       mov       r8,r15
       mov       r9d,r12d
       call      qword ptr [7FFF58667C00]; System.Text.Unicode.Utf8Utility.TranscodeToUtf8(Char*, Int32, Byte*, Int32, Char* ByRef, Byte* ByRef)
       mov       rcx,[rbp-68]
       sub       rcx,rbx
       mov       rdx,rcx
       shr       rdx,3F
       add       rcx,rdx
       sar       rcx,1
       mov       edx,[rbp-70]
       sub       edx,r15d
       cmp       ecx,esi
       jne       near ptr M00_L12
M00_L03:
       xor       eax,eax
       mov       [rbp-58],rax
       mov       [rbp-60],rax
       cmp       r13d,[r14+8]
       jae       near ptr M00_L13
       mov       eax,r13d
       mov       byte ptr [r14+rax+10],0
M00_L04:
       mov       rax,r14
       add       rsp,78
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L05:
       mov       ecx,1
       mov       rdx,7FFF588A8A48
       call      qword ptr [7FFF5866F210]
       mov       rcx,rax
       call      qword ptr [7FFF58A66760]
       int       3
M00_L06:
       call      qword ptr [7FFF589D6CD0]
       mov       r14,rax
       jmp       short M00_L04
M00_L07:
       mov       rcx,r14
       mov       rdx,r15
       mov       r8d,esi
       call      qword ptr [7FFF58A66778]
       add       r13d,eax
       jns       near ptr M00_L00
M00_L08:
       call      qword ptr [7FFF58A66790]
       int       3
M00_L09:
       xor       edx,edx
       call      qword ptr [7FFF58A66610]
       mov       r14,rax
       jmp       near ptr M00_L01
M00_L10:
       test      r13d,r13d
       jne       short M00_L11
       xor       r15d,r15d
       xor       r12d,r12d
       jmp       near ptr M00_L02
M00_L11:
       call      qword ptr [7FFF58837D50]
       int       3
M00_L12:
       mov       [rsp+20],r12d
       mov       [rsp+28],ecx
       mov       [rsp+30],edx
       mov       dword ptr [rsp+38],1
       mov       rcx,rdi
       mov       rdx,rbx
       mov       r8d,esi
       mov       r9,r15
       call      qword ptr [7FFF58A66748]
       jmp       near ptr M00_L03
M00_L13:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 512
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
       vbroadcastss zmm0,dword ptr [7FFF586DBB40]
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
       vbroadcastss xmm0,dword ptr [7FFF586DBB40]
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
       vbroadcastss ymm0,dword ptr [7FFF586DBB40]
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
       vbroadcastss xmm0,dword ptr [7FFF586DBB44]
       lea       rdx,[r11-10]
M01_L18:
       vmovups   xmm1,[rcx]
       add       rcx,10
       vpaddusw  xmm2,xmm1,xmm0
       vpminuw   xmm3,xmm1,[7FFF586DBB50]
       vpor      xmm2,xmm2,xmm3
       vpmovmskb ebx,xmm2
       popcnt    ebx,ebx
       vpaddw    xmm2,xmm1,[7FFF586DBB60]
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
       jb        near ptr M02_L04
       mov       rsi,[rcx]
       mov       rdi,0FF80FF80FF80FF80
       test      rdi,rsi
       mov       rdi,rsi
       jne       near ptr M02_L26
       cmp       rax,80
       jb        near ptr M02_L10
       mov       rbx,rcx
       vmovups   zmm0,[rbx]
       vbroadcastss zmm1,dword ptr [7FFF586DC880]
       vptestmd  k1,zmm0,zmm1
       kortestw  k1,k1
       xchg      ax,ax
       jne       near ptr M02_L06
       mov       rsi,r8
       vpackuswb zmm0,zmm0,zmm0
       vmovups   zmm2,[7FFF586DC8C0]
       vpermq    zmm0,zmm2,zmm0
       vmovups   [rsi],ymm0
       mov       edi,20
       test      r8b,20
       jne       short M02_L00
       vmovups   zmm0,[rbx+40]
       vptestmd  k1,zmm0,zmm1
       kortestw  k1,k1
       xchg      ax,ax
       jne       near ptr M02_L03
       vpackuswb zmm0,zmm0,zmm0
       vpermq    zmm0,zmm2,zmm0
       vmovups   [rsi+20],ymm0
M02_L00:
       mov       rdi,r8
       and       rdi,3F
       neg       rdi
       add       rdi,40
       lea       rbp,[rax-40]
       vmovups   zmm0,[rbx+rdi*2]
       vmovups   zmm3,[rbx+rdi*2+40]
       vmovaps   zmm4,zmm0
       vpternlogd zmm4,zmm1,zmm3,0C8
       vptestmw  k1,zmm4,zmm4
       kortestd  k1,k1
       nop       dword ptr [rax]
       jne       short M02_L02
       nop       dword ptr [rax]
M02_L01:
       vpackuswb zmm0,zmm0,zmm3
       vpermq    zmm3,zmm2,zmm0
       vmovups   [rsi+rdi],zmm3
       add       rdi,40
       cmp       rdi,rbp
       ja        short M02_L03
       vmovups   zmm0,[rbx+rdi*2]
       vmovups   zmm3,[rbx+rdi*2+40]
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
       vmovups   [rsi+rdi],ymm0
       add       rdi,20
M02_L03:
       mov       rbx,rdi
M02_L04:
       sub       rax,rbx
       cmp       rax,4
       jb        short M02_L07
       lea       rsi,[rbx+rax-4]
       mov       rdi,[rcx+rbx*2]
       mov       rbp,0FF80FF80FF80FF80
       test      rbp,rdi
       jne       near ptr M02_L26
M02_L05:
       vmovq     xmm0,rdi
       vpackuswb xmm0,xmm0,xmm0
       vmovd     dword ptr [r8+rbx],xmm0
       add       rbx,4
       cmp       rbx,rsi
       ja        short M02_L07
       mov       rdi,[rcx+rbx*2]
       mov       rbp,0FF80FF80FF80FF80
       test      rbp,rdi
       jne       near ptr M02_L26
       jmp       short M02_L05
M02_L06:
       xor       ebx,ebx
       jmp       short M02_L04
M02_L07:
       test      al,2
       jne       near ptr M02_L24
M02_L08:
       test      al,1
       jne       near ptr M02_L25
M02_L09:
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
M02_L10:
       cmp       rax,40
       jb        near ptr M02_L17
       mov       rbx,rcx
       vmovups   ymm0,[rbx]
       vptest    ymm0,ymmword ptr [7FFF586DC900]
       je        short M02_L11
       xor       ebx,ebx
       jmp       near ptr M02_L16
M02_L11:
       mov       rsi,r8
       vpackuswb ymm0,ymm0,ymm0
       vpermq    ymm0,ymm0,0D8
       vmovups   [rsi],xmm0
       mov       edi,10
       test      r8b,10
       jne       short M02_L12
       vmovups   ymm0,[rbx+20]
       vptest    ymm0,ymmword ptr [7FFF586DC900]
       jne       short M02_L14
       vpackuswb ymm0,ymm0,ymm0
       vpermq    ymm0,ymm0,0D8
       vmovups   [rsi+10],xmm0
M02_L12:
       mov       rdi,r8
       and       rdi,1F
       neg       rdi
       add       rdi,20
       lea       rbp,[rax-20]
M02_L13:
       vmovups   ymm0,[rbx+rdi*2]
       vmovups   ymm1,[rbx+rdi*2+20]
       vmovaps   ymm2,ymm0
       vpternlogd ymm2,ymm1,dword bcst [7FFF586DC880],0A8
       vptest    ymm2,ymm2
       jne       short M02_L15
       vpackuswb ymm0,ymm0,ymm1
       vpermq    ymm0,ymm0,0D8
       vmovups   [rsi+rdi],ymm0
       add       rdi,20
       cmp       rdi,rbp
       jbe       short M02_L13
M02_L14:
       mov       rbx,rdi
       jmp       short M02_L16
M02_L15:
       vptest    ymm0,ymmword ptr [7FFF586DC900]
       jne       short M02_L14
       vpackuswb ymm0,ymm0,ymm0
       vpermq    ymm0,ymm0,0D8
       vmovups   [rsi+rdi],xmm0
       add       rdi,10
       jmp       short M02_L14
M02_L16:
       jmp       near ptr M02_L04
M02_L17:
       mov       rbx,rcx
       vmovups   xmm0,[rbx]
       vptest    xmm0,xmmword ptr [7FFF586DC900]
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
       vptest    xmm0,xmmword ptr [7FFF586DC900]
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
       vpternlogd xmm2,xmm1,dword bcst [7FFF586DC880],0A8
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
       vptest    xmm0,xmmword ptr [7FFF586DC900]
       jne       short M02_L21
       vpackuswb xmm0,xmm0,xmm0
       vmovsd    qword ptr [rsi+rdi],xmm0
       add       rdi,8
       jmp       short M02_L21
M02_L23:
       jmp       near ptr M02_L04
M02_L24:
       mov       esi,[rcx+rbx*2]
       test      esi,0FF80FF80
       jne       short M02_L27
       lea       rdi,[r8+rbx]
       mov       [rdi],sil
       shr       esi,10
       mov       [rdi+1],sil
       add       rbx,2
       jmp       near ptr M02_L08
M02_L25:
       movzx     esi,word ptr [rcx+rbx*2]
       cmp       esi,7F
       ja        near ptr M02_L09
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
       jne       near ptr M02_L09
M02_L28:
       mov       [r8+rbx],sil
       inc       rbx
       jmp       near ptr M02_L09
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
       vptest    xmm0,xmmword ptr [7FFF586DC900]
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
; Total bytes of code 2280
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.Utf8StringBenchmarks.Baseline_EncodingUtf8_GetBytes()
;     public byte[] Baseline_EncodingUtf8_GetBytes() => Encoding.UTF8.GetBytes(_str);
;                                                       ^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rdx,271F4C00108
       mov       rax,[rdx]
       mov       rdx,[rcx+8]
       test      rdx,rdx
       je        short M00_L00
       cmp       dword ptr [rdx+8],20
       jle       short M00_L01
M00_L00:
       mov       rcx,rax
       jmp       qword ptr [7FFF586DF860]; System.Text.Encoding.GetBytes(System.String)
M00_L01:
       mov       rcx,rax
       jmp       qword ptr [7FFF58AA69E8]
; Total bytes of code 46
```
```assembly
; System.Text.Encoding.GetBytes(System.String)
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,48
       xor       eax,eax
       mov       [rsp+40],rax
       mov       rsi,rcx
       mov       rbx,rdx
       test      rbx,rbx
       je        near ptr M01_L02
       mov       rdi,[rsi]
       mov       r8,offset MT_System.Text.UTF8Encoding+UTF8EncodingSealed
       cmp       rdi,r8
       jne       near ptr M01_L05
       lea       r8,[rbx+0C]
       mov       [rsp+40],r8
       mov       rbp,[rsp+40]
       mov       r14d,[rbx+8]
       lea       r8,[rsp+38]
       lea       r9,[rsp+30]
       mov       rcx,rbp
       mov       edx,r14d
       call      qword ptr [7FFF586A7AE0]; System.Text.Unicode.Utf16Utility.GetPointerToFirstInvalidChar(Char*, Int32, Int64 ByRef, Int32 ByRef)
       sub       rax,rbp
       mov       r9,rax
       shr       r9,3F
       add       r9,rax
       sar       r9,1
       movsxd    r15,r9d
       add       r15,[rsp+38]
       cmp       r15,7FFFFFFF
       ja        near ptr M01_L04
       cmp       r9d,r14d
       jne       short M01_L03
M01_L00:
       mov       ebp,r15d
       xor       eax,eax
       mov       [rsp+40],rax
M01_L01:
       movsxd    rdx,ebp
       mov       rcx,offset MT_System.Byte[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       mov       [rsp+20],rbp
       xor       r9d,r9d
       mov       [rsp+28],r9d
       mov       r9d,[rbx+8]
       mov       rcx,rsi
       mov       rdx,rbx
       xor       r8d,r8d
       mov       rax,[rdi+58]
       call      qword ptr [rax+18]
       mov       rax,rbp
       add       rsp,48
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M01_L02:
       mov       ecx,0BC5
       mov       rdx,7FFF585E4000
       call      qword ptr [7FFF586AF210]
       mov       rcx,rax
       call      qword ptr [7FFF58AA6A00]
       int       3
M01_L03:
       mov       rcx,rsi
       mov       rdx,rbp
       mov       r8d,r14d
       call      qword ptr [7FFF58AA5F68]
       add       r15d,eax
       jns       near ptr M01_L00
M01_L04:
       call      qword ptr [7FFF58AA5F80]
       int       3
M01_L05:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       rax,[rdi+50]
       call      qword ptr [rax+18]
       mov       ebp,eax
       jmp       near ptr M01_L01
; Total bytes of code 300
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
       jb        short M02_L02
       vbroadcastss zmm0,dword ptr [7FFF5871BF00]
       vptestmd  k1,zmm0,[rax]
       kortestw  k1,k1
       jne       short M02_L03
       lea       rbx,[r11+r10*2-40]
       add       r11,40
       mov       rax,r11
       and       rax,0FFFFFFFFFFFFFFC0
       vptestmd  k1,zmm0,[rax]
       kortestw  k1,k1
       jne       short M02_L01
M02_L00:
       add       rax,40
       cmp       rax,rbx
       ja        short M02_L01
       vptestmd  k1,zmm0,[rax]
       kortestw  k1,k1
       je        short M02_L00
M02_L01:
       mov       r11,rax
       sub       r11,rcx
       shr       r11,1
       sub       r10,r11
       jmp       short M02_L03
M02_L02:
       cmp       r10,20
       jae       near ptr M02_L12
       cmp       r10,10
       jae       near ptr M02_L10
M02_L03:
       cmp       r10,4
       jb        short M02_L05
M02_L04:
       mov       r11d,[rax]
       mov       ebx,[rax+4]
       mov       esi,r11d
       or        esi,ebx
       test      esi,0FF80FF80
       jne       near ptr M02_L14
       add       rax,8
       add       r10,0FFFFFFFFFFFFFFFC
       cmp       r10,4
       jae       short M02_L04
M02_L05:
       test      r10b,2
       je        short M02_L06
       mov       r11d,[rax]
       test      r11d,0FF80FF80
       jne       near ptr M02_L15
       add       rax,4
M02_L06:
       test      r10b,1
       je        short M02_L08
       cmp       word ptr [rax],7F
       ja        short M02_L08
M02_L07:
       add       rax,2
M02_L08:
       sub       rax,rcx
       shr       rax,1
       mov       r10d,eax
       lea       rcx,[rcx+r10*2]
       sub       edx,eax
       jne       near ptr M02_L17
       xor       edx,edx
       mov       [r8],rdx
       mov       [r9],edx
M02_L09:
       mov       rax,rcx
       vzeroupper
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M02_L10:
       vbroadcastss xmm0,dword ptr [7FFF5871BF00]
       vptest    xmm0,xmmword ptr [rax]
       jne       near ptr M02_L03
       lea       rbx,[r11+r10*2-10]
       lea       rax,[r11+10]
       and       rax,0FFFFFFFFFFFFFFF0
       vpand     xmm1,xmm0,[rax]
       vptest    xmm1,xmm1
       jne       near ptr M02_L01
M02_L11:
       add       rax,10
       cmp       rax,rbx
       ja        near ptr M02_L01
       vpand     xmm1,xmm0,[rax]
       vptest    xmm1,xmm1
       jne       near ptr M02_L01
       jmp       short M02_L11
M02_L12:
       vbroadcastss ymm0,dword ptr [7FFF5871BF00]
       vptest    ymm0,ymmword ptr [rax]
       jne       near ptr M02_L03
       lea       rbx,[r11+r10*2-20]
       lea       rax,[r11+20]
       and       rax,0FFFFFFFFFFFFFFE0
       vpand     ymm1,ymm0,[rax]
       vptest    ymm1,ymm1
       jne       near ptr M02_L01
M02_L13:
       add       rax,20
       cmp       rax,rbx
       ja        near ptr M02_L01
       vpand     ymm1,ymm0,[rax]
       vptest    ymm1,ymm1
       jne       near ptr M02_L01
       jmp       short M02_L13
M02_L14:
       test      r11d,0FF80FF80
       je        short M02_L16
M02_L15:
       test      r11d,0FF80
       jne       near ptr M02_L08
       jmp       near ptr M02_L07
M02_L16:
       mov       r11d,ebx
       add       rax,4
       jmp       short M02_L15
M02_L17:
       xor       eax,eax
       xor       r10d,r10d
       mov       r11d,edx
       lea       r11,[rcx+r11*2]
       cmp       edx,8
       jl        near ptr M02_L22
       vbroadcastss xmm0,dword ptr [7FFF5871BF04]
       lea       rdx,[r11-10]
M02_L18:
       vmovups   xmm1,[rcx]
       add       rcx,10
       vpaddusw  xmm2,xmm1,xmm0
       vpminuw   xmm3,xmm1,[7FFF5871BF10]
       vpor      xmm2,xmm2,xmm3
       vpmovmskb ebx,xmm2
       popcnt    ebx,ebx
       vpaddw    xmm2,xmm1,[7FFF5871BF20]
       vpcmpgtw  xmm2,xmm0,xmm2
       vpmovmskb esi,xmm2
M02_L19:
       cmp       esi,0FFFF
       je        short M02_L21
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
       jne       near ptr M02_L24
       cmp       esi,0FFFF
       jbe       short M02_L20
       movzx     esi,si
       add       rbx,0FFFFFFFFFFFFFFFE
       add       rcx,0FFFFFFFFFFFFFFFE
M02_L20:
       popcnt    esi,esi
       sub       r10d,esi
       sub       rax,rsi
       sub       rax,rsi
       mov       esi,0FFFF
       jmp       short M02_L19
M02_L21:
       add       rax,rbx
       cmp       rcx,rdx
       jbe       near ptr M02_L18
M02_L22:
       cmp       rcx,r11
       jae       short M02_L25
       movzx     edx,word ptr [rcx]
       cmp       edx,7F
       jbe       short M02_L23
       lea       ebx,[rdx+1F800]
       shr       ebx,10
       add       rax,rbx
       add       edx,0FFFF2800
       cmp       edx,7FF
       ja        short M02_L23
       add       rax,0FFFFFFFFFFFFFFFE
       mov       rdx,r11
       sub       rdx,rcx
       cmp       rdx,4
       jb        short M02_L25
       mov       edx,[rcx]
       add       edx,23FF2800
       test      edx,0FC00FC00
       jne       short M02_L25
       dec       r10d
       add       rax,2
       add       rcx,2
M02_L23:
       add       rcx,2
       jmp       short M02_L22
M02_L24:
       add       rcx,0FFFFFFFFFFFFFFF0
       jmp       short M02_L22
M02_L25:
       mov       [r8],rax
       mov       [r9],r10d
       jmp       near ptr M02_L09
; Total bytes of code 725
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.Utf8StringBenchmarks.FromUtf8Span()
;     public Utf8String FromUtf8Span() => Utf8String.FromUtf8Span(_utf8Bytes);
;                                         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rdx,[rcx+20]
       test      rdx,rdx
       je        short M00_L03
       lea       rbx,[rdx+10]
       mov       esi,[rdx+8]
M00_L00:
       test      esi,esi
       je        short M00_L04
       lea       ecx,[rsi+1]
       cmp       ecx,800
       jge       short M00_L05
       movsxd    rdx,ecx
       mov       rcx,offset MT_System.Byte[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rdi,rax
M00_L01:
       test      rdi,rdi
       je        short M00_L06
       lea       rcx,[rdi+10]
       mov       r8d,[rdi+8]
M00_L02:
       cmp       esi,r8d
       jg        short M00_L07
       mov       r8d,esi
       mov       rdx,rbx
       call      qword ptr [7FFF58695818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       cmp       esi,[rdi+8]
       jae       short M00_L08
       mov       eax,esi
       mov       byte ptr [rdi+rax+10],0
       mov       rax,rdi
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M00_L03:
       xor       ebx,ebx
       xor       esi,esi
       jmp       short M00_L00
M00_L04:
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       jmp       qword ptr [7FFF58A06CD0]
M00_L05:
       xor       edx,edx
       call      qword ptr [7FFF58A96100]
       mov       rdi,rax
       jmp       short M00_L01
M00_L06:
       xor       ecx,ecx
       xor       r8d,r8d
       jmp       short M00_L02
M00_L07:
       call      qword ptr [7FFF58A961F0]
       int       3
M00_L08:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 164
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M01_L08
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M01_L08
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       jbe       near ptr M01_L05
       cmp       r8,40
       jbe       short M01_L02
       cmp       r8,800
       ja        near ptr M01_L09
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
       jbe       short M01_L03
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
M01_L03:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
M01_L04:
       vzeroupper
       ret
M01_L05:
       test      r8b,18
       je        short M01_L06
       mov       rdx,[rdx]
       mov       [rcx],rdx
       mov       rcx,[rax-8]
       mov       [r10-8],rcx
       jmp       short M01_L04
M01_L06:
       test      r8b,4
       je        short M01_L07
       mov       edx,[rdx]
       mov       [rcx],edx
       mov       ecx,[rax-4]
       mov       [r10-4],ecx
       jmp       short M01_L04
M01_L07:
       test      r8,r8
       je        short M01_L04
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M01_L04
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       short M01_L04
M01_L08:
       cmp       rcx,rdx
       jne       short M01_L09
       cmp       [rdx],dl
       jmp       short M01_L04
M01_L09:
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
; SharpFFI.Benchmarks.Utf8StringBenchmarks.FromPointer()
;     public Utf8String FromPointer() => Utf8String.FromPointer(_nullTermPtr);
;                                        ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rbx,[rcx+28]
       test      rbx,rbx
       je        near ptr M00_L06
       mov       rcx,rbx
       call      qword ptr [7FFF5883D068]; System.SpanHelpers.IndexOfNullByte(Byte*)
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
       call      qword ptr [7FFF58665818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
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
       call      qword ptr [7FFF58837D50]
       int       3
M00_L03:
       xor       edx,edx
       call      qword ptr [7FFF58A66280]
       mov       rdi,rax
       jmp       short M00_L00
M00_L04:
       xor       ecx,ecx
       xor       r8d,r8d
       jmp       short M00_L01
M00_L05:
       call      qword ptr [7FFF58A66370]
       int       3
M00_L06:
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       jmp       qword ptr [7FFF589D6CD0]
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
       call      qword ptr [7FFF58A66268]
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
       jmp       qword ptr [7FFF586666E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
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
; SharpFFI.Benchmarks.Utf8StringBenchmarks.Create_SpanAction()
;         => Utf8String.Create(_utf8Bytes.Length, _utf8Bytes, static (span, src) => src.AsSpan().CopyTo(span));
;            ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,30
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,[rcx+20]
       mov       esi,[rbx+8]
       mov       rcx,1E4FEC01330
       mov       rdi,[rcx]
       test      rdi,rdi
       je        short M00_L03
M00_L00:
       test      esi,esi
       je        near ptr M00_L04
       lea       ebp,[rsi+1]
       movsxd    rdx,ebp
       mov       rcx,offset MT_System.Byte[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r14,rax
       cmp       ebp,esi
       jb        near ptr M00_L05
       lea       rcx,[r14+10]
       mov       r8,offset SharpFFI.Benchmarks.Utf8StringBenchmarks+<>c.<Create_SpanAction>b__17_0(System.Span`1<Byte>, Byte[])
       cmp       [rdi+18],r8
       jne       near ptr M00_L08
       test      rbx,rbx
       je        near ptr M00_L06
       lea       rdx,[rbx+10]
       mov       r8d,[rbx+8]
M00_L01:
       cmp       r8d,esi
       ja        near ptr M00_L07
       mov       r8d,r8d
       call      qword ptr [7FFF58675818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M00_L02:
       mov       rax,r14
       add       rsp,30
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M00_L03:
       mov       rcx,offset MT_System.Buffers.SpanAction<System.Byte, System.Byte[]>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rdx,1E4FEC01328
       mov       rdx,[rdx]
       mov       rcx,rdi
       mov       r8,offset SharpFFI.Benchmarks.Utf8StringBenchmarks+<>c.<Create_SpanAction>b__17_0(System.Span`1<Byte>, Byte[])
       call      qword ptr [7FFF58676BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,1E4FEC01330
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L04:
       call      qword ptr [7FFF589E6CD0]
       mov       r14,rax
       jmp       short M00_L02
M00_L05:
       call      qword ptr [7FFF58847D50]
       int       3
M00_L06:
       xor       edx,edx
       xor       r8d,r8d
       jmp       near ptr M00_L01
M00_L07:
       call      qword ptr [7FFF58A76148]
       int       3
M00_L08:
       mov       [rsp+20],rcx
       mov       [rsp+28],esi
       lea       rdx,[rsp+20]
       mov       r8,rbx
       mov       rcx,[rdi+8]
       call      qword ptr [rdi+18]
       jmp       near ptr M00_L02
; Total bytes of code 292
```
```assembly
; SharpFFI.Benchmarks.Utf8StringBenchmarks+<>c.<Create_SpanAction>b__17_0(System.Span`1<Byte>, Byte[])
;         => Utf8String.Create(_utf8Bytes.Length, _utf8Bytes, static (span, src) => src.AsSpan().CopyTo(span));
;                                                                                   ^^^^^^^^^^^^^^^^^^^^^^^^^
       sub       rsp,28
       test      r8,r8
       je        short M01_L01
       lea       rax,[r8+10]
       mov       r8d,[r8+8]
M01_L00:
       mov       rcx,[rdx]
       mov       edx,[rdx+8]
       cmp       r8d,edx
       jg        short M01_L02
       mov       r8d,r8d
       mov       rdx,rax
       call      qword ptr [7FFF58675818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       nop
       add       rsp,28
       ret
M01_L01:
       xor       eax,eax
       xor       r8d,r8d
       jmp       short M01_L00
M01_L02:
       call      qword ptr [7FFF58A76148]
       int       3
; Total bytes of code 60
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
; Total bytes of code 299
```
```assembly
; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rdi,r8
       test      rsi,rsi
       je        short M03_L00
       mov       rcx,7FFF58ADD854
       call      CORINFO_HELP_COUNTPROFILE32
       lea       rcx,[rbx+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rdi
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M03_L00:
       mov       rcx,7FFF58ADD850
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFF58A7D188]
       int       3
; Total bytes of code 82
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
       je        short M05_L00
       mov       rcx,rsi
       cmp       [r8],rcx
       je        short M05_L00
       mov       rdx,rax
       call      qword ptr [7FFFB6539090]; Precode of System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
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
; SharpFFI.Benchmarks.Utf8StringBenchmarks.Concat_Utf8String()
;     public Utf8String Concat_Utf8String() => Utf8String.Concat(_halfUtf8A, _halfUtf8B);
;                                              ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rbx,[rcx+50]
       mov       rsi,[rcx+58]
       test      rbx,rbx
       je        near ptr M00_L04
       mov       edi,[rbx+8]
       cmp       edi,1
       jle       near ptr M00_L04
       dec       edi
       mov       edx,edi
       test      edx,edx
       je        near ptr M00_L04
       test      rsi,rsi
       je        near ptr M00_L06
       mov       ebp,[rsi+8]
       cmp       ebp,1
       jle       near ptr M00_L06
       dec       ebp
       mov       edx,ebp
       test      edx,edx
       je        near ptr M00_L06
       add       rbx,10
       add       rsi,10
       mov       r14d,edi
       add       r14d,ebp
       jo        near ptr M00_L13
       lea       ecx,[r14+1]
       cmp       ecx,800
       jge       near ptr M00_L07
       movsxd    rdx,ecx
       mov       rcx,offset MT_System.Byte[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r15,rax
M00_L00:
       test      r15,r15
       je        near ptr M00_L08
       lea       rcx,[r15+10]
       mov       r8d,[r15+8]
M00_L01:
       cmp       edi,r8d
       jg        near ptr M00_L11
       mov       r8d,edi
       mov       rdx,rbx
       call      qword ptr [7FFF58695818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       test      r15,r15
       je        near ptr M00_L09
       cmp       [r15+8],edi
       jl        near ptr M00_L10
       mov       eax,edi
       lea       rcx,[r15+rax+10]
       mov       eax,[r15+8]
       sub       eax,edi
M00_L02:
       cmp       ebp,eax
       jg        near ptr M00_L11
       mov       r8d,ebp
       mov       rdx,rsi
       call      qword ptr [7FFF58695818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       cmp       r14d,[r15+8]
       jae       near ptr M00_L12
       mov       eax,r14d
       mov       byte ptr [r15+rax+10],0
M00_L03:
       mov       rax,r15
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M00_L04:
       test      rsi,rsi
       je        short M00_L05
       mov       ebp,[rsi+8]
       cmp       ebp,1
       jle       short M00_L05
       dec       ebp
       mov       eax,ebp
       test      eax,eax
       je        short M00_L05
       mov       r15,rsi
       jmp       short M00_L03
M00_L05:
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       jmp       qword ptr [7FFF58A06CD0]
M00_L06:
       mov       r15,rbx
       jmp       short M00_L03
M00_L07:
       xor       edx,edx
       call      qword ptr [7FFF58A962B0]
       mov       r15,rax
       jmp       near ptr M00_L00
M00_L08:
       xor       ecx,ecx
       xor       r8d,r8d
       jmp       near ptr M00_L01
M00_L09:
       test      edi,edi
       jne       short M00_L10
       xor       ecx,ecx
       xor       eax,eax
       jmp       near ptr M00_L02
M00_L10:
       call      qword ptr [7FFF58867D50]
       int       3
M00_L11:
       call      qword ptr [7FFF58A96298]
       int       3
M00_L12:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L13:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 382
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
       jmp       qword ptr [7FFF586966E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 313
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
; SharpFFI.Benchmarks.Utf8StringBenchmarks.Baseline_StringConcat()
;     public string Baseline_StringConcat() => string.Concat(_halfStrA, _halfStrB);
;                                              ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,20
       mov       rbx,[rcx+10]
       mov       rsi,[rcx+18]
       test      rbx,rbx
       je        near ptr M00_L02
       mov       edi,[rbx+8]
       test      edi,edi
       je        short M00_L02
       test      rsi,rsi
       je        short M00_L01
       mov       ebp,[rsi+8]
       test      ebp,ebp
       je        short M00_L01
       mov       r14d,edi
       lea       edx,[r14+rbp]
       test      edx,edx
       jl        near ptr M00_L05
       movsxd    rdx,edx
       mov       rcx,offset MT_System.String
       call      00007FFFB83150F0
       mov       r15,rax
       cmp       [r15],r15b
       lea       r13,[r15+0C]
       mov       rcx,r13
       mov       r8d,edi
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFF58665818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,r14d
       lea       rcx,[r13+rcx*2]
       mov       r8d,ebp
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFF58665818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M00_L00:
       mov       rax,r15
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M00_L01:
       mov       r15,rbx
       jmp       short M00_L00
M00_L02:
       test      rsi,rsi
       je        short M00_L03
       mov       ebp,[rsi+8]
       test      ebp,ebp
       sete      al
       movzx     eax,al
       test      eax,eax
       je        short M00_L04
M00_L03:
       mov       r15,22FA41B0008
       jmp       short M00_L00
M00_L04:
       mov       r15,rsi
       jmp       short M00_L00
M00_L05:
       call      qword ptr [7FFF58A66118]
       int       3
; Total bytes of code 203
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M01_L08
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M01_L08
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       jbe       near ptr M01_L05
       cmp       r8,40
       jbe       short M01_L02
       cmp       r8,800
       ja        near ptr M01_L09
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
       nop       word ptr [rax+rax]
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
       jbe       short M01_L03
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
M01_L03:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
M01_L04:
       vzeroupper
       ret
M01_L05:
       test      r8b,18
       je        short M01_L06
       mov       rdx,[rdx]
       mov       [rcx],rdx
       mov       rcx,[rax-8]
       mov       [r10-8],rcx
       jmp       short M01_L04
M01_L06:
       test      r8b,4
       je        short M01_L07
       mov       edx,[rdx]
       mov       [rcx],edx
       mov       ecx,[rax-4]
       mov       [r10-4],ecx
       jmp       short M01_L04
M01_L07:
       test      r8,r8
       je        short M01_L04
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M01_L04
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       short M01_L04
M01_L08:
       cmp       rcx,rdx
       jne       short M01_L09
       cmp       [rdx],dl
       jmp       short M01_L04
M01_L09:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFF586666E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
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
; SharpFFI.Benchmarks.Utf8StringBenchmarks.Span_PropertyAccess()
;         var span = _utf8Str1.Span;
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^
;         return span.Length + span[0];
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       sub       rsp,28
       mov       rax,[rcx+38]
       test      rax,rax
       je        short M00_L01
       mov       ecx,[rax+8]
       cmp       ecx,1
       jle       short M00_L01
       add       rax,10
       dec       ecx
M00_L00:
       test      ecx,ecx
       je        short M00_L02
       movzx     eax,byte ptr [rax]
       add       eax,ecx
       add       rsp,28
       ret
M00_L01:
       xor       eax,eax
       xor       ecx,ecx
       jmp       short M00_L00
M00_L02:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 53
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.Utf8StringBenchmarks.Pin_Fixed_GetPinnableReference()
;         var s = _utf8Str1;
;         ^^^^^^^^^^^^^^^^^^
;         fixed (byte* p = s)
;                ^^^^^^^^^^^
;             return *p + p[s.Length];
;             ^^^^^^^^^^^^^^^^^^^^^^^^
       push      rsi
       push      rbx
       sub       rsp,28
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,[rcx+38]
       mov       rsi,rbx
       test      rsi,rsi
       je        short M00_L02
M00_L00:
       cmp       [rsi],sil
       add       rsi,10
       mov       [rsp+20],rsi
       mov       rax,[rsp+20]
       movzx     ecx,byte ptr [rax]
       test      rbx,rbx
       je        short M00_L03
       mov       edx,[rbx+8]
       cmp       edx,1
       jle       short M00_L03
       dec       edx
M00_L01:
       movsxd    rdx,edx
       movzx     eax,byte ptr [rax+rdx]
       add       eax,ecx
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M00_L02:
       mov       rcx,offset MT_SharpFFI.Primitives.Utf8.Utf8String
       call      qword ptr [7FFF58685728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,144434009E0
       mov       rsi,[rax]
       jmp       short M00_L00
M00_L03:
       xor       edx,edx
       jmp       short M00_L01
; Total bytes of code 111
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M01_L00
       ret
M01_L00:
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
; SharpFFI.Benchmarks.Utf8StringBenchmarks.Equals_SameReference()
;     public bool Equals_SameReference() => _utf8Str1.Equals(_utf8StrSameRef);
;                                           ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       sub       rsp,28
       lea       rdx,[rcx+38]
       mov       rcx,[rcx+40]
       cmp       [rdx],rcx
       jne       short M00_L01
       mov       eax,1
M00_L00:
       add       rsp,28
       ret
M00_L01:
       mov       rdx,[rdx]
       test      rdx,rdx
       je        short M00_L02
       cmp       dword ptr [rdx+8],1
       jg        short M00_L03
M00_L02:
       xor       r8d,r8d
       xor       edx,edx
       jmp       short M00_L04
M00_L03:
       lea       r8,[rdx+10]
       mov       edx,[rdx+8]
       dec       edx
M00_L04:
       test      rcx,rcx
       je        short M00_L05
       cmp       dword ptr [rcx+8],1
       jg        short M00_L06
M00_L05:
       xor       eax,eax
       xor       ecx,ecx
       jmp       short M00_L07
M00_L06:
       lea       rax,[rcx+10]
       mov       ecx,[rcx+8]
       dec       ecx
M00_L07:
       cmp       edx,ecx
       jne       short M00_L10
       mov       r10d,ecx
       cmp       r10,4
       jne       short M00_L08
       mov       ecx,[r8]
       cmp       ecx,[rax]
       sete      al
       movzx     eax,al
       jmp       short M00_L09
M00_L08:
       mov       rcx,r8
       mov       rdx,rax
       mov       r8,r10
       call      qword ptr [7FFF5869C330]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
M00_L09:
       jmp       short M00_L11
M00_L10:
       xor       eax,eax
M00_L11:
       jmp       short M00_L00
; Total bytes of code 130
```
```assembly
; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       cmp       r8,8
       jb        short M01_L06
       cmp       rcx,rdx
       je        short M01_L04
       cmp       r8,10
       jae       short M01_L01
       add       r8,0FFFFFFFFFFFFFFF8
       mov       rax,[rcx]
       sub       rax,[rdx]
       mov       rcx,[rcx+r8]
       sub       rcx,[rdx+r8]
       or        rax,rcx
       sete      al
       movzx     eax,al
M01_L00:
       ret
M01_L01:
       xor       eax,eax
       add       r8,0FFFFFFFFFFFFFFF0
       je        short M01_L03
       movups    xmm0,[rcx]
       movups    xmm1,[rdx]
       pcmpeqb   xmm0,xmm1
       pmovmskb  r10d,xmm0
       cmp       r10d,0FFFF
       jne       short M01_L05
M01_L02:
       add       rax,10
       cmp       r8,rax
       ja        short M01_L10
M01_L03:
       movups    xmm0,[rcx+r8]
       movups    xmm1,[rdx+r8]
       pcmpeqb   xmm0,xmm1
       pmovmskb  eax,xmm0
       cmp       eax,0FFFF
       jne       short M01_L05
M01_L04:
       mov       eax,1
       ret
M01_L05:
       xor       eax,eax
       ret
M01_L06:
       cmp       r8,4
       jb        short M01_L07
       add       r8,0FFFFFFFFFFFFFFFC
       mov       eax,[rcx]
       sub       eax,[rdx]
       mov       ecx,[rcx+r8]
       sub       ecx,[rdx+r8]
       or        eax,ecx
       sete      al
       movzx     eax,al
       jmp       short M01_L00
M01_L07:
       xor       eax,eax
       mov       r10,r8
       and       r10,2
       je        short M01_L08
       movzx     eax,word ptr [rcx]
       movzx     r9d,word ptr [rdx]
       sub       eax,r9d
M01_L08:
       test      r8b,1
       je        short M01_L09
       movzx     ecx,byte ptr [rcx+r10]
       movzx     edx,byte ptr [rdx+r10]
       sub       ecx,edx
       or        eax,ecx
M01_L09:
       test      eax,eax
       sete      al
       movzx     eax,al
       jmp       near ptr M01_L00
M01_L10:
       movups    xmm0,[rcx+rax]
       movups    xmm1,[rdx+rax]
       pcmpeqb   xmm0,xmm1
       pmovmskb  r10d,xmm0
       cmp       r10d,0FFFF
       jne       short M01_L05
       jmp       near ptr M01_L02
; Total bytes of code 237
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.Utf8StringBenchmarks.Equals_DifferentReference()
;     public bool Equals_DifferentReference() => _utf8Str1.Equals(_utf8Str2);
;                                                ^^^^^^^^^^^^^^^^^^^^^^^^^^^
       lea       rax,[rcx+38]
       mov       rcx,[rcx+48]
       mov       rax,[rax]
       cmp       rax,rcx
       je        near ptr M00_L22
       test      rax,rax
       je        near ptr M00_L06
       mov       edx,[rax+8]
       cmp       edx,1
       jle       near ptr M00_L06
       add       rax,10
       dec       edx
M00_L00:
       test      rcx,rcx
       je        near ptr M00_L07
       mov       r8d,[rcx+8]
       cmp       r8d,1
       jle       near ptr M00_L07
       add       rcx,10
       dec       r8d
M00_L01:
       cmp       edx,r8d
       jne       near ptr M00_L21
       mov       rdx,rax
       mov       r10,rcx
       mov       r8d,r8d
       cmp       r8,8
       jb        near ptr M00_L08
       cmp       rdx,r10
       je        short M00_L04
       cmp       r8,40
       jb        near ptr M00_L13
       xor       eax,eax
       add       r8,0FFFFFFFFFFFFFFC0
       je        short M00_L03
       vmovups   zmm0,[rdx]
       vpcmpnequb k1,zmm0,[r10]
       kortestq  k1,k1
       jne       near ptr M00_L20
M00_L02:
       add       rax,40
       cmp       r8,rax
       jbe       short M00_L03
       vmovups   zmm0,[rdx+rax]
       vpcmpnequb k1,zmm0,[r10+rax]
       kortestq  k1,k1
       jne       near ptr M00_L20
       jmp       short M00_L02
M00_L03:
       vmovups   zmm0,[rdx+r8]
       vpcmpeqb  k1,zmm0,[r10+r8]
       kortestq  k1,k1
       jae       near ptr M00_L20
M00_L04:
       mov       eax,1
M00_L05:
       vzeroupper
       ret
M00_L06:
       xor       eax,eax
       xor       edx,edx
       jmp       near ptr M00_L00
M00_L07:
       xor       ecx,ecx
       xor       r8d,r8d
       jmp       near ptr M00_L01
M00_L08:
       cmp       r8,4
       jae       short M00_L11
       xor       edx,edx
       mov       r10,r8
       and       r10,2
       je        short M00_L09
       movzx     edx,word ptr [rax]
       movzx     r9d,word ptr [rcx]
       sub       edx,r9d
M00_L09:
       test      r8b,1
       je        short M00_L10
       movzx     r8d,byte ptr [rax+r10]
       movzx     eax,byte ptr [rcx+r10]
       sub       r8d,eax
       or        edx,r8d
M00_L10:
       test      edx,edx
       sete      al
       movzx     eax,al
       jmp       short M00_L12
M00_L11:
       lea       rdx,[r8-4]
       mov       r8d,[rax]
       sub       r8d,[rcx]
       mov       eax,[rax+rdx]
       sub       eax,[rcx+rdx]
       or        eax,r8d
       sete      al
       movzx     eax,al
M00_L12:
       jmp       short M00_L05
M00_L13:
       cmp       r8,20
       jb        short M00_L16
       xor       eax,eax
       add       r8,0FFFFFFFFFFFFFFE0
       je        short M00_L15
M00_L14:
       vmovups   ymm0,[rdx+rax]
       vpcmpnequb k1,ymm0,[r10+rax]
       kortestd  k1,k1
       jne       near ptr M00_L20
       add       rax,20
       cmp       r8,rax
       ja        short M00_L14
M00_L15:
       vmovups   ymm0,[rdx+r8]
       vpcmpeqb  k1,ymm0,[r10+r8]
       kortestd  k1,k1
       jae       short M00_L20
       jmp       near ptr M00_L04
M00_L16:
       cmp       r8,10
       jb        short M00_L19
       xor       eax,eax
       add       r8,0FFFFFFFFFFFFFFF0
       je        short M00_L18
M00_L17:
       vmovups   xmm0,[rdx+rax]
       vpcmpnequb k1,xmm0,[r10+rax]
       kortestw  k1,k1
       jne       short M00_L20
       add       rax,10
       cmp       r8,rax
       ja        short M00_L17
M00_L18:
       vmovups   xmm0,[rdx+r8]
       vpcmpeqb  k1,xmm0,[r10+r8]
       kortestw  k1,k1
       jae       short M00_L20
       jmp       near ptr M00_L04
M00_L19:
       add       r8,0FFFFFFFFFFFFFFF8
       mov       rdx,[rax]
       sub       rdx,[rcx]
       mov       rax,[rax+r8]
       sub       rax,[rcx+r8]
       or        rax,rdx
       sete      al
       movzx     eax,al
       jmp       near ptr M00_L12
M00_L20:
       xor       eax,eax
       jmp       near ptr M00_L05
M00_L21:
       xor       eax,eax
       jmp       near ptr M00_L05
M00_L22:
       mov       eax,1
       jmp       near ptr M00_L05
; Total bytes of code 522
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.Utf8StringBenchmarks.GetHashCode_Utf8String()
;     public int GetHashCode_Utf8String() => _utf8Str1.GetHashCode();
;                                            ^^^^^^^^^^^^^^^^^^^^^^^
       sub       rsp,38
       xor       eax,eax
       mov       [rsp+28],rax
       mov       rax,[rcx+38]
       test      rax,rax
       je        short M00_L02
       mov       r10d,[rax+8]
       cmp       r10d,1
       jle       short M00_L02
       add       rax,10
       dec       r10d
M00_L00:
       cmp       r10d,10
       jle       short M00_L03
       mov       [rsp+28],rax
       mov       [rsp+30],r10d
       lea       rcx,[rsp+28]
       call      qword ptr [7FFF58A84390]; SharpFFI.Primitives.Utf8.Utf8StringView.GetHashCodeLong(System.ReadOnlySpan`1<Byte>)
M00_L01:
       nop
       add       rsp,38
       ret
M00_L02:
       xor       eax,eax
       xor       r10d,r10d
       jmp       short M00_L00
M00_L03:
       cmp       r10d,4
       jl        short M00_L04
       cmp       r10d,8
       jle       short M00_L05
       mov       [rsp+20],r10d
       lea       r8d,[r10-8]
       movsxd    r8,r8d
       mov       r8d,[rax+r8]
       add       r10d,0FFFFFFFC
       mov       r9d,r10d
       mov       r9d,[rax+r9]
       mov       ecx,[rax]
       mov       edx,[rax+4]
       call      qword ptr [7FFF58A84378]
       jmp       short M00_L01
M00_L04:
       test      r10d,r10d
       je        short M00_L06
       movzx     ecx,byte ptr [rax]
       mov       edx,r10d
       sar       edx,1
       movsxd    rdx,edx
       movzx     edx,byte ptr [rax+rdx]
       shl       edx,8
       or        ecx,edx
       lea       edx,[r10-1]
       movsxd    rdx,edx
       movzx     eax,byte ptr [rax+rdx]
       shl       eax,10
       or        ecx,eax
       mov       eax,r10d
       shl       eax,18
       or        ecx,eax
       add       rsp,38
       jmp       qword ptr [7FFF58A84318]
M00_L05:
       lea       edx,[r10-4]
       movsxd    rdx,edx
       mov       edx,[rax+rdx]
       mov       ecx,[rax]
       mov       r8d,r10d
       add       rsp,38
       jmp       qword ptr [7FFF58A84360]
M00_L06:
       xor       ecx,ecx
       add       rsp,38
       jmp       qword ptr [7FFF58A84318]
; Total bytes of code 225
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
       mov       dword ptr [rsp+20],0FE3A6A33
       mov       dword ptr [rsp+24],6002F082
       mov       dword ptr [rsp+28],0DA17260B
       mov       dword ptr [rsp+2C],3BDFAC5A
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
       lea       rcx,[7FFF586FAEF0]
       mov       ecx,[rcx+rdx*4]
       lea       rax,[M01_L00]
       add       rcx,rax
       jmp       rcx
       mov       edx,[rbx]
       lea       rcx,[rsp+20]
       call      qword ptr [7FFF58A86220]
       lea       rsi,[rbx+4]
       mov       edx,[rsi]
       lea       rcx,[rsp+20]
       call      qword ptr [7FFF58A86220]
       add       rsi,4
       mov       edx,[rsi]
       lea       rcx,[rsp+20]
       call      qword ptr [7FFF58A86220]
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
       call      qword ptr [7FFF58A86220]
       add       rsi,4
       jmp       near ptr M01_L03
M01_L09:
       movzx     edx,byte ptr [rsi]
       lea       rcx,[rsp+20]
       call      qword ptr [7FFF58A86220]
       inc       rsi
       jmp       near ptr M01_L04
M01_L10:
       mov       edx,0F06D8DBC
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

