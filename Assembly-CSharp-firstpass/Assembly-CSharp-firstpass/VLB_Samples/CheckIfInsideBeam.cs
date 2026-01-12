using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace VLB_Samples
{
	// Token: 0x02000036 RID: 54
	public class CheckIfInsideBeam : MonoBehaviour
	{
		// Token: 0x06000345 RID: 837 RVA: 0x0000EA84 File Offset: 0x0000CC84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1031761, XrefRangeEnd = 1031774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CheckIfInsideBeam.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000346 RID: 838 RVA: 0x0000EAC8 File Offset: 0x0000CCC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1031774, XrefRangeEnd = 1031782, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CheckIfInsideBeam.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000347 RID: 839 RVA: 0x0000EB0C File Offset: 0x0000CD0C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 728924, RefRangeEnd = 728925, XrefRangeStart = 728924, XrefRangeEnd = 728925, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FixedUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CheckIfInsideBeam.NativeMethodInfoPtr_FixedUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000348 RID: 840 RVA: 0x0000EB50 File Offset: 0x0000CD50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1031782, XrefRangeEnd = 1031803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnTriggerStay(Collider trigger)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(trigger);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CheckIfInsideBeam.NativeMethodInfoPtr_OnTriggerStay_Private_Void_Collider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000349 RID: 841 RVA: 0x0000EBAC File Offset: 0x0000CDAC
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CheckIfInsideBeam()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CheckIfInsideBeam>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CheckIfInsideBeam.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600034A RID: 842 RVA: 0x0000EBF8 File Offset: 0x0000CDF8
		// Note: this type is marked as 'beforefieldinit'.
		static CheckIfInsideBeam()
		{
			Il2CppClassPointerStore<CheckIfInsideBeam>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "VLB_Samples", "CheckIfInsideBeam");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CheckIfInsideBeam>.NativeClassPtr);
			CheckIfInsideBeam.NativeFieldInfoPtr_isInsideBeam = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CheckIfInsideBeam>.NativeClassPtr, "isInsideBeam");
			CheckIfInsideBeam.NativeFieldInfoPtr_m_Material = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CheckIfInsideBeam>.NativeClassPtr, "m_Material");
			CheckIfInsideBeam.NativeFieldInfoPtr_m_Collider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CheckIfInsideBeam>.NativeClassPtr, "m_Collider");
			CheckIfInsideBeam.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CheckIfInsideBeam>.NativeClassPtr, 100663574);
			CheckIfInsideBeam.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CheckIfInsideBeam>.NativeClassPtr, 100663575);
			CheckIfInsideBeam.NativeMethodInfoPtr_FixedUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CheckIfInsideBeam>.NativeClassPtr, 100663576);
			CheckIfInsideBeam.NativeMethodInfoPtr_OnTriggerStay_Private_Void_Collider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CheckIfInsideBeam>.NativeClassPtr, 100663577);
			CheckIfInsideBeam.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CheckIfInsideBeam>.NativeClassPtr, 100663578);
		}

		// Token: 0x0600034B RID: 843 RVA: 0x00002F80 File Offset: 0x00001180
		public CheckIfInsideBeam(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x0600034C RID: 844 RVA: 0x0000ECC8 File Offset: 0x0000CEC8
		// (set) Token: 0x0600034D RID: 845 RVA: 0x0000ECF0 File Offset: 0x0000CEF0
		public unsafe bool isInsideBeam
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CheckIfInsideBeam.NativeFieldInfoPtr_isInsideBeam);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CheckIfInsideBeam.NativeFieldInfoPtr_isInsideBeam)) = value;
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x0600034E RID: 846 RVA: 0x0000ED14 File Offset: 0x0000CF14
		// (set) Token: 0x0600034F RID: 847 RVA: 0x0000ED48 File Offset: 0x0000CF48
		public unsafe Material m_Material
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CheckIfInsideBeam.NativeFieldInfoPtr_m_Material);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CheckIfInsideBeam.NativeFieldInfoPtr_m_Material), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000350 RID: 848 RVA: 0x0000ED70 File Offset: 0x0000CF70
		// (set) Token: 0x06000351 RID: 849 RVA: 0x0000EDA4 File Offset: 0x0000CFA4
		public unsafe Collider m_Collider
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CheckIfInsideBeam.NativeFieldInfoPtr_m_Collider);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Collider>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CheckIfInsideBeam.NativeFieldInfoPtr_m_Collider), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400025A RID: 602
		private static readonly IntPtr NativeFieldInfoPtr_isInsideBeam;

		// Token: 0x0400025B RID: 603
		private static readonly IntPtr NativeFieldInfoPtr_m_Material;

		// Token: 0x0400025C RID: 604
		private static readonly IntPtr NativeFieldInfoPtr_m_Collider;

		// Token: 0x0400025D RID: 605
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

		// Token: 0x0400025E RID: 606
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x0400025F RID: 607
		private static readonly IntPtr NativeMethodInfoPtr_FixedUpdate_Private_Void_0;

		// Token: 0x04000260 RID: 608
		private static readonly IntPtr NativeMethodInfoPtr_OnTriggerStay_Private_Void_Collider_0;

		// Token: 0x04000261 RID: 609
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
