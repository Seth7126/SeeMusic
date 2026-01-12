using System;
using System.Reflection;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Collections.ObjectModel;

namespace Newtonsoft.Json.Linq
{
	// Token: 0x02000112 RID: 274
	[DefaultMember("Item")]
	public class JPropertyKeyedCollection : Collection<JToken>
	{
		// Token: 0x06000DC5 RID: 3525 RVA: 0x0004DDE8 File Offset: 0x0004BFE8
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 895869, RefRangeEnd = 895875, XrefRangeStart = 895859, XrefRangeEnd = 895869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JPropertyKeyedCollection()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JPropertyKeyedCollection>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JPropertyKeyedCollection.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000DC6 RID: 3526 RVA: 0x0004DE34 File Offset: 0x0004C034
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 895875, XrefRangeEnd = 895880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddKey(string key, JToken item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(item);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JPropertyKeyedCollection.NativeMethodInfoPtr_AddKey_Private_Void_String_JToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000DC7 RID: 3527 RVA: 0x0004DEA8 File Offset: 0x0004C0A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 895880, XrefRangeEnd = 895886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ClearItems()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JPropertyKeyedCollection.NativeMethodInfoPtr_ClearItems_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000DC8 RID: 3528 RVA: 0x0004DEF8 File Offset: 0x0004C0F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 895886, XrefRangeEnd = 895887, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Contains(string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JPropertyKeyedCollection.NativeMethodInfoPtr_Contains_Public_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000DC9 RID: 3529 RVA: 0x0004DF60 File Offset: 0x0004C160
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 895898, RefRangeEnd = 895903, XrefRangeStart = 895887, XrefRangeEnd = 895898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnsureDictionary()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JPropertyKeyedCollection.NativeMethodInfoPtr_EnsureDictionary_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000DCA RID: 3530 RVA: 0x0004DFA4 File Offset: 0x0004C1A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 895903, XrefRangeEnd = 895905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetKeyForItem(JToken item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JPropertyKeyedCollection.NativeMethodInfoPtr_GetKeyForItem_Private_String_JToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000DCB RID: 3531 RVA: 0x0004E008 File Offset: 0x0004C208
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 895905, XrefRangeEnd = 895916, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void InsertItem(int index, JToken item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(item);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JPropertyKeyedCollection.NativeMethodInfoPtr_InsertItem_Protected_Virtual_Void_Int32_JToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000DCC RID: 3532 RVA: 0x0004E080 File Offset: 0x0004C280
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 895916, XrefRangeEnd = 895930, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void RemoveItem(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JPropertyKeyedCollection.NativeMethodInfoPtr_RemoveItem_Protected_Virtual_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000DCD RID: 3533 RVA: 0x0004E0E0 File Offset: 0x0004C2E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 895930, XrefRangeEnd = 895933, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveKey(string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JPropertyKeyedCollection.NativeMethodInfoPtr_RemoveKey_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000DCE RID: 3534 RVA: 0x0004E13C File Offset: 0x0004C33C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 895933, XrefRangeEnd = 895966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetItem(int index, JToken item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(item);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JPropertyKeyedCollection.NativeMethodInfoPtr_SetItem_Protected_Virtual_Void_Int32_JToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000DCF RID: 3535 RVA: 0x0004E1B4 File Offset: 0x0004C3B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 895966, XrefRangeEnd = 895970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGetValue(string key, out JToken value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(JPropertyKeyedCollection.NativeMethodInfoPtr_TryGetValue_Public_Boolean_String_byref_JToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			value = ((intPtr4 == 0) ? null : new JToken(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x06000DD0 RID: 3536 RVA: 0x0004E24C File Offset: 0x0004C44C
		public unsafe ICollection<string> Keys
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 895970, XrefRangeEnd = 895975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JPropertyKeyedCollection.NativeMethodInfoPtr_get_Keys_Public_get_ICollection_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICollection<string>>(intPtr3) : null;
			}
		}

		// Token: 0x06000DD1 RID: 3537 RVA: 0x0004E2A4 File Offset: 0x0004C4A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 895975, XrefRangeEnd = 895982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int IndexOfReference(JToken t)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JPropertyKeyedCollection.NativeMethodInfoPtr_IndexOfReference_Public_Int32_JToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000DD2 RID: 3538 RVA: 0x0004E30C File Offset: 0x0004C50C
		// Note: this type is marked as 'beforefieldinit'.
		static JPropertyKeyedCollection()
		{
			Il2CppClassPointerStore<JPropertyKeyedCollection>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Linq", "JPropertyKeyedCollection");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JPropertyKeyedCollection>.NativeClassPtr);
			JPropertyKeyedCollection.NativeFieldInfoPtr_Comparer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JPropertyKeyedCollection>.NativeClassPtr, "Comparer");
			JPropertyKeyedCollection.NativeFieldInfoPtr__dictionary = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JPropertyKeyedCollection>.NativeClassPtr, "_dictionary");
			JPropertyKeyedCollection.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JPropertyKeyedCollection>.NativeClassPtr, 100665141);
			JPropertyKeyedCollection.NativeMethodInfoPtr_AddKey_Private_Void_String_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JPropertyKeyedCollection>.NativeClassPtr, 100665142);
			JPropertyKeyedCollection.NativeMethodInfoPtr_ClearItems_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JPropertyKeyedCollection>.NativeClassPtr, 100665143);
			JPropertyKeyedCollection.NativeMethodInfoPtr_Contains_Public_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JPropertyKeyedCollection>.NativeClassPtr, 100665144);
			JPropertyKeyedCollection.NativeMethodInfoPtr_EnsureDictionary_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JPropertyKeyedCollection>.NativeClassPtr, 100665145);
			JPropertyKeyedCollection.NativeMethodInfoPtr_GetKeyForItem_Private_String_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JPropertyKeyedCollection>.NativeClassPtr, 100665146);
			JPropertyKeyedCollection.NativeMethodInfoPtr_InsertItem_Protected_Virtual_Void_Int32_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JPropertyKeyedCollection>.NativeClassPtr, 100665147);
			JPropertyKeyedCollection.NativeMethodInfoPtr_RemoveItem_Protected_Virtual_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JPropertyKeyedCollection>.NativeClassPtr, 100665148);
			JPropertyKeyedCollection.NativeMethodInfoPtr_RemoveKey_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JPropertyKeyedCollection>.NativeClassPtr, 100665149);
			JPropertyKeyedCollection.NativeMethodInfoPtr_SetItem_Protected_Virtual_Void_Int32_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JPropertyKeyedCollection>.NativeClassPtr, 100665150);
			JPropertyKeyedCollection.NativeMethodInfoPtr_TryGetValue_Public_Boolean_String_byref_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JPropertyKeyedCollection>.NativeClassPtr, 100665151);
			JPropertyKeyedCollection.NativeMethodInfoPtr_get_Keys_Public_get_ICollection_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JPropertyKeyedCollection>.NativeClassPtr, 100665152);
			JPropertyKeyedCollection.NativeMethodInfoPtr_IndexOfReference_Public_Int32_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JPropertyKeyedCollection>.NativeClassPtr, 100665153);
		}

		// Token: 0x06000DD3 RID: 3539 RVA: 0x0004E468 File Offset: 0x0004C668
		public JPropertyKeyedCollection(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x06000DD4 RID: 3540 RVA: 0x0004E474 File Offset: 0x0004C674
		// (set) Token: 0x06000DD5 RID: 3541 RVA: 0x0004E49F File Offset: 0x0004C69F
		public unsafe static IEqualityComparer<string> Comparer
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(JPropertyKeyedCollection.NativeFieldInfoPtr_Comparer, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEqualityComparer<string>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(JPropertyKeyedCollection.NativeFieldInfoPtr_Comparer, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x06000DD6 RID: 3542 RVA: 0x0004E4B4 File Offset: 0x0004C6B4
		// (set) Token: 0x06000DD7 RID: 3543 RVA: 0x0004E4E8 File Offset: 0x0004C6E8
		public unsafe Dictionary<string, JToken> _dictionary
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JPropertyKeyedCollection.NativeFieldInfoPtr__dictionary);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, JToken>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JPropertyKeyedCollection.NativeFieldInfoPtr__dictionary), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000A86 RID: 2694
		private static readonly IntPtr NativeFieldInfoPtr_Comparer;

		// Token: 0x04000A87 RID: 2695
		private static readonly IntPtr NativeFieldInfoPtr__dictionary;

		// Token: 0x04000A88 RID: 2696
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000A89 RID: 2697
		private static readonly IntPtr NativeMethodInfoPtr_AddKey_Private_Void_String_JToken_0;

		// Token: 0x04000A8A RID: 2698
		private static readonly IntPtr NativeMethodInfoPtr_ClearItems_Protected_Virtual_Void_0;

		// Token: 0x04000A8B RID: 2699
		private static readonly IntPtr NativeMethodInfoPtr_Contains_Public_Boolean_String_0;

		// Token: 0x04000A8C RID: 2700
		private static readonly IntPtr NativeMethodInfoPtr_EnsureDictionary_Private_Void_0;

		// Token: 0x04000A8D RID: 2701
		private static readonly IntPtr NativeMethodInfoPtr_GetKeyForItem_Private_String_JToken_0;

		// Token: 0x04000A8E RID: 2702
		private static readonly IntPtr NativeMethodInfoPtr_InsertItem_Protected_Virtual_Void_Int32_JToken_0;

		// Token: 0x04000A8F RID: 2703
		private static readonly IntPtr NativeMethodInfoPtr_RemoveItem_Protected_Virtual_Void_Int32_0;

		// Token: 0x04000A90 RID: 2704
		private static readonly IntPtr NativeMethodInfoPtr_RemoveKey_Private_Void_String_0;

		// Token: 0x04000A91 RID: 2705
		private static readonly IntPtr NativeMethodInfoPtr_SetItem_Protected_Virtual_Void_Int32_JToken_0;

		// Token: 0x04000A92 RID: 2706
		private static readonly IntPtr NativeMethodInfoPtr_TryGetValue_Public_Boolean_String_byref_JToken_0;

		// Token: 0x04000A93 RID: 2707
		private static readonly IntPtr NativeMethodInfoPtr_get_Keys_Public_get_ICollection_1_String_0;

		// Token: 0x04000A94 RID: 2708
		private static readonly IntPtr NativeMethodInfoPtr_IndexOfReference_Public_Int32_JToken_0;
	}
}
