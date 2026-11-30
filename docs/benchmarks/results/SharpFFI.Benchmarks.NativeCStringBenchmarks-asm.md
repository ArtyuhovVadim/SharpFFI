## .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT x86-64-v4 (Tier-1 Optimized Disassembly)

```assembly
; SharpFFI.Benchmarks.NativeCStringBenchmarks..ctor() (Jit)
       push rbp
       sub rsp,20h
       lea rbp,[rsp+20h]
       mov [rbp+10h],rcx
       mov rcx,[rbp+10h]
       call qword ptr [7FFF5830D230h]
       nop
       add rsp,20h
       pop rbp
       ret
; Total bytes of code 31
```

```assembly
; SharpFFI.Benchmarks.NativeCStringBenchmarks.Setup() (Jit)
       push rbp
       sub rsp,80h
       lea rbp,[rsp+80h]
       vxorps xmm4,xmm4,xmm4
       vmovdqu ymmword ptr [rbp-60h],ymm4
       xor eax,eax
       mov [rbp-40h],rax
       mov [rbp+10h],rcx
       mov dword ptr [rbp-58h],3E8h
       mov rax,[rbp+10h]
       mov ecx,[rax+20h]
       xor edx,edx
       call qword ptr [7FFF5830D2A8h]
       mov rcx,[rbp+10h]
       lea rcx,[rcx+8]
       mov rdx,rax
       call 00007FFF58230010h
       call qword ptr [7FFF5830CD38h]
       mov [rbp-50h],rax
       mov rcx,[rbp-50h]
       mov rdx,7FFF5847B0B0h
       call 00007FFFB7EF3CA0h
       mov rax,[rbp-50h]
       mov [rbp-60h],rax
       mov rcx,[rbp-60h]
       mov rax,[rbp+10h]
       mov rdx,[rax+8]
       mov rax,[rbp-60h]
       mov rax,[rax]
       mov rax,[rax+58h]
       call qword ptr [rax+10h]
       mov rcx,[rbp+10h]
       lea rcx,[rcx+10h]
       mov rdx,rax
       call 00007FFF58230010h
       mov rcx,7FFF5847AD08h
       mov edx,800h
       call 00007FFFB7FA5150h
       mov [rbp-40h],rax
       xor eax,eax
       mov [rbp-44h],eax
       jmp short 00007FFF5835277Ah
       mov rcx,7FFF5847B1B8h
       call 00007FFFB7E8C9D0h
       mov rax,[rbp-40h]
       mov ecx,[rbp-44h]
       cmp ecx,[rax+8]
       jae near ptr 00007FFF583527EEh
       mov edx,ecx
       lea rax,[rax+rdx*2+10h]
       mov word ptr [rax],61h
       mov eax,[rbp-44h]
       inc eax
       mov [rbp-44h],eax
       mov eax,[rbp-58h]
       dec eax
       mov [rbp-58h],eax
       cmp dword ptr [rbp-58h],0
       jg short 00007FFF58352796h
       lea rcx,[rbp-58h]
       mov edx,40h
       call 00007FFFB7FA37A0h
       mov rax,[rbp-40h]
       mov eax,[rax+8]
       cmp eax,[rbp-44h]
       jg short 00007FFF58352747h
       mov rcx,7FFF5847B1BCh
       call 00007FFFB7E8C9D0h
       mov rax,[rbp-40h]
       mov ecx,10h
       cmp ecx,[rax+8]
       jae short 00007FFF583527EEh
       mov edx,ecx
       lea rax,[rax+rdx*2+10h]
       mov word ptr [rax],0
       mov rcx,[rbp-40h]
       call 00007FFF58301530h
       mov rcx,[rbp+10h]
       lea rcx,[rcx+18h]
       mov rdx,rax
       call 00007FFF58230010h
       nop
       add rsp,80h
       pop rbp
       ret
       call 00007FFF58301788h
       int 3
; Total bytes of code 356
```

