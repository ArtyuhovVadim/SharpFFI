## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.LineAndUtf16EnumeratorBenchmarks.Utf16RuneEnumerator_Ascii()
;         int sum = 0;
;         ^^^^^^^^^^^^
;         foreach (Rune r in ReadOnlyUtf16StringView.FromUtf16Span(_utf16Ascii256).EnumerateRunes())
;                            ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             sum += r.Value;
;             ^^^^^^^^^^^^^^^
;         return sum;
;         ^^^^^^^^^^^
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,40
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   xmmword ptr [rsp+28],xmm4
       xor       eax,eax
       mov       [rsp+38],rax
       xor       ebx,ebx
       mov       rdx,[rcx+40]
       test      rdx,rdx
       jne       near ptr M00_L04
       xor       r8d,r8d
       xor       ecx,ecx
M00_L00:
       mov       [rsp+28],r8
       mov       [rsp+30],ecx
       xor       edx,edx
       mov       [rsp+38],edx
       cmp       dword ptr [rsp+30],0
       je        short M00_L03
M00_L01:
       mov       rdx,[rsp+28]
       mov       esi,[rsp+30]
       test      esi,esi
       je        near ptr M00_L07
       movzx     ecx,word ptr [rdx]
       mov       r8d,ecx
       lea       eax,[rcx-0D800]
       cmp       eax,7FF
       jbe       short M00_L05
       mov       [rsp+38],r8d
       mov       edi,1
M00_L02:
       mov       eax,[rsp+30]
       cmp       edi,eax
       ja        near ptr M00_L10
       mov       rcx,[rsp+28]
       mov       edx,edi
       lea       rcx,[rcx+rdx*2]
       sub       eax,edi
       mov       [rsp+28],rcx
       mov       [rsp+30],eax
       mov       eax,[rsp+38]
       add       ebx,eax
       cmp       dword ptr [rsp+30],0
       jne       short M00_L01
M00_L03:
       xor       eax,eax
       mov       [rsp+38],eax
       mov       eax,ebx
       add       rsp,40
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M00_L04:
       lea       r8,[rdx+0C]
       mov       ecx,[rdx+8]
       jmp       near ptr M00_L00
M00_L05:
       xor       r8d,r8d
       mov       [rsp+38],r8d
       cmp       esi,1
       jle       short M00_L06
       movzx     edx,word ptr [rdx+2]
       lea       r8,[rsp+38]
       call      qword ptr [7FFF58A65F38]
       test      eax,eax
       je        short M00_L09
       mov       edi,2
       jmp       short M00_L02
M00_L06:
       add       ecx,0FFFF2800
       cmp       ecx,3FF
       ja        short M00_L09
M00_L07:
       mov       edi,esi
M00_L08:
       mov       dword ptr [rsp+38],0FFFD
       jmp       near ptr M00_L02
M00_L09:
       mov       edi,1
       jmp       short M00_L08
M00_L10:
       call      qword ptr [7FFF58847D50]
       int       3
; Total bytes of code 269
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.LineAndUtf16EnumeratorBenchmarks.Utf16RuneEnumerator_Emoji()
;         int sum = 0;
;         ^^^^^^^^^^^^
;         foreach (Rune r in ReadOnlyUtf16StringView.FromUtf16Span(_utf16Emoji256).EnumerateRunes())
;                            ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             sum += r.Value;
;             ^^^^^^^^^^^^^^^
;         return sum;
;         ^^^^^^^^^^^
       sub       rsp,28
       xor       eax,eax
       mov       rcx,[rcx+48]
       test      rcx,rcx
       jne       short M00_L03
       xor       edx,edx
       xor       r8d,r8d
M00_L00:
       test      r8d,r8d
       je        short M00_L04
       movzx     ecx,word ptr [rdx]
       mov       r10d,ecx
       lea       r9d,[rcx-0D800]
       cmp       r9d,7FF
       jbe       short M00_L05
       mov       r9d,1
M00_L01:
       cmp       r9d,r8d
       ja        short M00_L09
M00_L02:
       mov       ecx,r9d
       lea       rdx,[rdx+rcx*2]
       sub       r8d,r9d
       add       eax,r10d
       jmp       short M00_L00
M00_L03:
       lea       rdx,[rcx+0C]
       mov       r8d,[rcx+8]
       jmp       short M00_L00
