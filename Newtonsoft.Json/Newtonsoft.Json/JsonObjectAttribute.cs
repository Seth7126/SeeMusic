using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Newtonsoft.Json
{
	// Token: 0x02000022 RID: 34
	public sealed class JsonObjectAttribute : JsonContainerAttribute
	{
		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000B3 RID: 179 RVA: 0x00005230 File Offset: 0x00003430
		public unsafe MemberSerialization MemberSerialization
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 72264, RefRangeEnd = 72267, XrefRangeStart = 72264, XrefRangeEnd = 72267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonObjectAttribute.NativeMethodInfoPtr_get_MemberSerialization_Public_get_MemberSerialization_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00005280 File Offset: 0x00003480
		// Note: this type is marked as 'beforefieldinit'.
		static JsonObjectAttribute()
		{
			Il2CppClassPointerStore<JsonObjectAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json", "JsonObjectAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonObjectAttribute>.NativeClassPtr);
			JsonObjectAttribute.NativeFieldInfoPtr__memberSerialization = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonObjectAttribute>.NativeClassPtr, "_memberSerialization");
			JsonObjectAttribute.NativeFieldInfoPtr__missingMemberHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonObjectAttribute>.NativeClassPtr, "_missingMemberHandling");
			JsonObjectAttribute.NativeFieldInfoPtr__itemRequired = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonObjectAttribute>.NativeClassPtr, "_itemRequired");
			JsonObjectAttribute.NativeFieldInfoPtr__itemNullValueHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonObjectAttribute>.NativeClassPtr, "_itemNullValueHandling");
			JsonObjectAttribute.NativeMethodInfoPtr_get_MemberSerialization_Public_get_MemberSerialization_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonObjectAttribute>.NativeClassPtr, 100663368);
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00002F37 File Offset: 0x00001137
		public JsonObjectAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x00005314 File Offset: 0x00003514
		// (set) Token: 0x060000B7 RID: 183 RVA: 0x0000533C File Offset: 0x0000353C
		public unsafe MemberSerialization _memberSerialization
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonObjectAttribute.NativeFieldInfoPtr__memberSerialization);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonObjectAttribute.NativeFieldInfoPtr__memberSerialization)) = value;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x00005360 File Offset: 0x00003560
		// (set) Token: 0x060000B9 RID: 185 RVA: 0x00005394 File Offset: 0x00003594
		public unsafe Nullable<MissingMemberHandling> _missingMemberHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonObjectAttribute.NativeFieldInfoPtr__missingMemberHandling);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<MissingMemberHandling>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonObjectAttribute.NativeFieldInfoPtr__missingMemberHandling), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000BA RID: 186 RVA: 0x000053BC File Offset: 0x000035BC
		// (set) Token: 0x060000BB RID: 187 RVA: 0x000053F0 File Offset: 0x000035F0
		public unsafe Nullable<Required> _itemRequired
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonObjectAttribute.NativeFieldInfoPtr__itemRequired);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<Required>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonObjectAttribute.NativeFieldInfoPtr__itemRequired), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000BC RID: 188 RVA: 0x00005418 File Offset: 0x00003618
		// (set) Token: 0x060000BD RID: 189 RVA: 0x0000544C File Offset: 0x0000364C
		public unsafe Nullable<NullValueHandling> _itemNullValueHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonObjectAttribute.NativeFieldInfoPtr__itemNullValueHandling);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<NullValueHandling>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonObjectAttribute.NativeFieldInfoPtr__itemNullValueHandling), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000085 RID: 133
		private static readonly IntPtr NativeFieldInfoPtr__memberSerialization;

		// Token: 0x04000086 RID: 134
		private static readonly IntPtr NativeFieldInfoPtr__missingMemberHandling;

		// Token: 0x04000087 RID: 135
		private static readonly IntPtr NativeFieldInfoPtr__itemRequired;

		// Token: 0x04000088 RID: 136
		private static readonly IntPtr NativeFieldInfoPtr__itemNullValueHandling;

		// Token: 0x04000089 RID: 137
		private static readonly IntPtr NativeMethodInfoPtr_get_MemberSerialization_Public_get_MemberSerialization_0;
	}
}
