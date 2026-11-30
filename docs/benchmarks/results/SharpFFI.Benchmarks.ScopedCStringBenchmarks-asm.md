## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.ScopedCStringBenchmarks.Baseline_Marshal_Utf8()
;         IntPtr ptr = Marshal.StringToCoTaskMemUTF8(_str);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             return (int)ptr;
;             ^^^^^^^^^^^^^^^^
;     }
;     ^
;             Marshal.FreeCoTaskMem(ptr);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^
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
       vzeroupper
       lea       rbp,[rsp+0E0]
       xor       eax,eax
       mov       [rbp-58],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-50],xmm4
       mov       [rbp-40],rax
       mov       rbx,rcx
       lea       rcx,[rbp-90]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rsi,rax
       mov       rcx,rsp
       mov       [rbp-78],rcx
       mov       rcx,rbp
       mov       [rbp-68],rcx
       mov       rbx,[rbx+8]
       mov       [rbp-98],rbx
       test      rbx,rbx
       je        near ptr M00_L05
       mov       rcx,24237400108
       mov       rdi,[rcx]
       mov       [rbp-0A0],rdi
       mov       ecx,[rbx+8]
       cmp       ecx,2AAAAAA9
       ja        near ptr M00_L06
       lea       r14d,[rcx+rcx*2]
       add       r14d,3
       mov       ecx,r14d
       add       ecx,1
       jo        near ptr M00_L10
       mov       rax,7FFF56953E58
       mov       [rbp-80],rax
       lea       rax,[M00_L00]
       mov       [rbp-70],rax
       lea       rax,[rbp-90]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FF892C43780
       call      rax
M00_L00:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFFB65A3A90],0
       je        short M00_L01
       call      qword ptr [7FFFB6592648]; CORINFO_HELP_STOP_FOR_GC
M00_L01:
       mov       rcx,[rbp-88]
       mov       [rsi+8],rcx
       mov       rbx,rax
       test      rbx,rbx
       je        near ptr M00_L07
       mov       rdi,[rbp-0A0]
       mov       rsi,[rbp-98]
       lea       r15,[rsi+0C]
       mov       esi,[rsi+8]
       test      r14d,r14d
       jl        near ptr M00_L08
       mov       r13,rbx
       mov       [rbp-40],r15
       mov       [rbp-48],r13
       lea       rcx,[rbp-50]
       mov       [rsp+20],rcx
       lea       rcx,[rbp-58]
       mov       [rsp+28],rcx
       mov       rcx,r15
       mov       edx,esi
       mov       r8,r13
       mov       r9d,r14d
       call      qword ptr [7FFF56657C00]; System.Text.Unicode.Utf8Utility.TranscodeToUtf8(Char*, Int32, Byte*, Int32, Char* ByRef, Byte* ByRef)
       mov       rcx,[rbp-50]
       sub       rcx,r15
       mov       rdx,rcx
       shr       rdx,3F
       add       rcx,rdx
       sar       rcx,1
       mov       eax,[rbp-58]
       sub       eax,r13d
       cmp       ecx,esi
       jne       short M00_L09
M00_L02:
       xor       ecx,ecx
       mov       [rbp-40],rcx
       mov       [rbp-48],rcx
       cdqe
       mov       byte ptr [rbx+rax],0
M00_L03:
       mov       esi,ebx
       test      rbx,0FFFFFFFFFFFF0000
       je        short M00_L04
       mov       rcx,rbx
       call      00007FFF56643690
M00_L04:
       mov       eax,esi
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
M00_L05:
       xor       ebx,ebx
       jmp       short M00_L03
M00_L06:
       call      qword ptr [7FFF56A46340]
       int       3
M00_L07:
       mov       rcx,offset MT_System.OutOfMemoryException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rcx,rbx
       call      qword ptr [7FFF56A46358]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M00_L08:
       call      qword ptr [7FFF56827D50]
       int       3
M00_L09:
       mov       [rsp+20],r14d
       mov       [rsp+28],ecx
       mov       [rsp+30],eax
       mov       dword ptr [rsp+38],1
       mov       rcx,rdi
       mov       rdx,r15
       mov       r8d,esi
       mov       r9,r13
       call      qword ptr [7FFF56A463D0]
       jmp       near ptr M00_L02
M00_L10:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 517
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
       jae       near ptr M01_L05
M01_L00:
       sub       rax,rbx
       cmp       rax,4
       jb        short M01_L02
       lea       rsi,[rbx+rax-4]
       mov       rdi,[rcx+rbx*2]
       mov       rbp,0FF80FF80FF80FF80
       test      rbp,rdi
       jne       near ptr M01_L28
M01_L01:
       vmovq     xmm0,rdi
       vpackuswb xmm0,xmm0,xmm0
       vmovd     dword ptr [r8+rbx],xmm0
       add       rbx,4
       cmp       rbx,rsi
       ja        short M01_L02
       mov       rdi,[rcx+rbx*2]
       mov       rbp,0FF80FF80FF80FF80
       test      rbp,rdi
       jne       near ptr M01_L28
       jmp       short M01_L01
M01_L02:
       test      al,2
       jne       near ptr M01_L26
M01_L03:
       test      al,1
       jne       near ptr M01_L27
M01_L04:
       lea       rcx,[rcx+rbx*2]
       add       r8,rbx
       cmp       ebx,edx
       jne       near ptr M01_L32
       mov       [r10],rcx
       mov       [r11],r8
       xor       eax,eax
       vzeroupper
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M01_L05:
       mov       rsi,[rcx]
       mov       rdi,0FF80FF80FF80FF80
       test      rdi,rsi
       mov       rdi,rsi
       jne       near ptr M01_L28
       cmp       rax,80
       jb        near ptr M01_L12
       mov       rbx,rcx
       vmovups   zmm0,[rbx]
       vptestmd  k1,zmm0,dword bcst [7FFF566CB540]
       kortestw  k1,k1
       je        short M01_L06
       xor       ebx,ebx
       jmp       near ptr M01_L11
M01_L06:
       mov       rsi,r8
       vpackuswb zmm0,zmm0,zmm0
       vmovups   zmm1,[7FFF566CB580]
       vpermq    zmm0,zmm1,zmm0
       vmovups   [rsi],ymm0
       mov       edi,20
       test      r8b,20
       jne       short M01_L07
       vmovups   zmm0,[rbx+40]
       vptestmd  k1,zmm0,dword bcst [7FFF566CB540]
       kortestw  k1,k1
       jne       near ptr M01_L09
       vpackuswb zmm0,zmm0,zmm0
       vmovups   zmm1,[7FFF566CB580]
       vpermq    zmm0,zmm1,zmm0
       vmovups   [rsi+20],ymm0
M01_L07:
       mov       rdi,r8
       and       rdi,3F
       neg       rdi
       add       rdi,40
       lea       rbp,[rax-40]
M01_L08:
       vmovups   zmm0,[rbx+rdi*2]
       vmovups   zmm1,[rbx+rdi*2+40]
       vmovaps   zmm2,zmm0
       vpternlogd zmm2,zmm1,dword bcst [7FFF566CB540],0A8
       vptestmw  k1,zmm2,zmm2
       kortestd  k1,k1
       jne       short M01_L10
       vpackuswb zmm0,zmm0,zmm1
       vmovups   zmm1,[7FFF566CB580]
       vpermq    zmm0,zmm1,zmm0
       vmovups   [rsi+rdi],zmm0
       add       rdi,40
       cmp       rdi,rbp
       jbe       short M01_L08
M01_L09:
       mov       rbx,rdi
       jmp       short M01_L11
M01_L10:
       vptestmd  k1,zmm0,dword bcst [7FFF566CB540]
       kortestw  k1,k1
       jne       short M01_L09
       vpackuswb zmm0,zmm0,zmm0
       vmovups   zmm1,[7FFF566CB580]
       vpermq    zmm0,zmm1,zmm0
       vmovups   [rsi+rdi],ymm0
       add       rdi,20
       jmp       short M01_L09
M01_L11:
       jmp       near ptr M01_L00
M01_L12:
       cmp       rax,40
       jb        near ptr M01_L19
       mov       rbx,rcx
       vmovups   ymm0,[rbx]
       vptest    ymm0,ymmword ptr [7FFF566CB5C0]
       je        short M01_L13
       xor       ebx,ebx
       jmp       near ptr M01_L18
M01_L13:
       mov       rsi,r8
       vpackuswb ymm0,ymm0,ymm0
       vpermq    ymm0,ymm0,0D8
       vmovups   [rsi],xmm0
       mov       edi,10
       test      r8b,10
       jne       short M01_L14
       vmovups   ymm0,[rbx+20]
       vptest    ymm0,ymmword ptr [7FFF566CB5C0]
       jne       short M01_L16
       vpackuswb ymm0,ymm0,ymm0
       vpermq    ymm0,ymm0,0D8
       vmovups   [rsi+10],xmm0
M01_L14:
       mov       rdi,r8
       and       rdi,1F
       neg       rdi
       add       rdi,20
       lea       rbp,[rax-20]
M01_L15:
       vmovups   ymm0,[rbx+rdi*2]
       vmovups   ymm1,[rbx+rdi*2+20]
       vmovaps   ymm2,ymm0
       vpternlogd ymm2,ymm1,dword bcst [7FFF566CB540],0A8
       vptest    ymm2,ymm2
       jne       short M01_L17
       vpackuswb ymm0,ymm0,ymm1
       vpermq    ymm0,ymm0,0D8
       vmovups   [rsi+rdi],ymm0
       add       rdi,20
       cmp       rdi,rbp
       jbe       short M01_L15
M01_L16:
       mov       rbx,rdi
       jmp       short M01_L18
M01_L17:
       vptest    ymm0,ymmword ptr [7FFF566CB5C0]
       jne       short M01_L16
       vpackuswb ymm0,ymm0,ymm0
       vpermq    ymm0,ymm0,0D8
       vmovups   [rsi+rdi],xmm0
       add       rdi,10
       jmp       short M01_L16
M01_L18:
       jmp       near ptr M01_L00
M01_L19:
       mov       rbx,rcx
       vmovups   xmm0,[rbx]
       vptest    xmm0,xmmword ptr [7FFF566CB5C0]
       je        short M01_L20
       xor       ebx,ebx
       jmp       near ptr M01_L25
M01_L20:
       mov       rsi,r8
       vpackuswb xmm0,xmm0,xmm0
       vmovsd    qword ptr [rsi],xmm0
       mov       edi,8
       test      r8b,8
       jne       short M01_L21
       vmovups   xmm0,[rbx+10]
       vptest    xmm0,xmmword ptr [7FFF566CB5C0]
       jne       short M01_L23
       vpackuswb xmm0,xmm0,xmm0
       vmovsd    qword ptr [rsi+8],xmm0
M01_L21:
       mov       rdi,r8
       and       rdi,0F
       neg       rdi
       add       rdi,10
       lea       rbp,[rax-10]
M01_L22:
       vmovups   xmm0,[rbx+rdi*2]
       vmovups   xmm1,[rbx+rdi*2+10]
       vmovaps   xmm2,xmm0
       vpternlogd xmm2,xmm1,dword bcst [7FFF566CB540],0A8
       vptest    xmm2,xmm2
       jne       short M01_L24
       vpackuswb xmm0,xmm0,xmm1
       vmovups   [rsi+rdi],xmm0
       add       rdi,10
       cmp       rdi,rbp
       jbe       short M01_L22
M01_L23:
       mov       rbx,rdi
       jmp       short M01_L25
M01_L24:
       vptest    xmm0,xmmword ptr [7FFF566CB5C0]
       jne       short M01_L23
       vpackuswb xmm0,xmm0,xmm0
       vmovsd    qword ptr [rsi+rdi],xmm0
       add       rdi,8
       jmp       short M01_L23
M01_L25:
       jmp       near ptr M01_L00
M01_L26:
       mov       esi,[rcx+rbx*2]
       test      esi,0FF80FF80
       jne       short M01_L29
       lea       rdi,[r8+rbx]
       mov       [rdi],sil
       shr       esi,10
       mov       [rdi+1],sil
       add       rbx,2
       jmp       near ptr M01_L03
M01_L27:
       movzx     esi,word ptr [rcx+rbx*2]
       cmp       esi,7F
       ja        near ptr M01_L04
       jmp       short M01_L30
M01_L28:
       mov       eax,edi
       test      eax,0FF80FF80
       jne       short M01_L31
       lea       rsi,[r8+rbx]
       mov       [rsi],al
       shr       eax,10
       mov       [rsi+1],al
       shr       rdi,20
       mov       eax,edi
       add       rbx,2
       mov       esi,eax
M01_L29:
       test      esi,0FF80
       jne       near ptr M01_L04
M01_L30:
       mov       [r8+rbx],sil
       inc       rbx
       jmp       near ptr M01_L04
M01_L31:
       mov       esi,eax
       jmp       short M01_L29
M01_L32:
       sub       edx,ebx
       sub       r9d,ebx
       cmp       edx,2
       jl        near ptr M01_L69
       mov       eax,edx
       lea       rax,[rcx+rax*2-4]
M01_L33:
       mov       ebx,[rcx]
       jmp       near ptr M01_L58
M01_L34:
       cmp       r9d,2
       jl        near ptr M01_L70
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
       jle       short M01_L35
       jmp       short M01_L36
M01_L35:
       mov       rsi,rbx
M01_L36:
       mov       ebx,esi
       shr       ebx,3
       xor       edi,edi
       jmp       short M01_L38
M01_L37:
       vmovups   xmm0,[rcx]
       vptest    xmm0,xmmword ptr [7FFF566CB5C0]
       jne       short M01_L39
       vpackuswb xmm0,xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       add       rcx,10
       add       r8,8
       inc       edi
M01_L38:
       cmp       edi,ebx
       jb        short M01_L37
       lea       ebx,[rdi*8]
       sub       r9d,ebx
       test      sil,4
       je        near ptr M01_L66
       mov       rbx,[rcx]
       mov       rsi,0FF80FF80FF80FF80
       test      rsi,rbx
       jne       short M01_L40
       jmp       near ptr M01_L61
M01_L39:
       shl       edi,3
       sub       r9d,edi
       vmovq     rbx,xmm0
       mov       rsi,0FF80FF80FF80FF80
       test      rsi,rbx
       jne       short M01_L40
       vpackuswb xmm1,xmm0,xmm0
       vmovd     dword ptr [r8],xmm1
       add       rcx,8
       add       r8,4
       add       r9d,0FFFFFFFC
       vpextrq   rbx,xmm0,1
M01_L40:
       mov       esi,ebx
       test      esi,0FF80FF80
       jne       short M01_L41
       mov       edi,esi
       shr       edi,8
       or        edi,esi
       mov       [r8],di
       add       rcx,4
       add       r8,2
       add       r9d,0FFFFFFFE
       shr       rbx,20
       mov       esi,ebx
M01_L41:
       test      esi,0FF80
       jne       short M01_L42
       test      r9d,r9d
       je        near ptr M01_L77
       jmp       short M01_L43
M01_L42:
       test      esi,0F800
       jne       near ptr M01_L59
       jmp       near ptr M01_L47
M01_L43:
       mov       [r8],sil
       add       rcx,2
       inc       r8
       dec       r9d
       cmp       rcx,rax
       ja        near ptr M01_L68
       mov       esi,[rcx]
       jmp       short M01_L42
M01_L44:
       cmp       r9d,2
       jl        near ptr M01_L77
       jmp       short M01_L48
M01_L45:
       cmp       r9d,4
       jl        short M01_L46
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
       ja        near ptr M01_L68
       mov       esi,[rcx]
       lea       ebx,[rsi-80]
       movzx     ebx,bx
       cmp       ebx,780
       jl        short M01_L47
       mov       ebx,esi
       jmp       near ptr M01_L58
M01_L46:
       mov       ebx,esi
       jmp       near ptr M01_L70
M01_L47:
       lea       ebx,[rsi-800000]
       cmp       ebx,77FFFFF
       jbe       short M01_L45
       jmp       short M01_L44
M01_L48:
       lea       ebx,[rsi*4]
       and       ebx,1F00
       mov       edi,esi
       and       edi,3F
       lea       ebx,[rbx+rdi+0C080]
       movbe     [r8],bx
       cmp       esi,800000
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
       mov       esi,[rcx]
       jmp       near ptr M01_L59
M01_L51:
       test      esi,0F8000000
       jne       short M01_L53
       jmp       short M01_L54
M01_L52:
       lea       ebx,[rsi+23FF2800]
       test      ebx,0FC00FC00
       je        near ptr M01_L64
       jmp       near ptr M01_L63
M01_L53:
       lea       ebx,[rsi+28000000]
       cmp       ebx,8000000
       jb        short M01_L54
       cmp       r9d,6
       jge       short M01_L55
M01_L54:
       cmp       r9d,3
       jl        near ptr M01_L77
       jmp       short M01_L56
M01_L55:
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
       ja        near ptr M01_L68
       mov       esi,[rcx]
       test      esi,0F800
       jne       near ptr M01_L59
       mov       ebx,esi
       jmp       short M01_L58
M01_L56:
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
       jb        short M01_L57
       cmp       rcx,rax
       ja        near ptr M01_L68
       jmp       short M01_L60
M01_L57:
       test      r9d,r9d
       je        near ptr M01_L77
       shr       esi,10
       mov       [r8],sil
       add       rcx,2
       inc       r8
       dec       r9d
       cmp       rcx,rax
       ja        near ptr M01_L68
       mov       esi,[rcx]
       test      esi,0F800
       jne       short M01_L59
       mov       ebx,esi
M01_L58:
       test      ebx,0FF80FF80
       je        near ptr M01_L34
       mov       esi,ebx
       jmp       near ptr M01_L41
M01_L59:
       lea       ebx,[rsi-0D800]
       test      ebx,0F800
       je        near ptr M01_L52
       jmp       near ptr M01_L51
M01_L60:
       mov       esi,[rcx]
       jmp       near ptr M01_L41
M01_L61:
       vmovq     xmm0,rbx
       vpackuswb xmm0,xmm0,xmm0
       vmovd     dword ptr [r8],xmm0
       add       rcx,8
       jmp       short M01_L65
M01_L62:
       shr       esi,10
       mov       [r8+2],sil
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
       movzx     ebx,word ptr [rcx]
       jmp       short M01_L71
M01_L70:
       movzx     ebx,bx
