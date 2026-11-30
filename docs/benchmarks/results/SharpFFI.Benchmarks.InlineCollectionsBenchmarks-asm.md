## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.Init_EmptyDefault_Cap64()
;         var list = InlineList<int, InlineBuffer64<int>>.Empty;
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         list.Append(_seed);
;         ^^^^^^^^^^^^^^^^^^^
;         return Touch(ref list);
;         ^^^^^^^^^^^^^^^^^^^^^^^
       sub       rsp,128
       vxorps    xmm4,xmm4,xmm4
       vmovdqu32 [rsp+20],zmm4
       vmovdqu32 [rsp+60],zmm4
       vmovdqu32 [rsp+0A0],zmm4
       vmovdqu32 [rsp+0E0],zmm4
       xor       eax,eax
       mov       [rsp+120],rax
       cmp       [rcx],cl
       add       rcx,30
       mov       eax,[rsp+120]
       cmp       eax,40
       jge       short M00_L00
       lea       edx,[rax+1]
       mov       [rsp+120],edx
       mov       ecx,[rcx]
       lea       rdx,[rsp+20]
       mov       [rdx+rax*4],ecx
       lea       rcx,[rsp+20]
       call      qword ptr [7FFF58AA42E8]; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.Touch[[SharpFFI.Primitives.Collections.InlineBuffer64`1[[System.Int32, System.Private.CoreLib]], SharpFFI.Primitives]](SharpFFI.Primitives.Collections.InlineList`2<Int32,SharpFFI.Primitives.Collections.InlineBuffer64`1<Int32>> ByRef)
       nop
       add       rsp,128
       ret
M00_L00:
       call      qword ptr [7FFF58A26D30]
       int       3
; Total bytes of code 130
```
```assembly
; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.Touch[[SharpFFI.Primitives.Collections.InlineBuffer64`1[[System.Int32, System.Private.CoreLib]], SharpFFI.Primitives]](SharpFFI.Primitives.Collections.InlineList`2<Int32,SharpFFI.Primitives.Collections.InlineBuffer64`1<Int32>> ByRef)
;         => list.Count + list[0];
;            ^^^^^^^^^^^^^^^^^^^^
       sub       rsp,28
       mov       eax,[rcx+100]
       mov       edx,eax
       test      eax,eax
       je        short M01_L00
       mov       eax,edx
       add       eax,[rcx]
       add       rsp,28
       ret
M01_L00:
       call      qword ptr [7FFF58AA4390]
       int       3
; Total bytes of code 32
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.Init_CollectionExpr_Cap64()
;         InlineList<int, InlineBuffer64<int>> list = [];
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         list.Append(_seed);
;         ^^^^^^^^^^^^^^^^^^^
;         return Touch(ref list);
;         ^^^^^^^^^^^^^^^^^^^^^^^
       push      rbx
       sub       rsp,230
       mov       rbx,rcx
       vxorps    ymm0,ymm0,ymm0
       vmovdqu32 [rsp+20],zmm0
       vmovdqu32 [rsp+60],zmm0
       vmovdqu32 [rsp+0A0],zmm0
       vmovdqu32 [rsp+0E0],zmm0
       vmovdqu   xmmword ptr [rsp+114],xmm0
       lea       rcx,[rsp+128]
       lea       rdx,[rsp+20]
       mov       r8d,104
       call      System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       cmp       [rbx],bl
       add       rbx,30
       mov       ecx,[rsp+228]
       cmp       ecx,40
       jge       short M00_L00
       lea       eax,[rcx+1]
       mov       [rsp+228],eax
       mov       eax,[rbx]
       lea       rdx,[rsp+128]
       mov       [rdx+rcx*4],eax
       lea       rcx,[rsp+128]
       call      qword ptr [7FFF58A742E8]; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.Touch[[SharpFFI.Primitives.Collections.InlineBuffer64`1[[System.Int32, System.Private.CoreLib]], SharpFFI.Primitives]](SharpFFI.Primitives.Collections.InlineList`2<Int32,SharpFFI.Primitives.Collections.InlineBuffer64`1<Int32>> ByRef)
       nop
       add       rsp,230
       pop       rbx
       ret
M00_L00:
       call      qword ptr [7FFF589F6D30]
       int       3
; Total bytes of code 164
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
       ja        short M01_L01
       test      r8b,18
       jne       near ptr M01_L07
       test      r8b,4
       jne       near ptr M01_L08
       test      r8,r8
       jne       near ptr M01_L09
M01_L00:
       vzeroupper
       ret
M01_L01:
       cmp       r8,40
       jbe       short M01_L04
       cmp       r8,800
       ja        near ptr M01_L11
       cmp       r8,100
       jb        short M01_L02
       mov       r9,rcx
       and       r9,3F
       neg       r9
       add       r9,40
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rdx,r9
       add       rcx,r9
       sub       r8,r9
M01_L02:
       mov       r9,r8
       shr       r9,6
M01_L03:
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M01_L03
       and       r8,3F
       cmp       r8,10
       jbe       short M01_L05
M01_L04:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       ja        short M01_L06
M01_L05:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
       jmp       near ptr M01_L00
M01_L06:
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       jbe       short M01_L05
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       short M01_L05
M01_L07:
       mov       r8,[rdx]
       mov       [rcx],r8
       mov       rcx,[rax-8]
       mov       [r10-8],rcx
       jmp       near ptr M01_L00
M01_L08:
       mov       edx,[rdx]
       mov       [rcx],edx
       mov       ecx,[rax-4]
       mov       [r10-4],ecx
       jmp       near ptr M01_L00
M01_L09:
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        near ptr M01_L00
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       near ptr M01_L00
M01_L10:
       cmp       rcx,rdx
       jne       short M01_L11
       cmp       [rdx],dl
       jmp       near ptr M01_L00
M01_L11:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFF586766E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 330
```
```assembly
; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.Touch[[SharpFFI.Primitives.Collections.InlineBuffer64`1[[System.Int32, System.Private.CoreLib]], SharpFFI.Primitives]](SharpFFI.Primitives.Collections.InlineList`2<Int32,SharpFFI.Primitives.Collections.InlineBuffer64`1<Int32>> ByRef)
;         => list.Count + list[0];
;            ^^^^^^^^^^^^^^^^^^^^
       sub       rsp,28
       mov       eax,[rcx+100]
       mov       edx,eax
       test      eax,eax
       je        short M02_L00
       mov       eax,edx
       add       eax,[rcx]
       add       rsp,28
       ret
M02_L00:
       call      qword ptr [7FFF58A74378]
       int       3
; Total bytes of code 32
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
; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.Init_CollectionExpr_SkipLocalsInit_Cap64()
;         InlineList<int, InlineBuffer64<int>> list = [];
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         list.Append(_seed);
;         ^^^^^^^^^^^^^^^^^^^
;         return Touch(ref list);
;         ^^^^^^^^^^^^^^^^^^^^^^^
       push      rbx
       sub       rsp,230
       mov       rbx,rcx
       vxorps    ymm0,ymm0,ymm0
       vmovdqu32 [rsp+20],zmm0
       vmovdqu32 [rsp+60],zmm0
       vmovdqu32 [rsp+0A0],zmm0
       vmovdqu32 [rsp+0E0],zmm0
       vmovdqu   xmmword ptr [rsp+114],xmm0
       lea       rcx,[rsp+128]
       lea       rdx,[rsp+20]
       mov       r8d,104
       call      System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       cmp       [rbx],bl
       add       rbx,30
       mov       ecx,[rsp+228]
       cmp       ecx,40
       jge       short M00_L00
       lea       eax,[rcx+1]
       mov       [rsp+228],eax
       mov       eax,[rbx]
       lea       rdx,[rsp+128]
       mov       [rdx+rcx*4],eax
       lea       rcx,[rsp+128]
       call      qword ptr [7FFF58A642D0]; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.Touch[[SharpFFI.Primitives.Collections.InlineBuffer64`1[[System.Int32, System.Private.CoreLib]], SharpFFI.Primitives]](SharpFFI.Primitives.Collections.InlineList`2<Int32,SharpFFI.Primitives.Collections.InlineBuffer64`1<Int32>> ByRef)
       nop
       add       rsp,230
       pop       rbx
       ret
M00_L00:
       call      qword ptr [7FFF589E6D30]
       int       3
; Total bytes of code 164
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
       jbe       near ptr M01_L05
       cmp       r8,40
       jbe       short M01_L02
       cmp       r8,800
       ja        near ptr M01_L11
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
       ja        short M01_L06
M01_L03:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
M01_L04:
       vzeroupper
       ret
M01_L05:
       test      r8b,18
       jne       short M01_L07
       test      r8b,4
       jne       short M01_L08
       test      r8,r8
       jne       short M01_L09
       jmp       short M01_L04
M01_L06:
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       jbe       short M01_L03
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       short M01_L03
M01_L07:
       mov       rdx,[rdx]
       mov       [rcx],rdx
       mov       rcx,[rax-8]
       mov       [r10-8],rcx
       jmp       short M01_L04
M01_L08:
       mov       edx,[rdx]
       mov       [rcx],edx
       mov       ecx,[rax-4]
       mov       [r10-4],ecx
       jmp       short M01_L04
M01_L09:
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M01_L04
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       short M01_L04
M01_L10:
       cmp       rcx,rdx
       jne       short M01_L11
       cmp       [rdx],dl
       jmp       short M01_L04
M01_L11:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFF586666E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 303
```
```assembly
; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.Touch[[SharpFFI.Primitives.Collections.InlineBuffer64`1[[System.Int32, System.Private.CoreLib]], SharpFFI.Primitives]](SharpFFI.Primitives.Collections.InlineList`2<Int32,SharpFFI.Primitives.Collections.InlineBuffer64`1<Int32>> ByRef)
;         => list.Count + list[0];
;            ^^^^^^^^^^^^^^^^^^^^
       sub       rsp,28
       mov       eax,[rcx+100]
       mov       edx,eax
       test      eax,eax
       je        short M02_L00
       mov       eax,edx
       add       eax,[rcx]
       add       rsp,28
       ret
M02_L00:
       call      qword ptr [7FFF58A64360]
       int       3
; Total bytes of code 32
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
; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.Init_EmptyDefault_Cap256()
;         var list = InlineList<int, InlineBuffer256<int>>.Empty;
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         list.Append(_seed);
;         ^^^^^^^^^^^^^^^^^^^
;         return Touch(ref list);
;         ^^^^^^^^^^^^^^^^^^^^^^^
       sub       rsp,428
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rsp+20],xmm4
       mov       rax,0FFFFFFFFFFFFFC10
M00_L00:
       vmovdqa32 [rsp+rax+420],xmm4
       vmovdqa32 [rsp+rax+430],xmm4
       vmovdqa32 [rsp+rax+440],xmm4
       add       rax,30
       jne       short M00_L00
       mov       [rsp+420],rax
       cmp       [rcx],cl
       add       rcx,30
       mov       eax,[rsp+420]
       cmp       eax,100
       jge       short M00_L01
       lea       edx,[rax+1]
       mov       [rsp+420],edx
       mov       ecx,[rcx]
       lea       rdx,[rsp+20]
       mov       [rdx+rax*4],ecx
       lea       rcx,[rsp+20]
       call      qword ptr [7FFF58A94300]; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.Touch[[SharpFFI.Primitives.Collections.InlineBuffer256`1[[System.Int32, System.Private.CoreLib]], SharpFFI.Primitives]](SharpFFI.Primitives.Collections.InlineList`2<Int32,SharpFFI.Primitives.Collections.InlineBuffer256`1<Int32>> ByRef)
       nop
       add       rsp,428
       ret
M00_L01:
       call      qword ptr [7FFF58A943A8]
       int       3
; Total bytes of code 132
```
```assembly
; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.Touch[[SharpFFI.Primitives.Collections.InlineBuffer256`1[[System.Int32, System.Private.CoreLib]], SharpFFI.Primitives]](SharpFFI.Primitives.Collections.InlineList`2<Int32,SharpFFI.Primitives.Collections.InlineBuffer256`1<Int32>> ByRef)
;         => list.Count + list[0];
;            ^^^^^^^^^^^^^^^^^^^^
       sub       rsp,28
       mov       eax,[rcx+400]
       mov       edx,eax
       test      eax,eax
       je        short M01_L00
       mov       eax,edx
       add       eax,[rcx]
       add       rsp,28
       ret
M01_L00:
       call      qword ptr [7FFF58A94468]
       int       3
; Total bytes of code 32
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.Init_CollectionExpr_Cap256()
;         InlineList<int, InlineBuffer256<int>> list = [];
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         list.Append(_seed);
;         ^^^^^^^^^^^^^^^^^^^
;         return Touch(ref list);
;         ^^^^^^^^^^^^^^^^^^^^^^^
       push      rbx
       sub       rsp,830
       mov       rbx,rcx
       lea       rcx,[rsp+20]
       mov       edx,404
       call      qword ptr [7FFF586757E8]; System.SpanHelpers.ClearWithoutReferences(Byte ByRef, UIntPtr)
       lea       rcx,[rsp+428]
       lea       rdx,[rsp+20]
       mov       r8d,404
       call      System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       cmp       [rbx],bl
       add       rbx,30
       mov       ecx,[rsp+828]
       cmp       ecx,100
       jge       short M00_L00
       lea       eax,[rcx+1]
       mov       [rsp+828],eax
       mov       eax,[rbx]
       lea       rdx,[rsp+428]
       mov       [rdx+rcx*4],eax
       lea       rcx,[rsp+428]
       call      qword ptr [7FFF58A74300]; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.Touch[[SharpFFI.Primitives.Collections.InlineBuffer256`1[[System.Int32, System.Private.CoreLib]], SharpFFI.Primitives]](SharpFFI.Primitives.Collections.InlineList`2<Int32,SharpFFI.Primitives.Collections.InlineBuffer256`1<Int32>> ByRef)
       nop
       add       rsp,830
       pop       rbx
       ret
M00_L00:
       call      qword ptr [7FFF58A74390]
       int       3
; Total bytes of code 126
```
```assembly
; System.SpanHelpers.ClearWithoutReferences(Byte ByRef, UIntPtr)
       push      rbx
       test      rdx,rdx
       je        short M01_L00
       lea       rbx,[rcx+rdx]
       cmp       rdx,10
       jbe       short M01_L02
       cmp       rdx,40
       jbe       short M01_L01
       cmp       rdx,400
       jbe       short M01_L05
       cmp       [rcx],cl
       pop       rbx
       jmp       qword ptr [7FFF58A74348]; System.Buffer.ZeroMemoryInternal(Byte ByRef, UIntPtr)
M01_L00:
       pop       rbx
       ret
M01_L01:
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rcx],xmm0
       cmp       rdx,20
       jbe       near ptr M01_L08
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rcx+10],xmm0
       cmp       rdx,30
       jbe       near ptr M01_L08
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rcx+20],xmm0
       jmp       near ptr M01_L08
M01_L02:
       test      dl,18
       je        short M01_L03
       xor       eax,eax
       mov       [rcx],rax
       mov       [rbx-8],rax
       jmp       short M01_L00
M01_L03:
       test      dl,4
       je        short M01_L04
       xor       eax,eax
       mov       [rcx],eax
       mov       [rbx-4],eax
       jmp       short M01_L00
M01_L04:
       mov       byte ptr [rcx],0
       test      dl,2
       je        short M01_L00
       mov       word ptr [rbx-2],0
       jmp       short M01_L00
M01_L05:
       cmp       rdx,100
       jb        short M01_L06
       mov       rax,rcx
       and       rax,3F
       neg       rax
       add       rax,40
       vxorps    ymm0,ymm0,ymm0
       vmovdqu32 [rcx],zmm0
       add       rcx,rax
       sub       rdx,rax
M01_L06:
       mov       rax,rdx
       shr       rax,6
M01_L07:
       vxorps    ymm0,ymm0,ymm0
       vmovdqu32 [rcx],zmm0
       add       rcx,40
       dec       rax
       jne       short M01_L07
       and       rdx,3F
       cmp       rdx,10
       ja        near ptr M01_L01
M01_L08:
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rbx-10],xmm0
       jmp       near ptr M01_L00
; Total bytes of code 232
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
       jbe       near ptr M02_L05
       cmp       r8,40
       jbe       short M02_L02
       cmp       r8,800
       ja        near ptr M02_L10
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
       jne       short M02_L06
       test      r8b,4
       jne       short M02_L07
       test      r8,r8
       jne       short M02_L08
       jmp       short M02_L04
M02_L06:
       mov       rdx,[rdx]
       mov       [rcx],rdx
       mov       rcx,[rax-8]
       mov       [r10-8],rcx
       jmp       short M02_L04
M02_L07:
       mov       edx,[rdx]
       mov       [rcx],edx
       mov       ecx,[rax-4]
       mov       [r10-4],ecx
       jmp       short M02_L04
M02_L08:
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M02_L04
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       short M02_L04
M02_L09:
       cmp       rcx,rdx
       jne       short M02_L10
       cmp       [rdx],dl
       jmp       short M02_L04
M02_L10:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFF586766E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 311
```
```assembly
; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.Touch[[SharpFFI.Primitives.Collections.InlineBuffer256`1[[System.Int32, System.Private.CoreLib]], SharpFFI.Primitives]](SharpFFI.Primitives.Collections.InlineList`2<Int32,SharpFFI.Primitives.Collections.InlineBuffer256`1<Int32>> ByRef)
;         => list.Count + list[0];
;            ^^^^^^^^^^^^^^^^^^^^
       sub       rsp,28
       mov       eax,[rcx+400]
       mov       edx,eax
       test      eax,eax
       je        short M03_L00
       mov       eax,edx
       add       eax,[rcx]
       add       rsp,28
       ret