```assembly
; SharpFFI.Benchmarks.NativeCStringBenchmarks.NativeUtf8_FromString_AndDispose() (Jit)
       push rbp
       sub rsp,30h
       lea rbp,[rsp+30h]
       xor eax,eax
       mov [rbp-8],rax
       mov [rbp-0Ch],eax
       mov [rbp+10h],rcx
       mov rax,[rbp+10h]
       mov rcx,[rax+8]
       call qword ptr [7FFF5830D980h]
       mov [rbp-8],rax
       mov rcx,[rbp-8]
       cmp [rcx],ecx
       call qword ptr [7FFF5830DB30h]
       mov [rbp-0Ch],eax
       call 00007FFF583546D7h
       nop
       mov eax,[rbp-0Ch]
       add rsp,30h
       pop rbp
       ret
       sub rsp,28h
       cmp qword ptr [rbp-8],0
       je short 00007FFF583546F3h
       mov rcx,[rbp-8]
       mov r11,7FFF58250028h
       call qword ptr [r11]
       nop
       add rsp,28h
       ret
; Total bytes of code 105
```

```assembly
; SharpFFI.Benchmarks.NativeCStringBenchmarks.NativeUtf8_FromUtf8Span_AndDispose() (Jit)
       push rbp
       sub rsp,50h
       lea rbp,[rsp+50h]
       vxorps xmm4,xmm4,xmm4
       vmovdqu ymmword ptr [rbp-30h],ymm4
       vmovdqa xmmword ptr [rbp-10h],xmm4
       mov [rbp+10h],rcx
       mov rax,[rbp+10h]
       mov rdx,[rax+10h]
       lea rcx,[rbp-20h]
       call qword ptr [7FFF5830DBC0h]
       vmovdqu xmm0,xmmword ptr [rbp-20h]
       vmovdqu xmmword ptr [rbp-30h],xmm0
       lea rcx,[rbp-30h]
       call qword ptr [7FFF5830DBD8h]
       mov [rbp-8],rax
       mov rcx,[rbp-8]
       cmp [rcx],ecx
       call qword ptr [7FFF5830DB30h]
       mov [rbp-0Ch],eax
       call 00007FFF58354844h
       nop
       mov eax,[rbp-0Ch]
       add rsp,50h
       pop rbp
       ret
       sub rsp,28h
       cmp qword ptr [rbp-8],0
       je short 00007FFF58354860h
       mov rcx,[rbp-8]
       mov r11,7FFF58250030h
       call qword ptr [r11]
       nop
       add rsp,28h
       ret
; Total bytes of code 134
```

```assembly
; SharpFFI.Benchmarks.NativeCStringBenchmarks.NativeUtf16_FromString_AndDispose() (Jit)
       push rbp
       sub rsp,30h
       lea rbp,[rsp+30h]
       xor eax,eax
       mov [rbp-8],rax
       mov [rbp-0Ch],eax
       mov [rbp+10h],rcx
       mov rax,[rbp+10h]
       mov rcx,[rax+8]
       call qword ptr [7FFF5830DCB0h]
       mov [rbp-8],rax
       mov rcx,[rbp-8]
       cmp [rcx],ecx
       call qword ptr [7FFF5830DCC8h]
       mov [rbp-0Ch],eax
       call 00007FFF583549E7h
       nop
       mov eax,[rbp-0Ch]
       add rsp,30h
       pop rbp
       ret
       sub rsp,28h
       cmp qword ptr [rbp-8],0
       je short 00007FFF58354A03h
       mov rcx,[rbp-8]
       mov r11,7FFF58250038h
       call qword ptr [r11]
       nop
       add rsp,28h
       ret
; Total bytes of code 105
```

```assembly
; SharpFFI.Benchmarks.NativeCStringBenchmarks.TruncationOverhead_WithEmbeddedNull() (Jit)
       push rbp
       sub rsp,30h
       lea rbp,[rsp+30h]
       xor eax,eax
       mov [rbp-8],rax
       mov [rbp-0Ch],eax
       mov [rbp+10h],rcx
       mov rax,[rbp+10h]
       mov rcx,[rax+18h]
       call qword ptr [7FFF5830D980h]
       mov [rbp-8],rax
       mov rcx,[rbp-8]
       cmp [rcx],ecx
       call qword ptr [7FFF5830DB30h]
       mov [rbp-0Ch],eax
       call 00007FFF58354D77h
       nop
       mov eax,[rbp-0Ch]
       add rsp,30h
       pop rbp
       ret
       sub rsp,28h
       cmp qword ptr [rbp-8],0
       je short 00007FFF58354D93h
       mov rcx,[rbp-8]
       mov r11,7FFF58250040h
       call qword ptr [r11]
       nop
       add rsp,28h
       ret
; Total bytes of code 105
```

