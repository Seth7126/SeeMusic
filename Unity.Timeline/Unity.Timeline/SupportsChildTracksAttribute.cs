using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Timeline
{
	// Token: 0x0200003C RID: 60
	public class SupportsChildTracksAttribute : Attribute
	{
		// Token: 0x06000397 RID: 919 RVA: 0x00014198 File Offset: 0x00012398
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 778604, RefRangeEnd = 778609, XrefRangeStart = 778604, XrefRangeEnd = 778609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SupportsChildTracksAttribute(Type childType = null, int levels = 2147483647)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SupportsChildTracksAttribute>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(childType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref levels;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SupportsChildTracksAttribute.NativeMethodInfoPtr__ctor_Public_Void_Type_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000398 RID: 920 RVA: 0x00014210 File Offset: 0x00012410
		// Note: this type is marked as 'beforefieldinit'.
		static SupportsChildTracksAttribute()
		{
			Il2CppClassPointerStore<SupportsChildTracksAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Timeline.dll", "UnityEngine.Timeline", "SupportsChildTracksAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SupportsChildTracksAttribute>.NativeClassPtr);
			SupportsChildTracksAttribute.NativeFieldInfoPtr_childType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SupportsChildTracksAttribute>.NativeClassPtr, "childType");
			SupportsChildTracksAttribute.NativeFieldInfoPtr_levels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SupportsChildTracksAttribute>.NativeClassPtr, "levels");
			SupportsChildTracksAttribute.NativeMethodInfoPtr__ctor_Public_Void_Type_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SupportsChildTracksAttribute>.NativeClassPtr, 100663800);
		}

		// Token: 0x06000399 RID: 921 RVA: 0x0000F988 File Offset: 0x0000DB88
		public SupportsChildTracksAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x0600039A RID: 922 RVA: 0x0001427C File Offset: 0x0001247C
		// (set) Token: 0x0600039B RID: 923 RVA: 0x000142B0 File Offset: 0x000124B0
		public unsafe Type childType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportsChildTracksAttribute.NativeFieldInfoPtr_childType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportsChildTracksAttribute.NativeFieldInfoPtr_childType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x0600039C RID: 924 RVA: 0x000142D8 File Offset: 0x000124D8
		// (set) Token: 0x0600039D RID: 925 RVA: 0x00014300 File Offset: 0x00012500
		public unsafe int levels
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportsChildTracksAttribute.NativeFieldInfoPtr_levels);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportsChildTracksAttribute.NativeFieldInfoPtr_levels)) = value;
			}
		}

		// Token: 0x040002DE RID: 734
		private static readonly IntPtr NativeFieldInfoPtr_childType;

		// Token: 0x040002DF RID: 735
		private static readonly IntPtr NativeFieldInfoPtr_levels;

		// Token: 0x040002E0 RID: 736
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type_Int32_0;
	}
}
