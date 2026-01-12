using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace VLB
{
	// Token: 0x0200002A RID: 42
	public class TriggerZone : MonoBehaviour
	{
		// Token: 0x06000238 RID: 568 RVA: 0x0000A108 File Offset: 0x00008308
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1031068, XrefRangeEnd = 1031096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TriggerZone.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000239 RID: 569 RVA: 0x0000A14C File Offset: 0x0000834C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1031096, XrefRangeEnd = 1031097, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TriggerZone()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TriggerZone>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TriggerZone.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600023A RID: 570 RVA: 0x0000A198 File Offset: 0x00008398
		// Note: this type is marked as 'beforefieldinit'.
		static TriggerZone()
		{
			Il2CppClassPointerStore<TriggerZone>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "VLB", "TriggerZone");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TriggerZone>.NativeClassPtr);
			TriggerZone.NativeFieldInfoPtr_setIsTrigger = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TriggerZone>.NativeClassPtr, "setIsTrigger");
			TriggerZone.NativeFieldInfoPtr_rangeMultiplier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TriggerZone>.NativeClassPtr, "rangeMultiplier");
			TriggerZone.NativeFieldInfoPtr_kMeshColliderNumSides = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TriggerZone>.NativeClassPtr, "kMeshColliderNumSides");
			TriggerZone.NativeFieldInfoPtr_m_Mesh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TriggerZone>.NativeClassPtr, "m_Mesh");
			TriggerZone.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TriggerZone>.NativeClassPtr, 100663459);
			TriggerZone.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TriggerZone>.NativeClassPtr, 100663460);
		}

		// Token: 0x0600023B RID: 571 RVA: 0x00002F80 File Offset: 0x00001180
		public TriggerZone(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x0600023C RID: 572 RVA: 0x0000A240 File Offset: 0x00008440
		// (set) Token: 0x0600023D RID: 573 RVA: 0x0000A268 File Offset: 0x00008468
		public unsafe bool setIsTrigger
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TriggerZone.NativeFieldInfoPtr_setIsTrigger);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TriggerZone.NativeFieldInfoPtr_setIsTrigger)) = value;
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x0600023E RID: 574 RVA: 0x0000A28C File Offset: 0x0000848C
		// (set) Token: 0x0600023F RID: 575 RVA: 0x0000A2B4 File Offset: 0x000084B4
		public unsafe float rangeMultiplier
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TriggerZone.NativeFieldInfoPtr_rangeMultiplier);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TriggerZone.NativeFieldInfoPtr_rangeMultiplier)) = value;
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000240 RID: 576 RVA: 0x0000A2D8 File Offset: 0x000084D8
		// (set) Token: 0x06000241 RID: 577 RVA: 0x0000A2F6 File Offset: 0x000084F6
		public unsafe static int kMeshColliderNumSides
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TriggerZone.NativeFieldInfoPtr_kMeshColliderNumSides, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TriggerZone.NativeFieldInfoPtr_kMeshColliderNumSides, (void*)(&value));
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000242 RID: 578 RVA: 0x0000A308 File Offset: 0x00008508
		// (set) Token: 0x06000243 RID: 579 RVA: 0x0000A33C File Offset: 0x0000853C
		public unsafe Mesh m_Mesh
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TriggerZone.NativeFieldInfoPtr_m_Mesh);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TriggerZone.NativeFieldInfoPtr_m_Mesh), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000199 RID: 409
		private static readonly IntPtr NativeFieldInfoPtr_setIsTrigger;

		// Token: 0x0400019A RID: 410
		private static readonly IntPtr NativeFieldInfoPtr_rangeMultiplier;

		// Token: 0x0400019B RID: 411
		private static readonly IntPtr NativeFieldInfoPtr_kMeshColliderNumSides;

		// Token: 0x0400019C RID: 412
		private static readonly IntPtr NativeFieldInfoPtr_m_Mesh;

		// Token: 0x0400019D RID: 413
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x0400019E RID: 414
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
