## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.Utf8CharEnumeratorBenchmarks.Foreach_Utf8StringView_RuneEnumerator()
;         var view = ReadOnlyUtf8StringView.FromUtf8Span(_utf8Bytes);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         int sum = 0;
;         ^^^^^^^^^^^^
;         foreach (Rune r in view.EnumerateRunes())
;                            ^^^^^^^^^^^^^^^^^^^^^
;             sum += r.Value;
;             ^^^^^^^^^^^^^^^
;         return sum;
;         ^^^^^^^^^^^
       sub       rsp,28
       mov       rax,[rcx+8]
       test      rax,rax
       je        short M00_L04
       lea       rcx,[rax+10]
       mov       eax,[rax+8]
M00_L00:
       xor       edx,edx
M00_L01:
       test      eax,eax
       je        short M00_L03
       movzx     r8d,byte ptr [rcx]
       cmp       r8d,7F
       ja        short M00_L05
       mov       r10d,1
M00_L02:
       cmp       r10d,eax
       ja        near ptr M00_L09
       mov       r9d,r10d
       add       rcx,r9
       sub       eax,r10d
       add       edx,r8d
       jmp       short M00_L01
M00_L03:
       mov       eax,edx
       add       rsp,28
       ret
M00_L04:
       xor       ecx,ecx
       xor       eax,eax
       jmp       short M00_L00
M00_L05:
       mov       r10d,1
       lea       r9d,[r8-0C2]
       cmp       r9d,32
       ja        near ptr M00_L08
       add       r8d,0FFFFFF3E
       shl       r8d,6
       cmp       eax,1
       jle       near ptr M00_L07
       movzx     r9d,byte ptr [rcx+1]
       movsx     r9,r9b
       cmp       r9d,0FFFFFFC0
       jge       near ptr M00_L08
       lea       r8d,[r8+r9+100]
       cmp       r8d,800
       jb        near ptr M00_L06
       lea       r9d,[r8-820]
       cmp       r9d,4EF
       ja        near ptr M00_L08
       lea       r9d,[r8-0B60]
       cmp       r9d,1F
       jbe       short M00_L08
       lea       r9d,[r8-0C00]
       cmp       r9d,0F
       jbe       short M00_L08
       mov       r10d,2
       cmp       eax,2
       jle       short M00_L07
       movzx     r9d,byte ptr [rcx+2]
       movsx     r9,r9b
       cmp       r9d,0FFFFFFC0
       jge       short M00_L08
       shl       r8d,6
       lea       r8d,[r8+r9-1FF80]
       cmp       r8d,0FFFF
       jbe       short M00_L06
       mov       r10d,3
       cmp       eax,3
       jle       short M00_L07
       movzx     r9d,byte ptr [rcx+3]
       movsx     r9,r9b
       cmp       r9d,0FFFFFFC0
       jge       short M00_L08
       shl       r8d,6
       lea       r8d,[r8+r9-3FFF80]
M00_L06:
       inc       r10d
       jmp       near ptr M00_L02
M00_L07:
       mov       r8d,0FFFD
       jmp       near ptr M00_L02
M00_L08:
       jmp       short M00_L07
M00_L09:
       call      qword ptr [7FFF584D7D50]
       int       3
; Total bytes of code 320
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.Utf8CharEnumeratorBenchmarks.Foreach_Utf8StringView_CharEnumerator()
;         var view = ReadOnlyUtf8StringView.FromUtf8Span(_utf8Bytes);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         int sum = 0;
;         ^^^^^^^^^^^^
;         foreach (char c in view.EnumerateChars())
;                            ^^^^^^^^^^^^^^^^^^^^^
;             sum += c;
;             ^^^^^^^^^
;         return sum;
;         ^^^^^^^^^^^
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
       mov       rdx,[rcx+8]
       test      rdx,rdx
       je        short M00_L06
       lea       rbx,[rdx+10]
       mov       esi,[rdx+8]
M00_L00:
       xor       edi,edi
       xor       ebp,ebp
       xor       r14d,r14d
M00_L01:
       xor       edx,edx
       mov       [rsp+40],edx
       test      r14d,r14d
       jne       short M00_L07
       test      esi,esi
       je        short M00_L05
       movzx     edx,byte ptr [rbx]
       cmp       edx,7F
       ja        short M00_L08
       mov       r8d,1
M00_L02:
       mov       ecx,edx
M00_L03:
       cmp       r8d,esi
       ja        near ptr M00_L13
       mov       edx,r8d
       add       rbx,rdx
       sub       esi,r8d
       cmp       ecx,0FFFF
       ja        near ptr M00_L12
       movzx     r15d,cx
M00_L04:
       add       edi,r15d
       jmp       short M00_L01
M00_L05:
       mov       eax,edi
       add       rsp,48
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M00_L06:
       xor       ebx,ebx
       xor       esi,esi
       jmp       short M00_L00
M00_L07:
       mov       r15d,ebp
       xor       r14d,r14d
       jmp       short M00_L04
M00_L08:
       mov       r8d,1
       lea       ecx,[rdx-0C2]
       cmp       ecx,32
       ja        near ptr M00_L11
       add       edx,0FFFFFF3E
       shl       edx,6
       cmp       esi,1
       jle       near ptr M00_L10
       movzx     ecx,byte ptr [rbx+1]
       movsx     rcx,cl
       cmp       ecx,0FFFFFFC0
       jge       near ptr M00_L11
       lea       edx,[rdx+rcx+100]
       cmp       edx,800
       jb        short M00_L09
       lea       ecx,[rdx-820]
       cmp       ecx,4EF
       ja        short M00_L11
       lea       ecx,[rdx-0B60]
       cmp       ecx,1F
       jbe       short M00_L11
       lea       ecx,[rdx-0C00]
       cmp       ecx,0F
       jbe       short M00_L11
       mov       r8d,2
       cmp       esi,2
       jle       short M00_L10
       movzx     ecx,byte ptr [rbx+2]
       movsx     rcx,cl
       cmp       ecx,0FFFFFFC0
       jge       short M00_L11
       shl       edx,6
       lea       edx,[rdx+rcx-1FF80]
       cmp       edx,0FFFF
       jbe       short M00_L09
       mov       r8d,3
       cmp       esi,3
       jle       short M00_L10
       movzx     ecx,byte ptr [rbx+3]
       movsx     rcx,cl
       cmp       ecx,0FFFFFFC0
       jge       short M00_L11
       shl       edx,6
       lea       edx,[rdx+rcx-3FFF80]
M00_L09:
       inc       r8d
       jmp       near ptr M00_L02
M00_L10:
       mov       ecx,0FFFD
       jmp       near ptr M00_L03
M00_L11:
       jmp       short M00_L10
M00_L12:
       xor       edx,edx
       mov       [rsp+40],edx
       mov       word ptr [rsp+40],0
       mov       word ptr [rsp+42],0
       lea       rdx,[rsp+40]
       mov       [rsp+28],rdx
       mov       dword ptr [rsp+30],2
       lea       rdx,[rsp+28]
       lea       r8,[rsp+38]
       call      qword ptr [7FFF586C6040]
       test      eax,eax
       je        short M00_L14
       movzx     r15d,word ptr [rsp+40]
       movzx     ebp,word ptr [rsp+42]
       mov       r14d,1
       jmp       near ptr M00_L04
M00_L13:
       call      qword ptr [7FFF584A7D50]
       int       3
M00_L14:
       call      qword ptr [7FFF586C6058]
       int       3
; Total bytes of code 453
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.Utf8CharEnumeratorBenchmarks.Baseline_ArrayPool_EncodingGetChars()
;         int maxChars = Encoding.UTF8.GetMaxCharCount(_utf8Bytes.Length);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         char[] rented = ArrayPool<char>.Shared.Rent(maxChars);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             int charCount = Encoding.UTF8.GetChars(_utf8Bytes, 0, _utf8Bytes.Length, rented, 0);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             int sum = 0;
;             ^^^^^^^^^^^^
;             for (int i = 0; i < charCount; i++)
;                  ^^^^^^^^^
;                 sum += rented[i];
;                 ^^^^^^^^^^^^^^^^^
;             return sum;
;             ^^^^^^^^^^^
;     }
;     ^
;             ArrayPool<char>.Shared.Return(rented);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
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
       sub       rsp,0B8
       lea       rbp,[rsp+0F0]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-70],ymm4
       vmovdqa   xmmword ptr [rbp-50],xmm4
       xor       eax,eax
       mov       [rbp-40],rax
       mov       rbx,rcx
       mov       rcx,1BBE1800108
       mov       rsi,[rcx]
       mov       rcx,[rbx+8]
       mov       ecx,[rcx+8]
       cmp       ecx,7FFFFFFE
       ja        near ptr M00_L15
       inc       ecx
       mov       edi,ecx
       mov       rcx,1BBE18002B0
       mov       r14,[rcx]
       mov       r15,r14
       mov       rcx,1BBE18002B8
       mov       r13,[rcx]
       lea       ecx,[rdi-1]
       or        ecx,0F
       xor       r12d,r12d
       lzcnt     r12d,ecx
       xor       r12d,1F
       add       r12d,0FFFFFFFD
       mov       rcx,gs:[58]
       mov       rcx,[rcx+48]
       cmp       dword ptr [rcx+238],3
       jle       near ptr M00_L16
       mov       rcx,[rcx+240]
       mov       rax,[rcx+18]
       test      rax,rax
       je        near ptr M00_L16
M00_L00:
       mov       rcx,[rax+10]
       test      rcx,rcx
       je        near ptr M00_L18
       mov       eax,[rcx+8]
       cmp       eax,r12d
       jbe       near ptr M00_L18
       mov       eax,r12d
       shl       rax,4
       mov       rdx,[rcx+rax+10]
       test      rdx,rdx
       je        near ptr M00_L18
       xor       r8d,r8d
       mov       [rcx+rax+10],r8
       cmp       byte ptr [r13+9D],0
       jne       near ptr M00_L17
M00_L01:
       mov       [rbp-88],rdx
       mov       rcx,[rbx+8]
       mov       rbx,rcx
       mov       edi,[rcx+8]
       test      rdx,rdx
       je        near ptr M00_L08
       mov       ecx,[rbx+8]
       cmp       ecx,edi
       jl        near ptr M00_L09
       mov       r14d,[rdx+8]
       mov       [rbp-58],rbx
       test      ecx,ecx
       je        near ptr M00_L10
       add       rbx,10
M00_L02:
       mov       [rbp-60],rdx
       test      r14d,r14d
       je        near ptr M00_L11
       add       rdx,10
       mov       r15,rdx
M00_L03:
       mov       r13d,r14d
       lea       rcx,[rbp-68]
       mov       [rsp+20],rcx
       lea       rcx,[rbp-70]
       mov       [rsp+28],rcx
       mov       rcx,rbx
       mov       edx,edi
       mov       r8,r15
       mov       r9d,r13d
       call      qword ptr [7FFF584B4E70]; System.Text.Unicode.Utf8Utility.TranscodeToUtf16(Byte*, Int32, Char*, Int32, Byte* ByRef, Char* ByRef)
       mov       ecx,[rbp-68]
       sub       ecx,ebx
       mov       rax,[rbp-70]
       sub       rax,r15
       mov       r10,rax
       shr       r10,3F
       add       rax,r10
       sar       rax,1
       cmp       ecx,edi
       jne       near ptr M00_L12
M00_L04:
       xor       ecx,ecx
       mov       [rbp-58],rcx
       mov       [rbp-60],rcx
       xor       ecx,ecx
       xor       edx,edx
       test      eax,eax
       jle       short M00_L06
       cmp       r14d,eax
       jl        short M00_L07
       mov       r8,[rbp-88]
       lea       rdx,[r8+10]
M00_L05:
       movzx     r10d,word ptr [rdx]
       add       ecx,r10d
       add       rdx,2
       dec       eax
       jne       short M00_L05
M00_L06:
       mov       r8,[rbp-88]
       mov       [rbp-3C],ecx
       jmp       near ptr M00_L14
M00_L07:
       cmp       edx,r14d
       jae       short M00_L13
       mov       r10d,edx
       mov       r8,[rbp-88]
       movzx     r10d,word ptr [r8+r10*2+10]
       add       r10d,ecx
       mov       ecx,r10d
       inc       edx
       cmp       edx,eax
       jl        short M00_L07
       jmp       short M00_L06
M00_L08:
       mov       ecx,0E
       mov       edx,31
       call      qword ptr [7FFF586D5F08]
       int       3
M00_L09:
       mov       ecx,0A
       mov       edx,3
       call      qword ptr [7FFF58645890]
       int       3
M00_L10:
       xor       ebx,ebx
       jmp       near ptr M00_L02
M00_L11:
       xor       r15d,r15d
       jmp       near ptr M00_L03
M00_L12:
       mov       [rsp+20],r13d
       mov       [rsp+28],ecx
       mov       [rsp+30],eax
       mov       dword ptr [rsp+38],1
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r8d,edi
       mov       r9,r15
       call      qword ptr [7FFF586D5F20]
       jmp       near ptr M00_L04
M00_L13:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L14:
       call      M00_L38
       nop
       mov       eax,[rbp-3C]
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
M00_L15:
       call      qword ptr [7FFF586D68F8]
       int       3
M00_L16:
       mov       ecx,3
       call      qword ptr [7FFF586D67D8]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       near ptr M00_L00
M00_L17:
       mov       [rbp-90],rdx
       mov       rcx,rdx
       call      qword ptr [7FFF586D68B0]
       mov       r15d,eax
       mov       rdi,[rbp-90]
       mov       eax,[rdi+8]
       mov       [rbp-4C],eax
       mov       rcx,r14
       call      qword ptr [7FFF586D68B0]
       mov       r9d,eax
       mov       [rsp+20],r12d
       mov       edx,r15d
       mov       r8d,[rbp-4C]
       mov       rcx,r13
       call      qword ptr [7FFF586D6A48]
       mov       rdx,rdi
       jmp       near ptr M00_L01