M01_L71:
       cmp       ebx,7F
       ja        short M01_L72
       test      r9d,r9d
       je        near ptr M01_L77
       mov       [r8],bl
       add       rcx,2
       inc       r8
       jmp       near ptr M01_L75
M01_L72:
       cmp       ebx,800
       jae       short M01_L73
       cmp       r9d,2
       jl        near ptr M01_L77
       mov       r9d,ebx
       and       r9d,3F
       or        r9d,0FFFFFF80
       mov       [r8+1],r9b
       shr       ebx,6
       or        ebx,0FFFFFFC0
       mov       [r8],bl
       add       rcx,2
       add       r8,2
       jmp       short M01_L75
M01_L73:
       lea       eax,[rbx-0D800]
       cmp       eax,7FF
       jbe       short M01_L74
       cmp       r9d,3
       jl        short M01_L77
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
       jmp       short M01_L75
M01_L74:
       cmp       ebx,0DBFF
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
       mov       [r10],rcx
       mov       [r11],r8
       vzeroupper
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 2273
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.ScopedCStringBenchmarks.Baseline_Marshal_Utf16()
;         IntPtr ptr = Marshal.StringToHGlobalUni(_str);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             return (int)ptr;
;             ^^^^^^^^^^^^^^^^
;     }
;     ^
;             Marshal.FreeHGlobal(ptr);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^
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
       lea       rcx,[rbp-70]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rsi,rax
       mov       rdx,rsp
       mov       [rbp-58],rdx
       mov       rdx,rbp
       mov       [rbp-48],rdx
       mov       rbx,[rbx+8]
       mov       [rbp-78],rbx
       test      rbx,rbx
       je        near ptr M00_L04
       mov       edi,[rbx+8]
       lea       edx,[rdi*2+2]
       cmp       edi,edx
       jg        near ptr M00_L05
       movsxd    rdx,edx
       xor       ecx,ecx
       mov       rax,7FFF567DD9F8
       mov       [rbp-60],rax
       lea       rax,[M00_L00]
       mov       [rbp-50],rax
       lea       rax,[rbp-70]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FF892AC7C40
       call      rax
M00_L00:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFFB65A3A90],0
       je        short M00_L01
       call      qword ptr [7FFFB6592648]; CORINFO_HELP_STOP_FOR_GC
M00_L01:
       mov       r8,[rbp-68]
       mov       [rsi+8],r8
       mov       rbx,rax
       test      rbx,rbx
       je        short M00_L06
       mov       rcx,rbx
       mov       r8d,edi
       add       r8,r8
       mov       rdx,[rbp-78]
       add       rdx,0C
       call      qword ptr [7FFF56665818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,edi
       mov       word ptr [rbx+rcx*2],0
M00_L02:
       mov       esi,ebx
       test      rbx,0FFFFFFFFFFFF0000
       je        short M00_L03
       mov       rcx,rbx
       call      00007FFF566580A8
M00_L03:
       mov       eax,esi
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
M00_L04:
       xor       ebx,ebx
       jmp       short M00_L02
M00_L05:
       mov       ecx,11
       call      qword ptr [7FFF5666F348]
       int       3
M00_L06:
       mov       rcx,offset MT_System.OutOfMemoryException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rcx,rbx
       call      qword ptr [7FFF56A55F20]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 301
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
       jbe       short M01_L04
       cmp       r8,40
       ja        near ptr M01_L07
M01_L00:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       ja        short M01_L03
M01_L01:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
M01_L02:
       vzeroupper
       ret
M01_L03:
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       jbe       short M01_L01
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       short M01_L01
M01_L04:
       test      r8b,18
       je        short M01_L05
       mov       rdx,[rdx]
       mov       [rcx],rdx
       mov       rcx,[rax-8]
       mov       [r10-8],rcx
       jmp       short M01_L02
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
       jmp       qword ptr [7FFF566666E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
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
       call      qword ptr [7FFFB60B9030]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rcx,[rbp-0A8]
       mov       rdx,[rbp-0B0]
       mov       r8,[rbp-0B8]
       call      qword ptr [rax]
       lea       rcx,[rbp-0A0]
       call      qword ptr [7FFFB60B9038]; CORINFO_HELP_JIT_PINVOKE_END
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
       call      qword ptr [7FFFB60BEC68]
       mov       rsi,rax
       mov       rcx,rax
       call      qword ptr [7FFFB60B9058]; Precode of System.RuntimeTypeHandle.GetRuntimeTypeFromHandle(IntPtr)
       mov       rdx,rax
       mov       rcx,rbx
       mov       r8d,1
       call      qword ptr [7FFFB60CA5E8]
       mov       r8,rax
       test      r8,r8
       je        short M03_L00
       mov       rcx,rsi
       cmp       [r8],rcx
       je        short M03_L00
       mov       rdx,rax
       call      qword ptr [7FFFB60B9090]; Precode of System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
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
; SharpFFI.Benchmarks.ScopedCStringBenchmarks.Baseline_Marshal_Utf8()
;         IntPtr ptr = Marshal.StringToCoTaskMemUTF8(_str);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             return (int)ptr;
;             ^^^^^^^^^^^^^^^^
;     }
;     ^
;             Marshal.FreeCoTaskMem(ptr);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^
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
       vzeroupper
       lea       rbp,[rsp+0E0]
       xor       eax,eax
       mov       [rbp-58],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-50],xmm4
       mov       [rbp-40],rax
       mov       rbx,rcx
       lea       rcx,[rbp-90]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rsi,rax
       mov       rcx,rsp
       mov       [rbp-78],rcx
       mov       rcx,rbp
       mov       [rbp-68],rcx
       mov       rbx,[rbx+8]
       mov       [rbp-98],rbx
       test      rbx,rbx
       je        near ptr M00_L05
       mov       rcx,2BE5C000108
       mov       rdi,[rcx]
       mov       [rbp-0A0],rdi
       mov       ecx,[rbx+8]
       cmp       ecx,2AAAAAA9
       ja        near ptr M00_L06
       lea       r14d,[rcx+rcx*2]
       add       r14d,3
       mov       ecx,r14d
       add       ecx,1
       jo        near ptr M00_L10
       mov       rax,7FFF56933E58
       mov       [rbp-80],rax
       lea       rax,[M00_L00]
       mov       [rbp-70],rax
       lea       rax,[rbp-90]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FF892C43780
       call      rax
M00_L00:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFFB65A3A90],0
       je        short M00_L01
       call      qword ptr [7FFFB6592648]; CORINFO_HELP_STOP_FOR_GC
M00_L01:
       mov       rcx,[rbp-88]
       mov       [rsi+8],rcx
       mov       rbx,rax
       test      rbx,rbx
       je        near ptr M00_L07
       mov       rdi,[rbp-0A0]
       mov       rsi,[rbp-98]
       lea       r15,[rsi+0C]
       mov       esi,[rsi+8]
       test      r14d,r14d
       jl        near ptr M00_L08
       mov       r13,rbx
       mov       [rbp-40],r15
       mov       [rbp-48],r13
       lea       rcx,[rbp-50]
       mov       [rsp+20],rcx
       lea       rcx,[rbp-58]
       mov       [rsp+28],rcx
       mov       rcx,r15
       mov       edx,esi
       mov       r8,r13
       mov       r9d,r14d
       call      qword ptr [7FFF56637C00]; System.Text.Unicode.Utf8Utility.TranscodeToUtf8(Char*, Int32, Byte*, Int32, Char* ByRef, Byte* ByRef)
       mov       rcx,[rbp-50]
       sub       rcx,r15
       mov       rdx,rcx
       shr       rdx,3F
       add       rcx,rdx
       sar       rcx,1
       mov       eax,[rbp-58]
       sub       eax,r13d
       cmp       ecx,esi
       jne       short M00_L09
M00_L02:
       xor       ecx,ecx
       mov       [rbp-40],rcx
       mov       [rbp-48],rcx
       cdqe
       mov       byte ptr [rbx+rax],0
M00_L03:
       mov       esi,ebx
       test      rbx,0FFFFFFFFFFFF0000
       je        short M00_L04
       mov       rcx,rbx
       call      00007FFF56623690
M00_L04:
       mov       eax,esi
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
M00_L05:
       xor       ebx,ebx
       jmp       short M00_L03
M00_L06:
       call      qword ptr [7FFF56A26358]
       int       3
M00_L07:
       mov       rcx,offset MT_System.OutOfMemoryException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rcx,rbx
       call      qword ptr [7FFF56A26370]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M00_L08:
       call      qword ptr [7FFF56807D50]
       int       3
M00_L09:
       mov       [rsp+20],r14d
       mov       [rsp+28],ecx
       mov       [rsp+30],eax
       mov       dword ptr [rsp+38],1
       mov       rcx,rdi
       mov       rdx,r15
       mov       r8d,esi
       mov       r9,r13
       call      qword ptr [7FFF56A263E8]
       jmp       near ptr M00_L02
M00_L10:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 517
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
       jae       near ptr M01_L22
M01_L00:
       sub       rax,rbx
       cmp       rax,4
       jb        near ptr M01_L44
       lea       rsi,[rbx+rax-4]
M01_L01:
       mov       rdi,[rcx+rbx*2]
       mov       rbp,0FF80FF80FF80FF80
       test      rbp,rdi
       je        near ptr M01_L43
M01_L02:
       mov       eax,edi
       test      eax,0FF80FF80
       je        near ptr M01_L47
M01_L03:
       test      eax,0FF80
       je        near ptr M01_L48
M01_L04:
       lea       rcx,[rcx+rbx*2]
       add       r8,rbx
       cmp       ebx,edx
       je        near ptr M01_L49
       sub       edx,ebx
       sub       r9d,ebx
       cmp       edx,2
       jl        near ptr M01_L11
       mov       eax,edx
       lea       rax,[rcx+rax*2-4]
M01_L05:
       mov       ebx,[rcx]
M01_L06:
       test      ebx,0FF80FF80
       je        near ptr M01_L50
M01_L07:
       test      ebx,0FF80
       jne       short M01_L08
       test      r9d,r9d
       je        near ptr M01_L21
       mov       [r8],bl
       add       rcx,2
       inc       r8
       dec       r9d
       cmp       rcx,rax
       ja        short M01_L10
       mov       ebx,[rcx]
M01_L08:
       test      ebx,0F800
       jne       near ptr M01_L19
       lea       esi,[rbx-800000]
       cmp       esi,77FFFFF
       ja        near ptr M01_L16
M01_L09:
       cmp       r9d,4
       jl        near ptr M01_L66
       mov       esi,ebx
       shr       esi,6
       and       esi,1F001F
       shl       ebx,8
       and       ebx,3F003F00
       add       ebx,esi
       add       ebx,80C080C0
       mov       [r8],ebx
       add       rcx,4
       add       r8,4
       add       r9d,0FFFFFFFC
       cmp       rcx,rax
       jbe       near ptr M01_L57
M01_L10:
       sub       rax,rcx
       mov       rdx,rax
       shr       rdx,3F
       add       rdx,rax
       sar       rdx,1
       add       edx,2
M01_L11:
       test      edx,edx
       je        short M01_L14
       movzx     eax,word ptr [rcx]
M01_L12:
       cmp       eax,7F
       ja        near ptr M01_L67
       test      r9d,r9d
       je        near ptr M01_L21
       mov       [r8],al
       add       rcx,2
       inc       r8
M01_L13:
       cmp       edx,1
       jg        near ptr M01_L21
M01_L14:
       xor       eax,eax
M01_L15:
       mov       [r10],rcx
       mov       [r11],r8
       vzeroupper
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M01_L16:
       cmp       r9d,2
       jl        near ptr M01_L21
       lea       esi,[rbx*4]
       and       esi,1F00
       mov       edi,ebx
       and       edi,3F
       lea       esi,[rsi+rdi+0C080]
       movbe     [r8],si
       cmp       ebx,800000
       jae       near ptr M01_L59
       cmp       r9d,3
       jl        near ptr M01_L64
       shr       ebx,10
       mov       [r8+2],bl
       add       rcx,4
       add       r8,3
       add       r9d,0FFFFFFFD
M01_L17:
       cmp       rcx,rax
       jbe       near ptr M01_L05
       jmp       near ptr M01_L10
M01_L18:
       lea       esi,[rbx*4]
       and       esi,3F00
       mov       edi,ebx
       and       edi,3F
       shl       edi,10
       or        esi,edi
       mov       edi,ebx
       shr       edi,4
       and       edi,0F000000
       mov       ebp,ebx
       shr       ebp,0C
       and       ebp,0F
       or        edi,ebp
       add       esi,edi
       add       esi,0E08080E0
       mov       [r8],esi
       mov       esi,ebx
       shr       esi,16
       and       esi,3F
       shr       ebx,8
       and       ebx,3F00
       add       ebx,esi
       add       ebx,8080
       mov       [r8+4],bx
       add       rcx,4
       add       r8,6
       add       r9d,0FFFFFFFA
       cmp       rcx,rax
       ja        near ptr M01_L10
       mov       ebx,[rcx]
       test      ebx,0F800
       je        near ptr M01_L06
M01_L19:
       lea       esi,[rbx-0D800]
       test      esi,0F800
       je        near ptr M01_L62
       test      ebx,0F8000000
       je        short M01_L20
       lea       esi,[rbx+28000000]
       cmp       esi,8000000
       jb        short M01_L20
       cmp       r9d,6
       jge       near ptr M01_L18
M01_L20:
       cmp       r9d,3
       jl        short M01_L21
       lea       esi,[rbx*4]
       and       esi,3F00
       movzx     edi,bx
       shr       edi,0C
       add       esi,edi
       add       esi,80E0
       mov       [r8],si
       mov       esi,ebx
       and       esi,3F
       or        esi,0FFFFFF80
       mov       [r8+2],sil
       add       rcx,2
       add       r8,3
       add       r9d,0FFFFFFFD
       cmp       ebx,800000
       jae       near ptr M01_L60
       test      r9d,r9d
       je        short M01_L21
       shr       ebx,10
       mov       [r8],bl
       add       rcx,2
       inc       r8
       dec       r9d
       cmp       rcx,rax
       ja        near ptr M01_L10
       mov       ebx,[rcx]
       test      ebx,0F800
       jne       near ptr M01_L19
       jmp       near ptr M01_L06
M01_L21:
       mov       eax,1
       jmp       near ptr M01_L15
M01_L22:
       mov       rsi,[rcx]
       mov       rdi,0FF80FF80FF80FF80
       test      rdi,rsi
       mov       rdi,rsi
       jne       near ptr M01_L02
       cmp       rax,80
       jb        near ptr M01_L29
       mov       rbx,rcx
       vmovups   zmm0,[rbx]
       vptestmd  k1,zmm0,dword bcst [7FFF566AB600]
       kortestw  k1,k1
       je        short M01_L23
       xor       ebx,ebx
       jmp       near ptr M01_L28
M01_L23:
       mov       rsi,r8
       vpackuswb zmm0,zmm0,zmm0
       vmovups   zmm1,[7FFF566AB640]
       vpermq    zmm0,zmm1,zmm0
       vmovups   [rsi],ymm0
       mov       edi,20
       test      r8b,20
       jne       short M01_L24
       vmovups   zmm0,[rbx+40]
       vptestmd  k1,zmm0,dword bcst [7FFF566AB600]
       kortestw  k1,k1
       jne       near ptr M01_L26
       vpackuswb zmm0,zmm0,zmm0
       vmovups   zmm1,[7FFF566AB640]
       vpermq    zmm0,zmm1,zmm0
       vmovups   [rsi+20],ymm0
M01_L24:
       mov       rdi,r8
       and       rdi,3F
       neg       rdi
       add       rdi,40
       lea       rbp,[rax-40]
M01_L25:
       vmovups   zmm0,[rbx+rdi*2]
       vmovups   zmm1,[rbx+rdi*2+40]
       vmovaps   zmm2,zmm0
       vpternlogd zmm2,zmm1,dword bcst [7FFF566AB600],0A8
       vptestmw  k1,zmm2,zmm2
       kortestd  k1,k1
       jne       short M01_L27
       vpackuswb zmm0,zmm0,zmm1
       vmovups   zmm1,[7FFF566AB640]
       vpermq    zmm0,zmm1,zmm0
       vmovups   [rsi+rdi],zmm0
       add       rdi,40
       cmp       rdi,rbp
       jbe       short M01_L25
M01_L26:
       mov       rbx,rdi
       jmp       short M01_L28
M01_L27:
       vptestmd  k1,zmm0,dword bcst [7FFF566AB600]
       kortestw  k1,k1
       jne       short M01_L26
       vpackuswb zmm0,zmm0,zmm0
       vmovups   zmm1,[7FFF566AB640]
       vpermq    zmm0,zmm1,zmm0
       vmovups   [rsi+rdi],ymm0
       add       rdi,20
       jmp       short M01_L26
M01_L28:
       jmp       near ptr M01_L00
M01_L29:
       cmp       rax,40
       jb        near ptr M01_L36
       mov       rbx,rcx
       vmovups   ymm0,[rbx]
       vptest    ymm0,ymmword ptr [7FFF566AB680]
       je        short M01_L30
       xor       ebx,ebx
       jmp       near ptr M01_L35
M01_L30:
       mov       rsi,r8
       vpackuswb ymm0,ymm0,ymm0
       vpermq    ymm0,ymm0,0D8
       vmovups   [rsi],xmm0
       mov       edi,10
       test      r8b,10
       jne       short M01_L31
       vmovups   ymm0,[rbx+20]
       vptest    ymm0,ymmword ptr [7FFF566AB680]
       jne       short M01_L33
       vpackuswb ymm0,ymm0,ymm0
       vpermq    ymm0,ymm0,0D8
       vmovups   [rsi+10],xmm0
M01_L31:
       mov       rdi,r8
       and       rdi,1F
       neg       rdi
       add       rdi,20
       lea       rbp,[rax-20]
M01_L32:
       vmovups   ymm0,[rbx+rdi*2]
       vmovups   ymm1,[rbx+rdi*2+20]
       vmovaps   ymm2,ymm0
       vpternlogd ymm2,ymm1,dword bcst [7FFF566AB600],0A8
       vptest    ymm2,ymm2
       jne       short M01_L34
       vpackuswb ymm0,ymm0,ymm1
       vpermq    ymm0,ymm0,0D8
       vmovups   [rsi+rdi],ymm0
       add       rdi,20
       cmp       rdi,rbp
       jbe       short M01_L32
M01_L33:
       mov       rbx,rdi
       jmp       short M01_L35
