using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Timeline
{
	// Token: 0x02000021 RID: 33
	public class TrackColorAttribute : Attribute
	{
		// Token: 0x060002AB RID: 683 RVA: 0x0000F8AC File Offset: 0x0000DAAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1135387, XrefRangeEnd = 1135388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TrackColorAttribute(float r, float g, float b)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TrackColorAttribute>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref r;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref g;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackColorAttribute.NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002AC RID: 684 RVA: 0x0000F930 File Offset: 0x0000DB30
		// Note: this type is marked as 'beforefieldinit'.
		static TrackColorAttribute()
		{
			Il2CppClassPointerStore<TrackColorAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Timeline.dll", "UnityEngine.Timeline", "TrackColorAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TrackColorAttribute>.NativeClassPtr);
			TrackColorAttribute.NativeFieldInfoPtr_m_Color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackColorAttribute>.NativeClassPtr, "m_Color");
			TrackColorAttribute.NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackColorAttribute>.NativeClassPtr, 100663678);
		}

		// Token: 0x060002AD RID: 685 RVA: 0x0000F988 File Offset: 0x0000DB88
		public TrackColorAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060002AE RID: 686 RVA: 0x0000F994 File Offset: 0x0000DB94
		// (set) Token: 0x060002AF RID: 687 RVA: 0x0000F9BC File Offset: 0x0000DBBC
		public unsafe Color m_Color
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackColorAttribute.NativeFieldInfoPtr_m_Color);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackColorAttribute.NativeFieldInfoPtr_m_Color)) = value;
			}
		}

		// Token: 0x04000229 RID: 553
		private static readonly IntPtr NativeFieldInfoPtr_m_Color;

		// Token: 0x0400022A RID: 554
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_0;
	}
}