M00_L18:
       mov       rcx,[r15+10]
       cmp       [rcx+8],r12d
       jbe       near ptr M00_L31
       mov       eax,r12d
       mov       rcx,[rcx+rax*8+10]
       test      rcx,rcx
       je        near ptr M00_L30
       mov       rdi,[rcx+8]
       mov       rcx,offset MT_System.Threading.ProcessorIdCache
       call      qword ptr [7FFF582E5740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       cmp       byte ptr [7FFF5822B0FC],0
       je        short M00_L19
       call      qword ptr [7FFF586D6838]
       mov       r14d,eax
       jmp       short M00_L21
M00_L19:
       mov       ecx,5
       call      qword ptr [7FFF586D6850]
       mov       r14d,[rax+10]
       mov       ecx,5
       call      qword ptr [7FFF586D6850]
       lea       ecx,[r14-1]
       mov       [rax+10],ecx
       movzx     eax,r14w
       test      eax,eax
       jne       short M00_L20
       call      qword ptr [7FFF586D6868]
       mov       r14d,eax
       jmp       short M00_L21
M00_L20:
       sar       r14d,10
M00_L21:
       mov       rcx,offset MT_System.Buffers.SharedArrayPoolStatics
       call      qword ptr [7FFF582E5740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       eax,r14d
       xor       edx,edx
       div       dword ptr [7FFF5822B0F0]
       mov       r14d,edx
       xor       eax,eax
       jmp       near ptr M00_L25
M00_L22:
       cmp       r14d,[rdi+8]
       jae       near ptr M00_L36
       mov       ecx,r14d
       mov       rdx,[rdi+rcx*8+10]
       mov       [rbp-0A0],rdx
       cmp       [rdx],dl
       xor       r8d,r8d
       mov       [rbp-98],r8
       mov       rcx,rdx
       call      qword ptr [7FFF585BF9D8]; System.Threading.Monitor.Enter(System.Object)
       mov       rdx,[rbp-0A0]
       mov       rcx,[rdx+8]
       mov       eax,[rdx+10]
       dec       eax
       cmp       [rcx+8],eax
       jbe       short M00_L23
       mov       r8d,eax
       mov       r8,[rcx+r8*8+10]
       mov       [rbp-98],r8
       mov       r10d,eax
       xor       r9d,r9d
       mov       [rcx+r10*8+10],r9
       mov       [rdx+10],eax
M00_L23:
       mov       rcx,rdx
       call      qword ptr [7FFF582E6820]; System.Threading.Monitor.Exit(System.Object)
       mov       rcx,[rbp-98]
       test      rcx,rcx
       jne       short M00_L26
       inc       r14d
       cmp       [rdi+8],r14d
       jne       short M00_L24
       xor       r14d,r14d
M00_L24:
       mov       eax,[rbp-50]
       inc       eax
M00_L25:
       mov       [rbp-50],eax
       cmp       [rdi+8],eax
       jg        near ptr M00_L22
       jmp       short M00_L27
M00_L26:
       mov       rdi,rcx
       jmp       short M00_L28
M00_L27:
       xor       edi,edi
M00_L28:
       test      rdi,rdi
       je        short M00_L30
       cmp       byte ptr [r13+9D],0
       je        short M00_L29
       mov       rcx,rdi
       call      qword ptr [7FFF586D68B0]
       mov       r14d,eax
       mov       eax,[rdi+8]
       mov       [rbp-48],eax
       mov       rcx,r15
       call      qword ptr [7FFF586D68B0]
       mov       r9d,eax
       mov       [rsp+20],r12d
       mov       edx,r14d
       mov       r8d,[rbp-48]
       mov       rcx,r13
       call      qword ptr [7FFF586D6A48]
       mov       rdx,rdi
       jmp       near ptr M00_L01
M00_L29:
       mov       rdx,rdi
       jmp       near ptr M00_L01
M00_L30:
       mov       ecx,10
       shlx      edi,ecx,r12d
       jmp       short M00_L33
M00_L31:
       test      edi,edi
       jne       short M00_L32
       mov       rcx,offset MT_System.Array+EmptyArray<System.Char>
       call      qword ptr [7FFF582E5728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,1BBE1801348
       mov       rdx,[rcx]
       jmp       near ptr M00_L01
M00_L32:
       mov       ecx,edi
       mov       rdx,1BBA41B1AF8
       call      qword ptr [7FFF585BC510]; System.ArgumentOutOfRangeException.ThrowIfNegative[[System.Int32, System.Private.CoreLib]](Int32, System.String)
M00_L33:
       cmp       edi,400
       jge       short M00_L34
       movsxd    rdx,edi
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rdi,rax
       jmp       short M00_L35
M00_L34:
       mov       ecx,edi
       xor       edx,edx
       call      qword ptr [7FFF586D6A00]
       mov       rdi,rax
M00_L35:
       cmp       byte ptr [r13+9D],0
       je        near ptr M00_L37
       cmp       [rdi],dil
       mov       rcx,rdi
       call      qword ptr [7FFF586D68B0]
       mov       r14d,eax
       mov       eax,[rdi+8]
       mov       [rbp-40],eax
       mov       rcx,r15
       call      qword ptr [7FFF586D68B0]
       mov       r9d,eax
       mov       dword ptr [rsp+20],0FFFFFFFF
       mov       edx,r14d
       mov       r8d,[rbp-40]
       mov       rcx,r13
       call      qword ptr [7FFF586D6A48]
       mov       eax,[rdi+8]
       mov       [rbp-44],eax
       mov       rcx,r15
       call      qword ptr [7FFF586D68B0]
       mov       r9d,eax
       mov       rcx,[r15+10]
       mov       edx,1
       mov       r8d,2
       cmp       [rcx+8],r12d
       cmovg     edx,r8d
       mov       dword ptr [rsp+20],0FFFFFFFF
       mov       [rsp+28],edx
       mov       rcx,r13
       mov       edx,r14d
       mov       r8d,[rbp-44]
       call      qword ptr [7FFF586D6A60]
       mov       rdx,rdi
       jmp       near ptr M00_L01
M00_L36:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L37:
       mov       rdx,rdi
       jmp       near ptr M00_L01
M00_L38:
       sub       rsp,48
       mov       rcx,1BBE18002B0
       mov       rbx,[rcx]
       cmp       qword ptr [rbp-88],0
       jne       short M00_L39
       mov       ecx,2
       call      qword ptr [7FFF582EFD38]
       int       3
M00_L39:
       mov       r8,[rbp-88]
       mov       r14d,[r8+8]
       lea       ecx,[r14-1]
       or        ecx,0F
       xor       esi,esi
       lzcnt     esi,ecx
       xor       esi,1F
       add       esi,0FFFFFFFD
       mov       rcx,gs:[58]
       mov       rcx,[rcx+48]
       cmp       dword ptr [rcx+238],3
       jle       short M00_L40
       mov       r8,[rbp-88]
       mov       rcx,[rcx+240]
       mov       rax,[rcx+18]
       test      rax,rax
       jne       short M00_L41
M00_L40:
       mov       ecx,3
       call      qword ptr [7FFF586D67D8]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       mov       r8,[rbp-88]
M00_L41:
       mov       rax,[rax+10]
       test      rax,rax
       jne       short M00_L42
       mov       rcx,rbx
       call      qword ptr [7FFF584B5EF0]; System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].InitializeTlsBucketsAndTrimming()
       mov       r8,[rbp-88]
M00_L42:
       xor       edi,edi
       mov       r15d,1
       mov       ecx,[rax+8]
       cmp       ecx,esi
       jbe       near ptr M00_L57
       mov       edi,1
       mov       ecx,10
       shlx      ecx,ecx,esi
       cmp       r14d,ecx
       je        short M00_L43
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       call      qword ptr [7FFF586D6808]
       mov       rbx,rax
       mov       ecx,29B
       mov       rdx,7FFF58224000
       call      qword ptr [7FFF582EF210]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,r14
       call      qword ptr [7FFF585B7EE8]
       mov       rcx,r14
       call      CORINFO_HELP_THROW
       int       3
M00_L43:
       mov       ecx,esi
       shl       rcx,4
       lea       r13,[rax+rcx+10]
       mov       r12,[r13]
       mov       rcx,r13
       mov       rdx,r8
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       [r13+8],ecx
       test      r12,r12
       je        near ptr M00_L57
       mov       rcx,[rbx+10]
       cmp       esi,[rcx+8]
       jae       near ptr M00_L60
       mov       edx,esi
       mov       rax,[rcx+rdx*8+10]
       test      rax,rax
       jne       short M00_L44
       mov       rcx,rbx
       mov       edx,esi
       call      qword ptr [7FFF586D6820]
M00_L44:
       mov       r15,[rax+8]
       mov       rcx,offset MT_System.Threading.ProcessorIdCache
       call      qword ptr [7FFF582E5740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       cmp       byte ptr [7FFF5822B0FC],0
       je        short M00_L45
       call      qword ptr [7FFF586D6838]
       mov       r13d,eax
       jmp       short M00_L47
M00_L45:
       mov       ecx,5
       call      qword ptr [7FFF586D6850]
       mov       r13d,[rax+10]
       mov       ecx,5
       call      qword ptr [7FFF586D6850]
       lea       ecx,[r13-1]
       mov       [rax+10],ecx
       movzx     eax,r13w
       test      eax,eax
       jne       short M00_L46
       call      qword ptr [7FFF586D6868]
       mov       r13d,eax
       jmp       short M00_L47
M00_L46:
       sar       r13d,10
M00_L47:
       mov       rcx,offset MT_System.Buffers.SharedArrayPoolStatics
       call      qword ptr [7FFF582E5740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       eax,r13d
       xor       edx,edx
       div       dword ptr [7FFF5822B0F0]
       mov       r13d,edx
       xor       eax,eax
       jmp       near ptr M00_L54
M00_L48:
       cmp       r13d,[r15+8]
       jae       near ptr M00_L60
       mov       ecx,r13d
       mov       rdx,[r15+rcx*8+10]
       mov       [rbp-0A8],rdx
       cmp       [rdx],dl
       xor       r8d,r8d
       mov       [rbp-7C],r8d
       mov       rcx,rdx
       call      qword ptr [7FFF585BF9D8]; System.Threading.Monitor.Enter(System.Object)
       mov       rax,[rbp-0A8]
       mov       rcx,[rax+8]
       mov       r8d,[rax+10]
       mov       [rbp-80],r8d
       cmp       [rcx+8],r8d
       jbe       short M00_L50
       test      r8d,r8d
       jne       short M00_L51
       xor       edx,edx
       mov       [rax+14],edx
M00_L49:
       mov       edx,r8d
       lea       rcx,[rcx+rdx*8+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rbp-80]
       inc       ecx
       mov       rax,[rbp-0A8]
       mov       [rax+10],ecx
       mov       dword ptr [rbp-7C],1
M00_L50:
       mov       rcx,rax
       call      qword ptr [7FFF582E6820]; System.Threading.Monitor.Exit(System.Object)
       cmp       dword ptr [rbp-7C],0
       je        short M00_L52
       jmp       short M00_L55
M00_L51:
       jmp       short M00_L49
M00_L52:
       inc       r13d
       cmp       [r15+8],r13d
       jne       short M00_L53
       xor       r13d,r13d
M00_L53:
       mov       eax,[rbp-78]
       inc       eax
M00_L54:
       mov       [rbp-78],eax
       cmp       [r15+8],eax
       jg        near ptr M00_L48
       jmp       short M00_L56
M00_L55:
       mov       r15d,1
       jmp       short M00_L57
M00_L56:
       xor       r15d,r15d
M00_L57:
       mov       r8,[rbp-88]
       mov       rcx,1BBE18002B8
       mov       r13,[rcx]
       cmp       byte ptr [r13+9D],0
       je        near ptr M00_L61
       test      r14d,r14d
       je        near ptr M00_L61
       mov       rcx,r8
       call      qword ptr [7FFF586D68B0]
       mov       r12d,eax
       mov       [rbp-74],r14d
       mov       rcx,rbx
       call      qword ptr [7FFF586D68B0]
       mov       [rsp+20],eax
       mov       rcx,r13
       mov       r8d,r12d
       mov       r9d,[rbp-74]
       mov       edx,3
       call      qword ptr [7FFF586D68C8]
       test      r15d,edi
       jne       short M00_L61
       mov       rcx,[rbp-88]
       call      qword ptr [7FFF586D68B0]
       mov       r15d,eax
       mov       rcx,rbx
       call      qword ptr [7FFF586D68B0]
       mov       r9d,eax
       test      edi,edi
       jne       short M00_L58
       mov       ecx,0FFFFFFFF
       mov       edx,1
       jmp       short M00_L59
M00_L58:
       mov       ecx,esi
       xor       edx,edx
M00_L59:
       mov       [rsp+20],ecx
       mov       [rsp+28],edx
       mov       rcx,r13
       mov       edx,r15d
       mov       r8d,r14d
       call      qword ptr [7FFF586D68E0]
       jmp       short M00_L61
M00_L60:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L61:
       add       rsp,48
       ret
; Total bytes of code 2235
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
       jb        near ptr M01_L02
       cmp       rax,40
       jb        near ptr M01_L08
       lea       rsi,[rax-40]
       vmovups   zmm0,[rcx]
       vbroadcastss zmm1,dword ptr [7FFF5835C8A0]
       vptestmd  k1,zmm0,zmm1
       kortestw  k1,k1
       jne       near ptr M01_L02
       vmovaps   zmm2,zmm0
       vpmovzxbw zmm2,ymm2
       vextracti32x8 ymm0,zmm0,1
       vpmovzxbw zmm0,ymm0
       vmovups   [r8],zmm2
       vmovups   [r8+40],zmm0
       lea       rdi,[r8+80]
       test      dil,1
       jne       near ptr M01_L04
       and       rdi,0FFFFFFFFFFFFFFC0
       mov       rbx,rdi
       sub       rbx,r8
       shr       rbx,1
M01_L00:
       cmp       rbx,rsi
       ja        short M01_L02
M01_L01:
       vmovups   zmm0,[rcx+rbx]
       vptestmd  k1,zmm0,zmm1
       kortestw  k1,k1
       jne       short M01_L02
       vmovaps   zmm2,zmm0
       vpmovzxbw zmm2,ymm2
       vextracti32x8 ymm0,zmm0,1
       vpmovzxbw zmm0,ymm0
       vmovups   [rdi],zmm2
       vmovups   [rdi+40],zmm0
       add       rbx,40
       add       rdi,80
       cmp       rbx,rsi
       jbe       short M01_L01
M01_L02:
       sub       rax,rbx
       cmp       rax,4
       jb        short M01_L05
       lea       rsi,[rbx+rax-4]
       mov       edi,[rcx+rbx]
       test      edi,80808080
       jne       near ptr M01_L18
M01_L03:
       lea       rbp,[r8+rbx*2]
       vmovd     xmm0,edi
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [rbp],xmm0
       add       rbx,4
       cmp       rbx,rsi
       ja        short M01_L05
       mov       edi,[rcx+rbx]
       test      edi,80808080
       jne       near ptr M01_L18
       jmp       short M01_L03
M01_L04:
       mov       ebx,40
       jmp       near ptr M01_L00
M01_L05:
       test      al,2
       jne       near ptr M01_L16
M01_L06:
       test      al,1
       jne       near ptr M01_L17
M01_L07:
       add       rcx,rbx
       lea       r8,[r8+rbx*2]
       cmp       ebx,edx
       jne       near ptr M01_L19
       mov       [r10],rcx
       mov       [r11],r8
       xor       eax,eax
       vzeroupper
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M01_L08:
       cmp       rax,20
       jb        near ptr M01_L12
       lea       rsi,[rax-20]
       vmovups   ymm0,[rcx]
       vptest    ymm0,ymmword ptr [7FFF5835C8C0]
       jne       near ptr M01_L02
       vmovaps   ymm1,ymm0
       vpmovzxbw ymm1,xmm1
       vextracti128 xmm0,ymm0,1
       vpmovzxbw ymm0,xmm0
       vmovups   [r8],ymm1
       vmovups   [r8+20],ymm0
       lea       rdi,[r8+40]
       test      dil,1
       jne       short M01_L09
       and       rdi,0FFFFFFFFFFFFFFE0
       mov       rbx,rdi
       sub       rbx,r8
       shr       rbx,1
       jmp       short M01_L11
M01_L09:
       mov       ebx,20
       cmp       rbx,rsi
       ja        near ptr M01_L02
M01_L10:
       vmovups   ymm0,[rcx+rbx]
       vptest    ymm0,ymmword ptr [7FFF5835C8C0]
       jne       near ptr M01_L02
       vmovaps   ymm1,ymm0
       vpmovzxbw ymm1,xmm1
       vextracti128 xmm0,ymm0,1
       vpmovzxbw ymm0,xmm0
       vmovups   [rdi],ymm1
       vmovups   [rdi+20],ymm0
       add       rbx,20
       add       rdi,40
M01_L11:
       cmp       rbx,rsi
       jbe       short M01_L10
       jmp       near ptr M01_L02
M01_L12:
       lea       rsi,[rax-10]
       vmovups   xmm0,[rcx]
       vptest    xmm0,xmmword ptr [7FFF5835C8C0]
       jne       near ptr M01_L02
       vpmovzxbw xmm1,xmm0
       vpsrldq   xmm0,xmm0,8
       vpmovzxbw xmm0,xmm0
       vmovups   [r8],xmm1
       vmovups   [r8+10],xmm0
       lea       rdi,[r8+20]
       test      dil,1
       jne       short M01_L13
       and       rdi,0FFFFFFFFFFFFFFF0
       mov       rbx,rdi
       sub       rbx,r8
       shr       rbx,1
       jmp       short M01_L15
M01_L13:
       mov       ebx,10
       cmp       rbx,rsi
       ja        near ptr M01_L02
M01_L14:
       vmovups   xmm0,[rcx+rbx]
       vptest    xmm0,xmmword ptr [7FFF5835C8C0]
       jne       near ptr M01_L02
       vpmovzxbw xmm1,xmm0
       vpsrldq   xmm0,xmm0,8
       vpmovzxbw xmm0,xmm0
       vmovups   [rdi],xmm1
       vmovups   [rdi+10],xmm0
       add       rbx,10
       add       rdi,20
M01_L15:
       cmp       rbx,rsi
       jbe       short M01_L14
       jmp       near ptr M01_L02
M01_L16:
       movzx     edi,word ptr [rcx+rbx]
       test      edi,80808080
       jne       short M01_L18
       movzx     esi,dil
       mov       [r8+rbx*2],si
       shr       edi,8
       mov       [r8+rbx*2+2],di
       add       rbx,2
       jmp       near ptr M01_L06
M01_L17:
       movzx     edi,byte ptr [rcx+rbx]
       test      dil,80
       jne       near ptr M01_L07
       mov       [r8+rbx*2],di
       inc       rbx
       jmp       near ptr M01_L07
M01_L18:
       movzx     eax,dil
       test      al,80
       jne       near ptr M01_L07
       movzx     eax,dil
       mov       [r8+rbx*2],ax
       inc       rbx
       shr       edi,8
       jmp       short M01_L18
M01_L19:
       sub       edx,ebx
       sub       r9d,ebx
       cmp       edx,4
       jl        near ptr M01_L66
       lea       rdx,[rcx+rdx-4]
M01_L20:
       mov       eax,[rcx]
       jmp       near ptr M01_L54
M01_L21:
       cmp       r9d,4
       jl        near ptr M01_L61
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
       jbe       short M01_L22
       mov       eax,r9d
M01_L22:
       shr       eax,3
       xor       ebx,ebx
       jmp       short M01_L24
M01_L23:
       mov       esi,[rcx]
       mov       edi,[rcx+4]
       mov       ebp,esi
       or        ebp,edi
       test      ebp,80808080
       jne       short M01_L25
       add       rcx,8
       vmovd     xmm0,esi
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       vmovd     xmm0,edi
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8+8],xmm0
       add       r8,10
       inc       ebx
M01_L24:
       cmp       ebx,eax
       jb        short M01_L23
       jmp       near ptr M01_L56
M01_L25:
       test      esi,80808080
       jne       short M01_L26
       vmovd     xmm0,esi
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       mov       esi,edi
       add       rcx,4
       add       r8,8
       add       r9d,0FFFFFFFC
M01_L26:
       lea       eax,[rbx*8]
       sub       r9d,eax
M01_L27:
       test      sil,80
       jne       short M01_L28
       cmp       r9d,3
       jl        short M01_L31
       jmp       short M01_L29
M01_L28:
       lea       eax,[rsi-80C0]
       test      eax,0C0E0
       je        near ptr M01_L36
       jmp       near ptr M01_L35
M01_L29:
       mov       eax,1
       movzx     ebx,sil
       mov       [r8],bx
       test      esi,8000
       jne       short M01_L30
       mov       eax,2
       mov       ebx,esi
       shr       ebx,8
       movzx     edi,bl
       mov       [r8+2],di
       test      esi,800000
       jne       short M01_L30
       mov       eax,3
       shr       ebx,8
       movzx     esi,bl
       mov       [r8+4],si
M01_L30:
       add       rcx,rax
       lea       r8,[r8+rax*2]
       sub       r9d,eax
       jmp       short M01_L32
M01_L31:
       test      r9d,r9d
       je        short M01_L34
       inc       rcx
       mov       rax,r8
       lea       r8,[rax+2]
       movzx     ebx,sil
       mov       [rax],bx
       dec       r9d
       test      esi,8000
       jne       short M01_L32
       test      r9d,r9d
       je        short M01_L34
       jmp       short M01_L33
M01_L32:
       cmp       rcx,rdx
       ja        near ptr M01_L61
       jmp       near ptr M01_L44
M01_L33:
       inc       rcx
       mov       r9d,esi
       shr       r9d,8
       mov       rax,r8
       lea       r8,[rax+2]
       movzx     r9d,r9b
       mov       [rax],r9w
       test      esi,800000
       je        short M01_L34
       xor       r9d,r9d
       jmp       short M01_L32
M01_L34:
       mov       eax,1
       jmp       near ptr M01_L71
M01_L35:
       lea       eax,[rsi-8080E0]
       test      eax,0C0C0F0
       je        near ptr M01_L55
       jmp       near ptr M01_L46
M01_L36:
       cmp       sil,0C2
       jb        near ptr M01_L58
       jmp       short M01_L39
M01_L37:
       mov       eax,esi
       shr       eax,8
       movzx     eax,al
       movzx     ebx,sil
       shl       ebx,6
       lea       eax,[rax+rbx-3080]
       test      esi,800000
       je        short M01_L41
       jmp       short M01_L40
M01_L38:
       cmp       r9d,2
       jl        near ptr M01_L61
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
       ja        near ptr M01_L61
       mov       esi,[rcx]
       mov       eax,esi
       and       eax,0C0FF
       add       eax,0FFFF7F3E
       cmp       eax,1D
       jbe       short M01_L39
       mov       eax,esi
       jmp       near ptr M01_L54
M01_L39:
       mov       eax,esi
       and       eax,0C0FF0000
       add       eax,7F3E0000
       cmp       eax,1D0000
       jbe       short M01_L38
       jmp       near ptr M01_L37
M01_L40:
       test      r9d,r9d
       je        near ptr M01_L61
       jmp       short M01_L45
M01_L41:
       test      esi,esi
       jge       short M01_L42
       cmp       r9d,2
       jl        near ptr M01_L61
       jmp       short M01_L43
M01_L42:
       cmp       r9d,3
       jl        near ptr M01_L61
       jmp       near ptr M01_L57
M01_L43:
       mov       [r8],ax
       mov       eax,esi
       shr       eax,10
       movzx     eax,al
       mov       [r8+2],ax
       add       rcx,3
       add       r8,4
       add       r9d,0FFFFFFFE
       cmp       rdx,rcx
       jb        near ptr M01_L61
M01_L44:
       mov       esi,[rcx]
       jmp       near ptr M01_L28
M01_L45:
       mov       [r8],ax
       add       rcx,2
       add       r8,2
       dec       r9d
       cmp       rdx,rcx
       jb        near ptr M01_L61
       mov       esi,[rcx]
       jmp       near ptr M01_L35
M01_L46:
       lea       eax,[rsi+7F7F7F10]
       test      eax,0C0C0C0F8
       je        near ptr M01_L59
       jmp       near ptr M01_L58
M01_L47:
       lea       eax,[rsi-200D]
       test      eax,200F
       je        near ptr M01_L58
       test      r9d,r9d
       je        near ptr M01_L34
       lea       eax,[rsi+20000000]
       test      eax,0F0000000
       jne       short M01_L48
       cmp       r9d,1
       jle       short M01_L48
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,3
       jl        short M01_L48
       mov       eax,[rcx+3]
       lea       ebx,[rax-8080E0]
       test      ebx,0C0C0F0
       jne       short M01_L48
       test      eax,200F
       jne       short M01_L49
M01_L48:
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
       jmp       short M01_L50
M01_L49:
       lea       ebx,[rax-200D]
       test      ebx,200F
       je        short M01_L48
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
M01_L50:
       test      esi,esi
       jl        short M01_L51
       test      r9d,r9d
       je        near ptr M01_L34
       jmp       short M01_L52
M01_L51:
       cmp       rcx,rdx
       ja        near ptr M01_L61
       jmp       short M01_L53
M01_L52:
       mov       eax,esi
       shr       eax,18
       mov       [r8],ax
       inc       rcx
       add       r8,2
       dec       r9d
       jmp       short M01_L51
M01_L53:
       mov       esi,[rcx]
       lea       eax,[rsi-8080E0]
       test      eax,0C0C0F0
       je        short M01_L55
       mov       eax,esi
M01_L54:
       test      eax,80808080
       je        near ptr M01_L21
       mov       esi,eax
       jmp       near ptr M01_L27
M01_L55:
       test      esi,200F
       je        short M01_L58
       jmp       near ptr M01_L47
M01_L56:
       lea       eax,[rbx*8]
       sub       r9d,eax
       jmp       near ptr M01_L60
M01_L57:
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
       jmp       short M01_L60
M01_L58:
       mov       eax,3
       jmp       near ptr M01_L71
M01_L59:
       movzx     eax,si
       ror       eax,8
       add       eax,0FFFFF70
       cmp       eax,3FFFFFF
       ja        short M01_L58
       cmp       r9d,2
       jl        near ptr M01_L34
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
M01_L60:
       cmp       rcx,rdx
       jbe       near ptr M01_L20
M01_L61:
       sub       edx,ecx
       add       edx,4
       test      edx,edx
       jle       near ptr M01_L69
M01_L62:
       movzx     eax,byte ptr [rcx]
       cmp       eax,7F
       ja        short M01_L64
       test      r9d,r9d
       je        near ptr M01_L34
       mov       [r8],ax
       inc       rcx
       add       r8,2
       dec       edx
M01_L63:
       dec       r9d
       jmp       near ptr M01_L66
M01_L64:
       add       eax,0FFFFFF3E
       cmp       al,1D
       ja        short M01_L65
       cmp       edx,2
       jl        near ptr M01_L70
       movzx     ebx,byte ptr [rcx+1]
       lea       esi,[rbx-80]
       movzx     esi,sil
       cmp       esi,3F
       jg        near ptr M01_L58
       test      r9d,r9d
       je        near ptr M01_L34
       shl       eax,6
       add       eax,ebx
       mov       [r8],ax
       add       rcx,2
       add       r8,2
       add       edx,0FFFFFFFE
       jmp       short M01_L63
M01_L65:
       cmp       al,2D
       ja        near ptr M01_L68
       cmp       edx,3
       jl        near ptr M01_L67
       movzx     ebx,byte ptr [rcx+1]
       movzx     esi,byte ptr [rcx+2]
       lea       edi,[rbx-80]
       movzx     edi,dil
       cmp       edi,3F
       jg        near ptr M01_L58
       lea       edi,[rsi-80]
       movzx     edi,dil
       cmp       edi,3F
       jg        near ptr M01_L58
       shl       eax,0C
       shl       ebx,6
       add       eax,ebx
       cmp       eax,20800
       jb        near ptr M01_L58
       add       eax,0FFFD2800
       cmp       eax,800
       jb        near ptr M01_L58
       test      r9d,r9d
       je        near ptr M01_L34
       add       esi,eax
       add       esi,0D780
       mov       [r8],si
       add       rcx,3
       add       r8,2
       add       edx,0FFFFFFFD
       jmp       near ptr M01_L63
M01_L66:
       test      edx,edx
       jg        near ptr M01_L62
       jmp       near ptr M01_L69
M01_L67:
       cmp       edx,2
       jl        near ptr M01_L70
       movzx     edx,byte ptr [rcx+1]
       lea       r9d,[rdx-80]
       movzx     r9d,r9b
       cmp       r9d,3F
       jg        near ptr M01_L58
       shl       eax,6
       add       eax,edx
       cmp       eax,820
       jb        near ptr M01_L58
       add       eax,0FFFFF4A0
       cmp       eax,1F
       ja        short M01_L70
       jmp       near ptr M01_L58
M01_L68:
       cmp       al,32
       ja        near ptr M01_L58
       cmp       edx,2
       jl        short M01_L70
       movzx     r9d,byte ptr [rcx+1]
       lea       ebx,[r9-80]
       movzx     ebx,bl
       cmp       ebx,3F
       jg        near ptr M01_L58
       shl       eax,6
       lea       eax,[rax+r9-0C10]
       cmp       eax,0FF
       ja        near ptr M01_L58
       cmp       edx,3
       jl        short M01_L70
       movzx     eax,byte ptr [rcx+2]
       add       eax,0FFFFFF80
       movzx     eax,al
       cmp       eax,3F
       jg        near ptr M01_L58
       cmp       edx,4
       jl        short M01_L70
       movzx     eax,byte ptr [rcx+3]
       add       eax,0FFFFFF80
       movzx     eax,al
       cmp       eax,3F
       jle       near ptr M01_L34
       jmp       near ptr M01_L58
M01_L69:
       xor       eax,eax
       jmp       short M01_L71
M01_L70:
       mov       eax,2
M01_L71:
       mov       [r10],rcx
       mov       [r11],r8
       vzeroupper
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 2460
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
       jne       short M02_L01
       cmp       [rax],ecx
       jle       short M02_L03
       mov       rax,[rax+8]
       cmp       [rax],al
       add       edx,0FFFFFFFE
       movsxd    rcx,edx
       mov       rax,[rax+rcx*8+10]
       test      rax,rax
       je        short M02_L03
M02_L00:
       add       rsp,20
       pop       rbx
       ret
M02_L01:
       mov       ecx,ebx
       sar       ecx,18
       cmp       ecx,2
       jne       short M02_L02
       movsxd    rcx,edx
       add       rax,rcx
       jmp       short M02_L00
M02_L02:
       cmp       [rax+4],edx
       jle       short M02_L03
       mov       rcx,[rax+10]
       movsxd    rax,edx
       mov       rcx,[rcx+rax*8]
       test      rcx,rcx
       je        short M02_L03
       mov       rax,[rcx]
       test      rax,rax
       je        short M02_L03
       jmp       short M02_L00
M02_L03:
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
       jne       short M03_L00
       ret
M03_L00:
       jmp       qword ptr [7FFF584BE820]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```
```assembly
; System.Threading.Monitor.Enter(System.Object)
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       test      rbx,rbx
       je        short M04_L01
       mov       rcx,rbx
       call      qword ptr [7FFFB6551BE0]
       test      eax,eax
       je        short M04_L00
       add       rsp,20
       pop       rbx
       ret
M04_L00:
       mov       rcx,rbx
       lea       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       add       rsp,20
       pop       rbx
       jmp       qword ptr [rax]
M04_L01:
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
       je        short M05_L00
       mov       rcx,rbx
       call      00007FFFB7F7DE90
       test      eax,eax
       jne       short M05_L01
       add       rsp,20
       pop       rbx
       ret
M05_L00:
       xor       ecx,ecx
       call      qword ptr [7FFF586D6BF8]
       int       3
M05_L01:
       mov       ecx,eax
       mov       rdx,rbx
       add       rsp,20
       pop       rbx
       jmp       qword ptr [7FFF586D6898]
; Total bytes of code 56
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
       jmp       qword ptr [7FFF582E5C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```
```assembly
; System.ArgumentOutOfRangeException.ThrowIfNegative[[System.Int32, System.Private.CoreLib]](Int32, System.String)
       sub       rsp,28
       test      ecx,ecx
       jl        short M07_L00
       add       rsp,28
       ret
M07_L00:
       call      qword ptr [7FFFB6561910]
       int       3
; Total bytes of code 20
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
       je        short M08_L01
M08_L00:
       mov       rax,rsi
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M08_L01:
       call      qword ptr [7FFFB653A0A0]
       mov       rdi,rax
       mov       rbp,[rdi+8]
       test      rbp,rbp
       jne       short M08_L02
       call      qword ptr [7FFFB6544E08]
       mov       rbp,rax
       mov       rdx,[rdi]
       mov       rcx,rbp
       call      qword ptr [7FFFB6549990]
       lea       rcx,[rdi+8]
       mov       rdx,rbp
       call      qword ptr [7FFFB6538FE8]; CORINFO_HELP_ASSIGN_REF
M08_L02:
       call      qword ptr [7FFFB6543658]
       mov       rdi,rax
       lea       rcx,[rdi+10]
       mov       rdx,rbp
       call      qword ptr [7FFFB6538FE8]; CORINFO_HELP_ASSIGN_REF
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFFB6554558]
       test      rax,rax
       je        short M08_L04
M08_L03:
       mov       [rsp+20],rax
       mov       rax,[rsp+20]
       mov       [rdi+18],rax
       jmp       short M08_L00
M08_L04:
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFFB6554560]
       jmp       short M08_L03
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

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.Utf8CharEnumeratorBenchmarks.Foreach_Utf8StringView_RuneEnumerator()
;         var view = ReadOnlyUtf8StringView.FromUtf8Span(_utf8Bytes);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         int sum = 0;
;         ^^^^^^^^^^^^
;         foreach (Rune r in view.EnumerateRunes())
;                            ^^^^^^^^^^^^^^^^^^^^^
;             sum += r.Value;
;             ^^^^^^^^^^^^^^^
;         return sum;
;         ^^^^^^^^^^^
       sub       rsp,28
       mov       rax,[rcx+8]
       test      rax,rax
       je        near ptr M00_L06
       lea       rcx,[rax+10]
       mov       eax,[rax+8]
M00_L00:
       xor       edx,edx
M00_L01:
       test      eax,eax
       je        short M00_L05
       movzx     r8d,byte ptr [rcx]
       cmp       r8d,7F
       jbe       short M00_L07
       mov       r10d,1
       add       r8d,0FFFFFF3E
       cmp       r8d,32
       ja        near ptr M00_L10
       shl       r8d,6
       cmp       eax,1
       jle       near ptr M00_L09
       movzx     r9d,byte ptr [rcx+1]
       movsx     r9,r9b
       cmp       r9d,0FFFFFFC0
       jge       near ptr M00_L10
       lea       r8d,[r8+r9+100]
       cmp       r8d,800
       jae       short M00_L08
M00_L02:
       inc       r10d
M00_L03:
       mov       r9d,r8d
M00_L04:
       cmp       r10d,eax
       ja        near ptr M00_L11
       mov       r8d,r10d
       add       rcx,r8
       sub       eax,r10d
       add       edx,r9d
       jmp       short M00_L01
M00_L05:
       mov       eax,edx
       add       rsp,28
       ret
M00_L06:
       xor       ecx,ecx
       xor       eax,eax
       jmp       near ptr M00_L00
M00_L07:
       mov       r10d,1
       jmp       short M00_L03
M00_L08:
       lea       r9d,[r8-820]
       cmp       r9d,4EF
       ja        near ptr M00_L10
       lea       r9d,[r8-0B60]
       cmp       r9d,1F
       jbe       short M00_L10
       lea       r9d,[r8-0C00]
       cmp       r9d,0F
       jbe       short M00_L10
       mov       r10d,2
       cmp       eax,2
       jle       short M00_L09
       movzx     r9d,byte ptr [rcx+2]
       movsx     r9,r9b
       cmp       r9d,0FFFFFFC0
       jge       short M00_L10
       shl       r8d,6
       lea       r8d,[r8+r9-1FF80]
       cmp       r8d,0FFFF
       jbe       near ptr M00_L02
       mov       r10d,3
       cmp       eax,3
       jle       short M00_L09
       movzx     r9d,byte ptr [rcx+3]
       movsx     r9,r9b
       cmp       r9d,0FFFFFFC0
       jge       short M00_L10
       shl       r8d,6
       lea       r8d,[r8+r9-3FFF80]
       jmp       near ptr M00_L02
M00_L09:
       mov       r9d,0FFFD
       jmp       near ptr M00_L04
M00_L10:
       jmp       short M00_L09
M00_L11:
       call      qword ptr [7FFF584D7D50]
       int       3
; Total bytes of code 325
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.Utf8CharEnumeratorBenchmarks.Foreach_Utf8StringView_CharEnumerator()
;         var view = ReadOnlyUtf8StringView.FromUtf8Span(_utf8Bytes);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         int sum = 0;
;         ^^^^^^^^^^^^
;         foreach (char c in view.EnumerateChars())
;                            ^^^^^^^^^^^^^^^^^^^^^
;             sum += c;
;             ^^^^^^^^^
;         return sum;
;         ^^^^^^^^^^^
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
       mov       rdx,[rcx+8]
       test      rdx,rdx
       je        near ptr M00_L07
       lea       rbx,[rdx+10]
       mov       esi,[rdx+8]
M00_L00:
       xor       edi,edi
       xor       ebp,ebp
       xor       r14d,r14d
M00_L01:
       xor       edx,edx
       mov       [rsp+40],edx
       test      r14d,r14d
       jne       near ptr M00_L08
       test      esi,esi
       je        near ptr M00_L06
       movzx     edx,byte ptr [rbx]
       cmp       edx,7F
       jbe       near ptr M00_L09
       mov       r8d,1
       add       edx,0FFFFFF3E
       cmp       edx,32
       ja        near ptr M00_L12
       shl       edx,6
       cmp       esi,1
       jle       near ptr M00_L11
       movzx     ecx,byte ptr [rbx+1]
       movsx     rcx,cl
       cmp       ecx,0FFFFFFC0
       jge       near ptr M00_L12
       lea       edx,[rdx+rcx+100]
       cmp       edx,800
       jae       short M00_L10
M00_L02:
       inc       r8d
M00_L03:
       mov       ecx,edx
M00_L04:
       cmp       r8d,esi
       ja        near ptr M00_L14
       mov       edx,r8d
       add       rbx,rdx
       sub       esi,r8d
       cmp       ecx,0FFFF
       ja        near ptr M00_L13
       movzx     r15d,cx
M00_L05:
       add       edi,r15d
       jmp       near ptr M00_L01
M00_L06:
       mov       eax,edi
       add       rsp,48
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M00_L07:
       xor       ebx,ebx
       xor       esi,esi
       jmp       near ptr M00_L00
M00_L08:
       mov       r15d,ebp
       xor       r14d,r14d
       jmp       short M00_L05
M00_L09:
       mov       r8d,1
       jmp       short M00_L03
M00_L10:
       lea       ecx,[rdx-820]
       cmp       ecx,4EF
       ja        short M00_L12
       lea       ecx,[rdx-0B60]
       cmp       ecx,1F
       jbe       short M00_L12
       lea       ecx,[rdx-0C00]
       cmp       ecx,0F
       jbe       short M00_L12
       mov       r8d,2
       cmp       esi,2
       jle       short M00_L11
       movzx     ecx,byte ptr [rbx+2]
       movsx     rcx,cl
       cmp       ecx,0FFFFFFC0
       jge       short M00_L12
       shl       edx,6
       lea       edx,[rdx+rcx-1FF80]
       cmp       edx,0FFFF
       jbe       near ptr M00_L02
       mov       r8d,3
       cmp       esi,3
       jle       short M00_L11
       movzx     ecx,byte ptr [rbx+3]
       movsx     rcx,cl
       cmp       ecx,0FFFFFFC0
       jge       short M00_L12
       shl       edx,6
       lea       edx,[rdx+rcx-3FFF80]
       jmp       near ptr M00_L02
M00_L11:
       mov       ecx,0FFFD
       jmp       near ptr M00_L04
M00_L12:
       jmp       short M00_L11
M00_L13:
       xor       edx,edx
       mov       [rsp+40],edx
       mov       word ptr [rsp+40],0
       mov       word ptr [rsp+42],0
       lea       rdx,[rsp+40]
       mov       [rsp+28],rdx
       mov       dword ptr [rsp+30],2
       lea       rdx,[rsp+28]
       lea       r8,[rsp+38]
       call      qword ptr [7FFF586D6040]
       test      eax,eax
       je        short M00_L15
       movzx     r15d,word ptr [rsp+40]
       movzx     ebp,word ptr [rsp+42]
       mov       r14d,1
       jmp       near ptr M00_L05
M00_L14:
       call      qword ptr [7FFF584B7D50]
       int       3
M00_L15:
       call      qword ptr [7FFF586D6058]
       int       3
; Total bytes of code 475
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.Utf8CharEnumeratorBenchmarks.Baseline_ArrayPool_EncodingGetChars()
;         int maxChars = Encoding.UTF8.GetMaxCharCount(_utf8Bytes.Length);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         char[] rented = ArrayPool<char>.Shared.Rent(maxChars);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             int charCount = Encoding.UTF8.GetChars(_utf8Bytes, 0, _utf8Bytes.Length, rented, 0);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             int sum = 0;
;             ^^^^^^^^^^^^
;             for (int i = 0; i < charCount; i++)
;                  ^^^^^^^^^
;                 sum += rented[i];
;                 ^^^^^^^^^^^^^^^^^
;             return sum;
;             ^^^^^^^^^^^
;     }
;     ^
;             ArrayPool<char>.Shared.Return(rented);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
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
       sub       rsp,0B8
       lea       rbp,[rsp+0F0]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-70],ymm4
       vmovdqa   xmmword ptr [rbp-50],xmm4
       xor       eax,eax
       mov       [rbp-40],rax
       mov       rbx,rcx
       mov       rcx,2A19B400108
       mov       rsi,[rcx]
       mov       rcx,[rbx+8]
       mov       ecx,[rcx+8]
       cmp       ecx,7FFFFFFE
       ja        near ptr M00_L15
       inc       ecx
       mov       edi,ecx
       mov       rcx,2A19B4002B0
       mov       r14,[rcx]
       mov       r15,r14
       mov       rcx,2A19B4002B8
       mov       r13,[rcx]
       lea       ecx,[rdi-1]
       or        ecx,0F
       xor       r12d,r12d
       lzcnt     r12d,ecx
       xor       r12d,1F
       add       r12d,0FFFFFFFD
       mov       rcx,gs:[58]
       mov       rcx,[rcx+48]
       cmp       dword ptr [rcx+238],3
       jle       near ptr M00_L16
       mov       rcx,[rcx+240]
       mov       rax,[rcx+18]
       test      rax,rax
       je        near ptr M00_L16
M00_L00:
       mov       rcx,[rax+10]
       test      rcx,rcx
       je        near ptr M00_L18
       mov       eax,[rcx+8]
       cmp       eax,r12d
       jbe       near ptr M00_L18
       mov       eax,r12d
       shl       rax,4
       mov       rdx,[rcx+rax+10]
       test      rdx,rdx
       je        near ptr M00_L18
       xor       r8d,r8d
       mov       [rcx+rax+10],r8
       cmp       byte ptr [r13+9D],0
       jne       near ptr M00_L17
M00_L01:
       mov       [rbp-88],rdx
       mov       rcx,[rbx+8]
       mov       rbx,rcx
       mov       edi,[rcx+8]
       test      rdx,rdx
       je        near ptr M00_L08
       mov       ecx,[rbx+8]
       cmp       ecx,edi
       jl        near ptr M00_L09
       mov       r14d,[rdx+8]
       mov       [rbp-58],rbx
       test      ecx,ecx
       je        near ptr M00_L10
       add       rbx,10
M00_L02:
       mov       [rbp-60],rdx
       test      r14d,r14d
       je        near ptr M00_L11
       add       rdx,10
       mov       r15,rdx
M00_L03:
       mov       r13d,r14d
       lea       rcx,[rbp-68]
       mov       [rsp+20],rcx
       lea       rcx,[rbp-70]
       mov       [rsp+28],rcx
       mov       rcx,rbx
       mov       edx,edi
       mov       r8,r15
       mov       r9d,r13d
       call      qword ptr [7FFF584C4E70]; System.Text.Unicode.Utf8Utility.TranscodeToUtf16(Byte*, Int32, Char*, Int32, Byte* ByRef, Char* ByRef)
       mov       ecx,[rbp-68]
       sub       ecx,ebx
       mov       rax,[rbp-70]
       sub       rax,r15
       mov       r10,rax
       shr       r10,3F
       add       rax,r10
       sar       rax,1
       cmp       ecx,edi
       jne       near ptr M00_L12
M00_L04:
       xor       ecx,ecx
       mov       [rbp-58],rcx
       mov       [rbp-60],rcx
       xor       ecx,ecx
       xor       edx,edx
       test      eax,eax
       jle       short M00_L06
       cmp       r14d,eax
       jl        short M00_L07
       mov       r8,[rbp-88]
       lea       rdx,[r8+10]
M00_L05:
       movzx     r10d,word ptr [rdx]
       add       ecx,r10d
       add       rdx,2
       dec       eax
       jne       short M00_L05
M00_L06:
       mov       r8,[rbp-88]
       mov       [rbp-3C],ecx
       jmp       near ptr M00_L14
M00_L07:
       cmp       edx,r14d
       jae       short M00_L13
       mov       r10d,edx
       mov       r8,[rbp-88]
       movzx     r10d,word ptr [r8+r10*2+10]
       add       r10d,ecx
       mov       ecx,r10d
       inc       edx
       cmp       edx,eax
       jl        short M00_L07
       jmp       short M00_L06
M00_L08:
       mov       ecx,0E
       mov       edx,31
       call      qword ptr [7FFF586E6A30]
       int       3
M00_L09:
       mov       ecx,0A
       mov       edx,3
       call      qword ptr [7FFF58655890]
       int       3
M00_L10:
       xor       ebx,ebx
       jmp       near ptr M00_L02
M00_L11:
       xor       r15d,r15d
       jmp       near ptr M00_L03
M00_L12:
       mov       [rsp+20],r13d
       mov       [rsp+28],ecx
       mov       [rsp+30],eax
       mov       dword ptr [rsp+38],1
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r8d,edi
       mov       r9,r15
       call      qword ptr [7FFF586E6A48]
       jmp       near ptr M00_L04
M00_L13:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L14:
       call      M00_L38
       nop
       mov       eax,[rbp-3C]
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
M00_L15:
       call      qword ptr [7FFF586E6A60]
       int       3
M00_L16:
       mov       ecx,3
       call      qword ptr [7FFF586E5F80]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       near ptr M00_L00
M00_L17:
       mov       [rbp-90],rdx
       mov       rcx,rdx
       call      qword ptr [7FFF586E6058]
       mov       r15d,eax
       mov       rdi,[rbp-90]
       mov       eax,[rdi+8]
       mov       [rbp-4C],eax
       mov       rcx,r14
       call      qword ptr [7FFF586E6058]
       mov       r9d,eax
       mov       [rsp+20],r12d
       mov       edx,r15d
       mov       r8d,[rbp-4C]
       mov       rcx,r13
       call      qword ptr [7FFF586E61D8]
       mov       rdx,rdi
       jmp       near ptr M00_L01