M03_L00:
       call      qword ptr [7FFF58A74498]
       int       3
; Total bytes of code 32
```
```assembly
; System.Buffer.ZeroMemoryInternal(Byte ByRef, UIntPtr)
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
       lea       rcx,[rbp-78]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rdi,rax
       mov       rcx,rsp
       mov       [rbp-60],rcx
       mov       rcx,rbp
       mov       [rbp-50],rcx
       mov       [rbp-40],rbx
       mov       rcx,rbx
       mov       rdx,rsi
       mov       rax,7FFF586B3B58
       mov       [rbp-68],rax
       lea       rax,[M04_L00]
       mov       [rbp-58],rax
       lea       rax,[rbp-78]
       mov       [rdi+8],rax
       mov       byte ptr [rdi+4],0
       mov       rax,7FFFB8329F80
       call      rax
M04_L00:
       mov       byte ptr [rdi+4],1
       cmp       dword ptr [7FFFB85D3A90],0
       je        short M04_L01
       call      qword ptr [7FFFB85C2648]; CORINFO_HELP_STOP_FOR_GC
M04_L01:
       mov       rax,[rbp-70]
       mov       [rdi+8],rax
       xor       eax,eax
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
; Total bytes of code 168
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
; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.Init_CollectionExpr_SkipLocalsInit_Cap256()
;         InlineList<int, InlineBuffer256<int>> list = [];
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         list.Append(_seed);
;         ^^^^^^^^^^^^^^^^^^^
;         return Touch(ref list);
;         ^^^^^^^^^^^^^^^^^^^^^^^
       push      rbx
       sub       rsp,830
       mov       rbx,rcx
       lea       rcx,[rsp+20]
       mov       edx,404
       call      qword ptr [7FFF586757E8]; System.SpanHelpers.ClearWithoutReferences(Byte ByRef, UIntPtr)
       lea       rcx,[rsp+428]
       lea       rdx,[rsp+20]
       mov       r8d,404
       call      System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       cmp       [rbx],bl
       add       rbx,30
       mov       ecx,[rsp+828]
       cmp       ecx,100
       jge       short M00_L00
       lea       eax,[rcx+1]
       mov       [rsp+828],eax
       mov       eax,[rbx]
       lea       rdx,[rsp+428]
       mov       [rdx+rcx*4],eax
       lea       rcx,[rsp+428]
       call      qword ptr [7FFF58A74318]; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.Touch[[SharpFFI.Primitives.Collections.InlineBuffer256`1[[System.Int32, System.Private.CoreLib]], SharpFFI.Primitives]](SharpFFI.Primitives.Collections.InlineList`2<Int32,SharpFFI.Primitives.Collections.InlineBuffer256`1<Int32>> ByRef)
       nop
       add       rsp,830
       pop       rbx
       ret
M00_L00:
       call      qword ptr [7FFF58A743A8]
       int       3
; Total bytes of code 126
```
```assembly
; System.SpanHelpers.ClearWithoutReferences(Byte ByRef, UIntPtr)
       push      rbx
       test      rdx,rdx
       je        short M01_L00
       lea       rbx,[rcx+rdx]
       cmp       rdx,10
       jbe       short M01_L02
       cmp       rdx,40
       jbe       short M01_L01
       cmp       rdx,400
       jbe       short M01_L05
       cmp       [rcx],cl
       pop       rbx
       jmp       qword ptr [7FFF58A74360]; System.Buffer.ZeroMemoryInternal(Byte ByRef, UIntPtr)
M01_L00:
       pop       rbx
       ret
M01_L01:
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rcx],xmm0
       cmp       rdx,20
       jbe       near ptr M01_L08
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rcx+10],xmm0
       cmp       rdx,30
       jbe       near ptr M01_L08
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rcx+20],xmm0
       jmp       near ptr M01_L08
M01_L02:
       test      dl,18
       je        short M01_L03
       xor       eax,eax
       mov       [rcx],rax
       mov       [rbx-8],rax
       jmp       short M01_L00
M01_L03:
       test      dl,4
       je        short M01_L04
       xor       eax,eax
       mov       [rcx],eax
       mov       [rbx-4],eax
       jmp       short M01_L00
M01_L04:
       mov       byte ptr [rcx],0
       test      dl,2
       je        short M01_L00
       mov       word ptr [rbx-2],0
       jmp       short M01_L00
M01_L05:
       cmp       rdx,100
       jb        short M01_L06
       mov       rax,rcx
       and       rax,3F
       neg       rax
       add       rax,40
       vxorps    ymm0,ymm0,ymm0
       vmovdqu32 [rcx],zmm0
       add       rcx,rax
       sub       rdx,rax
M01_L06:
       mov       rax,rdx
       shr       rax,6
M01_L07:
       vxorps    ymm0,ymm0,ymm0
       vmovdqu32 [rcx],zmm0
       add       rcx,40
       dec       rax
       jne       short M01_L07
       and       rdx,3F
       cmp       rdx,10
       ja        near ptr M01_L01
M01_L08:
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rbx-10],xmm0
       jmp       near ptr M01_L00
; Total bytes of code 232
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
       jbe       near ptr M02_L05
       cmp       r8,40
       jbe       short M02_L02
       cmp       r8,800
       ja        near ptr M02_L10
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
       jne       short M02_L06
       test      r8b,4
       jne       short M02_L07
       test      r8,r8
       jne       short M02_L08
       jmp       short M02_L04
M02_L06:
       mov       rdx,[rdx]
       mov       [rcx],rdx
       mov       rcx,[rax-8]
       mov       [r10-8],rcx
       jmp       short M02_L04
M02_L07:
       mov       edx,[rdx]
       mov       [rcx],edx
       mov       ecx,[rax-4]
       mov       [r10-4],ecx
       jmp       short M02_L04
M02_L08:
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M02_L04
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       short M02_L04
M02_L09:
       cmp       rcx,rdx
       jne       short M02_L10
       cmp       [rdx],dl
       jmp       short M02_L04
M02_L10:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFF586766E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 311
```
```assembly
; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.Touch[[SharpFFI.Primitives.Collections.InlineBuffer256`1[[System.Int32, System.Private.CoreLib]], SharpFFI.Primitives]](SharpFFI.Primitives.Collections.InlineList`2<Int32,SharpFFI.Primitives.Collections.InlineBuffer256`1<Int32>> ByRef)
;         => list.Count + list[0];
;            ^^^^^^^^^^^^^^^^^^^^
       sub       rsp,28
       mov       eax,[rcx+400]
       mov       edx,eax
       test      eax,eax
       je        short M03_L00
       mov       eax,edx
       add       eax,[rcx]
       add       rsp,28
       ret
M03_L00:
       call      qword ptr [7FFF58A744B0]
       int       3
; Total bytes of code 32
```
```assembly
; System.Buffer.ZeroMemoryInternal(Byte ByRef, UIntPtr)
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
       lea       rcx,[rbp-78]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rdi,rax
       mov       rcx,rsp
       mov       [rbp-60],rcx
       mov       rcx,rbp
       mov       [rbp-50],rcx
       mov       [rbp-40],rbx
       mov       rcx,rbx
       mov       rdx,rsi
       mov       rax,7FFF586B3B58
       mov       [rbp-68],rax
       lea       rax,[M04_L00]
       mov       [rbp-58],rax
       lea       rax,[rbp-78]
       mov       [rdi+8],rax
       mov       byte ptr [rdi+4],0
       mov       rax,7FFFB8329F80
       call      rax
M04_L00:
       mov       byte ptr [rdi+4],1
       cmp       dword ptr [7FFFB85D3A90],0
       je        short M04_L01
       call      qword ptr [7FFFB85C2648]; CORINFO_HELP_STOP_FOR_GC
M04_L01:
       mov       rax,[rbp-70]
       mov       [rdi+8],rax
       xor       eax,eax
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
; Total bytes of code 168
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
; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.Append64_InlineList()
;         InlineList<int, InlineBuffer64<int>> list = [];
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         int seed = _seed;
;         ^^^^^^^^^^^^^^^^^
;         for (int i = 0; i < 64; i++)
;              ^^^^^^^^^
;             list.Append(i + seed);
;             ^^^^^^^^^^^^^^^^^^^^^^
;         return Touch(ref list);
;         ^^^^^^^^^^^^^^^^^^^^^^^
       push      rbx
       sub       rsp,230
       mov       rbx,rcx
       vxorps    ymm0,ymm0,ymm0
       vmovdqu32 [rsp+20],zmm0
       vmovdqu32 [rsp+60],zmm0
       vmovdqu32 [rsp+0A0],zmm0
       vmovdqu32 [rsp+0E0],zmm0
       vmovdqu   xmmword ptr [rsp+114],xmm0
       lea       rcx,[rsp+128]
       lea       rdx,[rsp+20]
       mov       r8d,104
       call      System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,[rbx+30]
       mov       eax,ecx
       xor       edx,edx
       cmp       dword ptr [rsp+228],40
       jge       short M00_L02
       nop       dword ptr [rax]
M00_L00:
       mov       r8d,[rsp+228]
       lea       r10d,[r8+1]
       mov       [rsp+228],r10d
       lea       r10,[rsp+128]
       mov       [r10+r8*4],ecx
       inc       edx
       cmp       edx,40
       jge       short M00_L01
       lea       ecx,[rdx+rax]
       cmp       dword ptr [rsp+228],40
       jl        short M00_L00
       jmp       short M00_L02
M00_L01:
       lea       rcx,[rsp+128]
       call      qword ptr [7FFF58A742D0]; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.Touch[[SharpFFI.Primitives.Collections.InlineBuffer64`1[[System.Int32, System.Private.CoreLib]], SharpFFI.Primitives]](SharpFFI.Primitives.Collections.InlineList`2<Int32,SharpFFI.Primitives.Collections.InlineBuffer64`1<Int32>> ByRef)
       nop
       add       rsp,230
       pop       rbx
       ret
M00_L02:
       call      qword ptr [7FFF589F6D30]
       int       3
; Total bytes of code 197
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
       ja        short M01_L01
       test      r8b,18
       jne       near ptr M01_L07
       test      r8b,4
       jne       near ptr M01_L08
       test      r8,r8
       jne       near ptr M01_L09
M01_L00:
       vzeroupper
       ret
M01_L01:
       cmp       r8,40
       jbe       short M01_L04
       cmp       r8,800
       ja        near ptr M01_L11
       cmp       r8,100
       jb        short M01_L02
       mov       r9,rcx
       and       r9,3F
       neg       r9
       add       r9,40
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rdx,r9
       add       rcx,r9
       sub       r8,r9
M01_L02:
       mov       r9,r8
       shr       r9,6
M01_L03:
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M01_L03
       and       r8,3F
       cmp       r8,10
       jbe       short M01_L05
M01_L04:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       jbe       short M01_L05
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       ja        short M01_L06
M01_L05:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
       jmp       near ptr M01_L00
M01_L06:
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       short M01_L05
M01_L07:
       mov       r8,[rdx]
       mov       [rcx],r8
       mov       rcx,[rax-8]
       mov       [r10-8],rcx
       jmp       near ptr M01_L00
M01_L08:
       mov       edx,[rdx]
       mov       [rcx],edx
       mov       ecx,[rax-4]
       mov       [r10-4],ecx
       jmp       near ptr M01_L00
M01_L09:
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        near ptr M01_L00
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       near ptr M01_L00
M01_L10:
       cmp       rcx,rdx
       jne       short M01_L11
       cmp       [rdx],dl
       jmp       near ptr M01_L00
M01_L11:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFF586766E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 330
```
```assembly
; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.Touch[[SharpFFI.Primitives.Collections.InlineBuffer64`1[[System.Int32, System.Private.CoreLib]], SharpFFI.Primitives]](SharpFFI.Primitives.Collections.InlineList`2<Int32,SharpFFI.Primitives.Collections.InlineBuffer64`1<Int32>> ByRef)
;         => list.Count + list[0];
;            ^^^^^^^^^^^^^^^^^^^^
       sub       rsp,28
       mov       eax,[rcx+100]
       mov       edx,eax
       test      eax,eax
       je        short M02_L00
       mov       eax,edx
       add       eax,[rcx]
       add       rsp,28
       ret
M02_L00:
       call      qword ptr [7FFF58A74360]
       int       3
; Total bytes of code 32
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
; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.Append64_InlineListView()
;         InlineList<int, InlineBuffer64<int>> list = [];
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         var view = list.AsView();
;         ^^^^^^^^^^^^^^^^^^^^^^^^^
;         int seed = _seed;
;         ^^^^^^^^^^^^^^^^^
;         for (int i = 0; i < 64; i++)
;              ^^^^^^^^^
;             view.Append(i + seed);
;             ^^^^^^^^^^^^^^^^^^^^^^
;         return Touch(ref list);
;         ^^^^^^^^^^^^^^^^^^^^^^^
       push      rbx
       sub       rsp,230
       mov       rbx,rcx
       vxorps    ymm0,ymm0,ymm0
       vmovdqu32 [rsp+20],zmm0
       vmovdqu32 [rsp+60],zmm0
       vmovdqu32 [rsp+0A0],zmm0
       vmovdqu32 [rsp+0E0],zmm0
       vmovdqu   xmmword ptr [rsp+114],xmm0
       lea       rcx,[rsp+128]
       lea       rdx,[rsp+20]
       mov       r8d,104
       call      System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,[rsp+228]
       cmp       ecx,40
       ja        short M00_L03
       mov       eax,[rbx+30]
       mov       edx,eax
       xor       r8d,r8d
       cmp       ecx,40
       jae       short M00_L02
M00_L00:
       lea       r10,[rsp+128]
       mov       r9d,ecx
       mov       [r10+r9*4],eax
       inc       ecx
       mov       [rsp+228],ecx
       inc       r8d
       cmp       r8d,40
       jge       short M00_L01
       lea       eax,[r8+rdx]
       mov       ecx,[rsp+228]
       cmp       ecx,40
       jb        short M00_L00
       jmp       short M00_L02
M00_L01:
       lea       rcx,[rsp+128]
       call      qword ptr [7FFF58A643C0]; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.Touch[[SharpFFI.Primitives.Collections.InlineBuffer64`1[[System.Int32, System.Private.CoreLib]], SharpFFI.Primitives]](SharpFFI.Primitives.Collections.InlineList`2<Int32,SharpFFI.Primitives.Collections.InlineBuffer64`1<Int32>> ByRef)
       nop
       add       rsp,230
       pop       rbx
       ret
M00_L02:
       cmp       ecx,40
       je        short M00_L04
M00_L03:
       call      qword ptr [7FFF58A644E0]
       int       3
M00_L04:
       call      qword ptr [7FFF58A64540]
       int       3
; Total bytes of code 211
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
       jne       near ptr M01_L06
       test      r8b,4
       jne       near ptr M01_L07
       test      r8,r8
       jne       near ptr M01_L08
M01_L00:
       vzeroupper
       ret
M01_L01:
       cmp       r8,40
       jbe       short M01_L04
       cmp       r8,800
       ja        near ptr M01_L10
       cmp       r8,100
       jb        short M01_L02
       mov       r9,rcx
       and       r9,3F
       neg       r9
       add       r9,40
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rdx,r9
       add       rcx,r9
       sub       r8,r9
M01_L02:
       mov       r9,r8
       shr       r9,6
M01_L03:
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M01_L03
       and       r8,3F
       cmp       r8,10
       jbe       short M01_L05
M01_L04:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       jbe       short M01_L05
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       jbe       short M01_L05
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
M01_L05:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
       jmp       near ptr M01_L00
M01_L06:
       mov       r8,[rdx]
       mov       [rcx],r8
       mov       rcx,[rax-8]
       mov       [r10-8],rcx
       jmp       near ptr M01_L00
M01_L07:
       mov       edx,[rdx]
       mov       [rcx],edx
       mov       ecx,[rax-4]
       mov       [r10-4],ecx
       jmp       near ptr M01_L00
M01_L08:
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        near ptr M01_L00
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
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
       jmp       qword ptr [7FFF586666E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 328
```
```assembly
; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.Touch[[SharpFFI.Primitives.Collections.InlineBuffer64`1[[System.Int32, System.Private.CoreLib]], SharpFFI.Primitives]](SharpFFI.Primitives.Collections.InlineList`2<Int32,SharpFFI.Primitives.Collections.InlineBuffer64`1<Int32>> ByRef)
;         => list.Count + list[0];
;            ^^^^^^^^^^^^^^^^^^^^
       sub       rsp,28
       mov       eax,[rcx+100]
       mov       edx,eax
       test      eax,eax
       je        short M02_L00
       mov       eax,edx
       add       eax,[rcx]
       add       rsp,28
       ret
