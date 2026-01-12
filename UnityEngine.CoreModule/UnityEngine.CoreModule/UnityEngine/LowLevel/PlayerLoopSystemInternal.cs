using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.LowLevel
{
	// Token: 0x0200075E RID: 1886
	public sealed class PlayerLoopSystemInternal : ValueType
	{
		// Token: 0x06002808 RID: 10248 RVA: 0x000800EC File Offset: 0x0007E2EC
		// Note: this type is marked as 'beforefieldinit'.
		static PlayerLoopSystemInternal()
		{
			Il2CppClassPointerStore<PlayerLoopSystemInternal>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.LowLevel", "PlayerLoopSystemInternal");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerLoopSystemInternal>.NativeClassPtr);
			PlayerLoopSystemInternal.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerLoopSystemInternal>.NativeClassPtr, "type");
			PlayerLoopSystemInternal.NativeFieldInfoPtr_updateDelegate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerLoopSystemInternal>.NativeClassPtr, "updateDelegate");
			PlayerLoopSystemInternal.NativeFieldInfoPtr_updateFunction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerLoopSystemInternal>.NativeClassPtr, "updateFunction");
			PlayerLoopSystemInternal.NativeFieldInfoPtr_loopConditionFunction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerLoopSystemInternal>.NativeClassPtr, "loopConditionFunction");
			PlayerLoopSystemInternal.NativeFieldInfoPtr_numSubSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerLoopSystemInternal>.NativeClassPtr, "numSubSystems");
		}

		// Token: 0x06002809 RID: 10249 RVA: 0x00004B12 File Offset: 0x00002D12
		public PlayerLoopSystemInternal(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600280A RID: 10250 RVA: 0x00080180 File Offset: 0x0007E380
		public PlayerLoopSystemInternal()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerLoopSystemInternal>.NativeClassPtr))
		{
		}

		// Token: 0x17000600 RID: 1536
		// (get) Token: 0x0600280B RID: 10251 RVA: 0x00080194 File Offset: 0x0007E394
		// (set) Token: 0x0600280C RID: 10252 RVA: 0x000801C8 File Offset: 0x0007E3C8
		public unsafe Type type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerLoopSystemInternal.NativeFieldInfoPtr_type);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerLoopSystemInternal.NativeFieldInfoPtr_type), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000601 RID: 1537
		// (get) Token: 0x0600280D RID: 10253 RVA: 0x000801F0 File Offset: 0x0007E3F0
		// (set) Token: 0x0600280E RID: 10254 RVA: 0x00080224 File Offset: 0x0007E424
		public unsafe PlayerLoopSystem.UpdateFunction updateDelegate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerLoopSystemInternal.NativeFieldInfoPtr_updateDelegate);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerLoopSystem.UpdateFunction>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerLoopSystemInternal.NativeFieldInfoPtr_updateDelegate), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000602 RID: 1538
		// (get) Token: 0x0600280F RID: 10255 RVA: 0x0008024C File Offset: 0x0007E44C
		// (set) Token: 0x06002810 RID: 10256 RVA: 0x00080274 File Offset: 0x0007E474
		public unsafe IntPtr updateFunction
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerLoopSystemInternal.NativeFieldInfoPtr_updateFunction);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerLoopSystemInternal.NativeFieldInfoPtr_updateFunction)) = value;
			}
		}

		// Token: 0x17000603 RID: 1539
		// (get) Token: 0x06002811 RID: 10257 RVA: 0x00080298 File Offset: 0x0007E498
		// (set) Token: 0x06002812 RID: 10258 RVA: 0x000802C0 File Offset: 0x0007E4C0
		public unsafe IntPtr loopConditionFunction
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerLoopSystemInternal.NativeFieldInfoPtr_loopConditionFunction);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerLoopSystemInternal.NativeFieldInfoPtr_loopConditionFunction)) = value;
			}
		}

		// Token: 0x17000604 RID: 1540
		// (get) Token: 0x06002813 RID: 10259 RVA: 0x000802E4 File Offset: 0x0007E4E4
		// (set) Token: 0x06002814 RID: 10260 RVA: 0x0008030C File Offset: 0x0007E50C
		public unsafe int numSubSystems
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerLoopSystemInternal.NativeFieldInfoPtr_numSubSystems);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerLoopSystemInternal.NativeFieldInfoPtr_numSubSystems)) = value;
			}
		}

		// Token: 0x0400181A RID: 6170
		private static readonly IntPtr NativeFieldInfoPtr_type;

		// Token: 0x0400181B RID: 6171
		private static readonly IntPtr NativeFieldInfoPtr_updateDelegate;

		// Token: 0x0400181C RID: 6172
		private static readonly IntPtr NativeFieldInfoPtr_updateFunction;

		// Token: 0x0400181D RID: 6173
		private static readonly IntPtr NativeFieldInfoPtr_loopConditionFunction;

		// Token: 0x0400181E RID: 6174
		private static readonly IntPtr NativeFieldInfoPtr_numSubSystems;
	}
}