M00_L18:
       mov       rcx,[r15+10]
       cmp       [rcx+8],r12d
       jbe       near ptr M00_L31
       mov       eax,r12d
       mov       rcx,[rcx+rax*8+10]
       test      rcx,rcx
       je        near ptr M00_L30
       mov       rdi,[rcx+8]
       mov       rcx,offset MT_System.Threading.ProcessorIdCache
       call      qword ptr [7FFF582F5740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       cmp       byte ptr [7FFF5823B0FC],0
       je        short M00_L19
       call      qword ptr [7FFF586E5FE0]
       mov       r14d,eax
       jmp       short M00_L21
M00_L19:
       mov       ecx,5
       call      qword ptr [7FFF586E5FF8]
       mov       r14d,[rax+10]
       mov       ecx,5
       call      qword ptr [7FFF586E5FF8]
       lea       ecx,[r14-1]
       mov       [rax+10],ecx
       movzx     eax,r14w
       test      eax,eax
       jne       short M00_L20
       call      qword ptr [7FFF586E6010]
       mov       r14d,eax
       jmp       short M00_L21
M00_L20:
       sar       r14d,10
M00_L21:
       mov       rcx,offset MT_System.Buffers.SharedArrayPoolStatics
       call      qword ptr [7FFF582F5740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       eax,r14d
       xor       edx,edx
       div       dword ptr [7FFF5823B0F0]
       mov       r14d,edx
       xor       eax,eax
       jmp       near ptr M00_L25
M00_L22:
       cmp       r14d,[rdi+8]
       jae       near ptr M00_L36
       mov       ecx,r14d
       mov       rdx,[rdi+rcx*8+10]
       mov       [rbp-0A0],rdx
       cmp       [rdx],dl
       xor       r8d,r8d
       mov       [rbp-98],r8
       mov       rcx,rdx
       call      qword ptr [7FFF585CF9D8]; System.Threading.Monitor.Enter(System.Object)
       mov       rdx,[rbp-0A0]
       mov       rcx,[rdx+8]
       mov       eax,[rdx+10]
       dec       eax
       cmp       [rcx+8],eax
       jbe       short M00_L23
       mov       r8d,eax
       mov       r8,[rcx+r8*8+10]
       mov       [rbp-98],r8
       mov       r10d,eax
       xor       r9d,r9d
       mov       [rcx+r10*8+10],r9
       mov       [rdx+10],eax
M00_L23:
       mov       rcx,rdx
       call      qword ptr [7FFF582F6820]; System.Threading.Monitor.Exit(System.Object)
       mov       rcx,[rbp-98]
       test      rcx,rcx
       jne       short M00_L26
       inc       r14d
       cmp       [rdi+8],r14d
       jne       short M00_L24
       xor       r14d,r14d
M00_L24:
       mov       eax,[rbp-50]
       inc       eax
M00_L25:
       mov       [rbp-50],eax
       cmp       [rdi+8],eax
       jg        near ptr M00_L22
       jmp       short M00_L27
M00_L26:
       mov       rdi,rcx
       jmp       short M00_L28
M00_L27:
       xor       edi,edi
M00_L28:
       test      rdi,rdi
       je        short M00_L30
       cmp       byte ptr [r13+9D],0
       je        short M00_L29
       mov       rcx,rdi
       call      qword ptr [7FFF586E6058]
       mov       r14d,eax
       mov       eax,[rdi+8]
       mov       [rbp-48],eax
       mov       rcx,r15
       call      qword ptr [7FFF586E6058]
       mov       r9d,eax
       mov       [rsp+20],r12d
       mov       edx,r14d
       mov       r8d,[rbp-48]
       mov       rcx,r13
       call      qword ptr [7FFF586E61D8]
       mov       rdx,rdi
       jmp       near ptr M00_L01
M00_L29:
       mov       rdx,rdi
       jmp       near ptr M00_L01
M00_L30:
       mov       ecx,10
       shlx      edi,ecx,r12d
       jmp       short M00_L33
M00_L31:
       test      edi,edi
       jne       short M00_L32
       mov       rcx,offset MT_System.Array+EmptyArray<System.Char>
       call      qword ptr [7FFF582F5728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,2A19B401348
       mov       rdx,[rcx]
       jmp       near ptr M00_L01
M00_L32:
       mov       ecx,edi
       mov       rdx,2B14A521AF8
       call      qword ptr [7FFF585CC510]; System.ArgumentOutOfRangeException.ThrowIfNegative[[System.Int32, System.Private.CoreLib]](Int32, System.String)
M00_L33:
       cmp       edi,400
       jge       short M00_L34
       movsxd    rdx,edi
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rdi,rax
       jmp       short M00_L35
M00_L34:
       mov       ecx,edi
       xor       edx,edx
       call      qword ptr [7FFF586E6190]
       mov       rdi,rax
M00_L35:
       cmp       byte ptr [r13+9D],0
       je        near ptr M00_L37
       cmp       [rdi],dil
       mov       rcx,rdi
       call      qword ptr [7FFF586E6058]
       mov       r14d,eax
       mov       eax,[rdi+8]
       mov       [rbp-40],eax
       mov       rcx,r15
       call      qword ptr [7FFF586E6058]
       mov       r9d,eax
       mov       dword ptr [rsp+20],0FFFFFFFF
       mov       edx,r14d
       mov       r8d,[rbp-40]
       mov       rcx,r13
       call      qword ptr [7FFF586E61D8]
       mov       eax,[rdi+8]
       mov       [rbp-44],eax
       mov       rcx,r15
       call      qword ptr [7FFF586E6058]
       mov       r9d,eax
       mov       rcx,[r15+10]
       mov       edx,1
       mov       r8d,2
       cmp       [rcx+8],r12d
       cmovg     edx,r8d
       mov       dword ptr [rsp+20],0FFFFFFFF
       mov       [rsp+28],edx
       mov       rcx,r13
       mov       edx,r14d
       mov       r8d,[rbp-44]
       call      qword ptr [7FFF586E61F0]
       mov       rdx,rdi
       jmp       near ptr M00_L01
M00_L36:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L37:
       mov       rdx,rdi
       jmp       near ptr M00_L01
M00_L38:
       sub       rsp,48
       mov       rcx,2A19B4002B0
       mov       rbx,[rcx]
       cmp       qword ptr [rbp-88],0
       jne       short M00_L39
       mov       ecx,2
       call      qword ptr [7FFF582FFD38]
       int       3
M00_L39:
       mov       r8,[rbp-88]
       mov       r14d,[r8+8]
       lea       ecx,[r14-1]
       or        ecx,0F
       xor       esi,esi
       lzcnt     esi,ecx
       xor       esi,1F
       add       esi,0FFFFFFFD
       mov       rcx,gs:[58]
       mov       rcx,[rcx+48]
       cmp       dword ptr [rcx+238],3
       jle       short M00_L40
       mov       r8,[rbp-88]
       mov       rcx,[rcx+240]
       mov       rax,[rcx+18]
       test      rax,rax
       jne       short M00_L41
M00_L40:
       mov       ecx,3
       call      qword ptr [7FFF586E5F80]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       mov       r8,[rbp-88]
M00_L41:
       mov       rax,[rax+10]
       test      rax,rax
       jne       short M00_L42
       mov       rcx,rbx
       call      qword ptr [7FFF584C5EF0]; System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].InitializeTlsBucketsAndTrimming()
       mov       r8,[rbp-88]
M00_L42:
       xor       edi,edi
       mov       r15d,1
       mov       ecx,[rax+8]
       cmp       ecx,esi
       jbe       near ptr M00_L57
       mov       edi,1
       mov       ecx,10
       shlx      ecx,ecx,esi
       cmp       r14d,ecx
       je        short M00_L43
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       call      qword ptr [7FFF586E5FB0]
       mov       rbx,rax
       mov       ecx,29B
       mov       rdx,7FFF58234000
       call      qword ptr [7FFF582FF210]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,r14
       call      qword ptr [7FFF585C7EE8]
       mov       rcx,r14
       call      CORINFO_HELP_THROW
       int       3
M00_L43:
       mov       ecx,esi
       shl       rcx,4
       lea       r13,[rax+rcx+10]
       mov       r12,[r13]
       mov       rcx,r13
       mov       rdx,r8
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       [r13+8],ecx
       test      r12,r12
       je        near ptr M00_L57
       mov       rcx,[rbx+10]
       cmp       esi,[rcx+8]
       jae       near ptr M00_L60
       mov       edx,esi
       mov       rax,[rcx+rdx*8+10]
       test      rax,rax
       jne       short M00_L44
       mov       rcx,rbx
       mov       edx,esi
       call      qword ptr [7FFF586E5FC8]
M00_L44:
       mov       r15,[rax+8]
       mov       rcx,offset MT_System.Threading.ProcessorIdCache
       call      qword ptr [7FFF582F5740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       cmp       byte ptr [7FFF5823B0FC],0
       je        short M00_L45
       call      qword ptr [7FFF586E5FE0]
       mov       r13d,eax
       jmp       short M00_L47
M00_L45:
       mov       ecx,5
       call      qword ptr [7FFF586E5FF8]
       mov       r13d,[rax+10]
       mov       ecx,5
       call      qword ptr [7FFF586E5FF8]
       lea       ecx,[r13-1]
       mov       [rax+10],ecx
       movzx     eax,r13w
       test      eax,eax
       jne       short M00_L46
       call      qword ptr [7FFF586E6010]
       mov       r13d,eax
       jmp       short M00_L47
M00_L46:
       sar       r13d,10
M00_L47:
       mov       rcx,offset MT_System.Buffers.SharedArrayPoolStatics
       call      qword ptr [7FFF582F5740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       eax,r13d
       xor       edx,edx
       div       dword ptr [7FFF5823B0F0]
       mov       r13d,edx
       xor       eax,eax
       jmp       near ptr M00_L54
M00_L48:
       cmp       r13d,[r15+8]
       jae       near ptr M00_L60
       mov       ecx,r13d
       mov       rdx,[r15+rcx*8+10]
       mov       [rbp-0A8],rdx
       cmp       [rdx],dl
       xor       r8d,r8d
       mov       [rbp-7C],r8d
       mov       rcx,rdx
       call      qword ptr [7FFF585CF9D8]; System.Threading.Monitor.Enter(System.Object)
       mov       rax,[rbp-0A8]
       mov       rcx,[rax+8]
       mov       r8d,[rax+10]
       mov       [rbp-80],r8d
       cmp       [rcx+8],r8d
       jbe       short M00_L50
       test      r8d,r8d
       jne       short M00_L51
       xor       edx,edx
       mov       [rax+14],edx
M00_L49:
       mov       edx,r8d
       lea       rcx,[rcx+rdx*8+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rbp-80]
       inc       ecx
       mov       rax,[rbp-0A8]
       mov       [rax+10],ecx
       mov       dword ptr [rbp-7C],1
M00_L50:
       mov       rcx,rax
       call      qword ptr [7FFF582F6820]; System.Threading.Monitor.Exit(System.Object)
       cmp       dword ptr [rbp-7C],0
       je        short M00_L52
       jmp       short M00_L55
M00_L51:
       jmp       short M00_L49
M00_L52:
       inc       r13d
       cmp       [r15+8],r13d
       jne       short M00_L53
       xor       r13d,r13d
M00_L53:
       mov       eax,[rbp-78]
       inc       eax
M00_L54:
       mov       [rbp-78],eax
       cmp       [r15+8],eax
       jg        near ptr M00_L48
       jmp       short M00_L56
M00_L55:
       mov       r15d,1
       jmp       short M00_L57
M00_L56:
       xor       r15d,r15d
M00_L57:
       mov       r8,[rbp-88]
       mov       rcx,2A19B4002B8
       mov       r13,[rcx]
       cmp       byte ptr [r13+9D],0
       je        near ptr M00_L61
       test      r14d,r14d
       je        near ptr M00_L61
       mov       rcx,r8
       call      qword ptr [7FFF586E6058]
       mov       r12d,eax
       mov       [rbp-74],r14d
       mov       rcx,rbx
       call      qword ptr [7FFF586E6058]
       mov       [rsp+20],eax
       mov       rcx,r13
       mov       r8d,r12d
       mov       r9d,[rbp-74]
       mov       edx,3
       call      qword ptr [7FFF586E6070]
       test      r15d,edi
       jne       short M00_L61
       mov       rcx,[rbp-88]
       call      qword ptr [7FFF586E6058]
       mov       r15d,eax
       mov       rcx,rbx
       call      qword ptr [7FFF586E6058]
       mov       r9d,eax
       test      edi,edi
       jne       short M00_L58
       mov       ecx,0FFFFFFFF
       mov       edx,1
       jmp       short M00_L59
M00_L58:
       mov       ecx,esi
       xor       edx,edx
M00_L59:
       mov       [rsp+20],ecx
       mov       [rsp+28],edx
       mov       rcx,r13
       mov       edx,r15d
       mov       r8d,r14d
       call      qword ptr [7FFF586E6088]
       jmp       short M00_L61
M00_L60:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L61:
       add       rsp,48
       ret
; Total bytes of code 2235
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
       jb        near ptr M01_L02
       cmp       rax,40
       jb        near ptr M01_L34
       lea       r11,[rax-40]
       vmovups   zmm0,[rcx]
       vbroadcastss zmm1,dword ptr [7FFF5836CE80]
       vptestmd  k1,zmm0,zmm1
       kortestw  k1,k1
       jne       near ptr M01_L02
       vmovaps   zmm2,zmm0
       vpmovzxbw zmm2,ymm2
       vextracti32x8 ymm0,zmm0,1
       vpmovzxbw zmm0,ymm0
       vmovups   [r8],zmm2
       vmovups   [r8+40],zmm0
       lea       rbx,[r8+80]
       test      bl,1
       jne       near ptr M01_L15
       and       rbx,0FFFFFFFFFFFFFFC0
       mov       r10,rbx
       sub       r10,r8
       shr       r10,1
M01_L00:
       cmp       r10,r11
       ja        short M01_L02
M01_L01:
       vmovups   zmm0,[rcx+r10]
       vptestmd  k1,zmm0,zmm1
       kortestw  k1,k1
       jne       short M01_L02
       vmovaps   zmm2,zmm0
       vpmovzxbw zmm2,ymm2
       vextracti32x8 ymm0,zmm0,1
       vpmovzxbw zmm0,ymm0
       vmovups   [rbx],zmm2
       vmovups   [rbx+40],zmm0
       add       r10,40
       add       rbx,80
       cmp       r10,r11
       jbe       short M01_L01
M01_L02:
       sub       rax,r10
       cmp       rax,4
       jb        near ptr M01_L43
       lea       r11,[r10+rax-4]
M01_L03:
       mov       ebx,[rcx+r10]
       test      ebx,80808080
       je        near ptr M01_L42
M01_L04:
       movzx     eax,bl
       test      al,80
       je        near ptr M01_L45
M01_L05:
       add       rcx,r10
       lea       r8,[r8+r10*2]
       cmp       r10d,edx
       je        near ptr M01_L46
       sub       edx,r10d
       sub       r9d,r10d
       cmp       edx,4
       jl        near ptr M01_L61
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
       jb        near ptr M01_L33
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
       jge       near ptr M01_L30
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
       mov       r10d,40
       jmp       near ptr M01_L00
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
       jmp       near ptr M01_L28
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
       jne       near ptr M01_L32
M01_L22:
       test      eax,200F
       je        near ptr M01_L33
       lea       r10d,[rax-200D]
       test      r10d,200F
       je        near ptr M01_L33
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
       jge       short M01_L29
M01_L25:
       cmp       rcx,rdx
       jbe       near ptr M01_L54
M01_L26:
       sub       edx,ecx
       add       edx,4
       test      edx,edx
       jg        near ptr M01_L57
M01_L27:
       xor       eax,eax
M01_L28:
       mov       rdx,[rsp+38]
       mov       [rdx],rcx
       mov       r10,[rsp+40]
       mov       [r10],r8
       vzeroupper
       pop       rbx
       pop       rsi
       ret
M01_L29:
       test      r9d,r9d
       je        near ptr M01_L18
       shr       eax,18
       mov       [r8],ax
       inc       rcx
       add       r8,2
       dec       r9d
       jmp       short M01_L25
M01_L30:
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
M01_L31:
       cmp       rcx,rdx
       jbe       near ptr M01_L06
       jmp       short M01_L26
M01_L32:
       lea       r10d,[rax+7F7F7F10]
       test      r10d,0C0C0C0F8
       je        near ptr M01_L56
M01_L33:
       mov       eax,3
       jmp       near ptr M01_L28
M01_L34:
       cmp       rax,20
       jb        near ptr M01_L38
       lea       r11,[rax-20]
       vmovups   ymm0,[rcx]
       vptest    ymm0,ymmword ptr [7FFF5836CEA0]
       jne       near ptr M01_L02
       vmovaps   ymm1,ymm0
       vpmovzxbw ymm1,xmm1
       vextracti128 xmm0,ymm0,1
       vpmovzxbw ymm0,xmm0
       vmovups   [r8],ymm1
       vmovups   [r8+20],ymm0
       lea       rbx,[r8+40]
       test      bl,1
       jne       short M01_L35
       and       rbx,0FFFFFFFFFFFFFFE0
       mov       r10,rbx
       sub       r10,r8
       shr       r10,1
       jmp       short M01_L37
M01_L35:
       mov       r10d,20
       cmp       r10,r11
       ja        near ptr M01_L02
M01_L36:
       vmovups   ymm0,[rcx+r10]
       vptest    ymm0,ymmword ptr [7FFF5836CEA0]
       jne       near ptr M01_L02
       vmovaps   ymm1,ymm0
       vpmovzxbw ymm1,xmm1
       vextracti128 xmm0,ymm0,1
       vpmovzxbw ymm0,xmm0
       vmovups   [rbx],ymm1
       vmovups   [rbx+20],ymm0
       add       r10,20
       add       rbx,40
M01_L37:
       cmp       r10,r11
       jbe       short M01_L36
       jmp       near ptr M01_L02
M01_L38:
       lea       r11,[rax-10]
       vmovups   xmm0,[rcx]
       vptest    xmm0,xmmword ptr [7FFF5836CEA0]
       jne       near ptr M01_L02
       vpmovzxbw xmm1,xmm0
       vpsrldq   xmm0,xmm0,8
       vpmovzxbw xmm0,xmm0
       vmovups   [r8],xmm1
       vmovups   [r8+10],xmm0
       lea       rbx,[r8+20]
       test      bl,1
       jne       short M01_L39
       and       rbx,0FFFFFFFFFFFFFFF0
       mov       r10,rbx
       sub       r10,r8
       shr       r10,1
       jmp       short M01_L41
M01_L39:
       mov       r10d,10
       cmp       r10,r11
       ja        near ptr M01_L02
M01_L40:
       vmovups   xmm0,[rcx+r10]
       vptest    xmm0,xmmword ptr [7FFF5836CEA0]
       jne       near ptr M01_L02
       vpmovzxbw xmm1,xmm0
       vpsrldq   xmm0,xmm0,8
       vpmovzxbw xmm0,xmm0
       vmovups   [rbx],xmm1
       vmovups   [rbx+10],xmm0
       add       r10,10
       add       rbx,20
M01_L41:
       cmp       r10,r11
       jbe       short M01_L40
       jmp       near ptr M01_L02
M01_L42:
       lea       rsi,[r8+r10*2]
       vmovd     xmm0,ebx
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [rsi],xmm0
       add       r10,4
       cmp       r10,r11
       jbe       near ptr M01_L03
M01_L43:
       test      al,2
       je        short M01_L44
       movzx     ebx,word ptr [rcx+r10]
       test      ebx,80808080
       jne       near ptr M01_L04
       movzx     r11d,bl
       mov       [r8+r10*2],r11w
       mov       r11d,ebx
       shr       r11d,8
       mov       [r8+r10*2+2],r11w
       add       r10,2
M01_L44:
       test      al,1
       je        near ptr M01_L05
       movzx     ebx,byte ptr [rcx+r10]
       test      bl,80
       jne       near ptr M01_L05
       mov       [r8+r10*2],bx
       inc       r10
       jmp       near ptr M01_L05
M01_L45:
       movzx     eax,bl
       mov       [r8+r10*2],ax
       inc       r10
       shr       ebx,8
       jmp       near ptr M01_L04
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
       jmp       near ptr M01_L31
M01_L56:
       movzx     r10d,ax
       ror       r10d,8
       add       r10d,0FFFFF70
       cmp       r10d,3FFFFFF
       ja        near ptr M01_L33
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
       jmp       near ptr M01_L31
M01_L57:
       movzx     eax,byte ptr [rcx]
       cmp       eax,7F
       ja        short M01_L59
       test      r9d,r9d
       je        near ptr M01_L18
       mov       [r8],ax
       inc       rcx
       add       r8,2
       dec       edx
M01_L58:
       dec       r9d
       jmp       near ptr M01_L61
M01_L59:
       add       eax,0FFFFFF3E
       cmp       al,1D
       ja        short M01_L60
       cmp       edx,2
       jl        near ptr M01_L64
       movzx     r10d,byte ptr [rcx+1]
       lea       r11d,[r10-80]
       movzx     r11d,r11b
       cmp       r11d,3F
       jg        near ptr M01_L33
       test      r9d,r9d
       je        near ptr M01_L18
       shl       eax,6
       add       eax,r10d
       mov       [r8],ax
       add       rcx,2
       add       r8,2
       add       edx,0FFFFFFFE
       jmp       short M01_L58
M01_L60:
       cmp       al,2D
       ja        near ptr M01_L63
       cmp       edx,3
       jl        near ptr M01_L62
       movzx     r10d,byte ptr [rcx+1]
       movzx     r11d,byte ptr [rcx+2]
       lea       ebx,[r10-80]
       movzx     ebx,bl
       cmp       ebx,3F
       jg        near ptr M01_L33
       lea       ebx,[r11-80]
       movzx     ebx,bl
       cmp       ebx,3F
       jg        near ptr M01_L33
       shl       eax,0C
       shl       r10d,6
       add       eax,r10d
       cmp       eax,20800
       jb        near ptr M01_L33
       add       eax,0FFFD2800
       cmp       eax,800
       jb        near ptr M01_L33
       test      r9d,r9d
       je        near ptr M01_L18
       add       r11d,eax
       add       r11d,0D780
       mov       [r8],r11w
       add       rcx,3
       add       r8,2
       add       edx,0FFFFFFFD
       jmp       near ptr M01_L58
M01_L61:
       test      edx,edx
       jg        near ptr M01_L57
       jmp       near ptr M01_L27
M01_L62:
       cmp       edx,2
       jl        near ptr M01_L64
       movzx     edx,byte ptr [rcx+1]
       lea       r10d,[rdx-80]
       movzx     r10d,r10b
       cmp       r10d,3F
       jg        near ptr M01_L33
       shl       eax,6
       add       eax,edx
       cmp       eax,820
       jb        near ptr M01_L33
       add       eax,0FFFFF4A0
       cmp       eax,1F
       ja        short M01_L64
       jmp       near ptr M01_L33
M01_L63:
       cmp       al,32
       ja        near ptr M01_L33
       cmp       edx,2
       jl        short M01_L64
       movzx     r10d,byte ptr [rcx+1]
       lea       r9d,[r10-80]
       movzx     r9d,r9b
       cmp       r9d,3F
       jg        near ptr M01_L33
       shl       eax,6
       lea       eax,[rax+r10-0C10]
       cmp       eax,0FF
       ja        near ptr M01_L33
       cmp       edx,3
       jl        short M01_L64
       movzx     eax,byte ptr [rcx+2]
       add       eax,0FFFFFF80
       movzx     eax,al
       cmp       eax,3F
       jg        near ptr M01_L33
       cmp       edx,4
       jl        short M01_L64
       movzx     eax,byte ptr [rcx+3]
       add       eax,0FFFFFF80
       movzx     eax,al
       cmp       eax,3F
       jle       near ptr M01_L18
       jmp       near ptr M01_L33
M01_L64:
       mov       eax,2
       jmp       near ptr M01_L28
; Total bytes of code 2590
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
       jne       short M02_L01
       cmp       [rax],ecx
       jle       short M02_L03
       mov       rax,[rax+8]
       cmp       [rax],al
       add       edx,0FFFFFFFE
       movsxd    rcx,edx
       mov       rax,[rax+rcx*8+10]
       test      rax,rax
       je        short M02_L03
M02_L00:
       add       rsp,20
       pop       rbx
       ret
M02_L01:
       mov       ecx,ebx
       sar       ecx,18
       cmp       ecx,2
       jne       short M02_L02
       movsxd    rcx,edx
       add       rax,rcx
       jmp       short M02_L00
M02_L02:
       cmp       [rax+4],edx
       jle       short M02_L03
       mov       rcx,[rax+10]
       movsxd    rax,edx
       mov       rcx,[rcx+rax*8]
       test      rcx,rcx
       je        short M02_L03
       mov       rax,[rcx]
       test      rax,rax
       je        short M02_L03
       jmp       short M02_L00
M02_L03:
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
       jne       short M03_L00
       ret
M03_L00:
       jmp       qword ptr [7FFF584CE820]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```
```assembly
; System.Threading.Monitor.Enter(System.Object)
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       test      rbx,rbx
       je        short M04_L01
       mov       rcx,rbx
       call      qword ptr [7FFFB6551BE0]
       test      eax,eax
       je        short M04_L00
       add       rsp,20
       pop       rbx
       ret
M04_L00:
       mov       rcx,rbx
       lea       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       add       rsp,20
       pop       rbx
       jmp       qword ptr [rax]
M04_L01:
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
       je        short M05_L00
       mov       rcx,rbx
       call      00007FFFB7F7DE90
       test      eax,eax
       jne       short M05_L01
       add       rsp,20
       pop       rbx
       ret
M05_L00:
       xor       ecx,ecx
       call      qword ptr [7FFF586E6BF8]
       int       3
M05_L01:
       mov       ecx,eax
       mov       rdx,rbx
       add       rsp,20
       pop       rbx
       jmp       qword ptr [7FFF586E6040]
; Total bytes of code 56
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
       jmp       qword ptr [7FFF582F5C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```
```assembly
; System.ArgumentOutOfRangeException.ThrowIfNegative[[System.Int32, System.Private.CoreLib]](Int32, System.String)
       sub       rsp,28
       test      ecx,ecx
       jl        short M07_L00
       add       rsp,28
       ret
M07_L00:
       call      qword ptr [7FFFB6561910]
       int       3
; Total bytes of code 20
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
       je        short M08_L01
M08_L00:
       mov       rax,rsi
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M08_L01:
       call      qword ptr [7FFFB653A0A0]
       mov       rdi,rax
       mov       rbp,[rdi+8]
       test      rbp,rbp
       jne       short M08_L02
       call      qword ptr [7FFFB6544E08]
       mov       rbp,rax
       mov       rdx,[rdi]
       mov       rcx,rbp
       call      qword ptr [7FFFB6549990]
       lea       rcx,[rdi+8]
       mov       rdx,rbp
       call      qword ptr [7FFFB6538FE8]; CORINFO_HELP_ASSIGN_REF
M08_L02:
       call      qword ptr [7FFFB6543658]
       mov       rdi,rax
       lea       rcx,[rdi+10]
       mov       rdx,rbp
       call      qword ptr [7FFFB6538FE8]; CORINFO_HELP_ASSIGN_REF
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFFB6554558]
       test      rax,rax
       je        short M08_L04
M08_L03:
       mov       [rsp+20],rax
       mov       rax,[rsp+20]
       mov       [rdi+18],rax
       jmp       short M08_L00
M08_L04:
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFFB6554560]
       jmp       short M08_L03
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

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.Utf8CharEnumeratorBenchmarks.Foreach_Utf8StringView_RuneEnumerator()
;         var view = ReadOnlyUtf8StringView.FromUtf8Span(_utf8Bytes);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         int sum = 0;
;         ^^^^^^^^^^^^
;         foreach (Rune r in view.EnumerateRunes())
;                            ^^^^^^^^^^^^^^^^^^^^^
;             sum += r.Value;
;             ^^^^^^^^^^^^^^^
;         return sum;
;         ^^^^^^^^^^^
       sub       rsp,28
       mov       rax,[rcx+8]
       test      rax,rax
       je        near ptr M00_L06
       lea       rcx,[rax+10]
       mov       eax,[rax+8]
M00_L00:
       xor       edx,edx
M00_L01:
       test      eax,eax
       je        near ptr M00_L05
       movzx     r8d,byte ptr [rcx]
       cmp       r8d,7F
       jbe       near ptr M00_L07
       mov       r10d,1
       add       r8d,0FFFFFF3E
       cmp       r8d,32
       ja        near ptr M00_L09
       shl       r8d,6
       cmp       eax,1
       jle       near ptr M00_L08
       movzx     r9d,byte ptr [rcx+1]
       movsx     r9,r9b
       cmp       r9d,0FFFFFFC0
       jge       near ptr M00_L09
       lea       r8d,[r8+r9+100]
       cmp       r8d,800
       jb        near ptr M00_L02
       lea       r9d,[r8-820]
       cmp       r9d,4EF
       ja        near ptr M00_L09
       lea       r9d,[r8-0B60]
       cmp       r9d,1F
       jbe       near ptr M00_L09
       lea       r9d,[r8-0C00]
       cmp       r9d,0F
       jbe       near ptr M00_L09
       mov       r10d,2
       cmp       eax,2
       jle       near ptr M00_L08
       movzx     r9d,byte ptr [rcx+2]
       movsx     r9,r9b
       cmp       r9d,0FFFFFFC0
       jge       short M00_L09
       shl       r8d,6
       lea       r8d,[r8+r9-1FF80]
       cmp       r8d,0FFFF
       jbe       short M00_L02
       mov       r10d,3
       cmp       eax,3
       jle       short M00_L08
       movzx     r9d,byte ptr [rcx+3]
       movsx     r9,r9b
       cmp       r9d,0FFFFFFC0
       jge       short M00_L09
       shl       r8d,6
       lea       r8d,[r8+r9-3FFF80]
M00_L02:
       inc       r10d
M00_L03:
       mov       r9d,r8d
M00_L04:
       cmp       r10d,eax
       ja        short M00_L10
       mov       r8d,r10d
       add       rcx,r8
       sub       eax,r10d
       add       edx,r9d
       jmp       near ptr M00_L01
M00_L05:
       mov       eax,edx
       add       rsp,28
       ret
M00_L06:
       xor       ecx,ecx
       xor       eax,eax
       jmp       near ptr M00_L00
M00_L07:
       mov       r10d,1
       jmp       short M00_L03
M00_L08:
       mov       r9d,0FFFD
       jmp       short M00_L04
M00_L09:
       jmp       short M00_L08
M00_L10:
       call      qword ptr [7FFF584B7D50]
       int       3
; Total bytes of code 336
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.Utf8CharEnumeratorBenchmarks.Foreach_Utf8StringView_CharEnumerator()
;         var view = ReadOnlyUtf8StringView.FromUtf8Span(_utf8Bytes);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         int sum = 0;
;         ^^^^^^^^^^^^
;         foreach (char c in view.EnumerateChars())
;                            ^^^^^^^^^^^^^^^^^^^^^
;             sum += c;
;             ^^^^^^^^^
;         return sum;
;         ^^^^^^^^^^^
       push      rbx
       sub       rsp,30
       xor       eax,eax
       mov       [rsp+28],rax
       mov       rax,[rcx+8]
       test      rax,rax
       je        near ptr M00_L09
       lea       rcx,[rax+10]
       mov       eax,[rax+8]
M00_L00:
       xor       edx,edx
       xor       r8d,r8d
       xor       r10d,r10d
       jmp       short M00_L04
M00_L01:
       movzx     r9d,bx
       mov       r11d,r8d
       mov       r8d,r9d
       mov       r9d,r10d
       mov       r10d,r11d
       jmp       short M00_L03
M00_L02:
       mov       r9d,r8d
       xor       r10d,r10d
       mov       r11d,r8d
       mov       r8d,r9d
       mov       r9d,r10d
       mov       r10d,r11d
M00_L03:
       add       edx,r8d
       mov       r8d,r10d
       mov       r10d,r9d
M00_L04:
       xor       r9d,r9d
       mov       [rsp+28],r9d
       test      r10d,r10d
       jne       short M00_L02
       test      eax,eax
       je        near ptr M00_L08
       movzx     r9d,byte ptr [rcx]
       cmp       r9d,7F
       jbe       near ptr M00_L10
       mov       r11d,1
       add       r9d,0FFFFFF3E
       cmp       r9d,32
       ja        near ptr M00_L12
       shl       r9d,6
       cmp       eax,1
       jle       near ptr M00_L11
       movzx     ebx,byte ptr [rcx+1]
       movsx     rbx,bl
       cmp       ebx,0FFFFFFC0
       jge       near ptr M00_L12
       lea       r9d,[r9+rbx+100]
       cmp       r9d,800
       jb        near ptr M00_L05
       lea       ebx,[r9-820]
       cmp       ebx,4EF
       ja        near ptr M00_L12
       lea       ebx,[r9-0B60]
       cmp       ebx,1F
       jbe       near ptr M00_L12
       lea       ebx,[r9-0C00]
       cmp       ebx,0F
       jbe       near ptr M00_L12
       mov       r11d,2
       cmp       eax,2
       jle       near ptr M00_L11
       movzx     ebx,byte ptr [rcx+2]
       movsx     rbx,bl
       cmp       ebx,0FFFFFFC0
       jge       near ptr M00_L12
       shl       r9d,6
       lea       r9d,[r9+rbx-1FF80]
       cmp       r9d,0FFFF
       jbe       short M00_L05
       mov       r11d,3
       cmp       eax,3
       jle       near ptr M00_L11
       movzx     ebx,byte ptr [rcx+3]
       movsx     rbx,bl
       cmp       ebx,0FFFFFFC0
       jge       near ptr M00_L12
       shl       r9d,6
       lea       r9d,[r9+rbx-3FFF80]
M00_L05:
       inc       r11d
M00_L06:
       mov       ebx,r9d
M00_L07:
       cmp       r11d,eax
       ja        near ptr M00_L13
       mov       r9d,r11d
       add       rcx,r9
       sub       eax,r11d
       cmp       ebx,0FFFF
       jbe       near ptr M00_L01
       xor       r8d,r8d
       mov       [rsp+28],r8d
       mov       word ptr [rsp+28],0
       mov       word ptr [rsp+2A],0
       lea       r10,[rsp+2A]
       lea       r8d,[rbx+35F0000]
       shr       r8d,0A
       mov       [rsp+28],r8w
       and       ebx,3FF
       add       ebx,0DC00
       mov       [r10],bx
       movzx     r8d,word ptr [rsp+28]
       movzx     r10d,word ptr [rsp+2A]
       mov       r9d,1
       jmp       near ptr M00_L03
M00_L08:
       mov       eax,edx
       add       rsp,30
       pop       rbx
       ret
M00_L09:
       xor       ecx,ecx
       xor       eax,eax
       jmp       near ptr M00_L00
M00_L10:
       mov       r11d,1
       jmp       near ptr M00_L06
M00_L11:
       mov       ebx,0FFFD
       jmp       near ptr M00_L07
M00_L12:
       jmp       short M00_L11
M00_L13:
       call      qword ptr [7FFF584A7D50]
       int       3
; Total bytes of code 510
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.Utf8CharEnumeratorBenchmarks.Baseline_ArrayPool_EncodingGetChars()
;         int maxChars = Encoding.UTF8.GetMaxCharCount(_utf8Bytes.Length);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         char[] rented = ArrayPool<char>.Shared.Rent(maxChars);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             int charCount = Encoding.UTF8.GetChars(_utf8Bytes, 0, _utf8Bytes.Length, rented, 0);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             int sum = 0;
;             ^^^^^^^^^^^^
;             for (int i = 0; i < charCount; i++)
;                  ^^^^^^^^^
;                 sum += rented[i];
;                 ^^^^^^^^^^^^^^^^^
;             return sum;
;             ^^^^^^^^^^^
;     }
;     ^
;             ArrayPool<char>.Shared.Return(rented);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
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
       sub       rsp,0B8
       lea       rbp,[rsp+0F0]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-70],ymm4
       vmovdqa   xmmword ptr [rbp-50],xmm4
       xor       eax,eax
       mov       [rbp-40],rax
       mov       rbx,rcx
       mov       rcx,23988400108
       mov       rsi,[rcx]
       mov       rcx,[rbx+8]
       mov       ecx,[rcx+8]
       cmp       ecx,7FFFFFFE
       ja        near ptr M00_L15
       inc       ecx
       mov       edi,ecx
       mov       rcx,239884002B0
       mov       r14,[rcx]
       mov       r15,r14
       mov       rcx,239884002B8
       mov       r13,[rcx]
       lea       ecx,[rdi-1]
       or        ecx,0F
       xor       r12d,r12d
       lzcnt     r12d,ecx
       xor       r12d,1F
       add       r12d,0FFFFFFFD
       mov       rcx,gs:[58]
       mov       rcx,[rcx+40]
       cmp       dword ptr [rcx+238],3
       jle       near ptr M00_L16
       mov       rcx,[rcx+240]
       mov       rax,[rcx+18]
       test      rax,rax
       je        near ptr M00_L16
M00_L00:
       mov       rcx,[rax+10]
       test      rcx,rcx
       je        near ptr M00_L18
       mov       eax,[rcx+8]
       cmp       eax,r12d
       jbe       near ptr M00_L18
       mov       eax,r12d
       shl       rax,4
       mov       rdx,[rcx+rax+10]
       test      rdx,rdx
       je        near ptr M00_L18
       xor       r8d,r8d
       mov       [rcx+rax+10],r8
       cmp       byte ptr [r13+9D],0
       jne       near ptr M00_L17
M00_L01:
       mov       [rbp-88],rdx
       mov       rcx,[rbx+8]
       mov       rbx,rcx
       mov       edi,[rcx+8]
       test      rdx,rdx
       je        near ptr M00_L08
       mov       ecx,[rbx+8]
       cmp       ecx,edi
       jl        near ptr M00_L09
       mov       r14d,[rdx+8]
       mov       [rbp-58],rbx
       test      ecx,ecx
       je        near ptr M00_L10
       add       rbx,10
M00_L02:
       mov       [rbp-60],rdx
       test      r14d,r14d
       je        near ptr M00_L11
       add       rdx,10
       mov       r15,rdx
M00_L03:
       mov       r13d,r14d
       lea       rcx,[rbp-68]
       mov       [rsp+20],rcx
       lea       rcx,[rbp-70]
       mov       [rsp+28],rcx
       mov       rcx,rbx
       mov       edx,edi
       mov       r8,r15
       mov       r9d,r13d
       call      qword ptr [7FFF584D4E70]; System.Text.Unicode.Utf8Utility.TranscodeToUtf16(Byte*, Int32, Char*, Int32, Byte* ByRef, Char* ByRef)
       mov       ecx,[rbp-68]
       sub       ecx,ebx
       mov       rax,[rbp-70]
       sub       rax,r15
       mov       r10,rax
       shr       r10,3F
       add       rax,r10
       sar       rax,1
       cmp       ecx,edi
       jne       near ptr M00_L12
M00_L04:
       xor       ecx,ecx
       mov       [rbp-58],rcx
       mov       [rbp-60],rcx
       xor       ecx,ecx
       xor       edx,edx
       test      eax,eax
       jle       short M00_L06
       cmp       r14d,eax
       jl        short M00_L07
       mov       r8,[rbp-88]
       lea       rdx,[r8+10]
M00_L05:
       movzx     r10d,word ptr [rdx]
       add       ecx,r10d
       add       rdx,2
       dec       eax
       jne       short M00_L05
M00_L06:
       mov       r8,[rbp-88]
       mov       [rbp-3C],ecx
       jmp       near ptr M00_L14
M00_L07:
       cmp       edx,r14d
       jae       short M00_L13
       mov       r10d,edx
       mov       r8,[rbp-88]
       movzx     r10d,word ptr [r8+r10*2+10]
       add       r10d,ecx
       mov       ecx,r10d
       inc       edx
       cmp       edx,eax
       jl        short M00_L07
       jmp       short M00_L06
M00_L08:
       mov       ecx,0E
       mov       edx,31
       call      qword ptr [7FFF586F5F20]
       int       3
M00_L09:
       mov       ecx,0A
       mov       edx,3
       call      qword ptr [7FFF58665890]
       int       3
M00_L10:
       xor       ebx,ebx
       jmp       near ptr M00_L02
M00_L11:
       xor       r15d,r15d
       jmp       near ptr M00_L03
M00_L12:
       mov       [rsp+20],r13d
       mov       [rsp+28],ecx
       mov       [rsp+30],eax
       mov       dword ptr [rsp+38],1
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r8d,edi
       mov       r9,r15
       call      qword ptr [7FFF586F5F38]
       jmp       near ptr M00_L04
M00_L13:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L14:
       call      M00_L38
       nop
       mov       eax,[rbp-3C]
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
M00_L15:
       call      qword ptr [7FFF586F6910]
       int       3
M00_L16:
       mov       ecx,3
       call      qword ptr [7FFF586F67F0]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       near ptr M00_L00
M00_L17:
       mov       [rbp-90],rdx
       mov       rcx,rdx
       call      qword ptr [7FFF586F68C8]
       mov       r15d,eax
       mov       rdi,[rbp-90]
       mov       eax,[rdi+8]
       mov       [rbp-4C],eax
       mov       rcx,r14
       call      qword ptr [7FFF586F68C8]
       mov       r9d,eax
       mov       [rsp+20],r12d
       mov       edx,r15d
       mov       r8d,[rbp-4C]
       mov       rcx,r13
       call      qword ptr [7FFF586F6A60]
       mov       rdx,rdi
       jmp       near ptr M00_L01
M00_L18:
       mov       rcx,[r15+10]
       cmp       [rcx+8],r12d
       jbe       near ptr M00_L31
       mov       eax,r12d
       mov       rcx,[rcx+rax*8+10]
       test      rcx,rcx
       je        near ptr M00_L30
       mov       rdi,[rcx+8]
       mov       rcx,offset MT_System.Threading.ProcessorIdCache
       call      qword ptr [7FFF58305740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       cmp       byte ptr [7FFF5824B0FC],0
       je        short M00_L19
       call      qword ptr [7FFF586F6850]
       mov       r14d,eax
       jmp       short M00_L21
M00_L19:
       mov       ecx,5
       call      qword ptr [7FFF586F6868]
       mov       r14d,[rax+10]
       mov       ecx,5
       call      qword ptr [7FFF586F6868]
       lea       ecx,[r14-1]
       mov       [rax+10],ecx
       movzx     eax,r14w
       test      eax,eax
       jne       short M00_L20
       call      qword ptr [7FFF586F6880]
       mov       r14d,eax
       jmp       short M00_L21
M00_L20:
       sar       r14d,10
M00_L21:
       mov       rcx,offset MT_System.Buffers.SharedArrayPoolStatics
       call      qword ptr [7FFF58305740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       eax,r14d
       xor       edx,edx
       div       dword ptr [7FFF5824B0F0]
       mov       r14d,edx
       xor       eax,eax
       jmp       near ptr M00_L25
M00_L22:
       cmp       r14d,[rdi+8]
       jae       near ptr M00_L36
       mov       ecx,r14d
       mov       rdx,[rdi+rcx*8+10]
       mov       [rbp-0A0],rdx
       cmp       [rdx],dl
       xor       r8d,r8d
       mov       [rbp-98],r8
       mov       rcx,rdx
       call      qword ptr [7FFF585DF9D8]; System.Threading.Monitor.Enter(System.Object)
       mov       rdx,[rbp-0A0]
       mov       rcx,[rdx+8]
       mov       eax,[rdx+10]
       dec       eax
       cmp       [rcx+8],eax
       jbe       short M00_L23
       mov       r8d,eax
       mov       r8,[rcx+r8*8+10]
       mov       [rbp-98],r8
       mov       r10d,eax
       xor       r9d,r9d
       mov       [rcx+r10*8+10],r9
       mov       [rdx+10],eax
M00_L23:
       mov       rcx,rdx
       call      qword ptr [7FFF58306820]; System.Threading.Monitor.Exit(System.Object)
       mov       rcx,[rbp-98]
       test      rcx,rcx
       jne       short M00_L26
       inc       r14d
       cmp       [rdi+8],r14d
       jne       short M00_L24
       xor       r14d,r14d
M00_L24:
       mov       eax,[rbp-50]
       inc       eax
M00_L25:
       mov       [rbp-50],eax
       cmp       [rdi+8],eax
       jg        near ptr M00_L22
       jmp       short M00_L27
M00_L26:
       mov       rdi,rcx
       jmp       short M00_L28
M00_L27:
       xor       edi,edi
M00_L28:
       test      rdi,rdi
       je        short M00_L30
       cmp       byte ptr [r13+9D],0
       je        short M00_L29
       mov       rcx,rdi
       call      qword ptr [7FFF586F68C8]
       mov       r14d,eax
       mov       eax,[rdi+8]
       mov       [rbp-48],eax
       mov       rcx,r15
       call      qword ptr [7FFF586F68C8]
       mov       r9d,eax
       mov       [rsp+20],r12d
       mov       edx,r14d
       mov       r8d,[rbp-48]
       mov       rcx,r13
       call      qword ptr [7FFF586F6A60]
       mov       rdx,rdi
       jmp       near ptr M00_L01
M00_L29:
       mov       rdx,rdi
       jmp       near ptr M00_L01
M00_L30:
       mov       ecx,10
       shlx      edi,ecx,r12d
       jmp       short M00_L33
M00_L31:
       test      edi,edi
       jne       short M00_L32
       mov       rcx,offset MT_System.Array+EmptyArray<System.Char>
       call      qword ptr [7FFF58305728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,23988401348
       mov       rdx,[rcx]
       jmp       near ptr M00_L01
M00_L32:
       mov       ecx,edi
       mov       rdx,249373C1AF8
       call      qword ptr [7FFF585DC510]; System.ArgumentOutOfRangeException.ThrowIfNegative[[System.Int32, System.Private.CoreLib]](Int32, System.String)
M00_L33:
       cmp       edi,400
       jge       short M00_L34
       movsxd    rdx,edi
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rdi,rax
       jmp       short M00_L35
M00_L34:
       mov       ecx,edi
       xor       edx,edx
       call      qword ptr [7FFF586F6A18]
       mov       rdi,rax
M00_L35:
       cmp       byte ptr [r13+9D],0
       je        near ptr M00_L37
       cmp       [rdi],dil
       mov       rcx,rdi
       call      qword ptr [7FFF586F68C8]
       mov       r14d,eax
       mov       eax,[rdi+8]
       mov       [rbp-40],eax
       mov       rcx,r15
       call      qword ptr [7FFF586F68C8]
       mov       r9d,eax
       mov       dword ptr [rsp+20],0FFFFFFFF
       mov       edx,r14d
       mov       r8d,[rbp-40]
       mov       rcx,r13
       call      qword ptr [7FFF586F6A60]
       mov       eax,[rdi+8]
       mov       [rbp-44],eax
       mov       rcx,r15
       call      qword ptr [7FFF586F68C8]
       mov       r9d,eax
       mov       rcx,[r15+10]
       mov       edx,1
       mov       r8d,2
       cmp       [rcx+8],r12d
       cmovg     edx,r8d
       mov       dword ptr [rsp+20],0FFFFFFFF
       mov       [rsp+28],edx
       mov       rcx,r13
       mov       edx,r14d
       mov       r8d,[rbp-44]
       call      qword ptr [7FFF586F6A78]
       mov       rdx,rdi
       jmp       near ptr M00_L01
M00_L36:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L37:
       mov       rdx,rdi
       jmp       near ptr M00_L01
M00_L38:
       sub       rsp,48
       mov       rcx,239884002B0
       mov       rbx,[rcx]
       cmp       qword ptr [rbp-88],0
       jne       short M00_L39
       mov       ecx,2
       call      qword ptr [7FFF5830FD38]
       int       3
M00_L39:
       mov       r8,[rbp-88]
       mov       r14d,[r8+8]
       lea       ecx,[r14-1]
       or        ecx,0F
       xor       esi,esi
       lzcnt     esi,ecx
       xor       esi,1F
       add       esi,0FFFFFFFD
       mov       rcx,gs:[58]
       mov       rcx,[rcx+40]
       cmp       dword ptr [rcx+238],3
       jle       short M00_L40
       mov       r8,[rbp-88]
       mov       rcx,[rcx+240]
       mov       rax,[rcx+18]
       test      rax,rax
       jne       short M00_L41
M00_L40:
       mov       ecx,3
       call      qword ptr [7FFF586F67F0]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       mov       r8,[rbp-88]
M00_L41:
       mov       rax,[rax+10]
       test      rax,rax
       jne       short M00_L42
       mov       rcx,rbx
       call      qword ptr [7FFF584D5EF0]; System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].InitializeTlsBucketsAndTrimming()
       mov       r8,[rbp-88]
M00_L42:
       xor       edi,edi
       mov       r15d,1
       mov       ecx,[rax+8]
       cmp       ecx,esi
       jbe       near ptr M00_L57
       mov       edi,1
       mov       ecx,10
       shlx      ecx,ecx,esi
       cmp       r14d,ecx
       je        short M00_L43
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       call      qword ptr [7FFF586F6820]
       mov       rbx,rax
       mov       ecx,29B
       mov       rdx,7FFF58244000
       call      qword ptr [7FFF5830F210]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,r14
       call      qword ptr [7FFF585D7EE8]
       mov       rcx,r14
       call      CORINFO_HELP_THROW
       int       3
M00_L43:
       mov       ecx,esi
       shl       rcx,4
       lea       r13,[rax+rcx+10]
       mov       r12,[r13]
       mov       rcx,r13
       mov       rdx,r8
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       [r13+8],ecx
       test      r12,r12
       je        near ptr M00_L57
       mov       rcx,[rbx+10]
       cmp       esi,[rcx+8]
       jae       near ptr M00_L60
       mov       edx,esi
       mov       rax,[rcx+rdx*8+10]
       test      rax,rax
       jne       short M00_L44
       mov       rcx,rbx
       mov       edx,esi
       call      qword ptr [7FFF586F6838]
M00_L44:
       mov       r15,[rax+8]
       mov       rcx,offset MT_System.Threading.ProcessorIdCache
       call      qword ptr [7FFF58305740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       cmp       byte ptr [7FFF5824B0FC],0
       je        short M00_L45
       call      qword ptr [7FFF586F6850]
       mov       r13d,eax
       jmp       short M00_L47
M00_L45:
       mov       ecx,5
       call      qword ptr [7FFF586F6868]
       mov       r13d,[rax+10]
       mov       ecx,5
       call      qword ptr [7FFF586F6868]
       lea       ecx,[r13-1]
       mov       [rax+10],ecx
       movzx     eax,r13w
       test      eax,eax
       jne       short M00_L46
       call      qword ptr [7FFF586F6880]
       mov       r13d,eax
       jmp       short M00_L47
M00_L46:
       sar       r13d,10
M00_L47:
       mov       rcx,offset MT_System.Buffers.SharedArrayPoolStatics
       call      qword ptr [7FFF58305740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       eax,r13d
       xor       edx,edx
       div       dword ptr [7FFF5824B0F0]
       mov       r13d,edx
       xor       eax,eax
       jmp       near ptr M00_L54
M00_L48:
       cmp       r13d,[r15+8]
       jae       near ptr M00_L60
       mov       ecx,r13d
       mov       rdx,[r15+rcx*8+10]
       mov       [rbp-0A8],rdx
       cmp       [rdx],dl
       xor       r8d,r8d
       mov       [rbp-7C],r8d
       mov       rcx,rdx
       call      qword ptr [7FFF585DF9D8]; System.Threading.Monitor.Enter(System.Object)
       mov       rax,[rbp-0A8]
       mov       rcx,[rax+8]
       mov       r8d,[rax+10]
       mov       [rbp-80],r8d
       cmp       [rcx+8],r8d
       jbe       short M00_L50
       test      r8d,r8d
       jne       short M00_L51
       xor       edx,edx
       mov       [rax+14],edx
M00_L49:
       mov       edx,r8d
       lea       rcx,[rcx+rdx*8+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rbp-80]
       inc       ecx
       mov       rax,[rbp-0A8]
       mov       [rax+10],ecx
       mov       dword ptr [rbp-7C],1
M00_L50:
       mov       rcx,rax
       call      qword ptr [7FFF58306820]; System.Threading.Monitor.Exit(System.Object)
       cmp       dword ptr [rbp-7C],0
       je        short M00_L52
       jmp       short M00_L55
M00_L51:
       jmp       short M00_L49
M00_L52:
       inc       r13d
       cmp       [r15+8],r13d
       jne       short M00_L53
       xor       r13d,r13d
M00_L53:
       mov       eax,[rbp-78]
       inc       eax
M00_L54:
       mov       [rbp-78],eax
       cmp       [r15+8],eax
       jg        near ptr M00_L48
       jmp       short M00_L56
M00_L55:
       mov       r15d,1
       jmp       short M00_L57
M00_L56:
       xor       r15d,r15d
M00_L57:
       mov       r8,[rbp-88]
       mov       rcx,239884002B8
       mov       r13,[rcx]
       cmp       byte ptr [r13+9D],0
       je        near ptr M00_L61
       test      r14d,r14d
       je        near ptr M00_L61
       mov       rcx,r8
       call      qword ptr [7FFF586F68C8]
       mov       r12d,eax
       mov       [rbp-74],r14d
       mov       rcx,rbx
       call      qword ptr [7FFF586F68C8]
       mov       [rsp+20],eax
       mov       rcx,r13
       mov       r8d,r12d
       mov       r9d,[rbp-74]
       mov       edx,3
       call      qword ptr [7FFF586F68E0]
       test      r15d,edi
       jne       short M00_L61
       mov       rcx,[rbp-88]
       call      qword ptr [7FFF586F68C8]
       mov       r15d,eax
       mov       rcx,rbx
       call      qword ptr [7FFF586F68C8]
       mov       r9d,eax
       test      edi,edi
       jne       short M00_L58
       mov       ecx,0FFFFFFFF
       mov       edx,1
       jmp       short M00_L59
M00_L58:
       mov       ecx,esi
       xor       edx,edx
M00_L59:
       mov       [rsp+20],ecx
       mov       [rsp+28],edx
       mov       rcx,r13
       mov       edx,r15d
       mov       r8d,r14d
       call      qword ptr [7FFF586F68F8]
       jmp       short M00_L61
M00_L60:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L61:
       add       rsp,48
       ret
; Total bytes of code 2235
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
       jb        near ptr M01_L02
       cmp       rax,40
       jb        near ptr M01_L33
       lea       r11,[rax-40]
       vmovups   zmm0,[rcx]
       vbroadcastss zmm1,dword ptr [7FFF5837CA20]
       vptestmd  k1,zmm0,zmm1
       kortestw  k1,k1
       jne       near ptr M01_L02
       vmovaps   zmm2,zmm0
       vpmovzxbw zmm2,ymm2
       vextracti32x8 ymm0,zmm0,1
       vpmovzxbw zmm0,ymm0
       vmovups   [r8],zmm2
       vmovups   [r8+40],zmm0
       lea       rbx,[r8+80]
       test      bl,1
       jne       near ptr M01_L14
       and       rbx,0FFFFFFFFFFFFFFC0
       mov       r10,rbx
       sub       r10,r8
       shr       r10,1
M01_L00:
       cmp       r10,r11
       ja        short M01_L02
M01_L01:
       vmovups   zmm0,[rcx+r10]
       vptestmd  k1,zmm0,zmm1
       kortestw  k1,k1
       jne       short M01_L02
       vmovaps   zmm2,zmm0
       vpmovzxbw zmm2,ymm2
       vextracti32x8 ymm0,zmm0,1
       vpmovzxbw zmm0,ymm0
       vmovups   [rbx],zmm2
       vmovups   [rbx+40],zmm0
       add       r10,40
       add       rbx,80
       cmp       r10,r11
       jbe       short M01_L01
M01_L02:
       sub       rax,r10
       cmp       rax,4
       jb        near ptr M01_L42
       lea       r11,[r10+rax-4]
M01_L03:
       mov       ebx,[rcx+r10]
       test      ebx,80808080
       je        near ptr M01_L41
M01_L04:
       movzx     eax,bl
       test      al,80
       je        near ptr M01_L44
M01_L05:
       add       rcx,r10
       lea       r8,[r8+r10*2]
       cmp       r10d,edx
       je        near ptr M01_L45
       sub       edx,r10d
       sub       r9d,r10d
       cmp       edx,4
       jl        near ptr M01_L61
       mov       edx,edx
       lea       rdx,[rcx+rdx-4]
M01_L06:
       mov       eax,[rcx]
M01_L07:
       test      eax,80808080
       je        near ptr M01_L46
M01_L08:
       test      al,80
       jne       short M01_L12
       cmp       r9d,3
       jl        near ptr M01_L16
       mov       r10d,1
       movzx     r11d,al
       mov       [r8],r11w
       test      eax,8000
       je        near ptr M01_L15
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
       jb        near ptr M01_L52
M01_L13:
       mov       r10d,eax
       and       r10d,0C0FF0000
       add       r10d,7F3E0000
       cmp       r10d,1D0000
       ja        near ptr M01_L19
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
       jbe       short M01_L13
       jmp       near ptr M01_L07
M01_L14:
       mov       r10d,40
       jmp       near ptr M01_L00
M01_L15:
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
M01_L16:
       test      r9d,r9d
       je        short M01_L17
       inc       rcx
       mov       r10,r8
       lea       r8,[r10+2]
       movzx     r11d,al
       mov       [r10],r11w
       dec       r9d
       test      eax,8000
       jne       near ptr M01_L10
       test      r9d,r9d
       je        short M01_L17
       inc       rcx
       mov       r9d,eax
       shr       r9d,8
       mov       r10,r8
       lea       r8,[r10+2]
       movzx     r9d,r9b
       mov       [r10],r9w
       test      eax,800000
       jne       short M01_L18
M01_L17:
       mov       eax,1
       jmp       near ptr M01_L28
M01_L18:
       xor       r9d,r9d
       jmp       near ptr M01_L10
M01_L19:
       mov       r10d,eax
       shr       r10d,8
       movzx     r10d,r10b
       movzx     r11d,al
       shl       r11d,6
       lea       r10d,[r10+r11-3080]
       test      eax,800000
       jne       short M01_L20
       test      eax,eax
       jge       near ptr M01_L30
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
       jne       near ptr M01_L32
M01_L22:
       test      eax,200F
       je        near ptr M01_L52
       lea       r10d,[rax-200D]
       test      r10d,200F
       je        near ptr M01_L52
       test      r9d,r9d
       je        near ptr M01_L17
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
       jge       short M01_L29
M01_L25:
       cmp       rcx,rdx
       jbe       near ptr M01_L54
M01_L26:
       sub       edx,ecx
       add       edx,4
       test      edx,edx
       jg        near ptr M01_L57
M01_L27:
       xor       eax,eax
M01_L28:
       mov       rdx,[rsp+38]
       mov       [rdx],rcx
       mov       r10,[rsp+40]
       mov       [r10],r8
       vzeroupper
       pop       rbx
       pop       rsi
       ret
M01_L29:
       test      r9d,r9d
       je        near ptr M01_L17
       shr       eax,18
       mov       [r8],ax
       inc       rcx
       add       r8,2
       dec       r9d
       jmp       short M01_L25
M01_L30:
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
M01_L31:
       cmp       rcx,rdx
       jbe       near ptr M01_L06
       jmp       short M01_L26
M01_L32:
       lea       r10d,[rax+7F7F7F10]
       test      r10d,0C0C0C0F8
       je        near ptr M01_L56
       jmp       near ptr M01_L52
M01_L33:
       cmp       rax,20
       jb        near ptr M01_L37
       lea       r11,[rax-20]
       vmovups   ymm0,[rcx]
       vptest    ymm0,ymmword ptr [7FFF5837CA40]
       jne       near ptr M01_L02
       vmovaps   ymm1,ymm0
       vpmovzxbw ymm1,xmm1
       vextracti128 xmm0,ymm0,1
       vpmovzxbw ymm0,xmm0
       vmovups   [r8],ymm1
       vmovups   [r8+20],ymm0
       lea       rbx,[r8+40]
       test      bl,1
       jne       short M01_L34
       and       rbx,0FFFFFFFFFFFFFFE0
       mov       r10,rbx
       sub       r10,r8
       shr       r10,1
       jmp       short M01_L36
M01_L34:
       mov       r10d,20
       cmp       r10,r11
       ja        near ptr M01_L02
M01_L35:
       vmovups   ymm0,[rcx+r10]
       vptest    ymm0,ymmword ptr [7FFF5837CA40]
       jne       near ptr M01_L02
       vmovaps   ymm1,ymm0
       vpmovzxbw ymm1,xmm1
       vextracti128 xmm0,ymm0,1
       vpmovzxbw ymm0,xmm0
       vmovups   [rbx],ymm1
       vmovups   [rbx+20],ymm0
       add       r10,20
       add       rbx,40
M01_L36:
       cmp       r10,r11
       jbe       short M01_L35
       jmp       near ptr M01_L02
M01_L37:
       lea       r11,[rax-10]
       vmovups   xmm0,[rcx]
       vptest    xmm0,xmmword ptr [7FFF5837CA40]
       jne       near ptr M01_L02
       vpmovzxbw xmm1,xmm0
       vpsrldq   xmm0,xmm0,8
       vpmovzxbw xmm0,xmm0
       vmovups   [r8],xmm1
       vmovups   [r8+10],xmm0
       lea       rbx,[r8+20]
       test      bl,1
       jne       short M01_L38
       and       rbx,0FFFFFFFFFFFFFFF0
       mov       r10,rbx
       sub       r10,r8
       shr       r10,1
       jmp       short M01_L40
M01_L38:
       mov       r10d,10
       cmp       r10,r11
       ja        near ptr M01_L02
M01_L39:
       vmovups   xmm0,[rcx+r10]
       vptest    xmm0,xmmword ptr [7FFF5837CA40]
       jne       near ptr M01_L02
       vpmovzxbw xmm1,xmm0
       vpsrldq   xmm0,xmm0,8
       vpmovzxbw xmm0,xmm0
       vmovups   [rbx],xmm1
       vmovups   [rbx+10],xmm0
       add       r10,10
       add       rbx,20
M01_L40:
       cmp       r10,r11
       jbe       short M01_L39
       jmp       near ptr M01_L02
M01_L41:
       lea       rsi,[r8+r10*2]
       vmovd     xmm0,ebx
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [rsi],xmm0
       add       r10,4
       cmp       r10,r11
       jbe       near ptr M01_L03
M01_L42:
       test      al,2
       je        short M01_L43
       movzx     ebx,word ptr [rcx+r10]
       test      ebx,80808080
       jne       near ptr M01_L04
       movzx     r11d,bl
       mov       [r8+r10*2],r11w
       mov       r11d,ebx
       shr       r11d,8
       mov       [r8+r10*2+2],r11w
       add       r10,2
M01_L43:
       test      al,1
       je        near ptr M01_L05
       movzx     ebx,byte ptr [rcx+r10]
       test      bl,80
       jne       near ptr M01_L05
       mov       [r8+r10*2],bx
       inc       r10
       jmp       near ptr M01_L05
M01_L44:
       movzx     eax,bl
       mov       [r8+r10*2],ax
       inc       r10
       shr       ebx,8
       jmp       near ptr M01_L04
M01_L45:
       mov       rdx,[rsp+38]
       mov       [rdx],rcx
       mov       r10,[rsp+40]
       mov       [r10],r8
       xor       eax,eax
       vzeroupper
       pop       rbx
       pop       rsi
       ret
M01_L46:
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
       jbe       short M01_L47
       mov       r10d,r9d
M01_L47:
       shr       r10d,3
       xor       r11d,r11d
       jmp       short M01_L49
M01_L48:
       mov       eax,[rcx]
       mov       ebx,[rcx+4]
       mov       esi,eax
       or        esi,ebx
       test      esi,80808080
       jne       short M01_L50
       add       rcx,8
       vmovd     xmm0,eax
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       vmovd     xmm0,ebx
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8+8],xmm0
       add       r8,10
       inc       r11d
M01_L49:
       cmp       r11d,r10d
       jb        short M01_L48
       jmp       near ptr M01_L55
M01_L50:
       test      eax,80808080
       jne       short M01_L51
       vmovd     xmm0,eax
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       mov       eax,ebx
       add       rcx,4
       add       r8,8
       add       r9d,0FFFFFFFC
M01_L51:
       shl       r11d,3
       sub       r9d,r11d
       jmp       near ptr M01_L08
M01_L52:
       mov       eax,3
       jmp       near ptr M01_L28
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
       jmp       near ptr M01_L31
M01_L56:
       movzx     r10d,ax
       ror       r10d,8
       add       r10d,0FFFFF70
       cmp       r10d,3FFFFFF
       ja        near ptr M01_L52
       cmp       r9d,2
       jl        near ptr M01_L17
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
       jmp       near ptr M01_L31
M01_L57:
       movzx     eax,byte ptr [rcx]
       cmp       eax,7F
       ja        short M01_L59
       test      r9d,r9d
       je        near ptr M01_L17
       mov       [r8],ax
       inc       rcx
       add       r8,2
       dec       edx
M01_L58:
       dec       r9d
       jmp       near ptr M01_L61
M01_L59:
       add       eax,0FFFFFF3E
       cmp       al,1D
       ja        short M01_L60
       cmp       edx,2
       jl        near ptr M01_L64
       movzx     r10d,byte ptr [rcx+1]
       lea       r11d,[r10-80]
       movzx     r11d,r11b
       cmp       r11d,3F
       jg        near ptr M01_L52
       test      r9d,r9d
       je        near ptr M01_L17
       shl       eax,6
       add       eax,r10d
       mov       [r8],ax
       add       rcx,2
       add       r8,2
       add       edx,0FFFFFFFE
       jmp       short M01_L58
M01_L60:
       cmp       al,2D
       ja        near ptr M01_L63
       cmp       edx,3
       jl        near ptr M01_L62
       movzx     r10d,byte ptr [rcx+1]
       movzx     r11d,byte ptr [rcx+2]
       lea       ebx,[r10-80]
       movzx     ebx,bl
       cmp       ebx,3F
       jg        near ptr M01_L52
       lea       ebx,[r11-80]
       movzx     ebx,bl
       cmp       ebx,3F
       jg        near ptr M01_L52
       shl       eax,0C
       shl       r10d,6
       add       eax,r10d
       cmp       eax,20800
       jb        near ptr M01_L52
       add       eax,0FFFD2800
       cmp       eax,800
       jb        near ptr M01_L52
       test      r9d,r9d
       je        near ptr M01_L17
       add       r11d,eax
       add       r11d,0D780
       mov       [r8],r11w
       add       rcx,3
       add       r8,2
       add       edx,0FFFFFFFD
       jmp       near ptr M01_L58
M01_L61:
       test      edx,edx
       jg        near ptr M01_L57
       jmp       near ptr M01_L27
M01_L62:
       cmp       edx,2
       jl        near ptr M01_L64
       movzx     edx,byte ptr [rcx+1]
       lea       r10d,[rdx-80]
       movzx     r10d,r10b
       cmp       r10d,3F
       jg        near ptr M01_L52
       shl       eax,6
       add       eax,edx
       cmp       eax,820
       jb        near ptr M01_L52
       add       eax,0FFFFF4A0
       cmp       eax,1F
       ja        short M01_L64
       jmp       near ptr M01_L52
M01_L63:
       cmp       al,32
       ja        near ptr M01_L52
       cmp       edx,2
       jl        short M01_L64
       movzx     r10d,byte ptr [rcx+1]
       lea       r9d,[r10-80]
       movzx     r9d,r9b
       cmp       r9d,3F
       jg        near ptr M01_L52
       shl       eax,6
       lea       eax,[rax+r10-0C10]
       cmp       eax,0FF
       ja        near ptr M01_L52
       cmp       edx,3
       jl        short M01_L64
       movzx     eax,byte ptr [rcx+2]
       add       eax,0FFFFFF80
       movzx     eax,al
       cmp       eax,3F
       jg        near ptr M01_L52
       cmp       edx,4
       jl        short M01_L64
       movzx     eax,byte ptr [rcx+3]
       add       eax,0FFFFFF80
       movzx     eax,al
       cmp       eax,3F
       jle       near ptr M01_L17
       jmp       near ptr M01_L52
M01_L64:
       mov       eax,2
       jmp       near ptr M01_L28
; Total bytes of code 2574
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
       jne       short M02_L01
       cmp       [rax],ecx
       jle       short M02_L03
       mov       rax,[rax+8]
       cmp       [rax],al
       add       edx,0FFFFFFFE
       movsxd    rcx,edx
       mov       rax,[rax+rcx*8+10]
       test      rax,rax
       je        short M02_L03
M02_L00:
       add       rsp,20
       pop       rbx
       ret
M02_L01:
       mov       ecx,ebx
       sar       ecx,18
       cmp       ecx,2
       jne       short M02_L02
       movsxd    rcx,edx
       add       rax,rcx
       jmp       short M02_L00
M02_L02:
       cmp       [rax+4],edx
       jle       short M02_L03
       mov       rcx,[rax+10]
       movsxd    rax,edx
       mov       rcx,[rcx+rax*8]
       test      rcx,rcx
       je        short M02_L03
       mov       rax,[rcx]
       test      rax,rax
       je        short M02_L03
       jmp       short M02_L00
M02_L03:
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
       jne       short M03_L00
       mov       rcx,7FFF5874ED6C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M03_L00:
       mov       rcx,7FFF5874ED68
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFF584DE820]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 80
```
```assembly
; System.Threading.Monitor.Enter(System.Object)
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       test      rbx,rbx
       je        short M04_L01
       mov       rcx,rbx
       call      qword ptr [7FFFB6551BE0]
       test      eax,eax
       je        short M04_L00
       add       rsp,20
       pop       rbx
       ret
M04_L00:
       mov       rcx,rbx
       lea       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       add       rsp,20
       pop       rbx
       jmp       qword ptr [rax]
M04_L01:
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
       je        short M05_L00
       mov       rcx,rbx
       call      00007FFFB7F7DE90
       test      eax,eax
       jne       short M05_L01
       add       rsp,20
       pop       rbx
       ret
M05_L00:
       xor       ecx,ecx
       call      qword ptr [7FFF586F6C10]
       int       3
M05_L01:
       mov       ecx,eax
       mov       rdx,rbx
       add       rsp,20
       pop       rbx
       jmp       qword ptr [7FFF586F68B0]
; Total bytes of code 56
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
       jmp       qword ptr [7FFF58305C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```
```assembly
; System.ArgumentOutOfRangeException.ThrowIfNegative[[System.Int32, System.Private.CoreLib]](Int32, System.String)
       sub       rsp,28
       test      ecx,ecx
       jl        short M07_L00
       add       rsp,28
       ret
M07_L00:
       call      qword ptr [7FFFB6561910]
       int       3
; Total bytes of code 20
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
       je        short M08_L01
M08_L00:
       mov       rax,rsi
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M08_L01:
       call      qword ptr [7FFFB653A0A0]
       mov       rdi,rax
       mov       rbp,[rdi+8]
       test      rbp,rbp
       jne       short M08_L02
       call      qword ptr [7FFFB6544E08]
       mov       rbp,rax
       mov       rdx,[rdi]
       mov       rcx,rbp
       call      qword ptr [7FFFB6549990]
       lea       rcx,[rdi+8]
       mov       rdx,rbp
       call      qword ptr [7FFFB6538FE8]; CORINFO_HELP_ASSIGN_REF
M08_L02:
       call      qword ptr [7FFFB6543658]
       mov       rdi,rax
       lea       rcx,[rdi+10]
       mov       rdx,rbp
       call      qword ptr [7FFFB6538FE8]; CORINFO_HELP_ASSIGN_REF
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFFB6554558]
       test      rax,rax
       je        short M08_L04
M08_L03:
       mov       [rsp+20],rax
       mov       rax,[rsp+20]
       mov       [rdi+18],rax
       jmp       short M08_L00
M08_L04:
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFFB6554560]
       jmp       short M08_L03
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

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.Utf8CharEnumeratorBenchmarks.Foreach_Utf8StringView_RuneEnumerator()
;         var view = ReadOnlyUtf8StringView.FromUtf8Span(_utf8Bytes);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         int sum = 0;
;         ^^^^^^^^^^^^
;         foreach (Rune r in view.EnumerateRunes())
;                            ^^^^^^^^^^^^^^^^^^^^^
;             sum += r.Value;
;             ^^^^^^^^^^^^^^^
;         return sum;
;         ^^^^^^^^^^^
       sub       rsp,28
       mov       rax,[rcx+8]
       test      rax,rax
       je        short M00_L04
       lea       rcx,[rax+10]
       mov       eax,[rax+8]
M00_L00:
       xor       edx,edx
M00_L01:
       test      eax,eax
       je        short M00_L03
       movzx     r8d,byte ptr [rcx]
       cmp       r8d,7F
       ja        short M00_L05
       mov       r10d,1
M00_L02:
       cmp       r10d,eax
       ja        near ptr M00_L09
       mov       r9d,r10d
       add       rcx,r9
       sub       eax,r10d
       add       edx,r8d
       jmp       short M00_L01
M00_L03:
       mov       eax,edx
       add       rsp,28
       ret
M00_L04:
       xor       ecx,ecx
       xor       eax,eax
       jmp       short M00_L00
M00_L05:
       mov       r10d,1
       lea       r9d,[r8-0C2]
       cmp       r9d,32
       ja        near ptr M00_L08
       add       r8d,0FFFFFF3E
       shl       r8d,6
       cmp       eax,1
       jle       near ptr M00_L07
       movzx     r9d,byte ptr [rcx+1]
       movsx     r9,r9b
       cmp       r9d,0FFFFFFC0
       jge       near ptr M00_L08
       lea       r8d,[r8+r9+100]
       cmp       r8d,800
       jb        near ptr M00_L06
       lea       r9d,[r8-820]
       cmp       r9d,4EF
       ja        near ptr M00_L08
       lea       r9d,[r8-0B60]
       cmp       r9d,1F
       jbe       short M00_L08
       lea       r9d,[r8-0C00]
       cmp       r9d,0F
       jbe       short M00_L08
       mov       r10d,2
       cmp       eax,2
       jle       short M00_L07
       movzx     r9d,byte ptr [rcx+2]
       movsx     r9,r9b
       cmp       r9d,0FFFFFFC0
       jge       short M00_L08
       shl       r8d,6
       lea       r8d,[r8+r9-1FF80]
       cmp       r8d,0FFFF
       jbe       short M00_L06
       mov       r10d,3
       cmp       eax,3
       jle       short M00_L07
       movzx     r9d,byte ptr [rcx+3]
       movsx     r9,r9b
       cmp       r9d,0FFFFFFC0
       jge       short M00_L08
       shl       r8d,6
       lea       r8d,[r8+r9-3FFF80]
M00_L06:
       inc       r10d
       jmp       near ptr M00_L02
M00_L07:
       mov       r8d,0FFFD
       jmp       near ptr M00_L02
M00_L08:
       jmp       short M00_L07
M00_L09:
       call      qword ptr [7FFF584C7D50]
       int       3
; Total bytes of code 320
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.Utf8CharEnumeratorBenchmarks.Foreach_Utf8StringView_CharEnumerator()
;         var view = ReadOnlyUtf8StringView.FromUtf8Span(_utf8Bytes);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         int sum = 0;
;         ^^^^^^^^^^^^
;         foreach (char c in view.EnumerateChars())
;                            ^^^^^^^^^^^^^^^^^^^^^
;             sum += c;
;             ^^^^^^^^^
;         return sum;
;         ^^^^^^^^^^^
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
       mov       rdx,[rcx+8]
       test      rdx,rdx
       je        short M00_L06
       lea       rbx,[rdx+10]
       mov       esi,[rdx+8]
M00_L00:
       xor       edi,edi
       xor       ebp,ebp
       xor       r14d,r14d
M00_L01:
       xor       edx,edx
       mov       [rsp+40],edx
       test      r14d,r14d
       jne       short M00_L07
       test      esi,esi
       je        short M00_L05
       movzx     edx,byte ptr [rbx]
       cmp       edx,7F
       ja        short M00_L08
       mov       r8d,1
M00_L02:
       mov       ecx,edx
M00_L03:
       cmp       r8d,esi
       ja        near ptr M00_L13
       mov       edx,r8d
       add       rbx,rdx
       sub       esi,r8d
       cmp       ecx,0FFFF
       ja        near ptr M00_L12
       movzx     r15d,cx
M00_L04:
       add       edi,r15d
       jmp       short M00_L01
M00_L05:
       mov       eax,edi
       add       rsp,48
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M00_L06:
       xor       ebx,ebx
       xor       esi,esi
       jmp       short M00_L00
M00_L07:
       mov       r15d,ebp
       xor       r14d,r14d
       jmp       short M00_L04
M00_L08:
       mov       r8d,1
       lea       ecx,[rdx-0C2]
       cmp       ecx,32
       ja        near ptr M00_L11
       add       edx,0FFFFFF3E
       shl       edx,6
       cmp       esi,1
       jle       near ptr M00_L10
       movzx     ecx,byte ptr [rbx+1]
       movsx     rcx,cl
       cmp       ecx,0FFFFFFC0
       jge       near ptr M00_L11
       lea       edx,[rdx+rcx+100]
       cmp       edx,800
       jb        short M00_L09
       lea       ecx,[rdx-820]
       cmp       ecx,4EF
       ja        short M00_L11
       lea       ecx,[rdx-0B60]
       cmp       ecx,1F
       jbe       short M00_L11
       lea       ecx,[rdx-0C00]
       cmp       ecx,0F
       jbe       short M00_L11
       mov       r8d,2
       cmp       esi,2
       jle       short M00_L10
       movzx     ecx,byte ptr [rbx+2]
       movsx     rcx,cl
       cmp       ecx,0FFFFFFC0
       jge       short M00_L11
       shl       edx,6
       lea       edx,[rdx+rcx-1FF80]
       cmp       edx,0FFFF
       jbe       short M00_L09
       mov       r8d,3
       cmp       esi,3
       jle       short M00_L10
       movzx     ecx,byte ptr [rbx+3]
       movsx     rcx,cl
       cmp       ecx,0FFFFFFC0
       jge       short M00_L11
       shl       edx,6
       lea       edx,[rdx+rcx-3FFF80]
M00_L09:
       inc       r8d
       jmp       near ptr M00_L02
M00_L10:
       mov       ecx,0FFFD
       jmp       near ptr M00_L03
M00_L11:
       jmp       short M00_L10
M00_L12:
       xor       edx,edx
       mov       [rsp+40],edx
       mov       word ptr [rsp+40],0
       mov       word ptr [rsp+42],0
       lea       rdx,[rsp+40]
       mov       [rsp+28],rdx
       mov       dword ptr [rsp+30],2
       lea       rdx,[rsp+28]
       lea       r8,[rsp+38]
       call      qword ptr [7FFF586C6058]
       test      eax,eax
       je        short M00_L14
       movzx     r15d,word ptr [rsp+40]
       movzx     ebp,word ptr [rsp+42]
       mov       r14d,1
       jmp       near ptr M00_L04
M00_L13:
       call      qword ptr [7FFF584A7D50]
       int       3
M00_L14:
       call      qword ptr [7FFF586C6070]
       int       3
; Total bytes of code 453
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.Utf8CharEnumeratorBenchmarks.Baseline_ArrayPool_EncodingGetChars()
;         int maxChars = Encoding.UTF8.GetMaxCharCount(_utf8Bytes.Length);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         char[] rented = ArrayPool<char>.Shared.Rent(maxChars);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             int charCount = Encoding.UTF8.GetChars(_utf8Bytes, 0, _utf8Bytes.Length, rented, 0);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             int sum = 0;
;             ^^^^^^^^^^^^
;             for (int i = 0; i < charCount; i++)
;                  ^^^^^^^^^
;                 sum += rented[i];
;                 ^^^^^^^^^^^^^^^^^
;             return sum;
;             ^^^^^^^^^^^
;     }
;     ^
;             ArrayPool<char>.Shared.Return(rented);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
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
       sub       rsp,0B8
       lea       rbp,[rsp+0F0]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-70],ymm4
       vmovdqa   xmmword ptr [rbp-50],xmm4
       xor       eax,eax
       mov       [rbp-40],rax
       mov       rbx,rcx
       mov       rcx,182E8000108
       mov       rsi,[rcx]
       mov       rcx,[rbx+8]
       mov       ecx,[rcx+8]
       cmp       ecx,7FFFFFFE
       ja        near ptr M00_L15
       inc       ecx
       mov       edi,ecx
       mov       rcx,182E80002B0
       mov       r14,[rcx]
       mov       r15,r14
       mov       rcx,182E80002B8
       mov       r13,[rcx]
       lea       ecx,[rdi-1]
       or        ecx,0F
       xor       r12d,r12d
       lzcnt     r12d,ecx
       xor       r12d,1F
       add       r12d,0FFFFFFFD
       mov       rcx,gs:[58]
       mov       rcx,[rcx+30]
       cmp       dword ptr [rcx+238],3
       jle       near ptr M00_L16
       mov       rcx,[rcx+240]
       mov       rax,[rcx+18]
       test      rax,rax
       je        near ptr M00_L16