M02_L00:
       call      qword ptr [7FFF58A64600]
       int       3
; Total bytes of code 32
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
; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.Append64_Baseline_RawSpan()
       push      rbp
       sub       rsp,40
       lea       rbp,[rsp+20]
       xor       eax,eax
       mov       [rbp+10],rax
       mov       rax,127CBCB41238
       mov       [rbp+8],rax
       test      [rsp],esp
       sub       rsp,100
       lea       rax,[rsp+20]
;         Span<int> span = stackalloc int[64];
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       xor       edx,edx
;         int seed = _seed;
;         ^^^^^^^^^^^^^^^^^
       mov       ecx,[rcx+30]
;         for (int i = 0; i < 64; i++)
;              ^^^^^^^^^
       xor       r8d,r8d
       nop       word ptr [rax+rax]
;             span[count++] = i + seed;
;             ^^^^^^^^^^^^^^^^^^^^^^^^^
M00_L00:
       lea       r10d,[rdx+1]
       cmp       edx,40
       jae       short M00_L03
       mov       edx,edx
       lea       r9d,[r8+rcx]
       mov       [rax+rdx*4],r9d
       inc       r8d
       cmp       r8d,40
       mov       edx,r10d
       jl        short M00_L00
;         return ConsumeSpan(span[..count]);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       cmp       edx,40
       ja        short M00_L02
       mov       [rbp+10],rax
       mov       [rbp+18],edx
       lea       rcx,[rbp+10]
       call      qword ptr [7FFF58A642D0]; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.ConsumeSpan(System.ReadOnlySpan`1<Int32>)
       mov       r8,127CBCB41238
       cmp       [rbp+8],r8
       je        short M00_L01
       call      CORINFO_HELP_FAIL_FAST
M00_L01:
       nop
       lea       rsp,[rbp+20]
       pop       rbp
       ret
M00_L02:
       call      qword ptr [7FFF58837D50]
       int       3
M00_L03:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 158
```
```assembly
; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.ConsumeSpan(System.ReadOnlySpan`1<Int32>)
;         => span.Length + span[0];
;            ^^^^^^^^^^^^^^^^^^^^^
       sub       rsp,28
       mov       rax,[rcx]
       mov       ecx,[rcx+8]
       test      ecx,ecx
       je        short M01_L00
       add       ecx,[rax]
       mov       eax,ecx
       add       rsp,28
       ret
M01_L00:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 29
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.Append64_Baseline_ListPreSized()
;         var list = _reusableList64;
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         list.Clear();
;         ^^^^^^^^^^^^^
;         int seed = _seed;
;         ^^^^^^^^^^^^^^^^^
;         for (int i = 0; i < 64; i++)
;              ^^^^^^^^^
;             list.Add(i + seed);
;             ^^^^^^^^^^^^^^^^^^^
;         return list.Count + list[0];
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rbx,[rcx+28]
       inc       dword ptr [rbx+14]
       xor       edx,edx
       mov       [rbx+10],edx
       mov       esi,[rcx+30]
       xor       edi,edi
M00_L00:
       lea       edx,[rdi+rsi]
       inc       dword ptr [rbx+14]
       mov       rcx,[rbx+8]
       mov       eax,[rbx+10]
       mov       r8d,[rcx+8]
       cmp       r8d,eax
       jbe       short M00_L02
       lea       r8d,[rax+1]
       mov       [rbx+10],r8d
       mov       [rcx+rax*4+10],edx
M00_L01:
       inc       edi
       cmp       edi,40
       jl        short M00_L00
       mov       eax,[rbx+10]
       mov       ecx,eax
       test      eax,eax
       je        short M00_L03
       mov       rax,[rbx+8]
       cmp       dword ptr [rax+8],0
       jbe       short M00_L04
       add       ecx,[rax+10]
       mov       eax,ecx
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M00_L02:
       mov       rcx,rbx
       call      qword ptr [7FFF58967288]; System.Collections.Generic.List`1[[System.Int32, System.Private.CoreLib]].AddWithResize(Int32)
       jmp       short M00_L01
M00_L03:
       call      qword ptr [7FFF58A84A20]
       int       3
M00_L04:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 121
```
```assembly
; System.Collections.Generic.List`1[[System.Int32, System.Private.CoreLib]].AddWithResize(Int32)
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       esi,edx
       mov       edi,[rbx+10]
       lea       ebp,[rdi+1]
       mov       ecx,ebp
       mov       rdx,[rbx+8]
       cmp       dword ptr [rdx+8],0
       jne       short M01_L01
       mov       edx,4
M01_L00:
       mov       eax,7FFFFFC7
       cmp       edx,7FFFFFC7
       cmova     edx,eax
       cmp       edx,ecx
       cmovl     edx,ecx
       mov       rcx,rbx
       call      qword ptr [7FFFB655A4B0]
       mov       [rbx+10],ebp
       mov       rax,[rbx+8]
       cmp       edi,[rax+8]
       jae       short M01_L02
       mov       ecx,edi
       mov       [rax+rcx*4+10],esi
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M01_L01:
       mov       rdx,[rbx+8]
       mov       edx,[rdx+8]
       add       edx,edx
       jmp       short M01_L00
M01_L02:
       call      qword ptr [7FFFB6538FD8]
       int       3
; Total bytes of code 109
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.Append64_Baseline_ListAllocating()
;         var list = new List<int>();
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         int seed = _seed;
;         ^^^^^^^^^^^^^^^^^
;         for (int i = 0; i < 64; i++)
;              ^^^^^^^^^
;             list.Add(i + seed);
;             ^^^^^^^^^^^^^^^^^^^
;         return list.Count + list[0];
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rcx,offset MT_System.Collections.Generic.List<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,212241B4310
       mov       [rsi+8],rcx
       mov       ebx,[rbx+30]
       xor       edi,edi
       jmp       short M00_L02
M00_L00:
       lea       r8d,[rax+1]
       mov       [rsi+10],r8d
       mov       eax,eax
       mov       [rcx+rax*4+10],edx
M00_L01:
       inc       edi
       cmp       edi,40
       jge       short M00_L03
M00_L02:
       lea       edx,[rdi+rbx]
       inc       dword ptr [rsi+14]
       mov       rcx,[rsi+8]
       mov       eax,[rsi+10]
       mov       r8d,[rcx+8]
       cmp       r8d,eax
       ja        short M00_L00
       mov       rcx,rsi
       call      qword ptr [7FFF58977288]; System.Collections.Generic.List`1[[System.Int32, System.Private.CoreLib]].AddWithResize(Int32)
       jmp       short M00_L01
M00_L03:
       mov       eax,[rsi+10]
       mov       ecx,eax
       test      eax,eax
       je        short M00_L04
       mov       rax,[rsi+8]
       cmp       dword ptr [rax+8],0
       jbe       short M00_L05
       add       ecx,[rax+10]
       mov       eax,ecx
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M00_L04:
       call      qword ptr [7FFF58A94A20]
       int       3
M00_L05:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 148
```
```assembly
; System.Collections.Generic.List`1[[System.Int32, System.Private.CoreLib]].AddWithResize(Int32)
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       esi,edx
       mov       edi,[rbx+10]
       mov       ebp,edi
       lea       edx,[rbp+1]
       mov       r14,[rbx+8]
       cmp       dword ptr [r14+8],0
       jne       short M01_L01
       mov       ecx,4
M01_L00:
       mov       eax,7FFFFFC7
       cmp       ecx,7FFFFFC7
       cmova     ecx,eax
       cmp       ecx,edx
       cmovl     ecx,edx
       cmp       ecx,edi
       jge       short M01_L02
       mov       ecx,7
       mov       edx,0F
       call      qword ptr [7FFF58A158C0]
       int       3
M01_L01:
       mov       ecx,[r14+8]
       add       ecx,ecx
       jmp       short M01_L00
M01_L02:
       cmp       [r14+8],ecx
       je        short M01_L05
       test      ecx,ecx
       jg        short M01_L03
       mov       rcx,212241B4310
       mov       [rbx+8],rcx
       jmp       short M01_L05
M01_L03:
       mov       edx,ecx
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r15,rax
       test      edi,edi
       jle       short M01_L04
       mov       rcx,r14
       mov       r8d,edi
       mov       rdx,r15
       call      qword ptr [7FFF5869F588]; System.Array.Copy(System.Array, System.Array, Int32)
M01_L04:
       lea       rcx,[rbx+8]
       mov       rdx,r15
       call      CORINFO_HELP_ASSIGN_REF
M01_L05:
       lea       ecx,[rbp+1]
       mov       [rbx+10],ecx
       mov       rcx,[rbx+8]
       cmp       ebp,[rcx+8]
       jae       short M01_L06
       mov       edx,ebp
       mov       [rcx+rdx*4+10],esi
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M01_L06:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 206
```
```assembly
; System.Array.Copy(System.Array, System.Array, Int32)
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,38
       mov       rsi,rcx
       mov       rbx,rdx
       mov       edi,r8d
       test      rsi,rsi
       je        near ptr M02_L13
       test      rbx,rbx
       je        near ptr M02_L14
       mov       rcx,[rsi]
       cmp       rcx,[rbx]
       jne       near ptr M02_L14
       cmp       dword ptr [rcx+4],18
       jne       near ptr M02_L14
       cmp       edi,[rsi+8]
       ja        near ptr M02_L14
       cmp       edi,[rbx+8]
       ja        near ptr M02_L14
       mov       r8d,edi
       movzx     edx,word ptr [rcx]
       imul      r8,rdx
       lea       rdx,[rsi+10]
       add       rbx,10
       test      dword ptr [rcx],1000000
       jne       near ptr M02_L07
       mov       rcx,rbx
       mov       rax,rdx
       mov       r10,r8
       mov       r9,rcx
       sub       r9,rax
       cmp       r9,r10
       jb        near ptr M02_L11
       mov       r9,rax
       sub       r9,rcx
       cmp       r9,r10
       jb        near ptr M02_L11
       lea       r9,[rax+r10]
       lea       r11,[rcx+r10]
       cmp       r10,10
       jbe       near ptr M02_L06
       cmp       r10,40
       ja        short M02_L03
M02_L00:
       vmovups   xmm0,[rax]
       vmovups   [rcx],xmm0
       cmp       r10,20
       jbe       short M02_L01
       vmovups   xmm0,[rax+10]
       vmovups   [rcx+10],xmm0
       cmp       r10,30
       jbe       short M02_L01
       vmovups   xmm0,[rax+20]
       vmovups   [rcx+20],xmm0
M02_L01:
       vmovups   xmm0,[r9-10]
       vmovups   [r11-10],xmm0
M02_L02:
       vzeroupper
       add       rsp,38
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M02_L03:
       cmp       r10,800
       ja        near ptr M02_L12
       cmp       r10,100
       jae       near ptr M02_L10
M02_L04:
       mov       rdx,r10
       shr       rdx,6
M02_L05:
       vmovdqu32 zmm0,[rax]
       vmovdqu32 [rcx],zmm0
       add       rcx,40
       add       rax,40
       dec       rdx
       jne       short M02_L05
       and       r10,3F
       cmp       r10,10
       ja        near ptr M02_L00
       jmp       short M02_L01
M02_L06:
       test      r8b,18
       je        short M02_L08
       mov       r8,[rdx]
       mov       [rbx],r8
       mov       rdx,[r9-8]
       mov       [r11-8],rdx
       jmp       short M02_L02
M02_L07:
       mov       rcx,rbx
       vzeroupper
       add       rsp,38
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       jmp       qword ptr [7FFF586957A0]; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
M02_L08:
       test      r8b,4
       je        short M02_L09
       mov       edx,[rdx]
       mov       [rbx],edx
       mov       ecx,[r9-4]
       mov       [r11-4],ecx
       jmp       near ptr M02_L02
M02_L09:
       test      r8,r8
       je        near ptr M02_L02
       movzx     edx,byte ptr [rdx]
       mov       [rbx],dl
       test      r8b,2
       je        near ptr M02_L02
       movsx     r9,word ptr [r9-2]
       mov       [r11-2],r9w
       jmp       near ptr M02_L02
M02_L10:
       mov       rax,rbx
       and       rax,3F
       mov       r10,rax
       neg       r10
       add       r10,40
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rbx],zmm0
       lea       rax,[rdx+r10]
       lea       rcx,[rbx+r10]
       sub       r8,r10
       mov       r10,r8
       jmp       near ptr M02_L04
M02_L11:
       cmp       rbx,rdx
       je        near ptr M02_L02
M02_L12:
       mov       rcx,rbx
       vzeroupper
       add       rsp,38
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       jmp       qword ptr [7FFF586966E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
M02_L13:
       xor       ebp,ebp
       jmp       short M02_L15
M02_L14:
       mov       rcx,rsi
       xor       edx,edx
       call      qword ptr [7FFF58A962C8]; System.Array.GetLowerBound(Int32)
       mov       ebp,eax
M02_L15:
       test      rbx,rbx
       jne       short M02_L16
       xor       r9d,r9d
       jmp       short M02_L17
M02_L16:
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFF58A962C8]; System.Array.GetLowerBound(Int32)
       mov       r9d,eax
M02_L17:
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       edx,ebp
       mov       r8,rbx
       call      qword ptr [7FFF58A96298]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M02_L02
; Total bytes of code 557
```
```assembly
; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       sub       rsp,28
       cmp       r8,4000
       jbe       short M03_L00
       lea       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       add       rsp,28
       jmp       qword ptr [rax]
M03_L00:
       call      qword ptr [7FFFB654A630]
       mov       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       cmp       dword ptr [rax],0
       jne       short M03_L02
M03_L01:
       add       rsp,28
       ret
M03_L02:
       call      qword ptr [7FFFB6539040]; CORINFO_HELP_POLL_GC
       jmp       short M03_L01
; Total bytes of code 58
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
; System.Array.GetLowerBound(Int32)
       push      rbx
       sub       rsp,20
       mov       rax,[rcx]
       mov       eax,[rax+4]
       add       eax,0FFFFFFE8
       shr       eax,3
       mov       r8d,eax
       or        r8d,edx
       je        short M05_L00
       cmp       edx,eax
       jae       short M05_L01
       add       eax,edx
       cdqe
       mov       eax,[rcx+rax*4+10]
       add       rsp,20
       pop       rbx
       ret
M05_L00:
       xor       eax,eax
       add       rsp,20
       pop       rbx
       ret
M05_L01:
       call      qword ptr [7FFFB6543668]
       mov       rbx,rax
       call      qword ptr [7FFFB654E8F8]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFFB654D088]
       mov       rcx,rbx
       call      qword ptr [7FFFB6538FC0]; CORINFO_HELP_THROW
       int       3
; Total bytes of code 88
```
```assembly
; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       edi,edx
       mov       rsi,r8
       mov       ebp,r9d
       test      rbx,rbx
       je        near ptr M06_L09
       test      rsi,rsi
       je        near ptr M06_L08
       mov       rcx,[rbx]
       cmp       rcx,[rsi]
       je        short M06_L00
       mov       rcx,[rbx]
       mov       ecx,[rcx+4]
       add       ecx,0FFFFFFE8
       shr       ecx,3
       mov       edx,1
       test      ecx,ecx
       cmove     ecx,edx
       mov       rdx,[rsi]
       mov       edx,[rdx+4]
       add       edx,0FFFFFFE8
       shr       edx,3
       mov       eax,1
       test      edx,edx
       cmove     edx,eax
       cmp       ecx,edx
       jne       near ptr M06_L10