M01_L34:
       vptest    ymm0,ymmword ptr [7FFF566AB680]
       jne       short M01_L33
       vpackuswb ymm0,ymm0,ymm0
       vpermq    ymm0,ymm0,0D8
       vmovups   [rsi+rdi],xmm0
       add       rdi,10
       jmp       short M01_L33
M01_L35:
       jmp       near ptr M01_L00
M01_L36:
       mov       rbx,rcx
       vmovups   xmm0,[rbx]
       vptest    xmm0,xmmword ptr [7FFF566AB680]
       je        short M01_L37
       xor       ebx,ebx
       jmp       near ptr M01_L42
M01_L37:
       mov       rsi,r8
       vpackuswb xmm0,xmm0,xmm0
       vmovsd    qword ptr [rsi],xmm0
       mov       edi,8
       test      r8b,8
       jne       short M01_L38
       vmovups   xmm0,[rbx+10]
       vptest    xmm0,xmmword ptr [7FFF566AB680]
       jne       short M01_L40
       vpackuswb xmm0,xmm0,xmm0
       vmovsd    qword ptr [rsi+8],xmm0
M01_L38:
       mov       rdi,r8
       and       rdi,0F
       neg       rdi
       add       rdi,10
       lea       rbp,[rax-10]
M01_L39:
       vmovups   xmm0,[rbx+rdi*2]
       vmovups   xmm1,[rbx+rdi*2+10]
       vmovaps   xmm2,xmm0
       vpternlogd xmm2,xmm1,dword bcst [7FFF566AB600],0A8
       vptest    xmm2,xmm2
       jne       short M01_L41
       vpackuswb xmm0,xmm0,xmm1
       vmovups   [rsi+rdi],xmm0
       add       rdi,10
       cmp       rdi,rbp
       jbe       short M01_L39
M01_L40:
       mov       rbx,rdi
       jmp       short M01_L42
M01_L41:
       vptest    xmm0,xmmword ptr [7FFF566AB680]
       jne       short M01_L40
       vpackuswb xmm0,xmm0,xmm0
       vmovsd    qword ptr [rsi+rdi],xmm0
       add       rdi,8
       jmp       short M01_L40
M01_L42:
       jmp       near ptr M01_L00
M01_L43:
       vmovq     xmm0,rdi
       vpackuswb xmm0,xmm0,xmm0
       vmovd     dword ptr [r8+rbx],xmm0
       add       rbx,4
       cmp       rbx,rsi
       jbe       near ptr M01_L01
M01_L44:
       test      al,2
       je        short M01_L45
       mov       esi,[rcx+rbx*2]
       test      esi,0FF80FF80
       jne       short M01_L46
       mov       rbp,rax
       mov       eax,esi
       mov       rsi,rbp
       lea       rdi,[r8+rbx]
       mov       [rdi],al
       shr       eax,10
       mov       [rdi+1],al
       add       rbx,2
       mov       rax,rsi
M01_L45:
       test      al,1
       je        near ptr M01_L04
       movzx     eax,word ptr [rcx+rbx*2]
       cmp       eax,7F
       ja        near ptr M01_L04
       jmp       short M01_L48
M01_L46:
       mov       eax,esi
       jmp       near ptr M01_L03
M01_L47:
       lea       rsi,[r8+rbx]
       mov       [rsi],al
       shr       eax,10
       mov       [rsi+1],al
       shr       rdi,20
       mov       eax,edi
       add       rbx,2
       jmp       near ptr M01_L03
M01_L48:
       mov       [r8+rbx],al
       inc       rbx
       jmp       near ptr M01_L04
M01_L49:
       mov       [r10],rcx
       mov       [r11],r8
       xor       eax,eax
       vzeroupper
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M01_L50:
       cmp       r9d,2
       jl        near ptr M01_L66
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
       jle       short M01_L51
       jmp       short M01_L52
M01_L51:
       mov       rsi,rbx
M01_L52:
       mov       ebx,esi
       shr       ebx,3
       xor       edi,edi
       jmp       short M01_L54
M01_L53:
       vmovups   xmm0,[rcx]
       vptest    xmm0,xmmword ptr [7FFF566AB680]
       jne       short M01_L55
       vpackuswb xmm0,xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       add       rcx,10
       add       r8,8
       inc       edi
M01_L54:
       cmp       edi,ebx
       jb        short M01_L53
       lea       ebx,[rdi*8]
       sub       r9d,ebx
       test      sil,4
       je        near ptr M01_L17
       mov       rbx,[rcx]
       mov       rsi,0FF80FF80FF80FF80
       test      rsi,rbx
       jne       short M01_L56
       jmp       near ptr M01_L61
M01_L55:
       shl       edi,3
       sub       r9d,edi
       vmovq     rbx,xmm0
       mov       rsi,0FF80FF80FF80FF80
       test      rsi,rbx
       jne       short M01_L56
       vpackuswb xmm1,xmm0,xmm0
       vmovd     dword ptr [r8],xmm1
       add       rcx,8
       add       r8,4
       add       r9d,0FFFFFFFC
       vpextrq   rbx,xmm0,1
M01_L56:
       mov       esi,ebx
       test      esi,0FF80FF80
       jne       short M01_L58
       mov       edi,esi
       shr       edi,8
       or        edi,esi
       mov       [r8],di
       add       rcx,4
       add       r8,2
       add       r9d,0FFFFFFFE
       shr       rbx,20
       mov       esi,ebx
       mov       ebx,esi
       jmp       near ptr M01_L07
M01_L57:
       mov       ebx,[rcx]
       lea       esi,[rbx-80]
       movzx     esi,si
       cmp       esi,780
       jge       near ptr M01_L06
       lea       esi,[rbx-800000]
       cmp       esi,77FFFFF
       jbe       near ptr M01_L09
       jmp       near ptr M01_L16
M01_L58:
       mov       ebx,esi
       jmp       near ptr M01_L07
M01_L59:
       add       rcx,2
       add       r8,2
       add       r9d,0FFFFFFFE
       cmp       rcx,rax
       ja        near ptr M01_L10
       mov       ebx,[rcx]
       jmp       near ptr M01_L19
M01_L60:
       cmp       rcx,rax
       ja        near ptr M01_L10
       mov       ebx,[rcx]
       jmp       near ptr M01_L07
M01_L61:
       vmovq     xmm0,rbx
       vpackuswb xmm0,xmm0,xmm0
       vmovd     dword ptr [r8],xmm0
       add       rcx,8
       jmp       short M01_L63
M01_L62:
       lea       esi,[rbx+23FF2800]
       test      esi,0FC00FC00
       jne       short M01_L65
       cmp       r9d,4
       jl        near ptr M01_L21
       add       ebx,40
       mov       esi,ebx
       and       esi,3
       shl       esi,14
       or        esi,808080F0
       mov       edi,ebx
       and       edi,3F0700
       bswap     edi
       rol       edi,10
       or        esi,edi
       mov       edi,ebx
       shr       edi,6
       and       edi,0F0000
       or        esi,edi
       and       ebx,0FC
       shl       ebx,6
       or        ebx,esi
       mov       [r8],ebx
       add       rcx,4
M01_L63:
       add       r8,4
       add       r9d,0FFFFFFFC
       jmp       near ptr M01_L17
M01_L64:
       add       rcx,2
       add       r8,2
       jmp       near ptr M01_L21
M01_L65:
       mov       eax,3
       jmp       near ptr M01_L15
M01_L66:
       movzx     eax,bx
       jmp       near ptr M01_L12
M01_L67:
       cmp       eax,800
       jae       short M01_L68
       cmp       r9d,2
       jl        near ptr M01_L21
       mov       r9d,eax
       and       r9d,3F
       or        r9d,0FFFFFF80
       mov       [r8+1],r9b
       shr       eax,6
       or        eax,0FFFFFFC0
       mov       [r8],al
       add       rcx,2
       add       r8,2
       jmp       near ptr M01_L13
M01_L68:
       lea       ebx,[rax-0D800]
       cmp       ebx,7FF
       jbe       short M01_L69
       cmp       r9d,3
       jl        near ptr M01_L21
       mov       r9d,eax
       and       r9d,3F
       or        r9d,0FFFFFF80
       mov       [r8+2],r9b
       mov       r9d,eax
       shr       r9d,6
       and       r9d,3F
       or        r9d,0FFFFFF80
       mov       [r8+1],r9b
       shr       eax,0C
       or        eax,0FFFFFFE0
       mov       [r8],al
       add       rcx,2
       add       r8,3
       jmp       near ptr M01_L13
M01_L69:
       cmp       eax,0DBFF
       ja        near ptr M01_L65
       mov       eax,2
       jmp       near ptr M01_L15
; Total bytes of code 2279
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.ScopedCStringBenchmarks.Baseline_Marshal_Utf16()
;         IntPtr ptr = Marshal.StringToHGlobalUni(_str);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             return (int)ptr;
;             ^^^^^^^^^^^^^^^^
;     }
;     ^
;             Marshal.FreeHGlobal(ptr);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^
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
       lea       rcx,[rbp-70]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rsi,rax
       mov       rdx,rsp
       mov       [rbp-58],rdx
       mov       rdx,rbp
       mov       [rbp-48],rdx
       mov       rbx,[rbx+8]
       mov       [rbp-78],rbx
       test      rbx,rbx
       je        near ptr M00_L04
       mov       edi,[rbx+8]
       lea       edx,[rdi*2+2]
       cmp       edi,edx
       jg        near ptr M00_L05
       movsxd    rdx,edx
       xor       ecx,ecx
       mov       rax,7FFF567AD9F8
       mov       [rbp-60],rax
       lea       rax,[M00_L00]
       mov       [rbp-50],rax
       lea       rax,[rbp-70]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FF892AC7C40
       call      rax
M00_L00:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFFB65A3A90],0
       je        short M00_L01
       call      qword ptr [7FFFB6592648]; CORINFO_HELP_STOP_FOR_GC
M00_L01:
       mov       r8,[rbp-68]
       mov       [rsi+8],r8
       mov       rbx,rax
       test      rbx,rbx
       je        short M00_L06
       mov       rcx,rbx
       mov       r8d,edi
       add       r8,r8
       mov       rdx,[rbp-78]
       add       rdx,0C
       call      qword ptr [7FFF56635818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,edi
       mov       word ptr [rbx+rcx*2],0
M00_L02:
       mov       esi,ebx
       test      rbx,0FFFFFFFFFFFF0000
       je        short M00_L03
       mov       rcx,rbx
       call      00007FFF566280A8
M00_L03:
       mov       eax,esi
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
M00_L04:
       xor       ebx,ebx
       jmp       short M00_L02
M00_L05:
       mov       ecx,11
       call      qword ptr [7FFF5663F348]
       int       3
M00_L06:
       mov       rcx,offset MT_System.OutOfMemoryException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rcx,rbx
       call      qword ptr [7FFF56A25F38]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 301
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
       jbe       short M01_L04
       cmp       r8,40
       ja        near ptr M01_L07
M01_L00:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       ja        short M01_L03
M01_L01:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
M01_L02:
       vzeroupper
       ret
M01_L03:
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       jbe       short M01_L01
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       short M01_L01
M01_L04:
       test      r8b,18
       je        short M01_L05
       mov       rdx,[rdx]
       mov       [rcx],rdx
       mov       rcx,[rax-8]
       mov       [r10-8],rcx
       jmp       short M01_L02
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
       jmp       qword ptr [7FFF566366E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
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
       call      qword ptr [7FFFB60B9030]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rcx,[rbp-0A8]
       mov       rdx,[rbp-0B0]
       mov       r8,[rbp-0B8]
       call      qword ptr [rax]
       lea       rcx,[rbp-0A0]
       call      qword ptr [7FFFB60B9038]; CORINFO_HELP_JIT_PINVOKE_END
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
       call      qword ptr [7FFFB60BEC68]
       mov       rsi,rax
       mov       rcx,rax
       call      qword ptr [7FFFB60B9058]; Precode of System.RuntimeTypeHandle.GetRuntimeTypeFromHandle(IntPtr)
       mov       rdx,rax
       mov       rcx,rbx
       mov       r8d,1
       call      qword ptr [7FFFB60CA5E8]
       mov       r8,rax
       test      r8,r8
       je        short M03_L00
       mov       rcx,rsi
       cmp       [r8],rcx
       je        short M03_L00
       mov       rdx,rax
       call      qword ptr [7FFFB60B9090]; Precode of System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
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
; SharpFFI.Benchmarks.ScopedCStringBenchmarks.Baseline_Marshal_Utf8()
;         IntPtr ptr = Marshal.StringToCoTaskMemUTF8(_str);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             return (int)ptr;
;             ^^^^^^^^^^^^^^^^
;     }
;     ^
;             Marshal.FreeCoTaskMem(ptr);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^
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
       vzeroupper
       lea       rbp,[rsp+0E0]
       xor       eax,eax
       mov       [rbp-58],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-50],xmm4
       mov       [rbp-40],rax
       mov       rbx,rcx
       lea       rcx,[rbp-90]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rsi,rax
       mov       rcx,rsp
       mov       [rbp-78],rcx
       mov       rcx,rbp
       mov       [rbp-68],rcx
       mov       rbx,[rbx+8]
       mov       [rbp-98],rbx
       test      rbx,rbx
       je        near ptr M00_L05
       mov       rcx,28A3C000108
       mov       rdi,[rcx]
       mov       [rbp-0A0],rdi
       mov       ecx,[rbx+8]
       cmp       ecx,2AAAAAA9
       ja        near ptr M00_L06
       lea       r14d,[rcx+rcx*2]
       add       r14d,3
       mov       ecx,r14d
       add       ecx,1
       jo        near ptr M00_L10
       mov       rax,7FFF56933E58
       mov       [rbp-80],rax
       lea       rax,[M00_L00]
       mov       [rbp-70],rax
       lea       rax,[rbp-90]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FF892C43780
       call      rax
M00_L00:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFFB65A3A90],0
       je        short M00_L01
       call      qword ptr [7FFFB6592648]; CORINFO_HELP_STOP_FOR_GC
M00_L01:
       mov       rcx,[rbp-88]
       mov       [rsi+8],rcx
       mov       rbx,rax
       test      rbx,rbx
       je        near ptr M00_L07
       mov       rdi,[rbp-0A0]
       mov       rsi,[rbp-98]
       lea       r15,[rsi+0C]
       mov       esi,[rsi+8]
       test      r14d,r14d
       jl        near ptr M00_L08
       mov       r13,rbx
       mov       [rbp-40],r15
       mov       [rbp-48],r13
       lea       rcx,[rbp-50]
       mov       [rsp+20],rcx
       lea       rcx,[rbp-58]
       mov       [rsp+28],rcx
       mov       rcx,r15
       mov       edx,esi
       mov       r8,r13
       mov       r9d,r14d
       call      qword ptr [7FFF56637C00]; System.Text.Unicode.Utf8Utility.TranscodeToUtf8(Char*, Int32, Byte*, Int32, Char* ByRef, Byte* ByRef)
       mov       rcx,[rbp-50]
       sub       rcx,r15
       mov       rdx,rcx
       shr       rdx,3F
       add       rcx,rdx
       sar       rcx,1
       mov       eax,[rbp-58]
       sub       eax,r13d
       cmp       ecx,esi
       jne       short M00_L09
M00_L02:
       xor       ecx,ecx
       mov       [rbp-40],rcx
       mov       [rbp-48],rcx
       cdqe
       mov       byte ptr [rbx+rax],0
M00_L03:
       mov       esi,ebx
       test      rbx,0FFFFFFFFFFFF0000
       je        short M00_L04
       mov       rcx,rbx
       call      00007FFF56623690
M00_L04:
       mov       eax,esi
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
M00_L05:
       xor       ebx,ebx
       jmp       short M00_L03
M00_L06:
       call      qword ptr [7FFF56A26328]
       int       3
M00_L07:
       mov       rcx,offset MT_System.OutOfMemoryException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rcx,rbx
       call      qword ptr [7FFF56A26340]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M00_L08:
       call      qword ptr [7FFF56807D50]
       int       3
M00_L09:
       mov       [rsp+20],r14d
       mov       [rsp+28],ecx
       mov       [rsp+30],eax
       mov       dword ptr [rsp+38],1
       mov       rcx,rdi
       mov       rdx,r15
       mov       r8d,esi
       mov       r9,r13
       call      qword ptr [7FFF56A263B8]
       jmp       near ptr M00_L02
M00_L10:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 517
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
       jb        near ptr M01_L03
       mov       r11,[rcx]
       mov       rbx,0FF80FF80FF80FF80
       test      rbx,r11
       mov       rbx,r11
       jne       near ptr M01_L26
       cmp       rax,80
       jae       near ptr M01_L08
       cmp       rax,40
       jb        near ptr M01_L17
       mov       r10,rcx
       vmovups   ymm0,[r10]
       vbroadcastss ymm1,dword ptr [7FFF566AB5C0]
       vptest    ymm1,ymm0
       jne       near ptr M01_L15
       mov       r11,r8
       vpackuswb ymm0,ymm0,ymm0
       vpermq    ymm0,ymm0,0D8
       vmovups   [r11],xmm0
       mov       ebx,10
       test      r8b,10
       jne       short M01_L00
       vmovups   ymm0,[r10+20]
       vptest    ymm1,ymm0
       jne       near ptr M01_L02
       vpackuswb ymm0,ymm0,ymm0
       vpermq    ymm0,ymm0,0D8
       vmovups   [r11+10],xmm0
M01_L00:
       mov       rbx,r8
       and       rbx,1F
       neg       rbx
       add       rbx,20
       lea       rsi,[rax-20]
       vmovups   ymm0,[r10+rbx*2]
       vmovups   ymm2,[r10+rbx*2+20]
       vmovaps   ymm3,ymm0
       vpternlogd ymm3,ymm1,ymm2,0C8
       vptest    ymm3,ymm3
       jne       near ptr M01_L16
M01_L01:
       vpackuswb ymm0,ymm0,ymm2
       vpermq    ymm2,ymm0,0D8
       vmovups   [r11+rbx],ymm2
       add       rbx,20
       cmp       rbx,rsi
       ja        short M01_L02
       vmovups   ymm0,[r10+rbx*2]
       vmovups   ymm2,[r10+rbx*2+20]
       vmovaps   ymm3,ymm0
       vpternlogd ymm3,ymm1,ymm2,0C8
       vptest    ymm3,ymm3
       jne       near ptr M01_L16
       jmp       short M01_L01
M01_L02:
       mov       r10,rbx