M00_L04:
       add       rsp,28
       ret
M00_L05:
       cmp       r8d,1
       jle       short M00_L07
       movzx     r10d,word ptr [rdx+2]
       add       ecx,0FFFF2800
       lea       r9d,[r10-0DC00]
       or        r9d,ecx
       cmp       r9d,3FF
       ja        short M00_L06
       shl       ecx,0A
       lea       r10d,[rcx+r10+2400]
       mov       r9d,2
       jmp       short M00_L01
M00_L06:
       mov       r9d,1
       jmp       short M00_L08
M00_L07:
       lea       r9d,[rcx-0D800]
       cmp       r9d,3FF
       ja        short M00_L06
       mov       r9d,r8d
M00_L08:
       mov       r10d,0FFFD
       cmp       r9d,r8d
       jbe       short M00_L02
M00_L09:
       call      qword ptr [7FFF58837D50]
       int       3
; Total bytes of code 188
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.LineAndUtf16EnumeratorBenchmarks.Utf16CharEnumerator_Ascii()
;         int sum = 0;
;         ^^^^^^^^^^^^
;         foreach (char c in ReadOnlyUtf16StringView.FromUtf16Span(_utf16Ascii256).EnumerateChars())
;                            ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             sum += c;
;             ^^^^^^^^^
;         return sum;
;         ^^^^^^^^^^^
       sub       rsp,28
       xor       eax,eax
       mov       rcx,[rcx+40]
       test      rcx,rcx
       jne       short M00_L03
       xor       edx,edx
       xor       r8d,r8d
M00_L00:
       test      r8d,r8d
       je        short M00_L02
       nop       dword ptr [rax]
M00_L01:
       test      r8d,r8d
       je        short M00_L04
       movzx     ecx,word ptr [rdx]
       add       rdx,2
       dec       r8d
       add       eax,ecx
       test      r8d,r8d
       jne       short M00_L01
M00_L02:
       add       rsp,28
       ret
M00_L03:
       lea       rdx,[rcx+0C]
       mov       r8d,[rcx+8]
       jmp       short M00_L00
M00_L04:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 75
```


## .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT x86-64-v4 (Tier-1 Optimized Disassembly)

```assembly
; SharpFFI.Benchmarks.LineAndUtf16EnumeratorBenchmarks.Utf8LineEnumerator_Ascii_LF() (Jit)
       push rbx
       sub rsp,70h
       vxorps xmm4,xmm4,xmm4
       vmovdqu32 [rsp+20h],zmm4
       vmovdqa xmmword ptr [rsp+60h],xmm4
       xor ebx,ebx
       mov rcx,[rcx+10h]
       test rcx,rcx
       je short 00007FFF58365DC7h
       lea rax,[rcx+10h]
       mov ecx,[rcx+8]
       vxorps xmm0,xmm0,xmm0
       vmovdqu xmmword ptr [rsp+30h],xmm0
       vmovdqu ymm0,ymmword ptr [rsp+20h]
       vmovdqu ymmword ptr [rsp+48h],ymm0
       mov rdx,[rsp+40h]
       mov [rsp+68h],rdx
       mov [rsp+48h],rax
       mov [rsp+50h],ecx
       mov byte ptr [rsp+68h],1
       lea rcx,[rsp+48h]
       call qword ptr [7FFF5830DE18h]
       test eax,eax
       je short 00007FFF58365DBCh
       add ebx,[rsp+60h]
       lea rcx,[rsp+48h]
       call qword ptr [7FFF5830DE18h]
       test eax,eax
       jne short 00007FFF58365DA9h
       mov eax,ebx
       vzeroupper
       add rsp,70h
       pop rbx
       ret
       xor eax,eax
       xor ecx,ecx
       jmp short 00007FFF58365D6Ch
