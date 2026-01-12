using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Unity.Profiling;

namespace TMPro
{
	// Token: 0x020000AD RID: 173
	public class TMP_UpdateManager : Object
	{
		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x06000FCD RID: 4045 RVA: 0x00049260 File Offset: 0x00047460
		public unsafe static TMP_UpdateManager instance
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 920749, RefRangeEnd = 920757, XrefRangeStart = 920735, XrefRangeEnd = 920749, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_UpdateManager.NativeMethodInfoPtr_get_instance_Private_Static_get_TMP_UpdateManager_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TMP_UpdateManager>(intPtr3) : null;
			}
		}

		// Token: 0x06000FCE RID: 4046 RVA: 0x000492A8 File Offset: 0x000474A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 920810, RefRangeEnd = 920811, XrefRangeStart = 920757, XrefRangeEnd = 920810, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TMP_UpdateManager()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TMP_UpdateManager>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_UpdateManager.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FCF RID: 4047 RVA: 0x000492F4 File Offset: 0x000474F4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 920825, RefRangeEnd = 920829, XrefRangeStart = 920811, XrefRangeEnd = 920825, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RegisterTextObjectForUpdate(TMP_Text textObject)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(textObject);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_UpdateManager.NativeMethodInfoPtr_RegisterTextObjectForUpdate_Internal_Static_Void_TMP_Text_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FD0 RID: 4048 RVA: 0x00049340 File Offset: 0x00047540
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 920829, XrefRangeEnd = 920839, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InternalRegisterTextObjectForUpdate(TMP_Text textObject)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(textObject);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_UpdateManager.NativeMethodInfoPtr_InternalRegisterTextObjectForUpdate_Private_Void_TMP_Text_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FD1 RID: 4049 RVA: 0x0004939C File Offset: 0x0004759C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 920853, RefRangeEnd = 920854, XrefRangeStart = 920839, XrefRangeEnd = 920853, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RegisterTextElementForLayoutRebuild(TMP_Text element)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_UpdateManager.NativeMethodInfoPtr_RegisterTextElementForLayoutRebuild_Public_Static_Void_TMP_Text_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FD2 RID: 4050 RVA: 0x000493E8 File Offset: 0x000475E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 920854, XrefRangeEnd = 920864, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InternalRegisterTextElementForLayoutRebuild(TMP_Text element)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_UpdateManager.NativeMethodInfoPtr_InternalRegisterTextElementForLayoutRebuild_Private_Void_TMP_Text_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FD3 RID: 4051 RVA: 0x00049444 File Offset: 0x00047644
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 920878, RefRangeEnd = 920879, XrefRangeStart = 920864, XrefRangeEnd = 920878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RegisterTextElementForGraphicRebuild(TMP_Text element)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_UpdateManager.NativeMethodInfoPtr_RegisterTextElementForGraphicRebuild_Public_Static_Void_TMP_Text_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FD4 RID: 4052 RVA: 0x00049490 File Offset: 0x00047690
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 920879, XrefRangeEnd = 920889, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InternalRegisterTextElementForGraphicRebuild(TMP_Text element)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_UpdateManager.NativeMethodInfoPtr_InternalRegisterTextElementForGraphicRebuild_Private_Void_TMP_Text_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FD5 RID: 4053 RVA: 0x000494EC File Offset: 0x000476EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 920903, RefRangeEnd = 920904, XrefRangeStart = 920889, XrefRangeEnd = 920903, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RegisterTextElementForCullingUpdate(TMP_Text element)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_UpdateManager.NativeMethodInfoPtr_RegisterTextElementForCullingUpdate_Public_Static_Void_TMP_Text_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FD6 RID: 4054 RVA: 0x00049538 File Offset: 0x00047738
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 920904, XrefRangeEnd = 920914, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InternalRegisterTextElementForCullingUpdate(TMP_Text element)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_UpdateManager.NativeMethodInfoPtr_InternalRegisterTextElementForCullingUpdate_Private_Void_TMP_Text_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FD7 RID: 4055 RVA: 0x00049594 File Offset: 0x00047794
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 920914, XrefRangeEnd = 920915, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnCameraPreCull()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_UpdateManager.NativeMethodInfoPtr_OnCameraPreCull_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FD8 RID: 4056 RVA: 0x000495D8 File Offset: 0x000477D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 920940, RefRangeEnd = 920941, XrefRangeStart = 920915, XrefRangeEnd = 920940, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DoRebuilds()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_UpdateManager.NativeMethodInfoPtr_DoRebuilds_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FD9 RID: 4057 RVA: 0x0004961C File Offset: 0x0004781C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 920974, RefRangeEnd = 920980, XrefRangeStart = 920941, XrefRangeEnd = 920974, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UnRegisterTextObjectForUpdate(TMP_Text textObject)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(textObject);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_UpdateManager.NativeMethodInfoPtr_UnRegisterTextObjectForUpdate_Internal_Static_Void_TMP_Text_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FDA RID: 4058 RVA: 0x00049668 File Offset: 0x00047868
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 921008, RefRangeEnd = 921010, XrefRangeStart = 920980, XrefRangeEnd = 921008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UnRegisterTextElementForRebuild(TMP_Text element)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_UpdateManager.NativeMethodInfoPtr_UnRegisterTextElementForRebuild_Public_Static_Void_TMP_Text_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FDB RID: 4059 RVA: 0x000496B4 File Offset: 0x000478B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 921010, XrefRangeEnd = 921018, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InternalUnRegisterTextElementForGraphicRebuild(TMP_Text element)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_UpdateManager.NativeMethodInfoPtr_InternalUnRegisterTextElementForGraphicRebuild_Private_Void_TMP_Text_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FDC RID: 4060 RVA: 0x00049710 File Offset: 0x00047910
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 921018, XrefRangeEnd = 921026, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InternalUnRegisterTextElementForLayoutRebuild(TMP_Text element)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_UpdateManager.NativeMethodInfoPtr_InternalUnRegisterTextElementForLayoutRebuild_Private_Void_TMP_Text_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FDD RID: 4061 RVA: 0x0004976C File Offset: 0x0004796C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 921026, XrefRangeEnd = 921034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InternalUnRegisterTextObjectForUpdate(TMP_Text textObject)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(textObject);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_UpdateManager.NativeMethodInfoPtr_InternalUnRegisterTextObjectForUpdate_Private_Void_TMP_Text_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FDE RID: 4062 RVA: 0x000497C8 File Offset: 0x000479C8
		// Note: this type is marked as 'beforefieldinit'.
		static TMP_UpdateManager()
		{
			Il2CppClassPointerStore<TMP_UpdateManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "TMP_UpdateManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TMP_UpdateManager>.NativeClassPtr);
			TMP_UpdateManager.NativeFieldInfoPtr_s_Instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_UpdateManager>.NativeClassPtr, "s_Instance");
			TMP_UpdateManager.NativeFieldInfoPtr_m_LayoutQueueLookup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_UpdateManager>.NativeClassPtr, "m_LayoutQueueLookup");
			TMP_UpdateManager.NativeFieldInfoPtr_m_LayoutRebuildQueue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_UpdateManager>.NativeClassPtr, "m_LayoutRebuildQueue");
			TMP_UpdateManager.NativeFieldInfoPtr_m_GraphicQueueLookup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_UpdateManager>.NativeClassPtr, "m_GraphicQueueLookup");
			TMP_UpdateManager.NativeFieldInfoPtr_m_GraphicRebuildQueue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_UpdateManager>.NativeClassPtr, "m_GraphicRebuildQueue");
			TMP_UpdateManager.NativeFieldInfoPtr_m_InternalUpdateLookup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_UpdateManager>.NativeClassPtr, "m_InternalUpdateLookup");
			TMP_UpdateManager.NativeFieldInfoPtr_m_InternalUpdateQueue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_UpdateManager>.NativeClassPtr, "m_InternalUpdateQueue");
			TMP_UpdateManager.NativeFieldInfoPtr_m_CullingUpdateLookup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_UpdateManager>.NativeClassPtr, "m_CullingUpdateLookup");
			TMP_UpdateManager.NativeFieldInfoPtr_m_CullingUpdateQueue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_UpdateManager>.NativeClassPtr, "m_CullingUpdateQueue");
			TMP_UpdateManager.NativeFieldInfoPtr_k_RegisterTextObjectForUpdateMarker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_UpdateManager>.NativeClassPtr, "k_RegisterTextObjectForUpdateMarker");
			TMP_UpdateManager.NativeFieldInfoPtr_k_RegisterTextElementForGraphicRebuildMarker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_UpdateManager>.NativeClassPtr, "k_RegisterTextElementForGraphicRebuildMarker");
			TMP_UpdateManager.NativeFieldInfoPtr_k_RegisterTextElementForCullingUpdateMarker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_UpdateManager>.NativeClassPtr, "k_RegisterTextElementForCullingUpdateMarker");
			TMP_UpdateManager.NativeFieldInfoPtr_k_UnregisterTextObjectForUpdateMarker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_UpdateManager>.NativeClassPtr, "k_UnregisterTextObjectForUpdateMarker");
			TMP_UpdateManager.NativeFieldInfoPtr_k_UnregisterTextElementForGraphicRebuildMarker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_UpdateManager>.NativeClassPtr, "k_UnregisterTextElementForGraphicRebuildMarker");
			TMP_UpdateManager.NativeMethodInfoPtr_get_instance_Private_Static_get_TMP_UpdateManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_UpdateManager>.NativeClassPtr, 100664882);
			TMP_UpdateManager.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_UpdateManager>.NativeClassPtr, 100664883);
			TMP_UpdateManager.NativeMethodInfoPtr_RegisterTextObjectForUpdate_Internal_Static_Void_TMP_Text_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_UpdateManager>.NativeClassPtr, 100664884);
			TMP_UpdateManager.NativeMethodInfoPtr_InternalRegisterTextObjectForUpdate_Private_Void_TMP_Text_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_UpdateManager>.NativeClassPtr, 100664885);
			TMP_UpdateManager.NativeMethodInfoPtr_RegisterTextElementForLayoutRebuild_Public_Static_Void_TMP_Text_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_UpdateManager>.NativeClassPtr, 100664886);
			TMP_UpdateManager.NativeMethodInfoPtr_InternalRegisterTextElementForLayoutRebuild_Private_Void_TMP_Text_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_UpdateManager>.NativeClassPtr, 100664887);
			TMP_UpdateManager.NativeMethodInfoPtr_RegisterTextElementForGraphicRebuild_Public_Static_Void_TMP_Text_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_UpdateManager>.NativeClassPtr, 100664888);
			TMP_UpdateManager.NativeMethodInfoPtr_InternalRegisterTextElementForGraphicRebuild_Private_Void_TMP_Text_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_UpdateManager>.NativeClassPtr, 100664889);
			TMP_UpdateManager.NativeMethodInfoPtr_RegisterTextElementForCullingUpdate_Public_Static_Void_TMP_Text_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_UpdateManager>.NativeClassPtr, 100664890);
			TMP_UpdateManager.NativeMethodInfoPtr_InternalRegisterTextElementForCullingUpdate_Private_Void_TMP_Text_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_UpdateManager>.NativeClassPtr, 100664891);
			TMP_UpdateManager.NativeMethodInfoPtr_OnCameraPreCull_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_UpdateManager>.NativeClassPtr, 100664892);
			TMP_UpdateManager.NativeMethodInfoPtr_DoRebuilds_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_UpdateManager>.NativeClassPtr, 100664893);
			TMP_UpdateManager.NativeMethodInfoPtr_UnRegisterTextObjectForUpdate_Internal_Static_Void_TMP_Text_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_UpdateManager>.NativeClassPtr, 100664894);
			TMP_UpdateManager.NativeMethodInfoPtr_UnRegisterTextElementForRebuild_Public_Static_Void_TMP_Text_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_UpdateManager>.NativeClassPtr, 100664895);
			TMP_UpdateManager.NativeMethodInfoPtr_InternalUnRegisterTextElementForGraphicRebuild_Private_Void_TMP_Text_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_UpdateManager>.NativeClassPtr, 100664896);
			TMP_UpdateManager.NativeMethodInfoPtr_InternalUnRegisterTextElementForLayoutRebuild_Private_Void_TMP_Text_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_UpdateManager>.NativeClassPtr, 100664897);
			TMP_UpdateManager.NativeMethodInfoPtr_InternalUnRegisterTextObjectForUpdate_Private_Void_TMP_Text_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_UpdateManager>.NativeClassPtr, 100664898);
		}

		// Token: 0x06000FDF RID: 4063 RVA: 0x00002240 File Offset: 0x00000440
		public TMP_UpdateManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x06000FE0 RID: 4064 RVA: 0x00049A64 File Offset: 0x00047C64
		// (set) Token: 0x06000FE1 RID: 4065 RVA: 0x00049A8F File Offset: 0x00047C8F
		public unsafe static TMP_UpdateManager s_Instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TMP_UpdateManager.NativeFieldInfoPtr_s_Instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_UpdateManager>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_UpdateManager.NativeFieldInfoPtr_s_Instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005BE RID: 1470
		// (get) Token: 0x06000FE2 RID: 4066 RVA: 0x00049AA4 File Offset: 0x00047CA4
		// (set) Token: 0x06000FE3 RID: 4067 RVA: 0x00049AD8 File Offset: 0x00047CD8
		public unsafe HashSet<int> m_LayoutQueueLookup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_UpdateManager.NativeFieldInfoPtr_m_LayoutQueueLookup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_UpdateManager.NativeFieldInfoPtr_m_LayoutQueueLookup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005BF RID: 1471
		// (get) Token: 0x06000FE4 RID: 4068 RVA: 0x00049B00 File Offset: 0x00047D00
		// (set) Token: 0x06000FE5 RID: 4069 RVA: 0x00049B34 File Offset: 0x00047D34
		public unsafe List<TMP_Text> m_LayoutRebuildQueue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_UpdateManager.NativeFieldInfoPtr_m_LayoutRebuildQueue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<TMP_Text>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_UpdateManager.NativeFieldInfoPtr_m_LayoutRebuildQueue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005C0 RID: 1472
		// (get) Token: 0x06000FE6 RID: 4070 RVA: 0x00049B5C File Offset: 0x00047D5C
		// (set) Token: 0x06000FE7 RID: 4071 RVA: 0x00049B90 File Offset: 0x00047D90
		public unsafe HashSet<int> m_GraphicQueueLookup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_UpdateManager.NativeFieldInfoPtr_m_GraphicQueueLookup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_UpdateManager.NativeFieldInfoPtr_m_GraphicQueueLookup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005C1 RID: 1473
		// (get) Token: 0x06000FE8 RID: 4072 RVA: 0x00049BB8 File Offset: 0x00047DB8
		// (set) Token: 0x06000FE9 RID: 4073 RVA: 0x00049BEC File Offset: 0x00047DEC
		public unsafe List<TMP_Text> m_GraphicRebuildQueue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_UpdateManager.NativeFieldInfoPtr_m_GraphicRebuildQueue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<TMP_Text>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_UpdateManager.NativeFieldInfoPtr_m_GraphicRebuildQueue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005C2 RID: 1474
		// (get) Token: 0x06000FEA RID: 4074 RVA: 0x00049C14 File Offset: 0x00047E14
		// (set) Token: 0x06000FEB RID: 4075 RVA: 0x00049C48 File Offset: 0x00047E48
		public unsafe HashSet<int> m_InternalUpdateLookup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_UpdateManager.NativeFieldInfoPtr_m_InternalUpdateLookup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_UpdateManager.NativeFieldInfoPtr_m_InternalUpdateLookup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005C3 RID: 1475
		// (get) Token: 0x06000FEC RID: 4076 RVA: 0x00049C70 File Offset: 0x00047E70
		// (set) Token: 0x06000FED RID: 4077 RVA: 0x00049CA4 File Offset: 0x00047EA4
		public unsafe List<TMP_Text> m_InternalUpdateQueue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_UpdateManager.NativeFieldInfoPtr_m_InternalUpdateQueue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<TMP_Text>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_UpdateManager.NativeFieldInfoPtr_m_InternalUpdateQueue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005C4 RID: 1476
		// (get) Token: 0x06000FEE RID: 4078 RVA: 0x00049CCC File Offset: 0x00047ECC
		// (set) Token: 0x06000FEF RID: 4079 RVA: 0x00049D00 File Offset: 0x00047F00
		public unsafe HashSet<int> m_CullingUpdateLookup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_UpdateManager.NativeFieldInfoPtr_m_CullingUpdateLookup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_UpdateManager.NativeFieldInfoPtr_m_CullingUpdateLookup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005C5 RID: 1477
		// (get) Token: 0x06000FF0 RID: 4080 RVA: 0x00049D28 File Offset: 0x00047F28
		// (set) Token: 0x06000FF1 RID: 4081 RVA: 0x00049D5C File Offset: 0x00047F5C
		public unsafe List<TMP_Text> m_CullingUpdateQueue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_UpdateManager.NativeFieldInfoPtr_m_CullingUpdateQueue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<TMP_Text>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_UpdateManager.NativeFieldInfoPtr_m_CullingUpdateQueue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005C6 RID: 1478
		// (get) Token: 0x06000FF2 RID: 4082 RVA: 0x00049D84 File Offset: 0x00047F84
		// (set) Token: 0x06000FF3 RID: 4083 RVA: 0x00049DA2 File Offset: 0x00047FA2
		public unsafe static ProfilerMarker k_RegisterTextObjectForUpdateMarker
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(TMP_UpdateManager.NativeFieldInfoPtr_k_RegisterTextObjectForUpdateMarker, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_UpdateManager.NativeFieldInfoPtr_k_RegisterTextObjectForUpdateMarker, (void*)(&value));
			}
		}

		// Token: 0x170005C7 RID: 1479
		// (get) Token: 0x06000FF4 RID: 4084 RVA: 0x00049DB4 File Offset: 0x00047FB4
		// (set) Token: 0x06000FF5 RID: 4085 RVA: 0x00049DD2 File Offset: 0x00047FD2
		public unsafe static ProfilerMarker k_RegisterTextElementForGraphicRebuildMarker
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(TMP_UpdateManager.NativeFieldInfoPtr_k_RegisterTextElementForGraphicRebuildMarker, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_UpdateManager.NativeFieldInfoPtr_k_RegisterTextElementForGraphicRebuildMarker, (void*)(&value));
			}
		}

		// Token: 0x170005C8 RID: 1480
		// (get) Token: 0x06000FF6 RID: 4086 RVA: 0x00049DE4 File Offset: 0x00047FE4
		// (set) Token: 0x06000FF7 RID: 4087 RVA: 0x00049E02 File Offset: 0x00048002
		public unsafe static ProfilerMarker k_RegisterTextElementForCullingUpdateMarker
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(TMP_UpdateManager.NativeFieldInfoPtr_k_RegisterTextElementForCullingUpdateMarker, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_UpdateManager.NativeFieldInfoPtr_k_RegisterTextElementForCullingUpdateMarker, (void*)(&value));
			}
		}

		// Token: 0x170005C9 RID: 1481
		// (get) Token: 0x06000FF8 RID: 4088 RVA: 0x00049E14 File Offset: 0x00048014
		// (set) Token: 0x06000FF9 RID: 4089 RVA: 0x00049E32 File Offset: 0x00048032
		public unsafe static ProfilerMarker k_UnregisterTextObjectForUpdateMarker
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(TMP_UpdateManager.NativeFieldInfoPtr_k_UnregisterTextObjectForUpdateMarker, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_UpdateManager.NativeFieldInfoPtr_k_UnregisterTextObjectForUpdateMarker, (void*)(&value));
			}
		}

		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x06000FFA RID: 4090 RVA: 0x00049E44 File Offset: 0x00048044
		// (set) Token: 0x06000FFB RID: 4091 RVA: 0x00049E62 File Offset: 0x00048062
		public unsafe static ProfilerMarker k_UnregisterTextElementForGraphicRebuildMarker
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(TMP_UpdateManager.NativeFieldInfoPtr_k_UnregisterTextElementForGraphicRebuildMarker, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_UpdateManager.NativeFieldInfoPtr_k_UnregisterTextElementForGraphicRebuildMarker, (void*)(&value));
			}
		}

		// Token: 0x04000C6D RID: 3181
		private static readonly IntPtr NativeFieldInfoPtr_s_Instance;

		// Token: 0x04000C6E RID: 3182
		private static readonly IntPtr NativeFieldInfoPtr_m_LayoutQueueLookup;

		// Token: 0x04000C6F RID: 3183
		private static readonly IntPtr NativeFieldInfoPtr_m_LayoutRebuildQueue;

		// Token: 0x04000C70 RID: 3184
		private static readonly IntPtr NativeFieldInfoPtr_m_GraphicQueueLookup;

		// Token: 0x04000C71 RID: 3185
		private static readonly IntPtr NativeFieldInfoPtr_m_GraphicRebuildQueue;

		// Token: 0x04000C72 RID: 3186
		private static readonly IntPtr NativeFieldInfoPtr_m_InternalUpdateLookup;

		// Token: 0x04000C73 RID: 3187
		private static readonly IntPtr NativeFieldInfoPtr_m_InternalUpdateQueue;

		// Token: 0x04000C74 RID: 3188
		private static readonly IntPtr NativeFieldInfoPtr_m_CullingUpdateLookup;

		// Token: 0x04000C75 RID: 3189
		private static readonly IntPtr NativeFieldInfoPtr_m_CullingUpdateQueue;

		// Token: 0x04000C76 RID: 3190
		private static readonly IntPtr NativeFieldInfoPtr_k_RegisterTextObjectForUpdateMarker;

		// Token: 0x04000C77 RID: 3191
		private static readonly IntPtr NativeFieldInfoPtr_k_RegisterTextElementForGraphicRebuildMarker;

		// Token: 0x04000C78 RID: 3192
		private static readonly IntPtr NativeFieldInfoPtr_k_RegisterTextElementForCullingUpdateMarker;

		// Token: 0x04000C79 RID: 3193
		private static readonly IntPtr NativeFieldInfoPtr_k_UnregisterTextObjectForUpdateMarker;

		// Token: 0x04000C7A RID: 3194
		private static readonly IntPtr NativeFieldInfoPtr_k_UnregisterTextElementForGraphicRebuildMarker;

		// Token: 0x04000C7B RID: 3195
		private static readonly IntPtr NativeMethodInfoPtr_get_instance_Private_Static_get_TMP_UpdateManager_0;

		// Token: 0x04000C7C RID: 3196
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04000C7D RID: 3197
		private static readonly IntPtr NativeMethodInfoPtr_RegisterTextObjectForUpdate_Internal_Static_Void_TMP_Text_0;

		// Token: 0x04000C7E RID: 3198
		private static readonly IntPtr NativeMethodInfoPtr_InternalRegisterTextObjectForUpdate_Private_Void_TMP_Text_0;

		// Token: 0x04000C7F RID: 3199
		private static readonly IntPtr NativeMethodInfoPtr_RegisterTextElementForLayoutRebuild_Public_Static_Void_TMP_Text_0;

		// Token: 0x04000C80 RID: 3200
		private static readonly IntPtr NativeMethodInfoPtr_InternalRegisterTextElementForLayoutRebuild_Private_Void_TMP_Text_0;

		// Token: 0x04000C81 RID: 3201
		private static readonly IntPtr NativeMethodInfoPtr_RegisterTextElementForGraphicRebuild_Public_Static_Void_TMP_Text_0;

		// Token: 0x04000C82 RID: 3202
		private static readonly IntPtr NativeMethodInfoPtr_InternalRegisterTextElementForGraphicRebuild_Private_Void_TMP_Text_0;

		// Token: 0x04000C83 RID: 3203
		private static readonly IntPtr NativeMethodInfoPtr_RegisterTextElementForCullingUpdate_Public_Static_Void_TMP_Text_0;

		// Token: 0x04000C84 RID: 3204
		private static readonly IntPtr NativeMethodInfoPtr_InternalRegisterTextElementForCullingUpdate_Private_Void_TMP_Text_0;

		// Token: 0x04000C85 RID: 3205
		private static readonly IntPtr NativeMethodInfoPtr_OnCameraPreCull_Private_Void_0;

		// Token: 0x04000C86 RID: 3206
		private static readonly IntPtr NativeMethodInfoPtr_DoRebuilds_Private_Void_0;

		// Token: 0x04000C87 RID: 3207
		private static readonly IntPtr NativeMethodInfoPtr_UnRegisterTextObjectForUpdate_Internal_Static_Void_TMP_Text_0;

		// Token: 0x04000C88 RID: 3208
		private static readonly IntPtr NativeMethodInfoPtr_UnRegisterTextElementForRebuild_Public_Static_Void_TMP_Text_0;

		// Token: 0x04000C89 RID: 3209
		private static readonly IntPtr NativeMethodInfoPtr_InternalUnRegisterTextElementForGraphicRebuild_Private_Void_TMP_Text_0;

		// Token: 0x04000C8A RID: 3210
		private static readonly IntPtr NativeMethodInfoPtr_InternalUnRegisterTextElementForLayoutRebuild_Private_Void_TMP_Text_0;

		// Token: 0x04000C8B RID: 3211
		private static readonly IntPtr NativeMethodInfoPtr_InternalUnRegisterTextObjectForUpdate_Private_Void_TMP_Text_0;
	}
}