```assembly
; SharpFFI.Primitives.Utf8.NativeUtf8CString.Dispose() (Jit)
       push rbp
       sub rsp,20h
       lea rbp,[rsp+20h]
       mov [rbp+10h],rcx
       mov rcx,[rbp+10h]
       call qword ptr [7FFF5830DB60h]
       mov rcx,[rbp+10h]
       call qword ptr [7FFF5830DB78h]
       nop
       add rsp,20h
       pop rbp
       ret
; Total bytes of code 41
```

```assembly
; SharpFFI.Primitives.Utf8.NativeUtf8CString.FromString(System.String) (Jit)
       push rbp
       sub rsp,40h
       lea rbp,[rsp+40h]
       vxorps xmm4,xmm4,xmm4
       vmovdqu ymmword ptr [rbp-20h],ymm4
       mov [rbp+10h],rcx
       mov rcx,[rbp+10h]
       mov rdx,1EA242B2508h
       call qword ptr [7FFF5830D998h]
       lea rcx,[rbp-10h]
       mov rdx,[rbp+10h]
       call qword ptr [7FFF5830D8F0h]
       vmovdqu xmm0,xmmword ptr [rbp-10h]
       vmovdqu xmmword ptr [rbp-20h],xmm0
       lea rcx,[rbp-20h]
       call qword ptr [7FFF5830DAB8h]
       nop
       add rsp,40h
       pop rbp
       ret
; Total bytes of code 84
```

```assembly
; SharpFFI.Primitives.Utf8.NativeUtf8CString.FromUtf16Span(System.ReadOnlySpan`1<Char>) (Jit)
       push rbp
       sub rsp,0C0h
       lea rbp,[rsp+0C0h]
       vxorps xmm4,xmm4,xmm4
       vmovdqu32 [rbp-0A0h],zmm4
       vmovdqu32 [rbp-60h],zmm4
       vmovdqu ymmword ptr [rbp-20h],ymm4
       mov [rbp+10h],rcx
       mov rax,[rbp+10h]
       vmovdqu xmm0,xmmword ptr [rax]
       vmovdqu xmmword ptr [rbp-68h],xmm0
       lea rcx,[rbp-68h]
       xor edx,edx
       call qword ptr [7FFF5830DAD0h]
       mov [rbp-4],eax
       cmp dword ptr [rbp-4],0
       jl short 00007FFF583544A8h
       mov rcx,[rbp+10h]
       mov rdx,[rbp+10h]
       mov r9d,[rbp-4]
       xor r8d,r8d
       call qword ptr [7FFF5830DAE8h]
       mov rcx,[rbp+10h]
       call qword ptr [7FFF5830D9F8h]
       test eax,eax
       jne short 00007FFF583544E8h
       call qword ptr [7FFF5830CD38h]
       mov [rbp-80h],rax
       mov rax,[rbp+10h]
       vmovdqu xmm0,xmmword ptr [rax]
       vmovdqu xmmword ptr [rbp-78h],xmm0
       mov rcx,[rbp-80h]
       lea rdx,[rbp-78h]
       mov rax,[rbp-80h]
       mov rax,[rax]
       mov rax,[rax+50h]
       call qword ptr [rax+30h]
       mov [rbp-24h],eax
       jmp short 00007FFF583544EDh
       xor eax,eax
       mov [rbp-24h],eax
       mov eax,[rbp-24h]
       inc eax
       movsxd rcx,eax
       call qword ptr [7FFF5830D8A8h]
       mov [rbp-10h],rax
       mov eax,[rbp-24h]
       inc eax
       dec eax
       mov [rbp-14h],eax
       mov rcx,7FFF584B0638h
       call 00007FFFB7FA31D0h
       mov [rbp-30h],rax
       mov rcx,[rbp-30h]
       mov rdx,[rbp-10h]
       mov r8d,[rbp-14h]
       call qword ptr [7FFF5830DB00h]
       mov rax,[rbp-30h]
       mov [rbp-20h],rax
       cmp dword ptr [rbp-14h],0
       jle short 00007FFF5835459Bh
       call qword ptr [7FFF5830CD38h]
       mov [rbp-38h],rax
       mov rax,[rbp+10h]
       vmovdqu xmm0,xmmword ptr [rax]
       vmovdqu xmmword ptr [rbp-48h],xmm0
       lea rdx,[rbp-58h]
       mov rcx,[rbp-20h]
       cmp [rcx],ecx
       call qword ptr [7FFF5830DB18h]
       vmovdqu xmm0,xmmword ptr [rbp-48h]
       vmovdqu32 [rbp-90h],xmm0
       vmovdqu xmm0,xmmword ptr [rbp-58h]
       vmovdqu32 [rbp-0A0h],xmm0
       lea rdx,[rbp-90h]
       lea r8,[rbp-0A0h]
       mov rcx,[rbp-38h]
       mov rax,[rbp-38h]
       mov rax,[rax]
       mov rax,[rax+58h]
       call qword ptr [rax+28h]
       movsxd rax,dword ptr [rbp-14h]
       mov rcx,[rbp-10h]
       mov byte ptr [rax+rcx],0
       mov rax,[rbp-20h]
       add rsp,0C0h
       pop rbp
       ret