M01_L03:
       sub       rax,r10
       cmp       rax,4
       jb        short M01_L05
       lea       r11,[r10+rax-4]
       mov       rbx,[rcx+r10*2]
       mov       rsi,0FF80FF80FF80FF80
       test      rsi,rbx
       jne       near ptr M01_L26
       nop       dword ptr [rax]
M01_L04:
       vmovq     xmm0,rbx
       vpackuswb xmm0,xmm0,xmm0
       vmovd     dword ptr [r8+r10],xmm0
       add       r10,4
       cmp       r10,r11
       ja        short M01_L05
       mov       rbx,[rcx+r10*2]
       mov       rsi,0FF80FF80FF80FF80
       test      rsi,rbx
       jne       near ptr M01_L26
       jmp       short M01_L04
M01_L05:
       test      al,2
       jne       near ptr M01_L24
M01_L06:
       test      al,1
       jne       near ptr M01_L25
M01_L07:
       lea       rcx,[rcx+r10*2]
       add       r8,r10
       cmp       r10d,edx
       jne       near ptr M01_L30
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
M01_L08:
       mov       r10,rcx
       vmovups   zmm0,[r10]
       vptestmd  k1,zmm0,dword bcst [7FFF566AB5C0]
       kortestw  k1,k1
       je        short M01_L09
       xor       r10d,r10d
       jmp       near ptr M01_L14
M01_L09:
       mov       r11,r8
       vpackuswb zmm0,zmm0,zmm0
       vmovups   zmm1,[7FFF566AB600]
       vpermq    zmm0,zmm1,zmm0
       vmovups   [r11],ymm0
       mov       ebx,20
       test      r8b,20
       jne       short M01_L10
       vmovups   zmm0,[r10+40]
       vptestmd  k1,zmm0,dword bcst [7FFF566AB5C0]
       kortestw  k1,k1
       jne       near ptr M01_L12
       vpackuswb zmm0,zmm0,zmm0
       vmovups   zmm1,[7FFF566AB600]
       vpermq    zmm0,zmm1,zmm0
       vmovups   [r11+20],ymm0
M01_L10:
       mov       rbx,r8
       and       rbx,3F
       neg       rbx
       add       rbx,40
       lea       rsi,[rax-40]
M01_L11:
       vmovups   zmm0,[r10+rbx*2]
       vmovups   zmm1,[r10+rbx*2+40]
       vmovaps   zmm2,zmm0
       vpternlogd zmm2,zmm1,dword bcst [7FFF566AB5C0],0A8
       vptestmw  k1,zmm2,zmm2
       kortestd  k1,k1
       jne       short M01_L13
       vpackuswb zmm0,zmm0,zmm1
       vmovups   zmm1,[7FFF566AB600]
       vpermq    zmm0,zmm1,zmm0
       vmovups   [r11+rbx],zmm0
       add       rbx,40
       cmp       rbx,rsi
       jbe       short M01_L11
M01_L12:
       mov       r10,rbx
       jmp       short M01_L14
M01_L13:
       vptestmd  k1,zmm0,dword bcst [7FFF566AB5C0]
       kortestw  k1,k1
       jne       short M01_L12
       vpackuswb zmm0,zmm0,zmm0
       vmovups   zmm1,[7FFF566AB600]
       vpermq    zmm0,zmm1,zmm0
       vmovups   [r11+rbx],ymm0
       add       rbx,20
       jmp       short M01_L12
M01_L14:
       jmp       near ptr M01_L03
M01_L15:
       xor       r10d,r10d
       jmp       near ptr M01_L03
M01_L16:
       vptest    ymm1,ymm0
       jne       near ptr M01_L02
       vpackuswb ymm0,ymm0,ymm0
       vpermq    ymm0,ymm0,0D8
       vmovups   [r11+rbx],xmm0
       add       rbx,10
       jmp       near ptr M01_L02
M01_L17:
       mov       r10,rcx
       vmovups   xmm0,[r10]
       vptest    xmm0,xmmword ptr [7FFF566AB640]
       je        short M01_L18
       xor       r10d,r10d
       jmp       near ptr M01_L23
M01_L18:
       mov       r11,r8
       vpackuswb xmm0,xmm0,xmm0
       vmovsd    qword ptr [r11],xmm0
       mov       ebx,8
       test      r8b,8
       jne       short M01_L19
       vmovups   xmm0,[r10+10]
       vptest    xmm0,xmmword ptr [7FFF566AB640]
       jne       short M01_L21
       vpackuswb xmm0,xmm0,xmm0
       vmovsd    qword ptr [r11+8],xmm0
M01_L19:
       mov       rbx,r8
       and       rbx,0F
       neg       rbx
       add       rbx,10
       lea       rsi,[rax-10]
M01_L20:
       vmovups   xmm0,[r10+rbx*2]
       vmovups   xmm1,[r10+rbx*2+10]
       vmovaps   xmm2,xmm0
       vpternlogd xmm2,xmm1,dword bcst [7FFF566AB5C0],0A8
       vptest    xmm2,xmm2
       jne       short M01_L22
       vpackuswb xmm0,xmm0,xmm1
       vmovups   [r11+rbx],xmm0
       add       rbx,10
       cmp       rbx,rsi
       jbe       short M01_L20
M01_L21:
       mov       r10,rbx
       jmp       short M01_L23
M01_L22:
       vptest    xmm0,xmmword ptr [7FFF566AB640]
       jne       short M01_L21
       vpackuswb xmm0,xmm0,xmm0
       vmovsd    qword ptr [r11+rbx],xmm0
       add       rbx,8
       jmp       short M01_L21
M01_L23:
       jmp       near ptr M01_L03
M01_L24:
       mov       r11d,[rcx+r10*2]
       test      r11d,0FF80FF80
       jne       short M01_L27
       lea       rbx,[r8+r10]
       mov       [rbx],r11b
       shr       r11d,10
       mov       [rbx+1],r11b
       add       r10,2
       jmp       near ptr M01_L06
M01_L25:
       movzx     r11d,word ptr [rcx+r10*2]
       cmp       r11d,7F
       ja        near ptr M01_L07
       jmp       short M01_L28
M01_L26:
       mov       eax,ebx
       test      eax,0FF80FF80
       jne       short M01_L29
       lea       r11,[r8+r10]
       mov       [r11],al
       shr       eax,10
       mov       [r11+1],al
       shr       rbx,20
       mov       eax,ebx
       add       r10,2
       mov       r11d,eax
M01_L27:
       test      r11d,0FF80
       jne       near ptr M01_L07
M01_L28:
       mov       [r8+r10],r11b
       inc       r10
       jmp       near ptr M01_L07
M01_L29:
       mov       r11d,eax
       jmp       short M01_L27
M01_L30:
       sub       edx,r10d
       sub       r9d,r10d
       cmp       edx,2
       jl        near ptr M01_L67
       mov       eax,edx
       lea       rax,[rcx+rax*2-4]
M01_L31:
       mov       r10d,[rcx]
       jmp       near ptr M01_L56
M01_L32:
       cmp       r9d,2
       jl        near ptr M01_L68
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
       jle       short M01_L33
       jmp       short M01_L34
M01_L33:
       mov       rbx,r10
M01_L34:
       mov       r10d,ebx
       shr       r10d,3
       xor       esi,esi
       jmp       short M01_L36
M01_L35:
       vmovups   xmm0,[rcx]
       vptest    xmm0,xmmword ptr [7FFF566AB640]
       jne       short M01_L37
       vpackuswb xmm0,xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       add       rcx,10
       add       r8,8
       inc       esi
M01_L36:
       cmp       esi,r10d
       jb        short M01_L35
       lea       r10d,[rsi*8]
       sub       r9d,r10d
       test      bl,4
       je        near ptr M01_L64
       mov       r10,[rcx]
       mov       rbx,0FF80FF80FF80FF80
       test      rbx,r10
       jne       short M01_L38
       jmp       near ptr M01_L59
M01_L37:
       lea       r10d,[rsi*8]
       sub       r9d,r10d
       vmovq     r10,xmm0
       mov       rsi,0FF80FF80FF80FF80
       test      rsi,r10
       jne       short M01_L38
       vpackuswb xmm1,xmm0,xmm0
       vmovd     dword ptr [r8],xmm1
       add       rcx,8
       add       r8,4
       add       r9d,0FFFFFFFC
       vpextrq   r10,xmm0,1
M01_L38:
       mov       ebx,r10d
       test      ebx,0FF80FF80
       jne       short M01_L39
       mov       esi,ebx
       shr       esi,8
       or        esi,ebx
       mov       [r8],si
       add       rcx,4
       add       r8,2
       add       r9d,0FFFFFFFE
       shr       r10,20
       mov       ebx,r10d
M01_L39:
       test      ebx,0FF80
       jne       short M01_L40
       test      r9d,r9d
       je        near ptr M01_L75
       jmp       short M01_L41
M01_L40:
       test      ebx,0F800
       jne       near ptr M01_L57
       jmp       near ptr M01_L45
M01_L41:
       mov       [r8],bl
       add       rcx,2
       inc       r8
       dec       r9d
       cmp       rcx,rax
       ja        near ptr M01_L66
       mov       ebx,[rcx]
       jmp       short M01_L40
M01_L42:
       cmp       r9d,2
       jl        near ptr M01_L75
       jmp       short M01_L46
M01_L43:
       cmp       r9d,4
       jl        short M01_L44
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
       ja        near ptr M01_L66
       mov       ebx,[rcx]
       lea       r10d,[rbx-80]
       movzx     r10d,r10w
       cmp       r10d,780
       jl        short M01_L45
       mov       r10d,ebx
       jmp       near ptr M01_L56
M01_L44:
       mov       r10d,ebx
       jmp       near ptr M01_L68
M01_L45:
       lea       r10d,[rbx-800000]
       cmp       r10d,77FFFFF
       jbe       short M01_L43
       jmp       short M01_L42
M01_L46:
       lea       r10d,[rbx*4]
       and       r10d,1F00
       mov       esi,ebx
       and       esi,3F
       lea       r10d,[r10+rsi+0C080]
       movbe     [r8],r10w
       cmp       ebx,800000
       jb        short M01_L47
       add       rcx,2
       add       r8,2
       add       r9d,0FFFFFFFE
       cmp       rcx,rax
       ja        near ptr M01_L66
       jmp       short M01_L48
M01_L47:
       cmp       r9d,3
       jl        near ptr M01_L65
       jmp       near ptr M01_L60
M01_L48:
       mov       ebx,[rcx]
       jmp       near ptr M01_L57
M01_L49:
       test      ebx,0F8000000
       jne       short M01_L51
       jmp       short M01_L52
M01_L50:
       lea       r10d,[rbx+23FF2800]
       test      r10d,0FC00FC00
       je        near ptr M01_L62
       jmp       near ptr M01_L61
M01_L51:
       lea       r10d,[rbx+28000000]
       cmp       r10d,8000000
       jb        short M01_L52
       cmp       r9d,6
       jge       short M01_L53
M01_L52:
       cmp       r9d,3
       jl        near ptr M01_L75
       jmp       near ptr M01_L54
M01_L53:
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
       ja        near ptr M01_L66
       mov       ebx,[rcx]
       test      ebx,0F800
       jne       near ptr M01_L57
       mov       r10d,ebx
       jmp       near ptr M01_L56
M01_L54:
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
       jb        short M01_L55
       cmp       rcx,rax
       ja        near ptr M01_L66
       jmp       short M01_L58
M01_L55:
       test      r9d,r9d
       je        near ptr M01_L75
       mov       r10d,ebx
       shr       r10d,10
       mov       [r8],r10b
       add       rcx,2
       inc       r8
       dec       r9d
       cmp       rcx,rax
       ja        near ptr M01_L66
       mov       ebx,[rcx]
       test      ebx,0F800
       jne       short M01_L57
       mov       r10d,ebx
M01_L56:
       test      r10d,0FF80FF80
       je        near ptr M01_L32
       mov       ebx,r10d
       jmp       near ptr M01_L39
M01_L57:
       lea       r10d,[rbx-0D800]
       test      r10d,0F800
       je        near ptr M01_L50
       jmp       near ptr M01_L49
M01_L58:
       mov       ebx,[rcx]
       jmp       near ptr M01_L39
M01_L59:
       vmovq     xmm0,r10
       vpackuswb xmm0,xmm0,xmm0
       vmovd     dword ptr [r8],xmm0
       add       rcx,8
       jmp       short M01_L63
M01_L60:
       mov       r10d,ebx
       shr       r10d,10
       mov       [r8+2],r10b
       add       rcx,4
       add       r8,3
       add       r9d,0FFFFFFFD
       jmp       short M01_L64
M01_L61:
       mov       eax,3
       jmp       near ptr M01_L76
M01_L62:
       cmp       r9d,4
       jl        near ptr M01_L75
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
M01_L63:
       add       r8,4
       add       r9d,0FFFFFFFC
M01_L64:
       cmp       rcx,rax
       jbe       near ptr M01_L31
       jmp       short M01_L66
M01_L65:
       add       rcx,2
       add       r8,2
       jmp       near ptr M01_L75
M01_L66:
       sub       rax,rcx
       mov       rdx,rax
       shr       rdx,3F
       add       rdx,rax
       sar       rdx,1
       add       edx,2
M01_L67:
       test      edx,edx
       je        near ptr M01_L74
       movzx     r10d,word ptr [rcx]
       jmp       short M01_L69
M01_L68:
       movzx     r10d,r10w
M01_L69:
       cmp       r10d,7F
       ja        short M01_L70
       test      r9d,r9d
       je        near ptr M01_L75
       mov       [r8],r10b
       add       rcx,2
       inc       r8
       jmp       near ptr M01_L73
M01_L70:
       cmp       r10d,800
       jae       short M01_L71
       cmp       r9d,2
       jl        near ptr M01_L75
       mov       r9d,r10d
       and       r9d,3F
       or        r9d,0FFFFFF80
       mov       [r8+1],r9b
       shr       r10d,6
       or        r10d,0FFFFFFC0
       mov       [r8],r10b
       add       rcx,2
       add       r8,2
       jmp       short M01_L73
M01_L71:
       lea       eax,[r10-0D800]
       cmp       eax,7FF
       jbe       short M01_L72
       cmp       r9d,3
       jl        short M01_L75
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
       jmp       short M01_L73
M01_L72:
       cmp       r10d,0DBFF
       ja        near ptr M01_L61
       mov       eax,2
       jmp       short M01_L76
M01_L73:
       cmp       edx,1
       jg        short M01_L75
M01_L74:
       xor       eax,eax
       jmp       short M01_L76
M01_L75:
       mov       eax,1
M01_L76:
       mov       r11,[rsp+40]
       mov       [r11],rcx
       mov       rcx,[rsp+48]
       mov       [rcx],r8
       vzeroupper
       pop       rbx
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 2447
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.ScopedCStringBenchmarks.Baseline_Marshal_Utf16()
;         IntPtr ptr = Marshal.StringToHGlobalUni(_str);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             return (int)ptr;
;             ^^^^^^^^^^^^^^^^
;     }
;     ^
;             Marshal.FreeHGlobal(ptr);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^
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
       lea       rcx,[rbp-70]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rsi,rax
       mov       rdx,rsp
       mov       [rbp-58],rdx
       mov       rdx,rbp
       mov       [rbp-48],rdx
       mov       rbx,[rbx+8]
       mov       [rbp-78],rbx
       test      rbx,rbx
       je        near ptr M00_L04
       mov       edi,[rbx+8]
       lea       edx,[rdi*2+2]
       cmp       edi,edx
       jg        near ptr M00_L05
       movsxd    rdx,edx
       xor       ecx,ecx
       mov       rax,7FFF567CD9F8
       mov       [rbp-60],rax
       lea       rax,[M00_L00]
       mov       [rbp-50],rax
       lea       rax,[rbp-70]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FF892AC7C40
       call      rax
M00_L00:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFFB65A3A90],0
       je        short M00_L01
       call      qword ptr [7FFFB6592648]; CORINFO_HELP_STOP_FOR_GC
M00_L01:
       mov       r8,[rbp-68]
       mov       [rsi+8],r8
       mov       rbx,rax
       test      rbx,rbx
       je        short M00_L06
       mov       rcx,rbx
       mov       r8d,edi
       add       r8,r8
       mov       rdx,[rbp-78]
       add       rdx,0C
       call      qword ptr [7FFF56655818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,edi
       mov       word ptr [rbx+rcx*2],0
M00_L02:
       mov       esi,ebx
       test      rbx,0FFFFFFFFFFFF0000
       je        short M00_L03
       mov       rcx,rbx
       call      00007FFF566480A8
M00_L03:
       mov       eax,esi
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
M00_L04:
       xor       ebx,ebx
       jmp       short M00_L02
M00_L05:
       mov       ecx,11
       call      qword ptr [7FFF5665F348]
       int       3
M00_L06:
       mov       rcx,offset MT_System.OutOfMemoryException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rcx,rbx
       call      qword ptr [7FFF56A45F08]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 301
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
       jmp       qword ptr [7FFF566566E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 322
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
       call      qword ptr [7FFFB60B9030]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rcx,[rbp-0A8]
       mov       rdx,[rbp-0B0]
       mov       r8,[rbp-0B8]
       call      qword ptr [rax]
       lea       rcx,[rbp-0A0]
       call      qword ptr [7FFFB60B9038]; CORINFO_HELP_JIT_PINVOKE_END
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
       call      qword ptr [7FFFB60BEC68]
       mov       rsi,rax
       mov       rcx,rax
       call      qword ptr [7FFFB60B9058]; Precode of System.RuntimeTypeHandle.GetRuntimeTypeFromHandle(IntPtr)
       mov       rdx,rax
       mov       rcx,rbx
       mov       r8d,1
       call      qword ptr [7FFFB60CA5E8]
       mov       r8,rax
       test      r8,r8
       je        short M03_L00
       mov       rcx,rsi
       cmp       [r8],rcx
       je        short M03_L00
       mov       rdx,rax
       call      qword ptr [7FFFB60B9090]; Precode of System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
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
; SharpFFI.Benchmarks.ScopedCStringBenchmarks.Baseline_Marshal_Utf8()
;         IntPtr ptr = Marshal.StringToCoTaskMemUTF8(_str);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             return (int)ptr;
;             ^^^^^^^^^^^^^^^^
;     }
;     ^
;             Marshal.FreeCoTaskMem(ptr);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^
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
       vzeroupper
       lea       rbp,[rsp+0E0]
       xor       eax,eax
       mov       [rbp-58],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-50],xmm4
       mov       [rbp-40],rax
       mov       rbx,rcx
       lea       rcx,[rbp-90]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rsi,rax
       mov       rcx,rsp
       mov       [rbp-78],rcx
       mov       rcx,rbp
       mov       [rbp-68],rcx
       mov       rbx,[rbx+8]
       mov       [rbp-98],rbx
       test      rbx,rbx
       je        near ptr M00_L05
       mov       rcx,2CF86C00108
       mov       rdi,[rcx]
       mov       [rbp-0A0],rdi
       mov       ecx,[rbx+8]
       cmp       ecx,2AAAAAA9
       ja        near ptr M00_L06
       lea       r14d,[rcx+rcx*2]
       add       r14d,3
       mov       ecx,r14d
       add       ecx,1
       jo        near ptr M00_L10
       mov       rax,7FFF56943E58
       mov       [rbp-80],rax
       lea       rax,[M00_L00]
       mov       [rbp-70],rax
       lea       rax,[rbp-90]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FF892C43780
       call      rax
