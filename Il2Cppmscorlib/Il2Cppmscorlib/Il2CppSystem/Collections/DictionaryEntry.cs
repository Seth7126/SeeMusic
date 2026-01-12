using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Collections
{
	// Token: 0x020006BC RID: 1724
	[Serializable]
	public sealed class DictionaryEntry : ValueType
	{
		// Token: 0x06005382 RID: 21378 RVA: 0x001C274C File Offset: 0x001C094C
		[CallerCount(141)]
		[CachedScanResults(RefRangeStart = 4319, RefRangeEnd = 4460, XrefRangeStart = 4319, XrefRangeEnd = 4460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DictionaryEntry(Object key, Object value)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DictionaryEntry>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DictionaryEntry.NativeMethodInfoPtr__ctor_Public_Void_Object_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170014F2 RID: 5362
		// (get) Token: 0x06005383 RID: 21379 RVA: 0x001C27CC File Offset: 0x001C09CC
		public unsafe Object Key
		{
			[CallerCount(88)]
			[CachedScanResults(RefRangeStart = 71226, RefRangeEnd = 71314, XrefRangeStart = 71226, XrefRangeEnd = 71314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DictionaryEntry.NativeMethodInfoPtr_get_Key_Public_get_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x170014F3 RID: 5363
		// (get) Token: 0x06005384 RID: 21380 RVA: 0x001C2828 File Offset: 0x001C0A28
		public unsafe Object Value
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 71316, RefRangeEnd = 71318, XrefRangeStart = 71316, XrefRangeEnd = 71318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DictionaryEntry.NativeMethodInfoPtr_get_Value_Public_get_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06005385 RID: 21381 RVA: 0x001C2884 File Offset: 0x001C0A84
		// Note: this type is marked as 'beforefieldinit'.
		static DictionaryEntry()
		{
			Il2CppClassPointerStore<DictionaryEntry>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Collections", "DictionaryEntry");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DictionaryEntry>.NativeClassPtr);
			DictionaryEntry.NativeFieldInfoPtr__key = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DictionaryEntry>.NativeClassPtr, "_key");
			DictionaryEntry.NativeFieldInfoPtr__value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DictionaryEntry>.NativeClassPtr, "_value");
			DictionaryEntry.NativeMethodInfoPtr__ctor_Public_Void_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DictionaryEntry>.NativeClassPtr, 100674388);
			DictionaryEntry.NativeMethodInfoPtr_get_Key_Public_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DictionaryEntry>.NativeClassPtr, 100674389);
			DictionaryEntry.NativeMethodInfoPtr_get_Value_Public_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DictionaryEntry>.NativeClassPtr, 100674390);
		}

		// Token: 0x06005386 RID: 21382 RVA: 0x00007B0B File Offset: 0x00005D0B
		public DictionaryEntry(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06005387 RID: 21383 RVA: 0x001C2918 File Offset: 0x001C0B18
		public DictionaryEntry()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DictionaryEntry>.NativeClassPtr))
		{
		}

		// Token: 0x170014F0 RID: 5360
		// (get) Token: 0x06005388 RID: 21384 RVA: 0x001C292C File Offset: 0x001C0B2C
		// (set) Token: 0x06005389 RID: 21385 RVA: 0x001C2960 File Offset: 0x001C0B60
		public unsafe Object _key
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DictionaryEntry.NativeFieldInfoPtr__key);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DictionaryEntry.NativeFieldInfoPtr__key), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170014F1 RID: 5361
		// (get) Token: 0x0600538A RID: 21386 RVA: 0x001C2988 File Offset: 0x001C0B88
		// (set) Token: 0x0600538B RID: 21387 RVA: 0x001C29BC File Offset: 0x001C0BBC
		public unsafe Object _value
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DictionaryEntry.NativeFieldInfoPtr__value);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DictionaryEntry.NativeFieldInfoPtr__value), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040046B6 RID: 18102
		private static readonly IntPtr NativeFieldInfoPtr__key;

		// Token: 0x040046B7 RID: 18103
		private static readonly IntPtr NativeFieldInfoPtr__value;

		// Token: 0x040046B8 RID: 18104
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_Object_0;

		// Token: 0x040046B9 RID: 18105
		private static readonly IntPtr NativeMethodInfoPtr_get_Key_Public_get_Object_0;

		// Token: 0x040046BA RID: 18106
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_get_Object_0;
	}
}