; Total bytes of code 372
```

```assembly
; SharpFFI.Primitives.Utf8.NativeUtf8CString.FromUtf8Span(System.ReadOnlySpan`1<Byte>) (Jit)
       push rbp
       sub rsp,80h
       lea rbp,[rsp+80h]
       xor eax,eax
       mov [rbp-58h],rax
       vxorps xmm4,xmm4,xmm4
       vmovdqu32 [rbp-50h],zmm4
       vmovdqa xmmword ptr [rbp-10h],xmm4
       mov [rbp+10h],rcx
       mov rax,[rbp+10h]
       vmovdqu xmm0,xmmword ptr [rax]
       vmovdqu xmmword ptr [rbp-48h],xmm0
       lea rcx,[rbp-48h]
       xor edx,edx
       call qword ptr [7FFF5830DBF0h]
       mov [rbp-4],eax
       cmp dword ptr [rbp-4],0
       jl short 00007FFF583548F4h
       mov rcx,[rbp+10h]
       mov rdx,[rbp+10h]
       mov r9d,[rbp-4]
       xor r8d,r8d
       call qword ptr [7FFF5830DC08h]
       mov rax,[rbp+10h]
       mov eax,[rax+8]
       inc eax
       movsxd rcx,eax
       call qword ptr [7FFF5830D8A8h]
       mov [rbp-10h],rax
       mov rax,[rbp+10h]
       mov eax,[rax+8]
       mov [rbp-14h],eax
       mov rcx,7FFF584B0638h
       call 00007FFFB7FA31D0h
       mov [rbp-28h],rax
       mov rcx,[rbp-28h]
       mov rdx,[rbp-10h]
       mov r8d,[rbp-14h]
       call qword ptr [7FFF5830DB00h]
       mov rax,[rbp-28h]
       mov [rbp-20h],rax
       lea rdx,[rbp-38h]
       mov rcx,[rbp-20h]
       cmp [rcx],ecx
       call qword ptr [7FFF5830DB18h]
       vmovdqu xmm0,xmmword ptr [rbp-38h]
       vmovdqu xmmword ptr [rbp-58h],xmm0
       lea rdx,[rbp-58h]
       mov rcx,[rbp+10h]
       call qword ptr [7FFF5830DC20h]
       movsxd rax,dword ptr [rbp-14h]
       mov rcx,[rbp-10h]
       mov byte ptr [rax+rcx],0
       mov rax,[rbp-20h]
       add rsp,80h
       pop rbp
       ret
; Total bytes of code 242
```

```assembly
; SharpFFI.Primitives.Utf8.NativeUtf8CString..ctor(Byte*, Int32) (Jit)
       push rbp
       sub rsp,20h
       lea rbp,[rsp+20h]
       mov [rbp+10h],rcx
       mov [rbp+18h],rdx
       mov [rbp+20h],r8d
       mov rcx,[rbp+10h]
       call qword ptr [7FFF5830D230h]
       mov rax,[rbp+10h]
       mov rcx,[rbp+18h]
       mov [rax+8],rcx
       mov rax,[rbp+10h]
       mov ecx,[rbp+20h]
       mov [rax+10h],ecx
       add rsp,20h
       pop rbp
       ret
; Total bytes of code 60
```

```assembly
; SharpFFI.Primitives.Utf8.NativeUtf8CString.get_Span() (Jit)
       push rbp
       sub rsp,30h
       lea rbp,[rsp+30h]
       xor eax,eax
       mov [rbp-10h],rax
       mov [rbp+10h],rcx
       mov [rbp+18h],rdx
       vxorps xmm0,xmm0,xmm0
       vmovdqu xmmword ptr [rbp-10h],xmm0
       mov rax,[rbp+10h]
       mov r8d,[rax+10h]
       lea rcx,[rbp-10h]
       mov rax,[rbp+10h]
       mov rdx,[rax+8]
       call qword ptr [7FFF5830D8C0h]
       mov rax,[rbp+18h]
       vmovdqu xmm0,xmmword ptr [rbp-10h]
       vmovdqu xmmword ptr [rax],xmm0
       mov rax,[rbp+18h]
       add rsp,30h
       pop rbp
       ret
; Total bytes of code 82
```

```assembly
; SharpFFI.Primitives.Utf8.NativeUtf8CString.get_Length() (Jit)
       push rbp
       mov rbp,rsp
       mov [rbp+10h],rcx
       mov rax,[rbp+10h]
       mov eax,[rax+10h]
       pop rbp
       ret
; Total bytes of code 17
```

```assembly
; SharpFFI.Primitives.Utf8.NativeUtf8CString.ReleaseUnmanagedResources() (Jit)
       push rbp
       sub rsp,20h
       lea rbp,[rsp+20h]
       mov [rbp+10h],rcx
       mov rax,[rbp+10h]
       mov rcx,[rax+8]
       call qword ptr [7FFF5830DB90h]
       mov rax,[rbp+10h]
       xor ecx,ecx
       mov [rax+8],rcx
       mov rax,[rbp+10h]
       xor ecx,ecx
       mov [rax+10h],ecx
       add rsp,20h
       pop rbp
       ret
; Total bytes of code 53
```

```assembly
; SharpFFI.Primitives.Utf16.NativeUtf16CString.Dispose() (Jit)
       push rbp
       sub rsp,20h
       lea rbp,[rsp+20h]
       mov [rbp+10h],rcx
       mov rcx,[rbp+10h]
       call qword ptr [7FFF5830DD40h]
       mov rcx,[rbp+10h]
       call qword ptr [7FFF5830DB78h]
       nop
       add rsp,20h
       pop rbp
       ret
; Total bytes of code 41
```

```assembly
; SharpFFI.Primitives.Utf16.NativeUtf16CString.FromString(System.String) (Jit)
       push rbp
       sub rsp,40h
       lea rbp,[rsp+40h]
       vxorps xmm4,xmm4,xmm4
       vmovdqu ymmword ptr [rbp-20h],ymm4
       mov [rbp+10h],rcx
       mov rcx,[rbp+10h]
       mov rdx,1EA242B2508h
       call qword ptr [7FFF5830D998h]
       lea rcx,[rbp-10h]
       mov rdx,[rbp+10h]
       call qword ptr [7FFF5830D8F0h]
       vmovdqu xmm0,xmmword ptr [rbp-10h]
       vmovdqu xmmword ptr [rbp-20h],xmm0
       lea rcx,[rbp-20h]
       call qword ptr [7FFF5830DCE0h]
       nop
       add rsp,40h
       pop rbp
       ret
; Total bytes of code 84
```

```assembly
; SharpFFI.Primitives.Utf16.NativeUtf16CString.FromUtf16Span(System.ReadOnlySpan`1<Char>) (Jit)
       push rbp
       sub rsp,80h
       lea rbp,[rsp+80h]
       xor eax,eax
       mov [rbp-58h],rax
       vxorps xmm4,xmm4,xmm4
       vmovdqu32 [rbp-50h],zmm4
       vmovdqa xmmword ptr [rbp-10h],xmm4
       mov [rbp+10h],rcx
       mov rax,[rbp+10h]
       vmovdqu xmm0,xmmword ptr [rax]
       vmovdqu xmmword ptr [rbp-48h],xmm0
       lea rcx,[rbp-48h]
       xor edx,edx
       call qword ptr [7FFF5830DAD0h]
       mov [rbp-4],eax
       cmp dword ptr [rbp-4],0
       jl short 00007FFF58354B04h
       mov rcx,[rbp+10h]
       mov rdx,[rbp+10h]
       mov r9d,[rbp-4]
       xor r8d,r8d
       call qword ptr [7FFF5830DAE8h]
       mov rax,[rbp+10h]
       mov eax,[rax+8]
       lea eax,[rax*2+2]
       movsxd rcx,eax
       call qword ptr [7FFF5830D8A8h]
       mov [rbp-10h],rax
       mov rax,[rbp+10h]
       mov eax,[rax+8]
       mov [rbp-14h],eax
       mov rcx,7FFF584B2308h
       call 00007FFFB7FA31D0h
       mov [rbp-28h],rax
       mov rcx,[rbp-28h]
       mov rdx,[rbp-10h]
       mov r8d,[rbp-14h]
       call qword ptr [7FFF5830DCF8h]
       mov rax,[rbp-28h]
       mov [rbp-20h],rax
       lea rdx,[rbp-38h]
       mov rcx,[rbp-20h]
       cmp [rcx],ecx
       call qword ptr [7FFF5830DD10h]
       vmovdqu xmm0,xmmword ptr [rbp-38h]
       vmovdqu xmmword ptr [rbp-58h],xmm0
       lea rdx,[rbp-58h]
       mov rcx,[rbp+10h]
       call qword ptr [7FFF5830D920h]
       movsxd rax,dword ptr [rbp-14h]
       mov rcx,[rbp-10h]
       mov word ptr [rcx+rax*2],0
       mov rax,[rbp-20h]
       add rsp,80h
       pop rbp
       ret
