using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace VLB_Samples
{
	// Token: 0x02000035 RID: 53
	public class CameraToggleBeamVisibility : MonoBehaviour
	{
		// Token: 0x0600033F RID: 831 RVA: 0x0000E93C File Offset: 0x0000CB3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1031752, XrefRangeEnd = 1031760, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraToggleBeamVisibility.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000340 RID: 832 RVA: 0x0000E980 File Offset: 0x0000CB80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1031760, XrefRangeEnd = 1031761, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CameraToggleBeamVisibility()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CameraToggleBeamVisibility>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraToggleBeamVisibility.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000341 RID: 833 RVA: 0x0000E9CC File Offset: 0x0000CBCC
		// Note: this type is marked as 'beforefieldinit'.
		static CameraToggleBeamVisibility()
		{
			Il2CppClassPointerStore<CameraToggleBeamVisibility>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "VLB_Samples", "CameraToggleBeamVisibility");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CameraToggleBeamVisibility>.NativeClassPtr);
			CameraToggleBeamVisibility.NativeFieldInfoPtr_m_KeyCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraToggleBeamVisibility>.NativeClassPtr, "m_KeyCode");
			CameraToggleBeamVisibility.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraToggleBeamVisibility>.NativeClassPtr, 100663572);
			CameraToggleBeamVisibility.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraToggleBeamVisibility>.NativeClassPtr, 100663573);
		}

		// Token: 0x06000342 RID: 834 RVA: 0x00002F80 File Offset: 0x00001180
		public CameraToggleBeamVisibility(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000343 RID: 835 RVA: 0x0000EA38 File Offset: 0x0000CC38
		// (set) Token: 0x06000344 RID: 836 RVA: 0x0000EA60 File Offset: 0x0000CC60
		public unsafe KeyCode m_KeyCode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraToggleBeamVisibility.NativeFieldInfoPtr_m_KeyCode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraToggleBeamVisibility.NativeFieldInfoPtr_m_KeyCode)) = value;
			}
		}

		// Token: 0x04000257 RID: 599
		private static readonly IntPtr NativeFieldInfoPtr_m_KeyCode;

		// Token: 0x04000258 RID: 600
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x04000259 RID: 601
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
