using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace Namotion.Reflection
{
	// Token: 0x02000024 RID: 36
	public static class EnumerableExtensions : Object
	{
		// Token: 0x0600013D RID: 317 RVA: 0x00007EA8 File Offset: 0x000060A8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1144519, RefRangeEnd = 1144522, XrefRangeStart = 1144515, XrefRangeEnd = 1144519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<T> GetAssignableToTypeName<T>(this IEnumerable<T> objects, string typeName, TypeNameStyle typeNameStyle = TypeNameStyle.FullName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objects);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(typeName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref typeNameStyle;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumerableExtensions.MethodInfoStoreGeneric_GetAssignableToTypeName_Public_Static_IEnumerable_1_T_IEnumerable_1_T_String_TypeNameStyle_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<T>>(intPtr3) : null;
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00007F34 File Offset: 0x00006134
		[CallerCount(35)]
		[CachedScanResults(RefRangeStart = 1144547, RefRangeEnd = 1144582, XrefRangeStart = 1144522, XrefRangeEnd = 1144547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T FirstAssignableToTypeNameOrDefault<T>(this IEnumerable<T> objects, string typeName, TypeNameStyle typeNameStyle = TypeNameStyle.FullName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objects);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(typeName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref typeNameStyle;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumerableExtensions.MethodInfoStoreGeneric_FirstAssignableToTypeNameOrDefault_Public_Static_T_IEnumerable_1_T_String_TypeNameStyle_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00007FB4 File Offset: 0x000061B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1144582, XrefRangeEnd = 1144590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T GetSingleOrDefault<T>(this Il2CppReferenceArray<Attribute> attributes)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attributes);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumerableExtensions.MethodInfoStoreGeneric_GetSingleOrDefault_Internal_Static_T_Il2CppReferenceArray_1_Attribute_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x06000140 RID: 320 RVA: 0x0000800C File Offset: 0x0000620C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1144590, XrefRangeEnd = 1144621, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void _GetSingleOrDefault_g__ThrowInvalidOperation_3_0<T>()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumerableExtensions.MethodInfoStoreGeneric__GetSingleOrDefault_g__ThrowInvalidOperation_3_0_Internal_Static_Void_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000141 RID: 321 RVA: 0x00008040 File Offset: 0x00006240
		// Note: this type is marked as 'beforefieldinit'.
		static EnumerableExtensions()
		{
			Il2CppClassPointerStore<EnumerableExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("Namotion.Reflection.dll", "Namotion.Reflection", "EnumerableExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EnumerableExtensions>.NativeClassPtr);
			EnumerableExtensions.NativeMethodInfoPtr_GetAssignableToTypeName_Public_Static_IEnumerable_1_T_IEnumerable_1_T_String_TypeNameStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumerableExtensions>.NativeClassPtr, 100663438);
			EnumerableExtensions.NativeMethodInfoPtr_FirstAssignableToTypeNameOrDefault_Public_Static_T_IEnumerable_1_T_String_TypeNameStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumerableExtensions>.NativeClassPtr, 100663439);
			EnumerableExtensions.NativeMethodInfoPtr_GetSingleOrDefault_Internal_Static_T_Il2CppReferenceArray_1_Attribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumerableExtensions>.NativeClassPtr, 100663440);
			EnumerableExtensions.NativeMethodInfoPtr__GetSingleOrDefault_g__ThrowInvalidOperation_3_0_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumerableExtensions>.NativeClassPtr, 100663441);
		}

		// Token: 0x06000142 RID: 322 RVA: 0x00002BBC File Offset: 0x00000DBC
		public EnumerableExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040000D0 RID: 208
		private static readonly IntPtr NativeMethodInfoPtr_GetAssignableToTypeName_Public_Static_IEnumerable_1_T_IEnumerable_1_T_String_TypeNameStyle_0;

		// Token: 0x040000D1 RID: 209
		private static readonly IntPtr NativeMethodInfoPtr_FirstAssignableToTypeNameOrDefault_Public_Static_T_IEnumerable_1_T_String_TypeNameStyle_0;

		// Token: 0x040000D2 RID: 210
		private static readonly IntPtr NativeMethodInfoPtr_GetSingleOrDefault_Internal_Static_T_Il2CppReferenceArray_1_Attribute_0;

		// Token: 0x040000D3 RID: 211
		private static readonly IntPtr NativeMethodInfoPtr__GetSingleOrDefault_g__ThrowInvalidOperation_3_0_Internal_Static_Void_0;

		// Token: 0x02000025 RID: 37
		[ObfuscatedName("Namotion.Reflection.EnumerableExtensions/<GetAssignableToTypeName>d__0`1")]
		public sealed class _GetAssignableToTypeName_d__0<T> : Object
		{
			// Token: 0x06000143 RID: 323 RVA: 0x000080C0 File Offset: 0x000062C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _GetAssignableToTypeName_d__0(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EnumerableExtensions._GetAssignableToTypeName_d__0<T>>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumerableExtensions._GetAssignableToTypeName_d__0<T>.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000144 RID: 324 RVA: 0x00008120 File Offset: 0x00006320
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumerableExtensions._GetAssignableToTypeName_d__0<T>.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000145 RID: 325 RVA: 0x00008164 File Offset: 0x00006364
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1144484, XrefRangeEnd = 1144500, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumerableExtensions._GetAssignableToTypeName_d__0<T>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000146 RID: 326 RVA: 0x000081B4 File Offset: 0x000063B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1144500, XrefRangeEnd = 1144503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumerableExtensions._GetAssignableToTypeName_d__0<T>.NativeMethodInfoPtr___m__Finally1_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000075 RID: 117
			// (get) Token: 0x06000147 RID: 327 RVA: 0x000081F8 File Offset: 0x000063F8
			public unsafe T System.Collections.Generic.IEnumerator<T>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumerableExtensions._GetAssignableToTypeName_d__0<T>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_T__get_Current_Private_Virtual_Final_New_get_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
				}
			}

			// Token: 0x06000148 RID: 328 RVA: 0x00008248 File Offset: 0x00006448
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1144503, XrefRangeEnd = 1144509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumerableExtensions._GetAssignableToTypeName_d__0<T>.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000076 RID: 118
			// (get) Token: 0x06000149 RID: 329 RVA: 0x0000828C File Offset: 0x0000648C
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumerableExtensions._GetAssignableToTypeName_d__0<T>.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x0600014A RID: 330 RVA: 0x000082E4 File Offset: 0x000064E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1144509, XrefRangeEnd = 1144515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<T> System_Collections_Generic_IEnumerable_T__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumerableExtensions._GetAssignableToTypeName_d__0<T>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_T__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<T>>(intPtr3) : null;
			}

			// Token: 0x0600014B RID: 331 RVA: 0x0000833C File Offset: 0x0000653C
			[CallerCount(0)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumerableExtensions._GetAssignableToTypeName_d__0<T>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x0600014C RID: 332 RVA: 0x00008394 File Offset: 0x00006594
			// Note: this type is marked as 'beforefieldinit'.
			static _GetAssignableToTypeName_d__0()
			{
				Il2CppClassPointerStore<EnumerableExtensions._GetAssignableToTypeName_d__0<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EnumerableExtensions>.NativeClassPtr, "<GetAssignableToTypeName>d__0`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EnumerableExtensions._GetAssignableToTypeName_d__0<T>>.NativeClassPtr);
				EnumerableExtensions._GetAssignableToTypeName_d__0<T>.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumerableExtensions._GetAssignableToTypeName_d__0<T>>.NativeClassPtr, "<>1__state");
				EnumerableExtensions._GetAssignableToTypeName_d__0<T>.NativeFieldInfoPtr_field_Private_T_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumerableExtensions._GetAssignableToTypeName_d__0<T>>.NativeClassPtr, "<>2__current");
				EnumerableExtensions._GetAssignableToTypeName_d__0<T>.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumerableExtensions._GetAssignableToTypeName_d__0<T>>.NativeClassPtr, "<>l__initialThreadId");
				EnumerableExtensions._GetAssignableToTypeName_d__0<T>.NativeFieldInfoPtr_objects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumerableExtensions._GetAssignableToTypeName_d__0<T>>.NativeClassPtr, "objects");
				EnumerableExtensions._GetAssignableToTypeName_d__0<T>.NativeFieldInfoPtr___3__objects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumerableExtensions._GetAssignableToTypeName_d__0<T>>.NativeClassPtr, "<>3__objects");
				EnumerableExtensions._GetAssignableToTypeName_d__0<T>.NativeFieldInfoPtr_typeName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumerableExtensions._GetAssignableToTypeName_d__0<T>>.NativeClassPtr, "typeName");
				EnumerableExtensions._GetAssignableToTypeName_d__0<T>.NativeFieldInfoPtr___3__typeName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumerableExtensions._GetAssignableToTypeName_d__0<T>>.NativeClassPtr, "<>3__typeName");
				EnumerableExtensions._GetAssignableToTypeName_d__0<T>.NativeFieldInfoPtr_typeNameStyle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumerableExtensions._GetAssignableToTypeName_d__0<T>>.NativeClassPtr, "typeNameStyle");
				EnumerableExtensions._GetAssignableToTypeName_d__0<T>.NativeFieldInfoPtr___3__typeNameStyle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumerableExtensions._GetAssignableToTypeName_d__0<T>>.NativeClassPtr, "<>3__typeNameStyle");
				EnumerableExtensions._GetAssignableToTypeName_d__0<T>.NativeFieldInfoPtr___7__wrap1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumerableExtensions._GetAssignableToTypeName_d__0<T>>.NativeClassPtr, "<>7__wrap1");
				EnumerableExtensions._GetAssignableToTypeName_d__0<T>.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumerableExtensions._GetAssignableToTypeName_d__0<T>>.NativeClassPtr, 100663442);
				EnumerableExtensions._GetAssignableToTypeName_d__0<T>.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumerableExtensions._GetAssignableToTypeName_d__0<T>>.NativeClassPtr, 100663443);
				EnumerableExtensions._GetAssignableToTypeName_d__0<T>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumerableExtensions._GetAssignableToTypeName_d__0<T>>.NativeClassPtr, 100663444);
				EnumerableExtensions._GetAssignableToTypeName_d__0<T>.NativeMethodInfoPtr___m__Finally1_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumerableExtensions._GetAssignableToTypeName_d__0<T>>.NativeClassPtr, 100663445);
				EnumerableExtensions._GetAssignableToTypeName_d__0<T>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_T__get_Current_Private_Virtual_Final_New_get_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumerableExtensions._GetAssignableToTypeName_d__0<T>>.NativeClassPtr, 100663446);
				EnumerableExtensions._GetAssignableToTypeName_d__0<T>.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumerableExtensions._GetAssignableToTypeName_d__0<T>>.NativeClassPtr, 100663447);
				EnumerableExtensions._GetAssignableToTypeName_d__0<T>.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumerableExtensions._GetAssignableToTypeName_d__0<T>>.NativeClassPtr, 100663448);
				EnumerableExtensions._GetAssignableToTypeName_d__0<T>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_T__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumerableExtensions._GetAssignableToTypeName_d__0<T>>.NativeClassPtr, 100663449);
				EnumerableExtensions._GetAssignableToTypeName_d__0<T>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumerableExtensions._GetAssignableToTypeName_d__0<T>>.NativeClassPtr, 100663450);
			}

			// Token: 0x0600014D RID: 333 RVA: 0x00002BBC File Offset: 0x00000DBC
			public _GetAssignableToTypeName_d__0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700006B RID: 107
			// (get) Token: 0x0600014E RID: 334 RVA: 0x00008578 File Offset: 0x00006778
			// (set) Token: 0x0600014F RID: 335 RVA: 0x000085A0 File Offset: 0x000067A0
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerableExtensions._GetAssignableToTypeName_d__0<T>.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerableExtensions._GetAssignableToTypeName_d__0<T>.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x1700006C RID: 108
			// (get) Token: 0x06000150 RID: 336 RVA: 0x000085C4 File Offset: 0x000067C4
			// (set) Token: 0x06000151 RID: 337 RVA: 0x000085F0 File Offset: 0x000067F0
			public unsafe T field_Private_T_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerableExtensions._GetAssignableToTypeName_d__0<T>.NativeFieldInfoPtr_field_Private_T_0);
					return IL2CPP.PointerToValueGeneric<T>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerableExtensions._GetAssignableToTypeName_d__0<T>.NativeFieldInfoPtr_field_Private_T_0);
					Type typeFromHandle = typeof(T);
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

			// Token: 0x1700006D RID: 109
			// (get) Token: 0x06000152 RID: 338 RVA: 0x000086AC File Offset: 0x000068AC
			// (set) Token: 0x06000153 RID: 339 RVA: 0x000086D4 File Offset: 0x000068D4
			public unsafe int field_Private_Int32_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerableExtensions._GetAssignableToTypeName_d__0<T>.NativeFieldInfoPtr_field_Private_Int32_1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerableExtensions._GetAssignableToTypeName_d__0<T>.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
				}
			}

			// Token: 0x1700006E RID: 110
			// (get) Token: 0x06000154 RID: 340 RVA: 0x000086F8 File Offset: 0x000068F8
			// (set) Token: 0x06000155 RID: 341 RVA: 0x0000872C File Offset: 0x0000692C
			public unsafe IEnumerable<T> objects
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerableExtensions._GetAssignableToTypeName_d__0<T>.NativeFieldInfoPtr_objects);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerableExtensions._GetAssignableToTypeName_d__0<T>.NativeFieldInfoPtr_objects), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700006F RID: 111
			// (get) Token: 0x06000156 RID: 342 RVA: 0x00008754 File Offset: 0x00006954
			// (set) Token: 0x06000157 RID: 343 RVA: 0x00008788 File Offset: 0x00006988
			public unsafe IEnumerable<T> __3__objects
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerableExtensions._GetAssignableToTypeName_d__0<T>.NativeFieldInfoPtr___3__objects);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerableExtensions._GetAssignableToTypeName_d__0<T>.NativeFieldInfoPtr___3__objects), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000070 RID: 112
			// (get) Token: 0x06000158 RID: 344 RVA: 0x000087B0 File Offset: 0x000069B0
			// (set) Token: 0x06000159 RID: 345 RVA: 0x000087D9 File Offset: 0x000069D9
			public unsafe string typeName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerableExtensions._GetAssignableToTypeName_d__0<T>.NativeFieldInfoPtr_typeName);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerableExtensions._GetAssignableToTypeName_d__0<T>.NativeFieldInfoPtr_typeName), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000071 RID: 113
			// (get) Token: 0x0600015A RID: 346 RVA: 0x00008800 File Offset: 0x00006A00
			// (set) Token: 0x0600015B RID: 347 RVA: 0x00008829 File Offset: 0x00006A29
			public unsafe string __3__typeName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerableExtensions._GetAssignableToTypeName_d__0<T>.NativeFieldInfoPtr___3__typeName);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerableExtensions._GetAssignableToTypeName_d__0<T>.NativeFieldInfoPtr___3__typeName), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000072 RID: 114
			// (get) Token: 0x0600015C RID: 348 RVA: 0x00008850 File Offset: 0x00006A50
			// (set) Token: 0x0600015D RID: 349 RVA: 0x00008878 File Offset: 0x00006A78
			public unsafe TypeNameStyle typeNameStyle
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerableExtensions._GetAssignableToTypeName_d__0<T>.NativeFieldInfoPtr_typeNameStyle);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerableExtensions._GetAssignableToTypeName_d__0<T>.NativeFieldInfoPtr_typeNameStyle)) = value;
				}
			}

			// Token: 0x17000073 RID: 115
			// (get) Token: 0x0600015E RID: 350 RVA: 0x0000889C File Offset: 0x00006A9C
			// (set) Token: 0x0600015F RID: 351 RVA: 0x000088C4 File Offset: 0x00006AC4
			public unsafe TypeNameStyle __3__typeNameStyle
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerableExtensions._GetAssignableToTypeName_d__0<T>.NativeFieldInfoPtr___3__typeNameStyle);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerableExtensions._GetAssignableToTypeName_d__0<T>.NativeFieldInfoPtr___3__typeNameStyle)) = value;
				}
			}

			// Token: 0x17000074 RID: 116
			// (get) Token: 0x06000160 RID: 352 RVA: 0x000088E8 File Offset: 0x00006AE8
			// (set) Token: 0x06000161 RID: 353 RVA: 0x0000891C File Offset: 0x00006B1C
			public unsafe IEnumerator<T> __7__wrap1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerableExtensions._GetAssignableToTypeName_d__0<T>.NativeFieldInfoPtr___7__wrap1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerableExtensions._GetAssignableToTypeName_d__0<T>.NativeFieldInfoPtr___7__wrap1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040000D4 RID: 212
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x040000D5 RID: 213
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_T_0;

			// Token: 0x040000D6 RID: 214
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

			// Token: 0x040000D7 RID: 215
			private static readonly IntPtr NativeFieldInfoPtr_objects;

			// Token: 0x040000D8 RID: 216
			private static readonly IntPtr NativeFieldInfoPtr___3__objects;

			// Token: 0x040000D9 RID: 217
			private static readonly IntPtr NativeFieldInfoPtr_typeName;

			// Token: 0x040000DA RID: 218
			private static readonly IntPtr NativeFieldInfoPtr___3__typeName;

			// Token: 0x040000DB RID: 219
			private static readonly IntPtr NativeFieldInfoPtr_typeNameStyle;

			// Token: 0x040000DC RID: 220
			private static readonly IntPtr NativeFieldInfoPtr___3__typeNameStyle;

			// Token: 0x040000DD RID: 221
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap1;

			// Token: 0x040000DE RID: 222
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x040000DF RID: 223
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x040000E0 RID: 224
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x040000E1 RID: 225
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally1_Private_Void_0;

			// Token: 0x040000E2 RID: 226
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_T__get_Current_Private_Virtual_Final_New_get_T_0;

			// Token: 0x040000E3 RID: 227
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x040000E4 RID: 228
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x040000E5 RID: 229
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_T__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_T_0;

			// Token: 0x040000E6 RID: 230
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}

		// Token: 0x02000026 RID: 38
		private sealed class MethodInfoStoreGeneric_GetAssignableToTypeName_Public_Static_IEnumerable_1_T_IEnumerable_1_T_String_TypeNameStyle_0<T>
		{
			// Token: 0x040000E7 RID: 231
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumerableExtensions.NativeMethodInfoPtr_GetAssignableToTypeName_Public_Static_IEnumerable_1_T_IEnumerable_1_T_String_TypeNameStyle_0, Il2CppClassPointerStore<EnumerableExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000027 RID: 39
		private sealed class MethodInfoStoreGeneric_FirstAssignableToTypeNameOrDefault_Public_Static_T_IEnumerable_1_T_String_TypeNameStyle_0<T>
		{
			// Token: 0x040000E8 RID: 232
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumerableExtensions.NativeMethodInfoPtr_FirstAssignableToTypeNameOrDefault_Public_Static_T_IEnumerable_1_T_String_TypeNameStyle_0, Il2CppClassPointerStore<EnumerableExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000028 RID: 40
		private sealed class MethodInfoStoreGeneric_GetSingleOrDefault_Internal_Static_T_Il2CppReferenceArray_1_Attribute_0<T>
		{
			// Token: 0x040000E9 RID: 233
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumerableExtensions.NativeMethodInfoPtr_GetSingleOrDefault_Internal_Static_T_Il2CppReferenceArray_1_Attribute_0, Il2CppClassPointerStore<EnumerableExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000029 RID: 41
		private sealed class MethodInfoStoreGeneric__GetSingleOrDefault_g__ThrowInvalidOperation_3_0_Internal_Static_Void_0<T>
		{
			// Token: 0x040000EA RID: 234
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumerableExtensions.NativeMethodInfoPtr__GetSingleOrDefault_g__ThrowInvalidOperation_3_0_Internal_Static_Void_0, Il2CppClassPointerStore<EnumerableExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
