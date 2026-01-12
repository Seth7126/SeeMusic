using System;
using System.Reflection;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Linq
{
	// Token: 0x02000086 RID: 134
	[DefaultMember("Item")]
	public class Lookup<TKey, TElement> : Object
	{
		// Token: 0x060003AA RID: 938 RVA: 0x0001A148 File Offset: 0x00018348
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 850504, XrefRangeEnd = 850525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public static Lookup<TKey, TElement> Create<TSource>(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector, IEqualityComparer<TKey> comparer)
		{
			/*
An exception occurred when decompiling this method (060003AA)

ICSharpCode.Decompiler.DecompilerException: Error decompiling Il2CppSystem.Linq.Lookup`2<TKey,TElement> Il2CppSystem.Linq.Lookup`2::Create<TSource>(Il2CppSystem.Collections.Generic.IEnumerable`1<TSource>,Il2CppSystem.Func`2<TSource,TKey>,Il2CppSystem.Func`2<TSource,TElement>,Il2CppSystem.Collections.Generic.IEqualityComparer`1<TKey>)

 ---> System.ArgumentOutOfRangeException: Non-negative number required. (Parameter 'count')
   at System.Collections.Generic.List`1.GetRange(Int32 index, Int32 count)
   at ICSharpCode.Decompiler.Ast.AstBuilder.ApplyTypeArgumentsTo(AstType baseType, List`1 typeArguments) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 947
   at ICSharpCode.Decompiler.Ast.AstBuilder.ConvertType(TypeSig type, IHasCustomAttribute typeAttributes, Int32& typeIndex, ConvertTypeOptions options, Int32 depth, StringBuilder sb) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 712
   at ICSharpCode.Decompiler.Ast.AstBuilder.ConvertType(ITypeDefOrRef type, IHasCustomAttribute typeAttributes, Int32& typeIndex, ConvertTypeOptions options, Int32 depth, StringBuilder sb) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 817
   at ICSharpCode.Decompiler.Ast.AstBuilder.ConvertType(ITypeDefOrRef type, StringBuilder sb, IHasCustomAttribute typeAttributes, ConvertTypeOptions options) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 666
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformByteCode(ILExpression byteCode) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 874
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformExpression(ILExpression expr) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 407
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformByteCode(ILExpression byteCode) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 488
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformExpression(ILExpression expr) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 407
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformByteCode(ILExpression byteCode) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 488
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformExpression(ILExpression expr) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 407
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformNode(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 268
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformBlock(ILBlock block) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 252
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 150
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 88
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 92
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1686
*/;
		}

		// Token: 0x060003AB RID: 939 RVA: 0x0001A1F0 File Offset: 0x000183F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 850525, XrefRangeEnd = 850553, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Lookup<TKey, TElement> CreateForJoin(IEnumerable<TElement> source, Func<TElement, TKey> keySelector, IEqualityComparer<TKey> comparer)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(keySelector);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(comparer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lookup<TKey, TElement>.NativeMethodInfoPtr_CreateForJoin_Internal_Static_Lookup_2_TKey_TElement_IEnumerable_1_TElement_Func_2_TElement_TKey_IEqualityComparer_1_TKey_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Lookup<TKey, TElement>>(intPtr3) : null;
		}

		// Token: 0x060003AC RID: 940 RVA: 0x0001A280 File Offset: 0x00018480
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 850553, XrefRangeEnd = 850558, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Lookup(IEqualityComparer<TKey> comparer)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Lookup<TKey, TElement>>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(comparer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lookup<TKey, TElement>.NativeMethodInfoPtr__ctor_Private_Void_IEqualityComparer_1_TKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003AD RID: 941 RVA: 0x0001A2E4 File Offset: 0x000184E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 850558, XrefRangeEnd = 850561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator<IGrouping<TKey, TElement>> GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lookup<TKey, TElement>.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_IGrouping_2_TKey_TElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<IGrouping<TKey, TElement>>>(intPtr3) : null;
		}

		// Token: 0x060003AE RID: 942 RVA: 0x0001A33C File Offset: 0x0001853C
		[CallerCount(0)]
		public unsafe virtual IEnumerator System_Collections_IEnumerable_GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lookup<TKey, TElement>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x060003AF RID: 943 RVA: 0x0001A394 File Offset: 0x00018594
		[CallerCount(0)]
		public unsafe int InternalGetHashCode(TKey key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TKey).IsValueType)
				{
					TKey tkey = key;
					intPtr = ((tkey is string) ? IL2CPP.ManagedStringToIl2Cpp(tkey as string) : IL2CPP.Il2CppObjectBaseToPtr(tkey as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref key;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Lookup<TKey, TElement>.NativeMethodInfoPtr_InternalGetHashCode_Internal_Int32_TKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x0001A43C File Offset: 0x0001863C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 850561, XrefRangeEnd = 850563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Lookup<TKey, TElement>.Grouping GetGrouping(TKey key, bool create)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TKey).IsValueType)
				{
					TKey tkey = key;
					intPtr = ((tkey is string) ? IL2CPP.ManagedStringToIl2Cpp(tkey as string) : IL2CPP.Il2CppObjectBaseToPtr(tkey as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref key;
				}
				ptr2 = intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref create;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Lookup<TKey, TElement>.NativeMethodInfoPtr_GetGrouping_Internal_Grouping_TKey_TElement_TKey_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr2;
			return (intPtr4 != 0) ? Il2CppObjectPool.Get<Lookup<TKey, TElement>.Grouping>(intPtr4) : null;
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x0001A4FC File Offset: 0x000186FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 850563, XrefRangeEnd = 850577, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Resize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lookup<TKey, TElement>.NativeMethodInfoPtr_Resize_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x0001A540 File Offset: 0x00018740
		// Note: this type is marked as 'beforefieldinit'.
		static Lookup()
		{
			Il2CppClassPointerStore<Lookup<TKey, TElement>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq", "Lookup`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr))
			})).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Lookup<TKey, TElement>>.NativeClassPtr);
			Lookup<TKey, TElement>.NativeFieldInfoPtr_comparer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Lookup<TKey, TElement>>.NativeClassPtr, "comparer");
			Lookup<TKey, TElement>.NativeFieldInfoPtr_groupings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Lookup<TKey, TElement>>.NativeClassPtr, "groupings");
			Lookup<TKey, TElement>.NativeFieldInfoPtr_lastGrouping = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Lookup<TKey, TElement>>.NativeClassPtr, "lastGrouping");
			Lookup<TKey, TElement>.NativeFieldInfoPtr_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Lookup<TKey, TElement>>.NativeClassPtr, "count");
			Lookup<TKey, TElement>.NativeMethodInfoPtr_Create_Internal_Static_Lookup_2_TKey_TElement_IEnumerable_1_TSource_Func_2_TSource_TKey_Func_2_TSource_TElement_IEqualityComparer_1_TKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lookup<TKey, TElement>>.NativeClassPtr, 100663665);
			Lookup<TKey, TElement>.NativeMethodInfoPtr_CreateForJoin_Internal_Static_Lookup_2_TKey_TElement_IEnumerable_1_TElement_Func_2_TElement_TKey_IEqualityComparer_1_TKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lookup<TKey, TElement>>.NativeClassPtr, 100663666);
			Lookup<TKey, TElement>.NativeMethodInfoPtr__ctor_Private_Void_IEqualityComparer_1_TKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lookup<TKey, TElement>>.NativeClassPtr, 100663667);
			Lookup<TKey, TElement>.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_IGrouping_2_TKey_TElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lookup<TKey, TElement>>.NativeClassPtr, 100663668);
			Lookup<TKey, TElement>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lookup<TKey, TElement>>.NativeClassPtr, 100663669);
			Lookup<TKey, TElement>.NativeMethodInfoPtr_InternalGetHashCode_Internal_Int32_TKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lookup<TKey, TElement>>.NativeClassPtr, 100663670);
			Lookup<TKey, TElement>.NativeMethodInfoPtr_GetGrouping_Internal_Grouping_TKey_TElement_TKey_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lookup<TKey, TElement>>.NativeClassPtr, 100663671);
			Lookup<TKey, TElement>.NativeMethodInfoPtr_Resize_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lookup<TKey, TElement>>.NativeClassPtr, 100663672);
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x00002075 File Offset: 0x00000275
		public Lookup(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060003B4 RID: 948 RVA: 0x0001A6B0 File Offset: 0x000188B0
		// (set) Token: 0x060003B5 RID: 949 RVA: 0x0001A6E4 File Offset: 0x000188E4
		public unsafe IEqualityComparer<TKey> comparer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lookup<TKey, TElement>.NativeFieldInfoPtr_comparer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEqualityComparer<TKey>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lookup<TKey, TElement>.NativeFieldInfoPtr_comparer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060003B6 RID: 950 RVA: 0x0001A70C File Offset: 0x0001890C
		// (set) Token: 0x060003B7 RID: 951 RVA: 0x0001A740 File Offset: 0x00018940
		public unsafe Il2CppReferenceArray<Lookup<TKey, TElement>.Grouping> groupings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lookup<TKey, TElement>.NativeFieldInfoPtr_groupings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Lookup<TKey, TElement>.Grouping>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lookup<TKey, TElement>.NativeFieldInfoPtr_groupings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060003B8 RID: 952 RVA: 0x0001A768 File Offset: 0x00018968
		// (set) Token: 0x060003B9 RID: 953 RVA: 0x0001A79C File Offset: 0x0001899C
		public unsafe Lookup<TKey, TElement>.Grouping lastGrouping
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lookup<TKey, TElement>.NativeFieldInfoPtr_lastGrouping);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Lookup<TKey, TElement>.Grouping>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lookup<TKey, TElement>.NativeFieldInfoPtr_lastGrouping), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060003BA RID: 954 RVA: 0x0001A7C4 File Offset: 0x000189C4
		// (set) Token: 0x060003BB RID: 955 RVA: 0x0001A7EC File Offset: 0x000189EC
		public unsafe int count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lookup<TKey, TElement>.NativeFieldInfoPtr_count);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lookup<TKey, TElement>.NativeFieldInfoPtr_count)) = value;
			}
		}

		// Token: 0x0400027F RID: 639
		private static readonly IntPtr NativeFieldInfoPtr_comparer;

		// Token: 0x04000280 RID: 640
		private static readonly IntPtr NativeFieldInfoPtr_groupings;

		// Token: 0x04000281 RID: 641
		private static readonly IntPtr NativeFieldInfoPtr_lastGrouping;

		// Token: 0x04000282 RID: 642
		private static readonly IntPtr NativeFieldInfoPtr_count;

		// Token: 0x04000283 RID: 643
		private static readonly IntPtr NativeMethodInfoPtr_Create_Internal_Static_Lookup_2_TKey_TElement_IEnumerable_1_TSource_Func_2_TSource_TKey_Func_2_TSource_TElement_IEqualityComparer_1_TKey_0;

		// Token: 0x04000284 RID: 644
		private static readonly IntPtr NativeMethodInfoPtr_CreateForJoin_Internal_Static_Lookup_2_TKey_TElement_IEnumerable_1_TElement_Func_2_TElement_TKey_IEqualityComparer_1_TKey_0;

		// Token: 0x04000285 RID: 645
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_IEqualityComparer_1_TKey_0;

		// Token: 0x04000286 RID: 646
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_IGrouping_2_TKey_TElement_0;

		// Token: 0x04000287 RID: 647
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;

		// Token: 0x04000288 RID: 648
		private static readonly IntPtr NativeMethodInfoPtr_InternalGetHashCode_Internal_Int32_TKey_0;

		// Token: 0x04000289 RID: 649
		private static readonly IntPtr NativeMethodInfoPtr_GetGrouping_Internal_Grouping_TKey_TElement_TKey_Boolean_0;

		// Token: 0x0400028A RID: 650
		private static readonly IntPtr NativeMethodInfoPtr_Resize_Private_Void_0;

		// Token: 0x02000087 RID: 135
		public class Grouping : Object
		{
			// Token: 0x060003BC RID: 956 RVA: 0x0001A810 File Offset: 0x00018A10
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 850469, XrefRangeEnd = 850471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Add(TElement element)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(TElement).IsValueType)
					{
						TElement telement = element;
						intPtr = ((telement is string) ? IL2CPP.ManagedStringToIl2Cpp(telement as string) : IL2CPP.Il2CppObjectBaseToPtr(telement as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref element;
					}
					ptr2 = intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Lookup<TKey, TElement>.Grouping.NativeMethodInfoPtr_Add_Internal_Void_TElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				}
			}

			// Token: 0x060003BD RID: 957 RVA: 0x0001A8A8 File Offset: 0x00018AA8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 850471, XrefRangeEnd = 850474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual IEnumerator<TElement> GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lookup<TKey, TElement>.Grouping.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_TElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<TElement>>(intPtr3) : null;
			}

			// Token: 0x060003BE RID: 958 RVA: 0x0001A900 File Offset: 0x00018B00
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 850474, XrefRangeEnd = 850478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lookup<TKey, TElement>.Grouping.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x170000F8 RID: 248
			// (get) Token: 0x060003BF RID: 959 RVA: 0x0001A958 File Offset: 0x00018B58
			public unsafe virtual TKey Key
			{
				[CallerCount(55)]
				[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lookup<TKey, TElement>.Grouping.NativeMethodInfoPtr_get_Key_Public_Virtual_Final_New_get_TKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<TKey>(intPtr, false, true);
				}
			}

			// Token: 0x170000F9 RID: 249
			// (get) Token: 0x060003C0 RID: 960 RVA: 0x0001A9A8 File Offset: 0x00018BA8
			public unsafe virtual int System.Collections.Generic.ICollection<TElement>.Count
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lookup<TKey, TElement>.Grouping.NativeMethodInfoPtr_System_Collections_Generic_ICollection_TElement__get_Count_Private_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170000FA RID: 250
			// (get) Token: 0x060003C1 RID: 961 RVA: 0x0001A9F8 File Offset: 0x00018BF8
			public unsafe virtual bool System.Collections.Generic.ICollection<TElement>.IsReadOnly
			{
				[CallerCount(21)]
				[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lookup<TKey, TElement>.Grouping.NativeMethodInfoPtr_System_Collections_Generic_ICollection_TElement__get_IsReadOnly_Private_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060003C2 RID: 962 RVA: 0x0001AA48 File Offset: 0x00018C48
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 850478, XrefRangeEnd = 850481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void System_Collections_Generic_ICollection_TElement__Add(TElement item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(TElement).IsValueType)
					{
						TElement telement = item;
						intPtr = ((telement is string) ? IL2CPP.ManagedStringToIl2Cpp(telement as string) : IL2CPP.Il2CppObjectBaseToPtr(telement as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref item;
					}
					ptr2 = intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Lookup<TKey, TElement>.Grouping.NativeMethodInfoPtr_System_Collections_Generic_ICollection_TElement__Add_Private_Virtual_Final_New_Void_TElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				}
			}

			// Token: 0x060003C3 RID: 963 RVA: 0x0001AAE0 File Offset: 0x00018CE0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 850481, XrefRangeEnd = 850484, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void System_Collections_Generic_ICollection_TElement__Clear()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lookup<TKey, TElement>.Grouping.NativeMethodInfoPtr_System_Collections_Generic_ICollection_TElement__Clear_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003C4 RID: 964 RVA: 0x0001AB24 File Offset: 0x00018D24
			[CallerCount(0)]
			public unsafe virtual bool System_Collections_Generic_ICollection_TElement__Contains(TElement item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(TElement).IsValueType)
					{
						TElement telement = item;
						intPtr = ((telement is string) ? IL2CPP.ManagedStringToIl2Cpp(telement as string) : IL2CPP.Il2CppObjectBaseToPtr(telement as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref item;
					}
					ptr2 = intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Lookup<TKey, TElement>.Grouping.NativeMethodInfoPtr_System_Collections_Generic_ICollection_TElement__Contains_Private_Virtual_Final_New_Boolean_TElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					return *IL2CPP.il2cpp_object_unbox(intPtr2);
				}
			}

			// Token: 0x060003C5 RID: 965 RVA: 0x0001ABCC File Offset: 0x00018DCC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 850484, XrefRangeEnd = 850485, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void System_Collections_Generic_ICollection_TElement__CopyTo(Il2CppArrayBase<TElement> array, int arrayIndex)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arrayIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lookup<TKey, TElement>.Grouping.NativeMethodInfoPtr_System_Collections_Generic_ICollection_TElement__CopyTo_Private_Virtual_Final_New_Void_Il2CppArrayBase_1_TElement_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003C6 RID: 966 RVA: 0x0001AC38 File Offset: 0x00018E38
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 850485, XrefRangeEnd = 850488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual bool System_Collections_Generic_ICollection_TElement__Remove(TElement item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(TElement).IsValueType)
					{
						TElement telement = item;
						intPtr = ((telement is string) ? IL2CPP.ManagedStringToIl2Cpp(telement as string) : IL2CPP.Il2CppObjectBaseToPtr(telement as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref item;
					}
					ptr2 = intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Lookup<TKey, TElement>.Grouping.NativeMethodInfoPtr_System_Collections_Generic_ICollection_TElement__Remove_Private_Virtual_Final_New_Boolean_TElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					return *IL2CPP.il2cpp_object_unbox(intPtr2);
				}
			}

			// Token: 0x060003C7 RID: 967 RVA: 0x0001ACE0 File Offset: 0x00018EE0
			[CallerCount(0)]
			public unsafe virtual int System_Collections_Generic_IList_TElement__IndexOf(TElement item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(TElement).IsValueType)
					{
						TElement telement = item;
						intPtr = ((telement is string) ? IL2CPP.ManagedStringToIl2Cpp(telement as string) : IL2CPP.Il2CppObjectBaseToPtr(telement as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref item;
					}
					ptr2 = intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Lookup<TKey, TElement>.Grouping.NativeMethodInfoPtr_System_Collections_Generic_IList_TElement__IndexOf_Private_Virtual_Final_New_Int32_TElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					return *IL2CPP.il2cpp_object_unbox(intPtr2);
				}
			}

			// Token: 0x060003C8 RID: 968 RVA: 0x0001AD88 File Offset: 0x00018F88
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 850488, XrefRangeEnd = 850491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void System_Collections_Generic_IList_TElement__Insert(int index, TElement item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
				}
				ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr;
				if (!typeof(TElement).IsValueType)
				{
					TElement telement = item;
					intPtr = ((telement is string) ? IL2CPP.ManagedStringToIl2Cpp(telement as string) : IL2CPP.Il2CppObjectBaseToPtr(telement as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref item;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Lookup<TKey, TElement>.Grouping.NativeMethodInfoPtr_System_Collections_Generic_IList_TElement__Insert_Private_Virtual_Final_New_Void_Int32_TElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}

			// Token: 0x060003C9 RID: 969 RVA: 0x0001AE34 File Offset: 0x00019034
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 850491, XrefRangeEnd = 850494, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void System_Collections_Generic_IList_TElement__RemoveAt(int index)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lookup<TKey, TElement>.Grouping.NativeMethodInfoPtr_System_Collections_Generic_IList_TElement__RemoveAt_Private_Virtual_Final_New_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x170000FB RID: 251
			// (get) Token: 0x060003CA RID: 970 RVA: 0x0001AE88 File Offset: 0x00019088
			// (set) Token: 0x060003CB RID: 971 RVA: 0x0001AEE8 File Offset: 0x000190E8
			public unsafe virtual TElement System.Collections.Generic.IList<TElement>.Item
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref index;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lookup<TKey, TElement>.Grouping.NativeMethodInfoPtr_System_Collections_Generic_IList_TElement__get_Item_Private_Virtual_Final_New_get_TElement_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
					}
				}
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 850494, XrefRangeEnd = 850497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref index;
					}
					ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
					IntPtr intPtr;
					if (!typeof(TElement).IsValueType)
					{
						TElement telement = value;
						intPtr = ((telement is string) ? IL2CPP.ManagedStringToIl2Cpp(telement as string) : IL2CPP.Il2CppObjectBaseToPtr(telement as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref value;
					}
					ptr2 = intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Lookup<TKey, TElement>.Grouping.NativeMethodInfoPtr_System_Collections_Generic_IList_TElement__set_Item_Private_Virtual_Final_New_set_Void_Int32_TElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				}
			}

			// Token: 0x060003CC RID: 972 RVA: 0x0001AF94 File Offset: 0x00019194
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Grouping()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Lookup<TKey, TElement>.Grouping>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lookup<TKey, TElement>.Grouping.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003CD RID: 973 RVA: 0x0001AFE0 File Offset: 0x000191E0
			// Note: this type is marked as 'beforefieldinit'.
			static Grouping()
			{
				Il2CppClassPointerStore<Lookup<TKey, TElement>.Grouping>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Lookup<TKey, TElement>>.NativeClassPtr, "Grouping"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Lookup<TKey, TElement>.Grouping>.NativeClassPtr);
				Lookup<TKey, TElement>.Grouping.NativeFieldInfoPtr_key = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Lookup<TKey, TElement>.Grouping>.NativeClassPtr, "key");
				Lookup<TKey, TElement>.Grouping.NativeFieldInfoPtr_hashCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Lookup<TKey, TElement>.Grouping>.NativeClassPtr, "hashCode");
				Lookup<TKey, TElement>.Grouping.NativeFieldInfoPtr_elements = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Lookup<TKey, TElement>.Grouping>.NativeClassPtr, "elements");
				Lookup<TKey, TElement>.Grouping.NativeFieldInfoPtr_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Lookup<TKey, TElement>.Grouping>.NativeClassPtr, "count");
				Lookup<TKey, TElement>.Grouping.NativeFieldInfoPtr_hashNext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Lookup<TKey, TElement>.Grouping>.NativeClassPtr, "hashNext");
				Lookup<TKey, TElement>.Grouping.NativeFieldInfoPtr_next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Lookup<TKey, TElement>.Grouping>.NativeClassPtr, "next");
				Lookup<TKey, TElement>.Grouping.NativeMethodInfoPtr_Add_Internal_Void_TElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lookup<TKey, TElement>.Grouping>.NativeClassPtr, 100663673);
				Lookup<TKey, TElement>.Grouping.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_TElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lookup<TKey, TElement>.Grouping>.NativeClassPtr, 100663674);
				Lookup<TKey, TElement>.Grouping.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lookup<TKey, TElement>.Grouping>.NativeClassPtr, 100663675);
				Lookup<TKey, TElement>.Grouping.NativeMethodInfoPtr_get_Key_Public_Virtual_Final_New_get_TKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lookup<TKey, TElement>.Grouping>.NativeClassPtr, 100663676);
				Lookup<TKey, TElement>.Grouping.NativeMethodInfoPtr_System_Collections_Generic_ICollection_TElement__get_Count_Private_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lookup<TKey, TElement>.Grouping>.NativeClassPtr, 100663677);
				Lookup<TKey, TElement>.Grouping.NativeMethodInfoPtr_System_Collections_Generic_ICollection_TElement__get_IsReadOnly_Private_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lookup<TKey, TElement>.Grouping>.NativeClassPtr, 100663678);
				Lookup<TKey, TElement>.Grouping.NativeMethodInfoPtr_System_Collections_Generic_ICollection_TElement__Add_Private_Virtual_Final_New_Void_TElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lookup<TKey, TElement>.Grouping>.NativeClassPtr, 100663679);
				Lookup<TKey, TElement>.Grouping.NativeMethodInfoPtr_System_Collections_Generic_ICollection_TElement__Clear_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lookup<TKey, TElement>.Grouping>.NativeClassPtr, 100663680);
				Lookup<TKey, TElement>.Grouping.NativeMethodInfoPtr_System_Collections_Generic_ICollection_TElement__Contains_Private_Virtual_Final_New_Boolean_TElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lookup<TKey, TElement>.Grouping>.NativeClassPtr, 100663681);
				Lookup<TKey, TElement>.Grouping.NativeMethodInfoPtr_System_Collections_Generic_ICollection_TElement__CopyTo_Private_Virtual_Final_New_Void_Il2CppArrayBase_1_TElement_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lookup<TKey, TElement>.Grouping>.NativeClassPtr, 100663682);
				Lookup<TKey, TElement>.Grouping.NativeMethodInfoPtr_System_Collections_Generic_ICollection_TElement__Remove_Private_Virtual_Final_New_Boolean_TElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lookup<TKey, TElement>.Grouping>.NativeClassPtr, 100663683);
				Lookup<TKey, TElement>.Grouping.NativeMethodInfoPtr_System_Collections_Generic_IList_TElement__IndexOf_Private_Virtual_Final_New_Int32_TElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lookup<TKey, TElement>.Grouping>.NativeClassPtr, 100663684);
				Lookup<TKey, TElement>.Grouping.NativeMethodInfoPtr_System_Collections_Generic_IList_TElement__Insert_Private_Virtual_Final_New_Void_Int32_TElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lookup<TKey, TElement>.Grouping>.NativeClassPtr, 100663685);
				Lookup<TKey, TElement>.Grouping.NativeMethodInfoPtr_System_Collections_Generic_IList_TElement__RemoveAt_Private_Virtual_Final_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lookup<TKey, TElement>.Grouping>.NativeClassPtr, 100663686);
				Lookup<TKey, TElement>.Grouping.NativeMethodInfoPtr_System_Collections_Generic_IList_TElement__get_Item_Private_Virtual_Final_New_get_TElement_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lookup<TKey, TElement>.Grouping>.NativeClassPtr, 100663687);
				Lookup<TKey, TElement>.Grouping.NativeMethodInfoPtr_System_Collections_Generic_IList_TElement__set_Item_Private_Virtual_Final_New_set_Void_Int32_TElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lookup<TKey, TElement>.Grouping>.NativeClassPtr, 100663688);
				Lookup<TKey, TElement>.Grouping.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lookup<TKey, TElement>.Grouping>.NativeClassPtr, 100663689);
			}

			// Token: 0x060003CE RID: 974 RVA: 0x00002075 File Offset: 0x00000275
			public Grouping(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000F2 RID: 242
			// (get) Token: 0x060003CF RID: 975 RVA: 0x0001B224 File Offset: 0x00019424
			// (set) Token: 0x060003D0 RID: 976 RVA: 0x0001B250 File Offset: 0x00019450
			public unsafe TKey key
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lookup<TKey, TElement>.Grouping.NativeFieldInfoPtr_key);
					return IL2CPP.PointerToValueGeneric<TKey>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lookup<TKey, TElement>.Grouping.NativeFieldInfoPtr_key);
					Type typeFromHandle = typeof(TKey);
					if (!typeFromHandle.IsValueType)
					{
						if (!string.Equals(typeFromHandle.FullName, "System.String"))
						{
							IntPtr intPtr4;
							IntPtr intPtr3 = (intPtr4 = IL2CPP.Il2CppObjectBaseToPtr(value as Il2CppObjectBase));
							if (intPtr3 != 0)
							{
								intPtr4 = intPtr3;
								if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(intPtr3)))
								{
									IntPtr intPtr5 = intPtr3;
									cpblk(intPtr2, IL2CPP.il2cpp_object_unbox(intPtr3), IL2CPP.il2cpp_class_value_size(IL2CPP.il2cpp_object_get_class(intPtr5), (UIntPtr)0));
									return;
								}
							}
							IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, intPtr4);
						}
						else
						{
							IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, IL2CPP.ManagedStringToIl2Cpp(value as string));
						}
					}
					else
					{
						*intPtr2 = value;
					}
				}
			}

			// Token: 0x170000F3 RID: 243
			// (get) Token: 0x060003D1 RID: 977 RVA: 0x0001B30C File Offset: 0x0001950C
			// (set) Token: 0x060003D2 RID: 978 RVA: 0x0001B334 File Offset: 0x00019534
			public unsafe int hashCode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lookup<TKey, TElement>.Grouping.NativeFieldInfoPtr_hashCode);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lookup<TKey, TElement>.Grouping.NativeFieldInfoPtr_hashCode)) = value;
				}
			}

			// Token: 0x170000F4 RID: 244
			// (get) Token: 0x060003D3 RID: 979 RVA: 0x0001B358 File Offset: 0x00019558
			// (set) Token: 0x060003D4 RID: 980 RVA: 0x0001B381 File Offset: 0x00019581
			public unsafe Il2CppArrayBase<TElement> elements
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lookup<TKey, TElement>.Grouping.NativeFieldInfoPtr_elements);
					return Il2CppArrayBase<TElement>.WrapNativeGenericArrayPointer(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lookup<TKey, TElement>.Grouping.NativeFieldInfoPtr_elements), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000F5 RID: 245
			// (get) Token: 0x060003D5 RID: 981 RVA: 0x0001B3A8 File Offset: 0x000195A8
			// (set) Token: 0x060003D6 RID: 982 RVA: 0x0001B3D0 File Offset: 0x000195D0
			public unsafe int count
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lookup<TKey, TElement>.Grouping.NativeFieldInfoPtr_count);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lookup<TKey, TElement>.Grouping.NativeFieldInfoPtr_count)) = value;
				}
			}

			// Token: 0x170000F6 RID: 246
			// (get) Token: 0x060003D7 RID: 983 RVA: 0x0001B3F4 File Offset: 0x000195F4
			// (set) Token: 0x060003D8 RID: 984 RVA: 0x0001B428 File Offset: 0x00019628
			public unsafe Lookup<TKey, TElement>.Grouping hashNext
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lookup<TKey, TElement>.Grouping.NativeFieldInfoPtr_hashNext);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Lookup<TKey, TElement>.Grouping>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lookup<TKey, TElement>.Grouping.NativeFieldInfoPtr_hashNext), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000F7 RID: 247
			// (get) Token: 0x060003D9 RID: 985 RVA: 0x0001B450 File Offset: 0x00019650
			// (set) Token: 0x060003DA RID: 986 RVA: 0x0001B484 File Offset: 0x00019684
			public unsafe Lookup<TKey, TElement>.Grouping next
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lookup<TKey, TElement>.Grouping.NativeFieldInfoPtr_next);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Lookup<TKey, TElement>.Grouping>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lookup<TKey, TElement>.Grouping.NativeFieldInfoPtr_next), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400028B RID: 651
			private static readonly IntPtr NativeFieldInfoPtr_key;

			// Token: 0x0400028C RID: 652
			private static readonly IntPtr NativeFieldInfoPtr_hashCode;

			// Token: 0x0400028D RID: 653
			private static readonly IntPtr NativeFieldInfoPtr_elements;

			// Token: 0x0400028E RID: 654
			private static readonly IntPtr NativeFieldInfoPtr_count;

			// Token: 0x0400028F RID: 655
			private static readonly IntPtr NativeFieldInfoPtr_hashNext;

			// Token: 0x04000290 RID: 656
			private static readonly IntPtr NativeFieldInfoPtr_next;

			// Token: 0x04000291 RID: 657
			private static readonly IntPtr NativeMethodInfoPtr_Add_Internal_Void_TElement_0;

			// Token: 0x04000292 RID: 658
			private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_TElement_0;

			// Token: 0x04000293 RID: 659
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;

			// Token: 0x04000294 RID: 660
			private static readonly IntPtr NativeMethodInfoPtr_get_Key_Public_Virtual_Final_New_get_TKey_0;

			// Token: 0x04000295 RID: 661
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_ICollection_TElement__get_Count_Private_Virtual_Final_New_get_Int32_0;

			// Token: 0x04000296 RID: 662
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_ICollection_TElement__get_IsReadOnly_Private_Virtual_Final_New_get_Boolean_0;

			// Token: 0x04000297 RID: 663
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_ICollection_TElement__Add_Private_Virtual_Final_New_Void_TElement_0;

			// Token: 0x04000298 RID: 664
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_ICollection_TElement__Clear_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000299 RID: 665
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_ICollection_TElement__Contains_Private_Virtual_Final_New_Boolean_TElement_0;

			// Token: 0x0400029A RID: 666
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_ICollection_TElement__CopyTo_Private_Virtual_Final_New_Void_Il2CppArrayBase_1_TElement_Int32_0;

			// Token: 0x0400029B RID: 667
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_ICollection_TElement__Remove_Private_Virtual_Final_New_Boolean_TElement_0;

			// Token: 0x0400029C RID: 668
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IList_TElement__IndexOf_Private_Virtual_Final_New_Int32_TElement_0;

			// Token: 0x0400029D RID: 669
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IList_TElement__Insert_Private_Virtual_Final_New_Void_Int32_TElement_0;

			// Token: 0x0400029E RID: 670
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IList_TElement__RemoveAt_Private_Virtual_Final_New_Void_Int32_0;

			// Token: 0x0400029F RID: 671
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IList_TElement__get_Item_Private_Virtual_Final_New_get_TElement_Int32_0;

			// Token: 0x040002A0 RID: 672
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IList_TElement__set_Item_Private_Virtual_Final_New_set_Void_Int32_TElement_0;

			// Token: 0x040002A1 RID: 673
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x02000088 RID: 136
			[ObfuscatedName("System.Linq.Lookup`2/Grouping/<GetEnumerator>d__7")]
			public sealed class _GetEnumerator_d__7 : Object
			{
				// Token: 0x060003DB RID: 987 RVA: 0x0001B4AC File Offset: 0x000196AC
				[CallerCount(337)]
				[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe _GetEnumerator_d__7(int param_1)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Lookup<TKey, TElement>.Grouping._GetEnumerator_d__7>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref param_1;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lookup<TKey, TElement>.Grouping._GetEnumerator_d__7.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x060003DC RID: 988 RVA: 0x0001B50C File Offset: 0x0001970C
				[CallerCount(14744)]
				[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void System_IDisposable_Dispose()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lookup<TKey, TElement>.Grouping._GetEnumerator_d__7.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060003DD RID: 989 RVA: 0x0001B550 File Offset: 0x00019750
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 850461, XrefRangeEnd = 850463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe bool MoveNext()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lookup<TKey, TElement>.Grouping._GetEnumerator_d__7.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x17000100 RID: 256
				// (get) Token: 0x060003DE RID: 990 RVA: 0x0001B5A0 File Offset: 0x000197A0
				public unsafe TElement System.Collections.Generic.IEnumerator<TElement>.Current
				{
					[CallerCount(11)]
					[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lookup<TKey, TElement>.Grouping._GetEnumerator_d__7.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_TElement__get_Current_Private_Virtual_Final_New_get_TElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
					}
				}

				// Token: 0x060003DF RID: 991 RVA: 0x0001B5F0 File Offset: 0x000197F0
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 850463, XrefRangeEnd = 850469, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void System_Collections_IEnumerator_Reset()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lookup<TKey, TElement>.Grouping._GetEnumerator_d__7.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x17000101 RID: 257
				// (get) Token: 0x060003E0 RID: 992 RVA: 0x0001B634 File Offset: 0x00019834
				public unsafe Object System.Collections.IEnumerator.Current
				{
					[CallerCount(11)]
					[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lookup<TKey, TElement>.Grouping._GetEnumerator_d__7.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
					}
				}

				// Token: 0x060003E1 RID: 993 RVA: 0x0001B68C File Offset: 0x0001988C
				// Note: this type is marked as 'beforefieldinit'.
				static _GetEnumerator_d__7()
				{
					Il2CppClassPointerStore<Lookup<TKey, TElement>.Grouping._GetEnumerator_d__7>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Lookup<TKey, TElement>.Grouping>.NativeClassPtr, "<GetEnumerator>d__7"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
					{
						Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr)),
						Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr))
					})).TypeHandle.value);
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Lookup<TKey, TElement>.Grouping._GetEnumerator_d__7>.NativeClassPtr);
					Lookup<TKey, TElement>.Grouping._GetEnumerator_d__7.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Lookup<TKey, TElement>.Grouping._GetEnumerator_d__7>.NativeClassPtr, "<>1__state");
					Lookup<TKey, TElement>.Grouping._GetEnumerator_d__7.NativeFieldInfoPtr_field_Private_TElement_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Lookup<TKey, TElement>.Grouping._GetEnumerator_d__7>.NativeClassPtr, "<>2__current");
					Lookup<TKey, TElement>.Grouping._GetEnumerator_d__7.NativeFieldInfoPtr_field_Public_Grouping_TKey_TElement_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Lookup<TKey, TElement>.Grouping._GetEnumerator_d__7>.NativeClassPtr, "<>4__this");
					Lookup<TKey, TElement>.Grouping._GetEnumerator_d__7.NativeFieldInfoPtr__i_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Lookup<TKey, TElement>.Grouping._GetEnumerator_d__7>.NativeClassPtr, "<i>5__2");
					Lookup<TKey, TElement>.Grouping._GetEnumerator_d__7.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lookup<TKey, TElement>.Grouping._GetEnumerator_d__7>.NativeClassPtr, 100663690);
					Lookup<TKey, TElement>.Grouping._GetEnumerator_d__7.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lookup<TKey, TElement>.Grouping._GetEnumerator_d__7>.NativeClassPtr, 100663691);
					Lookup<TKey, TElement>.Grouping._GetEnumerator_d__7.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lookup<TKey, TElement>.Grouping._GetEnumerator_d__7>.NativeClassPtr, 100663692);
					Lookup<TKey, TElement>.Grouping._GetEnumerator_d__7.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_TElement__get_Current_Private_Virtual_Final_New_get_TElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lookup<TKey, TElement>.Grouping._GetEnumerator_d__7>.NativeClassPtr, 100663693);
					Lookup<TKey, TElement>.Grouping._GetEnumerator_d__7.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lookup<TKey, TElement>.Grouping._GetEnumerator_d__7>.NativeClassPtr, 100663694);
					Lookup<TKey, TElement>.Grouping._GetEnumerator_d__7.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lookup<TKey, TElement>.Grouping._GetEnumerator_d__7>.NativeClassPtr, 100663695);
				}

				// Token: 0x060003E2 RID: 994 RVA: 0x00002075 File Offset: 0x00000275
				public _GetEnumerator_d__7(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170000FC RID: 252
				// (get) Token: 0x060003E3 RID: 995 RVA: 0x0001B7CC File Offset: 0x000199CC
				// (set) Token: 0x060003E4 RID: 996 RVA: 0x0001B7F4 File Offset: 0x000199F4
				public unsafe int field_Private_Int32_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lookup<TKey, TElement>.Grouping._GetEnumerator_d__7.NativeFieldInfoPtr_field_Private_Int32_0);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lookup<TKey, TElement>.Grouping._GetEnumerator_d__7.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
					}
				}

				// Token: 0x170000FD RID: 253
				// (get) Token: 0x060003E5 RID: 997 RVA: 0x0001B818 File Offset: 0x00019A18
				// (set) Token: 0x060003E6 RID: 998 RVA: 0x0001B844 File Offset: 0x00019A44
				public unsafe TElement field_Private_TElement_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lookup<TKey, TElement>.Grouping._GetEnumerator_d__7.NativeFieldInfoPtr_field_Private_TElement_0);
						return IL2CPP.PointerToValueGeneric<TElement>(intPtr, true, false);
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lookup<TKey, TElement>.Grouping._GetEnumerator_d__7.NativeFieldInfoPtr_field_Private_TElement_0);
						Type typeFromHandle = typeof(TElement);
						if (!typeFromHandle.IsValueType)
						{
							if (!string.Equals(typeFromHandle.FullName, "System.String"))
							{
								IntPtr intPtr4;
								IntPtr intPtr3 = (intPtr4 = IL2CPP.Il2CppObjectBaseToPtr(value as Il2CppObjectBase));
								if (intPtr3 != 0)
								{
									intPtr4 = intPtr3;
									if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(intPtr3)))
									{
										IntPtr intPtr5 = intPtr3;
										cpblk(intPtr2, IL2CPP.il2cpp_object_unbox(intPtr3), IL2CPP.il2cpp_class_value_size(IL2CPP.il2cpp_object_get_class(intPtr5), (UIntPtr)0));
										return;
									}
								}
								IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, intPtr4);
							}
							else
							{
								IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, IL2CPP.ManagedStringToIl2Cpp(value as string));
							}
						}
						else
						{
							*intPtr2 = value;
						}
					}
				}

				// Token: 0x170000FE RID: 254
				// (get) Token: 0x060003E7 RID: 999 RVA: 0x0001B900 File Offset: 0x00019B00
				// (set) Token: 0x060003E8 RID: 1000 RVA: 0x0001B934 File Offset: 0x00019B34
				public unsafe Lookup<TKey, TElement>.Grouping field_Public_Grouping_TKey_TElement_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lookup<TKey, TElement>.Grouping._GetEnumerator_d__7.NativeFieldInfoPtr_field_Public_Grouping_TKey_TElement_0);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Lookup<TKey, TElement>.Grouping>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lookup<TKey, TElement>.Grouping._GetEnumerator_d__7.NativeFieldInfoPtr_field_Public_Grouping_TKey_TElement_0), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170000FF RID: 255
				// (get) Token: 0x060003E9 RID: 1001 RVA: 0x0001B95C File Offset: 0x00019B5C
				// (set) Token: 0x060003EA RID: 1002 RVA: 0x0001B984 File Offset: 0x00019B84
				public unsafe int _i_5__2
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lookup<TKey, TElement>.Grouping._GetEnumerator_d__7.NativeFieldInfoPtr__i_5__2);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lookup<TKey, TElement>.Grouping._GetEnumerator_d__7.NativeFieldInfoPtr__i_5__2)) = value;
					}
				}

				// Token: 0x040002A2 RID: 674
				private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

				// Token: 0x040002A3 RID: 675
				private static readonly IntPtr NativeFieldInfoPtr_field_Private_TElement_0;

				// Token: 0x040002A4 RID: 676
				private static readonly IntPtr NativeFieldInfoPtr_field_Public_Grouping_TKey_TElement_0;

				// Token: 0x040002A5 RID: 677
				private static readonly IntPtr NativeFieldInfoPtr__i_5__2;

				// Token: 0x040002A6 RID: 678
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

				// Token: 0x040002A7 RID: 679
				private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

				// Token: 0x040002A8 RID: 680
				private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

				// Token: 0x040002A9 RID: 681
				private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_TElement__get_Current_Private_Virtual_Final_New_get_TElement_0;

				// Token: 0x040002AA RID: 682
				private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

				// Token: 0x040002AB RID: 683
				private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
			}
		}

		// Token: 0x02000089 RID: 137
		[ObfuscatedName("System.Linq.Lookup`2/<GetEnumerator>d__12")]
		public sealed class _GetEnumerator_d__12 : Object
		{
			// Token: 0x060003EB RID: 1003 RVA: 0x0001B9A8 File Offset: 0x00019BA8
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _GetEnumerator_d__12(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Lookup<TKey, TElement>._GetEnumerator_d__12>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lookup<TKey, TElement>._GetEnumerator_d__12.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060003EC RID: 1004 RVA: 0x0001BA08 File Offset: 0x00019C08
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lookup<TKey, TElement>._GetEnumerator_d__12.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003ED RID: 1005 RVA: 0x0001BA4C File Offset: 0x00019C4C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 850497, XrefRangeEnd = 850498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lookup<TKey, TElement>._GetEnumerator_d__12.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x17000106 RID: 262
			// (get) Token: 0x060003EE RID: 1006 RVA: 0x0001BA9C File Offset: 0x00019C9C
			public unsafe IGrouping<TKey, TElement> System.Collections.Generic.IEnumerator<System.Linq.IGrouping<TKey,TElement>>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lookup<TKey, TElement>._GetEnumerator_d__12.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Linq_IGrouping_TKey_TElement___get_Current_Private_Virtual_Final_New_get_IGrouping_2_TKey_TElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IGrouping<TKey, TElement>>(intPtr3) : null;
				}
			}

			// Token: 0x060003EF RID: 1007 RVA: 0x0001BAF4 File Offset: 0x00019CF4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 850498, XrefRangeEnd = 850504, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lookup<TKey, TElement>._GetEnumerator_d__12.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000107 RID: 263
			// (get) Token: 0x060003F0 RID: 1008 RVA: 0x0001BB38 File Offset: 0x00019D38
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lookup<TKey, TElement>._GetEnumerator_d__12.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x060003F1 RID: 1009 RVA: 0x0001BB90 File Offset: 0x00019D90
			// Note: this type is marked as 'beforefieldinit'.
			static _GetEnumerator_d__12()
			{
				Il2CppClassPointerStore<Lookup<TKey, TElement>._GetEnumerator_d__12>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Lookup<TKey, TElement>>.NativeClassPtr, "<GetEnumerator>d__12"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Lookup<TKey, TElement>._GetEnumerator_d__12>.NativeClassPtr);
				Lookup<TKey, TElement>._GetEnumerator_d__12.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Lookup<TKey, TElement>._GetEnumerator_d__12>.NativeClassPtr, "<>1__state");
				Lookup<TKey, TElement>._GetEnumerator_d__12.NativeFieldInfoPtr_field_Private_IGrouping_2_TKey_TElement_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Lookup<TKey, TElement>._GetEnumerator_d__12>.NativeClassPtr, "<>2__current");
				Lookup<TKey, TElement>._GetEnumerator_d__12.NativeFieldInfoPtr_field_Public_Lookup_2_TKey_TElement_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Lookup<TKey, TElement>._GetEnumerator_d__12>.NativeClassPtr, "<>4__this");
				Lookup<TKey, TElement>._GetEnumerator_d__12.NativeFieldInfoPtr__g_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Lookup<TKey, TElement>._GetEnumerator_d__12>.NativeClassPtr, "<g>5__2");
				Lookup<TKey, TElement>._GetEnumerator_d__12.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lookup<TKey, TElement>._GetEnumerator_d__12>.NativeClassPtr, 100663696);
				Lookup<TKey, TElement>._GetEnumerator_d__12.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lookup<TKey, TElement>._GetEnumerator_d__12>.NativeClassPtr, 100663697);
				Lookup<TKey, TElement>._GetEnumerator_d__12.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lookup<TKey, TElement>._GetEnumerator_d__12>.NativeClassPtr, 100663698);
				Lookup<TKey, TElement>._GetEnumerator_d__12.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Linq_IGrouping_TKey_TElement___get_Current_Private_Virtual_Final_New_get_IGrouping_2_TKey_TElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lookup<TKey, TElement>._GetEnumerator_d__12>.NativeClassPtr, 100663699);
				Lookup<TKey, TElement>._GetEnumerator_d__12.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lookup<TKey, TElement>._GetEnumerator_d__12>.NativeClassPtr, 100663700);
				Lookup<TKey, TElement>._GetEnumerator_d__12.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lookup<TKey, TElement>._GetEnumerator_d__12>.NativeClassPtr, 100663701);
			}

			// Token: 0x060003F2 RID: 1010 RVA: 0x00002075 File Offset: 0x00000275
			public _GetEnumerator_d__12(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000102 RID: 258
			// (get) Token: 0x060003F3 RID: 1011 RVA: 0x0001BCD0 File Offset: 0x00019ED0
			// (set) Token: 0x060003F4 RID: 1012 RVA: 0x0001BCF8 File Offset: 0x00019EF8
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lookup<TKey, TElement>._GetEnumerator_d__12.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lookup<TKey, TElement>._GetEnumerator_d__12.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x17000103 RID: 259
			// (get) Token: 0x060003F5 RID: 1013 RVA: 0x0001BD1C File Offset: 0x00019F1C
			// (set) Token: 0x060003F6 RID: 1014 RVA: 0x0001BD50 File Offset: 0x00019F50
			public unsafe IGrouping<TKey, TElement> field_Private_IGrouping_2_TKey_TElement_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lookup<TKey, TElement>._GetEnumerator_d__12.NativeFieldInfoPtr_field_Private_IGrouping_2_TKey_TElement_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGrouping<TKey, TElement>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lookup<TKey, TElement>._GetEnumerator_d__12.NativeFieldInfoPtr_field_Private_IGrouping_2_TKey_TElement_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000104 RID: 260
			// (get) Token: 0x060003F7 RID: 1015 RVA: 0x0001BD78 File Offset: 0x00019F78
			// (set) Token: 0x060003F8 RID: 1016 RVA: 0x0001BDAC File Offset: 0x00019FAC
			public unsafe Lookup<TKey, TElement> field_Public_Lookup_2_TKey_TElement_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lookup<TKey, TElement>._GetEnumerator_d__12.NativeFieldInfoPtr_field_Public_Lookup_2_TKey_TElement_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Lookup<TKey, TElement>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lookup<TKey, TElement>._GetEnumerator_d__12.NativeFieldInfoPtr_field_Public_Lookup_2_TKey_TElement_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000105 RID: 261
			// (get) Token: 0x060003F9 RID: 1017 RVA: 0x0001BDD4 File Offset: 0x00019FD4
			// (set) Token: 0x060003FA RID: 1018 RVA: 0x0001BE08 File Offset: 0x0001A008
			public unsafe Lookup<TKey, TElement>.Grouping _g_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lookup<TKey, TElement>._GetEnumerator_d__12.NativeFieldInfoPtr__g_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Lookup<TKey, TElement>.Grouping>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lookup<TKey, TElement>._GetEnumerator_d__12.NativeFieldInfoPtr__g_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040002AC RID: 684
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x040002AD RID: 685
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_IGrouping_2_TKey_TElement_0;

			// Token: 0x040002AE RID: 686
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Lookup_2_TKey_TElement_0;

			// Token: 0x040002AF RID: 687
			private static readonly IntPtr NativeFieldInfoPtr__g_5__2;

			// Token: 0x040002B0 RID: 688
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x040002B1 RID: 689
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x040002B2 RID: 690
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x040002B3 RID: 691
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Linq_IGrouping_TKey_TElement___get_Current_Private_Virtual_Final_New_get_IGrouping_2_TKey_TElement_0;

			// Token: 0x040002B4 RID: 692
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x040002B5 RID: 693
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}

		// Token: 0x0200008A RID: 138
		private sealed class MethodInfoStoreGeneric_Create_Internal_Static_Lookup_2_TKey_TElement_IEnumerable_1_TSource_Func_2_TSource_TKey_Func_2_TSource_TElement_IEqualityComparer_1_TKey_0
		{
			// Token: 0x060003FB RID: 1019 RVA: 0x0001BE30 File Offset: 0x0001A030
			// Note: this type is marked as 'beforefieldinit'.
			static MethodInfoStoreGeneric_Create_Internal_Static_Lookup_2_TKey_TElement_IEnumerable_1_TSource_Func_2_TSource_TKey_Func_2_TSource_TElement_IEqualityComparer_1_TKey_0()
			{
				/*
An exception occurred when decompiling this method (060003FB)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void Il2CppSystem.Linq.Lookup`2/MethodInfoStoreGeneric_Create_Internal_Static_Lookup_2_TKey_TElement_IEnumerable_1_TSource_Func_2_TSource_TKey_Func_2_TSource_TElement_IEqualityComparer_1_TKey_0`1::.cctor()

 ---> System.ArgumentOutOfRangeException: Non-negative number required. (Parameter 'count')
   at System.Collections.Generic.List`1.GetRange(Int32 index, Int32 count)
   at ICSharpCode.Decompiler.Ast.AstBuilder.ApplyTypeArgumentsTo(AstType baseType, List`1 typeArguments) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 947
   at ICSharpCode.Decompiler.Ast.AstBuilder.ConvertType(TypeSig type, IHasCustomAttribute typeAttributes, Int32& typeIndex, ConvertTypeOptions options, Int32 depth, StringBuilder sb) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 712
   at ICSharpCode.Decompiler.Ast.AstBuilder.ConvertType(ITypeDefOrRef type, IHasCustomAttribute typeAttributes, Int32& typeIndex, ConvertTypeOptions options, Int32 depth, StringBuilder sb) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 817
   at ICSharpCode.Decompiler.Ast.AstBuilder.ConvertType(ITypeDefOrRef type, StringBuilder sb, IHasCustomAttribute typeAttributes, ConvertTypeOptions options) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 666
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformByteCode(ILExpression byteCode) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 881
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformExpression(ILExpression expr) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 407
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformNode(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 268
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformBlock(ILBlock block) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 252
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 150
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 88
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 92
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1686
*/;
			}

			// Token: 0x040002B6 RID: 694
			internal static IntPtr Pointer;
		}
	}
}