M00_L00:
       mov       rcx,[rax+10]
       test      rcx,rcx
       je        near ptr M00_L18
       mov       eax,[rcx+8]
       cmp       eax,r12d
       jbe       near ptr M00_L18
       mov       eax,r12d
       shl       rax,4
       mov       rdx,[rcx+rax+10]
       test      rdx,rdx
       je        near ptr M00_L18
       xor       r8d,r8d
       mov       [rcx+rax+10],r8
       cmp       byte ptr [r13+9D],0
       jne       near ptr M00_L17
M00_L01:
       mov       [rbp-90],rdx
       mov       rcx,[rbx+8]
       mov       rbx,rcx
       mov       edi,[rcx+8]
       test      rdx,rdx
       je        near ptr M00_L08
       mov       ecx,[rbx+8]
       cmp       ecx,edi
       jl        near ptr M00_L09
       mov       r14d,[rdx+8]
       mov       [rbp-58],rbx
       test      ecx,ecx
       je        near ptr M00_L10
       add       rbx,10
M00_L02:
       mov       [rbp-60],rdx
       test      r14d,r14d
       je        near ptr M00_L11
       add       rdx,10
       mov       r15,rdx
M00_L03:
       mov       r13d,r14d
       lea       rcx,[rbp-68]
       mov       [rsp+20],rcx
       lea       rcx,[rbp-70]
       mov       [rsp+28],rcx
       mov       rcx,rbx
       mov       edx,edi
       mov       r8,r15
       mov       r9d,r13d
       call      qword ptr [7FFF584B4E70]; System.Text.Unicode.Utf8Utility.TranscodeToUtf16(Byte*, Int32, Char*, Int32, Byte* ByRef, Char* ByRef)
       mov       ecx,[rbp-68]
       sub       ecx,ebx
       mov       rax,[rbp-70]
       sub       rax,r15
       mov       r10,rax
       shr       r10,3F
       add       rax,r10
       sar       rax,1
       cmp       ecx,edi
       jne       near ptr M00_L12