; Total bytes of code 141
```

```assembly
; SharpFFI.Benchmarks.LineAndUtf16EnumeratorBenchmarks.Utf8LineEnumerator_Ascii_CRLF() (Jit)
       push rbx
       sub rsp,70h
       vxorps xmm4,xmm4,xmm4
       vmovdqu32 [rsp+20h],zmm4
       vmovdqa xmmword ptr [rsp+60h],xmm4
       xor ebx,ebx
       mov rcx,[rcx+18h]
       test rcx,rcx
       je short 00007FFF58365E87h
       lea rax,[rcx+10h]
       mov ecx,[rcx+8]
       vxorps xmm0,xmm0,xmm0
       vmovdqu xmmword ptr [rsp+30h],xmm0
       vmovdqu ymm0,ymmword ptr [rsp+20h]
       vmovdqu ymmword ptr [rsp+48h],ymm0
       mov rdx,[rsp+40h]
       mov [rsp+68h],rdx
       mov [rsp+48h],rax
       mov [rsp+50h],ecx
       mov byte ptr [rsp+68h],1
       lea rcx,[rsp+48h]
       call qword ptr [7FFF5830DE18h]
       test eax,eax
       je short 00007FFF58365E7Ch
       add ebx,[rsp+60h]
       lea rcx,[rsp+48h]
       call qword ptr [7FFF5830DE18h]
       test eax,eax
       jne short 00007FFF58365E69h
       mov eax,ebx
       vzeroupper
       add rsp,70h
       pop rbx
       ret
       xor eax,eax
       xor ecx,ecx
       jmp short 00007FFF58365E2Ch
; Total bytes of code 141
```

```assembly
; SharpFFI.Benchmarks.LineAndUtf16EnumeratorBenchmarks.Utf8LineEnumerator_Cyrillic_LF() (Jit)
       push rbx
       sub rsp,70h
       vxorps xmm4,xmm4,xmm4
       vmovdqu32 [rsp+20h],zmm4
       vmovdqa xmmword ptr [rsp+60h],xmm4
       xor ebx,ebx
       mov rcx,[rcx+20h]
       test rcx,rcx
       je short 00007FFF58365F47h
       lea rax,[rcx+10h]
       mov ecx,[rcx+8]
       vxorps xmm0,xmm0,xmm0
       vmovdqu xmmword ptr [rsp+30h],xmm0
       vmovdqu ymm0,ymmword ptr [rsp+20h]
       vmovdqu ymmword ptr [rsp+48h],ymm0
       mov rdx,[rsp+40h]
       mov [rsp+68h],rdx
       mov [rsp+48h],rax
       mov [rsp+50h],ecx
       mov byte ptr [rsp+68h],1
       lea rcx,[rsp+48h]
       call qword ptr [7FFF5830DE18h]
       test eax,eax
       je short 00007FFF58365F3Ch
       add ebx,[rsp+60h]
       lea rcx,[rsp+48h]
       call qword ptr [7FFF5830DE18h]
       test eax,eax
       jne short 00007FFF58365F29h
       mov eax,ebx
       vzeroupper
       add rsp,70h
       pop rbx
       ret
       xor eax,eax
       xor ecx,ecx
       jmp short 00007FFF58365EECh
; Total bytes of code 141
```

```assembly
; SharpFFI.Benchmarks.LineAndUtf16EnumeratorBenchmarks.Utf8LineEnumerator_Latin1_0xC2_FalsePositives() (Jit)
       push rbx
       sub rsp,70h
       vxorps xmm4,xmm4,xmm4
       vmovdqu32 [rsp+20h],zmm4
       vmovdqa xmmword ptr [rsp+60h],xmm4
       xor ebx,ebx
       mov rcx,[rcx+28h]
       test rcx,rcx
       je short 00007FFF58366007h
       lea rax,[rcx+10h]
       mov ecx,[rcx+8]
       vxorps xmm0,xmm0,xmm0
       vmovdqu xmmword ptr [rsp+30h],xmm0
       vmovdqu ymm0,ymmword ptr [rsp+20h]
       vmovdqu ymmword ptr [rsp+48h],ymm0
       mov rdx,[rsp+40h]
       mov [rsp+68h],rdx
       mov [rsp+48h],rax
       mov [rsp+50h],ecx
       mov byte ptr [rsp+68h],1
       lea rcx,[rsp+48h]
       call qword ptr [7FFF5830DE18h]
       test eax,eax
       je short 00007FFF58365FFCh
       add ebx,[rsp+60h]
       lea rcx,[rsp+48h]
       call qword ptr [7FFF5830DE18h]
       test eax,eax
       jne short 00007FFF58365FE9h
       mov eax,ebx
       vzeroupper
       add rsp,70h
       pop rbx
       ret
       xor eax,eax
       xor ecx,ecx
       jmp short 00007FFF58365FACh