M00_L00:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFFB65A3A90],0
       je        short M00_L01
       call      qword ptr [7FFFB6592648]; CORINFO_HELP_STOP_FOR_GC
M00_L01:
       mov       rcx,[rbp-88]
       mov       [rsi+8],rcx
       mov       rbx,rax
       test      rbx,rbx
       je        near ptr M00_L07
       mov       rdi,[rbp-0A0]
       mov       rsi,[rbp-98]
       lea       r15,[rsi+0C]
       mov       esi,[rsi+8]
       test      r14d,r14d
       jl        near ptr M00_L08
       mov       r13,rbx
       mov       [rbp-40],r15
       mov       [rbp-48],r13
       lea       rcx,[rbp-50]
       mov       [rsp+20],rcx
       lea       rcx,[rbp-58]
       mov       [rsp+28],rcx
       mov       rcx,r15
       mov       edx,esi
       mov       r8,r13
       mov       r9d,r14d
       call      qword ptr [7FFF56647C00]; System.Text.Unicode.Utf8Utility.TranscodeToUtf8(Char*, Int32, Byte*, Int32, Char* ByRef, Byte* ByRef)
       mov       rcx,[rbp-50]
       sub       rcx,r15
       mov       rdx,rcx
       shr       rdx,3F
       add       rcx,rdx
       sar       rcx,1
       mov       eax,[rbp-58]
       sub       eax,r13d
       cmp       ecx,esi
       jne       short M00_L09
M00_L02:
       xor       ecx,ecx
       mov       [rbp-40],rcx
       mov       [rbp-48],rcx
       cdqe
       mov       byte ptr [rbx+rax],0
M00_L03:
       mov       esi,ebx
       test      rbx,0FFFFFFFFFFFF0000
       je        short M00_L04
       mov       rcx,rbx
       call      00007FFF56633690
M00_L04:
       mov       eax,esi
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
M00_L05:
       xor       ebx,ebx
       jmp       short M00_L03
M00_L06:
       call      qword ptr [7FFF56A36340]
       int       3
M00_L07:
       mov       rcx,offset MT_System.OutOfMemoryException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rcx,rbx
       call      qword ptr [7FFF56A36358]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M00_L08:
       call      qword ptr [7FFF56817D50]
       int       3
M00_L09:
       mov       [rsp+20],r14d
       mov       [rsp+28],ecx
       mov       [rsp+30],eax
       mov       dword ptr [rsp+38],1
       mov       rcx,rdi
       mov       rdx,r15
       mov       r8d,esi
       mov       r9,r13
       call      qword ptr [7FFF56A363D0]
       jmp       near ptr M00_L02
M00_L10:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 517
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
       jb        near ptr M01_L40
       mov       rsi,[rcx]
       mov       rdi,0FF80FF80FF80FF80
       test      rdi,rsi
       je        near ptr M01_L20
M01_L00:
       mov       eax,esi
       test      eax,0FF80FF80
       je        near ptr M01_L46
M01_L01:
       test      eax,0FF80
       je        near ptr M01_L47
M01_L02:
       lea       rcx,[rcx+rbx*2]
       add       r8,rbx
       cmp       ebx,edx
       je        near ptr M01_L48
       sub       edx,ebx
       sub       r9d,ebx
       cmp       edx,2
       jl        near ptr M01_L09
       mov       eax,edx
       lea       rax,[rcx+rax*2-4]
M01_L03:
       mov       ebx,[rcx]
M01_L04:
       test      ebx,0FF80FF80
       je        near ptr M01_L49
M01_L05:
       test      ebx,0FF80
       jne       short M01_L06
       test      r9d,r9d
       je        near ptr M01_L19
       mov       [r8],bl
       add       rcx,2
       inc       r8
       dec       r9d
       cmp       rcx,rax
       ja        short M01_L08
       mov       ebx,[rcx]
M01_L06:
       test      ebx,0F800
       jne       near ptr M01_L17
       lea       esi,[rbx-800000]
       cmp       esi,77FFFFF
       ja        near ptr M01_L14
M01_L07:
       cmp       r9d,4
       jl        near ptr M01_L65
       mov       esi,ebx
       shr       esi,6
       and       esi,1F001F
       shl       ebx,8
       and       ebx,3F003F00
       add       ebx,esi
       add       ebx,80C080C0
       mov       [r8],ebx
       add       rcx,4
       add       r8,4
       add       r9d,0FFFFFFFC
       cmp       rcx,rax
       jbe       near ptr M01_L56
M01_L08:
       sub       rax,rcx
       mov       rdx,rax
       shr       rdx,3F
       add       rdx,rax
       sar       rdx,1
       add       edx,2
M01_L09:
       test      edx,edx
       je        short M01_L12
       movzx     eax,word ptr [rcx]
M01_L10:
       cmp       eax,7F
       ja        near ptr M01_L66
       test      r9d,r9d
       je        near ptr M01_L19
       mov       [r8],al
       add       rcx,2
       inc       r8
M01_L11:
       cmp       edx,1
       jg        near ptr M01_L19
M01_L12:
       xor       eax,eax
M01_L13:
       mov       [r10],rcx
       mov       [r11],r8
       vzeroupper
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M01_L14:
       cmp       r9d,2
       jl        near ptr M01_L19
       lea       esi,[rbx*4]
       and       esi,1F00
       mov       edi,ebx
       and       edi,3F
       lea       esi,[rsi+rdi+0C080]
       movbe     [r8],si
       cmp       ebx,800000
       jae       near ptr M01_L58
       cmp       r9d,3
       jl        near ptr M01_L63
       shr       ebx,10
       mov       [r8+2],bl
       add       rcx,4
       add       r8,3
       add       r9d,0FFFFFFFD
M01_L15:
       cmp       rcx,rax
       jbe       near ptr M01_L03
       jmp       near ptr M01_L08
M01_L16:
       lea       esi,[rbx*4]
       and       esi,3F00
       mov       edi,ebx
       and       edi,3F
       shl       edi,10
       or        esi,edi
       mov       edi,ebx
       shr       edi,4
       and       edi,0F000000
       mov       ebp,ebx
       shr       ebp,0C
       and       ebp,0F
       or        edi,ebp
       add       esi,edi
       add       esi,0E08080E0
       mov       [r8],esi
       mov       esi,ebx
       shr       esi,16
       and       esi,3F
       shr       ebx,8
       and       ebx,3F00
       add       ebx,esi
       add       ebx,8080
       mov       [r8+4],bx
       add       rcx,4
       add       r8,6
       add       r9d,0FFFFFFFA
       cmp       rcx,rax
       ja        near ptr M01_L08
       mov       ebx,[rcx]
       test      ebx,0F800
       je        near ptr M01_L04
M01_L17:
       lea       esi,[rbx-0D800]
       test      esi,0F800
       je        near ptr M01_L61
       test      ebx,0F8000000
       je        short M01_L18
       lea       esi,[rbx+28000000]
       cmp       esi,8000000
       jb        short M01_L18
       cmp       r9d,6
       jge       near ptr M01_L16
M01_L18:
       cmp       r9d,3
       jl        short M01_L19
       lea       esi,[rbx*4]
       and       esi,3F00
       movzx     edi,bx
       shr       edi,0C
       add       esi,edi
       add       esi,80E0
       mov       [r8],si
       mov       esi,ebx
       and       esi,3F
       or        esi,0FFFFFF80
       mov       [r8+2],sil
       add       rcx,2
       add       r8,3
       add       r9d,0FFFFFFFD
       cmp       ebx,800000
       jae       near ptr M01_L59
       test      r9d,r9d
       je        short M01_L19
       shr       ebx,10
       mov       [r8],bl
       add       rcx,2
       inc       r8
       dec       r9d
       cmp       rcx,rax
       ja        near ptr M01_L08
       mov       ebx,[rcx]
       test      ebx,0F800
       jne       near ptr M01_L17
       jmp       near ptr M01_L04
M01_L19:
       mov       eax,1
       jmp       near ptr M01_L13
M01_L20:
       cmp       rax,80
       jb        near ptr M01_L27
       mov       rbx,rcx
       vmovups   zmm0,[rbx]
       vptestmd  k1,zmm0,dword bcst [7FFF566BB600]
       kortestw  k1,k1
       je        short M01_L21
       xor       ebx,ebx
       jmp       near ptr M01_L26
M01_L21:
       mov       rsi,r8
       vpackuswb zmm0,zmm0,zmm0
       vmovups   zmm1,[7FFF566BB640]
       vpermq    zmm0,zmm1,zmm0
       vmovups   [rsi],ymm0
       mov       edi,20
       test      r8b,20
       jne       short M01_L22
       vmovups   zmm0,[rbx+40]
       vptestmd  k1,zmm0,dword bcst [7FFF566BB600]
       kortestw  k1,k1
       jne       near ptr M01_L24
       vpackuswb zmm0,zmm0,zmm0
       vmovups   zmm1,[7FFF566BB640]
       vpermq    zmm0,zmm1,zmm0
       vmovups   [rsi+20],ymm0
M01_L22:
       mov       rdi,r8
       and       rdi,3F
       neg       rdi
       add       rdi,40
       lea       rbp,[rax-40]
M01_L23:
       vmovups   zmm0,[rbx+rdi*2]
       vmovups   zmm1,[rbx+rdi*2+40]
       vmovaps   zmm2,zmm0
       vpternlogd zmm2,zmm1,dword bcst [7FFF566BB600],0A8
       vptestmw  k1,zmm2,zmm2
       kortestd  k1,k1
       jne       short M01_L25
       vpackuswb zmm0,zmm0,zmm1
       vmovups   zmm1,[7FFF566BB640]
       vpermq    zmm0,zmm1,zmm0
       vmovups   [rsi+rdi],zmm0
       add       rdi,40
       cmp       rdi,rbp
       jbe       short M01_L23
M01_L24:
       mov       rbx,rdi
       jmp       short M01_L26
M01_L25:
       vptestmd  k1,zmm0,dword bcst [7FFF566BB600]
       kortestw  k1,k1
       jne       short M01_L24
       vpackuswb zmm0,zmm0,zmm0
       vmovups   zmm1,[7FFF566BB640]
       vpermq    zmm0,zmm1,zmm0
       vmovups   [rsi+rdi],ymm0
       add       rdi,20
       jmp       short M01_L24
M01_L26:
       jmp       near ptr M01_L40
M01_L27:
       cmp       rax,40
       jb        near ptr M01_L34
       mov       rbx,rcx
       vmovups   ymm0,[rbx]
       vptest    ymm0,ymmword ptr [7FFF566BB680]
       je        short M01_L28
       xor       ebx,ebx
       jmp       near ptr M01_L33
M01_L28:
       mov       rsi,r8
       vpackuswb ymm0,ymm0,ymm0
       vpermq    ymm0,ymm0,0D8
       vmovups   [rsi],xmm0
       mov       edi,10
       test      r8b,10
       jne       short M01_L29
       vmovups   ymm0,[rbx+20]
       vptest    ymm0,ymmword ptr [7FFF566BB680]
       jne       short M01_L31
       vpackuswb ymm0,ymm0,ymm0
       vpermq    ymm0,ymm0,0D8
       vmovups   [rsi+10],xmm0
M01_L29:
       mov       rdi,r8
       and       rdi,1F
       neg       rdi
       add       rdi,20
       lea       rbp,[rax-20]
M01_L30:
       vmovups   ymm0,[rbx+rdi*2]
       vmovups   ymm1,[rbx+rdi*2+20]
       vmovaps   ymm2,ymm0
       vpternlogd ymm2,ymm1,dword bcst [7FFF566BB600],0A8
       vptest    ymm2,ymm2
       jne       short M01_L32
       vpackuswb ymm0,ymm0,ymm1
       vpermq    ymm0,ymm0,0D8
       vmovups   [rsi+rdi],ymm0
       add       rdi,20
       cmp       rdi,rbp
       jbe       short M01_L30
M01_L31:
       mov       rbx,rdi
       jmp       short M01_L33
M01_L32:
       vptest    ymm0,ymmword ptr [7FFF566BB680]
       jne       short M01_L31
       vpackuswb ymm0,ymm0,ymm0
       vpermq    ymm0,ymm0,0D8
       vmovups   [rsi+rdi],xmm0
       add       rdi,10
       jmp       short M01_L31
M01_L33:
       jmp       near ptr M01_L40
M01_L34:
       mov       rbx,rcx
       vmovups   xmm0,[rbx]
       vptest    xmm0,xmmword ptr [7FFF566BB680]
       je        short M01_L35
       xor       ebx,ebx
       jmp       near ptr M01_L40
M01_L35:
       mov       rsi,r8
       vpackuswb xmm0,xmm0,xmm0
       vmovsd    qword ptr [rsi],xmm0
       mov       edi,8
       test      r8b,8
       jne       short M01_L36
       vmovups   xmm0,[rbx+10]
       vptest    xmm0,xmmword ptr [7FFF566BB680]
       jne       short M01_L38
       vpackuswb xmm0,xmm0,xmm0
       vmovsd    qword ptr [rsi+8],xmm0
M01_L36:
       mov       rdi,r8
       and       rdi,0F
       neg       rdi
       add       rdi,10
       lea       rbp,[rax-10]
M01_L37:
       vmovups   xmm0,[rbx+rdi*2]
       vmovups   xmm1,[rbx+rdi*2+10]
       vmovaps   xmm2,xmm0
       vpternlogd xmm2,xmm1,dword bcst [7FFF566BB600],0A8
       vptest    xmm2,xmm2
       jne       short M01_L39
       vpackuswb xmm0,xmm0,xmm1
       vmovups   [rsi+rdi],xmm0
       add       rdi,10
       cmp       rdi,rbp
       jbe       short M01_L37
M01_L38:
       mov       rbx,rdi
       jmp       short M01_L40
M01_L39:
       vptest    xmm0,xmmword ptr [7FFF566BB680]
       jne       short M01_L38
       vpackuswb xmm0,xmm0,xmm0
       vmovsd    qword ptr [rsi+rdi],xmm0
       add       rdi,8
       jmp       short M01_L38
M01_L40:
       sub       rax,rbx
       cmp       rax,4
       jb        short M01_L42
       lea       rsi,[rbx+rax-4]
M01_L41:
       mov       rdi,[rcx+rbx*2]
       mov       rbp,0FF80FF80FF80FF80
       test      rbp,rdi
       jne       short M01_L45
       vmovq     xmm0,rdi
       vpackuswb xmm0,xmm0,xmm0
       vmovd     dword ptr [r8+rbx],xmm0
       add       rbx,4
       cmp       rbx,rsi
       jbe       short M01_L41
M01_L42:
       test      al,2
       je        short M01_L43
       mov       esi,[rcx+rbx*2]
       test      esi,0FF80FF80
       jne       short M01_L44
       lea       rdi,[r8+rbx]
       mov       [rdi],sil
       shr       esi,10
       mov       [rdi+1],sil
       add       rbx,2
M01_L43:
       test      al,1
       je        near ptr M01_L02
       movzx     eax,word ptr [rcx+rbx*2]
       cmp       eax,7F
       ja        near ptr M01_L02
       jmp       short M01_L47
M01_L44:
       mov       eax,esi
       jmp       near ptr M01_L01
M01_L45:
       mov       rsi,rdi
       jmp       near ptr M01_L00
M01_L46:
       lea       rdi,[r8+rbx]
       mov       [rdi],al
       shr       eax,10
       mov       [rdi+1],al
       shr       rsi,20
       mov       eax,esi
       add       rbx,2
       jmp       near ptr M01_L01
M01_L47:
       mov       [r8+rbx],al
       inc       rbx
       jmp       near ptr M01_L02
M01_L48:
       mov       [r10],rcx
       mov       [r11],r8
       xor       eax,eax
       vzeroupper
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M01_L49:
       cmp       r9d,2
       jl        near ptr M01_L65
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
       jle       short M01_L50
       jmp       short M01_L51
M01_L50:
       mov       rsi,rbx
M01_L51:
       mov       ebx,esi
       shr       ebx,3
       xor       edi,edi
       jmp       short M01_L53
M01_L52:
       vmovups   xmm0,[rcx]
       vptest    xmm0,xmmword ptr [7FFF566BB680]
       jne       short M01_L54
       vpackuswb xmm0,xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       add       rcx,10
       add       r8,8
       inc       edi
M01_L53:
       cmp       edi,ebx
       jb        short M01_L52
       lea       ebx,[rdi*8]
       sub       r9d,ebx
       test      sil,4
       je        near ptr M01_L15
       mov       rbx,[rcx]
       mov       rsi,0FF80FF80FF80FF80
       test      rsi,rbx
       jne       short M01_L55
       jmp       near ptr M01_L60
M01_L54:
       shl       edi,3
       sub       r9d,edi
       vmovq     rbx,xmm0
       mov       rsi,0FF80FF80FF80FF80
       test      rsi,rbx
       jne       short M01_L55
       vpackuswb xmm1,xmm0,xmm0
       vmovd     dword ptr [r8],xmm1
       add       rcx,8
       add       r8,4
       add       r9d,0FFFFFFFC
       vpextrq   rbx,xmm0,1
M01_L55:
       mov       esi,ebx
       test      esi,0FF80FF80
       jne       short M01_L57
       mov       edi,esi
       shr       edi,8
       or        edi,esi
       mov       [r8],di
       add       rcx,4
       add       r8,2
       add       r9d,0FFFFFFFE
       shr       rbx,20
       mov       esi,ebx
       mov       ebx,esi
       jmp       near ptr M01_L05