M00_L04:
       xor       ecx,ecx
       mov       [rbp-58],rcx
       mov       [rbp-60],rcx
       xor       ecx,ecx
       xor       edx,edx
       test      eax,eax
       jle       short M00_L06
       cmp       r14d,eax
       jl        short M00_L07
       mov       r8,[rbp-90]
       lea       rdx,[r8+10]
M00_L05:
       movzx     r10d,word ptr [rdx]
       add       ecx,r10d
       add       rdx,2
       dec       eax
       jne       short M00_L05
M00_L06:
       mov       r8,[rbp-90]
       mov       [rbp-3C],ecx
       jmp       near ptr M00_L14
M00_L07:
       cmp       edx,r14d
       jae       short M00_L13
       mov       r10d,edx
       mov       r8,[rbp-90]
       movzx     r10d,word ptr [r8+r10*2+10]
       add       r10d,ecx
       mov       ecx,r10d
       inc       edx
       cmp       edx,eax
       jl        short M00_L07
       jmp       short M00_L06
M00_L08:
       mov       ecx,0E
       mov       edx,31
       call      qword ptr [7FFF586D43A8]
       int       3
M00_L09:
       mov       ecx,0A
       mov       edx,3
       call      qword ptr [7FFF58645890]
       int       3
M00_L10:
       xor       ebx,ebx
       jmp       near ptr M00_L02
M00_L11:
       xor       r15d,r15d
       jmp       near ptr M00_L03
M00_L12:
       mov       [rsp+20],r13d
       mov       [rsp+28],ecx
       mov       [rsp+30],eax
       mov       dword ptr [rsp+38],1
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r8d,edi
       mov       r9,r15
       call      qword ptr [7FFF586D61C0]
       jmp       near ptr M00_L04
M00_L13:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L14:
       call      M00_L38
       nop
       mov       eax,[rbp-3C]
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
M00_L15:
       call      qword ptr [7FFF586D6A00]
       int       3
M00_L16:
       mov       ecx,3
       call      qword ptr [7FFF586D43C0]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       near ptr M00_L00
M00_L17:
       mov       [rbp-98],rdx
       mov       rcx,rdx
       call      qword ptr [7FFF586D4480]
       mov       r15d,eax
       mov       rdi,[rbp-98]
       mov       eax,[rdi+8]
       mov       [rbp-4C],eax
       mov       rcx,r14
       call      qword ptr [7FFF586D4480]
       mov       r9d,eax
       mov       [rsp+20],r12d
       mov       edx,r15d
       mov       r8d,[rbp-4C]
       mov       rcx,r13
       call      qword ptr [7FFF586D6A18]
       mov       rdx,rdi
       jmp       near ptr M00_L01
M00_L18:
       mov       rcx,[r15+10]
       cmp       [rcx+8],r12d
       jbe       near ptr M00_L31
       mov       eax,r12d
       mov       rcx,[rcx+rax*8+10]
       test      rcx,rcx
       je        near ptr M00_L30
       mov       rdi,[rcx+8]
       mov       rcx,offset MT_System.Threading.ProcessorIdCache
       call      qword ptr [7FFF582E5740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       cmp       byte ptr [7FFF5822B0FC],0
       je        short M00_L19
       call      qword ptr [7FFF586D4408]
       mov       r14d,eax
       jmp       short M00_L21
M00_L19:
       mov       ecx,5
       call      qword ptr [7FFF586D4420]
       mov       r14d,[rax+10]
       mov       ecx,5
       call      qword ptr [7FFF586D4420]
       lea       ecx,[r14-1]
       mov       [rax+10],ecx
       movzx     eax,r14w
       test      eax,eax
       jne       short M00_L20
       call      qword ptr [7FFF586D4438]
       mov       r14d,eax
       jmp       short M00_L21
M00_L20:
       sar       r14d,10
M00_L21:
       mov       rcx,offset MT_System.Buffers.SharedArrayPoolStatics
       call      qword ptr [7FFF582E5740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       eax,r14d
       xor       edx,edx
       div       dword ptr [7FFF5822B0F0]
       mov       r14d,edx
       xor       eax,eax
       jmp       near ptr M00_L25
M00_L22:
       cmp       r14d,[rdi+8]
       jae       near ptr M00_L36
       mov       ecx,r14d
       mov       rdx,[rdi+rcx*8+10]
       mov       [rbp-0A8],rdx
       cmp       [rdx],dl
       xor       r8d,r8d
       mov       [rbp-0A0],r8
       mov       rcx,rdx
       call      qword ptr [7FFF585BF9D8]; System.Threading.Monitor.Enter(System.Object)
       mov       rdx,[rbp-0A8]
       mov       rcx,[rdx+8]
       mov       eax,[rdx+10]
       dec       eax
       cmp       [rcx+8],eax
       jbe       short M00_L23
       mov       r8d,eax
       mov       r8,[rcx+r8*8+10]
       mov       [rbp-0A0],r8
       mov       r10d,eax
       xor       r9d,r9d
       mov       [rcx+r10*8+10],r9
       mov       [rdx+10],eax
M00_L23:
       mov       rcx,rdx
       call      qword ptr [7FFF582E6820]; System.Threading.Monitor.Exit(System.Object)
       mov       rcx,[rbp-0A0]
       test      rcx,rcx
       jne       short M00_L26
       inc       r14d
       cmp       [rdi+8],r14d
       jne       short M00_L24
       xor       r14d,r14d
M00_L24:
       mov       eax,[rbp-50]
       inc       eax
M00_L25:
       mov       [rbp-50],eax
       cmp       [rdi+8],eax
       jg        near ptr M00_L22
       jmp       short M00_L27
M00_L26:
       mov       rdi,rcx
       jmp       short M00_L28
M00_L27:
       xor       edi,edi
M00_L28:
       test      rdi,rdi
       je        short M00_L30
       cmp       byte ptr [r13+9D],0
       je        short M00_L29
       mov       rcx,rdi
       call      qword ptr [7FFF586D4480]
       mov       r14d,eax
       mov       eax,[rdi+8]
       mov       [rbp-48],eax
       mov       rcx,r15
       call      qword ptr [7FFF586D4480]
       mov       r9d,eax
       mov       [rsp+20],r12d
       mov       edx,r14d
       mov       r8d,[rbp-48]
       mov       rcx,r13
       call      qword ptr [7FFF586D6A18]
       mov       rdx,rdi
       jmp       near ptr M00_L01
M00_L29:
       mov       rdx,rdi
       jmp       near ptr M00_L01
M00_L30:
       mov       ecx,10
       shlx      edi,ecx,r12d
       jmp       short M00_L33
M00_L31:
       test      edi,edi
       jne       short M00_L32
       mov       rcx,offset MT_System.Array+EmptyArray<System.Char>
       call      qword ptr [7FFF582E5728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,182E8001338
       mov       rdx,[rcx]
       jmp       near ptr M00_L01
M00_L32:
       mov       ecx,edi
       mov       rdx,182A42B1AF8
       call      qword ptr [7FFF585BC510]; System.ArgumentOutOfRangeException.ThrowIfNegative[[System.Int32, System.Private.CoreLib]](Int32, System.String)
M00_L33:
       cmp       edi,400
       jge       short M00_L34
       movsxd    rdx,edi
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rdi,rax
       jmp       short M00_L35
M00_L34:
       mov       ecx,edi
       xor       edx,edx
       call      qword ptr [7FFF58646BC8]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       rdi,rax
M00_L35:
       cmp       byte ptr [r13+9D],0
       je        near ptr M00_L37
       cmp       [rdi],dil
       mov       rcx,rdi
       call      qword ptr [7FFF586D4480]
       mov       r14d,eax
       mov       eax,[rdi+8]
       mov       [rbp-40],eax
       mov       rcx,r15
       call      qword ptr [7FFF586D4480]
       mov       r9d,eax
       mov       dword ptr [rsp+20],0FFFFFFFF
       mov       edx,r14d
       mov       r8d,[rbp-40]
       mov       rcx,r13
       call      qword ptr [7FFF586D6A18]
       mov       eax,[rdi+8]
       mov       [rbp-44],eax
       mov       rcx,r15
       call      qword ptr [7FFF586D4480]
       mov       r9d,eax
       mov       rcx,[r15+10]
       mov       edx,1
       mov       r8d,2
       cmp       [rcx+8],r12d
       cmovg     edx,r8d
       mov       dword ptr [rsp+20],0FFFFFFFF
       mov       [rsp+28],edx
       mov       rcx,r13
       mov       edx,r14d
       mov       r8d,[rbp-44]
       call      qword ptr [7FFF586D6A30]
       mov       rdx,rdi
       jmp       near ptr M00_L01
M00_L36:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L37:
       mov       rdx,rdi
       jmp       near ptr M00_L01
M00_L38:
       sub       rsp,48
       mov       rcx,182E80002B0
       mov       rbx,[rcx]
       cmp       qword ptr [rbp-90],0
       jne       short M00_L39
       mov       ecx,2
       call      qword ptr [7FFF582EFD38]
       int       3
M00_L39:
       mov       r8,[rbp-90]
       mov       r14d,[r8+8]
       lea       ecx,[r14-1]
       or        ecx,0F
       xor       esi,esi
       lzcnt     esi,ecx
       xor       esi,1F
       add       esi,0FFFFFFFD
       mov       rcx,gs:[58]
       mov       rcx,[rcx+30]
       cmp       dword ptr [rcx+238],3
       jle       short M00_L40
       mov       r8,[rbp-90]
       mov       rcx,[rcx+240]
       mov       rax,[rcx+18]
       test      rax,rax
       jne       short M00_L41
M00_L40:
       mov       ecx,3
       call      qword ptr [7FFF586D43C0]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       mov       r8,[rbp-90]
M00_L41:
       mov       rax,[rax+10]
       test      rax,rax
       jne       short M00_L42
       mov       rcx,rbx
       call      qword ptr [7FFF584B5EF0]; System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].InitializeTlsBucketsAndTrimming()
       mov       r8,[rbp-90]
M00_L42:
       xor       edi,edi
       mov       r15d,1
       mov       ecx,[rax+8]
       cmp       ecx,esi
       jbe       near ptr M00_L60
       mov       edi,1
       mov       ecx,10
       shlx      ecx,ecx,esi
       cmp       r14d,ecx
       je        short M00_L43
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       call      qword ptr [7FFF586D43D8]
       mov       rbx,rax
       mov       ecx,29B
       mov       rdx,7FFF58224000
       call      qword ptr [7FFF582EF210]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,r14
       call      qword ptr [7FFF585B7EE8]
       mov       rcx,r14
       call      CORINFO_HELP_THROW
       int       3
M00_L43:
       mov       ecx,esi
       shl       rcx,4
       lea       r13,[rax+rcx+10]
       mov       r12,[r13]
       mov       rcx,r13
       mov       rdx,r8
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       [r13+8],ecx
       test      r12,r12
       je        near ptr M00_L60
       mov       rcx,[rbx+10]
       cmp       esi,[rcx+8]
       jae       near ptr M00_L63
       mov       edx,esi
       mov       rax,[rcx+rdx*8+10]
       test      rax,rax
       jne       short M00_L44
       mov       rcx,rbx
       mov       edx,esi
       call      qword ptr [7FFF586D43F0]
M00_L44:
       mov       r15,[rax+8]
       test      byte ptr [7FFF586CF560],1
       jne       short M00_L45
       mov       rcx,offset MT_System.Threading.ProcessorIdCache
       call      qword ptr [7FFF582E5740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
M00_L45:
       cmp       byte ptr [7FFF5822B0FC],0
       je        short M00_L46
       call      qword ptr [7FFF586D4408]
       mov       r13d,eax
       jmp       short M00_L48
M00_L46:
       mov       ecx,5
       call      qword ptr [7FFF586D4420]
       mov       r13d,[rax+10]
       mov       ecx,5
       call      qword ptr [7FFF586D4420]
       lea       ecx,[r13-1]
       mov       [rax+10],ecx
       movzx     eax,r13w
       test      eax,eax
       jne       short M00_L47
       call      qword ptr [7FFF586D4438]
       mov       r13d,eax
       jmp       short M00_L48
M00_L47:
       sar       r13d,10
M00_L48:
       test      byte ptr [7FFF586CF3F0],1
       jne       short M00_L49
       mov       rcx,offset MT_System.Buffers.SharedArrayPoolStatics
       call      qword ptr [7FFF582E5740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
M00_L49:
       mov       eax,r13d
       xor       edx,edx
       div       dword ptr [7FFF5822B0F0]
       mov       r13d,edx
       mov       eax,[r15+8]
       mov       [rbp-80],eax
       test      eax,eax
       jle       near ptr M00_L59
       mov       [rbp-84],eax
M00_L50:
       cmp       r13d,eax
       jae       near ptr M00_L63
       mov       ecx,r13d
       mov       r8,[r15+rcx*8+10]
       mov       [rbp-0B0],r8
       cmp       [r8],r8b
       xor       r10d,r10d
       mov       [rbp-78],r10d
       mov       rcx,r8
       call      00007FFFB7F7DF70
       test      eax,eax
       jne       short M00_L51
       mov       rcx,[rbp-0B0]
       call      qword ptr [7FFF586D4450]
M00_L51:
       mov       rax,[rbp-0B0]
       mov       rcx,[rax+8]
       mov       r8d,[rax+10]
       mov       [rbp-7C],r8d
       cmp       [rcx+8],r8d
       jbe       short M00_L53
       test      r8d,r8d
       jne       short M00_L55
       xor       edx,edx
       mov       [rax+14],edx
M00_L52:
       movsxd    rdx,r8d
       lea       rcx,[rcx+rdx*8+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rbp-7C]
       inc       ecx
       mov       rax,[rbp-0B0]
       mov       [rax+10],ecx
       mov       dword ptr [rbp-78],1
M00_L53:
       mov       rcx,rax
       call      00007FFFB7F7DE90
       test      eax,eax
       je        short M00_L54
       mov       ecx,eax
       mov       rdx,[rbp-0B0]
       call      qword ptr [7FFF586D4468]
M00_L54:
       cmp       dword ptr [rbp-78],0
       je        short M00_L56
       jmp       short M00_L58
M00_L55:
       jmp       short M00_L52
M00_L56:
       inc       r13d
       mov       ecx,[rbp-80]
       cmp       ecx,r13d
       jne       short M00_L57
       xor       r13d,r13d
M00_L57:
       mov       edx,[rbp-84]
       dec       edx
       mov       [rbp-84],edx
       mov       eax,ecx
       jne       near ptr M00_L50
       jmp       short M00_L59
M00_L58:
       mov       r15d,1
       jmp       short M00_L60
M00_L59:
       xor       r15d,r15d
M00_L60:
       mov       r8,[rbp-90]
       mov       rcx,182E80002B8
       mov       r13,[rcx]
       cmp       byte ptr [r13+9D],0
       je        near ptr M00_L64
       test      r14d,r14d
       je        near ptr M00_L64
       mov       rcx,r8
       call      qword ptr [7FFF586D4480]
       mov       r12d,eax
       mov       [rbp-74],r14d
       mov       rcx,rbx
       call      qword ptr [7FFF586D4480]
       mov       [rsp+20],eax
       mov       rcx,r13
       mov       r8d,r12d
       mov       r9d,[rbp-74]
       mov       edx,3
       call      qword ptr [7FFF586D4498]
       test      r15d,edi
       jne       short M00_L64
       mov       rcx,[rbp-90]
       call      qword ptr [7FFF586D4480]
       mov       r15d,eax
       mov       rcx,rbx
       call      qword ptr [7FFF586D4480]
       mov       r9d,eax
       test      edi,edi
       jne       short M00_L61
       mov       ecx,0FFFFFFFF
       mov       edx,1
       jmp       short M00_L62
M00_L61:
       mov       ecx,esi
       xor       edx,edx
M00_L62:
       mov       [rsp+20],ecx
       mov       [rsp+28],edx
       mov       rcx,r13
       mov       edx,r15d
       mov       r8d,r14d
       call      qword ptr [7FFF586D44B0]
       jmp       short M00_L64
M00_L63:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L64:
       add       rsp,48
       ret
; Total bytes of code 2307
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
       jb        near ptr M01_L02
       cmp       rax,40
       jb        near ptr M01_L08
       lea       r11,[rax-40]
       vmovups   zmm0,[rcx]
       vbroadcastss zmm1,dword ptr [7FFF5835CCA0]
       vptestmd  k1,zmm0,zmm1
       kortestw  k1,k1
       xchg      ax,ax
       jne       near ptr M01_L02
       vmovaps   zmm2,zmm0
       vpmovzxbw zmm2,ymm2
       vextracti32x8 ymm0,zmm0,1
       vpmovzxbw zmm0,ymm0
       vmovups   [r8],zmm2
       vmovups   [r8+40],zmm0
       lea       rbx,[r8+80]
       test      bl,1
       jne       near ptr M01_L04
       and       rbx,0FFFFFFFFFFFFFFC0
       mov       r10,rbx
       sub       r10,r8
       shr       r10,1
M01_L00:
       cmp       r10,r11
       ja        short M01_L02
M01_L01:
       vmovups   zmm0,[rcx+r10]
       vptestmd  k1,zmm0,zmm1
       kortestw  k1,k1
       xchg      ax,ax
       jne       short M01_L02
       vmovaps   zmm2,zmm0
       vpmovzxbw zmm2,ymm2
       vextracti32x8 ymm0,zmm0,1
       vpmovzxbw zmm0,ymm0
       vmovups   [rbx],zmm2
       vmovups   [rbx+40],zmm0
       add       r10,40
       add       rbx,80
       cmp       r10,r11
       jbe       short M01_L01
M01_L02:
       sub       rax,r10
       cmp       rax,4
       jb        short M01_L05
       lea       r11,[r10+rax-4]
       mov       ebx,[rcx+r10]
       test      ebx,80808080
       jne       near ptr M01_L18
       nop       word ptr [rax+rax]
M01_L03:
       lea       rsi,[r8+r10*2]
       vmovd     xmm0,ebx
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [rsi],xmm0
       add       r10,4
       cmp       r10,r11
       ja        short M01_L05
       mov       ebx,[rcx+r10]
       test      ebx,80808080
       jne       near ptr M01_L18
       jmp       short M01_L03
M01_L04:
       mov       r10d,40
       jmp       near ptr M01_L00
M01_L05:
       test      al,2
       jne       near ptr M01_L16
M01_L06:
       test      al,1
       jne       near ptr M01_L17
M01_L07:
       add       rcx,r10
       lea       r8,[r8+r10*2]
       cmp       r10d,edx
       jne       near ptr M01_L19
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
       cmp       rax,20
       jb        near ptr M01_L12
       lea       r11,[rax-20]
       vmovups   ymm0,[rcx]
       vptest    ymm0,ymmword ptr [7FFF5835CCC0]
       jne       near ptr M01_L02
       vmovaps   ymm1,ymm0
       vpmovzxbw ymm1,xmm1
       vextracti128 xmm0,ymm0,1
       vpmovzxbw ymm0,xmm0
       vmovups   [r8],ymm1
       vmovups   [r8+20],ymm0
       lea       rbx,[r8+40]
       test      bl,1
       jne       short M01_L09
       and       rbx,0FFFFFFFFFFFFFFE0
       mov       r10,rbx
       sub       r10,r8
       shr       r10,1
       jmp       short M01_L11
M01_L09:
       mov       r10d,20
       cmp       r10,r11
       ja        near ptr M01_L02
M01_L10:
       vmovups   ymm0,[rcx+r10]
       vptest    ymm0,ymmword ptr [7FFF5835CCC0]
       jne       near ptr M01_L02
       vmovaps   ymm1,ymm0
       vpmovzxbw ymm1,xmm1
       vextracti128 xmm0,ymm0,1
       vpmovzxbw ymm0,xmm0
       vmovups   [rbx],ymm1
       vmovups   [rbx+20],ymm0
       add       r10,20
       add       rbx,40
M01_L11:
       cmp       r10,r11
       jbe       short M01_L10
       jmp       near ptr M01_L02
M01_L12:
       lea       r11,[rax-10]
       vmovups   xmm0,[rcx]
       vptest    xmm0,xmmword ptr [7FFF5835CCC0]
       jne       near ptr M01_L02
       vpmovzxbw xmm1,xmm0
       vpsrldq   xmm0,xmm0,8
       vpmovzxbw xmm0,xmm0
       vmovups   [r8],xmm1
       vmovups   [r8+10],xmm0
       lea       rbx,[r8+20]
       test      bl,1
       jne       short M01_L13
       and       rbx,0FFFFFFFFFFFFFFF0
       mov       r10,rbx
       sub       r10,r8
       shr       r10,1
       jmp       short M01_L15
M01_L13:
       mov       r10d,10
       cmp       r10,r11
       ja        near ptr M01_L02
M01_L14:
       vmovups   xmm0,[rcx+r10]
       vptest    xmm0,xmmword ptr [7FFF5835CCC0]
       jne       near ptr M01_L02
       vpmovzxbw xmm1,xmm0
       vpsrldq   xmm0,xmm0,8
       vpmovzxbw xmm0,xmm0
       vmovups   [rbx],xmm1
       vmovups   [rbx+10],xmm0
       add       r10,10
       add       rbx,20
M01_L15:
       cmp       r10,r11
       jbe       short M01_L14
       jmp       near ptr M01_L02
M01_L16:
       movzx     ebx,word ptr [rcx+r10]
       test      ebx,80808080
       jne       short M01_L18
       movzx     r11d,bl
       mov       [r8+r10*2],r11w
       mov       r11d,ebx
       shr       r11d,8
       mov       [r8+r10*2+2],r11w
       add       r10,2
       jmp       near ptr M01_L06
M01_L17:
       movzx     ebx,byte ptr [rcx+r10]
       test      bl,80
       jne       near ptr M01_L07
       mov       [r8+r10*2],bx
       inc       r10
       jmp       near ptr M01_L07
M01_L18:
       movzx     eax,bl
       test      al,80
       jne       near ptr M01_L07
       movzx     eax,bl
       mov       [r8+r10*2],ax
       inc       r10
       shr       ebx,8
       jmp       short M01_L18
M01_L19:
       sub       edx,r10d
       sub       r9d,r10d
       cmp       edx,4
       jl        near ptr M01_L66
       lea       rdx,[rcx+rdx-4]
M01_L20:
       mov       eax,[rcx]
       jmp       near ptr M01_L54
M01_L21:
       cmp       r9d,4
       jl        near ptr M01_L61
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
       jbe       short M01_L22
       mov       r10d,r9d
M01_L22:
       shr       r10d,3
       xor       ebx,ebx
       jmp       short M01_L24
M01_L23:
       mov       eax,[rcx]
       mov       esi,[rcx+4]
       mov       edi,eax
       or        edi,esi
       test      edi,80808080
       jne       short M01_L25
       add       rcx,8
       vmovd     xmm0,eax
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       vmovd     xmm0,esi
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8+8],xmm0
       add       r8,10
       inc       ebx
M01_L24:
       cmp       ebx,r10d
       jb        short M01_L23
       jmp       near ptr M01_L56
M01_L25:
       test      eax,80808080
       jne       short M01_L26
       vmovd     xmm0,eax
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       mov       eax,esi
       add       rcx,4
       add       r8,8
       add       r9d,0FFFFFFFC
M01_L26:
       lea       r10d,[rbx*8]
       sub       r9d,r10d
M01_L27:
       test      al,80
       jne       short M01_L28
       cmp       r9d,3
       jl        short M01_L31
       jmp       short M01_L29
M01_L28:
       lea       r10d,[rax-80C0]
       test      r10d,0C0E0
       je        near ptr M01_L36
       jmp       near ptr M01_L35
M01_L29:
       mov       r10d,1
       movzx     ebx,al
       mov       [r8],bx
       test      eax,8000
       jne       short M01_L30
       mov       r10d,2
       mov       ebx,eax
       shr       ebx,8
       movzx     esi,bl
       mov       [r8+2],si
       test      eax,800000
       jne       short M01_L30
       mov       r10d,3
       shr       ebx,8
       movzx     eax,bl
       mov       [r8+4],ax
M01_L30:
       add       rcx,r10
       lea       r8,[r8+r10*2]
       sub       r9d,r10d
       jmp       short M01_L32
M01_L31:
       test      r9d,r9d
       je        short M01_L34
       inc       rcx
       mov       r10,r8
       lea       r8,[r10+2]
       movzx     ebx,al
       mov       [r10],bx
       dec       r9d
       test      eax,8000
       jne       short M01_L32
       test      r9d,r9d
       je        short M01_L34
       jmp       short M01_L33
M01_L32:
       cmp       rcx,rdx
       ja        near ptr M01_L61
       jmp       near ptr M01_L44
M01_L33:
       inc       rcx
       mov       r9d,eax
       shr       r9d,8
       mov       r10,r8
       lea       r8,[r10+2]
       movzx     r9d,r9b
       mov       [r10],r9w
       test      eax,800000
       je        short M01_L34
       xor       r9d,r9d
       jmp       short M01_L32
M01_L34:
       mov       eax,1
       jmp       near ptr M01_L71
M01_L35:
       lea       r10d,[rax-8080E0]
       test      r10d,0C0C0F0
       je        near ptr M01_L55
       jmp       near ptr M01_L46
M01_L36:
       cmp       al,0C2
       jb        near ptr M01_L58
       jmp       near ptr M01_L39
M01_L37:
       mov       r10d,eax
       shr       r10d,8
       movzx     r10d,r10b
       movzx     ebx,al
       shl       ebx,6
       lea       r10d,[r10+rbx-3080]
       test      eax,800000
       je        near ptr M01_L41
       jmp       short M01_L40
M01_L38:
       cmp       r9d,2
       jl        near ptr M01_L61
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
       ja        near ptr M01_L61
       mov       eax,[rcx]
       mov       r10d,eax
       and       r10d,0C0FF
       add       r10d,0FFFF7F3E
       cmp       r10d,1D
       ja        near ptr M01_L54
M01_L39:
       mov       r10d,eax
       and       r10d,0C0FF0000
       add       r10d,7F3E0000
       cmp       r10d,1D0000
       jbe       short M01_L38
       jmp       near ptr M01_L37
M01_L40:
       test      r9d,r9d
       je        near ptr M01_L61
       jmp       short M01_L45
M01_L41:
       test      eax,eax
       jge       short M01_L42
       cmp       r9d,2
       jl        near ptr M01_L61
       jmp       short M01_L43
M01_L42:
       cmp       r9d,3
       jl        near ptr M01_L61
       jmp       near ptr M01_L57
M01_L43:
       mov       [r8],r10w
       shr       eax,10
       movzx     r10d,al
       mov       [r8+2],r10w
       add       rcx,3
       add       r8,4
       add       r9d,0FFFFFFFE
       cmp       rdx,rcx
       jb        near ptr M01_L61
M01_L44:
       mov       eax,[rcx]
       jmp       near ptr M01_L28
M01_L45:
       mov       [r8],r10w
       add       rcx,2
       add       r8,2
       dec       r9d
       cmp       rdx,rcx
       jb        near ptr M01_L61
       mov       eax,[rcx]
       jmp       near ptr M01_L35
M01_L46:
       lea       r10d,[rax+7F7F7F10]
       test      r10d,0C0C0C0F8
       je        near ptr M01_L59
       jmp       near ptr M01_L58
M01_L47:
       lea       r10d,[rax-200D]
       test      r10d,200F
       je        near ptr M01_L58
       test      r9d,r9d
       je        near ptr M01_L34
       lea       r10d,[rax+20000000]
       test      r10d,0F0000000
       jne       short M01_L48
       cmp       r9d,1
       jle       short M01_L48
       mov       r10,rdx
       sub       r10,rcx
       cmp       r10,3
       jl        short M01_L48
       mov       r10d,[rcx+3]
       lea       ebx,[r10-8080E0]
       test      ebx,0C0C0F0
       jne       short M01_L48
       test      r10d,200F
       jne       short M01_L49
M01_L48:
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
       jmp       short M01_L50
M01_L49:
       lea       ebx,[r10-200D]
       test      ebx,200F
       je        short M01_L48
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
M01_L50:
       test      eax,eax
       jl        short M01_L51
       test      r9d,r9d
       je        near ptr M01_L34
       jmp       short M01_L52
M01_L51:
       cmp       rcx,rdx
       ja        near ptr M01_L61
       jmp       short M01_L53
M01_L52:
       shr       eax,18
       mov       [r8],ax
       inc       rcx
       add       r8,2
       dec       r9d
       jmp       short M01_L51
M01_L53:
       mov       eax,[rcx]
       lea       r10d,[rax-8080E0]
       test      r10d,0C0C0F0
       je        short M01_L55
M01_L54:
       test      eax,80808080
       jne       near ptr M01_L27
       jmp       near ptr M01_L21
M01_L55:
       test      eax,200F
       je        short M01_L58
       jmp       near ptr M01_L47
M01_L56:
       lea       eax,[rbx*8]
       sub       r9d,eax
       jmp       near ptr M01_L60
M01_L57:
       mov       [r8],r10w
       shr       eax,10
       movzx     r10d,al
       mov       [r8+2],r10w
       shr       eax,8
       mov       [r8+4],ax
       add       rcx,4
       add       r8,6
       add       r9d,0FFFFFFFD
       jmp       near ptr M01_L60
M01_L58:
       mov       eax,3
       jmp       near ptr M01_L71
M01_L59:
       movzx     r10d,ax
       ror       r10d,8
       add       r10d,0FFFFF70
       cmp       r10d,3FFFFFF
       ja        short M01_L58
       cmp       r9d,2
       jl        near ptr M01_L34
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
M01_L60:
       cmp       rcx,rdx
       jbe       near ptr M01_L20
M01_L61:
       sub       edx,ecx
       add       edx,4
       test      edx,edx
       jle       near ptr M01_L69
M01_L62:
       movzx     eax,byte ptr [rcx]
       cmp       eax,7F
       ja        short M01_L64
       test      r9d,r9d
       je        near ptr M01_L34
       mov       [r8],ax
       inc       rcx
       add       r8,2
       dec       edx
M01_L63:
       dec       r9d
       jmp       near ptr M01_L66
M01_L64:
       add       eax,0FFFFFF3E
       cmp       al,1D
       ja        short M01_L65
       cmp       edx,2
       jl        near ptr M01_L70
       movzx     r10d,byte ptr [rcx+1]
       lea       ebx,[r10-80]
       movzx     ebx,bl
       cmp       ebx,3F
       jg        near ptr M01_L58
       test      r9d,r9d
       je        near ptr M01_L34
       shl       eax,6
       add       eax,r10d
       mov       [r8],ax
       add       rcx,2
       add       r8,2
       add       edx,0FFFFFFFE
       jmp       short M01_L63
M01_L65:
       cmp       al,2D
       ja        near ptr M01_L68
       cmp       edx,3
       jl        near ptr M01_L67
       movzx     r10d,byte ptr [rcx+1]
       movzx     ebx,byte ptr [rcx+2]
       lea       esi,[r10-80]
       movzx     esi,sil
       cmp       esi,3F
       jg        near ptr M01_L58
       lea       esi,[rbx-80]
       movzx     esi,sil
       cmp       esi,3F
       jg        near ptr M01_L58
       shl       eax,0C
       shl       r10d,6
       add       eax,r10d
       cmp       eax,20800
       jb        near ptr M01_L58
       add       eax,0FFFD2800
       cmp       eax,800
       jb        near ptr M01_L58
       test      r9d,r9d
       je        near ptr M01_L34
       add       ebx,eax
       add       ebx,0D780
       mov       [r8],bx
       add       rcx,3
       add       r8,2
       add       edx,0FFFFFFFD
       jmp       near ptr M01_L63
M01_L66:
       test      edx,edx
       jg        near ptr M01_L62
       jmp       near ptr M01_L69
M01_L67:
       cmp       edx,2
       jl        near ptr M01_L70
       movzx     edx,byte ptr [rcx+1]
       lea       r10d,[rdx-80]
       movzx     r10d,r10b
       cmp       r10d,3F
       jg        near ptr M01_L58
       shl       eax,6
       add       eax,edx
       cmp       eax,820
       jb        near ptr M01_L58
       add       eax,0FFFFF4A0
       cmp       eax,1F
       ja        short M01_L70
       jmp       near ptr M01_L58
M01_L68:
       cmp       al,32
       ja        near ptr M01_L58
       cmp       edx,2
       jl        short M01_L70
       movzx     r10d,byte ptr [rcx+1]
       lea       r9d,[r10-80]
       movzx     r9d,r9b
       cmp       r9d,3F
       jg        near ptr M01_L58
       shl       eax,6
       lea       eax,[rax+r10-0C10]
       cmp       eax,0FF
       ja        near ptr M01_L58
       cmp       edx,3
       jl        short M01_L70
       movzx     eax,byte ptr [rcx+2]
       add       eax,0FFFFFF80
       movzx     eax,al
       cmp       eax,3F
       jg        near ptr M01_L58
       cmp       edx,4
       jl        short M01_L70
       movzx     eax,byte ptr [rcx+3]
       add       eax,0FFFFFF80
       movzx     eax,al
       cmp       eax,3F
       jle       near ptr M01_L34
       jmp       near ptr M01_L58
M01_L69:
       xor       eax,eax
       jmp       short M01_L71
M01_L70:
       mov       eax,2
M01_L71:
       mov       r11,[rsp+40]
       mov       [r11],rcx
       mov       rcx,[rsp+48]
       mov       [rcx],r8
       vzeroupper
       pop       rbx
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 2548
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
       jne       short M02_L01
       cmp       [rax],ecx
       jle       short M02_L03
       mov       rax,[rax+8]
       cmp       [rax],al
       add       edx,0FFFFFFFE
       movsxd    rcx,edx
       mov       rax,[rax+rcx*8+10]
       test      rax,rax
       je        short M02_L03
M02_L00:
       add       rsp,20
       pop       rbx
       ret
M02_L01:
       mov       ecx,ebx
       sar       ecx,18
       cmp       ecx,2
       jne       short M02_L02
       movsxd    rcx,edx
       add       rax,rcx
       jmp       short M02_L00
M02_L02:
       cmp       [rax+4],edx
       jle       short M02_L03
       mov       rcx,[rax+10]
       movsxd    rax,edx
       mov       rcx,[rcx+rax*8]
       test      rcx,rcx
       je        short M02_L03
       mov       rax,[rcx]
       test      rax,rax
       je        short M02_L03
       jmp       short M02_L00
M02_L03:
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
       jne       short M03_L00
       ret
M03_L00:
       jmp       qword ptr [7FFF584BE820]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```
```assembly
; System.Threading.Monitor.Enter(System.Object)
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       test      rbx,rbx
       je        short M04_L01
       mov       rcx,rbx
       call      qword ptr [7FFFB6551BE0]
       test      eax,eax
       je        short M04_L00
       add       rsp,20
       pop       rbx
       ret
M04_L00:
       mov       rcx,rbx
       lea       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       add       rsp,20
       pop       rbx
       jmp       qword ptr [rax]
M04_L01:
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
       je        short M05_L00
       mov       rcx,rbx
       call      00007FFFB7F7DE90
       test      eax,eax
       jne       short M05_L01
       add       rsp,20
       pop       rbx
       ret
M05_L00:
       xor       ecx,ecx
       call      qword ptr [7FFF586D6BC8]
       int       3
M05_L01:
       mov       ecx,eax
       mov       rdx,rbx
       add       rsp,20
       pop       rbx
       jmp       qword ptr [7FFF586D4468]
; Total bytes of code 56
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
       jmp       qword ptr [7FFF582E5C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```
```assembly
; System.ArgumentOutOfRangeException.ThrowIfNegative[[System.Int32, System.Private.CoreLib]](Int32, System.String)
       sub       rsp,28
       test      ecx,ecx
       jl        short M07_L00
       add       rsp,28
       ret
M07_L00:
       call      qword ptr [7FFFB6561910]
       int       3
; Total bytes of code 20
```
```assembly
; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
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
       xor       eax,eax
       mov       [rbp-48],rax
       mov       r8d,ecx
       mov       ecx,10
       mov       r9d,50
       test      dl,dl
       cmovne    ecx,r9d
       mov       [rbp-3C],ecx
       xor       edx,edx
       mov       [rbp-48],rdx
       mov       rcx,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       [rbp-0B0],rcx
       mov       edx,r8d
       mov       [rbp-0A4],edx
       mov       r8d,[rbp-3C]
       mov       [rbp-0A8],r8d
       lea       r9,[rbp-48]
       mov       [rbp-0B8],r9
       lea       rcx,[rbp-0A0]
       call      qword ptr [7FFFB6539030]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rcx,[rbp-0B0]
       mov       edx,[rbp-0A4]
       mov       r8d,[rbp-0A8]
       mov       r9,[rbp-0B8]
       call      qword ptr [rax]
       lea       rcx,[rbp-0A0]
       call      qword ptr [7FFFB6539038]; CORINFO_HELP_JIT_PINVOKE_END
       mov       rax,[rbp-48]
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
; Total bytes of code 193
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
       je        short M09_L01
M09_L00:
       mov       rax,rsi
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M09_L01:
       call      qword ptr [7FFFB653A0A0]
       mov       rdi,rax
       mov       rbp,[rdi+8]
       test      rbp,rbp
       jne       short M09_L02
       call      qword ptr [7FFFB6544E08]
       mov       rbp,rax
       mov       rdx,[rdi]
       mov       rcx,rbp
       call      qword ptr [7FFFB6549990]
       lea       rcx,[rdi+8]
       mov       rdx,rbp
       call      qword ptr [7FFFB6538FE8]; CORINFO_HELP_ASSIGN_REF
M09_L02:
       call      qword ptr [7FFFB6543658]
       mov       rdi,rax
       lea       rcx,[rdi+10]
       mov       rdx,rbp
       call      qword ptr [7FFFB6538FE8]; CORINFO_HELP_ASSIGN_REF
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFFB6554558]
       test      rax,rax
       je        short M09_L04
M09_L03:
       mov       [rsp+20],rax
       mov       rax,[rsp+20]
       mov       [rdi+18],rax
       jmp       short M09_L00
M09_L04:
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFFB6554560]
       jmp       short M09_L03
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

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.Utf8CharEnumeratorBenchmarks.Foreach_Utf8StringView_RuneEnumerator()
;         var view = ReadOnlyUtf8StringView.FromUtf8Span(_utf8Bytes);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         int sum = 0;
;         ^^^^^^^^^^^^
;         foreach (Rune r in view.EnumerateRunes())
;                            ^^^^^^^^^^^^^^^^^^^^^
;             sum += r.Value;
;             ^^^^^^^^^^^^^^^
;         return sum;
;         ^^^^^^^^^^^
       sub       rsp,28
       mov       rax,[rcx+8]
       test      rax,rax
       je        near ptr M00_L06
       lea       rcx,[rax+10]
       mov       eax,[rax+8]
M00_L00:
       xor       edx,edx
M00_L01:
       test      eax,eax
       je        short M00_L05
       movzx     r8d,byte ptr [rcx]
       cmp       r8d,7F
       jbe       short M00_L07
       mov       r10d,1
       add       r8d,0FFFFFF3E
       cmp       r8d,32
       ja        near ptr M00_L10
       shl       r8d,6
       cmp       eax,1
       jle       near ptr M00_L09
       movzx     r9d,byte ptr [rcx+1]
       movsx     r9,r9b
       cmp       r9d,0FFFFFFC0
       jge       near ptr M00_L10
       lea       r8d,[r8+r9+100]
       cmp       r8d,800
       jae       short M00_L08
M00_L02:
       inc       r10d
M00_L03:
       mov       r9d,r8d
M00_L04:
       cmp       r10d,eax
       ja        near ptr M00_L11
       mov       r8d,r10d
       add       rcx,r8
       sub       eax,r10d
       add       edx,r9d
       jmp       short M00_L01
M00_L05:
       mov       eax,edx
       add       rsp,28
       ret
M00_L06:
       xor       ecx,ecx
       xor       eax,eax
       jmp       near ptr M00_L00
M00_L07:
       mov       r10d,1
       jmp       short M00_L03
M00_L08:
       lea       r9d,[r8-820]
       cmp       r9d,4EF
       ja        near ptr M00_L10
       lea       r9d,[r8-0B60]
       cmp       r9d,1F
       jbe       short M00_L10
       lea       r9d,[r8-0C00]
       cmp       r9d,0F
       jbe       short M00_L10
       mov       r10d,2
       cmp       eax,2
       jle       short M00_L09
       movzx     r9d,byte ptr [rcx+2]
       movsx     r9,r9b
       cmp       r9d,0FFFFFFC0
       jge       short M00_L10
       shl       r8d,6
       lea       r8d,[r8+r9-1FF80]
       cmp       r8d,0FFFF
       jbe       near ptr M00_L02
       mov       r10d,3
       cmp       eax,3
       jle       short M00_L09
       movzx     r9d,byte ptr [rcx+3]
       movsx     r9,r9b
       cmp       r9d,0FFFFFFC0
       jge       short M00_L10
       shl       r8d,6
       lea       r8d,[r8+r9-3FFF80]
       jmp       near ptr M00_L02
M00_L09:
       mov       r9d,0FFFD
       jmp       near ptr M00_L04
M00_L10:
       jmp       short M00_L09
M00_L11:
       call      qword ptr [7FFF584D7D50]
       int       3
; Total bytes of code 325
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.Utf8CharEnumeratorBenchmarks.Foreach_Utf8StringView_CharEnumerator()
;         var view = ReadOnlyUtf8StringView.FromUtf8Span(_utf8Bytes);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         int sum = 0;
;         ^^^^^^^^^^^^
;         foreach (char c in view.EnumerateChars())
;                            ^^^^^^^^^^^^^^^^^^^^^
;             sum += c;
;             ^^^^^^^^^
;         return sum;
;         ^^^^^^^^^^^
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
       mov       rdx,[rcx+8]
       test      rdx,rdx
       je        near ptr M00_L07
       lea       rbx,[rdx+10]
       mov       esi,[rdx+8]
M00_L00:
       xor       edi,edi
       xor       ebp,ebp
       xor       r14d,r14d
M00_L01:
       xor       edx,edx
       mov       [rsp+40],edx
       test      r14d,r14d
       jne       near ptr M00_L08
       test      esi,esi
       je        near ptr M00_L06
       movzx     edx,byte ptr [rbx]
       cmp       edx,7F
       jbe       near ptr M00_L09
       mov       r8d,1
       add       edx,0FFFFFF3E
       cmp       edx,32
       ja        near ptr M00_L12
       shl       edx,6
       cmp       esi,1
       jle       near ptr M00_L11
       movzx     ecx,byte ptr [rbx+1]
       movsx     rcx,cl
       cmp       ecx,0FFFFFFC0
       jge       near ptr M00_L12
       lea       edx,[rdx+rcx+100]
       cmp       edx,800
       jae       short M00_L10
M00_L02:
       inc       r8d
M00_L03:
       mov       ecx,edx
M00_L04:
       cmp       r8d,esi
       ja        near ptr M00_L14
       mov       edx,r8d
       add       rbx,rdx
       sub       esi,r8d
       cmp       ecx,0FFFF
       ja        near ptr M00_L13
       movzx     r15d,cx
M00_L05:
       add       edi,r15d
       jmp       near ptr M00_L01
M00_L06:
       mov       eax,edi
       add       rsp,48
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M00_L07:
       xor       ebx,ebx
       xor       esi,esi
       jmp       near ptr M00_L00
M00_L08:
       mov       r15d,ebp
       xor       r14d,r14d
       jmp       short M00_L05
M00_L09:
       mov       r8d,1
       jmp       short M00_L03
M00_L10:
       lea       ecx,[rdx-820]
       cmp       ecx,4EF
       ja        short M00_L12
       lea       ecx,[rdx-0B60]
       cmp       ecx,1F
       jbe       short M00_L12
       lea       ecx,[rdx-0C00]
       cmp       ecx,0F
       jbe       short M00_L12
       mov       r8d,2
       cmp       esi,2
       jle       short M00_L11
       movzx     ecx,byte ptr [rbx+2]
       movsx     rcx,cl
       cmp       ecx,0FFFFFFC0
       jge       short M00_L12
       shl       edx,6
       lea       edx,[rdx+rcx-1FF80]
       cmp       edx,0FFFF
       jbe       near ptr M00_L02
       mov       r8d,3
       cmp       esi,3
       jle       short M00_L11
       movzx     ecx,byte ptr [rbx+3]
       movsx     rcx,cl
       cmp       ecx,0FFFFFFC0
       jge       short M00_L12
       shl       edx,6
       lea       edx,[rdx+rcx-3FFF80]
       jmp       near ptr M00_L02
M00_L11:
       mov       ecx,0FFFD
       jmp       near ptr M00_L04
M00_L12:
       jmp       short M00_L11
M00_L13:
       xor       edx,edx
       mov       [rsp+40],edx
       mov       word ptr [rsp+40],0
       mov       word ptr [rsp+42],0
       lea       rdx,[rsp+40]
       mov       [rsp+28],rdx
       mov       dword ptr [rsp+30],2
       lea       rdx,[rsp+28]
       lea       r8,[rsp+38]
       call      qword ptr [7FFF586D6058]
       test      eax,eax
       je        short M00_L15
       movzx     r15d,word ptr [rsp+40]
       movzx     ebp,word ptr [rsp+42]
       mov       r14d,1
       jmp       near ptr M00_L05
M00_L14:
       call      qword ptr [7FFF584B7D50]
       int       3
M00_L15:
       call      qword ptr [7FFF586D6070]
       int       3
; Total bytes of code 475
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.Utf8CharEnumeratorBenchmarks.Baseline_ArrayPool_EncodingGetChars()
;         int maxChars = Encoding.UTF8.GetMaxCharCount(_utf8Bytes.Length);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         char[] rented = ArrayPool<char>.Shared.Rent(maxChars);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             int charCount = Encoding.UTF8.GetChars(_utf8Bytes, 0, _utf8Bytes.Length, rented, 0);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             int sum = 0;
;             ^^^^^^^^^^^^
;             for (int i = 0; i < charCount; i++)
;                  ^^^^^^^^^
;                 sum += rented[i];
;                 ^^^^^^^^^^^^^^^^^
;             return sum;
;             ^^^^^^^^^^^
;     }
;     ^
;             ArrayPool<char>.Shared.Return(rented);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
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
       sub       rsp,0B8
       lea       rbp,[rsp+0F0]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-70],ymm4
       vmovdqa   xmmword ptr [rbp-50],xmm4
       xor       eax,eax
       mov       [rbp-40],rax
       mov       rbx,rcx
       mov       rcx,1FFF5C00108
       mov       rsi,[rcx]
       mov       rcx,[rbx+8]
       mov       ecx,[rcx+8]
       cmp       ecx,7FFFFFFE
       ja        near ptr M00_L15
       inc       ecx
       mov       edi,ecx
       mov       rcx,1FFF5C002B0
       mov       r14,[rcx]
       mov       r15,r14
       mov       rcx,1FFF5C002B8
       mov       r13,[rcx]
       lea       ecx,[rdi-1]
       or        ecx,0F
       xor       r12d,r12d
       lzcnt     r12d,ecx
       xor       r12d,1F
       add       r12d,0FFFFFFFD
       mov       rcx,gs:[58]
       mov       rcx,[rcx+28]
       cmp       dword ptr [rcx+238],3
       jle       near ptr M00_L16
       mov       rcx,[rcx+240]
       mov       rax,[rcx+18]
       test      rax,rax
       je        near ptr M00_L16