; Total bytes of code 141
```

```assembly
; SharpFFI.Benchmarks.LineAndUtf16EnumeratorBenchmarks.Utf8LineEnumerator_Typography_0xE2_FalsePositives() (Jit)
       push rbx
       sub rsp,70h
       vxorps xmm4,xmm4,xmm4
       vmovdqu32 [rsp+20h],zmm4
       vmovdqa xmmword ptr [rsp+60h],xmm4
       xor ebx,ebx
       mov rcx,[rcx+38h]
       test rcx,rcx
       je short 00007FFF583660C7h
       lea rax,[rcx+10h]
       mov ecx,[rcx+8]
       vxorps xmm0,xmm0,xmm0
       vmovdqu xmmword ptr [rsp+30h],xmm0
       vmovdqu ymm0,ymmword ptr [rsp+20h]
       vmovdqu ymmword ptr [rsp+48h],ymm0
       mov rdx,[rsp+40h]
       mov [rsp+68h],rdx
       mov [rsp+48h],rax
       mov [rsp+50h],ecx
       mov byte ptr [rsp+68h],1
       lea rcx,[rsp+48h]
       call qword ptr [7FFF5830DE18h]
       test eax,eax
       je short 00007FFF583660BCh
       add ebx,[rsp+60h]
       lea rcx,[rsp+48h]
       call qword ptr [7FFF5830DE18h]
       test eax,eax
       jne short 00007FFF583660A9h
       mov eax,ebx
       vzeroupper
       add rsp,70h
       pop rbx
       ret
       xor eax,eax
       xor ecx,ecx
       jmp short 00007FFF5836606Ch
; Total bytes of code 141
```

```assembly
; SharpFFI.Benchmarks.LineAndUtf16EnumeratorBenchmarks.Baseline_Utf8SpanSplit_Typography_LF() (Jit)
       push r15
       push r14
       push r13
       push r12
       push rdi
       push rsi
       push rbp
       push rbx
       sub rsp,28h
       mov rcx,[rcx+38h]
       test rcx,rcx
       je near ptr 00007FFF58364961h
       lea rbx,[rcx+10h]
       mov esi,[rcx+8]
       xor edi,edi
       mov ebp,1
       xor r14d,r14d
       xor r15d,r15d
       cmp ebp,1
       jne short 00007FFF58364927h
       cmp r14d,esi
       ja near ptr 00007FFF583649C6h
       mov ecx,r14d
       add rcx,rbx
       mov r8d,esi
       sub r8d,r14d
       mov edx,0Ah
       call qword ptr [7FFF5830DC38h]
       mov r13d,eax
       mov r12d,1
       test r13d,r13d
       jl short 00007FFF58364957h
       add r13d,r14d
       add r12d,r13d
       test r14d,r14d
       jl near ptr 00007FFF583649BFh
       test r13d,r13d
       jl near ptr 00007FFF583649BFh
       sub r13d,r14d
       add edi,r13d
       mov r14d,r12d
       jmp short 00007FFF583648D1h
       cmp ebp,4
       ja short 00007FFF5836496Ah
       mov ecx,ebp
       lea rdx,[7FFF583649D0h]
       mov edx,[rdx+rcx*4]
       lea r8,[7FFF583648B0h]
       add rdx,r8
       jmp rdx
       mov eax,edi
       add rsp,28h
       pop rbx
       pop rbp
       pop rsi
       pop rdi
       pop r12
       pop r13
       pop r14
       pop r15
       ret
       mov r13d,esi
       mov r12d,r13d
       xor ebp,ebp
       jmp short 00007FFF5836490Ah
       xor ebx,ebx
       xor esi,esi
       jmp near ptr 00007FFF583648C4h
       cmp r14d,esi
       jbe short 00007FFF583649B3h
       jmp short 00007FFF583649C6h
       cmp r14d,esi
       ja short 00007FFF583649C6h
       mov r13d,0FFFFFFFFh
       jmp near ptr 00007FFF583648F9h
       cmp r14d,esi
       ja short 00007FFF583649C6h
       mov ecx,r14d
       add rcx,rbx
       mov edx,esi
       sub edx,r14d
       mov r8,r15
       xor r9d,r9d
       call qword ptr [7FFF584E7C00h]
       mov r13d,eax
       xor r12d,r12d
       jmp near ptr 00007FFF583648FFh
       mov r13d,0FFFFFFFFh
       jmp near ptr 00007FFF583648F9h
       mov ecx,6
       call qword ptr [7FFF584E6418h]
       int 3
       call qword ptr [7FFF584E6400h]
       int 3
       call qword ptr [7FFF584E4690h]
       int 3
