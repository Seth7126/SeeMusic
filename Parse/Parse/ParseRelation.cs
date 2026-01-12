using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Parse
{
	// Token: 0x0200009A RID: 154
	public sealed class ParseRelation<T> : ParseRelationBase where T : ParseObject
	{
		// Token: 0x06000553 RID: 1363 RVA: 0x0001E1F0 File Offset: 0x0001C3F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1016754, XrefRangeEnd = 1016755, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseRelation(ParseObject parent, string key)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseRelation<T>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parent);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(key);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseRelation<T>.NativeMethodInfoPtr__ctor_Internal_Void_ParseObject_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x0001E26C File Offset: 0x0001C46C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1016755, XrefRangeEnd = 1016756, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseRelation(ParseObject parent, string key, string targetClassName)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseRelation<T>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parent);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(key);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(targetClassName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseRelation<T>.NativeMethodInfoPtr__ctor_Internal_Void_ParseObject_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x0001E300 File Offset: 0x0001C500
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1016756, XrefRangeEnd = 1016758, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Add(T obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = obj;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref obj;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ParseRelation<T>.NativeMethodInfoPtr_Add_Public_Void_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x0001E398 File Offset: 0x0001C598
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1016758, XrefRangeEnd = 1016760, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Remove(T obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = obj;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref obj;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ParseRelation<T>.NativeMethodInfoPtr_Remove_Public_Void_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x06000557 RID: 1367 RVA: 0x0001E430 File Offset: 0x0001C630
		public unsafe ParseQuery<T> Query
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1016760, XrefRangeEnd = 1016761, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseRelation<T>.NativeMethodInfoPtr_get_Query_Public_get_ParseQuery_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<T>>(intPtr3) : null;
			}
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x0001E488 File Offset: 0x0001C688
		// Note: this type is marked as 'beforefieldinit'.
		static ParseRelation()
		{
			Il2CppClassPointerStore<ParseRelation<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Parse.dll", "Parse", "ParseRelation`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseRelation<T>>.NativeClassPtr);
			ParseRelation<T>.NativeMethodInfoPtr__ctor_Internal_Void_ParseObject_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseRelation<T>>.NativeClassPtr, 100663959);
			ParseRelation<T>.NativeMethodInfoPtr__ctor_Internal_Void_ParseObject_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseRelation<T>>.NativeClassPtr, 100663960);
			ParseRelation<T>.NativeMethodInfoPtr_Add_Public_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseRelation<T>>.NativeClassPtr, 100663961);
			ParseRelation<T>.NativeMethodInfoPtr_Remove_Public_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseRelation<T>>.NativeClassPtr, 100663962);
			ParseRelation<T>.NativeMethodInfoPtr_get_Query_Public_get_ParseQuery_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseRelation<T>>.NativeClassPtr, 100663963);
		}

		// Token: 0x06000559 RID: 1369 RVA: 0x0001E557 File Offset: 0x0001C757
		public ParseRelation(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040003E4 RID: 996
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ParseObject_String_0;

		// Token: 0x040003E5 RID: 997
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ParseObject_String_String_0;

		// Token: 0x040003E6 RID: 998
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Void_T_0;

		// Token: 0x040003E7 RID: 999
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_Void_T_0;

		// Token: 0x040003E8 RID: 1000
		private static readonly IntPtr NativeMethodInfoPtr_get_Query_Public_get_ParseQuery_1_T_0;
	}
}
