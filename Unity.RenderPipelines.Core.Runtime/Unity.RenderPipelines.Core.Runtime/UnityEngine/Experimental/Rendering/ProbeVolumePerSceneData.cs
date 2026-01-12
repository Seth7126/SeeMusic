using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Experimental.Rendering
{
	// Token: 0x02000032 RID: 50
	public class ProbeVolumePerSceneData : MonoBehaviour
	{
		// Token: 0x06000292 RID: 658 RVA: 0x0000CF40 File Offset: 0x0000B140
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 923560, XrefRangeEnd = 923584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnAfterDeserialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeVolumePerSceneData.NativeMethodInfoPtr_OnAfterDeserialize_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000293 RID: 659 RVA: 0x0000CF84 File Offset: 0x0000B184
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 923584, XrefRangeEnd = 923611, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnBeforeSerialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeVolumePerSceneData.NativeMethodInfoPtr_OnBeforeSerialize_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000294 RID: 660 RVA: 0x0000CFC8 File Offset: 0x0000B1C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 923611, XrefRangeEnd = 923615, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StoreAssetForState(ProbeVolumeState state, ProbeVolumeAsset asset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref state;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(asset);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeVolumePerSceneData.NativeMethodInfoPtr_StoreAssetForState_Internal_Void_ProbeVolumeState_ProbeVolumeAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000295 RID: 661 RVA: 0x0000D034 File Offset: 0x0000B234
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 923615, XrefRangeEnd = 923644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InvalidateAllAssets()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeVolumePerSceneData.NativeMethodInfoPtr_InvalidateAllAssets_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000296 RID: 662 RVA: 0x0000D078 File Offset: 0x0000B278
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 923644, XrefRangeEnd = 923648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProbeVolumeAsset GetCurrentStateAsset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeVolumePerSceneData.NativeMethodInfoPtr_GetCurrentStateAsset_Internal_ProbeVolumeAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ProbeVolumeAsset>(intPtr3) : null;
		}

		// Token: 0x06000297 RID: 663 RVA: 0x0000D0D0 File Offset: 0x0000B2D0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 923668, RefRangeEnd = 923670, XrefRangeStart = 923648, XrefRangeEnd = 923668, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void QueueAssetLoading()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeVolumePerSceneData.NativeMethodInfoPtr_QueueAssetLoading_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000298 RID: 664 RVA: 0x0000D114 File Offset: 0x0000B314
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 923690, RefRangeEnd = 923692, XrefRangeStart = 923670, XrefRangeEnd = 923690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void QueueAssetRemoval()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeVolumePerSceneData.NativeMethodInfoPtr_QueueAssetRemoval_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000299 RID: 665 RVA: 0x0000D158 File Offset: 0x0000B358
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 923692, XrefRangeEnd = 923693, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeVolumePerSceneData.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600029A RID: 666 RVA: 0x0000D19C File Offset: 0x0000B39C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 923693, XrefRangeEnd = 923694, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeVolumePerSceneData.NativeMethodInfoPtr_OnDisable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600029B RID: 667 RVA: 0x0000D1E0 File Offset: 0x0000B3E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeVolumePerSceneData.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600029C RID: 668 RVA: 0x0000D224 File Offset: 0x0000B424
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 923694, XrefRangeEnd = 923712, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeVolumePerSceneData.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600029D RID: 669 RVA: 0x0000D268 File Offset: 0x0000B468
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 923712, XrefRangeEnd = 923721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProbeVolumePerSceneData()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProbeVolumePerSceneData>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeVolumePerSceneData.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600029E RID: 670 RVA: 0x0000D2B4 File Offset: 0x0000B4B4
		// Note: this type is marked as 'beforefieldinit'.
		static ProbeVolumePerSceneData()
		{
			Il2CppClassPointerStore<ProbeVolumePerSceneData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Experimental.Rendering", "ProbeVolumePerSceneData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProbeVolumePerSceneData>.NativeClassPtr);
			ProbeVolumePerSceneData.NativeFieldInfoPtr_assets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumePerSceneData>.NativeClassPtr, "assets");
			ProbeVolumePerSceneData.NativeFieldInfoPtr_serializedAssets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumePerSceneData>.NativeClassPtr, "serializedAssets");
			ProbeVolumePerSceneData.NativeFieldInfoPtr_m_CurrentState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumePerSceneData>.NativeClassPtr, "m_CurrentState");
			ProbeVolumePerSceneData.NativeFieldInfoPtr_m_PreviousState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumePerSceneData>.NativeClassPtr, "m_PreviousState");
			ProbeVolumePerSceneData.NativeMethodInfoPtr_OnAfterDeserialize_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeVolumePerSceneData>.NativeClassPtr, 100663511);
			ProbeVolumePerSceneData.NativeMethodInfoPtr_OnBeforeSerialize_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeVolumePerSceneData>.NativeClassPtr, 100663512);
			ProbeVolumePerSceneData.NativeMethodInfoPtr_StoreAssetForState_Internal_Void_ProbeVolumeState_ProbeVolumeAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeVolumePerSceneData>.NativeClassPtr, 100663513);
			ProbeVolumePerSceneData.NativeMethodInfoPtr_InvalidateAllAssets_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeVolumePerSceneData>.NativeClassPtr, 100663514);
			ProbeVolumePerSceneData.NativeMethodInfoPtr_GetCurrentStateAsset_Internal_ProbeVolumeAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeVolumePerSceneData>.NativeClassPtr, 100663515);
			ProbeVolumePerSceneData.NativeMethodInfoPtr_QueueAssetLoading_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeVolumePerSceneData>.NativeClassPtr, 100663516);
			ProbeVolumePerSceneData.NativeMethodInfoPtr_QueueAssetRemoval_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeVolumePerSceneData>.NativeClassPtr, 100663517);
			ProbeVolumePerSceneData.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeVolumePerSceneData>.NativeClassPtr, 100663518);
			ProbeVolumePerSceneData.NativeMethodInfoPtr_OnDisable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeVolumePerSceneData>.NativeClassPtr, 100663519);
			ProbeVolumePerSceneData.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeVolumePerSceneData>.NativeClassPtr, 100663520);
			ProbeVolumePerSceneData.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeVolumePerSceneData>.NativeClassPtr, 100663521);
			ProbeVolumePerSceneData.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeVolumePerSceneData>.NativeClassPtr, 100663522);
		}

		// Token: 0x0600029F RID: 671 RVA: 0x000022B8 File Offset: 0x000004B8
		public ProbeVolumePerSceneData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060002A0 RID: 672 RVA: 0x0000D424 File Offset: 0x0000B624
		// (set) Token: 0x060002A1 RID: 673 RVA: 0x0000D458 File Offset: 0x0000B658
		public unsafe Dictionary<ProbeVolumeState, ProbeVolumeAsset> assets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumePerSceneData.NativeFieldInfoPtr_assets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<ProbeVolumeState, ProbeVolumeAsset>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumePerSceneData.NativeFieldInfoPtr_assets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x060002A2 RID: 674 RVA: 0x0000D480 File Offset: 0x0000B680
		// (set) Token: 0x060002A3 RID: 675 RVA: 0x0000D4B4 File Offset: 0x0000B6B4
		public unsafe List<ProbeVolumePerSceneData.SerializableAssetItem> serializedAssets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumePerSceneData.NativeFieldInfoPtr_serializedAssets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ProbeVolumePerSceneData.SerializableAssetItem>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumePerSceneData.NativeFieldInfoPtr_serializedAssets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x060002A4 RID: 676 RVA: 0x0000D4DC File Offset: 0x0000B6DC
		// (set) Token: 0x060002A5 RID: 677 RVA: 0x0000D504 File Offset: 0x0000B704
		public unsafe ProbeVolumeState m_CurrentState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumePerSceneData.NativeFieldInfoPtr_m_CurrentState);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumePerSceneData.NativeFieldInfoPtr_m_CurrentState)) = value;
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060002A6 RID: 678 RVA: 0x0000D528 File Offset: 0x0000B728
		// (set) Token: 0x060002A7 RID: 679 RVA: 0x0000D550 File Offset: 0x0000B750
		public unsafe ProbeVolumeState m_PreviousState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumePerSceneData.NativeFieldInfoPtr_m_PreviousState);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumePerSceneData.NativeFieldInfoPtr_m_PreviousState)) = value;
			}
		}

		// Token: 0x04000204 RID: 516
		private static readonly IntPtr NativeFieldInfoPtr_assets;

		// Token: 0x04000205 RID: 517
		private static readonly IntPtr NativeFieldInfoPtr_serializedAssets;

		// Token: 0x04000206 RID: 518
		private static readonly IntPtr NativeFieldInfoPtr_m_CurrentState;

		// Token: 0x04000207 RID: 519
		private static readonly IntPtr NativeFieldInfoPtr_m_PreviousState;

		// Token: 0x04000208 RID: 520
		private static readonly IntPtr NativeMethodInfoPtr_OnAfterDeserialize_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000209 RID: 521
		private static readonly IntPtr NativeMethodInfoPtr_OnBeforeSerialize_Public_Virtual_Final_New_Void_0;

		// Token: 0x0400020A RID: 522
		private static readonly IntPtr NativeMethodInfoPtr_StoreAssetForState_Internal_Void_ProbeVolumeState_ProbeVolumeAsset_0;

		// Token: 0x0400020B RID: 523
		private static readonly IntPtr NativeMethodInfoPtr_InvalidateAllAssets_Internal_Void_0;

		// Token: 0x0400020C RID: 524
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentStateAsset_Internal_ProbeVolumeAsset_0;

		// Token: 0x0400020D RID: 525
		private static readonly IntPtr NativeMethodInfoPtr_QueueAssetLoading_Internal_Void_0;

		// Token: 0x0400020E RID: 526
		private static readonly IntPtr NativeMethodInfoPtr_QueueAssetRemoval_Internal_Void_0;

		// Token: 0x0400020F RID: 527
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x04000210 RID: 528
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_0;

		// Token: 0x04000211 RID: 529
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

		// Token: 0x04000212 RID: 530
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x04000213 RID: 531
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000033 RID: 51
		[Serializable]
		public sealed class SerializableAssetItem : ValueType
		{
			// Token: 0x060002A8 RID: 680 RVA: 0x0000D574 File Offset: 0x0000B774
			// Note: this type is marked as 'beforefieldinit'.
			static SerializableAssetItem()
			{
				Il2CppClassPointerStore<ProbeVolumePerSceneData.SerializableAssetItem>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ProbeVolumePerSceneData>.NativeClassPtr, "SerializableAssetItem");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProbeVolumePerSceneData.SerializableAssetItem>.NativeClassPtr);
				ProbeVolumePerSceneData.SerializableAssetItem.NativeFieldInfoPtr_state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumePerSceneData.SerializableAssetItem>.NativeClassPtr, "state");
				ProbeVolumePerSceneData.SerializableAssetItem.NativeFieldInfoPtr_asset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumePerSceneData.SerializableAssetItem>.NativeClassPtr, "asset");
			}

			// Token: 0x060002A9 RID: 681 RVA: 0x0000415B File Offset: 0x0000235B
			public SerializableAssetItem(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060002AA RID: 682 RVA: 0x0000D5C7 File Offset: 0x0000B7C7
			public SerializableAssetItem()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProbeVolumePerSceneData.SerializableAssetItem>.NativeClassPtr))
			{
			}

			// Token: 0x170000D2 RID: 210
			// (get) Token: 0x060002AB RID: 683 RVA: 0x0000D5DC File Offset: 0x0000B7DC
			// (set) Token: 0x060002AC RID: 684 RVA: 0x0000D604 File Offset: 0x0000B804
			public unsafe ProbeVolumeState state
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumePerSceneData.SerializableAssetItem.NativeFieldInfoPtr_state);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumePerSceneData.SerializableAssetItem.NativeFieldInfoPtr_state)) = value;
				}
			}

			// Token: 0x170000D3 RID: 211
			// (get) Token: 0x060002AD RID: 685 RVA: 0x0000D628 File Offset: 0x0000B828
			// (set) Token: 0x060002AE RID: 686 RVA: 0x0000D65C File Offset: 0x0000B85C
			public unsafe ProbeVolumeAsset asset
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumePerSceneData.SerializableAssetItem.NativeFieldInfoPtr_asset);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProbeVolumeAsset>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumePerSceneData.SerializableAssetItem.NativeFieldInfoPtr_asset), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000214 RID: 532
			private static readonly IntPtr NativeFieldInfoPtr_state;

			// Token: 0x04000215 RID: 533
			private static readonly IntPtr NativeFieldInfoPtr_asset;
		}
	}
}