M00_L00:
       mov       rcx,[rax+10]
       test      rcx,rcx
       je        near ptr M00_L18
       mov       eax,[rcx+8]
       cmp       eax,r12d
       jbe       near ptr M00_L18
       mov       eax,r12d
       shl       rax,4
       mov       rdx,[rcx+rax+10]
       test      rdx,rdx
       je        near ptr M00_L18
       xor       r8d,r8d
       mov       [rcx+rax+10],r8
       cmp       byte ptr [r13+9D],0
       jne       near ptr M00_L17
M00_L01:
       mov       [rbp-90],rdx
       mov       rcx,[rbx+8]
       mov       rbx,rcx
       mov       edi,[rcx+8]
       test      rdx,rdx
       je        near ptr M00_L08
       mov       ecx,[rbx+8]
       cmp       ecx,edi
       jl        near ptr M00_L09
       mov       r14d,[rdx+8]
       mov       [rbp-58],rbx
       test      ecx,ecx
       je        near ptr M00_L10
       add       rbx,10
M00_L02:
       mov       [rbp-60],rdx
       test      r14d,r14d
       je        near ptr M00_L11
       add       rdx,10
       mov       r15,rdx
M00_L03:
       mov       r13d,r14d
       lea       rcx,[rbp-68]
       mov       [rsp+20],rcx
       lea       rcx,[rbp-70]
       mov       [rsp+28],rcx
       mov       rcx,rbx
       mov       edx,edi
       mov       r8,r15
       mov       r9d,r13d
       call      qword ptr [7FFF584B4E70]; System.Text.Unicode.Utf8Utility.TranscodeToUtf16(Byte*, Int32, Char*, Int32, Byte* ByRef, Char* ByRef)
       mov       ecx,[rbp-68]
       sub       ecx,ebx
       mov       rax,[rbp-70]
       sub       rax,r15
       mov       r10,rax
       shr       r10,3F
       add       rax,r10
       sar       rax,1
       cmp       ecx,edi
       jne       near ptr M00_L12
M00_L04:
       xor       ecx,ecx
       mov       [rbp-58],rcx
       mov       [rbp-60],rcx
       xor       ecx,ecx
       xor       edx,edx
       test      eax,eax
       jle       short M00_L06
       cmp       r14d,eax
       jl        short M00_L07
       mov       r8,[rbp-90]
       lea       rdx,[r8+10]
M00_L05:
       movzx     r10d,word ptr [rdx]
       add       ecx,r10d
       add       rdx,2
       dec       eax
       jne       short M00_L05
M00_L06:
       mov       r8,[rbp-90]
       mov       [rbp-3C],ecx
       jmp       near ptr M00_L14
M00_L07:
       cmp       edx,r14d
       jae       short M00_L13
       mov       r10d,edx
       mov       r8,[rbp-90]
       movzx     r10d,word ptr [r8+r10*2+10]
       add       r10d,ecx
       mov       ecx,r10d
       inc       edx
       cmp       edx,eax
       jl        short M00_L07
       jmp       short M00_L06
M00_L08:
       mov       ecx,0E
       mov       edx,31
       call      qword ptr [7FFF586D43A8]
       int       3
M00_L09:
       mov       ecx,0A
       mov       edx,3
       call      qword ptr [7FFF58645890]
       int       3
M00_L10:
       xor       ebx,ebx
       jmp       near ptr M00_L02
M00_L11:
       xor       r15d,r15d
       jmp       near ptr M00_L03
M00_L12:
       mov       [rsp+20],r13d
       mov       [rsp+28],ecx
       mov       [rsp+30],eax
       mov       dword ptr [rsp+38],1
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r8d,edi
       mov       r9,r15
       call      qword ptr [7FFF586D6A30]
       jmp       near ptr M00_L04
M00_L13:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L14:
       call      M00_L38
       nop
       mov       eax,[rbp-3C]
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
M00_L15:
       call      qword ptr [7FFF586D6A48]
       int       3
M00_L16:
       mov       ecx,3
       call      qword ptr [7FFF586D43C0]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       near ptr M00_L00
M00_L17:
       mov       [rbp-98],rdx
       mov       rcx,rdx
       call      qword ptr [7FFF586D4480]
       mov       r15d,eax
       mov       rdi,[rbp-98]
       mov       eax,[rdi+8]
       mov       [rbp-4C],eax
       mov       rcx,r14
       call      qword ptr [7FFF586D4480]
       mov       r9d,eax
       mov       [rsp+20],r12d
       mov       edx,r15d
       mov       r8d,[rbp-4C]
       mov       rcx,r13
       call      qword ptr [7FFF586D6A00]
       mov       rdx,rdi
       jmp       near ptr M00_L01
