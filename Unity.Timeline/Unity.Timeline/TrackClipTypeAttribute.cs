using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Timeline
{
	// Token: 0x02000038 RID: 56
	public class TrackClipTypeAttribute : Attribute
	{
		// Token: 0x06000385 RID: 901 RVA: 0x00013D98 File Offset: 0x00011F98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1136011, XrefRangeEnd = 1136013, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TrackClipTypeAttribute(Type clipClass)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TrackClipTypeAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(clipClass);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackClipTypeAttribute.NativeMethodInfoPtr__ctor_Public_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000386 RID: 902 RVA: 0x00013DFC File Offset: 0x00011FFC
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 492325, RefRangeEnd = 492345, XrefRangeStart = 492325, XrefRangeEnd = 492345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TrackClipTypeAttribute(Type clipClass, bool allowAutoCreate)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TrackClipTypeAttribute>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(clipClass);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowAutoCreate;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackClipTypeAttribute.NativeMethodInfoPtr__ctor_Public_Void_Type_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000387 RID: 903 RVA: 0x00013E74 File Offset: 0x00012074
		// Note: this type is marked as 'beforefieldinit'.
		static TrackClipTypeAttribute()
		{
			Il2CppClassPointerStore<TrackClipTypeAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Timeline.dll", "UnityEngine.Timeline", "TrackClipTypeAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TrackClipTypeAttribute>.NativeClassPtr);
			TrackClipTypeAttribute.NativeFieldInfoPtr_inspectedType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackClipTypeAttribute>.NativeClassPtr, "inspectedType");
			TrackClipTypeAttribute.NativeFieldInfoPtr_allowAutoCreate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackClipTypeAttribute>.NativeClassPtr, "allowAutoCreate");
			TrackClipTypeAttribute.NativeMethodInfoPtr__ctor_Public_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackClipTypeAttribute>.NativeClassPtr, 100663796);
			TrackClipTypeAttribute.NativeMethodInfoPtr__ctor_Public_Void_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackClipTypeAttribute>.NativeClassPtr, 100663797);
		}

		// Token: 0x06000388 RID: 904 RVA: 0x0000F988 File Offset: 0x0000DB88
		public TrackClipTypeAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000389 RID: 905 RVA: 0x00013EF4 File Offset: 0x000120F4
		// (set) Token: 0x0600038A RID: 906 RVA: 0x00013F28 File Offset: 0x00012128
		public unsafe Type inspectedType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackClipTypeAttribute.NativeFieldInfoPtr_inspectedType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackClipTypeAttribute.NativeFieldInfoPtr_inspectedType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x0600038B RID: 907 RVA: 0x00013F50 File Offset: 0x00012150
		// (set) Token: 0x0600038C RID: 908 RVA: 0x00013F78 File Offset: 0x00012178
		public unsafe bool allowAutoCreate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackClipTypeAttribute.NativeFieldInfoPtr_allowAutoCreate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackClipTypeAttribute.NativeFieldInfoPtr_allowAutoCreate)) = value;
			}
		}

		// Token: 0x040002D2 RID: 722
		private static readonly IntPtr NativeFieldInfoPtr_inspectedType;

		// Token: 0x040002D3 RID: 723
		private static readonly IntPtr NativeFieldInfoPtr_allowAutoCreate;

		// Token: 0x040002D4 RID: 724
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type_0;

		// Token: 0x040002D5 RID: 725
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type_Boolean_0;
	}
}