; Total bytes of code 301
```

```assembly
; SharpFFI.Benchmarks.LineAndUtf16EnumeratorBenchmarks.Baseline_SpanChar_EnumerateLines_Ascii_LF() (Jit)
       push r15
       push r14
       push rdi
       push rsi
       push rbp
       push rbx
       sub rsp,88h
       vmovaps [rsp+70h],xmm6
       vmovaps [rsp+60h],xmm7
       vmovaps [rsp+50h],xmm8
       vmovaps [rsp+40h],xmm9
       vmovaps [rsp+30h],xmm10
       vmovaps [rsp+20h],xmm11
       xor ebx,ebx
       mov rcx,[rcx+8]
       test rcx,rcx
       jne short 00007FFF58364BAEh
       xor esi,esi
       xor edi,edi
       mov ebp,1
       vbroadcastss ymm6,dword ptr [7FFF58364ED0h]
       vbroadcastss ymm7,dword ptr [7FFF58364ED4h]
       vbroadcastsd ymm8,qword ptr [7FFF58364ED8h]
       jmp short 00007FFF58364C15h
       mov eax,edi
       xor esi,esi
       xor edi,edi
       xor ebp,ebp
       jmp short 00007FFF58364C13h
       lea rsi,[rcx+0Ch]
       mov edi,[rcx+8]
       jmp short 00007FFF58364B82h
       mov rax,rcx
       sub rax,rsi
       shr rax,1
       vpermq ymm0,ymm1,0D8h
       vpmovmskb ecx,ymm0
       xor r10d,r10d
       tzcnt r10d,ecx
       add eax,r10d
       mov r14d,eax
       cmp r14d,edi
       jae short 00007FFF58364BEBh
       mov ecx,r14d
       cmp word ptr [rsi+rcx*2],7Fh
       ja near ptr 00007FFF58364DEBh
       cmp eax,edi
       jae short 00007FFF58364BA4h
       mov ecx,1
       mov edx,eax
       cmp word ptr [rsi+rdx*2],0Dh
       je near ptr 00007FFF58364E95h
       add ecx,eax
       cmp ecx,edi
       ja near ptr 00007FFF58364EB8h
       mov edx,ecx
       lea rsi,[rsi+rdx*2]
       sub edi,ecx
       add ebx,eax
       test ebp,ebp
       je near ptr 00007FFF58364CF4h
       mov rcx,1EA5EC001B8h
       mov r8,[rcx]
       mov rcx,rsi
       mov edx,edi
       xor r14d,r14d
       cmp edx,8
       jl near ptr 00007FFF58364DF7h
       cmp word ptr [rcx],7Fh
       ja near ptr 00007FFF58364DF7h
       lea rdx,[r8+48h]
       cmp edi,10h
       jle near ptr 00007FFF58364D59h
       vmovups ymm0,[rdx]
       cmp edi,20h
       jle short 00007FFF58364CA7h
       lea edx,[rdi-20h]
       movsxd rdx,edx
       lea rdx,[rsi+rdx*2]
       vpminuw ymm1,ymm6,[rcx]
       vpminuw ymm2,ymm6,[rcx+20h]
       vpackuswb ymm1,ymm1,ymm2
       vpshufb ymm2,ymm0,ymm1
       vpsrld ymm1,ymm1,4
       vpand ymm1,ymm1,ymm7
       vpshufb ymm1,ymm8,ymm1
       vpand ymm1,ymm1,ymm2
       vxorps ymm2,ymm2,ymm2
       vpcmpeqb ymm1,ymm2,ymm1
       vptest ymm1,ymm1
       jne near ptr 00007FFF58364BB7h
       add rcx,40h
       cmp rcx,rdx
       jb short 00007FFF58364C65h
       lea eax,[rdi-10h]
       movsxd rdx,eax
       lea rax,[rsi+rdx*2]
       cmp rcx,rax
       ja short 00007FFF58364D2Dh
       vpminuw ymm1,ymm6,[rcx]
       vpminuw ymm2,ymm6,[rax]
       vpackuswb ymm1,ymm1,ymm2
       vpshufb ymm0,ymm0,ymm1
       vpsrld ymm1,ymm1,4
       vpand ymm1,ymm1,ymm7
       vpshufb ymm1,ymm8,ymm1
       vpand ymm0,ymm1,ymm0
       vxorps ymm1,ymm1,ymm1
       vpcmpeqb ymm0,ymm1,ymm0
       vptest ymm0,ymm0
       jne short 00007FFF58364D32h
       mov eax,0FFFFFFFFh
       jmp near ptr 00007FFF58364BD5h
       mov eax,ebx
       vzeroupper
       vmovaps xmm6,[rsp+70h]
       vmovaps xmm7,[rsp+60h]
       vmovaps xmm8,[rsp+50h]
       vmovaps xmm9,[rsp+40h]
       vmovaps xmm10,[rsp+30h]
       vmovaps xmm11,[rsp+20h]
       add rsp,88h
       pop rbx
       pop rbp
       pop rsi
       pop rdi
       pop r14
       pop r15
       ret
       mov rcx,rax
       jmp short 00007FFF58364CB6h
       vpermq ymm0,ymm0,0D8h
       vpmovmskb edx,ymm0
       tzcnt edx,edx
       cmp edx,10h
       jl short 00007FFF58364D4Bh
       mov rcx,rax
       add edx,0FFFFFFF0h
       sub rcx,rsi
       shr rcx,1
       lea eax,[rcx+rdx]
       jmp near ptr 00007FFF58364BD5h
       vmovups xmm0,[rdx]
       lea eax,[rdi-8]
       movsxd rcx,eax
       lea rax,[rsi+rcx*2]
       cmp rsi,rax
       ja short 00007FFF58364D71h
       mov rcx,rsi
       jmp short 00007FFF58364D74h
       mov rcx,rax
       vmovups xmm1,[rcx]
       vpminuw xmm1,xmm1,[7FFF58364EE0h]
       vmovups xmm2,[rax]
       vpminuw xmm2,xmm2,[7FFF58364EE0h]
       vpackuswb xmm1,xmm1,xmm2
       vpsrld xmm2,xmm1,4
       vpandd xmm2,xmm2,dword bcst [7FFF58364ED4h]
       vpshufb xmm0,xmm0,xmm1
       vmovsd xmm1,qword ptr [7FFF58364ED8h]
       vpshufb xmm1,xmm1,xmm2
       vpand xmm0,xmm1,xmm0
       vxorps xmm1,xmm1,xmm1
       vpcmpeqb xmm0,xmm1,xmm0
       vptest xmm0,xmm0
       je near ptr 00007FFF58364CEAh
       vpmovmskb edx,xmm0
       tzcnt edx,edx
       cmp edx,8
       jl short 00007FFF58364DDDh
       mov rcx,rax
       add edx,0FFFFFFF8h
       sub rcx,rsi
       shr rcx,1
       lea eax,[rcx+rdx]
       jmp near ptr 00007FFF58364BD5h
       mov eax,r14d
       lea rcx,[rsi+rax*2]
       mov edx,edi
       sub edx,r14d
       mov rax,rcx
       add r8,88h
       cmp edx,10h
       jl short 00007FFF58364E35h
       vextractf128 xmm9,ymm6,1
       vextractf128 xmm10,ymm7,1
       vextractf128 xmm11,ymm8,1
       call qword ptr [7FFF584E6E50h]
       mov r10d,eax
       vinsertf128 ymm6,ymm6,xmm9,1
       vinsertf128 ymm7,ymm7,xmm10,1
       vinsertf128 ymm8,ymm8,xmm11,1
       jmp short 00007FFF58364E85h
       mov ecx,edx
       lea rcx,[rax+rcx*2]
       mov rdx,rax
       mov r10,[r8]
       mov r8d,[r8+10h]
       jmp short 00007FFF58364E6Dh
       movzx r9d,word ptr [rdx]
       mov r11d,r8d
       imul r11d,r9d
       mov r15d,[r10+8]
       imul r11,r15
       shr r11,20h
       movzx r11d,word ptr [r10+r11*2+10h]
       cmp r11d,r9d
       je short 00007FFF58364E74h
       add rdx,2
       cmp rdx,rcx
       jne short 00007FFF58364E47h
       jmp short 00007FFF58364E7Fh
       mov r10,rdx
       sub r10,rax
       shr r10,1
       jmp short 00007FFF58364E85h
       mov r10d,0FFFFFFFFh
       mov eax,r10d
       test eax,eax
       jl short 00007FFF58364E90h
       lea eax,[r10+r14]
       jmp near ptr 00007FFF58364BEBh
       lea edx,[rax+1]
       cmp edx,edi
       jae near ptr 00007FFF58364C01h
       lea edx,[rax+1]
       cmp word ptr [rsi+rdx*2],0Ah
       jne near ptr 00007FFF58364C01h
       mov ecx,2
       jmp near ptr 00007FFF58364C01h
       call qword ptr [7FFF584E4690h]
       int 3