M06_L00:
       mov       r14d,[rsp+70]
       test      r14d,r14d
       jl        near ptr M06_L11
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFFB654A390]; Precode of System.Array.GetLowerBound(Int32)
       cmp       edi,eax
       jl        near ptr M06_L07
       sub       edi,eax
       js        near ptr M06_L12
       lea       ecx,[rdi+r14]
       cmp       ecx,[rbx+8]
       ja        near ptr M06_L12
       mov       rcx,rsi
       xor       edx,edx
       call      qword ptr [7FFFB654A390]; Precode of System.Array.GetLowerBound(Int32)
       cmp       ebp,eax
       jl        near ptr M06_L06
       sub       ebp,eax
       js        near ptr M06_L13
       lea       ecx,[r14+rbp]
       cmp       ecx,[rsi+8]
       ja        near ptr M06_L13
       mov       rcx,[rbx]
       cmp       rcx,[rsi]
       je        short M06_L01
       mov       rcx,rbx
       mov       rdx,rsi
       call      qword ptr [7FFFB654A2B0]
       test      eax,eax
       je        short M06_L01
       cmp       byte ptr [rsp+78],0
       jne       near ptr M06_L16
       mov       [rsp+70],r14d
       mov       [rsp+78],eax
       mov       rcx,rbx
       mov       edx,edi
       mov       r8,rsi
       mov       r9d,ebp
       lea       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       jmp       qword ptr [rax]
M06_L01:
       mov       rcx,[rbx]
       movzx     edx,word ptr [rcx]
       mov       r8d,r14d
       imul      r8,rdx
       lea       rax,[rbx+8]
       mov       r10,[rbx]
       mov       r10d,[r10+4]
       add       r10,0FFFFFFFFFFFFFFF0
       add       rax,r10
       mov       r10d,edi
       imul      r10,rdx
       add       r10,rax
       lea       rax,[rsi+8]
       mov       r9,[rsi]
       mov       r9d,[r9+4]
       add       r9,0FFFFFFFFFFFFFFF0
       add       rax,r9
       mov       r9d,ebp
       imul      rdx,r9
       add       rdx,rax
       test      dword ptr [rcx],1000000
       jne       short M06_L04
       mov       rcx,rdx
       mov       rdx,r10
       call      qword ptr [7FFFB654D930]; Precode of System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M06_L02:
       mov       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       cmp       dword ptr [rax],0
       jne       near ptr M06_L15
M06_L03:
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M06_L04:
       cmp       r8,4000
       jbe       short M06_L05
       mov       rcx,rdx
       mov       rdx,r10
       lea       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       jmp       qword ptr [rax]
M06_L05:
       mov       rcx,rdx
       mov       rdx,r10
       call      qword ptr [7FFFB654A630]
       mov       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       cmp       dword ptr [rax],0
       je        short M06_L02
       jmp       near ptr M06_L14
M06_L06:
       mov       r8,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       r8,[r8]
       mov       ecx,ebp
       mov       edx,eax
       call      qword ptr [7FFFB6561928]
       int       3
M06_L07:
       mov       r8,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       r8,[r8]
       mov       ecx,edi
       mov       edx,eax
       call      qword ptr [7FFFB6561928]
       int       3
M06_L08:
       mov       rcx,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rcx,[rcx]
       call      qword ptr [7FFFB654C210]
       int       3
M06_L09:
       mov       rcx,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rcx,[rcx]
       call      qword ptr [7FFFB654C210]
       int       3
M06_L10:
       call      qword ptr [7FFFB6543788]
       mov       rbx,rax
       call      qword ptr [7FFFB654ED60]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFFB654D7C0]
       mov       rcx,rbx
       call      qword ptr [7FFFB6538FC0]; CORINFO_HELP_THROW
       int       3
M06_L11:
       mov       rdx,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rdx,[rdx]
       mov       ecx,r14d
       call      qword ptr [7FFFB6561910]
       int       3
M06_L12:
       call      qword ptr [7FFFB6543550]
       mov       rdi,rax
       call      qword ptr [7FFFB654DC18]
       mov       rdx,rax
       mov       r8,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       r8,[r8]
       mov       rcx,rdi
       call      qword ptr [7FFFB654C1C0]
       mov       rcx,rdi
       call      qword ptr [7FFFB6538FC0]; CORINFO_HELP_THROW
       int       3
M06_L13:
       call      qword ptr [7FFFB6543550]
       mov       rbp,rax
       call      qword ptr [7FFFB654DC10]
       mov       rdx,rax
       mov       r8,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       r8,[r8]
       mov       rcx,rbp
       call      qword ptr [7FFFB654C1C0]
       mov       rcx,rbp
       call      qword ptr [7FFFB6538FC0]; CORINFO_HELP_THROW
       int       3
M06_L14:
       call      qword ptr [7FFFB6539040]; CORINFO_HELP_POLL_GC
       jmp       near ptr M06_L02
M06_L15:
       call      qword ptr [7FFFB6539040]; CORINFO_HELP_POLL_GC
       jmp       near ptr M06_L03
M06_L16:
       call      qword ptr [7FFFB6543578]
       mov       rbx,rax
       call      qword ptr [7FFFB654E6E0]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFFB654C240]
       mov       rcx,rbx
       call      qword ptr [7FFFB6538FC0]; CORINFO_HELP_THROW
       int       3
; Total bytes of code 734
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.Sum64_ForIndexer_InlineList()
;         ref readonly var list = ref _filledList64;
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         int sum = 0;
;         ^^^^^^^^^^^^
;         for (int i = 0; i < list.Count; i++)
;              ^^^^^^^^^
;             sum += list[i];
;             ^^^^^^^^^^^^^^^
;         return sum;
;         ^^^^^^^^^^^
       sub       rsp,28
       add       rcx,38
       xor       eax,eax
       xor       edx,edx
       mov       r8d,[rcx+100]
       test      r8d,r8d
       jle       short M00_L01
       nop       dword ptr [rax+rax]
M00_L00:
       cmp       edx,r8d
       jae       short M00_L02
       mov       r10d,edx
       add       eax,[rcx+r10*4]
       inc       edx
       cmp       edx,r8d
       jl        short M00_L00
M00_L01:
       add       rsp,28
       ret
M00_L02:
       call      qword ptr [7FFF58A94330]
       int       3
; Total bytes of code 63
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.Sum64_ForIndexer_InlineListView()
;         var view = _filledList64.AsView();
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         int sum = 0;
;         ^^^^^^^^^^^^
;         for (int i = 0; i < view.Count; i++)
;              ^^^^^^^^^
;             sum += view[i];
;             ^^^^^^^^^^^^^^^
;         return sum;
;         ^^^^^^^^^^^
       sub       rsp,28
       add       rcx,38
       cmp       [rcx],cl
       lea       rax,[rcx+100]
       test      rax,rax
       je        short M00_L02
       mov       edx,[rax]
       cmp       edx,40
       ja        short M00_L03
       xor       r8d,r8d
       xor       r10d,r10d
       cmp       dword ptr [rax],0
       jle       short M00_L01
M00_L00:
       mov       r9d,edx
       cmp       r10d,r9d
       jae       short M00_L04
       mov       r9d,r10d
       add       r8d,[rcx+r9*4]
       inc       r10d
       cmp       r10d,[rax]
       jl        short M00_L00
M00_L01:
       mov       eax,r8d
       add       rsp,28
       ret
M00_L02:
       call      qword ptr [7FFF58A844B0]
       int       3
M00_L03:
       call      qword ptr [7FFF58A844C8]
       int       3
M00_L04:
       call      qword ptr [7FFF58A84558]
       int       3
; Total bytes of code 92
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.Pass_ByValue_Cap64()
;     public int Pass_ByValue_Cap64() => ReadEdgesByValue(_filledList64);
;                                        ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       sub       rsp,128
       lea       rdx,[rcx+38]
       lea       rcx,[rsp+20]
       mov       r8d,104
       call      System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       lea       rcx,[rsp+20]
       call      qword ptr [7FFF58A642D0]; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.ReadEdgesByValue(SharpFFI.Primitives.Collections.InlineList`2<Int32,SharpFFI.Primitives.Collections.InlineBuffer64`1<Int32>>)
       nop
       add       rsp,128
       ret
; Total bytes of code 47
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
; Total bytes of code 311
```
```assembly
; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.ReadEdgesByValue(SharpFFI.Primitives.Collections.InlineList`2<Int32,SharpFFI.Primitives.Collections.InlineBuffer64`1<Int32>>)
;         => list[0] + list[list.Count - 1];
;            ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       sub       rsp,28
       mov       eax,[rcx+100]
       test      eax,eax
       je        short M02_L00
       mov       edx,[rcx]
       lea       r8d,[rax-1]
       cmp       r8d,eax
       jae       short M02_L00
       mov       eax,r8d
       add       edx,[rcx+rax*4]
       mov       eax,edx
       add       rsp,28
       ret
M02_L00:
       call      qword ptr [7FFF58A64348]
       int       3
; Total bytes of code 45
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
; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.Pass_ByIn_Cap64()
;     public int Pass_ByIn_Cap64() => ReadEdgesByIn(in _filledList64);
;                                     ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       cmp       [rcx],cl
       add       rcx,38
       jmp       qword ptr [7FFF58A842D0]; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.ReadEdgesByIn(SharpFFI.Primitives.Collections.InlineList`2<Int32,SharpFFI.Primitives.Collections.InlineBuffer64`1<Int32>> ByRef)
; Total bytes of code 12
```
```assembly
; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.ReadEdgesByIn(SharpFFI.Primitives.Collections.InlineList`2<Int32,SharpFFI.Primitives.Collections.InlineBuffer64`1<Int32>> ByRef)
;         => list[0] + list[list.Count - 1];
;            ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       sub       rsp,28
       mov       eax,[rcx+100]
       test      eax,eax
       je        short M01_L00
       mov       edx,[rcx]
       lea       r8d,[rax-1]
       cmp       r8d,eax
       jae       short M01_L00
       mov       eax,r8d
       add       edx,[rcx+rax*4]
       mov       eax,edx
       add       rsp,28
       ret
M01_L00:
       call      qword ptr [7FFF58A84348]
       int       3
; Total bytes of code 45
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.Pass_ByView_Cap64()
;     public int Pass_ByView_Cap64() => ReadEdgesByView(_filledList64.AsView());
;                                       ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       sub       rsp,38
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rsp+20],xmm4
       xor       eax,eax
       mov       [rsp+30],rax
       add       rcx,38
       cmp       [rcx],cl
       lea       rax,[rcx+100]
       test      rax,rax
       je        short M00_L00
       cmp       dword ptr [rax],40
       ja        short M00_L01
       mov       [rsp+20],rcx
       mov       dword ptr [rsp+28],40
       mov       [rsp+30],rax
       lea       rcx,[rsp+20]
       call      qword ptr [7FFF58A843D8]; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.ReadEdgesByView(SharpFFI.Primitives.Collections.InlineListView`1<Int32>)
       nop
       add       rsp,38
       ret
M00_L00:
       call      qword ptr [7FFF58A844B0]
       int       3
M00_L01:
       call      qword ptr [7FFF58A844C8]
       int       3
; Total bytes of code 93
```
```assembly
; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.ReadEdgesByView(SharpFFI.Primitives.Collections.InlineListView`1<Int32>)
;         => view[0] + view[view.Count - 1];
;            ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       sub       rsp,28
       mov       rax,[rcx+10]
       mov       eax,[rax]
       mov       edx,eax
       mov       r8d,[rcx+8]
       mov       rcx,[rcx]
       cmp       edx,r8d
       ja        short M01_L00
       test      edx,edx
       je        short M01_L01
       mov       edx,[rcx]
       lea       r8d,[rax-1]
       cmp       r8d,eax
       jae       short M01_L01
       mov       eax,r8d
       add       edx,[rcx+rax*4]
       mov       eax,edx
       add       rsp,28
       ret
M01_L00:
       call      qword ptr [7FFF58A844C8]
       int       3
M01_L01:
       call      qword ptr [7FFF58A84588]
       int       3
; Total bytes of code 66
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.InsertAt0_NoOverlap_InlineList()
;         _workList64.Insert(0, _externalSlice8);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         int result = _workList64[0] + _workList64.Count;
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         return result;
;         ^^^^^^^^^^^^^^
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,30
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,rcx
       lea       rsi,[rbx+13C]
       mov       rdi,rsi
       mov       r8,[rbx+8]
       test      r8,r8
       je        near ptr M00_L04
       lea       rbp,[r8+10]
       mov       r14d,[r8+8]
M00_L00:
       test      r14d,r14d
       je        short M00_L03
       mov       r15d,r14d
       mov       r13d,[rdi+100]
       mov       r8d,r13d
       lea       rcx,[r15+r8]
       cmp       rcx,40
       jg        near ptr M00_L05
       mov       ecx,r13d
       test      ecx,ecx
       je        short M00_L01
       mov       rdx,rdi
       sub       rdx,rbp
       mov       eax,r14d
       shl       rax,2
       cmp       rdx,rax
       jb        near ptr M00_L06
       movsxd    rcx,ecx
       shl       rcx,2
       neg       rcx
       cmp       rcx,rdx
       jb        short M00_L06