M01_L56:
       mov       ebx,[rcx]
       lea       esi,[rbx-80]
       movzx     esi,si
       cmp       esi,780
       jge       near ptr M01_L04
       lea       esi,[rbx-800000]
       cmp       esi,77FFFFF
       jbe       near ptr M01_L07
       jmp       near ptr M01_L14
M01_L57:
       mov       ebx,esi
       jmp       near ptr M01_L05
M01_L58:
       add       rcx,2
       add       r8,2
       add       r9d,0FFFFFFFE
       cmp       rcx,rax
       ja        near ptr M01_L08
       mov       ebx,[rcx]
       jmp       near ptr M01_L17
M01_L59:
       cmp       rcx,rax
       ja        near ptr M01_L08
       mov       ebx,[rcx]
       jmp       near ptr M01_L05
M01_L60:
       vmovq     xmm0,rbx
       vpackuswb xmm0,xmm0,xmm0
       vmovd     dword ptr [r8],xmm0
       add       rcx,8
       jmp       short M01_L62
M01_L61:
       lea       esi,[rbx+23FF2800]
       test      esi,0FC00FC00
       jne       short M01_L64
       cmp       r9d,4
       jl        near ptr M01_L19
       add       ebx,40
       mov       esi,ebx
       and       esi,3
       shl       esi,14
       or        esi,808080F0
       mov       edi,ebx
       and       edi,3F0700
       bswap     edi
       rol       edi,10
       or        esi,edi
       mov       edi,ebx
       shr       edi,6
       and       edi,0F0000
       or        esi,edi
       and       ebx,0FC
       shl       ebx,6
       or        ebx,esi
       mov       [r8],ebx
       add       rcx,4
M01_L62:
       add       r8,4
       add       r9d,0FFFFFFFC
       jmp       near ptr M01_L15
M01_L63:
       add       rcx,2
       add       r8,2
       jmp       near ptr M01_L19
M01_L64:
       mov       eax,3
       jmp       near ptr M01_L13
M01_L65:
       movzx     eax,bx
       jmp       near ptr M01_L10
M01_L66:
       cmp       eax,800
       jae       short M01_L67
       cmp       r9d,2
       jl        near ptr M01_L19
       mov       r9d,eax
       and       r9d,3F
       or        r9d,0FFFFFF80
       mov       [r8+1],r9b
       shr       eax,6
       or        eax,0FFFFFFC0
       mov       [r8],al
       add       rcx,2
       add       r8,2
       jmp       near ptr M01_L11
M01_L67:
       lea       ebx,[rax-0D800]
       cmp       ebx,7FF
       jbe       short M01_L68
       cmp       r9d,3
       jl        near ptr M01_L19
       mov       r9d,eax
       and       r9d,3F
       or        r9d,0FFFFFF80
       mov       [r8+2],r9b
       mov       r9d,eax
       shr       r9d,6
       and       r9d,3F
       or        r9d,0FFFFFF80
       mov       [r8+1],r9b
       shr       eax,0C
       or        eax,0FFFFFFE0
       mov       [r8],al
       add       rcx,2
       add       r8,3
       jmp       near ptr M01_L11
M01_L68:
       cmp       eax,0DBFF
       ja        near ptr M01_L64
       mov       eax,2
       jmp       near ptr M01_L13
; Total bytes of code 2258
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.ScopedCStringBenchmarks.Baseline_Marshal_Utf16()
;         IntPtr ptr = Marshal.StringToHGlobalUni(_str);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             return (int)ptr;
;             ^^^^^^^^^^^^^^^^
;     }
;     ^
;             Marshal.FreeHGlobal(ptr);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^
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
       lea       rcx,[rbp-70]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rsi,rax
       mov       rdx,rsp
       mov       [rbp-58],rdx
       mov       rdx,rbp
       mov       [rbp-48],rdx
       mov       rbx,[rbx+8]
       mov       [rbp-78],rbx
       test      rbx,rbx
       je        near ptr M00_L04
       mov       edi,[rbx+8]
       lea       edx,[rdi*2+2]
       cmp       edi,edx
       jg        near ptr M00_L05
       movsxd    rdx,edx
       xor       ecx,ecx
       mov       rax,7FFF567ED9F8
       mov       [rbp-60],rax
       lea       rax,[M00_L00]
       mov       [rbp-50],rax
       lea       rax,[rbp-70]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FF892AC7C40
       call      rax
M00_L00:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFFB65A3A90],0
       je        short M00_L01
       call      qword ptr [7FFFB6592648]; CORINFO_HELP_STOP_FOR_GC
M00_L01:
       mov       r8,[rbp-68]
       mov       [rsi+8],r8
       mov       rbx,rax
       test      rbx,rbx
       je        short M00_L06
       mov       rcx,rbx
       mov       r8d,edi
       add       r8,r8
       mov       rdx,[rbp-78]
       add       rdx,0C
       call      qword ptr [7FFF56675818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,edi
       mov       word ptr [rbx+rcx*2],0
M00_L02:
       mov       esi,ebx
       test      rbx,0FFFFFFFFFFFF0000
       je        short M00_L03
       mov       rcx,rbx
       call      00007FFF566680A8
M00_L03:
       mov       eax,esi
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
M00_L04:
       xor       ebx,ebx
       jmp       short M00_L02
M00_L05:
       mov       ecx,11
       call      qword ptr [7FFF5667F348]
       int       3
M00_L06:
       mov       rcx,offset MT_System.OutOfMemoryException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rcx,rbx
       call      qword ptr [7FFF56A65F20]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 301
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
       jmp       qword ptr [7FFF566766E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 322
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
       call      qword ptr [7FFFB60B9030]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rcx,[rbp-0A8]
       mov       rdx,[rbp-0B0]
       mov       r8,[rbp-0B8]
       call      qword ptr [rax]
       lea       rcx,[rbp-0A0]
       call      qword ptr [7FFFB60B9038]; CORINFO_HELP_JIT_PINVOKE_END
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
       call      qword ptr [7FFFB60BEC68]
       mov       rsi,rax
       mov       rcx,rax
       call      qword ptr [7FFFB60B9058]; Precode of System.RuntimeTypeHandle.GetRuntimeTypeFromHandle(IntPtr)
       mov       rdx,rax
       mov       rcx,rbx
       mov       r8d,1
       call      qword ptr [7FFFB60CA5E8]
       mov       r8,rax
       test      r8,r8
       je        short M03_L00
       mov       rcx,rsi
       cmp       [r8],rcx
       je        short M03_L00
       mov       rdx,rax
       call      qword ptr [7FFFB60B9090]; Precode of System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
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
; SharpFFI.Benchmarks.ScopedCStringBenchmarks.Baseline_Marshal_Utf8()
;         IntPtr ptr = Marshal.StringToCoTaskMemUTF8(_str);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             return (int)ptr;
;             ^^^^^^^^^^^^^^^^
;     }
;     ^
;             Marshal.FreeCoTaskMem(ptr);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^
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
       vzeroupper
       lea       rbp,[rsp+0E0]
       xor       eax,eax
       mov       [rbp-58],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-50],xmm4
       mov       [rbp-40],rax
       mov       rbx,rcx
       lea       rcx,[rbp-90]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rsi,rax
       mov       rcx,rsp
       mov       [rbp-78],rcx
       mov       rcx,rbp
       mov       [rbp-68],rcx
       mov       rbx,[rbx+8]
       mov       [rbp-98],rbx
       test      rbx,rbx
       je        near ptr M00_L05
       mov       rcx,2A009C00108
       mov       rdi,[rcx]
       mov       [rbp-0A0],rdi
       mov       ecx,[rbx+8]
       cmp       ecx,2AAAAAA9
       ja        near ptr M00_L06
       lea       r14d,[rcx+rcx*2]
       add       r14d,3
       mov       ecx,r14d
       add       ecx,1
       jo        near ptr M00_L10
       mov       rax,7FFF56933E58
       mov       [rbp-80],rax
       lea       rax,[M00_L00]
       mov       [rbp-70],rax
       lea       rax,[rbp-90]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FF892C43780
       call      rax
M00_L00:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFFB65A3A90],0
       je        short M00_L01
       call      qword ptr [7FFFB6592648]; CORINFO_HELP_STOP_FOR_GC
M00_L01:
       mov       rcx,[rbp-88]
       mov       [rsi+8],rcx
       mov       rbx,rax
       test      rbx,rbx
       je        near ptr M00_L07
       mov       rdi,[rbp-0A0]
       mov       rsi,[rbp-98]
       lea       r15,[rsi+0C]
       mov       esi,[rsi+8]
       test      r14d,r14d
       jl        near ptr M00_L08
       mov       r13,rbx
       mov       [rbp-40],r15
       mov       [rbp-48],r13
       lea       rcx,[rbp-50]
       mov       [rsp+20],rcx
       lea       rcx,[rbp-58]
       mov       [rsp+28],rcx
       mov       rcx,r15
       mov       edx,esi
       mov       r8,r13
       mov       r9d,r14d
       call      qword ptr [7FFF56637C00]; System.Text.Unicode.Utf8Utility.TranscodeToUtf8(Char*, Int32, Byte*, Int32, Char* ByRef, Byte* ByRef)
       mov       rcx,[rbp-50]
       sub       rcx,r15
       mov       rdx,rcx
       shr       rdx,3F
       add       rcx,rdx
       sar       rcx,1
       mov       eax,[rbp-58]
       sub       eax,r13d
       cmp       ecx,esi
       jne       short M00_L09
M00_L02:
       xor       ecx,ecx
       mov       [rbp-40],rcx
       mov       [rbp-48],rcx
       cdqe
       mov       byte ptr [rbx+rax],0
M00_L03:
       mov       esi,ebx
       test      rbx,0FFFFFFFFFFFF0000
       je        short M00_L04
       mov       rcx,rbx
       call      00007FFF56623690
M00_L04:
       mov       eax,esi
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
M00_L05:
       xor       ebx,ebx
       jmp       short M00_L03
M00_L06:
       call      qword ptr [7FFF56A26358]
       int       3
M00_L07:
       mov       rcx,offset MT_System.OutOfMemoryException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rcx,rbx
       call      qword ptr [7FFF56A26370]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M00_L08:
       call      qword ptr [7FFF56807D50]
       int       3
M00_L09:
       mov       [rsp+20],r14d
       mov       [rsp+28],ecx
       mov       [rsp+30],eax
       mov       dword ptr [rsp+38],1
       mov       rcx,rdi
       mov       rdx,r15
       mov       r8d,esi
       mov       r9,r13
       call      qword ptr [7FFF56A263E8]
       jmp       near ptr M00_L02
M00_L10:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 517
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
       jb        near ptr M01_L04
       mov       r11,[rcx]
       mov       rbx,0FF80FF80FF80FF80
       test      rbx,r11
       mov       rbx,r11
       jne       near ptr M01_L26
       cmp       rax,80
       jb        near ptr M01_L10
       mov       r10,rcx
       vmovups   zmm0,[r10]
       vbroadcastss zmm1,dword ptr [7FFF566AB5C0]
       vptestmd  k1,zmm0,zmm1
       kortestw  k1,k1
       jne       near ptr M01_L06
       mov       r11,r8
       vpackuswb zmm0,zmm0,zmm0
       vmovups   zmm2,[7FFF566AB600]
       vpermq    zmm0,zmm2,zmm0
       vmovups   [r11],ymm0
       mov       ebx,20
       test      r8b,20
       jne       short M01_L00
       vmovups   zmm0,[r10+40]
       vptestmd  k1,zmm0,zmm1
       kortestw  k1,k1
       jne       near ptr M01_L03
       vpackuswb zmm0,zmm0,zmm0
       vpermq    zmm0,zmm2,zmm0
       vmovups   [r11+20],ymm0
M01_L00:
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
       jne       short M01_L02
M01_L01:
       vpackuswb zmm0,zmm0,zmm3
       vpermq    zmm3,zmm2,zmm0
       vmovups   [r11+rbx],zmm3
       add       rbx,40
       cmp       rbx,rsi
       ja        short M01_L03
       vmovups   zmm0,[r10+rbx*2]
       vmovups   zmm3,[r10+rbx*2+40]
       vmovaps   zmm4,zmm0
       vpternlogd zmm4,zmm1,zmm3,0C8
       vptestmw  k1,zmm4,zmm4
       kortestd  k1,k1
       je        short M01_L01
M01_L02:
       vptestmd  k1,zmm0,zmm1
       kortestw  k1,k1
       jne       short M01_L03
       vpackuswb zmm0,zmm0,zmm0
       vpermq    zmm0,zmm2,zmm0
       vmovups   [r11+rbx],ymm0
       add       rbx,20
M01_L03:
       mov       r10,rbx
M01_L04:
       sub       rax,r10
       cmp       rax,4
       jb        short M01_L07
       lea       r11,[r10+rax-4]
       mov       rbx,[rcx+r10*2]
       mov       rsi,0FF80FF80FF80FF80
       test      rsi,rbx
       jne       near ptr M01_L26
M01_L05:
       vmovq     xmm0,rbx
       vpackuswb xmm0,xmm0,xmm0
       vmovd     dword ptr [r8+r10],xmm0
       add       r10,4
       cmp       r10,r11
       ja        short M01_L07
       mov       rbx,[rcx+r10*2]
       mov       rsi,0FF80FF80FF80FF80
       test      rsi,rbx
       jne       near ptr M01_L26
       jmp       short M01_L05
M01_L06:
       xor       r10d,r10d
       jmp       short M01_L04
M01_L07:
       test      al,2
       jne       near ptr M01_L24
M01_L08:
       test      al,1
       jne       near ptr M01_L25
M01_L09:
       lea       rcx,[rcx+r10*2]
       add       r8,r10
       cmp       r10d,edx
       jne       near ptr M01_L30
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
M01_L10:
       cmp       rax,40
       jb        near ptr M01_L17
       mov       r10,rcx
       vmovups   ymm0,[r10]
       vptest    ymm0,ymmword ptr [7FFF566AB640]
       je        short M01_L11
       xor       r10d,r10d
       jmp       near ptr M01_L16
M01_L11:
       mov       r11,r8
       vpackuswb ymm0,ymm0,ymm0
       vpermq    ymm0,ymm0,0D8
       vmovups   [r11],xmm0
       mov       ebx,10
       test      r8b,10
       jne       short M01_L12
       vmovups   ymm0,[r10+20]
       vptest    ymm0,ymmword ptr [7FFF566AB640]
       jne       short M01_L14
       vpackuswb ymm0,ymm0,ymm0
       vpermq    ymm0,ymm0,0D8
       vmovups   [r11+10],xmm0
M01_L12:
       mov       rbx,r8
       and       rbx,1F
       neg       rbx
       add       rbx,20
       lea       rsi,[rax-20]
M01_L13:
       vmovups   ymm0,[r10+rbx*2]
       vmovups   ymm1,[r10+rbx*2+20]
       vmovaps   ymm2,ymm0
       vpternlogd ymm2,ymm1,dword bcst [7FFF566AB5C0],0A8
       vptest    ymm2,ymm2
       jne       short M01_L15
       vpackuswb ymm0,ymm0,ymm1
       vpermq    ymm0,ymm0,0D8
       vmovups   [r11+rbx],ymm0
       add       rbx,20
       cmp       rbx,rsi
       jbe       short M01_L13
M01_L14:
       mov       r10,rbx
       jmp       short M01_L16
M01_L15:
       vptest    ymm0,ymmword ptr [7FFF566AB640]
       jne       short M01_L14
       vpackuswb ymm0,ymm0,ymm0
       vpermq    ymm0,ymm0,0D8
       vmovups   [r11+rbx],xmm0
       add       rbx,10
       jmp       short M01_L14
M01_L16:
       jmp       near ptr M01_L04
M01_L17:
       mov       r10,rcx
       vmovups   xmm0,[r10]
       vptest    xmm0,xmmword ptr [7FFF566AB640]
       je        short M01_L18
       xor       r10d,r10d
       jmp       near ptr M01_L23
M01_L18:
       mov       r11,r8
       vpackuswb xmm0,xmm0,xmm0
       vmovsd    qword ptr [r11],xmm0
       mov       ebx,8
       test      r8b,8
       jne       short M01_L19
       vmovups   xmm0,[r10+10]
       vptest    xmm0,xmmword ptr [7FFF566AB640]
       jne       short M01_L21
       vpackuswb xmm0,xmm0,xmm0
       vmovsd    qword ptr [r11+8],xmm0
M01_L19:
       mov       rbx,r8
       and       rbx,0F
       neg       rbx
       add       rbx,10
       lea       rsi,[rax-10]
M01_L20:
       vmovups   xmm0,[r10+rbx*2]
       vmovups   xmm1,[r10+rbx*2+10]
       vmovaps   xmm2,xmm0
       vpternlogd xmm2,xmm1,dword bcst [7FFF566AB5C0],0A8
       vptest    xmm2,xmm2
       jne       short M01_L22
       vpackuswb xmm0,xmm0,xmm1
       vmovups   [r11+rbx],xmm0
       add       rbx,10
       cmp       rbx,rsi
       jbe       short M01_L20
M01_L21:
       mov       r10,rbx
       jmp       short M01_L23
M01_L22:
       vptest    xmm0,xmmword ptr [7FFF566AB640]
       jne       short M01_L21
       vpackuswb xmm0,xmm0,xmm0
       vmovsd    qword ptr [r11+rbx],xmm0
       add       rbx,8
       jmp       short M01_L21
M01_L23:
       jmp       near ptr M01_L04
M01_L24:
       mov       r11d,[rcx+r10*2]
       test      r11d,0FF80FF80
       jne       short M01_L27
       lea       rbx,[r8+r10]
       mov       [rbx],r11b
       shr       r11d,10
       mov       [rbx+1],r11b
       add       r10,2
       jmp       near ptr M01_L08
M01_L25:
       movzx     r11d,word ptr [rcx+r10*2]
       cmp       r11d,7F
       ja        near ptr M01_L09
       jmp       short M01_L28
M01_L26:
       mov       eax,ebx
       test      eax,0FF80FF80
       jne       short M01_L29
       lea       r11,[r8+r10]
       mov       [r11],al
       shr       eax,10
       mov       [r11+1],al
       shr       rbx,20
       mov       eax,ebx
       add       r10,2
       mov       r11d,eax
M01_L27:
       test      r11d,0FF80
       jne       near ptr M01_L09