; Total bytes of code 895
```

```assembly
; SharpFFI.Primitives.Utf8.Utf8LineEnumerator..cctor() (Jit)
       push rbp
       sub rsp,40h
       lea rbp,[rsp+40h]
       vxorps xmm4,xmm4,xmm4
       vmovdqu ymmword ptr [rbp-20h],ymm4
       vxorps xmm0,xmm0,xmm0
       vmovdqu xmmword ptr [rbp-10h],xmm0
       lea rcx,[rbp-10h]
       mov rdx,1EA5E8F5020h
       mov r8d,5
       call qword ptr [7FFF5830DEA8h]
       vmovdqu xmm0,xmmword ptr [rbp-10h]
       vmovdqu xmmword ptr [rbp-20h],xmm0
       lea rcx,[rbp-20h]
       call qword ptr [7FFF5830DEC0h]
       mov rcx,1EA5EC001B0h
       mov rdx,rax
       call 00007FFF58230010h
       nop
       add rsp,40h
       pop rbp
       ret
; Total bytes of code 99
```

```assembly
; SharpFFI.Primitives.Utf8.Utf8LineEnumerator..ctor(System.ReadOnlySpan`1<Byte>) (Jit)
       vmovdqu xmm0,xmmword ptr [rdx]
       vmovdqu xmmword ptr [rcx],xmm0
       xor eax,eax
       mov [rcx+10h],rax
       mov [rcx+18h],rax
       mov byte ptr [rcx+20h],1
       ret
; Total bytes of code 23
```

```assembly
; SharpFFI.Primitives.Utf8.Utf8LineEnumerator.get_Current() (Jit)
       vmovdqu xmm0,xmmword ptr [rcx+10h]
       vmovdqu xmmword ptr [rdx],xmm0
       mov rax,rdx
       ret
; Total bytes of code 13
```

```assembly
; SharpFFI.Primitives.Utf8.Utf8LineEnumerator.GetEnumerator() (Jit)
       vmovdqu ymm0,ymmword ptr [rcx]
       vmovdqu ymmword ptr [rdx],ymm0
       mov rax,[rcx+20h]
       mov [rdx+20h],rax
       mov rax,rdx
       vzeroupper
       ret
; Total bytes of code 23
```

```assembly
; SharpFFI.Primitives.Utf8.Utf8LineEnumerator.MoveNext() (Jit)
       push rdi
       push rsi
       push rbp
       push rbx
       sub rsp,38h
       mov rbx,rcx
       cmp byte ptr [rbx+20h],0
       je short 00007FFF5835E5C8h
       mov rsi,[rbx]
       mov edi,[rbx+8]
       xor ebp,ebp
       cmp ebp,edi
       jl near ptr 00007FFF5835E670h
       mov [rbx+10h],rsi
       mov [rbx+18h],edi
       xor eax,eax
       mov [rbx],rax
       mov [rbx+8],rax
       mov byte ptr [rbx+20h],0
       jmp short 00007FFF5835E5BAh
       mov ecx,edx
       lea rdx,[7FFF5835E760h]
       mov edx,[rdx+rcx*4]
       lea r8,[7FFF5835E54Bh]
       add rdx,r8
       jmp rdx
       cmp eax,edi
       ja near ptr 00007FFF5835E73Bh
       mov [rbx+10h],rsi
       mov [rbx+18h],eax
       lea ebp,[rax+1]
       mov eax,ebp
       cmp eax,edi
       ja near ptr 00007FFF5835E73Bh
       mov ecx,eax
       add rcx,rsi
       mov edx,edi
       sub edx,eax
       mov [rbx],rcx
       mov [rbx+8],edx
       mov eax,1
       add rsp,38h
       pop rbx
       pop rbp
       pop rsi
       pop rdi
       ret
       xor eax,eax
       add rsp,38h
       pop rbx
       pop rbp
       pop rsi
       pop rdi
       ret
       lea ecx,[rax+2]
       cmp ecx,edi
       jae near ptr 00007FFF5835E665h
       lea ebp,[rax+1]
       cmp ebp,edi
       jae near ptr 00007FFF5835E756h
       mov edx,ebp
       cmp byte ptr [rsi+rdx],80h
       jne short 00007FFF5835E665h
       mov ecx,ecx
       movzx ecx,byte ptr [rsi+rcx]
       cmp ecx,0A8h
       je near ptr 00007FFF5835E729h
       cmp ecx,0A9h
       jne short 00007FFF5835E665h
       jmp near ptr 00007FFF5835E729h
       lea ebp,[rax+1]
       cmp ebp,edi
       jae near ptr 00007FFF5835E6FBh
       mov ecx,ebp
       cmp byte ptr [rsi+rcx],0Ah
       jne near ptr 00007FFF5835E6FBh
       mov ecx,2
       cmp eax,edi
       ja near ptr 00007FFF5835E73Bh
       mov [rbx+10h],rsi
       mov [rbx+18h],eax
       add ecx,eax
       cmp ecx,edi
       ja near ptr 00007FFF5835E73Bh
       mov eax,ecx
       add rax,rsi
       mov edx,edi
       sub edx,ecx
       mov [rbx],rax
       mov [rbx+8],edx
       jmp near ptr 00007FFF5835E5BAh
       mov edx,ebp
       cmp byte ptr [rsi+rdx],85h
       je near ptr 00007FFF5835E705h
       lea ebp,[rax+1]
       cmp ebp,edi
       jge near ptr 00007FFF5835E561h
       cmp ebp,edi
       ja near ptr 00007FFF5835E73Bh
       mov ecx,ebp
       add rcx,rsi
       mov edx,edi
       sub edx,ebp
       mov r8,1EA5EC001B0h
       mov r9,[r8]
       movzx r8d,byte ptr [r9+0Bh]
       mov [rsp+20h],r8d
       movzx r8d,byte ptr [r9+0Ch]
       mov [rsp+28h],r8d
       mov [rsp+30h],edx
       movzx edx,byte ptr [r9+8]
       movzx r8d,byte ptr [r9+9]
       movzx r9d,byte ptr [r9+0Ah]
       call qword ptr [7FFF5830ED48h]
       test eax,eax
       jl near ptr 00007FFF5835E561h
       add eax,ebp
       cmp eax,edi
       jae near ptr 00007FFF5835E756h
       mov ecx,eax
       movzx ecx,byte ptr [rsi+rcx]
       lea edx,[rcx-0Ah]
       cmp edx,3
       jbe near ptr 00007FFF5835E577h
       cmp ecx,0C2h
       jne near ptr 00007FFF5835E5D3h
       lea ebp,[rax+1]
       cmp ebp,edi
       jae near ptr 00007FFF5835E665h
       jmp near ptr 00007FFF5835E659h
       mov ecx,1
       jmp near ptr 00007FFF5835E62Ch
       cmp eax,edi
       ja short 00007FFF5835E73Bh
       mov [rbx+10h],rsi
       mov [rbx+18h],eax
       lea ecx,[rax+2]
       cmp ecx,edi
       ja short 00007FFF5835E73Bh
       mov eax,ecx
       add rax,rsi
       sub edi,ecx
       mov [rbx],rax
       mov [rbx+8],edi
       jmp near ptr 00007FFF5835E5BAh
       cmp eax,edi
       ja short 00007FFF5835E73Bh
       mov [rbx+10h],rsi
       mov [rbx+18h],eax
       add eax,3
       cmp eax,edi
       jbe short 00007FFF5835E742h
       call qword ptr [7FFF584E4690h]
       int 3
       mov ecx,eax
       add rcx,rsi
       mov edx,edi
       sub edx,eax
       mov [rbx],rcx
       mov [rbx+8],edx
       jmp near ptr 00007FFF5835E5BAh
       call 00007FFF58301788h
       int 3
; Total bytes of code 540
```