M00_L01:
       test      r13d,r13d
       jle       short M00_L02
       lea       rcx,[rdi+r15*4]
       shl       r8,2
       mov       rdx,rdi
       call      qword ptr [7FFF58695818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M00_L02:
       lea       r8,[r15*4]
       mov       rcx,rdi
       mov       rdx,rbp
       call      qword ptr [7FFF58695818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       add       [rdi+100],r14d
M00_L03:
       mov       rax,rsi
       mov       ecx,[rax+100]
       test      ecx,ecx
       je        short M00_L07
       mov       eax,[rax]
       add       eax,[rbx+23C]
       cmp       ecx,8
       jb        short M00_L07
       add       ecx,0FFFFFFF8
       mov       [rsi+100],ecx
       add       rsp,30
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M00_L04:
       xor       ebp,ebp
       xor       r14d,r14d
       jmp       near ptr M00_L00
M00_L05:
       call      qword ptr [7FFF58A16D30]
       int       3
M00_L06:
       mov       [rsp+20],rbp
       mov       [rsp+28],r14d
       lea       r8,[rsp+20]
       mov       rcx,rdi
       xor       edx,edx
       call      qword ptr [7FFF58A943F0]
       jmp       short M00_L03
M00_L07:
       call      qword ptr [7FFF58A94420]
       int       3
; Total bytes of code 282
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jae       short M01_L02
M01_L00:
       cmp       rcx,rdx
       je        near ptr M01_L13
M01_L01:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFF586966E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
M01_L02:
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        short M01_L00
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       jbe       short M01_L07
       cmp       r8,40
       ja        near ptr M01_L10
M01_L03:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       ja        short M01_L06
M01_L04:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
M01_L05:
       vzeroupper
       ret
M01_L06:
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       jbe       short M01_L04
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       short M01_L04
M01_L07:
       test      r8b,18
       je        short M01_L08
       mov       rdx,[rdx]
       mov       [rcx],rdx
       mov       rcx,[rax-8]
       mov       [r10-8],rcx
       jmp       short M01_L05
M01_L08:
       test      r8b,4
       je        short M01_L09
       mov       edx,[rdx]
       mov       [rcx],edx
       mov       ecx,[rax-4]
       mov       [r10-4],ecx
       jmp       short M01_L05
M01_L09:
       test      r8,r8
       je        short M01_L05
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M01_L05
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       short M01_L05
M01_L10:
       cmp       r8,800
       ja        near ptr M01_L01
       cmp       r8,100
       jb        short M01_L11
       mov       r9,rcx
       and       r9,3F
       neg       r9
       add       r9,40
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rdx,r9
       add       rcx,r9
       sub       r8,r9
M01_L11:
       mov       r9,r8
       shr       r9,6
M01_L12:
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M01_L12
       and       r8,3F
       cmp       r8,10
       ja        near ptr M01_L03
       jmp       near ptr M01_L04
M01_L13:
       cmp       [rdx],dl
       jmp       near ptr M01_L05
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
       lea       rax,[M02_L00]
       mov       [rbp-60],rax
       lea       rax,[rbp-80]
       mov       [r14+8],rax
       mov       byte ptr [r14+4],0
       mov       rax,7FFFB8329FD0
       call      rax
M02_L00:
       mov       byte ptr [r14+4],1
       cmp       dword ptr [7FFFB85D3A90],0
       je        short M02_L01
       call      qword ptr [7FFFB85C2648]; CORINFO_HELP_STOP_FOR_GC
M02_L01:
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
; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.InsertAt0_Overlap_InlineList()
;         _workList64.Insert(0, _workList64.Slice(16, 8));
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         int result = _workList64[0] + _workList64.Count;
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         return result;
;         ^^^^^^^^^^^^^^
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,30
       xor       eax,eax
       mov       [rsp+20],rax
       mov       [rsp+28],rax
       mov       rbx,rcx
       cmp       [rbx],bl
       lea       rsi,[rbx+13C]
       mov       rdi,rsi
       mov       ebp,[rdi+100]
       cmp       ebp,18
       jb        near ptr M00_L05
       lea       r14,[rdi+40]
       mov       r8d,ebp
       add       r8,8
       cmp       r8,40
       jg        short M00_L02
       mov       r8d,ebp
       test      r8d,r8d
       je        short M00_L03
       mov       rcx,rdi
       sub       rcx,r14
       cmp       rcx,20
       jb        short M00_L00
       movsxd    r8,r8d
       shl       r8,2
       neg       r8
       cmp       r8,rcx
       jae       short M00_L03
M00_L00:
       mov       [rsp+20],r14
       mov       dword ptr [rsp+28],8
       lea       r8,[rsp+20]
       mov       rcx,rdi
       xor       edx,edx
       call      qword ptr [7FFF58A84540]; SharpFFI.Primitives.Collections.InlineList`2[[System.Int32, System.Private.CoreLib],[SharpFFI.Primitives.Collections.InlineBuffer64`1[[System.Int32, System.Private.CoreLib]], SharpFFI.Primitives]].InsertOverlapping(Int32, System.ReadOnlySpan`1<Int32>)
M00_L01:
       mov       rax,rsi
       mov       ecx,[rax+100]
       test      ecx,ecx
       je        short M00_L05
       mov       eax,[rax]
       add       eax,[rbx+23C]
       cmp       ecx,8
       jb        short M00_L05
       add       ecx,0FFFFFFF8
       mov       [rsi+100],ecx
       add       rsp,30
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M00_L02:
       call      qword ptr [7FFF58A06D30]
       int       3
M00_L03:
       test      ebp,ebp
       jle       short M00_L04
       lea       rcx,[rdi+20]
       mov       r8d,ebp
       shl       r8,2
       mov       rdx,rdi
       call      qword ptr [7FFF58685818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M00_L04:
       vmovdqu   ymm0,ymmword ptr [r14]
       vmovdqu   ymmword ptr [rdi],ymm0
       add       dword ptr [rdi+100],8
       jmp       short M00_L01
M00_L05:
       call      qword ptr [7FFF58A84390]
       int       3
; Total bytes of code 235
```
```assembly
; SharpFFI.Primitives.Collections.InlineList`2[[System.Int32, System.Private.CoreLib],[SharpFFI.Primitives.Collections.InlineBuffer64`1[[System.Int32, System.Private.CoreLib]], SharpFFI.Primitives]].InsertOverlapping(Int32, System.ReadOnlySpan`1<Int32>)
;         var temp = new InlineList<TItem, TBuffer>(items);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         InsertNoOverlap(index, temp.AsReadOnlySpan());
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,130
       xor       eax,eax
       mov       [rsp+28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu32 [rsp+30],zmm4
       vmovdqu32 [rsp+70],zmm4
       vmovdqu32 [rsp+0B0],zmm4
       vmovdqu32 [rsp+0F0],zmm4
       mov       rbx,rcx
       mov       esi,edx
       mov       rdx,[r8]
       mov       r8d,[r8+8]
       cmp       r8d,40
       jg        short M01_L01
       mov       [rsp+128],r8d
       shl       r8,2
       lea       rcx,[rsp+28]
       call      qword ptr [7FFF58685818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       edi,[rsp+128]
       mov       r8d,[rbx+100]
       sub       r8d,esi
       test      r8d,r8d
       jle       short M01_L00
       mov       ecx,esi
       lea       rdx,[rbx+rcx*4]
       lea       ecx,[rsi+rdi]
       lea       rcx,[rbx+rcx*4]
       mov       r8d,r8d
       shl       r8,2
       call      qword ptr [7FFF58685818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M01_L00:
       mov       r8d,esi
       lea       rcx,[rbx+r8*4]
       mov       r8d,edi
       shl       r8,2
       lea       rdx,[rsp+28]
       call      qword ptr [7FFF58685818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       add       [rbx+100],edi
       add       rsp,130
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M01_L01:
       call      qword ptr [7FFF58A06D30]
       int       3
; Total bytes of code 203
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        short M02_L03
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        short M02_L03
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       jbe       short M02_L06
       cmp       r8,40
       ja        near ptr M02_L09
M02_L00:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       ja        short M02_L05
M02_L01:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
M02_L02:
       vzeroupper
       ret
M02_L03:
       cmp       rcx,rdx
       je        near ptr M02_L12
M02_L04:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFF586866E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
M02_L05:
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       jbe       short M02_L01
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       short M02_L01
M02_L06:
       test      r8b,18
       je        short M02_L07
       mov       rdx,[rdx]
       mov       [rcx],rdx
       mov       rcx,[rax-8]
       mov       [r10-8],rcx
       jmp       short M02_L02
M02_L07:
       test      r8b,4
       je        short M02_L08
       mov       edx,[rdx]
       mov       [rcx],edx
       mov       ecx,[rax-4]
       mov       [r10-4],ecx
       jmp       short M02_L02
M02_L08:
       test      r8,r8
       je        short M02_L02
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M02_L02
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       short M02_L02
M02_L09:
       cmp       r8,800
       ja        short M02_L04
       cmp       r8,100
       jb        short M02_L10
       mov       r9,rcx
       and       r9,3F
       neg       r9
       add       r9,40
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rdx,r9
       add       rcx,r9
       sub       r8,r9
M02_L10:
       mov       r9,r8
       shr       r9,6
M02_L11:
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M02_L11
       and       r8,3F
       cmp       r8,10
       ja        near ptr M02_L00
       jmp       near ptr M02_L01
M02_L12:
       cmp       [rdx],dl
       jmp       near ptr M02_L02
; Total bytes of code 305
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
       lea       rax,[M03_L00]
       mov       [rbp-60],rax
       lea       rax,[rbp-80]
       mov       [r14+8],rax
       mov       byte ptr [r14+4],0
       mov       rax,7FFFB8329FD0
       call      rax
M03_L00:
       mov       byte ptr [r14+4],1
       cmp       dword ptr [7FFFB85D3A90],0
       je        short M03_L01
       call      qword ptr [7FFFB85C2648]; CORINFO_HELP_STOP_FOR_GC
M03_L01:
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
; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.InsertAt0_Overlap_InlineListView()
;         var view = _workList64.AsView();
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         view.Insert(0, view.Slice(16, 8));
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         int result = view[0] + view.Count;
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         return result;
;         ^^^^^^^^^^^^^^
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,50
       xor       eax,eax
       mov       [rsp+28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+30],ymm4
       add       rcx,13C
       cmp       [rcx],cl
       lea       r9,[rcx+100]
       test      r9,r9
       je        near ptr M00_L01
       cmp       dword ptr [r9],40
       ja        near ptr M00_L05
       mov       [rsp+38],rcx
       mov       dword ptr [rsp+40],40
       mov       [rsp+48],r9
       mov       r9,[rsp+48]
       mov       ebx,[r9]
       mov       r9d,ebx
       mov       ecx,[rsp+40]
       cmp       r9d,ecx
       ja        near ptr M00_L05
       cmp       r9d,18
       jb        near ptr M00_L06
       mov       rsi,[rsp+38]
       mov       rdi,rsi
       add       rdi,40
       mov       r9d,ebx
       add       r9,8
       cmp       r9,rcx
       ja        near ptr M00_L02
       mov       r9,rsi
       lea       ecx,[rbx+8]
       test      ecx,ecx
       je        near ptr M00_L03
       mov       rdx,rdi
       sub       rdx,r9
       movsxd    r9,ecx
       shl       r9,2
       cmp       rdx,r9
       jae       short M00_L03
       mov       r9,rdx
       sar       r9,3F
       and       r9,3
       add       r9,rdx
       sar       r9,2
       mov       [rsp+28],rdi
       mov       dword ptr [rsp+30],8
       mov       [rsp+20],r9d
       lea       r9,[rsp+28]
       lea       rcx,[rsp+38]
       mov       edx,ebx
       xor       r8d,r8d
       call      qword ptr [7FFF58A647F8]; SharpFFI.Primitives.Collections.InlineListView`1[[System.Int32, System.Private.CoreLib]].InsertOverlapping(Int32, Int32, System.ReadOnlySpan`1<Int32>, Int32)
M00_L00:
       mov       rax,[rsp+48]
       mov       ecx,[rax]
       mov       edx,ecx
       cmp       edx,[rsp+40]
       ja        short M00_L05
       test      edx,edx
       je        short M00_L06
       mov       rdx,[rsp+38]
       mov       r8d,ecx
       add       r8d,[rdx]
       cmp       ecx,8
       jb        short M00_L06
       add       ecx,0FFFFFFF8
       mov       [rax],ecx
       mov       eax,r8d
       add       rsp,50
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M00_L01:
       call      qword ptr [7FFF58A64510]
       int       3
M00_L02:
       call      qword ptr [7FFF58A64828]
       int       3
M00_L03:
       test      ebx,ebx
       jle       short M00_L04
       mov       rdx,rsi
       lea       rcx,[rsi+20]
       mov       r8d,ebx
       shl       r8,2
       call      qword ptr [7FFF58665818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M00_L04:
       mov       rax,[rsp+38]
       vmovdqu   ymm0,ymmword ptr [rdi]
       vmovdqu   ymmword ptr [rax],ymm0
       mov       rax,[rsp+48]
       add       ebx,8
       mov       [rax],ebx
       jmp       short M00_L00
M00_L05:
       call      qword ptr [7FFF58A64528]
       int       3
M00_L06:
       call      qword ptr [7FFF58A645B8]
       int       3
; Total bytes of code 356
```
```assembly
; SharpFFI.Primitives.Collections.InlineListView`1[[System.Int32, System.Private.CoreLib]].InsertOverlapping(Int32, Int32, System.ReadOnlySpan`1<Int32>, Int32)
;         var length = items.Length;
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^
;         if (offset < 0 || offset + length > count)
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             var rented = ArrayPool<TItem>.Shared.Rent(length);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;                 items.CopyTo(rented);
;                 ^^^^^^^^^^^^^^^^^^^^^
;                 InsertNoOverlap(count, index, rented.AsSpan(0, length));
;                 ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         var moveCount = count - index;
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         if (moveCount > 0)
;         ^^^^^^^^^^^^^^^^^^
;             SpanBuffer.AsSpan(_items, index, moveCount).CopyTo(SpanBuffer.AsSpan(_items, index + length, moveCount));
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         var destination = SpanBuffer.AsSpan(_items, index, length);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         if (offset + length <= index)
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             SpanBuffer.AsReadOnlySpan(_items, offset, length).CopyTo(destination);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         else if (offset >= index)
;              ^^^^^^^^^^^^^^^^^^^^
;             SpanBuffer.AsReadOnlySpan(_items, offset + length, length).CopyTo(destination);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             var leftLength = index - offset;
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             var rightLength = length - leftLength;
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             SpanBuffer.AsReadOnlySpan(_items, offset, leftLength).CopyTo(destination[..leftLength]);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             SpanBuffer.AsReadOnlySpan(_items, index + length, rightLength).CopyTo(destination[leftLength..]);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         _count = count + length;
;         ^^^^^^^^^^^^^^^^^^^^^^^^
;                 ArrayPool<TItem>.Shared.Return(rented, clearArray: RuntimeHelpers.IsReferenceOrContainsReferences<TItem>());
;                 ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             }
;             ^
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
       vxorps    xmm4,xmm4,xmm4
       vmovdqu32 [rbp-90],zmm4
       vmovdqa   xmmword ptr [rbp-50],xmm4
       mov       rsi,rcx
       mov       edi,edx
       mov       ebx,r8d
       mov       r14d,[rbp+30]
       mov       r15,[r9]
       mov       r13d,[r9+8]
       test      r14d,r14d
       jl        near ptr M01_L03
       lea       r12d,[r14+r13]
       cmp       r12d,edi
       jg        near ptr M01_L03
       mov       r8d,edi
       sub       r8d,ebx
       test      r8d,r8d
       jle       short M01_L00
       mov       rcx,[rsi]
       mov       rdx,rcx
       mov       eax,ebx
       lea       rdx,[rdx+rax*4]
       lea       eax,[rbx+r13]
       lea       rcx,[rcx+rax*4]
       mov       r8d,r8d
       shl       r8,2
       call      qword ptr [7FFF58665818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M01_L00:
       mov       r8,[rsi]
       mov       rcx,r8
       mov       edx,ebx
       lea       r15,[rcx+rdx*4]
       cmp       r12d,ebx
       jle       near ptr M01_L13
       cmp       r14d,ebx
       jl        near ptr M01_L14
       mov       ecx,r12d
       lea       rdx,[r8+rcx*4]
       mov       r8d,r13d
       shl       r8,2
       mov       rcx,r15
       call      qword ptr [7FFF58665818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M01_L01:
       mov       rcx,[rsi+10]
       add       r13d,edi
       mov       [rcx],r13d
M01_L02:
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
M01_L03:
       mov       rcx,offset MT_System.Buffers.ArrayPool<System.Int32>
       call      qword ptr [7FFF58665728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,1CA24001338
       mov       rcx,[rcx]
       mov       edx,r13d
       cmp       [rcx],ecx
       call      qword ptr [7FFF58A9B050]
       mov       [rbp-98],rax
       cmp       qword ptr [rbp-98],0
       jne       short M01_L04
       xor       ecx,ecx
       xor       r8d,r8d
       jmp       short M01_L05
M01_L04:
       mov       rax,[rbp-98]
       lea       rcx,[rax+10]
       mov       r8d,[rax+8]
M01_L05:
       cmp       r13d,r8d
       jg        near ptr M01_L11
       mov       r8d,r13d
       shl       r8,2
       mov       rdx,r15
       call      qword ptr [7FFF58665818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       cmp       qword ptr [rbp-98],0
       jne       short M01_L06
       test      r13d,r13d
       jne       short M01_L07
       xor       r14d,r14d
       xor       r15d,r15d
       jmp       short M01_L09
M01_L06:
       mov       rax,[rbp-98]
       cmp       [rax+8],r13d
       jge       short M01_L08
M01_L07:
       call      qword ptr [7FFF58837D50]
       int       3
M01_L08:
       lea       r14,[rax+10]
       mov       r15d,r13d
M01_L09:
       mov       [rbp-90],r14
       mov       [rbp-88],r15d
       lea       rdx,[rbp-90]
       lea       rcx,[rbp-50]
       call      qword ptr [7FFF58A645A0]; System.Span`1[[System.Int32, System.Private.CoreLib]].op_Implicit(System.Span`1<Int32>)
       mov       r14,[rbp-50]
       mov       r15d,[rbp-48]
       mov       r8d,edi
       sub       r8d,ebx
       test      r8d,r8d
       jle       short M01_L10
       mov       rcx,[rsi]
       mov       edx,ebx
       lea       rdx,[rcx+rdx*4]
       mov       rcx,[rsi]
       lea       eax,[rbx+r15]
       lea       rcx,[rcx+rax*4]
       shl       r8,2
       call      qword ptr [7FFF58665818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M01_L10:
       mov       r8,[rsi]
       mov       ecx,ebx
       lea       rcx,[r8+rcx*4]
       mov       r8d,r15d
       shl       r8,2
       mov       rdx,r14
       call      qword ptr [7FFF58665818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rcx,[rsi+10]
       add       r15d,edi
       mov       [rcx],r15d
       jmp       short M01_L12
M01_L11:
       call      qword ptr [7FFF58A66A48]
       int       3
M01_L12:
       mov       rcx,offset MT_System.Buffers.ArrayPool<System.Int32>
       call      qword ptr [7FFF58665728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,1CA24001338
       mov       rcx,[rcx]
       mov       rdx,[rbp-98]
       xor       r8d,r8d
       cmp       [rcx],ecx
       call      qword ptr [7FFF58A9B058]
       jmp       near ptr M01_L02
M01_L13:
       vmovdqu   xmm0,xmmword ptr [rsi]
       vmovdqu32 [rbp-90],xmm0
       lea       rdx,[rbp-90]
       lea       rcx,[rbp-80]
       call      qword ptr [7FFF58A645A0]; System.Span`1[[System.Int32, System.Private.CoreLib]].op_Implicit(System.Span`1<Int32>)
       mov       r8,[rbp-80]
       mov       ecx,r14d
       lea       rdx,[r8+rcx*4]
       mov       r8d,r13d
       shl       r8,2
       mov       rcx,r15
       call      qword ptr [7FFF58665818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L01
M01_L14:
       mov       r12d,ebx
       sub       r12d,r14d
       mov       eax,r13d
       sub       eax,r12d
       mov       [rbp-3C],eax
       vmovdqu   xmm0,xmmword ptr [rsi]
       vmovdqu32 [rbp-90],xmm0
       lea       rdx,[rbp-90]
       lea       rcx,[rbp-60]
       call      qword ptr [7FFF58A645A0]; System.Span`1[[System.Int32, System.Private.CoreLib]].op_Implicit(System.Span`1<Int32>)
       mov       r8,[rbp-60]
       mov       ecx,r14d
       lea       rdx,[r8+rcx*4]
       cmp       r12d,r13d
       ja        short M01_L15
       mov       r8d,r12d
       shl       r8,2
       mov       rcx,r15
       call      qword ptr [7FFF58665818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       vmovdqu   xmm0,xmmword ptr [rsi]
       vmovdqu32 [rbp-90],xmm0
       lea       rdx,[rbp-90]
       lea       rcx,[rbp-70]
       call      qword ptr [7FFF58A645A0]; System.Span`1[[System.Int32, System.Private.CoreLib]].op_Implicit(System.Span`1<Int32>)
       mov       r8,[rbp-70]
       add       ebx,r13d
       mov       ecx,ebx
       lea       rdx,[r8+rcx*4]
       mov       r8d,r12d
       lea       rcx,[r15+r8*4]
       mov       r8d,[rbp-3C]
       shl       r8,2
       call      qword ptr [7FFF58665818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L01
M01_L15:
       call      qword ptr [7FFF58837D50]
       int       3
       sub       rsp,28
       test      byte ptr [7FFF58A5BCD0],1
       jne       short M01_L16
       mov       rcx,offset MT_System.Buffers.ArrayPool<System.Int32>
       call      qword ptr [7FFF58665728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
M01_L16:
       mov       rcx,1CA24001338
       mov       rcx,[rcx]
       mov       rdx,[rbp-98]
       xor       r8d,r8d
       cmp       [rcx],ecx
       call      qword ptr [7FFF58A9B058]
       nop
       add       rsp,28
       ret
; Total bytes of code 819
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jae       short M02_L02
M02_L00:
       cmp       rcx,rdx
       je        near ptr M02_L13
M02_L01:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFF586666E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
M02_L02:
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        short M02_L00
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       jbe       short M02_L07
       cmp       r8,40
       ja        near ptr M02_L10
M02_L03:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       ja        short M02_L06
M02_L04:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
M02_L05:
       vzeroupper
       ret
M02_L06:
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       jbe       short M02_L04
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       short M02_L04
M02_L07:
       test      r8b,18
       je        short M02_L08
       mov       rdx,[rdx]
       mov       [rcx],rdx
       mov       rcx,[rax-8]
       mov       [r10-8],rcx
       jmp       short M02_L05
M02_L08:
       test      r8b,4
       je        short M02_L09
       mov       edx,[rdx]
       mov       [rcx],edx
       mov       ecx,[rax-4]
       mov       [r10-4],ecx
       jmp       short M02_L05
M02_L09:
       test      r8,r8
       je        short M02_L05
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M02_L05
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       short M02_L05
M02_L10:
       cmp       r8,800
       ja        near ptr M02_L01
       cmp       r8,100
       jb        short M02_L11
       mov       r9,rcx
       and       r9,3F
       neg       r9
       add       r9,40
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rdx,r9
       add       rcx,r9
       sub       r8,r9
M02_L11:
       mov       r9,r8
       shr       r9,6
M02_L12:
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M02_L12
       and       r8,3F
       cmp       r8,10
       ja        near ptr M02_L03
       jmp       near ptr M02_L04
M02_L13:
       cmp       [rdx],dl
       jmp       near ptr M02_L05
; Total bytes of code 309
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M03_L00
       ret
M03_L00:
       jmp       qword ptr [7FFF58665C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```
```assembly
; System.Span`1[[System.Int32, System.Private.CoreLib]].op_Implicit(System.Span`1<Int32>)
       mov       rax,[rdx]
       mov       edx,[rdx+8]
       mov       [rcx],rax
       mov       [rcx+8],edx
       mov       rax,rcx
       ret
; Total bytes of code 16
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
       mov       rax,7FFF586A3B98
       mov       [rbp-70],rax
       lea       rax,[M05_L00]
       mov       [rbp-60],rax
       lea       rax,[rbp-80]
       mov       [r14+8],rax
       mov       byte ptr [r14+4],0
       mov       rax,7FFFB8329FD0
       call      rax
M05_L00:
       mov       byte ptr [r14+4],1
       cmp       dword ptr [7FFFB85D3A90],0
       je        short M05_L01
       call      qword ptr [7FFFB85C2648]; CORINFO_HELP_STOP_FOR_GC
M05_L01:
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
; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.InsertAt0_OverlapTail_InlineListView_Pool()
;         _tailCount = 32;
;         ^^^^^^^^^^^^^^^^
;         var view = InlineListView.Create(_backingWithTailOverlap, ref _tailCount);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         view.Insert(0, _backingWithTailOverlap.AsSpan(32, 8));
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         return view[0] + _tailCount;
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,50
       xor       eax,eax
       mov       [rsp+28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+30],ymm4
       mov       rbx,rcx
       mov       dword ptr [rbx+34],20
       mov       rsi,[rbx+10]
       mov       r9,rsi
       test      r9,r9
       je        near ptr M00_L03
       lea       rcx,[r9+10]
       mov       r9d,[r9+8]
M00_L00:
       lea       rdx,[rbx+34]
       test      rdx,rdx
       je        near ptr M00_L04
       cmp       [rdx],r9d
       ja        near ptr M00_L11
       mov       [rsp+38],rcx
       mov       [rsp+40],r9d
       mov       [rsp+48],rdx
       test      rsi,rsi
       je        near ptr M00_L05
       cmp       dword ptr [rsi+8],28
       jl        near ptr M00_L05
       add       rsi,90
       mov       r9,[rsp+48]
       mov       edi,[r9]
       mov       r9d,[rsp+40]
       cmp       edi,r9d
       ja        near ptr M00_L11
       mov       ecx,edi
       add       rcx,8
       cmp       rcx,r9
       ja        near ptr M00_L06
       mov       r9,[rsp+38]
       lea       ecx,[rdi+8]
       test      ecx,ecx
       je        near ptr M00_L09
       mov       rdx,rsi
       sub       rdx,r9
       movsxd    r9,ecx
       shl       r9,2
       cmp       rdx,r9
       jae       near ptr M00_L07
M00_L01:
       test      dl,3
       jne       near ptr M00_L08
       mov       r9,rdx
       sar       r9,3F
       and       r9,3
       add       r9,rdx
       sar       r9,2
       mov       [rsp+28],rsi
       mov       dword ptr [rsp+30],8
       mov       [rsp+20],r9d
       lea       r9,[rsp+28]
       lea       rcx,[rsp+38]
       mov       edx,edi
       xor       r8d,r8d
       call      qword ptr [7FFF58A94618]; SharpFFI.Primitives.Collections.InlineListView`1[[System.Int32, System.Private.CoreLib]].InsertOverlapping(Int32, Int32, System.ReadOnlySpan`1<Int32>, Int32)
M00_L02:
       mov       rax,[rsp+48]
       mov       eax,[rax]
       cmp       eax,[rsp+40]
       ja        near ptr M00_L11
       test      eax,eax
       je        near ptr M00_L12
       mov       rax,[rsp+38]
       mov       eax,[rax]
       add       eax,[rbx+34]
       add       rsp,50
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M00_L03:
       xor       ecx,ecx
       xor       r9d,r9d
       jmp       near ptr M00_L00
M00_L04:
       call      qword ptr [7FFF58A944E0]
       int       3
M00_L05:
       call      qword ptr [7FFF58867D50]
       int       3
M00_L06:
       call      qword ptr [7FFF58A94660]
       int       3
M00_L07:
       cmp       rdx,0FFFFFFFFFFFFFFE0
       jbe       short M00_L09
       jmp       near ptr M00_L01
M00_L08:
       call      qword ptr [7FFF58A96E08]
       int       3
M00_L09:
       test      edi,edi
       jle       short M00_L10
       mov       rdx,[rsp+38]
       mov       rcx,[rsp+38]
       add       rcx,20
       mov       r8d,edi
       shl       r8,2
       call      qword ptr [7FFF58695818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M00_L10:
       mov       rax,[rsp+38]
       vmovdqu   ymm0,ymmword ptr [rsi]
       vmovdqu   ymmword ptr [rax],ymm0
       mov       rax,[rsp+48]
       add       edi,8
       mov       [rax],edi
       jmp       near ptr M00_L02
M00_L11:
       call      qword ptr [7FFF58A944F8]
       int       3
M00_L12:
       call      qword ptr [7FFF58A94648]
       int       3
; Total bytes of code 427
```
```assembly
; SharpFFI.Primitives.Collections.InlineListView`1[[System.Int32, System.Private.CoreLib]].InsertOverlapping(Int32, Int32, System.ReadOnlySpan`1<Int32>, Int32)
;         var length = items.Length;
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^
;         if (offset < 0 || offset + length > count)
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             var rented = ArrayPool<TItem>.Shared.Rent(length);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;                 items.CopyTo(rented);
;                 ^^^^^^^^^^^^^^^^^^^^^
;                 InsertNoOverlap(count, index, rented.AsSpan(0, length));
;                 ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         var moveCount = count - index;
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         if (moveCount > 0)
;         ^^^^^^^^^^^^^^^^^^
;             SpanBuffer.AsSpan(_items, index, moveCount).CopyTo(SpanBuffer.AsSpan(_items, index + length, moveCount));
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         var destination = SpanBuffer.AsSpan(_items, index, length);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         if (offset + length <= index)
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             SpanBuffer.AsReadOnlySpan(_items, offset, length).CopyTo(destination);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         else if (offset >= index)
;              ^^^^^^^^^^^^^^^^^^^^
;             SpanBuffer.AsReadOnlySpan(_items, offset + length, length).CopyTo(destination);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             var leftLength = index - offset;
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             var rightLength = length - leftLength;
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             SpanBuffer.AsReadOnlySpan(_items, offset, leftLength).CopyTo(destination[..leftLength]);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             SpanBuffer.AsReadOnlySpan(_items, index + length, rightLength).CopyTo(destination[leftLength..]);
;             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         _count = count + length;
;         ^^^^^^^^^^^^^^^^^^^^^^^^
;                 ArrayPool<TItem>.Shared.Return(rented, clearArray: RuntimeHelpers.IsReferenceOrContainsReferences<TItem>());
;                 ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;             }
;             ^
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0F8
       lea       rbp,[rsp+130]
       xor       eax,eax
       mov       [rbp-0C8],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu32 [rbp-0C0],zmm4
       vmovdqu32 [rbp-80],zmm4
       mov       rsi,rcx
       mov       edi,edx
       mov       ebx,r8d
       mov       r14d,[rbp+30]
       mov       r15,[r9]
       mov       r13d,[r9+8]
       mov       r12d,r13d
       test      r14d,r14d
       jl        short M01_L00
       lea       r8d,[r14+r12]
       cmp       r8d,edi
       jle       near ptr M01_L36
M01_L00:
       mov       rcx,15B73401328
       mov       r14,[rcx]
       mov       r13,r14
       mov       [rbp-84],r12d
       mov       rcx,15B734002B8
       mov       rdx,[rcx]
       mov       [rbp-0D8],rdx
       lea       ecx,[r12-1]
       or        ecx,0F
       xor       r8d,r8d
       lzcnt     r8d,ecx
       xor       r8d,1F
       add       r8d,0FFFFFFFD
       mov       [rbp-88],r8d
       mov       rcx,gs:[58]
       mov       rcx,[rcx+48]
       cmp       dword ptr [rcx+238],5
       jle       near ptr M01_L13
       mov       rcx,[rcx+240]
       mov       r10,[rcx+28]
       test      r10,r10
       je        near ptr M01_L13
M01_L01:
       mov       rcx,[r10+10]
       test      rcx,rcx
       je        near ptr M01_L16
       mov       r10d,[rcx+8]
       mov       r8d,[rbp-88]
       cmp       r10d,r8d
       jbe       near ptr M01_L17
       mov       r10d,r8d
       shl       r10,4
       mov       r9,[rcx+r10+10]
       test      r9,r9
       je        near ptr M01_L15
       xor       eax,eax
       mov       [rcx+r10+10],rax
       mov       rdx,[rbp-0D8]
       cmp       byte ptr [rdx+9D],0
       jne       near ptr M01_L14
M01_L02:
       mov       r14,r9
M01_L03:
       mov       [rbp-0D0],r14
       test      r14,r14
       je        near ptr M01_L07
       lea       rcx,[r14+10]
       mov       r8d,[r14+8]
M01_L04:
       cmp       r12d,r8d
       jg        near ptr M01_L10
       mov       r8d,r12d
       shl       r8,2
       mov       rdx,r15
       call      qword ptr [7FFF58695818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       test      r14,r14
       je        short M01_L08
       cmp       [r14+8],r12d
       jb        short M01_L09
       add       r14,10
M01_L05:
       mov       r8d,edi
       sub       r8d,ebx
       test      r8d,r8d
       jle       short M01_L06
       mov       rcx,[rsi]
       mov       rdx,rcx
       mov       eax,ebx
       lea       rdx,[rdx+rax*4]
       lea       eax,[rbx+r12]
       lea       rcx,[rcx+rax*4]
       mov       r8d,r8d
       shl       r8,2
       call      qword ptr [7FFF58695818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M01_L06:
       mov       r8,[rsi]
       mov       ecx,ebx
       lea       rcx,[r8+rcx*4]
       mov       r8d,r12d
       shl       r8,2
       mov       rdx,r14
       call      qword ptr [7FFF58695818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,[rsi+10]
       add       r12d,edi
       mov       [rax],r12d
       jmp       short M01_L11
M01_L07:
       xor       ecx,ecx
       xor       r8d,r8d
       jmp       short M01_L04
M01_L08:
       test      r12d,r12d
       jne       short M01_L09
       xor       r14d,r14d
       xor       r12d,r12d
       jmp       short M01_L05
M01_L09:
       call      qword ptr [7FFF58867D50]
       int       3
M01_L10:
       call      qword ptr [7FFF58A96BE0]
       int       3
M01_L11:
       call      M01_L43
       nop
M01_L12:
       add       rsp,0F8
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L13:
       mov       ecx,5
       call      qword ptr [7FFF58A96C88]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       mov       r10,rax
       jmp       near ptr M01_L01
M01_L14:
       mov       [rbp-0E0],r9
       mov       rcx,r9
       call      qword ptr [7FFF58A96D30]
       mov       r13d,eax
       mov       rax,[rbp-0E0]
       mov       edx,[rax+8]
       mov       [rbp-0A0],edx
       mov       rcx,r14
       call      qword ptr [7FFF58A96D30]
       mov       r9d,eax
       mov       r14d,[rbp-88]
       mov       [rsp+20],r14d
       mov       edx,r13d
       mov       r8d,[rbp-0A0]
       mov       rcx,[rbp-0D8]
       call      qword ptr [7FFF58A96F88]
       mov       r9,[rbp-0E0]
       jmp       near ptr M01_L02
M01_L15:
       mov       r8d,[rbp-88]
       jmp       short M01_L17
M01_L16:
       mov       r8d,[rbp-88]
M01_L17:
       mov       rcx,[r13+10]
       cmp       [rcx+8],r8d
       jbe       near ptr M01_L30
       mov       eax,r8d
       mov       rcx,[rcx+rax*8+10]
       test      rcx,rcx
       je        near ptr M01_L29
       mov       r14,[rcx+8]
       mov       rcx,offset MT_System.Threading.ProcessorIdCache
       call      qword ptr [7FFF58695740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       cmp       byte ptr [7FFF585DB0FC],0
       je        short M01_L18
       call      qword ptr [7FFF58A96CE8]
       mov       edx,eax
       mov       [rbp-0AC],edx
       jmp       short M01_L20
M01_L18:
       mov       ecx,6
       call      qword ptr [7FFF58A96D00]
       mov       eax,[rax+10]
       mov       [rbp-0B0],eax
       mov       ecx,6
       call      qword ptr [7FFF58A96D00]
       mov       edx,[rbp-0B0]
       lea       ecx,[rdx-1]
       mov       [rax+10],ecx
       movzx     eax,dx
       test      eax,eax
       jne       short M01_L19
       call      qword ptr [7FFF58A96D18]
       mov       edx,eax
       mov       [rbp-0AC],edx
       jmp       short M01_L20
M01_L19:
       sar       edx,10
       mov       [rbp-0AC],edx
M01_L20:
       mov       rcx,offset MT_System.Buffers.SharedArrayPoolStatics
       call      qword ptr [7FFF58695740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       eax,[rbp-0AC]
       xor       edx,edx
       div       dword ptr [7FFF585DB0F0]
       mov       eax,edx
       xor       edx,edx
       jmp       near ptr M01_L24
M01_L21:
       cmp       eax,[r14+8]
       jae       near ptr M01_L42
       mov       [rbp-0A4],eax
       mov       ecx,eax
       mov       r8,[r14+rcx*8+10]
       mov       [rbp-0F0],r8
       cmp       [r8],r8b
       xor       r10d,r10d
       mov       [rbp-0E8],r10
       mov       rcx,r8
       call      qword ptr [7FFF5897FA08]; System.Threading.Monitor.Enter(System.Object)
       mov       r8,[rbp-0F0]
       mov       rcx,[r8+8]
       mov       eax,[r8+10]
       dec       eax
       cmp       [rcx+8],eax
       jbe       short M01_L22
       mov       edx,eax
       mov       r10,[rcx+rdx*8+10]
       mov       [rbp-0E8],r10
       mov       r10d,eax
       xor       r9d,r9d
       mov       [rcx+r10*8+10],r9
       mov       [r8+10],eax
M01_L22:
       mov       rcx,r8
       call      qword ptr [7FFF58696820]; System.Threading.Monitor.Exit(System.Object)
       mov       rax,[rbp-0E8]
       test      rax,rax
       jne       short M01_L25
       mov       eax,[rbp-0A4]
       inc       eax
       mov       ecx,eax
       cmp       [r14+8],ecx
       jne       short M01_L23
       xor       ecx,ecx
M01_L23:
       mov       edx,[rbp-0A8]
       inc       edx
       mov       eax,ecx
M01_L24:
       mov       [rbp-0A8],edx
       cmp       [r14+8],edx
       jg        near ptr M01_L21
       jmp       short M01_L26
M01_L25:
       jmp       short M01_L27
M01_L26:
       xor       eax,eax
M01_L27:
       mov       r14,rax
       test      r14,r14
       je        short M01_L29
       mov       rax,[rbp-0D8]
       cmp       byte ptr [rax+9D],0
       je        short M01_L28
       mov       rcx,r14
       call      qword ptr [7FFF58A96D30]
       mov       [rbp-98],eax
       mov       edx,[r14+8]
       mov       [rbp-9C],edx
       mov       rcx,r13
       call      qword ptr [7FFF58A96D30]
       mov       r9d,eax
       mov       r13d,[rbp-88]
       mov       [rsp+20],r13d
       mov       edx,[rbp-98]
       mov       r8d,[rbp-9C]
       mov       rcx,[rbp-0D8]
       call      qword ptr [7FFF58A96F88]
       mov       r9,r14
       jmp       near ptr M01_L02
M01_L28:
       mov       r9,r14
       jmp       near ptr M01_L02
M01_L29:
       mov       ecx,10
       mov       r8d,[rbp-88]
       shlx      eax,ecx,r8d
       mov       [rbp-84],eax
       jmp       short M01_L32
M01_L30:
       test      r12d,r12d
       jne       short M01_L31
       mov       rcx,offset MT_System.Array+EmptyArray<System.Int32>
       call      qword ptr [7FFF58695728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       r8,15B73401350
       mov       r14,[r8]
       jmp       near ptr M01_L03
M01_L31:
       mov       ecx,r12d
       mov       rdx,15B241A1AF8
       call      qword ptr [7FFF5897C540]; System.ArgumentOutOfRangeException.ThrowIfNegative[[System.Int32, System.Private.CoreLib]](Int32, System.String)
M01_L32:
       mov       r14d,[rbp-84]
       cmp       r14d,200
       jge       short M01_L33
       movsxd    rdx,r14d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r14,rax
       jmp       short M01_L34
M01_L33:
       mov       ecx,r14d
       xor       edx,edx
       call      qword ptr [7FFF58A96F40]
       mov       r14,rax
M01_L34:
       mov       rax,[rbp-0D8]
       cmp       byte ptr [rax+9D],0
       je        near ptr M01_L35
       cmp       [r14],r14b
       mov       rcx,r14
       call      qword ptr [7FFF58A96D30]
       mov       [rbp-8C],eax
       mov       edx,[r14+8]
       mov       [rbp-90],edx
       mov       rcx,r13
       call      qword ptr [7FFF58A96D30]
       mov       r9d,eax
       mov       dword ptr [rsp+20],0FFFFFFFF
       mov       edx,[rbp-8C]
       mov       r8d,[rbp-90]
       mov       rcx,[rbp-0D8]
       call      qword ptr [7FFF58A96F88]
       mov       eax,[r14+8]
       mov       [rbp-94],eax
       mov       rcx,r13
       call      qword ptr [7FFF58A96D30]
       mov       r9d,eax
       mov       rcx,[r13+10]
       mov       edx,1
       mov       r8d,2
       mov       r13d,[rbp-88]
       cmp       [rcx+8],r13d
       cmovg     edx,r8d
       mov       dword ptr [rsp+20],0FFFFFFFF
       mov       [rsp+28],edx
       mov       rcx,[rbp-0D8]
       mov       edx,[rbp-8C]
       mov       r8d,[rbp-94]
       call      qword ptr [7FFF58A96FD0]
       mov       r9,r14
       jmp       near ptr M01_L02
M01_L35:
       mov       r9,r14
       jmp       near ptr M01_L02
M01_L36:
       mov       r8d,edi
       sub       r8d,ebx
       test      r8d,r8d
       jle       short M01_L37
       mov       rcx,[rsi]
       mov       edx,ebx
       lea       rdx,[rcx+rdx*4]
       mov       rcx,[rsi]
       lea       eax,[rbx+r13]
       lea       rcx,[rcx+rax*4]
       shl       r8,2
       call      qword ptr [7FFF58695818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M01_L37:
       mov       rdx,[rsi]
       mov       ecx,ebx
       lea       r12,[rdx+rcx*4]
       lea       edx,[r14+r13]
       cmp       edx,ebx
       jg        short M01_L38
       vmovdqu   xmm0,xmmword ptr [rsi]
       vmovdqu   xmmword ptr [rbp-0C8],xmm0
       lea       rdx,[rbp-0C8]
       lea       rcx,[rbp-80]
       call      qword ptr [7FFF58A943D8]; System.Span`1[[System.Int32, System.Private.CoreLib]].op_Implicit(System.Span`1<Int32>)
       mov       r8,[rbp-80]
       mov       ecx,r14d
       lea       rdx,[r8+rcx*4]
       mov       r8d,r13d
       shl       r8,2
       mov       rcx,r12
       call      qword ptr [7FFF58695818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L41
M01_L38:
       cmp       r14d,ebx
       jl        short M01_L39
       vmovdqu   xmm0,xmmword ptr [rsi]
       vmovdqu   xmmword ptr [rbp-0C8],xmm0
       lea       rdx,[rbp-0C8]
       lea       rcx,[rbp-70]
       call      qword ptr [7FFF58A943D8]; System.Span`1[[System.Int32, System.Private.CoreLib]].op_Implicit(System.Span`1<Int32>)
       mov       r8,[rbp-70]
       add       r14d,r13d
       mov       ecx,r14d
       lea       rdx,[r8+rcx*4]
       mov       r8d,r13d
       shl       r8,2
       mov       rcx,r12
       call      qword ptr [7FFF58695818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L41
M01_L39:
       mov       r15d,ebx
       sub       r15d,r14d
       mov       eax,r13d
       sub       eax,r15d
       mov       [rbp-3C],eax
       vmovdqu   xmm0,xmmword ptr [rsi]
       vmovdqu   xmmword ptr [rbp-0C8],xmm0
       lea       rdx,[rbp-0C8]
       lea       rcx,[rbp-50]
       call      qword ptr [7FFF58A943D8]; System.Span`1[[System.Int32, System.Private.CoreLib]].op_Implicit(System.Span`1<Int32>)
       mov       r8,[rbp-50]
       mov       ecx,r14d
       lea       rdx,[r8+rcx*4]
       cmp       r15d,r13d
       ja        short M01_L40
       mov       r8d,r15d
       shl       r8,2
       mov       rcx,r12
       call      qword ptr [7FFF58695818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       vmovdqu   xmm0,xmmword ptr [rsi]
       vmovdqu   xmmword ptr [rbp-0C8],xmm0
       lea       rdx,[rbp-0C8]
       lea       rcx,[rbp-60]
       call      qword ptr [7FFF58A943D8]; System.Span`1[[System.Int32, System.Private.CoreLib]].op_Implicit(System.Span`1<Int32>)
       mov       r8,[rbp-60]
       add       ebx,r13d
       mov       ecx,ebx
       lea       rdx,[r8+rcx*4]
       mov       r8d,r15d
       lea       rcx,[r12+r8*4]
       mov       r8d,[rbp-3C]
       shl       r8,2
       call      qword ptr [7FFF58695818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       short M01_L41
M01_L40:
       call      qword ptr [7FFF58867D50]
       int       3
M01_L41:
       mov       rax,[rsi+10]
       add       edi,r13d
       mov       [rax],edi
       jmp       near ptr M01_L12
M01_L42:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M01_L43:
       sub       rsp,38
       mov       rcx,15B73401328
       mov       rbx,[rcx]
       cmp       qword ptr [rbp-0D0],0
       jne       short M01_L44
       mov       ecx,2
       call      qword ptr [7FFF5869FD38]
       int       3
M01_L44:
       mov       rcx,[rbp-0D0]
       mov       eax,[rcx+8]
       dec       eax
       or        eax,0F
       xor       esi,esi
       lzcnt     esi,eax
       xor       esi,1F
       add       esi,0FFFFFFFD
       mov       rax,gs:[58]
       mov       rax,[rax+48]
       cmp       dword ptr [rax+238],5
       jle       short M01_L45
       mov       rax,[rax+240]
       mov       rax,[rax+28]
       test      rax,rax
       jne       short M01_L46
M01_L45:
       mov       ecx,5
       call      qword ptr [7FFF58A96C88]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
M01_L46:
       mov       rax,[rax+10]
       test      rax,rax
       jne       short M01_L47
       mov       rcx,rbx
       call      qword ptr [7FFF58A94960]; System.Buffers.SharedArrayPool`1[[System.Int32, System.Private.CoreLib]].InitializeTlsBucketsAndTrimming()
M01_L47:
       xor       edi,edi
       mov       r14d,1
       mov       edx,[rax+8]
       cmp       edx,esi
       jbe       near ptr M01_L62
       mov       edi,1
       mov       edx,10
       shlx      edx,edx,esi
       mov       rcx,[rbp-0D0]
       cmp       [rcx+8],edx
       je        short M01_L48
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FFF58A96CB8]
       mov       rdi,rax
       mov       ecx,29B
       mov       rdx,7FFF585D4000
       call      qword ptr [7FFF5869F210]
       mov       r8,rax
       mov       rdx,rdi
       mov       rcx,rbx
       call      qword ptr [7FFF58977F18]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M01_L48:
       mov       edx,esi
       shl       rdx,4
       lea       r15,[rax+rdx+10]
       mov       r13,[r15]
       mov       rdx,[rbp-0D0]
       mov       rcx,r15
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       [r15+8],ecx
       test      r13,r13
       je        near ptr M01_L62
       mov       rcx,[rbx+10]
       cmp       esi,[rcx+8]
       jae       near ptr M01_L65
       mov       edx,esi
       mov       rax,[rcx+rdx*8+10]
       test      rax,rax
       jne       short M01_L49
       mov       rcx,rbx
       mov       edx,esi
       call      qword ptr [7FFF58A96CD0]
M01_L49:
       mov       r14,[rax+8]
       mov       rcx,offset MT_System.Threading.ProcessorIdCache
       call      qword ptr [7FFF58695740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       cmp       byte ptr [7FFF585DB0FC],0
       je        short M01_L50
       call      qword ptr [7FFF58A96CE8]
       mov       r15d,eax
       jmp       short M01_L52
M01_L50:
       mov       ecx,6
       call      qword ptr [7FFF58A96D00]
       mov       r15d,[rax+10]
       mov       ecx,6
       call      qword ptr [7FFF58A96D00]
       lea       ecx,[r15-1]
       mov       [rax+10],ecx
       movzx     eax,r15w
       test      eax,eax
       jne       short M01_L51
       call      qword ptr [7FFF58A96D18]
       mov       r15d,eax
       jmp       short M01_L52
M01_L51:
       sar       r15d,10
M01_L52:
       mov       rcx,offset MT_System.Buffers.SharedArrayPoolStatics
       call      qword ptr [7FFF58695740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       eax,r15d
       xor       edx,edx
       div       dword ptr [7FFF585DB0F0]
       mov       r15d,edx
       xor       r12d,r12d
       jmp       near ptr M01_L59
M01_L53:
       cmp       r15d,[r14+8]
       jae       near ptr M01_L65
       mov       ecx,r15d
       mov       rax,[r14+rcx*8+10]
       mov       [rbp-0F8],rax
       cmp       [rax],al
       xor       edx,edx
       mov       [rbp-0B4],edx
       mov       rcx,rax
       call      qword ptr [7FFF5897FA08]; System.Threading.Monitor.Enter(System.Object)
       mov       rax,[rbp-0F8]
       mov       rcx,[rax+8]
       mov       r8d,[rax+10]
       mov       [rbp-0B8],r8d
       cmp       [rcx+8],r8d
       jbe       short M01_L55
       test      r8d,r8d
       jne       short M01_L56
       xor       edx,edx
       mov       [rax+14],edx
M01_L54:
       mov       edx,r8d
       lea       rcx,[rcx+rdx*8+10]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rbp-0B8]
       inc       ecx
       mov       rax,[rbp-0F8]
       mov       [rax+10],ecx
       mov       dword ptr [rbp-0B4],1
M01_L55:
       mov       rcx,rax
       call      qword ptr [7FFF58696820]; System.Threading.Monitor.Exit(System.Object)
       cmp       dword ptr [rbp-0B4],0
       je        short M01_L57
       jmp       short M01_L60
M01_L56:
       jmp       short M01_L54
M01_L57:
       inc       r15d
       cmp       [r14+8],r15d
       jne       short M01_L58
       xor       r15d,r15d
M01_L58:
       inc       r12d
M01_L59:
       cmp       [r14+8],r12d
       jg        near ptr M01_L53
       jmp       short M01_L61
M01_L60:
       mov       r14d,1
       jmp       short M01_L62
M01_L61:
       xor       r14d,r14d
M01_L62:
       mov       rax,15B734002B8
       mov       r15,[rax]
       cmp       byte ptr [r15+9D],0
       je        near ptr M01_L66
       mov       rcx,[rbp-0D0]
       cmp       dword ptr [rcx+8],0
       je        near ptr M01_L66
       call      qword ptr [7FFF58A96D30]
       mov       r13d,eax
       mov       rcx,[rbp-0D0]
       mov       r12d,[rcx+8]
       mov       rcx,rbx
       call      qword ptr [7FFF58A96D30]
       mov       [rsp+20],eax
       mov       rcx,r15
       mov       r8d,r13d
       mov       r9d,r12d
       mov       edx,3
       call      qword ptr [7FFF58A96D48]
       test      r14d,edi
       jne       short M01_L66
       mov       rcx,[rbp-0D0]
       call      qword ptr [7FFF58A96D30]
       mov       r14d,eax
       mov       rcx,[rbp-0D0]
       mov       r13d,[rcx+8]
       mov       rcx,rbx
       call      qword ptr [7FFF58A96D30]
       mov       r9d,eax
       test      edi,edi
       jne       short M01_L63
       mov       ecx,0FFFFFFFF
       mov       edx,1
       jmp       short M01_L64
M01_L63:
       mov       ecx,esi
       xor       edx,edx
M01_L64:
       mov       [rsp+20],ecx
       mov       [rsp+28],edx
       mov       rcx,r15
       mov       edx,r14d
       mov       r8d,r13d
       call      qword ptr [7FFF58A96D60]
       jmp       short M01_L66
M01_L65:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M01_L66:
       add       rsp,38
       ret
; Total bytes of code 2651
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        short M02_L03
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        short M02_L03
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       jbe       short M02_L06
       cmp       r8,40
       ja        near ptr M02_L09
M02_L00:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       ja        short M02_L05
M02_L01:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
M02_L02:
       vzeroupper
       ret
M02_L03:
       cmp       rcx,rdx
       je        near ptr M02_L12
M02_L04:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFF586966E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
M02_L05:
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       jbe       short M02_L01
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       short M02_L01
M02_L06:
       test      r8b,18
       je        short M02_L07
       mov       rdx,[rdx]
       mov       [rcx],rdx
       mov       rcx,[rax-8]
       mov       [r10-8],rcx
       jmp       short M02_L02
M02_L07:
       test      r8b,4
       je        short M02_L08
       mov       edx,[rdx]
       mov       [rcx],edx
       mov       ecx,[rax-4]
       mov       [r10-4],ecx
       jmp       short M02_L02
M02_L08:
       test      r8,r8
       je        short M02_L02
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M02_L02
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       short M02_L02
M02_L09:
       cmp       r8,800
       ja        short M02_L04
       cmp       r8,100
       jb        short M02_L10
       mov       r9,rcx
       and       r9,3F
       neg       r9
       add       r9,40
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rdx,r9
       add       rcx,r9
       sub       r8,r9
M02_L10:
       mov       r9,r8
       shr       r9,6
M02_L11:
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M02_L11
       and       r8,3F
       cmp       r8,10
       ja        near ptr M02_L00
       jmp       near ptr M02_L01
M02_L12:
       cmp       [rdx],dl
       jmp       near ptr M02_L02
; Total bytes of code 305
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
       jne       short M03_L01
       cmp       [rax],ecx
       jle       short M03_L03
       mov       rax,[rax+8]
       cmp       [rax],al
       add       edx,0FFFFFFFE
       movsxd    rcx,edx
       mov       rax,[rax+rcx*8+10]
       test      rax,rax
       je        short M03_L03
M03_L00:
       add       rsp,20
       pop       rbx
       ret
M03_L01:
       mov       ecx,ebx
       sar       ecx,18
       cmp       ecx,2
       jne       short M03_L02
       movsxd    rcx,edx
       add       rax,rcx
       jmp       short M03_L00
M03_L02:
       cmp       [rax+4],edx
       jle       short M03_L03
       mov       rcx,[rax+10]
       movsxd    rax,edx
       mov       rcx,[rcx+rax*8]
       test      rcx,rcx
       je        short M03_L03
       mov       rax,[rcx]
       test      rax,rax
       je        short M03_L03
       jmp       short M03_L00
M03_L03:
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
       jne       short M04_L00
       ret
M04_L00:
       jmp       qword ptr [7FFF5886E850]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```
```assembly
; System.Threading.Monitor.Enter(System.Object)
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       test      rbx,rbx
       je        short M05_L01
       mov       rcx,rbx
       call      qword ptr [7FFFB6551BE0]
       test      eax,eax
       je        short M05_L00
       add       rsp,20
       pop       rbx
       ret
M05_L00:
       mov       rcx,rbx
       lea       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       add       rsp,20
       pop       rbx
       jmp       qword ptr [rax]
M05_L01:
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
       je        short M06_L00
       mov       rcx,rbx
       call      00007FFFB831DE90
       test      eax,eax
       jne       short M06_L01
       add       rsp,20
       pop       rbx
       ret
M06_L00:
       xor       ecx,ecx
       call      qword ptr [7FFF58A97018]
       int       3
M06_L01:
       mov       ecx,eax
       mov       rdx,rbx
       add       rsp,20
       pop       rbx
       jmp       qword ptr [7FFF58A96FB8]
; Total bytes of code 56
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
       jmp       qword ptr [7FFF58695C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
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
; System.Span`1[[System.Int32, System.Private.CoreLib]].op_Implicit(System.Span`1<Int32>)
       mov       rax,[rdx]
       mov       edx,[rdx+8]
       mov       [rcx],rax
       mov       [rcx+8],edx
       mov       rax,rcx
       ret
; Total bytes of code 16
```
```assembly
; System.Buffers.SharedArrayPool`1[[System.Int32, System.Private.CoreLib]].InitializeTlsBucketsAndTrimming()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       ecx,1B
       call      qword ptr [7FFFB6546C40]
       mov       rsi,rax
       call      qword ptr [7FFFB653AF48]
       lea       rcx,[rax+10]
       mov       rdx,rsi
       call      qword ptr [7FFFB6538FE8]; CORINFO_HELP_ASSIGN_REF
       mov       rcx,[rbx+8]
       mov       rdx,rsi
       xor       r8d,r8d
       cmp       [rcx],ecx
       call      qword ptr [7FFFB655F880]; Precode of System.Runtime.CompilerServices.ConditionalWeakTable`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].Add(System.__Canon, System.__Canon)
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
       call      qword ptr [7FFFB653A1B8]
       mov       rdi,rax
       mov       rbp,[rdi+8]
       test      rbp,rbp
       jne       short M10_L02
       call      qword ptr [7FFFB6544E08]
       mov       rbp,rax
       mov       rdx,[rdi]
       mov       rcx,rbp
       call      qword ptr [7FFFB6549998]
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
       lea       rax,[M11_L00]
       mov       [rbp-60],rax
       lea       rax,[rbp-80]
       mov       [r14+8],rax
       mov       byte ptr [r14+4],0
       mov       rax,7FFFB8329FD0
       call      rax
M11_L00:
       mov       byte ptr [r14+4],1
       cmp       dword ptr [7FFFB85D3A90],0
       je        short M11_L01
       call      qword ptr [7FFFB85C2648]; CORINFO_HELP_STOP_FOR_GC
M11_L01:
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
       je        short M12_L00
       mov       rcx,rsi
       cmp       [r8],rcx
       je        short M12_L00
       mov       rdx,rax
       call      qword ptr [7FFFB6539090]; Precode of System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       mov       r8,rax
M12_L00:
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
; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.RemoveAt0_InlineList()
;         _workList64.RemoveAt(0);
;         ^^^^^^^^^^^^^^^^^^^^^^^^
;         _workList64.Append(_seed);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^
;         return _workList64[0] + _workList64.Count;
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       lea       rsi,[rbx+13C]
       mov       rdi,rsi
       mov       r8d,[rdi+100]
       test      r8d,r8d
       je        short M00_L02
       dec       r8d
       test      r8d,r8d
       jle       short M00_L00
       lea       rdx,[rdi+4]
       mov       r8d,r8d
       shl       r8,2
       mov       rcx,rdi
       call      qword ptr [7FFF58675818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M00_L00:
       dec       dword ptr [rdi+100]
       mov       rax,rsi
       lea       rcx,[rbx+30]
       mov       edx,[rax+100]
       cmp       edx,40
       jge       short M00_L01
       lea       r8d,[rdx+1]
       mov       [rax+100],r8d
       mov       ecx,[rcx]
       mov       [rax+rdx*4],ecx
       cmp       dword ptr [rsi+100],0
       je        short M00_L02
       mov       eax,[rsi]
       add       eax,[rbx+23C]
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M00_L01:
       call      qword ptr [7FFF589F6D30]
       int       3
M00_L02:
       call      qword ptr [7FFF58A743C0]
       int       3
; Total bytes of code 139
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        short M01_L00
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jae       short M01_L02
M01_L00:
       cmp       rcx,rdx
       je        near ptr M01_L13
M01_L01:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFF586766E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
M01_L02:
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       jbe       short M01_L04
       cmp       r8,40
       ja        near ptr M01_L09
M01_L03:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       jbe       near ptr M01_L12
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       jbe       near ptr M01_L12
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       near ptr M01_L12
M01_L04:
       test      r8b,18
       je        short M01_L05
       mov       rdx,[rdx]
       mov       [rcx],rdx
       mov       rcx,[rax-8]
       mov       [r10-8],rcx
       jmp       short M01_L07
M01_L05:
       test      r8b,4
       je        short M01_L06
       mov       edx,[rdx]
       mov       [rcx],edx
       mov       ecx,[rax-4]
       mov       [r10-4],ecx
       jmp       short M01_L07
M01_L06:
       test      r8,r8
       jne       short M01_L08
M01_L07:
       vzeroupper
       ret
M01_L08:
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M01_L07
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       short M01_L07
M01_L09:
       cmp       r8,800
       ja        near ptr M01_L01
       cmp       r8,100
       jb        short M01_L10
       mov       r9,rcx
       and       r9,3F
       neg       r9
       add       r9,40
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rdx,r9
       add       rcx,r9
       sub       r8,r9
M01_L10:
       mov       r9,r8
       shr       r9,6
M01_L11:
       vmovdqu32 zmm0,[rdx]
       vmovdqu32 [rcx],zmm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M01_L11
       and       r8,3F
       cmp       r8,10
       ja        near ptr M01_L03
M01_L12:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
       jmp       near ptr M01_L07
M01_L13:
       cmp       [rdx],dl
       jmp       near ptr M01_L07
; Total bytes of code 320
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
       mov       rax,7FFF586B3B98
       mov       [rbp-70],rax
       lea       rax,[M02_L00]
       mov       [rbp-60],rax
       lea       rax,[rbp-80]
       mov       [r14+8],rax
       mov       byte ptr [r14+4],0
       mov       rax,7FFFB8329FD0
       call      rax
M02_L00:
       mov       byte ptr [r14+4],1
       cmp       dword ptr [7FFFB85D3A90],0
       je        short M02_L01
       call      qword ptr [7FFFB85C2648]; CORINFO_HELP_STOP_FOR_GC
M02_L01:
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
; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.RemoveSwap0_InlineList()
;         int removed = _workList64.RemoveSwap(0);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         _workList64.Append(removed);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         return removed + _workList64.Count;
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       sub       rsp,28
       lea       rax,[rcx+13C]
       mov       rdx,rax
       mov       r8d,[rdx+100]
       test      r8d,r8d
       je        short M00_L01
       dec       r8d
       mov       [rdx+100],r8d
       mov       r10d,[rdx]
       test      r8d,r8d
       je        short M00_L00
       mov       r8d,[rdx+r8*4]
       mov       [rdx],r8d
M00_L00:
       mov       edx,[rax+100]
       cmp       edx,40
       jge       short M00_L02
       lea       r8d,[rdx+1]
       mov       [rax+100],r8d
       mov       [rax+rdx*4],r10d
       mov       eax,r10d
       add       eax,[rcx+23C]
       add       rsp,28
       ret
M00_L01:
       call      qword ptr [7FFF58A64318]
       int       3
M00_L02:
       call      qword ptr [7FFF589E6D30]
       int       3
; Total bytes of code 105
```

## .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4 (Job: .NET 10.0(Runtime=.NET 10.0, Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages, Toolchain=.NET 10.0, IterationCount=5, IterationTime=200ms, WarmupCount=3))

```assembly
; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.PopulateAndClear16_BlittableInt64()
;         var list = new InlineList<long, InlineBuffer32<long>>(_long16);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         long first = list[0];
;         ^^^^^^^^^^^^^^^^^^^^^
;         return (int)first + ConsumeEmpty(ref list);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rbx
       sub       rsp,130
       mov       r8,[rcx+18]
       test      r8,r8
       jne       short M00_L01
       xor       edx,edx
       xor       ecx,ecx
M00_L00:
       cmp       ecx,20
       jg        short M00_L02
       mov       [rsp+128],ecx
       mov       r8d,ecx
       shl       r8,3
       lea       rcx,[rsp+28]
       call      qword ptr [7FFF58685818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       cmp       dword ptr [rsp+128],0
       je        short M00_L03
       mov       rbx,[rsp+28]
       xor       ecx,ecx
       mov       [rsp+128],ecx
       lea       rcx,[rsp+28]
       call      qword ptr [7FFF58A84348]; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.ConsumeEmpty[[System.Int64, System.Private.CoreLib],[SharpFFI.Primitives.Collections.InlineBuffer32`1[[System.Int64, System.Private.CoreLib]], SharpFFI.Primitives]](SharpFFI.Primitives.Collections.InlineList`2<Int64,SharpFFI.Primitives.Collections.InlineBuffer32`1<Int64>> ByRef)
       add       eax,ebx
       add       rsp,130
       pop       rbx
       ret
M00_L01:
       lea       rdx,[r8+10]
       mov       ecx,[r8+8]
       jmp       short M00_L00
M00_L02:
       call      qword ptr [7FFF58A84450]
       int       3
M00_L03:
       call      qword ptr [7FFF58A844F8]
       int       3
; Total bytes of code 121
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
       jmp       qword ptr [7FFF586866E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 313
```
```assembly
; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.ConsumeEmpty[[System.Int64, System.Private.CoreLib],[SharpFFI.Primitives.Collections.InlineBuffer32`1[[System.Int64, System.Private.CoreLib]], SharpFFI.Primitives]](SharpFFI.Primitives.Collections.InlineList`2<Int64,SharpFFI.Primitives.Collections.InlineBuffer32`1<Int64>> ByRef)
;         => list.Count;
;            ^^^^^^^^^^
       mov       eax,[rcx+100]
       ret
; Total bytes of code 7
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
; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.PopulateAndClear16_RefTypeString()
;         var list = new InlineList<string, InlineBuffer32<string>>(_string16);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         int firstLen = list[0].Length;
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
;         return firstLen + ConsumeEmpty(ref list);
;         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rbx
       sub       rsp,130
       xor       eax,eax
       mov       [rsp+28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu32 [rsp+30],zmm4
       vmovdqu32 [rsp+70],zmm4
       vmovdqu32 [rsp+0B0],zmm4
       vmovdqu32 [rsp+0F0],zmm4
       mov       rcx,[rcx+20]
       test      rcx,rcx
       je        short M00_L01
       lea       rdx,[rcx+10]
       mov       ecx,[rcx+8]
M00_L00:
       cmp       ecx,20
       jg        near ptr M00_L04
       vxorps    ymm0,ymm0,ymm0
       vmovdqu32 [rsp+30],zmm0
       vmovdqu32 [rsp+70],zmm0
       vmovdqu32 [rsp+0B0],zmm0
       vmovdqu32 [rsp+0F0],zmm0
       mov       [rsp+28],ecx
       mov       r8d,ecx
       shl       r8,3
       cmp       r8,4000
       ja        short M00_L02
       lea       rcx,[rsp+30]
       call      00007FFFB829DC40
       cmp       dword ptr [7FFFB85D3A90],0
       je        short M00_L03
       jmp       short M00_L05
M00_L01:
       xor       edx,edx
       xor       ecx,ecx
       jmp       short M00_L00
M00_L02:
       lea       rcx,[rsp+30]
       call      qword ptr [7FFF58A764A8]
M00_L03:
       mov       edx,[rsp+28]
       test      edx,edx
       je        short M00_L06
       mov       rcx,[rsp+30]
       mov       ebx,[rcx+8]
       lea       rcx,[rsp+30]
       call      qword ptr [7FFF58A74600]; System.SpanHelpers.ClearWithReferences(IntPtr ByRef, UIntPtr)
       xor       edx,edx
       mov       [rsp+28],edx
       lea       rdx,[rsp+28]
       mov       rcx,7FFF58A69870
       call      qword ptr [7FFF58A742E8]; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.ConsumeEmpty[[System.__Canon, System.Private.CoreLib],[SharpFFI.Primitives.Collections.InlineBuffer32`1[[System.__Canon, System.Private.CoreLib]], SharpFFI.Primitives]](SharpFFI.Primitives.Collections.InlineList`2<System.__Canon,SharpFFI.Primitives.Collections.InlineBuffer32`1<System.__Canon>> ByRef)
       add       eax,ebx
       add       rsp,130
       pop       rbx
       ret
M00_L04:
       mov       rcx,offset MT_SharpFFI.Primitives.Collections.InlineList<System.String, SharpFFI.Primitives.Collections.InlineBuffer32<System.String>>
       call      qword ptr [7FFF58A74390]
       int       3
M00_L05:
       call      CORINFO_HELP_POLL_GC
       jmp       short M00_L03
M00_L06:
       mov       rcx,offset MT_SharpFFI.Primitives.Collections.InlineList<System.String, SharpFFI.Primitives.Collections.InlineBuffer32<System.String>>
       call      qword ptr [7FFF58A744C8]
       int       3
; Total bytes of code 300
```
```assembly
; System.SpanHelpers.ClearWithReferences(IntPtr ByRef, UIntPtr)
       cmp       rdx,8
       jb        short M01_L01
M01_L00:
       xor       eax,eax
       mov       [rcx+rdx*8-8],rax
       mov       [rcx+rdx*8-10],rax
       mov       [rcx+rdx*8-18],rax
       mov       [rcx+rdx*8-20],rax
       mov       [rcx+rdx*8-28],rax
       mov       [rcx+rdx*8-30],rax
       mov       [rcx+rdx*8-38],rax
       mov       [rcx+rdx*8-40],rax
       add       rdx,0FFFFFFFFFFFFFFF8
       cmp       rdx,8
       jae       short M01_L00
M01_L01:
       cmp       rdx,4
       jae       short M01_L03
       cmp       rdx,2
       jae       short M01_L04
       test      rdx,rdx
       jne       short M01_L05
M01_L02:
       ret
M01_L03:
       xor       eax,eax
       mov       [rcx+10],rax
       mov       [rcx+18],rax
       mov       [rcx+rdx*8-18],rax
       mov       [rcx+rdx*8-10],rax
M01_L04:
       xor       eax,eax
       mov       [rcx+8],rax
       mov       [rcx+rdx*8-8],rax
M01_L05:
       xor       eax,eax
       mov       [rcx],rax
       jmp       short M01_L02
; Total bytes of code 114
```
```assembly
; SharpFFI.Benchmarks.InlineCollectionsBenchmarks.ConsumeEmpty[[System.__Canon, System.Private.CoreLib],[SharpFFI.Primitives.Collections.InlineBuffer32`1[[System.__Canon, System.Private.CoreLib]], SharpFFI.Primitives]](SharpFFI.Primitives.Collections.InlineList`2<System.__Canon,SharpFFI.Primitives.Collections.InlineBuffer32`1<System.__Canon>> ByRef)
;         => list.Count;
;            ^^^^^^^^^^
       mov       eax,[rdx]
       ret
; Total bytes of code 3
```

