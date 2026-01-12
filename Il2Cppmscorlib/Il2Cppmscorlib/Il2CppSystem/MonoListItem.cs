using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem
{
	// Token: 0x02000211 RID: 529
	public sealed class MonoListItem : Object
	{
		// Token: 0x06001A37 RID: 6711 RVA: 0x0009F0DC File Offset: 0x0009D2DC
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoListItem()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoListItem>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoListItem.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001A38 RID: 6712 RVA: 0x0009F128 File Offset: 0x0009D328
		// Note: this type is marked as 'beforefieldinit'.
		static MonoListItem()
		{
			Il2CppClassPointerStore<MonoListItem>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "MonoListItem");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoListItem>.NativeClassPtr);
			MonoListItem.NativeFieldInfoPtr_next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoListItem>.NativeClassPtr, "next");
			MonoListItem.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoListItem>.NativeClassPtr, "data");
			MonoListItem.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoListItem>.NativeClassPtr, 100667386);
		}

		// Token: 0x06001A39 RID: 6713 RVA: 0x0000215C File Offset: 0x0000035C
		public MonoListItem(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x06001A3A RID: 6714 RVA: 0x0009F194 File Offset: 0x0009D394
		// (set) Token: 0x06001A3B RID: 6715 RVA: 0x0009F1C8 File Offset: 0x0009D3C8
		public unsafe MonoListItem next
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoListItem.NativeFieldInfoPtr_next);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MonoListItem>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoListItem.NativeFieldInfoPtr_next), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x06001A3C RID: 6716 RVA: 0x0009F1F0 File Offset: 0x0009D3F0
		// (set) Token: 0x06001A3D RID: 6717 RVA: 0x0009F224 File Offset: 0x0009D424
		public unsafe Object data
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoListItem.NativeFieldInfoPtr_data);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoListItem.NativeFieldInfoPtr_data), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001838 RID: 6200
		private static readonly IntPtr NativeFieldInfoPtr_next;

		// Token: 0x04001839 RID: 6201
		private static readonly IntPtr NativeFieldInfoPtr_data;

		// Token: 0x0400183A RID: 6202
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