M01_L28:
       mov       [r8+r10],r11b
       inc       r10
       jmp       near ptr M01_L09
M01_L29:
       mov       r11d,eax
       jmp       short M01_L27
M01_L30:
       sub       edx,r10d
       sub       r9d,r10d
       cmp       edx,2
       jl        near ptr M01_L67
       mov       eax,edx
       lea       rax,[rcx+rax*2-4]
M01_L31:
       mov       r10d,[rcx]
       jmp       near ptr M01_L56
M01_L32:
       cmp       r9d,2
       jl        near ptr M01_L68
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
       jle       short M01_L33
       jmp       short M01_L34
M01_L33:
       mov       rbx,r10
M01_L34:
       mov       r10d,ebx
       shr       r10d,3
       xor       esi,esi
       jmp       short M01_L36
M01_L35:
       vmovups   xmm0,[rcx]
       vptest    xmm0,xmmword ptr [7FFF566AB640]
       jne       short M01_L37
       vpackuswb xmm0,xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       add       rcx,10
       add       r8,8
       inc       esi
M01_L36:
       cmp       esi,r10d
       jb        short M01_L35
       lea       r10d,[rsi*8]
       sub       r9d,r10d
       test      bl,4
       je        near ptr M01_L64
       mov       r10,[rcx]
       mov       rbx,0FF80FF80FF80FF80
       test      rbx,r10
       jne       short M01_L38
       jmp       near ptr M01_L59
M01_L37:
       lea       r10d,[rsi*8]
       sub       r9d,r10d
       vmovq     r10,xmm0
       mov       rsi,0FF80FF80FF80FF80
       test      rsi,r10
       jne       short M01_L38
       vpackuswb xmm1,xmm0,xmm0
       vmovd     dword ptr [r8],xmm1
       add       rcx,8
       add       r8,4
       add       r9d,0FFFFFFFC
       vpextrq   r10,xmm0,1
M01_L38:
       mov       ebx,r10d
       test      ebx,0FF80FF80
       jne       short M01_L39
       mov       esi,ebx
       shr       esi,8
       or        esi,ebx
       mov       [r8],si
       add       rcx,4
       add       r8,2
       add       r9d,0FFFFFFFE
       shr       r10,20
       mov       ebx,r10d
M01_L39:
       test      ebx,0FF80
       jne       short M01_L40
       test      r9d,r9d
       je        near ptr M01_L75
       jmp       short M01_L41
M01_L40:
       test      ebx,0F800
       jne       near ptr M01_L57
       jmp       near ptr M01_L45
M01_L41:
       mov       [r8],bl
       add       rcx,2
       inc       r8
       dec       r9d
       cmp       rcx,rax
       ja        near ptr M01_L66
       mov       ebx,[rcx]
       jmp       short M01_L40
M01_L42:
       cmp       r9d,2
       jl        near ptr M01_L75
       jmp       short M01_L46
M01_L43:
       cmp       r9d,4
       jl        short M01_L44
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
       ja        near ptr M01_L66
       mov       ebx,[rcx]
       lea       r10d,[rbx-80]
       movzx     r10d,r10w
       cmp       r10d,780
       jl        short M01_L45
       mov       r10d,ebx
       jmp       near ptr M01_L56
M01_L44:
       mov       r10d,ebx
       jmp       near ptr M01_L68
M01_L45:
       lea       r10d,[rbx-800000]
       cmp       r10d,77FFFFF
       jbe       short M01_L43
       jmp       short M01_L42
M01_L46:
       lea       r10d,[rbx*4]
       and       r10d,1F00
       mov       esi,ebx
       and       esi,3F
       lea       r10d,[r10+rsi+0C080]
       movbe     [r8],r10w
       cmp       ebx,800000
       jb        short M01_L47
       add       rcx,2
       add       r8,2
       add       r9d,0FFFFFFFE
       cmp       rcx,rax
       ja        near ptr M01_L66
       jmp       short M01_L48
M01_L47:
       cmp       r9d,3
       jl        near ptr M01_L65
       jmp       near ptr M01_L60
M01_L48:
       mov       ebx,[rcx]
       jmp       near ptr M01_L57
M01_L49:
       test      ebx,0F8000000
       jne       short M01_L51
       jmp       short M01_L52
M01_L50:
       lea       r10d,[rbx+23FF2800]
       test      r10d,0FC00FC00
       je        near ptr M01_L62
       jmp       near ptr M01_L61
M01_L51:
       lea       r10d,[rbx+28000000]
       cmp       r10d,8000000
       jb        short M01_L52
       cmp       r9d,6
       jge       short M01_L53
M01_L52:
       cmp       r9d,3
       jl        near ptr M01_L75
       jmp       near ptr M01_L54
M01_L53:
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
       ja        near ptr M01_L66
       mov       ebx,[rcx]
       test      ebx,0F800
       jne       near ptr M01_L57
       mov       r10d,ebx
       jmp       near ptr M01_L56
M01_L54:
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
       jb        short M01_L55
       cmp       rcx,rax
       ja        near ptr M01_L66
       jmp       short M01_L58
M01_L55:
       test      r9d,r9d
       je        near ptr M01_L75
       mov       r10d,ebx
       shr       r10d,10
       mov       [r8],r10b
       add       rcx,2
       inc       r8
       dec       r9d
       cmp       rcx,rax
       ja        near ptr M01_L66
       mov       ebx,[rcx]
       test      ebx,0F800
       jne       short M01_L57
       mov       r10d,ebx
M01_L56:
       test      r10d,0FF80FF80
       je        near ptr M01_L32
       mov       ebx,r10d
       jmp       near ptr M01_L39
M01_L57:
       lea       r10d,[rbx-0D800]
       test      r10d,0F800
       je        near ptr M01_L50
       jmp       near ptr M01_L49
M01_L58:
       mov       ebx,[rcx]
       jmp       near ptr M01_L39
M01_L59:
       vmovq     xmm0,r10
       vpackuswb xmm0,xmm0,xmm0
       vmovd     dword ptr [r8],xmm0
       add       rcx,8
       jmp       short M01_L63
M01_L60:
       mov       r10d,ebx
       shr       r10d,10
       mov       [r8+2],r10b
       add       rcx,4
       add       r8,3
       add       r9d,0FFFFFFFD
       jmp       short M01_L64
M01_L61:
       mov       eax,3
       jmp       near ptr M01_L76
M01_L62:
       cmp       r9d,4
       jl        near ptr M01_L75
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
M01_L63:
       add       r8,4
       add       r9d,0FFFFFFFC
M01_L64:
       cmp       rcx,rax
       jbe       near ptr M01_L31
       jmp       short M01_L66
M01_L65:
       add       rcx,2
       add       r8,2
       jmp       near ptr M01_L75
M01_L66:
       sub       rax,rcx
       mov       rdx,rax
       shr       rdx,3F
       add       rdx,rax
       sar       rdx,1
       add       edx,2
M01_L67:
       test      edx,edx
       je        near ptr M01_L74
       movzx     r10d,word ptr [rcx]
       jmp       short M01_L69
M01_L68:
       movzx     r10d,r10w
M01_L69:
       cmp       r10d,7F
       ja        short M01_L70
       test      r9d,r9d
       je        near ptr M01_L75
       mov       [r8],r10b
       add       rcx,2
       inc       r8
       jmp       near ptr M01_L73
M01_L70:
       cmp       r10d,800
       jae       short M01_L71
       cmp       r9d,2
       jl        near ptr M01_L75
       mov       r9d,r10d
       and       r9d,3F
       or        r9d,0FFFFFF80
       mov       [r8+1],r9b
       shr       r10d,6
       or        r10d,0FFFFFFC0
       mov       [r8],r10b
       add       rcx,2
       add       r8,2
       jmp       short M01_L73
M01_L71:
       lea       eax,[r10-0D800]
       cmp       eax,7FF
       jbe       short M01_L72
       cmp       r9d,3
       jl        short M01_L75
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
       jmp       short M01_L73
M01_L72:
       cmp       r10d,0DBFF
       ja        near ptr M01_L61
       mov       eax,2
       jmp       short M01_L76
M01_L73:
       cmp       edx,1
       jg        short M01_L75
M01_L74:
       xor       eax,eax
       jmp       short M01_L76
M01_L75:
       mov       eax,1
M01_L76:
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

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.ScopedCStringBenchmarks.Baseline_Marshal_Utf16()
;         IntPtr ptr = Marshal.StringToHGlobalUni(_str);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             return (int)ptr;
;             ^^^^^^^^^^^^^^^^
;     }
;     ^
;             Marshal.FreeHGlobal(ptr);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^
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
       lea       rcx,[rbp-70]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rsi,rax
       mov       rdx,rsp
       mov       [rbp-58],rdx
       mov       rdx,rbp
       mov       [rbp-48],rdx
       mov       rbx,[rbx+8]
       mov       [rbp-78],rbx
       test      rbx,rbx
       je        near ptr M00_L04
       mov       edi,[rbx+8]
       lea       edx,[rdi*2+2]
       cmp       edi,edx
       jg        near ptr M00_L05
       movsxd    rdx,edx
       xor       ecx,ecx
       mov       rax,7FFF567DD9F8
       mov       [rbp-60],rax
       lea       rax,[M00_L00]
       mov       [rbp-50],rax
       lea       rax,[rbp-70]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FF892AC7C40
       call      rax
M00_L00:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFFB65A3A90],0
       je        short M00_L01
       call      qword ptr [7FFFB6592648]; CORINFO_HELP_STOP_FOR_GC
M00_L01:
       mov       r8,[rbp-68]
       mov       [rsi+8],r8
       mov       rbx,rax
       test      rbx,rbx
       je        short M00_L06
       mov       rcx,rbx
       mov       r8d,edi
       add       r8,r8
       mov       rdx,[rbp-78]
       add       rdx,0C
       call      qword ptr [7FFF56665818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,edi
       mov       word ptr [rbx+rcx*2],0
M00_L02:
       mov       esi,ebx
       test      rbx,0FFFFFFFFFFFF0000
       je        short M00_L03
       mov       rcx,rbx
       call      00007FFF566580A8
M00_L03:
       mov       eax,esi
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
M00_L04:
       xor       ebx,ebx
       jmp       short M00_L02
M00_L05:
       mov       ecx,11
       call      qword ptr [7FFF5666F348]
       int       3
M00_L06:
       mov       rcx,offset MT_System.OutOfMemoryException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rcx,rbx
       call      qword ptr [7FFF56A55F20]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 301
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
       jmp       qword ptr [7FFF566666E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 311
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
       call      qword ptr [7FFFB60B9030]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rcx,[rbp-0A8]
       mov       rdx,[rbp-0B0]
       mov       r8,[rbp-0B8]
       call      qword ptr [rax]
       lea       rcx,[rbp-0A0]
       call      qword ptr [7FFFB60B9038]; CORINFO_HELP_JIT_PINVOKE_END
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
       call      qword ptr [7FFFB60BEC68]
       mov       rsi,rax
       mov       rcx,rax
       call      qword ptr [7FFFB60B9058]; Precode of System.RuntimeTypeHandle.GetRuntimeTypeFromHandle(IntPtr)
       mov       rdx,rax
       mov       rcx,rbx
       mov       r8d,1
       call      qword ptr [7FFFB60CA5E8]
       mov       r8,rax
       test      r8,r8
       je        short M03_L00
       mov       rcx,rsi
       cmp       [r8],rcx
       je        short M03_L00
       mov       rdx,rax
       call      qword ptr [7FFFB60B9090]; Precode of System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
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
; SharpFFI.Benchmarks.ScopedCStringBenchmarks.Baseline_Marshal_Utf8()
;         IntPtr ptr = Marshal.StringToCoTaskMemUTF8(_str);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             return (int)ptr;
;             ^^^^^^^^^^^^^^^^
;     }
;     ^
;             Marshal.FreeCoTaskMem(ptr);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^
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
       vzeroupper
       lea       rbp,[rsp+0E0]
       xor       eax,eax
       mov       [rbp-58],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-50],xmm4
       mov       [rbp-40],rax
       mov       rbx,rcx
       lea       rcx,[rbp-90]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rsi,rax
       mov       rcx,rsp
       mov       [rbp-78],rcx
       mov       rcx,rbp
       mov       [rbp-68],rcx
       mov       rbx,[rbx+8]
       mov       [rbp-98],rbx
       test      rbx,rbx
       je        near ptr M00_L05
       mov       rcx,18D48000108
       mov       rdi,[rcx]
       mov       [rbp-0A0],rdi
       mov       ecx,[rbx+8]
       cmp       ecx,2AAAAAA9
       ja        near ptr M00_L06
       lea       r14d,[rcx+rcx*2]
       add       r14d,3
       mov       ecx,r14d
       add       ecx,1
       jo        near ptr M00_L10
       mov       rax,7FFF56933E58
       mov       [rbp-80],rax
       lea       rax,[M00_L00]
       mov       [rbp-70],rax
       lea       rax,[rbp-90]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FF892C43780
       call      rax
M00_L00:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFFB65A3A90],0
       je        short M00_L01
       call      qword ptr [7FFFB6592648]; CORINFO_HELP_STOP_FOR_GC
M00_L01:
       mov       rcx,[rbp-88]
       mov       [rsi+8],rcx
       mov       rbx,rax
       test      rbx,rbx
       je        near ptr M00_L07
       mov       rdi,[rbp-0A0]
       mov       rsi,[rbp-98]
       lea       r15,[rsi+0C]
       mov       esi,[rsi+8]
       test      r14d,r14d
       jl        near ptr M00_L08
       mov       r13,rbx
       mov       [rbp-40],r15
       mov       [rbp-48],r13
       lea       rcx,[rbp-50]
       mov       [rsp+20],rcx
       lea       rcx,[rbp-58]
       mov       [rsp+28],rcx
       mov       rcx,r15
       mov       edx,esi
       mov       r8,r13
       mov       r9d,r14d
       call      qword ptr [7FFF56637C00]; System.Text.Unicode.Utf8Utility.TranscodeToUtf8(Char*, Int32, Byte*, Int32, Char* ByRef, Byte* ByRef)
       mov       rcx,[rbp-50]
       sub       rcx,r15
       mov       rdx,rcx
       shr       rdx,3F
       add       rcx,rdx
       sar       rcx,1
       mov       eax,[rbp-58]
       sub       eax,r13d
       cmp       ecx,esi
       jne       short M00_L09
M00_L02:
       xor       ecx,ecx
       mov       [rbp-40],rcx
       mov       [rbp-48],rcx
       cdqe
       mov       byte ptr [rbx+rax],0
M00_L03:
       mov       esi,ebx
       test      rbx,0FFFFFFFFFFFF0000
       je        short M00_L04
       mov       rcx,rbx
       call      00007FFF56623690
M00_L04:
       mov       eax,esi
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
M00_L05:
       xor       ebx,ebx
       jmp       short M00_L03
M00_L06:
       call      qword ptr [7FFF56A26358]
       int       3
M00_L07:
       mov       rcx,offset MT_System.OutOfMemoryException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rcx,rbx
       call      qword ptr [7FFF56A26370]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M00_L08:
       call      qword ptr [7FFF56807D50]
       int       3
M00_L09:
       mov       [rsp+20],r14d
       mov       [rsp+28],ecx
       mov       [rsp+30],eax
       mov       dword ptr [rsp+38],1
       mov       rcx,rdi
       mov       rdx,r15
       mov       r8d,esi
       mov       r9,r13
       call      qword ptr [7FFF56A263E8]
       jmp       near ptr M00_L02
M00_L10:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 517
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
       jb        near ptr M01_L45
       mov       rsi,[rcx]
       mov       rdi,0FF80FF80FF80FF80
       test      rdi,rsi
       je        near ptr M01_L25
M01_L00:
       mov       eax,esi
       test      eax,0FF80FF80
       je        near ptr M01_L51
M01_L01:
       test      eax,0FF80
       je        near ptr M01_L52
M01_L02:
       lea       rcx,[rcx+rbx*2]
       add       r8,rbx
       cmp       ebx,edx
       je        near ptr M01_L53
       sub       edx,ebx
       sub       r9d,ebx
       cmp       edx,2
       jl        near ptr M01_L14
       mov       eax,edx
       lea       rax,[rcx+rax*2-4]
M01_L03:
       mov       ebx,[rcx]
M01_L04:
       test      ebx,0FF80FF80
       je        near ptr M01_L54
M01_L05:
       test      ebx,0FF80
       jne       short M01_L06
       test      r9d,r9d
       je        near ptr M01_L21
       mov       [r8],bl
       add       rcx,2
       inc       r8
       dec       r9d
       cmp       rcx,rax
       ja        near ptr M01_L13
       mov       ebx,[rcx]
M01_L06:
       test      ebx,0F800
       jne       near ptr M01_L11
       lea       esi,[rbx-800000]
       cmp       esi,77FFFFF
       ja        short M01_L08
M01_L07:
       cmp       r9d,4
       jl        near ptr M01_L18
       mov       esi,ebx
       shr       esi,6
       and       esi,1F001F
       shl       ebx,8
       and       ebx,3F003F00
       add       ebx,esi
       add       ebx,80C080C0
       mov       [r8],ebx
       add       rcx,4
       add       r8,4
       add       r9d,0FFFFFFFC
       cmp       rcx,rax
       ja        near ptr M01_L13
       mov       ebx,[rcx]
       lea       esi,[rbx-80]
       movzx     esi,si
       cmp       esi,780
       jge       near ptr M01_L04
       lea       esi,[rbx-800000]
       cmp       esi,77FFFFF
       jbe       short M01_L07
M01_L08:
       cmp       r9d,2
       jl        near ptr M01_L21
       lea       esi,[rbx*4]
       and       esi,1F00
       mov       edi,ebx
       and       edi,3F
       lea       esi,[rsi+rdi+0C080]
       movbe     [r8],si
       cmp       ebx,800000
       jae       near ptr M01_L61
       cmp       r9d,3
       jl        near ptr M01_L17
       shr       ebx,10
       mov       [r8+2],bl
       add       rcx,4
       add       r8,3
       add       r9d,0FFFFFFFD
M01_L09:
       cmp       rcx,rax
       jbe       near ptr M01_L03
       jmp       near ptr M01_L13