M00_L18:
       mov       rcx,[r15+10]
       cmp       [rcx+8],r12d
       jbe       near ptr M00_L31
       mov       eax,r12d
       mov       rcx,[rcx+rax*8+10]
       test      rcx,rcx
       je        near ptr M00_L30
       mov       rdi,[rcx+8]
       mov       rcx,offset MT_System.Threading.ProcessorIdCache
       call      qword ptr [7FFF582E5740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       cmp       byte ptr [7FFF5822B0FC],0
       je        short M00_L19
       call      qword ptr [7FFF586D4408]
       mov       r14d,eax
       jmp       short M00_L21
M00_L19:
       mov       ecx,5
       call      qword ptr [7FFF586D4420]
       mov       r14d,[rax+10]
       mov       ecx,5
       call      qword ptr [7FFF586D4420]
       lea       ecx,[r14-1]
       mov       [rax+10],ecx
       movzx     eax,r14w
       test      eax,eax
       jne       short M00_L20
       call      qword ptr [7FFF586D4438]
       mov       r14d,eax
       jmp       short M00_L21
M00_L20:
       sar       r14d,10
M00_L21:
       mov       rcx,offset MT_System.Buffers.SharedArrayPoolStatics
       call      qword ptr [7FFF582E5740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       eax,r14d
       xor       edx,edx
       div       dword ptr [7FFF5822B0F0]
       mov       r14d,edx
       xor       eax,eax
       jmp       near ptr M00_L25
M00_L22:
       cmp       r14d,[rdi+8]
       jae       near ptr M00_L36
       mov       ecx,r14d
       mov       rdx,[rdi+rcx*8+10]
       mov       [rbp-0A8],rdx
       cmp       [rdx],dl
       xor       r8d,r8d
       mov       [rbp-0A0],r8
       mov       rcx,rdx
       call      qword ptr [7FFF585BF9D8]; System.Threading.Monitor.Enter(System.Object)
       mov       rdx,[rbp-0A8]
       mov       rcx,[rdx+8]
       mov       eax,[rdx+10]
       dec       eax
       cmp       [rcx+8],eax
       jbe       short M00_L23
       mov       r8d,eax
       mov       r8,[rcx+r8*8+10]
       mov       [rbp-0A0],r8
       mov       r10d,eax
       xor       r9d,r9d
       mov       [rcx+r10*8+10],r9
       mov       [rdx+10],eax
M00_L23:
       mov       rcx,rdx
       call      qword ptr [7FFF582E6820]; System.Threading.Monitor.Exit(System.Object)
       mov       rcx,[rbp-0A0]
       test      rcx,rcx
       jne       short M00_L26
       inc       r14d
       cmp       [rdi+8],r14d
       jne       short M00_L24
       xor       r14d,r14d
M00_L24:
       mov       eax,[rbp-50]
       inc       eax
M00_L25:
       mov       [rbp-50],eax
       cmp       [rdi+8],eax
       jg        near ptr M00_L22
       jmp       short M00_L27
M00_L26:
       mov       rdi,rcx
       jmp       short M00_L28
M00_L27:
       xor       edi,edi
M00_L28:
       test      rdi,rdi
       je        short M00_L30
       cmp       byte ptr [r13+9D],0
       je        short M00_L29
       mov       rcx,rdi
       call      qword ptr [7FFF586D4480]
       mov       r14d,eax
       mov       eax,[rdi+8]
       mov       [rbp-48],eax
       mov       rcx,r15
       call      qword ptr [7FFF586D4480]
       mov       r9d,eax
       mov       [rsp+20],r12d
       mov       edx,r14d
       mov       r8d,[rbp-48]
       mov       rcx,r13
       call      qword ptr [7FFF586D6A00]
       mov       rdx,rdi
       jmp       near ptr M00_L01
M00_L29:
       mov       rdx,rdi
       jmp       near ptr M00_L01
M00_L30:
       mov       ecx,10
       shlx      edi,ecx,r12d
       jmp       short M00_L33
M00_L31:
       test      edi,edi
       jne       short M00_L32
       mov       rcx,offset MT_System.Array+EmptyArray<System.Char>
       call      qword ptr [7FFF582E5728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,1FFF5C01338
       mov       rdx,[rcx]
       jmp       near ptr M00_L01
M00_L32:
       mov       ecx,edi
       mov       rdx,1FFA42B1AF8
       call      qword ptr [7FFF585BC510]; System.ArgumentOutOfRangeException.ThrowIfNegative[[System.Int32, System.Private.CoreLib]](Int32, System.String)
M00_L33:
       cmp       edi,400
       jge       short M00_L34
       movsxd    rdx,edi
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rdi,rax
       jmp       short M00_L35
M00_L34:
       mov       ecx,edi
       xor       edx,edx
       call      qword ptr [7FFF58646BC8]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       rdi,rax
M00_L35:
       cmp       byte ptr [r13+9D],0
       je        near ptr M00_L37
       cmp       [rdi],dil
       mov       rcx,rdi
       call      qword ptr [7FFF586D4480]
       mov       r14d,eax
       mov       eax,[rdi+8]
       mov       [rbp-40],eax
       mov       rcx,r15
       call      qword ptr [7FFF586D4480]
       mov       r9d,eax
       mov       dword ptr [rsp+20],0FFFFFFFF
       mov       edx,r14d
       mov       r8d,[rbp-40]
       mov       rcx,r13
       call      qword ptr [7FFF586D6A00]
       mov       eax,[rdi+8]
       mov       [rbp-44],eax
       mov       rcx,r15
       call      qword ptr [7FFF586D4480]
       mov       r9d,eax
       mov       rcx,[r15+10]
       mov       edx,1
       mov       r8d,2
       cmp       [rcx+8],r12d
       cmovg     edx,r8d
       mov       dword ptr [rsp+20],0FFFFFFFF
       mov       [rsp+28],edx
       mov       rcx,r13
       mov       edx,r14d
       mov       r8d,[rbp-44]
       call      qword ptr [7FFF586D6A18]
       mov       rdx,rdi
       jmp       near ptr M00_L01
M00_L36:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L37:
       mov       rdx,rdi
       jmp       near ptr M00_L01
M00_L38:
       sub       rsp,48
       mov       rcx,1FFF5C002B0
       mov       rbx,[rcx]
       cmp       qword ptr [rbp-90],0
       jne       short M00_L39
       mov       ecx,2
       call      qword ptr [7FFF582EFD38]
       int       3
M00_L39:
       mov       r8,[rbp-90]
       mov       r14d,[r8+8]
       lea       ecx,[r14-1]
       or        ecx,0F
       xor       esi,esi
       lzcnt     esi,ecx
       xor       esi,1F
       add       esi,0FFFFFFFD
       mov       rcx,gs:[58]
       mov       rcx,[rcx+28]
       cmp       dword ptr [rcx+238],3
       jle       short M00_L40
       mov       r8,[rbp-90]
       mov       rcx,[rcx+240]
       mov       rax,[rcx+18]
       test      rax,rax
       jne       short M00_L41
M00_L40:
       mov       ecx,3
       call      qword ptr [7FFF586D43C0]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       mov       r8,[rbp-90]
M00_L41:
       mov       rax,[rax+10]
       test      rax,rax
       jne       short M00_L42
       mov       rcx,rbx
       call      qword ptr [7FFF584B5EF0]; System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].InitializeTlsBucketsAndTrimming()
       mov       r8,[rbp-90]
M00_L42:
       xor       edi,edi
       mov       r15d,1
       mov       ecx,[rax+8]
       cmp       ecx,esi
       jbe       near ptr M00_L60
       mov       edi,1
       mov       ecx,10
       shlx      ecx,ecx,esi
       cmp       r14d,ecx
       je        short M00_L43
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       call      qword ptr [7FFF586D43D8]
       mov       rbx,rax
       mov       ecx,29B
       mov       rdx,7FFF58224000
       call      qword ptr [7FFF582EF210]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,r14
       call      qword ptr [7FFF585B7EE8]
       mov       rcx,r14
       call      CORINFO_HELP_THROW
       int       3
M00_L43:
       mov       ecx,esi
       shl       rcx,4
       lea       r13,[rax+rcx+10]
       mov       r12,[r13]
       mov       rcx,r13
       mov       rdx,r8
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       [r13+8],ecx
       test      r12,r12
       je        near ptr M00_L60
       mov       rcx,[rbx+10]
       cmp       esi,[rcx+8]
       jae       near ptr M00_L63
       mov       edx,esi
       mov       rax,[rcx+rdx*8+10]
       test      rax,rax
       jne       short M00_L44
       mov       rcx,rbx
       mov       edx,esi
       call      qword ptr [7FFF586D43F0]
M00_L44:
       mov       r15,[rax+8]
       test      byte ptr [7FFF586CF560],1
       jne       short M00_L45
       mov       rcx,offset MT_System.Threading.ProcessorIdCache
       call      qword ptr [7FFF582E5740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
M00_L45:
       cmp       byte ptr [7FFF5822B0FC],0
       je        short M00_L46
       call      qword ptr [7FFF586D4408]
       mov       r13d,eax
       jmp       short M00_L48
M00_L46:
       mov       ecx,5
       call      qword ptr [7FFF586D4420]
       mov       r13d,[rax+10]
       mov       ecx,5
       call      qword ptr [7FFF586D4420]
       lea       ecx,[r13-1]
       mov       [rax+10],ecx
       movzx     eax,r13w
       test      eax,eax
       jne       short M00_L47
       call      qword ptr [7FFF586D4438]
       mov       r13d,eax
       jmp       short M00_L48
M00_L47:
       sar       r13d,10
M00_L48:
       test      byte ptr [7FFF586CF3F0],1
       jne       short M00_L49
       mov       rcx,offset MT_System.Buffers.SharedArrayPoolStatics
       call      qword ptr [7FFF582E5740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
M00_L49:
       mov       eax,r13d
       xor       edx,edx
       div       dword ptr [7FFF5822B0F0]
       mov       r13d,edx
       mov       eax,[r15+8]
       mov       [rbp-80],eax
       test      eax,eax
       jle       near ptr M00_L59
       mov       [rbp-84],eax
M00_L50:
       cmp       r13d,eax
       jae       near ptr M00_L63
       mov       ecx,r13d
       mov       r8,[r15+rcx*8+10]
       mov       [rbp-0B0],r8
       cmp       [r8],r8b
       xor       r10d,r10d
       mov       [rbp-78],r10d
       mov       rcx,r8
       call      00007FFFB7F7DF70
       test      eax,eax
       jne       short M00_L51
       mov       rcx,[rbp-0B0]
       call      qword ptr [7FFF586D4450]
M00_L51:
       mov       rax,[rbp-0B0]
       mov       rcx,[rax+8]
       mov       r8d,[rax+10]
       mov       [rbp-7C],r8d
       cmp       [rcx+8],r8d
       jbe       short M00_L53
       test      r8d,r8d
       jne       short M00_L55
       xor       edx,edx
       mov       [rax+14],edx
M00_L52:
       movsxd    rdx,r8d
       lea       rcx,[rcx+rdx*8+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rbp-7C]
       inc       ecx
       mov       rax,[rbp-0B0]
       mov       [rax+10],ecx
       mov       dword ptr [rbp-78],1
M00_L53:
       mov       rcx,rax
       call      00007FFFB7F7DE90
       test      eax,eax
       je        short M00_L54
       mov       ecx,eax
       mov       rdx,[rbp-0B0]
       call      qword ptr [7FFF586D4468]
M00_L54:
       cmp       dword ptr [rbp-78],0
       je        short M00_L56
       jmp       short M00_L58
M00_L55:
       jmp       short M00_L52
M00_L56:
       inc       r13d
       mov       ecx,[rbp-80]
       cmp       ecx,r13d
       jne       short M00_L57
       xor       r13d,r13d
M00_L57:
       mov       edx,[rbp-84]
       dec       edx
       mov       [rbp-84],edx
       mov       eax,ecx
       jne       near ptr M00_L50
       jmp       short M00_L59
M00_L58:
       mov       r15d,1
       jmp       short M00_L60
M00_L59:
       xor       r15d,r15d
M00_L60:
       mov       r8,[rbp-90]
       mov       rcx,1FFF5C002B8
       mov       r13,[rcx]
       cmp       byte ptr [r13+9D],0
       je        near ptr M00_L64
       test      r14d,r14d
       je        near ptr M00_L64
       mov       rcx,r8
       call      qword ptr [7FFF586D4480]
       mov       r12d,eax
       mov       [rbp-74],r14d
       mov       rcx,rbx
       call      qword ptr [7FFF586D4480]
       mov       [rsp+20],eax
       mov       rcx,r13
       mov       r8d,r12d
       mov       r9d,[rbp-74]
       mov       edx,3
       call      qword ptr [7FFF586D4498]
       test      r15d,edi
       jne       short M00_L64
       mov       rcx,[rbp-90]
       call      qword ptr [7FFF586D4480]
       mov       r15d,eax
       mov       rcx,rbx
       call      qword ptr [7FFF586D4480]
       mov       r9d,eax
       test      edi,edi
       jne       short M00_L61
       mov       ecx,0FFFFFFFF
       mov       edx,1
       jmp       short M00_L62
M00_L61:
       mov       ecx,esi
       xor       edx,edx
M00_L62:
       mov       [rsp+20],ecx
       mov       [rsp+28],edx
       mov       rcx,r13
       mov       edx,r15d
       mov       r8d,r14d
       call      qword ptr [7FFF586D44B0]
       jmp       short M00_L64
M00_L63:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L64:
       add       rsp,48
       ret
; Total bytes of code 2307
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
       jb        near ptr M01_L02
       cmp       rax,40
       jb        near ptr M01_L44
       lea       r11,[rax-40]
       vmovups   zmm0,[rcx]
       vbroadcastss zmm1,dword ptr [7FFF5835CB00]
       vptestmd  k1,zmm0,zmm1
       kortestw  k1,k1
       jne       near ptr M01_L02
       vmovaps   zmm2,zmm0
       vpmovzxbw zmm2,ymm2
       vextracti32x8 ymm0,zmm0,1
       vpmovzxbw zmm0,ymm0
       vmovups   [r8],zmm2
       vmovups   [r8+40],zmm0
       lea       rbx,[r8+80]
       test      bl,1
       jne       near ptr M01_L18
       and       rbx,0FFFFFFFFFFFFFFC0
       mov       r10,rbx
       sub       r10,r8
       shr       r10,1
M01_L00:
       cmp       r10,r11
       ja        short M01_L02
M01_L01:
       vmovups   zmm0,[rcx+r10]
       vptestmd  k1,zmm0,zmm1
       kortestw  k1,k1
       jne       short M01_L02
       vmovaps   zmm2,zmm0
       vpmovzxbw zmm2,ymm2
       vextracti32x8 ymm0,zmm0,1
       vpmovzxbw zmm0,ymm0
       vmovups   [rbx],zmm2
       vmovups   [rbx+40],zmm0
       add       r10,40
       add       rbx,80
       cmp       r10,r11
       jbe       short M01_L01
M01_L02:
       sub       rax,r10
       cmp       rax,4
       jb        near ptr M01_L53
       lea       r11,[r10+rax-4]
M01_L03:
       mov       ebx,[rcx+r10]
       test      ebx,80808080
       je        near ptr M01_L52
M01_L04:
       movzx     eax,bl
       test      al,80
       je        near ptr M01_L55
M01_L05:
       add       rcx,r10
       lea       r8,[r8+r10*2]
       cmp       r10d,edx
       je        near ptr M01_L43
       sub       edx,r10d
       sub       r9d,r10d
       cmp       edx,4
       jl        near ptr M01_L41
       mov       edx,edx
       lea       rdx,[rcx+rdx-4]
M01_L06:
       mov       eax,[rcx]
M01_L07:
       test      eax,80808080
       je        near ptr M01_L19
M01_L08:
       test      al,80
       jne       short M01_L12
       cmp       r9d,3
       jl        near ptr M01_L33
       mov       r10d,1
       movzx     r11d,al
       mov       [r8],r11w
       test      eax,8000
       je        near ptr M01_L32
M01_L09:
       add       rcx,r10
       lea       r8,[r8+r10*2]
       sub       r9d,r10d
M01_L10:
       cmp       rcx,rdx
       ja        near ptr M01_L15
M01_L11:
       mov       eax,[rcx]
M01_L12:
       lea       r10d,[rax-80C0]
       test      r10d,0C0E0
       jne       near ptr M01_L37
       cmp       al,0C2
       jb        near ptr M01_L38
       mov       r10d,eax
       and       r10d,0C0FF0000
       add       r10d,7F3E0000
       cmp       r10d,1D0000
       ja        short M01_L14
M01_L13:
       cmp       r9d,2
       jl        near ptr M01_L15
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
       ja        near ptr M01_L15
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
       jne       near ptr M01_L36
       test      eax,eax
       jge       near ptr M01_L28
       cmp       r9d,2
       jl        short M01_L15
       mov       [r8],r10w
       shr       eax,10
       movzx     r10d,al
       mov       [r8+2],r10w
       add       rcx,3
       add       r8,4
       add       r9d,0FFFFFFFE
       cmp       rdx,rcx
       jae       near ptr M01_L11
M01_L15:
       sub       edx,ecx
       add       edx,4
       test      edx,edx
       jg        near ptr M01_L42
M01_L16:
       xor       eax,eax
M01_L17:
       mov       rdx,[rsp+38]
       mov       [rdx],rcx
       mov       r10,[rsp+40]
       mov       [r10],r8
       vzeroupper
       pop       rbx
       pop       rsi
       ret
M01_L18:
       mov       r10d,40
       jmp       near ptr M01_L00
M01_L19:
       cmp       r9d,4
       jl        short M01_L15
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
       ja        near ptr M01_L56
M01_L20:
       shr       r10d,3
       xor       r11d,r11d
       test      r10d,r10d
       je        short M01_L22
M01_L21:
       mov       eax,[rcx]
       mov       ebx,[rcx+4]
       mov       esi,eax
       or        esi,ebx
       test      esi,80808080
       jne       near ptr M01_L30
       add       rcx,8
       vmovd     xmm0,eax
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       vmovd     xmm0,ebx
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8+8],xmm0
       add       r8,10
       inc       r11d
       cmp       r11d,r10d
       jb        short M01_L21
M01_L22:
       lea       eax,[r11*8]
       sub       r9d,eax
       jmp       near ptr M01_L29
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
       jge       near ptr M01_L27
M01_L25:
       cmp       rcx,rdx
       ja        near ptr M01_L15
       mov       eax,[rcx]
       lea       r10d,[rax-8080E0]
       test      r10d,0C0C0F0
       jne       near ptr M01_L07
M01_L26:
       test      eax,200F
       je        near ptr M01_L38
       lea       r10d,[rax-200D]
       test      r10d,200F
       je        near ptr M01_L38
       test      r9d,r9d
       je        near ptr M01_L34
       lea       r10d,[rax+20000000]
       test      r10d,0F0000000
       jne       near ptr M01_L23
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
M01_L27:
       test      r9d,r9d
       je        near ptr M01_L34
       shr       eax,18
       mov       [r8],ax
       inc       rcx
       add       r8,2
       dec       r9d
       jmp       near ptr M01_L25
M01_L28:
       cmp       r9d,3
       jl        near ptr M01_L15
       mov       [r8],r10w
       shr       eax,10
       movzx     r10d,al
       mov       [r8+2],r10w
       shr       eax,8
       mov       [r8+4],ax
       add       rcx,4
       add       r8,6
       add       r9d,0FFFFFFFD
M01_L29:
       cmp       rcx,rdx
       jbe       near ptr M01_L06
       jmp       near ptr M01_L15
M01_L30:
       test      eax,80808080
       jne       short M01_L31
       vmovd     xmm0,eax
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       mov       eax,ebx
       add       rcx,4
       add       r8,8
       add       r9d,0FFFFFFFC
M01_L31:
       shl       r11d,3
       sub       r9d,r11d
       jmp       near ptr M01_L08
M01_L32:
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
M01_L33:
       test      r9d,r9d
       je        short M01_L34
       inc       rcx
       mov       r10,r8
       lea       r8,[r10+2]
       movzx     r11d,al
       mov       [r10],r11w
       dec       r9d
       test      eax,8000
       jne       near ptr M01_L10
       test      r9d,r9d
       je        short M01_L34
       inc       rcx
       mov       r9d,eax
       shr       r9d,8
       mov       r10,r8
       lea       r8,[r10+2]
       movzx     r9d,r9b
       mov       [r10],r9w
       test      eax,800000
       jne       short M01_L35
M01_L34:
       mov       eax,1
       jmp       near ptr M01_L17
M01_L35:
       xor       r9d,r9d
       jmp       near ptr M01_L10
M01_L36:
       test      r9d,r9d
       je        near ptr M01_L15
       mov       [r8],r10w
       add       rcx,2
       add       r8,2
       dec       r9d
       cmp       rdx,rcx
       jb        near ptr M01_L15
       mov       eax,[rcx]
M01_L37:
       lea       r10d,[rax-8080E0]
       test      r10d,0C0C0F0
       je        near ptr M01_L26
       lea       r10d,[rax+7F7F7F10]
       test      r10d,0C0C0C0F8
       je        near ptr M01_L57
M01_L38:
       mov       eax,3
       jmp       near ptr M01_L17
M01_L39:
       test      r9d,r9d
       je        short M01_L34
       mov       [r8],ax
       inc       rcx
       add       r8,2
       dec       edx
M01_L40:
       dec       r9d
M01_L41:
       test      edx,edx
       jle       near ptr M01_L16
M01_L42:
       movzx     eax,byte ptr [rcx]
       cmp       eax,7F
       jbe       short M01_L39
       add       eax,0FFFFFF3E
       movzx     r10d,al
       cmp       r10d,1D
       jg        near ptr M01_L59
       jmp       near ptr M01_L58
M01_L43:
       mov       rdx,[rsp+38]
       mov       [rdx],rcx
       mov       r10,[rsp+40]
       mov       [r10],r8
       xor       eax,eax
       vzeroupper
       pop       rbx
       pop       rsi
       ret
M01_L44:
       cmp       rax,20
       jb        near ptr M01_L48
       lea       r11,[rax-20]
       vmovups   ymm0,[rcx]
       vptest    ymm0,ymmword ptr [7FFF5835CB20]
       jne       near ptr M01_L02
       vmovaps   ymm1,ymm0
       vpmovzxbw ymm1,xmm1
       vextracti128 xmm0,ymm0,1
       vpmovzxbw ymm0,xmm0
       vmovups   [r8],ymm1
       vmovups   [r8+20],ymm0
       lea       rbx,[r8+40]
       test      bl,1
       jne       short M01_L45
       and       rbx,0FFFFFFFFFFFFFFE0
       mov       r10,rbx
       sub       r10,r8
       shr       r10,1
       jmp       short M01_L47
M01_L45:
       mov       r10d,20
       cmp       r10,r11
       ja        near ptr M01_L02
M01_L46:
       vmovups   ymm0,[rcx+r10]
       vptest    ymm0,ymmword ptr [7FFF5835CB20]
       jne       near ptr M01_L02
       vmovaps   ymm1,ymm0
       vpmovzxbw ymm1,xmm1
       vextracti128 xmm0,ymm0,1
       vpmovzxbw ymm0,xmm0
       vmovups   [rbx],ymm1
       vmovups   [rbx+20],ymm0
       add       r10,20
       add       rbx,40
M01_L47:
       cmp       r10,r11
       jbe       short M01_L46
       jmp       near ptr M01_L02
M01_L48:
       lea       r11,[rax-10]
       vmovups   xmm0,[rcx]
       vptest    xmm0,xmmword ptr [7FFF5835CB20]
       jne       near ptr M01_L02
       vpmovzxbw xmm1,xmm0
       vpsrldq   xmm0,xmm0,8
       vpmovzxbw xmm0,xmm0
       vmovups   [r8],xmm1
       vmovups   [r8+10],xmm0
       lea       rbx,[r8+20]
       test      bl,1
       jne       short M01_L49
       and       rbx,0FFFFFFFFFFFFFFF0
       mov       r10,rbx
       sub       r10,r8
       shr       r10,1
       jmp       short M01_L51
M01_L49:
       mov       r10d,10
       cmp       r10,r11
       ja        near ptr M01_L02
M01_L50:
       vmovups   xmm0,[rcx+r10]
       vptest    xmm0,xmmword ptr [7FFF5835CB20]
       jne       near ptr M01_L02
       vpmovzxbw xmm1,xmm0
       vpsrldq   xmm0,xmm0,8
       vpmovzxbw xmm0,xmm0
       vmovups   [rbx],xmm1
       vmovups   [rbx+10],xmm0
       add       r10,10
       add       rbx,20
M01_L51:
       cmp       r10,r11
       jbe       short M01_L50
       jmp       near ptr M01_L02
M01_L52:
       lea       rsi,[r8+r10*2]
       vmovd     xmm0,ebx
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [rsi],xmm0
       add       r10,4
       cmp       r10,r11
       jbe       near ptr M01_L03
M01_L53:
       test      al,2
       je        short M01_L54
       movzx     ebx,word ptr [rcx+r10]
       test      ebx,80808080
       jne       near ptr M01_L04
       movzx     r11d,bl
       mov       [r8+r10*2],r11w
       mov       r11d,ebx
       shr       r11d,8
       mov       [r8+r10*2+2],r11w
       add       r10,2
M01_L54:
       test      al,1
       je        near ptr M01_L05
       movzx     ebx,byte ptr [rcx+r10]
       test      bl,80
       jne       near ptr M01_L05
       mov       [r8+r10*2],bx
       inc       r10
       jmp       near ptr M01_L05
M01_L55:
       movzx     eax,bl
       mov       [r8+r10*2],ax
       inc       r10
       shr       ebx,8
       jmp       near ptr M01_L04
M01_L56:
       mov       r10d,r9d
       jmp       near ptr M01_L20
M01_L57:
       movzx     r10d,ax
       ror       r10d,8
       add       r10d,0FFFFF70
       cmp       r10d,3FFFFFF
       ja        near ptr M01_L38
       cmp       r9d,2
       jl        near ptr M01_L34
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
       jmp       near ptr M01_L29
M01_L58:
       cmp       edx,2
       jl        near ptr M01_L62
       movzx     r10d,byte ptr [rcx+1]
       lea       r11d,[r10-80]
       movzx     r11d,r11b
       cmp       r11d,3F
       jg        near ptr M01_L38
       test      r9d,r9d
       je        near ptr M01_L34
       shl       eax,6
       add       eax,r10d
       mov       [r8],ax
       add       rcx,2
       add       r8,2
       add       edx,0FFFFFFFE
       jmp       near ptr M01_L40
M01_L59:
       cmp       r10d,2D
       jg        near ptr M01_L61
       cmp       edx,3
       jl        short M01_L60
       movzx     r10d,byte ptr [rcx+1]
       movzx     r11d,byte ptr [rcx+2]
       lea       ebx,[r10-80]
       movzx     ebx,bl
       cmp       ebx,3F
       jg        near ptr M01_L38
       lea       ebx,[r11-80]
       movzx     ebx,bl
       cmp       ebx,3F
       jg        near ptr M01_L38
       shl       eax,0C
       shl       r10d,6
       add       eax,r10d
       cmp       eax,20800
       jb        near ptr M01_L38
       add       eax,0FFFD2800
       cmp       eax,800
       jb        near ptr M01_L38
       test      r9d,r9d
       je        near ptr M01_L34
       add       r11d,eax
       add       r11d,0D780
       mov       [r8],r11w
       add       rcx,3
       add       r8,2
       add       edx,0FFFFFFFD
       jmp       near ptr M01_L40
M01_L60:
       cmp       edx,2
       jl        near ptr M01_L62
       movzx     edx,byte ptr [rcx+1]
       lea       r10d,[rdx-80]
       movzx     r10d,r10b
       cmp       r10d,3F
       jg        near ptr M01_L38
       shl       eax,6
       add       eax,edx
       cmp       eax,820
       jb        near ptr M01_L38
       add       eax,0FFFFF4A0
       cmp       eax,1F
       ja        short M01_L62
       jmp       near ptr M01_L38
M01_L61:
       cmp       r10d,32
       jg        near ptr M01_L38
       cmp       edx,2
       jl        short M01_L62
       movzx     r10d,byte ptr [rcx+1]
       lea       r9d,[r10-80]
       movzx     r9d,r9b
       cmp       r9d,3F
       jg        near ptr M01_L38
       shl       eax,6
       lea       eax,[rax+r10-0C10]
       cmp       eax,0FF
       ja        near ptr M01_L38
       cmp       edx,3
       jl        short M01_L62
       movzx     eax,byte ptr [rcx+2]
       add       eax,0FFFFFF80
       movzx     eax,al
       cmp       eax,3F
       jg        near ptr M01_L38
       cmp       edx,4
       jl        short M01_L62
       movzx     eax,byte ptr [rcx+3]
       add       eax,0FFFFFF80
       movzx     eax,al
       cmp       eax,3F
       jle       near ptr M01_L34
       jmp       near ptr M01_L38
M01_L62:
       mov       eax,2
       jmp       near ptr M01_L17
; Total bytes of code 2605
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
       jne       short M02_L01
       cmp       [rax],ecx
       jle       short M02_L03
       mov       rax,[rax+8]
       cmp       [rax],al
       add       edx,0FFFFFFFE
       movsxd    rcx,edx
       mov       rax,[rax+rcx*8+10]
       test      rax,rax
       je        short M02_L03
M02_L00:
       add       rsp,20
       pop       rbx
       ret
M02_L01:
       mov       ecx,ebx
       sar       ecx,18
       cmp       ecx,2
       jne       short M02_L02
       movsxd    rcx,edx
       add       rax,rcx
       jmp       short M02_L00
M02_L02:
       cmp       [rax+4],edx
       jle       short M02_L03
       mov       rcx,[rax+10]
       movsxd    rax,edx
       mov       rcx,[rcx+rax*8]
       test      rcx,rcx
       je        short M02_L03
       mov       rax,[rcx]
       test      rax,rax
       je        short M02_L03
       jmp       short M02_L00
M02_L03:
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
       jne       short M03_L00
       ret
M03_L00:
       jmp       qword ptr [7FFF584BE820]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```
```assembly
; System.Threading.Monitor.Enter(System.Object)
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       test      rbx,rbx
       je        short M04_L01
       mov       rcx,rbx
       call      qword ptr [7FFFB6551BE0]
       test      eax,eax
       je        short M04_L00
       add       rsp,20
       pop       rbx
       ret
M04_L00:
       mov       rcx,rbx
       lea       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       add       rsp,20
       pop       rbx
       jmp       qword ptr [rax]
M04_L01:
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
       je        short M05_L00
       mov       rcx,rbx
       call      00007FFFB7F7DE90
       test      eax,eax
       jne       short M05_L01
       add       rsp,20
       pop       rbx
       ret
M05_L00:
       xor       ecx,ecx
       call      qword ptr [7FFF586D6BE0]
       int       3
M05_L01:
       mov       ecx,eax
       mov       rdx,rbx
       add       rsp,20
       pop       rbx
       jmp       qword ptr [7FFF586D4468]
; Total bytes of code 56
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
       jmp       qword ptr [7FFF582E5C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```
```assembly
; System.ArgumentOutOfRangeException.ThrowIfNegative[[System.Int32, System.Private.CoreLib]](Int32, System.String)
       sub       rsp,28
       test      ecx,ecx
       jl        short M07_L00
       add       rsp,28
       ret
M07_L00:
       call      qword ptr [7FFFB6561910]
       int       3
; Total bytes of code 20
```
```assembly
; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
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
       xor       eax,eax
       mov       [rbp-48],rax
       mov       r8d,ecx
       mov       ecx,10
       mov       r9d,50
       test      dl,dl
       cmovne    ecx,r9d
       mov       [rbp-3C],ecx
       xor       edx,edx
       mov       [rbp-48],rdx
       mov       rcx,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       [rbp-0B0],rcx
       mov       edx,r8d
       mov       [rbp-0A4],edx
       mov       r8d,[rbp-3C]
       mov       [rbp-0A8],r8d
       lea       r9,[rbp-48]
       mov       [rbp-0B8],r9
       lea       rcx,[rbp-0A0]
       call      qword ptr [7FFFB6539030]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rcx,[rbp-0B0]
       mov       edx,[rbp-0A4]
       mov       r8d,[rbp-0A8]
       mov       r9,[rbp-0B8]
       call      qword ptr [rax]
       lea       rcx,[rbp-0A0]
       call      qword ptr [7FFFB6539038]; CORINFO_HELP_JIT_PINVOKE_END
       mov       rax,[rbp-48]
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
; Total bytes of code 193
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
       je        short M09_L01
M09_L00:
       mov       rax,rsi
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M09_L01:
       call      qword ptr [7FFFB653A0A0]
       mov       rdi,rax
       mov       rbp,[rdi+8]
       test      rbp,rbp
       jne       short M09_L02
       call      qword ptr [7FFFB6544E08]
       mov       rbp,rax
       mov       rdx,[rdi]
       mov       rcx,rbp
       call      qword ptr [7FFFB6549990]
       lea       rcx,[rdi+8]
       mov       rdx,rbp
       call      qword ptr [7FFFB6538FE8]; CORINFO_HELP_ASSIGN_REF
M09_L02:
       call      qword ptr [7FFFB6543658]
       mov       rdi,rax
       lea       rcx,[rdi+10]
       mov       rdx,rbp
       call      qword ptr [7FFFB6538FE8]; CORINFO_HELP_ASSIGN_REF
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFFB6554558]
       test      rax,rax
       je        short M09_L04
M09_L03:
       mov       [rsp+20],rax
       mov       rax,[rsp+20]
       mov       [rdi+18],rax
       jmp       short M09_L00
M09_L04:
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFFB6554560]
       jmp       short M09_L03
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

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.Utf8CharEnumeratorBenchmarks.Foreach_Utf8StringView_RuneEnumerator()
;         var view = ReadOnlyUtf8StringView.FromUtf8Span(_utf8Bytes);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         int sum = 0;
;         ^^^^^^^^^^^^
;         foreach (Rune r in view.EnumerateRunes())
;                            ^^^^^^^^^^^^^^^^^^^^^
;             sum += r.Value;
;             ^^^^^^^^^^^^^^^
;         return sum;
;         ^^^^^^^^^^^
       sub       rsp,28
       mov       rax,[rcx+8]
       test      rax,rax
       je        near ptr M00_L06
       lea       rcx,[rax+10]
       mov       eax,[rax+8]
M00_L00:
       xor       edx,edx
M00_L01:
       test      eax,eax
       je        near ptr M00_L05
       movzx     r8d,byte ptr [rcx]
       cmp       r8d,7F
       jbe       near ptr M00_L07
       mov       r10d,1
       add       r8d,0FFFFFF3E
       cmp       r8d,32
       ja        near ptr M00_L09
       shl       r8d,6
       cmp       eax,1
       jle       near ptr M00_L08
       movzx     r9d,byte ptr [rcx+1]
       movsx     r9,r9b
       cmp       r9d,0FFFFFFC0
       jge       near ptr M00_L09
       lea       r8d,[r8+r9+100]
       cmp       r8d,800
       jb        near ptr M00_L02
       lea       r9d,[r8-820]
       cmp       r9d,4EF
       ja        near ptr M00_L09
       lea       r9d,[r8-0B60]
       cmp       r9d,1F
       jbe       near ptr M00_L09
       lea       r9d,[r8-0C00]
       cmp       r9d,0F
       jbe       near ptr M00_L09
       mov       r10d,2
       cmp       eax,2
       jle       near ptr M00_L08
       movzx     r9d,byte ptr [rcx+2]
       movsx     r9,r9b
       cmp       r9d,0FFFFFFC0
       jge       short M00_L09
       shl       r8d,6
       lea       r8d,[r8+r9-1FF80]
       cmp       r8d,0FFFF
       jbe       short M00_L02
       mov       r10d,3
       cmp       eax,3
       jle       short M00_L08
       movzx     r9d,byte ptr [rcx+3]
       movsx     r9,r9b
       cmp       r9d,0FFFFFFC0
       jge       short M00_L09
       shl       r8d,6
       lea       r8d,[r8+r9-3FFF80]
M00_L02:
       inc       r10d
M00_L03:
       mov       r9d,r8d
M00_L04:
       cmp       r10d,eax
       ja        short M00_L10
       mov       r8d,r10d
       add       rcx,r8
       sub       eax,r10d
       add       edx,r9d
       jmp       near ptr M00_L01
M00_L05:
       mov       eax,edx
       add       rsp,28
       ret
M00_L06:
       xor       ecx,ecx
       xor       eax,eax
       jmp       near ptr M00_L00
M00_L07:
       mov       r10d,1
       jmp       short M00_L03
M00_L08:
       mov       r9d,0FFFD
       jmp       short M00_L04
M00_L09:
       jmp       short M00_L08
M00_L10:
       call      qword ptr [7FFF58497D50]
       int       3
; Total bytes of code 336
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.Utf8CharEnumeratorBenchmarks.Foreach_Utf8StringView_CharEnumerator()
;         var view = ReadOnlyUtf8StringView.FromUtf8Span(_utf8Bytes);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         int sum = 0;
;         ^^^^^^^^^^^^
;         foreach (char c in view.EnumerateChars())
;                            ^^^^^^^^^^^^^^^^^^^^^
;             sum += c;
;             ^^^^^^^^^
;         return sum;
;         ^^^^^^^^^^^
       push      rbx
       sub       rsp,30
       xor       eax,eax
       mov       [rsp+28],rax
       mov       rax,[rcx+8]
       test      rax,rax
       je        near ptr M00_L09
       lea       rcx,[rax+10]
       mov       eax,[rax+8]
M00_L00:
       xor       edx,edx
       xor       r8d,r8d
       xor       r10d,r10d
       jmp       short M00_L03
M00_L01:
       mov       r9d,r8d
       xor       r10d,r10d
M00_L02:
       add       edx,r9d
M00_L03:
       xor       r9d,r9d
       mov       [rsp+28],r9d
       test      r10d,r10d
       jne       short M00_L01
       test      eax,eax
       je        near ptr M00_L08
       movzx     r9d,byte ptr [rcx]
       cmp       r9d,7F
       jbe       near ptr M00_L10
       mov       r11d,1
       add       r9d,0FFFFFF3E
       cmp       r9d,32
       ja        near ptr M00_L12
       shl       r9d,6
       cmp       eax,1
       jle       near ptr M00_L11
       movzx     ebx,byte ptr [rcx+1]
       movsx     rbx,bl
       cmp       ebx,0FFFFFFC0
       jge       near ptr M00_L12
       lea       r9d,[r9+rbx+100]
       cmp       r9d,800
       jb        near ptr M00_L04
       lea       ebx,[r9-820]
       cmp       ebx,4EF
       ja        near ptr M00_L12
       lea       ebx,[r9-0B60]
       cmp       ebx,1F
       jbe       near ptr M00_L12
       lea       ebx,[r9-0C00]
       cmp       ebx,0F
       jbe       near ptr M00_L12
       mov       r11d,2
       cmp       eax,2
       jle       near ptr M00_L11
       movzx     ebx,byte ptr [rcx+2]
       movsx     rbx,bl
       cmp       ebx,0FFFFFFC0
       jge       near ptr M00_L12
       shl       r9d,6
       lea       r9d,[r9+rbx-1FF80]
       cmp       r9d,0FFFF
       jbe       short M00_L04
       mov       r11d,3
       cmp       eax,3
       jle       near ptr M00_L11
       movzx     ebx,byte ptr [rcx+3]
       movsx     rbx,bl
       cmp       ebx,0FFFFFFC0
       jge       near ptr M00_L12
       shl       r9d,6
       lea       r9d,[r9+rbx-3FFF80]
M00_L04:
       inc       r11d
M00_L05:
       mov       ebx,r9d
M00_L06:
       cmp       r11d,eax
       ja        near ptr M00_L13
       mov       r9d,r11d
       add       rcx,r9
       sub       eax,r11d
       cmp       ebx,0FFFF
       jbe       short M00_L07
       xor       r8d,r8d
       mov       [rsp+28],r8d
       mov       word ptr [rsp+28],0
       mov       word ptr [rsp+2A],0
       lea       r10,[rsp+2A]
       lea       r8d,[rbx+35F0000]
       shr       r8d,0A
       mov       [rsp+28],r8w
       and       ebx,3FF
       add       ebx,0DC00
       mov       [r10],bx
       movzx     r9d,word ptr [rsp+28]
       movzx     r8d,word ptr [rsp+2A]
       mov       r10d,1
       jmp       near ptr M00_L02
M00_L07:
       movzx     r9d,bx
       jmp       near ptr M00_L02
M00_L08:
       mov       eax,edx
       add       rsp,30
       pop       rbx
       ret
M00_L09:
       xor       ecx,ecx
       xor       eax,eax
       jmp       near ptr M00_L00
M00_L10:
       mov       r11d,1
       jmp       near ptr M00_L05
M00_L11:
       mov       ebx,0FFFD
       jmp       near ptr M00_L06
M00_L12:
       jmp       short M00_L11
M00_L13:
       call      qword ptr [7FFF584C7D50]
       int       3
; Total bytes of code 479
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.Utf8CharEnumeratorBenchmarks.Baseline_ArrayPool_EncodingGetChars()
;         int maxChars = Encoding.UTF8.GetMaxCharCount(_utf8Bytes.Length);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         char[] rented = ArrayPool<char>.Shared.Rent(maxChars);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             int charCount = Encoding.UTF8.GetChars(_utf8Bytes, 0, _utf8Bytes.Length, rented, 0);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             int sum = 0;
;             ^^^^^^^^^^^^
;             for (int i = 0; i < charCount; i++)
;                  ^^^^^^^^^
;                 sum += rented[i];
;                 ^^^^^^^^^^^^^^^^^
;             return sum;
;             ^^^^^^^^^^^
;     }
;     ^
;             ArrayPool<char>.Shared.Return(rented);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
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
       sub       rsp,0B8
       lea       rbp,[rsp+0F0]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-70],ymm4
       vmovdqa   xmmword ptr [rbp-50],xmm4
       xor       eax,eax
       mov       [rbp-40],rax
       mov       rbx,rcx
       mov       rcx,17C5D000108
       mov       rsi,[rcx]
       mov       rcx,[rbx+8]
       mov       ecx,[rcx+8]
       cmp       ecx,7FFFFFFE
       ja        near ptr M00_L15
       inc       ecx
       mov       edi,ecx
       mov       rcx,17C5D0002B0
       mov       r14,[rcx]
       mov       r15,r14
       mov       rcx,17C5D0002B8
       mov       r13,[rcx]
       lea       ecx,[rdi-1]
       or        ecx,0F
       xor       r12d,r12d
       lzcnt     r12d,ecx
       xor       r12d,1F
       add       r12d,0FFFFFFFD
       mov       rcx,gs:[58]
       mov       rcx,[rcx+48]
       cmp       dword ptr [rcx+238],3
       jle       near ptr M00_L16
       mov       rcx,[rcx+240]
       mov       rax,[rcx+18]
       test      rax,rax
       je        near ptr M00_L16
M00_L00:
       mov       rcx,[rax+10]
       test      rcx,rcx
       je        near ptr M00_L18
       mov       eax,[rcx+8]
       cmp       eax,r12d
       jbe       near ptr M00_L18
       mov       eax,r12d
       shl       rax,4
       mov       rdx,[rcx+rax+10]
       test      rdx,rdx
       je        near ptr M00_L18
       xor       r8d,r8d
       mov       [rcx+rax+10],r8
       cmp       byte ptr [r13+9D],0
       jne       near ptr M00_L17
M00_L01:
       mov       [rbp-90],rdx
       mov       rcx,[rbx+8]
       mov       rbx,rcx
       mov       edi,[rcx+8]
       test      rdx,rdx
       je        near ptr M00_L08
       mov       ecx,[rbx+8]
       cmp       ecx,edi
       jl        near ptr M00_L09
       mov       r14d,[rdx+8]
       mov       [rbp-58],rbx
       test      ecx,ecx
       je        near ptr M00_L10
       add       rbx,10
M00_L02:
       mov       [rbp-60],rdx
       test      r14d,r14d
       je        near ptr M00_L11
       add       rdx,10
       mov       r15,rdx
M00_L03:
       mov       r13d,r14d
       lea       rcx,[rbp-68]
       mov       [rsp+20],rcx
       lea       rcx,[rbp-70]
       mov       [rsp+28],rcx
       mov       rcx,rbx
       mov       edx,edi
       mov       r8,r15
       mov       r9d,r13d
       call      qword ptr [7FFF584B4E70]; System.Text.Unicode.Utf8Utility.TranscodeToUtf16(Byte*, Int32, Char*, Int32, Byte* ByRef, Char* ByRef)
       mov       ecx,[rbp-68]
       sub       ecx,ebx
       mov       rax,[rbp-70]
       sub       rax,r15
       mov       r10,rax
       shr       r10,3F
       add       rax,r10
       sar       rax,1
       cmp       ecx,edi
       jne       near ptr M00_L12
M00_L04:
       xor       ecx,ecx
       mov       [rbp-58],rcx
       mov       [rbp-60],rcx
       xor       ecx,ecx
       xor       edx,edx
       test      eax,eax
       jle       short M00_L06
       cmp       r14d,eax
       jl        short M00_L07
       mov       r8,[rbp-90]
       lea       rdx,[r8+10]
M00_L05:
       movzx     r10d,word ptr [rdx]
       add       ecx,r10d
       add       rdx,2
       dec       eax
       jne       short M00_L05
M00_L06:
       mov       r8,[rbp-90]
       mov       [rbp-3C],ecx
       jmp       near ptr M00_L14
M00_L07:
       cmp       edx,r14d
       jae       short M00_L13
       mov       r10d,edx
       mov       r8,[rbp-90]
       movzx     r10d,word ptr [r8+r10*2+10]
       add       r10d,ecx
       mov       ecx,r10d
       inc       edx
       cmp       edx,eax
       jl        short M00_L07
       jmp       short M00_L06
M00_L08:
       mov       ecx,0E
       mov       edx,31
       call      qword ptr [7FFF586D43C0]
       int       3
M00_L09:
       mov       ecx,0A
       mov       edx,3
       call      qword ptr [7FFF58645890]
       int       3
M00_L10:
       xor       ebx,ebx
       jmp       near ptr M00_L02
M00_L11:
       xor       r15d,r15d
       jmp       near ptr M00_L03
M00_L12:
       mov       [rsp+20],r13d
       mov       [rsp+28],ecx
       mov       [rsp+30],eax
       mov       dword ptr [rsp+38],1
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r8d,edi
       mov       r9,r15
       call      qword ptr [7FFF586D6A30]
       jmp       near ptr M00_L04
M00_L13:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L14:
       call      M00_L38
       nop
       mov       eax,[rbp-3C]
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
M00_L15:
       call      qword ptr [7FFF586D6A48]
       int       3
