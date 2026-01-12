using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace VLB_Samples
{
	// Token: 0x0200003A RID: 58
	public class Rotater : MonoBehaviour
	{
		// Token: 0x0600037D RID: 893 RVA: 0x0000F6E8 File Offset: 0x0000D8E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1031976, XrefRangeEnd = 1031984, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Rotater.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600037E RID: 894 RVA: 0x0000F72C File Offset: 0x0000D92C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1031984, XrefRangeEnd = 1032088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Rotater()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Rotater>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Rotater.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600037F RID: 895 RVA: 0x0000F778 File Offset: 0x0000D978
		// Note: this type is marked as 'beforefieldinit'.
		static Rotater()
		{
			Il2CppClassPointerStore<Rotater>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "VLB_Samples", "Rotater");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Rotater>.NativeClassPtr);
			Rotater.NativeFieldInfoPtr_EulerSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Rotater>.NativeClassPtr, "EulerSpeed");
			Rotater.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Rotater>.NativeClassPtr, 100663588);
			Rotater.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Rotater>.NativeClassPtr, 100663589);
		}

		// Token: 0x06000380 RID: 896 RVA: 0x00002F80 File Offset: 0x00001180
		public Rotater(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x06000381 RID: 897 RVA: 0x0000F7E4 File Offset: 0x0000D9E4
		// (set) Token: 0x06000382 RID: 898 RVA: 0x0000F80C File Offset: 0x0000DA0C
		public unsafe Vector3 EulerSpeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Rotater.NativeFieldInfoPtr_EulerSpeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Rotater.NativeFieldInfoPtr_EulerSpeed)) = value;
			}
		}

		// Token: 0x04000279 RID: 633
		private static readonly IntPtr NativeFieldInfoPtr_EulerSpeed;

		// Token: 0x0400027A RID: 634
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x0400027B RID: 635
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
