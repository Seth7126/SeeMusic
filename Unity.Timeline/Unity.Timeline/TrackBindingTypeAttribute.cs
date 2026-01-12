using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Timeline
{
	// Token: 0x0200003B RID: 59
	public class TrackBindingTypeAttribute : Attribute
	{
		// Token: 0x06000390 RID: 912 RVA: 0x00014020 File Offset: 0x00012220
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1136013, XrefRangeEnd = 1136015, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TrackBindingTypeAttribute(Type type)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TrackBindingTypeAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackBindingTypeAttribute.NativeMethodInfoPtr__ctor_Public_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000391 RID: 913 RVA: 0x00014084 File Offset: 0x00012284
		// Note: this type is marked as 'beforefieldinit'.
		static TrackBindingTypeAttribute()
		{
			Il2CppClassPointerStore<TrackBindingTypeAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Timeline.dll", "UnityEngine.Timeline", "TrackBindingTypeAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TrackBindingTypeAttribute>.NativeClassPtr);
			TrackBindingTypeAttribute.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackBindingTypeAttribute>.NativeClassPtr, "type");
			TrackBindingTypeAttribute.NativeFieldInfoPtr_flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackBindingTypeAttribute>.NativeClassPtr, "flags");
			TrackBindingTypeAttribute.NativeMethodInfoPtr__ctor_Public_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackBindingTypeAttribute>.NativeClassPtr, 100663799);
		}

		// Token: 0x06000392 RID: 914 RVA: 0x0000F988 File Offset: 0x0000DB88
		public TrackBindingTypeAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000393 RID: 915 RVA: 0x000140F0 File Offset: 0x000122F0
		// (set) Token: 0x06000394 RID: 916 RVA: 0x00014124 File Offset: 0x00012324
		public unsafe Type type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackBindingTypeAttribute.NativeFieldInfoPtr_type);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackBindingTypeAttribute.NativeFieldInfoPtr_type), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000395 RID: 917 RVA: 0x0001414C File Offset: 0x0001234C
		// (set) Token: 0x06000396 RID: 918 RVA: 0x00014174 File Offset: 0x00012374
		public unsafe TrackBindingFlags flags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackBindingTypeAttribute.NativeFieldInfoPtr_flags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackBindingTypeAttribute.NativeFieldInfoPtr_flags)) = value;
			}
		}

		// Token: 0x040002DB RID: 731
		private static readonly IntPtr NativeFieldInfoPtr_type;

		// Token: 0x040002DC RID: 732
		private static readonly IntPtr NativeFieldInfoPtr_flags;

		// Token: 0x040002DD RID: 733
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type_0;
	}
}