; Total bytes of code 249
```

```assembly
; SharpFFI.Primitives.Utf16.NativeUtf16CString..ctor(Char*, Int32) (Jit)
       push rbp
       sub rsp,20h
       lea rbp,[rsp+20h]
       mov [rbp+10h],rcx
       mov [rbp+18h],rdx
       mov [rbp+20h],r8d
       mov rcx,[rbp+10h]
       call qword ptr [7FFF5830D230h]
       mov rax,[rbp+10h]
       mov rcx,[rbp+18h]
       mov [rax+8],rcx
       mov rax,[rbp+10h]
       mov ecx,[rbp+20h]
       mov [rax+10h],ecx
       add rsp,20h
       pop rbp
       ret
; Total bytes of code 60
```

```assembly
; SharpFFI.Primitives.Utf16.NativeUtf16CString.get_Span() (Jit)
       push rbp
       sub rsp,30h
       lea rbp,[rsp+30h]
       xor eax,eax
       mov [rbp-10h],rax
       mov [rbp+10h],rcx
       mov [rbp+18h],rdx
       vxorps xmm0,xmm0,xmm0
       vmovdqu xmmword ptr [rbp-10h],xmm0
       mov rax,[rbp+10h]
       mov r8d,[rax+10h]
       lea rcx,[rbp-10h]
       mov rax,[rbp+10h]
       mov rdx,[rax+8]
       call qword ptr [7FFF5830D908h]
       mov rax,[rbp+18h]
       vmovdqu xmm0,xmmword ptr [rbp-10h]
       vmovdqu xmmword ptr [rax],xmm0
       mov rax,[rbp+18h]
       add rsp,30h
       pop rbp
       ret
; Total bytes of code 82
```

```assembly
; SharpFFI.Primitives.Utf16.NativeUtf16CString.get_Length() (Jit)
       push rbp
       mov rbp,rsp
       mov [rbp+10h],rcx
       mov rax,[rbp+10h]
       mov eax,[rax+10h]
       pop rbp
       ret
; Total bytes of code 17
```

```assembly
; SharpFFI.Primitives.Utf16.NativeUtf16CString.ReleaseUnmanagedResources() (Jit)
       push rbp
       sub rsp,20h
       lea rbp,[rsp+20h]
       mov [rbp+10h],rcx
       mov rax,[rbp+10h]
       mov rcx,[rax+8]
       call qword ptr [7FFF5830DB90h]
       mov rax,[rbp+10h]
       xor ecx,ecx
       mov [rax+8],rcx
       mov rax,[rbp+10h]
       xor ecx,ecx
       mov [rax+10h],ecx
       add rsp,20h
       pop rbp
       ret
; Total bytes of code 53
```