M01_L10:
       lea       esi,[rbx*4]
       and       esi,3F00
       mov       edi,ebx
       and       edi,3F
       shl       edi,10
       or        esi,edi
       mov       edi,ebx
       shr       edi,4
       and       edi,0F000000
       mov       ebp,ebx
       shr       ebp,0C
       and       ebp,0F
       or        edi,ebp
       add       esi,edi
       add       esi,0E08080E0
       mov       [r8],esi
       mov       esi,ebx
       shr       esi,16
       and       esi,3F
       shr       ebx,8
       and       ebx,3F00
       add       ebx,esi
       add       ebx,8080
       mov       [r8+4],bx
       add       rcx,4
       add       r8,6
       add       r9d,0FFFFFFFA
       cmp       rcx,rax
       ja        near ptr M01_L13
       mov       ebx,[rcx]
       test      ebx,0F800
       je        near ptr M01_L04
M01_L11:
       lea       esi,[rbx-0D800]
       test      esi,0F800
       je        near ptr M01_L66
       test      ebx,0F8000000
       je        short M01_L12
       lea       esi,[rbx+28000000]
       cmp       esi,8000000
       jb        short M01_L12
       cmp       r9d,6
       jge       near ptr M01_L10
M01_L12:
       cmp       r9d,3
       jl        near ptr M01_L21
       lea       esi,[rbx*4]
       and       esi,3F00
       movzx     edi,bx
       shr       edi,0C
       add       esi,edi
       add       esi,80E0
       mov       [r8],si
       mov       esi,ebx
       and       esi,3F
       or        esi,0FFFFFF80
       mov       [r8+2],sil
       add       rcx,2
       add       r8,3
       add       r9d,0FFFFFFFD
       cmp       ebx,800000
       jae       near ptr M01_L64
       test      r9d,r9d
       je        short M01_L21
       shr       ebx,10
       mov       [r8],bl
       add       rcx,2
       inc       r8
       dec       r9d
       cmp       rcx,rax
       jbe       near ptr M01_L63
M01_L13:
       sub       rax,rcx
       mov       rdx,rax
       shr       rdx,3F
       add       rdx,rax
       sar       rdx,1
       add       edx,2
M01_L14:
       test      edx,edx
       jne       near ptr M01_L69
M01_L15:
       xor       eax,eax
M01_L16:
       mov       [r10],rcx
       mov       [r11],r8
       vzeroupper
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M01_L17:
       add       rcx,2
       add       r8,2
       jmp       short M01_L21
M01_L18:
       movzx     eax,bx
M01_L19:
       cmp       eax,7F
       ja        short M01_L22
       test      r9d,r9d
       je        short M01_L21
       mov       [r8],al
       add       rcx,2
       inc       r8
M01_L20:
       cmp       edx,1
       jle       short M01_L15
M01_L21:
       mov       eax,1
       jmp       short M01_L16
M01_L22:
       cmp       eax,800
       jae       short M01_L23
       cmp       r9d,2
       jl        short M01_L21
       mov       r9d,eax
       and       r9d,3F
       or        r9d,0FFFFFF80
       mov       [r8+1],r9b
       shr       eax,6
       or        eax,0FFFFFFC0
       mov       [r8],al
       add       rcx,2
       add       r8,2
       jmp       short M01_L20
M01_L23:
       lea       ebx,[rax-0D800]
       cmp       ebx,7FF
       jbe       short M01_L24
       cmp       r9d,3
       jl        short M01_L21
       mov       r9d,eax
       and       r9d,3F
       or        r9d,0FFFFFF80
       mov       [r8+2],r9b
       mov       r9d,eax
       shr       r9d,6
       and       r9d,3F
       or        r9d,0FFFFFF80
       mov       [r8+1],r9b
       shr       eax,0C
       or        eax,0FFFFFFE0
       mov       [r8],al
       add       rcx,2
       add       r8,3
       jmp       near ptr M01_L20
M01_L24:
       cmp       eax,0DBFF
       ja        near ptr M01_L68
       mov       eax,2
       jmp       near ptr M01_L16
M01_L25:
       cmp       rax,80
       jb        near ptr M01_L32
       mov       rbx,rcx
       vmovups   zmm0,[rbx]
       vptestmd  k1,zmm0,dword bcst [7FFF566AB5C0]
       kortestw  k1,k1
       je        short M01_L26
       xor       ebx,ebx
       jmp       near ptr M01_L31
M01_L26:
       mov       rsi,r8
       vpackuswb zmm0,zmm0,zmm0
       vmovups   zmm1,[7FFF566AB600]
       vpermq    zmm0,zmm1,zmm0
       vmovups   [rsi],ymm0
       mov       edi,20
       test      r8b,20
       jne       short M01_L27
       vmovups   zmm0,[rbx+40]
       vptestmd  k1,zmm0,dword bcst [7FFF566AB5C0]
       kortestw  k1,k1
       jne       near ptr M01_L29
       vpackuswb zmm0,zmm0,zmm0
       vmovups   zmm1,[7FFF566AB600]
       vpermq    zmm0,zmm1,zmm0
       vmovups   [rsi+20],ymm0
M01_L27:
       mov       rdi,r8
       and       rdi,3F
       neg       rdi
       add       rdi,40
       lea       rbp,[rax-40]
M01_L28:
       vmovups   zmm0,[rbx+rdi*2]
       vmovups   zmm1,[rbx+rdi*2+40]
       vmovaps   zmm2,zmm0
       vpternlogd zmm2,zmm1,dword bcst [7FFF566AB5C0],0A8
       vptestmw  k1,zmm2,zmm2
       kortestd  k1,k1
       jne       short M01_L30
       vpackuswb zmm0,zmm0,zmm1
       vmovups   zmm1,[7FFF566AB600]
       vpermq    zmm0,zmm1,zmm0
       vmovups   [rsi+rdi],zmm0
       add       rdi,40
       cmp       rdi,rbp
       jbe       short M01_L28
M01_L29:
       mov       rbx,rdi
       jmp       short M01_L31
M01_L30:
       vptestmd  k1,zmm0,dword bcst [7FFF566AB5C0]
       kortestw  k1,k1
       jne       short M01_L29
       vpackuswb zmm0,zmm0,zmm0
       vmovups   zmm1,[7FFF566AB600]
       vpermq    zmm0,zmm1,zmm0
       vmovups   [rsi+rdi],ymm0
       add       rdi,20
       jmp       short M01_L29
M01_L31:
       jmp       near ptr M01_L45
M01_L32:
       cmp       rax,40
       jb        near ptr M01_L39
       mov       rbx,rcx
       vmovups   ymm0,[rbx]
       vptest    ymm0,ymmword ptr [7FFF566AB640]
       je        short M01_L33
       xor       ebx,ebx
       jmp       near ptr M01_L38
M01_L33:
       mov       rsi,r8
       vpackuswb ymm0,ymm0,ymm0
       vpermq    ymm0,ymm0,0D8
       vmovups   [rsi],xmm0
       mov       edi,10
       test      r8b,10
       jne       short M01_L34
       vmovups   ymm0,[rbx+20]
       vptest    ymm0,ymmword ptr [7FFF566AB640]
       jne       short M01_L36
       vpackuswb ymm0,ymm0,ymm0
       vpermq    ymm0,ymm0,0D8
       vmovups   [rsi+10],xmm0
M01_L34:
       mov       rdi,r8
       and       rdi,1F
       neg       rdi
       add       rdi,20
       lea       rbp,[rax-20]
M01_L35:
       vmovups   ymm0,[rbx+rdi*2]
       vmovups   ymm1,[rbx+rdi*2+20]
       vmovaps   ymm2,ymm0
       vpternlogd ymm2,ymm1,dword bcst [7FFF566AB5C0],0A8
       vptest    ymm2,ymm2
       jne       short M01_L37
       vpackuswb ymm0,ymm0,ymm1
       vpermq    ymm0,ymm0,0D8
       vmovups   [rsi+rdi],ymm0
       add       rdi,20
       cmp       rdi,rbp
       jbe       short M01_L35
M01_L36:
       mov       rbx,rdi
       jmp       short M01_L38
M01_L37:
       vptest    ymm0,ymmword ptr [7FFF566AB640]
       jne       short M01_L36
       vpackuswb ymm0,ymm0,ymm0
       vpermq    ymm0,ymm0,0D8
       vmovups   [rsi+rdi],xmm0
       add       rdi,10
       jmp       short M01_L36
M01_L38:
       jmp       near ptr M01_L45
M01_L39:
       mov       rbx,rcx
       vmovups   xmm0,[rbx]
       vptest    xmm0,xmmword ptr [7FFF566AB640]
       je        short M01_L40
       xor       ebx,ebx
       jmp       near ptr M01_L45
M01_L40:
       mov       rsi,r8
       vpackuswb xmm0,xmm0,xmm0
       vmovsd    qword ptr [rsi],xmm0
       mov       edi,8
       test      r8b,8
       jne       short M01_L41
       vmovups   xmm0,[rbx+10]
       vptest    xmm0,xmmword ptr [7FFF566AB640]
       jne       short M01_L43
       vpackuswb xmm0,xmm0,xmm0
       vmovsd    qword ptr [rsi+8],xmm0
M01_L41:
       mov       rdi,r8
       and       rdi,0F
       neg       rdi
       add       rdi,10
       lea       rbp,[rax-10]
M01_L42:
       vmovups   xmm0,[rbx+rdi*2]
       vmovups   xmm1,[rbx+rdi*2+10]
       vmovaps   xmm2,xmm0
       vpternlogd xmm2,xmm1,dword bcst [7FFF566AB5C0],0A8
       vptest    xmm2,xmm2
       jne       short M01_L44
       vpackuswb xmm0,xmm0,xmm1
       vmovups   [rsi+rdi],xmm0
       add       rdi,10
       cmp       rdi,rbp
       jbe       short M01_L42
M01_L43:
       mov       rbx,rdi
       jmp       short M01_L45
M01_L44:
       vptest    xmm0,xmmword ptr [7FFF566AB640]
       jne       short M01_L43
       vpackuswb xmm0,xmm0,xmm0
       vmovsd    qword ptr [rsi+rdi],xmm0
       add       rdi,8
       jmp       short M01_L43
M01_L45:
       sub       rax,rbx
       cmp       rax,4
       jb        short M01_L47
       lea       rsi,[rbx+rax-4]
M01_L46:
       mov       rdi,[rcx+rbx*2]
       mov       rbp,0FF80FF80FF80FF80
       test      rbp,rdi
       jne       short M01_L50
       vmovq     xmm0,rdi
       vpackuswb xmm0,xmm0,xmm0
       vmovd     dword ptr [r8+rbx],xmm0
       add       rbx,4
       cmp       rbx,rsi
       jbe       short M01_L46
M01_L47:
       test      al,2
       je        short M01_L48
       mov       esi,[rcx+rbx*2]
       test      esi,0FF80FF80
       jne       short M01_L49
       lea       rdi,[r8+rbx]
       mov       [rdi],sil
       shr       esi,10
       mov       [rdi+1],sil
       add       rbx,2
M01_L48:
       test      al,1
       je        near ptr M01_L02
       movzx     eax,word ptr [rcx+rbx*2]
       cmp       eax,7F
       ja        near ptr M01_L02
       jmp       short M01_L52
M01_L49:
       mov       eax,esi
       jmp       near ptr M01_L01
M01_L50:
       mov       rsi,rdi
       jmp       near ptr M01_L00
M01_L51:
       lea       rdi,[r8+rbx]
       mov       [rdi],al
       shr       eax,10
       mov       [rdi+1],al
       shr       rsi,20
       mov       eax,esi
       add       rbx,2
       jmp       near ptr M01_L01
M01_L52:
       mov       [r8+rbx],al
       inc       rbx
       jmp       near ptr M01_L02
M01_L53:
       mov       [r10],rcx
       mov       [r11],r8
       xor       eax,eax
       vzeroupper
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M01_L54:
       cmp       r9d,2
       jl        near ptr M01_L18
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
       jle       short M01_L55
       jmp       short M01_L56
M01_L55:
       mov       rsi,rbx
M01_L56:
       mov       ebx,esi
       shr       ebx,3
       xor       edi,edi
       jmp       short M01_L58
M01_L57:
       vmovups   xmm0,[rcx]
       vptest    xmm0,xmmword ptr [7FFF566AB640]
       jne       short M01_L59
       vpackuswb xmm0,xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       add       rcx,10
       add       r8,8
       inc       edi
M01_L58:
       cmp       edi,ebx
       jb        short M01_L57
       lea       ebx,[rdi*8]
       sub       r9d,ebx
       test      sil,4
       je        near ptr M01_L09
       mov       rbx,[rcx]
       mov       rsi,0FF80FF80FF80FF80
       test      rsi,rbx
       jne       short M01_L60
       jmp       near ptr M01_L65
M01_L59:
       shl       edi,3
       sub       r9d,edi
       vmovq     rbx,xmm0
       mov       rsi,0FF80FF80FF80FF80
       test      rsi,rbx
       jne       short M01_L60
       vpackuswb xmm1,xmm0,xmm0
       vmovd     dword ptr [r8],xmm1
       add       rcx,8
       add       r8,4
       add       r9d,0FFFFFFFC
       vpextrq   rbx,xmm0,1
M01_L60:
       mov       esi,ebx
       test      esi,0FF80FF80
       jne       short M01_L62
       mov       edi,esi
       shr       edi,8
       or        edi,esi
       mov       [r8],di
       add       rcx,4
       add       r8,2
       add       r9d,0FFFFFFFE
       shr       rbx,20
       mov       esi,ebx
       mov       ebx,esi
       jmp       near ptr M01_L05
M01_L61:
       add       rcx,2
       add       r8,2
       add       r9d,0FFFFFFFE
       cmp       rcx,rax
       ja        near ptr M01_L13
       mov       ebx,[rcx]
       jmp       near ptr M01_L11
M01_L62:
       mov       ebx,esi
       jmp       near ptr M01_L05
M01_L63:
       mov       ebx,[rcx]
       test      ebx,0F800
       jne       near ptr M01_L11
       jmp       near ptr M01_L04
M01_L64:
       cmp       rcx,rax
       ja        near ptr M01_L13
       mov       ebx,[rcx]
       jmp       near ptr M01_L05
M01_L65:
       vmovq     xmm0,rbx
       vpackuswb xmm0,xmm0,xmm0
       vmovd     dword ptr [r8],xmm0
       add       rcx,8
       jmp       short M01_L67
M01_L66:
       lea       esi,[rbx+23FF2800]
       test      esi,0FC00FC00
       jne       short M01_L68
       cmp       r9d,4
       jl        near ptr M01_L21
       add       ebx,40
       mov       esi,ebx
       and       esi,3
       shl       esi,14
       or        esi,808080F0
       mov       edi,ebx
       and       edi,3F0700
       bswap     edi
       rol       edi,10
       or        esi,edi
       mov       edi,ebx
       shr       edi,6
       and       edi,0F0000
       or        esi,edi
       and       ebx,0FC
       shl       ebx,6
       or        ebx,esi
       mov       [r8],ebx
       add       rcx,4
M01_L67:
       add       r8,4
       add       r9d,0FFFFFFFC
       jmp       near ptr M01_L09
M01_L68:
       mov       eax,3
       jmp       near ptr M01_L16
M01_L69:
       movzx     eax,word ptr [rcx]
       jmp       near ptr M01_L19
; Total bytes of code 2228
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.ScopedCStringBenchmarks.Baseline_Marshal_Utf16()
;         IntPtr ptr = Marshal.StringToHGlobalUni(_str);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             return (int)ptr;
;             ^^^^^^^^^^^^^^^^
;     }
;     ^
;             Marshal.FreeHGlobal(ptr);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^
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
       lea       rcx,[rbp-70]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rsi,rax
       mov       rdx,rsp
       mov       [rbp-58],rdx
       mov       rdx,rbp
       mov       [rbp-48],rdx
       mov       rbx,[rbx+8]
       mov       [rbp-78],rbx
       test      rbx,rbx
       je        near ptr M00_L04
       mov       edi,[rbx+8]
       lea       edx,[rdi*2+2]
       cmp       edi,edx
       jg        near ptr M00_L05
       movsxd    rdx,edx
       xor       ecx,ecx
       mov       rax,7FFF567AD9F8
       mov       [rbp-60],rax
       lea       rax,[M00_L00]
       mov       [rbp-50],rax
       lea       rax,[rbp-70]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FF892AC7C40
       call      rax
M00_L00:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFFB65A3A90],0
       je        short M00_L01
       call      qword ptr [7FFFB6592648]; CORINFO_HELP_STOP_FOR_GC
M00_L01:
       mov       r8,[rbp-68]
       mov       [rsi+8],r8
       mov       rbx,rax
       test      rbx,rbx
       je        short M00_L06
       mov       rcx,rbx
       mov       r8d,edi
       add       r8,r8
       mov       rdx,[rbp-78]
       add       rdx,0C
       call      qword ptr [7FFF56635818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,edi
       mov       word ptr [rbx+rcx*2],0
M00_L02:
       mov       esi,ebx
       test      rbx,0FFFFFFFFFFFF0000
       je        short M00_L03
       mov       rcx,rbx
       call      00007FFF566280A8
M00_L03:
       mov       eax,esi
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
M00_L04:
       xor       ebx,ebx
       jmp       short M00_L02
M00_L05:
       mov       ecx,11
       call      qword ptr [7FFF5663F348]
       int       3
M00_L06:
       mov       rcx,offset MT_System.OutOfMemoryException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rcx,rbx
       call      qword ptr [7FFF56A25F50]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 301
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
       jmp       qword ptr [7FFF566366E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 311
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
       call      qword ptr [7FFFB60B9030]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rcx,[rbp-0A8]
       mov       rdx,[rbp-0B0]
       mov       r8,[rbp-0B8]
       call      qword ptr [rax]
       lea       rcx,[rbp-0A0]
       call      qword ptr [7FFFB60B9038]; CORINFO_HELP_JIT_PINVOKE_END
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
       call      qword ptr [7FFFB60BEC68]
       mov       rsi,rax
       mov       rcx,rax
       call      qword ptr [7FFFB60B9058]; Precode of System.RuntimeTypeHandle.GetRuntimeTypeFromHandle(IntPtr)
       mov       rdx,rax
       mov       rcx,rbx
       mov       r8d,1
       call      qword ptr [7FFFB60CA5E8]
       mov       r8,rax
       test      r8,r8
       je        short M03_L00
       mov       rcx,rsi
       cmp       [r8],rcx
       je        short M03_L00
       mov       rdx,rax
       call      qword ptr [7FFFB60B9090]; Precode of System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       mov       r8,rax
M03_L00:
       mov       rax,r8
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 88
```