M00_L16:
       mov       ecx,3
       call      qword ptr [7FFF586D43D8]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       near ptr M00_L00
M00_L17:
       mov       [rbp-98],rdx
       mov       rcx,rdx
       call      qword ptr [7FFF586D4498]
       mov       r15d,eax
       mov       rdi,[rbp-98]
       mov       eax,[rdi+8]
       mov       [rbp-4C],eax
       mov       rcx,r14
       call      qword ptr [7FFF586D4498]
       mov       r9d,eax
       mov       [rsp+20],r12d
       mov       edx,r15d
       mov       r8d,[rbp-4C]
       mov       rcx,r13
       call      qword ptr [7FFF586D6A00]
       mov       rdx,rdi
       jmp       near ptr M00_L01
M00_L18:
       mov       rcx,[r15+10]
       cmp       [rcx+8],r12d
       jbe       near ptr M00_L31
       mov       eax,r12d
       mov       rcx,[rcx+rax*8+10]
       test      rcx,rcx
       je        near ptr M00_L30
       mov       rdi,[rcx+8]
       mov       rcx,offset MT_System.Threading.ProcessorIdCache
       call      qword ptr [7FFF582E5740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       cmp       byte ptr [7FFF5822B0FC],0
       je        short M00_L19
       call      qword ptr [7FFF586D4420]
       mov       r14d,eax
       jmp       short M00_L21
M00_L19:
       mov       ecx,5
       call      qword ptr [7FFF586D4438]
       mov       r14d,[rax+10]
       mov       ecx,5
       call      qword ptr [7FFF586D4438]
       lea       ecx,[r14-1]
       mov       [rax+10],ecx
       movzx     eax,r14w
       test      eax,eax
       jne       short M00_L20
       call      qword ptr [7FFF586D4450]
       mov       r14d,eax
       jmp       short M00_L21
M00_L20:
       sar       r14d,10
M00_L21:
       mov       rcx,offset MT_System.Buffers.SharedArrayPoolStatics
       call      qword ptr [7FFF582E5740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       eax,r14d
       xor       edx,edx
       div       dword ptr [7FFF5822B0F0]
       mov       r14d,edx
       xor       eax,eax
       jmp       near ptr M00_L25
M00_L22:
       cmp       r14d,[rdi+8]
       jae       near ptr M00_L36
       mov       ecx,r14d
       mov       rdx,[rdi+rcx*8+10]
       mov       [rbp-0A8],rdx
       cmp       [rdx],dl
       xor       r8d,r8d
       mov       [rbp-0A0],r8
       mov       rcx,rdx
       call      qword ptr [7FFF585BF9D8]; System.Threading.Monitor.Enter(System.Object)
       mov       rdx,[rbp-0A8]
       mov       rcx,[rdx+8]
       mov       eax,[rdx+10]
       dec       eax
       cmp       [rcx+8],eax
       jbe       short M00_L23
       mov       r8d,eax
       mov       r8,[rcx+r8*8+10]
       mov       [rbp-0A0],r8
       mov       r10d,eax
       xor       r9d,r9d
       mov       [rcx+r10*8+10],r9
       mov       [rdx+10],eax
M00_L23:
       mov       rcx,rdx
       call      qword ptr [7FFF582E6820]; System.Threading.Monitor.Exit(System.Object)
       mov       rcx,[rbp-0A0]
       test      rcx,rcx
       jne       short M00_L26
       inc       r14d
       cmp       [rdi+8],r14d
       jne       short M00_L24
       xor       r14d,r14d
M00_L24:
       mov       eax,[rbp-50]
       inc       eax
M00_L25:
       mov       [rbp-50],eax
       cmp       [rdi+8],eax
       jg        near ptr M00_L22
       jmp       short M00_L27
M00_L26:
       mov       rdi,rcx
       jmp       short M00_L28
M00_L27:
       xor       edi,edi
M00_L28:
       test      rdi,rdi
       je        short M00_L30
       cmp       byte ptr [r13+9D],0
       je        short M00_L29
       mov       rcx,rdi
       call      qword ptr [7FFF586D4498]
       mov       r14d,eax
       mov       eax,[rdi+8]
       mov       [rbp-48],eax
       mov       rcx,r15
       call      qword ptr [7FFF586D4498]
       mov       r9d,eax
       mov       [rsp+20],r12d
       mov       edx,r14d
       mov       r8d,[rbp-48]
       mov       rcx,r13
       call      qword ptr [7FFF586D6A00]
       mov       rdx,rdi
       jmp       near ptr M00_L01
M00_L29:
       mov       rdx,rdi
       jmp       near ptr M00_L01
M00_L30:
       mov       ecx,10
       shlx      edi,ecx,r12d
       jmp       short M00_L33
M00_L31:
       test      edi,edi
       jne       short M00_L32
       mov       rcx,offset MT_System.Array+EmptyArray<System.Char>
       call      qword ptr [7FFF582E5728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,17C5D001338
       mov       rdx,[rcx]
       jmp       near ptr M00_L01
M00_L32:
       mov       ecx,edi
       mov       rdx,17C241B1AF8
       call      qword ptr [7FFF585BC510]; System.ArgumentOutOfRangeException.ThrowIfNegative[[System.Int32, System.Private.CoreLib]](Int32, System.String)
M00_L33:
       cmp       edi,400
       jge       short M00_L34
       movsxd    rdx,edi
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rdi,rax
       jmp       short M00_L35
M00_L34:
       mov       ecx,edi
       xor       edx,edx
       call      qword ptr [7FFF58646BC8]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       rdi,rax
M00_L35:
       cmp       byte ptr [r13+9D],0
       je        near ptr M00_L37
       cmp       [rdi],dil
       mov       rcx,rdi
       call      qword ptr [7FFF586D4498]
       mov       r14d,eax
       mov       eax,[rdi+8]
       mov       [rbp-40],eax
       mov       rcx,r15
       call      qword ptr [7FFF586D4498]
       mov       r9d,eax
       mov       dword ptr [rsp+20],0FFFFFFFF
       mov       edx,r14d
       mov       r8d,[rbp-40]
       mov       rcx,r13
       call      qword ptr [7FFF586D6A00]
       mov       eax,[rdi+8]
       mov       [rbp-44],eax
       mov       rcx,r15
       call      qword ptr [7FFF586D4498]
       mov       r9d,eax
       mov       rcx,[r15+10]
       mov       edx,1
       mov       r8d,2
       cmp       [rcx+8],r12d
       cmovg     edx,r8d
       mov       dword ptr [rsp+20],0FFFFFFFF
       mov       [rsp+28],edx
       mov       rcx,r13
       mov       edx,r14d
       mov       r8d,[rbp-44]
       call      qword ptr [7FFF586D6A18]
       mov       rdx,rdi
       jmp       near ptr M00_L01
M00_L36:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L37:
       mov       rdx,rdi
       jmp       near ptr M00_L01
M00_L38:
       sub       rsp,48
       mov       rcx,17C5D0002B0
       mov       rbx,[rcx]
       cmp       qword ptr [rbp-90],0
       jne       short M00_L39
       mov       ecx,2
       call      qword ptr [7FFF582EFD38]
       int       3
M00_L39:
       mov       r8,[rbp-90]
       mov       r14d,[r8+8]
       lea       ecx,[r14-1]
       or        ecx,0F
       xor       esi,esi
       lzcnt     esi,ecx
       xor       esi,1F
       add       esi,0FFFFFFFD
       mov       rcx,gs:[58]
       mov       rcx,[rcx+48]
       cmp       dword ptr [rcx+238],3
       jle       short M00_L40
       mov       r8,[rbp-90]
       mov       rcx,[rcx+240]
       mov       rax,[rcx+18]
       test      rax,rax
       jne       short M00_L41
M00_L40:
       mov       ecx,3
       call      qword ptr [7FFF586D43D8]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       mov       r8,[rbp-90]
M00_L41:
       mov       rax,[rax+10]
       test      rax,rax
       jne       short M00_L42
       mov       rcx,rbx
       call      qword ptr [7FFF584B5EF0]; System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].InitializeTlsBucketsAndTrimming()
       mov       r8,[rbp-90]
M00_L42:
       xor       edi,edi
       mov       r15d,1
       mov       ecx,[rax+8]
       cmp       ecx,esi
       jbe       near ptr M00_L60
       mov       edi,1
       mov       ecx,10
       shlx      ecx,ecx,esi
       cmp       r14d,ecx
       je        short M00_L43
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       call      qword ptr [7FFF586D43F0]
       mov       rbx,rax
       mov       ecx,29B
       mov       rdx,7FFF58224000
       call      qword ptr [7FFF582EF210]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,r14
       call      qword ptr [7FFF585B7EE8]
       mov       rcx,r14
       call      CORINFO_HELP_THROW
       int       3
M00_L43:
       mov       ecx,esi
       shl       rcx,4
       lea       r13,[rax+rcx+10]
       mov       r12,[r13]
       mov       rcx,r13
       mov       rdx,r8
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       [r13+8],ecx
       test      r12,r12
       je        near ptr M00_L60
       mov       rcx,[rbx+10]
       cmp       esi,[rcx+8]
       jae       near ptr M00_L63
       mov       edx,esi
       mov       rax,[rcx+rdx*8+10]
       test      rax,rax
       jne       short M00_L44
       mov       rcx,rbx
       mov       edx,esi
       call      qword ptr [7FFF586D4408]
M00_L44:
       mov       r15,[rax+8]
       test      byte ptr [7FFF586CF550],1
       jne       short M00_L45
       mov       rcx,offset MT_System.Threading.ProcessorIdCache
       call      qword ptr [7FFF582E5740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
M00_L45:
       cmp       byte ptr [7FFF5822B0FC],0
       je        short M00_L46
       call      qword ptr [7FFF586D4420]
       mov       r13d,eax
       jmp       short M00_L48
M00_L46:
       mov       ecx,5
       call      qword ptr [7FFF586D4438]
       mov       r13d,[rax+10]
       mov       ecx,5
       call      qword ptr [7FFF586D4438]
       lea       ecx,[r13-1]
       mov       [rax+10],ecx
       movzx     eax,r13w
       test      eax,eax
       jne       short M00_L47
       call      qword ptr [7FFF586D4450]
       mov       r13d,eax
       jmp       short M00_L48
M00_L47:
       sar       r13d,10
M00_L48:
       test      byte ptr [7FFF586CF3E0],1
       jne       short M00_L49
       mov       rcx,offset MT_System.Buffers.SharedArrayPoolStatics
       call      qword ptr [7FFF582E5740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
M00_L49:
       mov       eax,r13d
       xor       edx,edx
       div       dword ptr [7FFF5822B0F0]
       mov       r13d,edx
       mov       eax,[r15+8]
       mov       [rbp-80],eax
       test      eax,eax
       jle       near ptr M00_L59
       mov       [rbp-84],eax
M00_L50:
       cmp       r13d,eax
       jae       near ptr M00_L63
       mov       ecx,r13d
       mov       r8,[r15+rcx*8+10]
       mov       [rbp-0B0],r8
       cmp       [r8],r8b
       xor       r10d,r10d
       mov       [rbp-78],r10d
       mov       rcx,r8
       call      00007FFFB7F7DF70
       test      eax,eax
       jne       short M00_L51
       mov       rcx,[rbp-0B0]
       call      qword ptr [7FFF586D4468]
M00_L51:
       mov       rax,[rbp-0B0]
       mov       rcx,[rax+8]
       mov       r8d,[rax+10]
       mov       [rbp-7C],r8d
       cmp       [rcx+8],r8d
       jbe       short M00_L53
       test      r8d,r8d
       jne       short M00_L55
       xor       edx,edx
       mov       [rax+14],edx
M00_L52:
       movsxd    rdx,r8d
       lea       rcx,[rcx+rdx*8+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rbp-7C]
       inc       ecx
       mov       rax,[rbp-0B0]
       mov       [rax+10],ecx
       mov       dword ptr [rbp-78],1
M00_L53:
       mov       rcx,rax
       call      00007FFFB7F7DE90
       test      eax,eax
       je        short M00_L54
       mov       ecx,eax
       mov       rdx,[rbp-0B0]
       call      qword ptr [7FFF586D4480]
M00_L54:
       cmp       dword ptr [rbp-78],0
       je        short M00_L56
       jmp       short M00_L58
M00_L55:
       jmp       short M00_L52
M00_L56:
       inc       r13d
       mov       ecx,[rbp-80]
       cmp       ecx,r13d
       jne       short M00_L57
       xor       r13d,r13d
M00_L57:
       mov       edx,[rbp-84]
       dec       edx
       mov       [rbp-84],edx
       mov       eax,ecx
       jne       near ptr M00_L50
       jmp       short M00_L59
M00_L58:
       mov       r15d,1
       jmp       short M00_L60
M00_L59:
       xor       r15d,r15d
M00_L60:
       mov       r8,[rbp-90]
       mov       rcx,17C5D0002B8
       mov       r13,[rcx]
       cmp       byte ptr [r13+9D],0
       je        near ptr M00_L64
       test      r14d,r14d
       je        near ptr M00_L64
       mov       rcx,r8
       call      qword ptr [7FFF586D4498]
       mov       r12d,eax
       mov       [rbp-74],r14d
       mov       rcx,rbx
       call      qword ptr [7FFF586D4498]
       mov       [rsp+20],eax
       mov       rcx,r13
       mov       r8d,r12d
       mov       r9d,[rbp-74]
       mov       edx,3
       call      qword ptr [7FFF586D44B0]
       test      r15d,edi
       jne       short M00_L64
       mov       rcx,[rbp-90]
       call      qword ptr [7FFF586D4498]
       mov       r15d,eax
       mov       rcx,rbx
       call      qword ptr [7FFF586D4498]
       mov       r9d,eax
       test      edi,edi
       jne       short M00_L61
       mov       ecx,0FFFFFFFF
       mov       edx,1
       jmp       short M00_L62
M00_L61:
       mov       ecx,esi
       xor       edx,edx
M00_L62:
       mov       [rsp+20],ecx
       mov       [rsp+28],edx
       mov       rcx,r13
       mov       edx,r15d
       mov       r8d,r14d
       call      qword ptr [7FFF586D44C8]
       jmp       short M00_L64
M00_L63:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L64:
       add       rsp,48
       ret
; Total bytes of code 2307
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
       jb        near ptr M01_L02
       cmp       rax,40
       jb        near ptr M01_L44
       lea       r11,[rax-40]
       vmovups   zmm0,[rcx]
       vbroadcastss zmm1,dword ptr [7FFF5835CC20]
       vptestmd  k1,zmm0,zmm1
       kortestw  k1,k1
       jne       near ptr M01_L02
       vmovaps   zmm2,zmm0
       vpmovzxbw zmm2,ymm2
       vextracti32x8 ymm0,zmm0,1
       vpmovzxbw zmm0,ymm0
       vmovups   [r8],zmm2
       vmovups   [r8+40],zmm0
       lea       rbx,[r8+80]
       test      bl,1
       jne       near ptr M01_L18
       and       rbx,0FFFFFFFFFFFFFFC0
       mov       r10,rbx
       sub       r10,r8
       shr       r10,1
M01_L00:
       cmp       r10,r11
       ja        short M01_L02
M01_L01:
       vmovups   zmm0,[rcx+r10]
       vptestmd  k1,zmm0,zmm1
       kortestw  k1,k1
       jne       short M01_L02
       vmovaps   zmm2,zmm0
       vpmovzxbw zmm2,ymm2
       vextracti32x8 ymm0,zmm0,1
       vpmovzxbw zmm0,ymm0
       vmovups   [rbx],zmm2
       vmovups   [rbx+40],zmm0
       add       r10,40
       add       rbx,80
       cmp       r10,r11
       jbe       short M01_L01
M01_L02:
       sub       rax,r10
       cmp       rax,4
       jb        near ptr M01_L53
       lea       r11,[r10+rax-4]
M01_L03:
       mov       ebx,[rcx+r10]
       test      ebx,80808080
       je        near ptr M01_L52
M01_L04:
       movzx     eax,bl
       test      al,80
       je        near ptr M01_L55
M01_L05:
       add       rcx,r10
       lea       r8,[r8+r10*2]
       cmp       r10d,edx
       je        near ptr M01_L43
       sub       edx,r10d
       sub       r9d,r10d
       cmp       edx,4
       jl        near ptr M01_L41
       mov       edx,edx
       lea       rdx,[rcx+rdx-4]
M01_L06:
       mov       eax,[rcx]
M01_L07:
       test      eax,80808080
       je        near ptr M01_L19
M01_L08:
       test      al,80
       jne       short M01_L12
       cmp       r9d,3
       jl        near ptr M01_L33
       mov       r10d,1
       movzx     r11d,al
       mov       [r8],r11w
       test      eax,8000
       je        near ptr M01_L32
M01_L09:
       add       rcx,r10
       lea       r8,[r8+r10*2]
       sub       r9d,r10d
M01_L10:
       cmp       rcx,rdx
       ja        near ptr M01_L15
M01_L11:
       mov       eax,[rcx]
M01_L12:
       lea       r10d,[rax-80C0]
       test      r10d,0C0E0
       jne       near ptr M01_L37
       cmp       al,0C2
       jb        near ptr M01_L38
       mov       r10d,eax
       and       r10d,0C0FF0000
       add       r10d,7F3E0000
       cmp       r10d,1D0000
       ja        short M01_L14
M01_L13:
       cmp       r9d,2
       jl        near ptr M01_L15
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
       ja        near ptr M01_L15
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
       jne       near ptr M01_L36
       test      eax,eax
       jge       near ptr M01_L28
       cmp       r9d,2
       jl        short M01_L15
       mov       [r8],r10w
       shr       eax,10
       movzx     r10d,al
       mov       [r8+2],r10w
       add       rcx,3
       add       r8,4
       add       r9d,0FFFFFFFE
       cmp       rdx,rcx
       jae       near ptr M01_L11
M01_L15:
       sub       edx,ecx
       add       edx,4
       test      edx,edx
       jg        near ptr M01_L42
M01_L16:
       xor       eax,eax
M01_L17:
       mov       rdx,[rsp+38]
       mov       [rdx],rcx
       mov       r10,[rsp+40]
       mov       [r10],r8
       vzeroupper
       pop       rbx
       pop       rsi
       ret
M01_L18:
       mov       r10d,40
       jmp       near ptr M01_L00
M01_L19:
       cmp       r9d,4
       jl        short M01_L15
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
       ja        near ptr M01_L56
M01_L20:
       shr       r10d,3
       xor       r11d,r11d
       test      r10d,r10d
       je        short M01_L22
M01_L21:
       mov       eax,[rcx]
       mov       ebx,[rcx+4]
       mov       esi,eax
       or        esi,ebx
       test      esi,80808080
       jne       near ptr M01_L30
       add       rcx,8
       vmovd     xmm0,eax
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       vmovd     xmm0,ebx
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8+8],xmm0
       add       r8,10
       inc       r11d
       cmp       r11d,r10d
       jb        short M01_L21
M01_L22:
       lea       eax,[r11*8]
       sub       r9d,eax
       jmp       near ptr M01_L29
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
       jge       near ptr M01_L27
M01_L25:
       cmp       rcx,rdx
       ja        near ptr M01_L15
       mov       eax,[rcx]
       lea       r10d,[rax-8080E0]
       test      r10d,0C0C0F0
       jne       near ptr M01_L07
M01_L26:
       test      eax,200F
       je        near ptr M01_L38
       lea       r10d,[rax-200D]
       test      r10d,200F
       je        near ptr M01_L38
       test      r9d,r9d
       je        near ptr M01_L34
       lea       r10d,[rax+20000000]
       test      r10d,0F0000000
       jne       near ptr M01_L23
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
M01_L27:
       test      r9d,r9d
       je        near ptr M01_L34
       shr       eax,18
       mov       [r8],ax
       inc       rcx
       add       r8,2
       dec       r9d
       jmp       near ptr M01_L25
M01_L28:
       cmp       r9d,3
       jl        near ptr M01_L15
       mov       [r8],r10w
       shr       eax,10
       movzx     r10d,al
       mov       [r8+2],r10w
       shr       eax,8
       mov       [r8+4],ax
       add       rcx,4
       add       r8,6
       add       r9d,0FFFFFFFD
M01_L29:
       cmp       rcx,rdx
       jbe       near ptr M01_L06
       jmp       near ptr M01_L15
M01_L30:
       test      eax,80808080
       je        near ptr M01_L57
M01_L31:
       shl       r11d,3
       sub       r9d,r11d
       jmp       near ptr M01_L08
M01_L32:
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
M01_L33:
       test      r9d,r9d
       je        short M01_L34
       inc       rcx
       mov       r10,r8
       lea       r8,[r10+2]
       movzx     r11d,al
       mov       [r10],r11w
       dec       r9d
       test      eax,8000
       jne       near ptr M01_L10
       test      r9d,r9d
       je        short M01_L34
       inc       rcx
       mov       r9d,eax
       shr       r9d,8
       mov       r10,r8
       lea       r8,[r10+2]
       movzx     r9d,r9b
       mov       [r10],r9w
       test      eax,800000
       jne       short M01_L35
M01_L34:
       mov       eax,1
       jmp       near ptr M01_L17
M01_L35:
       xor       r9d,r9d
       jmp       near ptr M01_L10
M01_L36:
       test      r9d,r9d
       je        near ptr M01_L15
       mov       [r8],r10w
       add       rcx,2
       add       r8,2
       dec       r9d
       cmp       rdx,rcx
       jb        near ptr M01_L15
       mov       eax,[rcx]
M01_L37:
       lea       r10d,[rax-8080E0]
       test      r10d,0C0C0F0
       je        near ptr M01_L26
       lea       r10d,[rax+7F7F7F10]
       test      r10d,0C0C0C0F8
       je        near ptr M01_L58
M01_L38:
       mov       eax,3
       jmp       near ptr M01_L17
M01_L39:
       test      r9d,r9d
       je        short M01_L34
       mov       [r8],ax
       inc       rcx
       add       r8,2
       dec       edx
M01_L40:
       dec       r9d
M01_L41:
       test      edx,edx
       jle       near ptr M01_L16
M01_L42:
       movzx     eax,byte ptr [rcx]
       cmp       eax,7F
       jbe       short M01_L39
       add       eax,0FFFFFF3E
       movzx     r10d,al
       cmp       r10d,1D
       jg        near ptr M01_L60
       jmp       near ptr M01_L59
M01_L43:
       mov       rdx,[rsp+38]
       mov       [rdx],rcx
       mov       r10,[rsp+40]
       mov       [r10],r8
       xor       eax,eax
       vzeroupper
       pop       rbx
       pop       rsi
       ret
M01_L44:
       cmp       rax,20
       jb        near ptr M01_L48
       lea       r11,[rax-20]
       vmovups   ymm0,[rcx]
       vptest    ymm0,ymmword ptr [7FFF5835CC40]
       jne       near ptr M01_L02
       vmovaps   ymm1,ymm0
       vpmovzxbw ymm1,xmm1
       vextracti128 xmm0,ymm0,1
       vpmovzxbw ymm0,xmm0
       vmovups   [r8],ymm1
       vmovups   [r8+20],ymm0
       lea       rbx,[r8+40]
       test      bl,1
       jne       short M01_L45
       and       rbx,0FFFFFFFFFFFFFFE0
       mov       r10,rbx
       sub       r10,r8
       shr       r10,1
       jmp       short M01_L47
M01_L45:
       mov       r10d,20
       cmp       r10,r11
       ja        near ptr M01_L02
M01_L46:
       vmovups   ymm0,[rcx+r10]
       vptest    ymm0,ymmword ptr [7FFF5835CC40]
       jne       near ptr M01_L02
       vmovaps   ymm1,ymm0
       vpmovzxbw ymm1,xmm1
       vextracti128 xmm0,ymm0,1
       vpmovzxbw ymm0,xmm0
       vmovups   [rbx],ymm1
       vmovups   [rbx+20],ymm0
       add       r10,20
       add       rbx,40
M01_L47:
       cmp       r10,r11
       jbe       short M01_L46
       jmp       near ptr M01_L02
M01_L48:
       lea       r11,[rax-10]
       vmovups   xmm0,[rcx]
       vptest    xmm0,xmmword ptr [7FFF5835CC40]
       jne       near ptr M01_L02
       vpmovzxbw xmm1,xmm0
       vpsrldq   xmm0,xmm0,8
       vpmovzxbw xmm0,xmm0
       vmovups   [r8],xmm1
       vmovups   [r8+10],xmm0
       lea       rbx,[r8+20]
       test      bl,1
       jne       short M01_L49
       and       rbx,0FFFFFFFFFFFFFFF0
       mov       r10,rbx
       sub       r10,r8
       shr       r10,1
       jmp       short M01_L51
M01_L49:
       mov       r10d,10
       cmp       r10,r11
       ja        near ptr M01_L02
M01_L50:
       vmovups   xmm0,[rcx+r10]
       vptest    xmm0,xmmword ptr [7FFF5835CC40]
       jne       near ptr M01_L02
       vpmovzxbw xmm1,xmm0
       vpsrldq   xmm0,xmm0,8
       vpmovzxbw xmm0,xmm0
       vmovups   [rbx],xmm1
       vmovups   [rbx+10],xmm0
       add       r10,10
       add       rbx,20
M01_L51:
       cmp       r10,r11
       jbe       short M01_L50
       jmp       near ptr M01_L02
M01_L52:
       lea       rsi,[r8+r10*2]
       vmovd     xmm0,ebx
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [rsi],xmm0
       add       r10,4
       cmp       r10,r11
       jbe       near ptr M01_L03
M01_L53:
       test      al,2
       je        short M01_L54
       movzx     ebx,word ptr [rcx+r10]
       test      ebx,80808080
       jne       near ptr M01_L04
       movzx     r11d,bl
       mov       [r8+r10*2],r11w
       mov       r11d,ebx
       shr       r11d,8
       mov       [r8+r10*2+2],r11w
       add       r10,2
M01_L54:
       test      al,1
       je        near ptr M01_L05
       movzx     ebx,byte ptr [rcx+r10]
       test      bl,80
       jne       near ptr M01_L05
       mov       [r8+r10*2],bx
       inc       r10
       jmp       near ptr M01_L05
M01_L55:
       movzx     eax,bl
       mov       [r8+r10*2],ax
       inc       r10
       shr       ebx,8
       jmp       near ptr M01_L04
M01_L56:
       mov       r10d,r9d
       jmp       near ptr M01_L20
M01_L57:
       vmovd     xmm0,eax
       vpmovzxbw xmm0,xmm0
       vmovq     qword ptr [r8],xmm0
       mov       eax,ebx
       add       rcx,4
       add       r8,8
       add       r9d,0FFFFFFFC
       jmp       near ptr M01_L31
M01_L58:
       movzx     r10d,ax
       ror       r10d,8
       add       r10d,0FFFFF70
       cmp       r10d,3FFFFFF
       ja        near ptr M01_L38
       cmp       r9d,2
       jl        near ptr M01_L34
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
       jmp       near ptr M01_L29
M01_L59:
       cmp       edx,2
       jl        near ptr M01_L63
       movzx     r10d,byte ptr [rcx+1]
       lea       r11d,[r10-80]
       movzx     r11d,r11b
       cmp       r11d,3F
       jg        near ptr M01_L38
       test      r9d,r9d
       je        near ptr M01_L34
       shl       eax,6
       add       eax,r10d
       mov       [r8],ax
       add       rcx,2
       add       r8,2
       add       edx,0FFFFFFFE
       jmp       near ptr M01_L40
M01_L60:
       cmp       r10d,2D
       jg        near ptr M01_L62
       cmp       edx,3
       jl        short M01_L61
       movzx     r10d,byte ptr [rcx+1]
       movzx     r11d,byte ptr [rcx+2]
       lea       ebx,[r10-80]
       movzx     ebx,bl
       cmp       ebx,3F
       jg        near ptr M01_L38
       lea       ebx,[r11-80]
       movzx     ebx,bl
       cmp       ebx,3F
       jg        near ptr M01_L38
       shl       eax,0C
       shl       r10d,6
       add       eax,r10d
       cmp       eax,20800
       jb        near ptr M01_L38
       add       eax,0FFFD2800
       cmp       eax,800
       jb        near ptr M01_L38
       test      r9d,r9d
       je        near ptr M01_L34
       add       r11d,eax
       add       r11d,0D780
       mov       [r8],r11w
       add       rcx,3
       add       r8,2
       add       edx,0FFFFFFFD
       jmp       near ptr M01_L40
M01_L61:
       cmp       edx,2
       jl        near ptr M01_L63
       movzx     edx,byte ptr [rcx+1]
       lea       r10d,[rdx-80]
       movzx     r10d,r10b
       cmp       r10d,3F
       jg        near ptr M01_L38
       shl       eax,6
       add       eax,edx
       cmp       eax,820
       jb        near ptr M01_L38
       add       eax,0FFFFF4A0
       cmp       eax,1F
       ja        short M01_L63
       jmp       near ptr M01_L38
M01_L62:
       cmp       r10d,32
       jg        near ptr M01_L38
       cmp       edx,2
       jl        short M01_L63
       movzx     r10d,byte ptr [rcx+1]
       lea       r9d,[r10-80]
       movzx     r9d,r9b
       cmp       r9d,3F
       jg        near ptr M01_L38
       shl       eax,6
       lea       eax,[rax+r10-0C10]
       cmp       eax,0FF
       ja        near ptr M01_L38
       cmp       edx,3
       jl        short M01_L63
       movzx     eax,byte ptr [rcx+2]
       add       eax,0FFFFFF80
       movzx     eax,al
       cmp       eax,3F
       jg        near ptr M01_L38
       cmp       edx,4
       jl        short M01_L63
       movzx     eax,byte ptr [rcx+3]
       add       eax,0FFFFFF80
       movzx     eax,al
       cmp       eax,3F
       jle       near ptr M01_L34
       jmp       near ptr M01_L38
M01_L63:
       mov       eax,2
       jmp       near ptr M01_L17
; Total bytes of code 2614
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
       jne       short M02_L01
       cmp       [rax],ecx
       jle       short M02_L03
       mov       rax,[rax+8]
       cmp       [rax],al
       add       edx,0FFFFFFFE
       movsxd    rcx,edx
       mov       rax,[rax+rcx*8+10]
       test      rax,rax
       je        short M02_L03
M02_L00:
       add       rsp,20
       pop       rbx
       ret
M02_L01:
       mov       ecx,ebx
       sar       ecx,18
       cmp       ecx,2
       jne       short M02_L02
       movsxd    rcx,edx
       add       rax,rcx
       jmp       short M02_L00
M02_L02:
       cmp       [rax+4],edx
       jle       short M02_L03
       mov       rcx,[rax+10]
       movsxd    rax,edx
       mov       rcx,[rcx+rax*8]
       test      rcx,rcx
       je        short M02_L03
       mov       rax,[rcx]
       test      rax,rax
       je        short M02_L03
       jmp       short M02_L00
M02_L03:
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
       jne       short M03_L00
       mov       rcx,7FFF5872D8F4
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M03_L00:
       mov       rcx,7FFF5872D8F0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFF584BE820]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 80
```
```assembly
; System.Threading.Monitor.Enter(System.Object)
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       test      rbx,rbx
       je        short M04_L01
       mov       rcx,rbx
       call      qword ptr [7FFFB6551BE0]
       test      eax,eax
       je        short M04_L00
       add       rsp,20
       pop       rbx
       ret
M04_L00:
       mov       rcx,rbx
       lea       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       add       rsp,20
       pop       rbx
       jmp       qword ptr [rax]
M04_L01:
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
       je        short M05_L00
       mov       rcx,rbx
       call      00007FFFB7F7DE90
       test      eax,eax
       jne       short M05_L01
       add       rsp,20
       pop       rbx
       ret
M05_L00:
       xor       ecx,ecx
       call      qword ptr [7FFF586D6BE0]
       int       3
M05_L01:
       mov       ecx,eax
       mov       rdx,rbx
       add       rsp,20
       pop       rbx
       jmp       qword ptr [7FFF586D4480]
; Total bytes of code 56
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
       mov       rcx,7FFF5872B6C4
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M06_L00:
       mov       rcx,7FFF5872B6C0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFF582E5C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 80
```
```assembly
; System.ArgumentOutOfRangeException.ThrowIfNegative[[System.Int32, System.Private.CoreLib]](Int32, System.String)
       sub       rsp,28
       test      ecx,ecx
       jl        short M07_L00
       add       rsp,28
       ret
M07_L00:
       call      qword ptr [7FFFB6561910]
       int       3
; Total bytes of code 20
```
```assembly
; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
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
       xor       eax,eax
       mov       [rbp-48],rax
       mov       r8d,ecx
       mov       ecx,10
       mov       r9d,50
       test      dl,dl
       cmovne    ecx,r9d
       mov       [rbp-3C],ecx
       xor       edx,edx
       mov       [rbp-48],rdx
       mov       rcx,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       [rbp-0B0],rcx
       mov       edx,r8d
       mov       [rbp-0A4],edx
       mov       r8d,[rbp-3C]
       mov       [rbp-0A8],r8d
       lea       r9,[rbp-48]
       mov       [rbp-0B8],r9
       lea       rcx,[rbp-0A0]
       call      qword ptr [7FFFB6539030]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rcx,[rbp-0B0]
       mov       edx,[rbp-0A4]
       mov       r8d,[rbp-0A8]
       mov       r9,[rbp-0B8]
       call      qword ptr [rax]
       lea       rcx,[rbp-0A0]
       call      qword ptr [7FFFB6539038]; CORINFO_HELP_JIT_PINVOKE_END
       mov       rax,[rbp-48]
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
; Total bytes of code 193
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
       je        short M09_L01
M09_L00:
       mov       rax,rsi
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M09_L01:
       call      qword ptr [7FFFB653A0A0]
       mov       rdi,rax
       mov       rbp,[rdi+8]
       test      rbp,rbp
       jne       short M09_L02
       call      qword ptr [7FFFB6544E08]
       mov       rbp,rax
       mov       rdx,[rdi]
       mov       rcx,rbp
       call      qword ptr [7FFFB6549990]
       lea       rcx,[rdi+8]
       mov       rdx,rbp
       call      qword ptr [7FFFB6538FE8]; CORINFO_HELP_ASSIGN_REF
M09_L02:
       call      qword ptr [7FFFB6543658]
       mov       rdi,rax
       lea       rcx,[rdi+10]
       mov       rdx,rbp
       call      qword ptr [7FFFB6538FE8]; CORINFO_HELP_ASSIGN_REF
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFFB6554558]
       test      rax,rax
       je        short M09_L04
M09_L03:
       mov       [rsp+20],rax
       mov       rax,[rsp+20]
       mov       [rdi+18],rax
       jmp       short M09_L00
M09_L04:
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFFB6554560]
       jmp       short M09_L03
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

