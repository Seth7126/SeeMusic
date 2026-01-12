using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace RenderHeads.Media.AVProLiveCamera
{
	// Token: 0x0200041C RID: 1052
	public class AVProLiveCamera : MonoBehaviour
	{
		// Token: 0x0600BD34 RID: 48436 RVA: 0x003ED088 File Offset: 0x003EB288
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 444115, XrefRangeEnd = 444123, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_Method_Private_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170023E7 RID: 9191
		// (get) Token: 0x0600BD35 RID: 48437 RVA: 0x003ED0CC File Offset: 0x003EB2CC
		public unsafe Texture prop_Texture_0
		{
			[CallerCount(62)]
			[CachedScanResults(RefRangeStart = 444123, RefRangeEnd = 444185, XrefRangeStart = 444123, XrefRangeEnd = 444123, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_get_OutputTexture_Public_get_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr3) : null;
			}
		}

		// Token: 0x0600BD36 RID: 48438 RVA: 0x003ED124 File Offset: 0x003EB324
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 444185, XrefRangeEnd = 444190, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_PDM_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_Method_Private_Void_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600BD37 RID: 48439 RVA: 0x003ED168 File Offset: 0x003EB368
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 444190, XrefRangeEnd = 444195, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_Update_Private_Void_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600BD38 RID: 48440 RVA: 0x003ED1AC File Offset: 0x003EB3AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 444195, XrefRangeEnd = 444201, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique Method_Private_Static_ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique_List_1_String_PDM_0(List<string> param_0)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_Method_Private_Static_ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique_List_1_String_PDM_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique>(intPtr3) : null;
			}
		}

		// Token: 0x0600BD39 RID: 48441 RVA: 0x003ED20C File Offset: 0x003EB40C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 444201, XrefRangeEnd = 444205, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_OnDestroy_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170023E4 RID: 9188
		// (get) Token: 0x0600BD55 RID: 48469 RVA: 0x003EDA84 File Offset: 0x003EBC84
		// (set) Token: 0x0600BD3A RID: 48442 RVA: 0x003ED250 File Offset: 0x003EB450
		public unsafe ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique.EnumNPublicSealedvaNoDe3vUnique prop_EnumNPublicSealedvaNoDe3vUnique_0
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_get_Clock_Public_get_EnumNPublicSealedvaNoDe3vUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 444205, XrefRangeEnd = 444206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_set_Clock_Public_set_Void_EnumNPublicSealedvaNoDe3vUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600BD3B RID: 48443 RVA: 0x003ED2A4 File Offset: 0x003EB4A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 444206, XrefRangeEnd = 444234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AVProLiveCamera()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600BD3C RID: 48444 RVA: 0x003ED2F0 File Offset: 0x003EB4F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 444234, XrefRangeEnd = 444312, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_PDM_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_Method_Private_Void_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600BD3D RID: 48445 RVA: 0x003ED334 File Offset: 0x003EB534
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 444312, XrefRangeEnd = 444325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600BD3E RID: 48446 RVA: 0x003ED378 File Offset: 0x003EB578
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 444325, XrefRangeEnd = 444331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Method_Private_Boolean_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_Method_Private_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600BD3F RID: 48447 RVA: 0x003ED3C8 File Offset: 0x003EB5C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 444331, XrefRangeEnd = 444339, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_PDM_3()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_Method_Private_Void_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600BD40 RID: 48448 RVA: 0x003ED40C File Offset: 0x003EB60C
		[CallerCount(62)]
		[CachedScanResults(RefRangeStart = 444123, RefRangeEnd = 444185, XrefRangeStart = 444123, XrefRangeEnd = 444185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Texture Method_Public_Texture_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_Method_Public_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr3) : null;
		}

		// Token: 0x0600BD41 RID: 48449 RVA: 0x003ED464 File Offset: 0x003EB664
		[CallerCount(0)]
		public unsafe bool Method_Public_Boolean_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_Method_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600BD42 RID: 48450 RVA: 0x003ED4B4 File Offset: 0x003EB6B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 444339, XrefRangeEnd = 444352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600BD43 RID: 48451 RVA: 0x003ED4F8 File Offset: 0x003EB6F8
		[CallerCount(0)]
		public unsafe EnumPublicSealedvaLiFu3vUnique Method_Public_EnumPublicSealedvaLiFu3vUnique_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_Method_Public_EnumPublicSealedvaLiFu3vUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600BD44 RID: 48452 RVA: 0x003ED548 File Offset: 0x003EB748
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 444352, XrefRangeEnd = 444365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_Start_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170023E6 RID: 9190
		// (get) Token: 0x0600BD45 RID: 48453 RVA: 0x003ED58C File Offset: 0x003EB78C
		// (set) Token: 0x0600BD49 RID: 48457 RVA: 0x003ED6B4 File Offset: 0x003EB8B4
		public unsafe bool prop_Boolean_0
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_get_PreferPreviewPin_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 403795, RefRangeEnd = 403801, XrefRangeStart = 403795, XrefRangeEnd = 403801, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_set_PreferPreviewPin_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600BD46 RID: 48454 RVA: 0x003ED5DC File Offset: 0x003EB7DC
		[CallerCount(0)]
		public unsafe bool Method_Public_Boolean_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_Method_Public_Boolean_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600BD47 RID: 48455 RVA: 0x003ED62C File Offset: 0x003EB82C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 444365, XrefRangeEnd = 444442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_PDM_4()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_Method_Private_Void_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600BD48 RID: 48456 RVA: 0x003ED670 File Offset: 0x003EB870
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 444442, XrefRangeEnd = 444455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600BD4A RID: 48458 RVA: 0x003ED708 File Offset: 0x003EB908
		[CallerCount(0)]
		public unsafe EnumPublicSealedvaLiFu3vUnique Method_Public_EnumPublicSealedvaLiFu3vUnique_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_Method_Public_EnumPublicSealedvaLiFu3vUnique_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600BD4B RID: 48459 RVA: 0x003ED758 File Offset: 0x003EB958
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 444455, XrefRangeEnd = 444471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_3()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600BD4C RID: 48460 RVA: 0x003ED79C File Offset: 0x003EB99C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 444471, XrefRangeEnd = 444477, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique Method_Private_Static_ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique_List_1_String_PDM_1(List<string> param_0)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_Method_Private_Static_ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique_List_1_String_PDM_1, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique>(intPtr3) : null;
			}
		}

		// Token: 0x0600BD4D RID: 48461 RVA: 0x003ED7FC File Offset: 0x003EB9FC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 444485, RefRangeEnd = 444488, XrefRangeStart = 444477, XrefRangeEnd = 444485, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Method_Private_Int32_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_Method_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600BD4E RID: 48462 RVA: 0x003ED84C File Offset: 0x003EBA4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 444488, XrefRangeEnd = 444495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique Method_Private_Static_ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique_List_1_String_PDM_2(List<string> param_0)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_Method_Private_Static_ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique_List_1_String_PDM_2, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique>(intPtr3) : null;
			}
		}

		// Token: 0x0600BD4F RID: 48463 RVA: 0x003ED8AC File Offset: 0x003EBAAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 444495, XrefRangeEnd = 444573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_Reset_Private_Void_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600BD50 RID: 48464 RVA: 0x003ED8F0 File Offset: 0x003EBAF0
		[CallerCount(0)]
		public unsafe bool Method_Public_Boolean_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_Method_Public_Boolean_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600BD51 RID: 48465 RVA: 0x003ED940 File Offset: 0x003EBB40
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 444586, RefRangeEnd = 444592, XrefRangeStart = 444573, XrefRangeEnd = 444586, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SelectDeviceAndMode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_SelectDeviceAndMode_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600BD52 RID: 48466 RVA: 0x003ED984 File Offset: 0x003EBB84
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 444600, RefRangeEnd = 444605, XrefRangeStart = 444592, XrefRangeEnd = 444600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectPublicObGHInOBJMInPBAOSiInUnique Method_Private_ObjectPublicObGHInOBJMInPBAOSiInUnique_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_Method_Private_ObjectPublicObGHInOBJMInPBAOSiInUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicObGHInOBJMInPBAOSiInUnique>(intPtr3) : null;
		}

		// Token: 0x0600BD53 RID: 48467 RVA: 0x003ED9DC File Offset: 0x003EBBDC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 444611, RefRangeEnd = 444613, XrefRangeStart = 444605, XrefRangeEnd = 444611, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Method_Private_Boolean_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_Method_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600BD54 RID: 48468 RVA: 0x003EDA2C File Offset: 0x003EBC2C
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique Method_Public_ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_Method_Public_ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique>(intPtr3) : null;
		}

		// Token: 0x0600BD56 RID: 48470 RVA: 0x003EDAD4 File Offset: 0x003EBCD4
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 444618, RefRangeEnd = 444626, XrefRangeStart = 444613, XrefRangeEnd = 444618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator Method_Private_IEnumerator_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_Method_Private_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600BD57 RID: 48471 RVA: 0x003EDB2C File Offset: 0x003EBD2C
		[CallerCount(0)]
		public unsafe ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique.EnumNPublicSealedvaNoDe3vUnique Method_Public_EnumNPublicSealedvaNoDe3vUnique_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_Method_Public_EnumNPublicSealedvaNoDe3vUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600BD58 RID: 48472 RVA: 0x003EDB7C File Offset: 0x003EBD7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 444626, XrefRangeEnd = 444629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_OnDisable_Private_Void_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170023E3 RID: 9187
		// (get) Token: 0x0600BD59 RID: 48473 RVA: 0x003EDBC0 File Offset: 0x003EBDC0
		public unsafe ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique prop_ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique_0
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_get_Device_Public_get_ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique>(intPtr3) : null;
			}
		}

		// Token: 0x0600BD5A RID: 48474 RVA: 0x003EDC18 File Offset: 0x003EBE18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 444629, XrefRangeEnd = 444646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObjectPublicObGHInOBJMInPBAOSiInUnique Method_Private_Static_ObjectPublicObGHInOBJMInPBAOSiInUnique_ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique_Boolean_List_1_Vector2_Boolean_Single_Boolean_Boolean_EnumNPublicSealedvaRAYURGYURAMP13YURAUnique_PDM_0(ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique param_0, bool param_1, List<Vector2> param_2, bool param_3, float param_4, bool param_5, bool param_6, ObjectPublicInPKUnique.EnumNPublicSealedvaRAYURGYURAMP13YURAUnique param_7)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_7;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_Method_Private_Static_ObjectPublicObGHInOBJMInPBAOSiInUnique_ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique_Boolean_List_1_Vector2_Boolean_Single_Boolean_Boolean_EnumNPublicSealedvaRAYURGYURAMP13YURAUnique_PDM_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicObGHInOBJMInPBAOSiInUnique>(intPtr3) : null;
		}

		// Token: 0x170023E5 RID: 9189
		// (get) Token: 0x0600BD68 RID: 48488 RVA: 0x003EE180 File Offset: 0x003EC380
		// (set) Token: 0x0600BD5B RID: 48475 RVA: 0x003EDD00 File Offset: 0x003EBF00
		public unsafe EnumPublicSealedvaLiFu3vUnique prop_EnumPublicSealedvaLiFu3vUnique_0
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_get_YCbCrRange_Public_get_EnumPublicSealedvaLiFu3vUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 444646, XrefRangeEnd = 444647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_set_YCbCrRange_Public_set_Void_EnumPublicSealedvaLiFu3vUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600BD5C RID: 48476 RVA: 0x003EDD54 File Offset: 0x003EBF54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_EnumPublicSealedvaLiFu3vUnique_0(EnumPublicSealedvaLiFu3vUnique param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_Method_Public_Void_EnumPublicSealedvaLiFu3vUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600BD5D RID: 48477 RVA: 0x003EDDA8 File Offset: 0x003EBFA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 444647, XrefRangeEnd = 444655, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_OnEnable_Private_Void_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600BD5E RID: 48478 RVA: 0x003EDDEC File Offset: 0x003EBFEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_Method_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600BD5F RID: 48479 RVA: 0x003EDE30 File Offset: 0x003EC030
		[CallerCount(0)]
		public unsafe ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique.EnumNPublicSealedvaNoDe3vUnique Method_Public_EnumNPublicSealedvaNoDe3vUnique_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_Method_Public_EnumNPublicSealedvaNoDe3vUnique_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600BD60 RID: 48480 RVA: 0x003EDE80 File Offset: 0x003EC080
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 444655, XrefRangeEnd = 444661, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique Method_Private_Static_ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique_List_1_String_PDM_3(List<string> param_0)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_Method_Private_Static_ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique_List_1_String_PDM_3, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique>(intPtr3) : null;
			}
		}

		// Token: 0x0600BD61 RID: 48481 RVA: 0x003EDEE0 File Offset: 0x003EC0E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_Method_Private_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600BD62 RID: 48482 RVA: 0x003EDF24 File Offset: 0x003EC124
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 444661, XrefRangeEnd = 444667, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Method_Private_Boolean_PDM_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_Method_Private_Boolean_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600BD63 RID: 48483 RVA: 0x003EDF74 File Offset: 0x003EC174
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 444667, XrefRangeEnd = 444684, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObjectPublicObGHInOBJMInPBAOSiInUnique Method_Private_Static_ObjectPublicObGHInOBJMInPBAOSiInUnique_ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique_Boolean_List_1_Vector2_Boolean_Single_Boolean_Boolean_EnumNPublicSealedvaRAYURGYURAMP13YURAUnique_PDM_1(ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique param_0, bool param_1, List<Vector2> param_2, bool param_3, float param_4, bool param_5, bool param_6, ObjectPublicInPKUnique.EnumNPublicSealedvaRAYURGYURAMP13YURAUnique param_7)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_7;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_Method_Private_Static_ObjectPublicObGHInOBJMInPBAOSiInUnique_ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique_Boolean_List_1_Vector2_Boolean_Single_Boolean_Boolean_EnumNPublicSealedvaRAYURGYURAMP13YURAUnique_PDM_1, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicObGHInOBJMInPBAOSiInUnique>(intPtr3) : null;
		}

		// Token: 0x0600BD64 RID: 48484 RVA: 0x003EE05C File Offset: 0x003EC25C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 444700, RefRangeEnd = 444702, XrefRangeStart = 444684, XrefRangeEnd = 444700, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Begin()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_Begin_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600BD65 RID: 48485 RVA: 0x003EE0A0 File Offset: 0x003EC2A0
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 444714, RefRangeEnd = 444719, XrefRangeStart = 444702, XrefRangeEnd = 444714, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique Method_Private_ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_Method_Private_ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique>(intPtr3) : null;
		}

		// Token: 0x0600BD66 RID: 48486 RVA: 0x003EE0F8 File Offset: 0x003EC2F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 444719, XrefRangeEnd = 444727, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_PDM_5()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_Method_Private_Void_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600BD67 RID: 48487 RVA: 0x003EE13C File Offset: 0x003EC33C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 444727, XrefRangeEnd = 444740, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_4()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600BD69 RID: 48489 RVA: 0x003EE1D0 File Offset: 0x003EC3D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 444756, RefRangeEnd = 444757, XrefRangeStart = 444740, XrefRangeEnd = 444756, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_5()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600BD6A RID: 48490 RVA: 0x003EE214 File Offset: 0x003EC414
		[CallerCount(62)]
		[CachedScanResults(RefRangeStart = 444123, RefRangeEnd = 444185, XrefRangeStart = 444123, XrefRangeEnd = 444185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Texture Method_Public_Texture_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_Method_Public_Texture_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr3) : null;
		}

		// Token: 0x0600BD6B RID: 48491 RVA: 0x003EE26C File Offset: 0x003EC46C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_EnumPublicSealedvaLiFu3vUnique_1(EnumPublicSealedvaLiFu3vUnique param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_Method_Public_Void_EnumPublicSealedvaLiFu3vUnique_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600BD6C RID: 48492 RVA: 0x003EE2C0 File Offset: 0x003EC4C0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 444765, RefRangeEnd = 444767, XrefRangeStart = 444757, XrefRangeEnd = 444765, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Method_Private_Int32_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_Method_Private_Int32_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600BD6D RID: 48493 RVA: 0x003EE310 File Offset: 0x003EC510
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 444767, XrefRangeEnd = 444774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique Method_Private_Static_ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique_List_1_String_PDM_4(List<string> param_0)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_Method_Private_Static_ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique_List_1_String_PDM_4, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique>(intPtr3) : null;
			}
		}

		// Token: 0x0600BD6E RID: 48494 RVA: 0x003EE370 File Offset: 0x003EC570
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 444774, XrefRangeEnd = 444815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_6()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600BD6F RID: 48495 RVA: 0x003EE3B4 File Offset: 0x003EC5B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 444815, XrefRangeEnd = 444830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObjectPublicObGHInOBJMInPBAOSiInUnique Method_Private_Static_ObjectPublicObGHInOBJMInPBAOSiInUnique_ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique_Boolean_List_1_Vector2_Boolean_Single_Boolean_Boolean_EnumNPublicSealedvaRAYURGYURAMP13YURAUnique_PDM_2(ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique param_0, bool param_1, List<Vector2> param_2, bool param_3, float param_4, bool param_5, bool param_6, ObjectPublicInPKUnique.EnumNPublicSealedvaRAYURGYURAMP13YURAUnique param_7)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_7;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.NativeMethodInfoPtr_Method_Private_Static_ObjectPublicObGHInOBJMInPBAOSiInUnique_ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique_Boolean_List_1_Vector2_Boolean_Single_Boolean_Boolean_EnumNPublicSealedvaRAYURGYURAMP13YURAUnique_PDM_2, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicObGHInOBJMInPBAOSiInUnique>(intPtr3) : null;
		}

		// Token: 0x0600BD70 RID: 48496 RVA: 0x003EE49C File Offset: 0x003EC69C
		// Note: this type is marked as 'beforefieldinit'.
		static AVProLiveCamera()
		{
			Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "RenderHeads.Media.AVProLiveCamera", "AVProLiveCamera");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr);
			AVProLiveCamera.NativeFieldInfoPtr_field_Protected_ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, "GHPECFKLKDG");
			AVProLiveCamera.NativeFieldInfoPtr_field_Protected_ObjectPublicObGHInOBJMInPBAOSiInUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, "MMLHIMJIAPA");
			AVProLiveCamera.NativeFieldInfoPtr_field_Protected_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, "OHHEFMOOAJB");
			AVProLiveCamera.NativeFieldInfoPtr__deviceSelection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, "_deviceSelection");
			AVProLiveCamera.NativeFieldInfoPtr__desiredDeviceNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, "_desiredDeviceNames");
			AVProLiveCamera.NativeFieldInfoPtr__desiredDeviceIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, "_desiredDeviceIndex");
			AVProLiveCamera.NativeFieldInfoPtr__modeSelection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, "_modeSelection");
			AVProLiveCamera.NativeFieldInfoPtr__desiredAnyResolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, "_desiredAnyResolution");
			AVProLiveCamera.NativeFieldInfoPtr__desiredResolutions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, "_desiredResolutions");
			AVProLiveCamera.NativeFieldInfoPtr__desiredModeIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, "_desiredModeIndex");
			AVProLiveCamera.NativeFieldInfoPtr__maintainAspectRatio = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, "_maintainAspectRatio");
			AVProLiveCamera.NativeFieldInfoPtr__desiredFrameRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, "_desiredFrameRate");
			AVProLiveCamera.NativeFieldInfoPtr__desiredFormatAny = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, "_desiredFormatAny");
			AVProLiveCamera.NativeFieldInfoPtr__desiredTransparencyFormat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, "_desiredTransparencyFormat");
			AVProLiveCamera.NativeFieldInfoPtr__desiredFormat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, "_desiredFormat");
			AVProLiveCamera.NativeFieldInfoPtr__videoInputSelection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, "_videoInputSelection");
			AVProLiveCamera.NativeFieldInfoPtr__desiredVideoInputs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, "_desiredVideoInputs");
			AVProLiveCamera.NativeFieldInfoPtr__desiredVideoInputIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, "_desiredVideoInputIndex");
			AVProLiveCamera.NativeFieldInfoPtr__preferPreviewPin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, "_preferPreviewPin");
			AVProLiveCamera.NativeFieldInfoPtr__clockMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, "_clockMode");
			AVProLiveCamera.NativeFieldInfoPtr__deinterlace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, "_deinterlace");
			AVProLiveCamera.NativeFieldInfoPtr__playOnStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, "_playOnStart");
			AVProLiveCamera.NativeFieldInfoPtr__allowTransparency = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, "_allowTransparency");
			AVProLiveCamera.NativeFieldInfoPtr__flipX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, "_flipX");
			AVProLiveCamera.NativeFieldInfoPtr__flipY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, "_flipY");
			AVProLiveCamera.NativeFieldInfoPtr__yCbCrRange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, "_yCbCrRange");
			AVProLiveCamera.NativeFieldInfoPtr__updateHotSwap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, "_updateHotSwap");
			AVProLiveCamera.NativeFieldInfoPtr__updateFrameRates = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, "_updateFrameRates");
			AVProLiveCamera.NativeFieldInfoPtr__updateSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, "_updateSettings");
			AVProLiveCamera.NativeFieldInfoPtr_field_Private_IntPtr_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, "CCPGHGJOMMG");
			AVProLiveCamera.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, "KDAHLPPCKDL");
			AVProLiveCamera.NativeFieldInfoPtr_field_Private_YieldInstruction_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, "LKEEAJDOIIK");
			AVProLiveCamera.NativeFieldInfoPtr_field_Private_Coroutine_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, "ONAMCCDIMMN");
			AVProLiveCamera.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, "EBCDOKFDNAO");
			AVProLiveCamera.NativeMethodInfoPtr_Method_Private_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693629);
			AVProLiveCamera.NativeMethodInfoPtr_get_OutputTexture_Public_get_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693630);
			AVProLiveCamera.NativeMethodInfoPtr_Method_Private_Void_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693631);
			AVProLiveCamera.NativeMethodInfoPtr_Update_Private_Void_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693632);
			AVProLiveCamera.NativeMethodInfoPtr_Method_Private_Static_ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique_List_1_String_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693633);
			AVProLiveCamera.NativeMethodInfoPtr_OnDestroy_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693634);
			AVProLiveCamera.NativeMethodInfoPtr_set_Clock_Public_set_Void_EnumNPublicSealedvaNoDe3vUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693635);
			AVProLiveCamera.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693636);
			AVProLiveCamera.NativeMethodInfoPtr_Method_Private_Void_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693637);
			AVProLiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693638);
			AVProLiveCamera.NativeMethodInfoPtr_Method_Private_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693639);
			AVProLiveCamera.NativeMethodInfoPtr_Method_Private_Void_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693640);
			AVProLiveCamera.NativeMethodInfoPtr_Method_Public_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693641);
			AVProLiveCamera.NativeMethodInfoPtr_Method_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693642);
			AVProLiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693643);
			AVProLiveCamera.NativeMethodInfoPtr_Method_Public_EnumPublicSealedvaLiFu3vUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693644);
			AVProLiveCamera.NativeMethodInfoPtr_Start_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693645);
			AVProLiveCamera.NativeMethodInfoPtr_get_PreferPreviewPin_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693646);
			AVProLiveCamera.NativeMethodInfoPtr_Method_Public_Boolean_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693647);
			AVProLiveCamera.NativeMethodInfoPtr_Method_Private_Void_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693648);
			AVProLiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693649);
			AVProLiveCamera.NativeMethodInfoPtr_set_PreferPreviewPin_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693650);
			AVProLiveCamera.NativeMethodInfoPtr_Method_Public_EnumPublicSealedvaLiFu3vUnique_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693651);
			AVProLiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693652);
			AVProLiveCamera.NativeMethodInfoPtr_Method_Private_Static_ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique_List_1_String_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693653);
			AVProLiveCamera.NativeMethodInfoPtr_Method_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693654);
			AVProLiveCamera.NativeMethodInfoPtr_Method_Private_Static_ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique_List_1_String_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693655);
			AVProLiveCamera.NativeMethodInfoPtr_Reset_Private_Void_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693656);
			AVProLiveCamera.NativeMethodInfoPtr_Method_Public_Boolean_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693657);
			AVProLiveCamera.NativeMethodInfoPtr_SelectDeviceAndMode_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693658);
			AVProLiveCamera.NativeMethodInfoPtr_Method_Private_ObjectPublicObGHInOBJMInPBAOSiInUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693659);
			AVProLiveCamera.NativeMethodInfoPtr_Method_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693660);
			AVProLiveCamera.NativeMethodInfoPtr_Method_Public_ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693661);
			AVProLiveCamera.NativeMethodInfoPtr_get_Clock_Public_get_EnumNPublicSealedvaNoDe3vUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693662);
			AVProLiveCamera.NativeMethodInfoPtr_Method_Private_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693663);
			AVProLiveCamera.NativeMethodInfoPtr_Method_Public_EnumNPublicSealedvaNoDe3vUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693664);
			AVProLiveCamera.NativeMethodInfoPtr_OnDisable_Private_Void_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693665);
			AVProLiveCamera.NativeMethodInfoPtr_get_Device_Public_get_ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693666);
			AVProLiveCamera.NativeMethodInfoPtr_Method_Private_Static_ObjectPublicObGHInOBJMInPBAOSiInUnique_ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique_Boolean_List_1_Vector2_Boolean_Single_Boolean_Boolean_EnumNPublicSealedvaRAYURGYURAMP13YURAUnique_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693667);
			AVProLiveCamera.NativeMethodInfoPtr_set_YCbCrRange_Public_set_Void_EnumPublicSealedvaLiFu3vUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693668);
			AVProLiveCamera.NativeMethodInfoPtr_Method_Public_Void_EnumPublicSealedvaLiFu3vUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693669);
			AVProLiveCamera.NativeMethodInfoPtr_OnEnable_Private_Void_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693670);
			AVProLiveCamera.NativeMethodInfoPtr_Method_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693671);
			AVProLiveCamera.NativeMethodInfoPtr_Method_Public_EnumNPublicSealedvaNoDe3vUnique_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693672);
			AVProLiveCamera.NativeMethodInfoPtr_Method_Private_Static_ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique_List_1_String_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693673);
			AVProLiveCamera.NativeMethodInfoPtr_Method_Private_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693674);
			AVProLiveCamera.NativeMethodInfoPtr_Method_Private_Boolean_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693675);
			AVProLiveCamera.NativeMethodInfoPtr_Method_Private_Static_ObjectPublicObGHInOBJMInPBAOSiInUnique_ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique_Boolean_List_1_Vector2_Boolean_Single_Boolean_Boolean_EnumNPublicSealedvaRAYURGYURAMP13YURAUnique_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693676);
			AVProLiveCamera.NativeMethodInfoPtr_Begin_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693677);
			AVProLiveCamera.NativeMethodInfoPtr_Method_Private_ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693678);
			AVProLiveCamera.NativeMethodInfoPtr_Method_Private_Void_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693679);
			AVProLiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693680);
			AVProLiveCamera.NativeMethodInfoPtr_get_YCbCrRange_Public_get_EnumPublicSealedvaLiFu3vUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693681);
			AVProLiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693682);
			AVProLiveCamera.NativeMethodInfoPtr_Method_Public_Texture_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693683);
			AVProLiveCamera.NativeMethodInfoPtr_Method_Public_Void_EnumPublicSealedvaLiFu3vUnique_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693684);
			AVProLiveCamera.NativeMethodInfoPtr_Method_Private_Int32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693685);
			AVProLiveCamera.NativeMethodInfoPtr_Method_Private_Static_ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique_List_1_String_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693686);
			AVProLiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693687);
			AVProLiveCamera.NativeMethodInfoPtr_Method_Private_Static_ObjectPublicObGHInOBJMInPBAOSiInUnique_ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique_Boolean_List_1_Vector2_Boolean_Single_Boolean_Boolean_EnumNPublicSealedvaRAYURGYURAMP13YURAUnique_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, 100693688);
		}

		// Token: 0x0600BD71 RID: 48497 RVA: 0x000057FC File Offset: 0x000039FC
		public AVProLiveCamera(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170023C1 RID: 9153
		// (get) Token: 0x0600BD72 RID: 48498 RVA: 0x003EEC24 File Offset: 0x003ECE24
		// (set) Token: 0x0600BD73 RID: 48499 RVA: 0x003EEC58 File Offset: 0x003ECE58
		public unsafe ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique field_Protected_ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr_field_Protected_ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr_field_Protected_ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170023C2 RID: 9154
		// (get) Token: 0x0600BD74 RID: 48500 RVA: 0x003EEC80 File Offset: 0x003ECE80
		// (set) Token: 0x0600BD75 RID: 48501 RVA: 0x003EECB4 File Offset: 0x003ECEB4
		public unsafe ObjectPublicObGHInOBJMInPBAOSiInUnique field_Protected_ObjectPublicObGHInOBJMInPBAOSiInUnique_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr_field_Protected_ObjectPublicObGHInOBJMInPBAOSiInUnique_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectPublicObGHInOBJMInPBAOSiInUnique>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr_field_Protected_ObjectPublicObGHInOBJMInPBAOSiInUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170023C3 RID: 9155
		// (get) Token: 0x0600BD76 RID: 48502 RVA: 0x003EECDC File Offset: 0x003ECEDC
		// (set) Token: 0x0600BD77 RID: 48503 RVA: 0x003EED04 File Offset: 0x003ECF04
		public unsafe int field_Protected_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr_field_Protected_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr_field_Protected_Int32_0)) = value;
			}
		}

		// Token: 0x170023C4 RID: 9156
		// (get) Token: 0x0600BD78 RID: 48504 RVA: 0x003EED28 File Offset: 0x003ECF28
		// (set) Token: 0x0600BD79 RID: 48505 RVA: 0x003EED50 File Offset: 0x003ECF50
		public unsafe AVProLiveCamera.EnumNPublicSealedvaDeNaIn4vUnique _deviceSelection
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__deviceSelection);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__deviceSelection)) = value;
			}
		}

		// Token: 0x170023C5 RID: 9157
		// (get) Token: 0x0600BD7A RID: 48506 RVA: 0x003EED74 File Offset: 0x003ECF74
		// (set) Token: 0x0600BD7B RID: 48507 RVA: 0x003EEDA8 File Offset: 0x003ECFA8
		public unsafe List<string> _desiredDeviceNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__desiredDeviceNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__desiredDeviceNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170023C6 RID: 9158
		// (get) Token: 0x0600BD7C RID: 48508 RVA: 0x003EEDD0 File Offset: 0x003ECFD0
		// (set) Token: 0x0600BD7D RID: 48509 RVA: 0x003EEDF8 File Offset: 0x003ECFF8
		public unsafe int _desiredDeviceIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__desiredDeviceIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__desiredDeviceIndex)) = value;
			}
		}

		// Token: 0x170023C7 RID: 9159
		// (get) Token: 0x0600BD7E RID: 48510 RVA: 0x003EEE1C File Offset: 0x003ED01C
		// (set) Token: 0x0600BD7F RID: 48511 RVA: 0x003EEE44 File Offset: 0x003ED044
		public unsafe AVProLiveCamera.EnumNPublicSealedvaDeReIn4vUnique _modeSelection
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__modeSelection);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__modeSelection)) = value;
			}
		}

		// Token: 0x170023C8 RID: 9160
		// (get) Token: 0x0600BD80 RID: 48512 RVA: 0x003EEE68 File Offset: 0x003ED068
		// (set) Token: 0x0600BD81 RID: 48513 RVA: 0x003EEE90 File Offset: 0x003ED090
		public unsafe bool _desiredAnyResolution
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__desiredAnyResolution);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__desiredAnyResolution)) = value;
			}
		}

		// Token: 0x170023C9 RID: 9161
		// (get) Token: 0x0600BD82 RID: 48514 RVA: 0x003EEEB4 File Offset: 0x003ED0B4
		// (set) Token: 0x0600BD83 RID: 48515 RVA: 0x003EEEE8 File Offset: 0x003ED0E8
		public unsafe List<Vector2> _desiredResolutions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__desiredResolutions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Vector2>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__desiredResolutions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170023CA RID: 9162
		// (get) Token: 0x0600BD84 RID: 48516 RVA: 0x003EEF10 File Offset: 0x003ED110
		// (set) Token: 0x0600BD85 RID: 48517 RVA: 0x003EEF38 File Offset: 0x003ED138
		public unsafe int _desiredModeIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__desiredModeIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__desiredModeIndex)) = value;
			}
		}

		// Token: 0x170023CB RID: 9163
		// (get) Token: 0x0600BD86 RID: 48518 RVA: 0x003EEF5C File Offset: 0x003ED15C
		// (set) Token: 0x0600BD87 RID: 48519 RVA: 0x003EEF84 File Offset: 0x003ED184
		public unsafe bool _maintainAspectRatio
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__maintainAspectRatio);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__maintainAspectRatio)) = value;
			}
		}

		// Token: 0x170023CC RID: 9164
		// (get) Token: 0x0600BD88 RID: 48520 RVA: 0x003EEFA8 File Offset: 0x003ED1A8
		// (set) Token: 0x0600BD89 RID: 48521 RVA: 0x003EEFD0 File Offset: 0x003ED1D0
		public unsafe float _desiredFrameRate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__desiredFrameRate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__desiredFrameRate)) = value;
			}
		}

		// Token: 0x170023CD RID: 9165
		// (get) Token: 0x0600BD8A RID: 48522 RVA: 0x003EEFF4 File Offset: 0x003ED1F4
		// (set) Token: 0x0600BD8B RID: 48523 RVA: 0x003EF01C File Offset: 0x003ED21C
		public unsafe bool _desiredFormatAny
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__desiredFormatAny);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__desiredFormatAny)) = value;
			}
		}

		// Token: 0x170023CE RID: 9166
		// (get) Token: 0x0600BD8C RID: 48524 RVA: 0x003EF040 File Offset: 0x003ED240
		// (set) Token: 0x0600BD8D RID: 48525 RVA: 0x003EF068 File Offset: 0x003ED268
		public unsafe bool _desiredTransparencyFormat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__desiredTransparencyFormat);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__desiredTransparencyFormat)) = value;
			}
		}

		// Token: 0x170023CF RID: 9167
		// (get) Token: 0x0600BD8E RID: 48526 RVA: 0x003EF08C File Offset: 0x003ED28C
		// (set) Token: 0x0600BD8F RID: 48527 RVA: 0x003EF0B4 File Offset: 0x003ED2B4
		public unsafe ObjectPublicInPKUnique.EnumNPublicSealedvaRAYURGYURAMP13YURAUnique _desiredFormat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__desiredFormat);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__desiredFormat)) = value;
			}
		}

		// Token: 0x170023D0 RID: 9168
		// (get) Token: 0x0600BD90 RID: 48528 RVA: 0x003EF0D8 File Offset: 0x003ED2D8
		// (set) Token: 0x0600BD91 RID: 48529 RVA: 0x003EF100 File Offset: 0x003ED300
		public unsafe AVProLiveCamera.EnumNPublicSealedvaDeNaIn4vUnique _videoInputSelection
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__videoInputSelection);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__videoInputSelection)) = value;
			}
		}

		// Token: 0x170023D1 RID: 9169
		// (get) Token: 0x0600BD92 RID: 48530 RVA: 0x003EF124 File Offset: 0x003ED324
		// (set) Token: 0x0600BD93 RID: 48531 RVA: 0x003EF158 File Offset: 0x003ED358
		public unsafe List<ObjectPublicInPKUnique.EnumNPublicSealedvaNoVi17ViViViViViViUnique> _desiredVideoInputs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__desiredVideoInputs);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ObjectPublicInPKUnique.EnumNPublicSealedvaNoVi17ViViViViViViUnique>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__desiredVideoInputs), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170023D2 RID: 9170
		// (get) Token: 0x0600BD94 RID: 48532 RVA: 0x003EF180 File Offset: 0x003ED380
		// (set) Token: 0x0600BD95 RID: 48533 RVA: 0x003EF1A8 File Offset: 0x003ED3A8
		public unsafe int _desiredVideoInputIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__desiredVideoInputIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__desiredVideoInputIndex)) = value;
			}
		}

		// Token: 0x170023D3 RID: 9171
		// (get) Token: 0x0600BD96 RID: 48534 RVA: 0x003EF1CC File Offset: 0x003ED3CC
		// (set) Token: 0x0600BD97 RID: 48535 RVA: 0x003EF1F4 File Offset: 0x003ED3F4
		public unsafe bool _preferPreviewPin
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__preferPreviewPin);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__preferPreviewPin)) = value;
			}
		}

		// Token: 0x170023D4 RID: 9172
		// (get) Token: 0x0600BD98 RID: 48536 RVA: 0x003EF218 File Offset: 0x003ED418
		// (set) Token: 0x0600BD99 RID: 48537 RVA: 0x003EF240 File Offset: 0x003ED440
		public unsafe ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique.EnumNPublicSealedvaNoDe3vUnique _clockMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__clockMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__clockMode)) = value;
			}
		}

		// Token: 0x170023D5 RID: 9173
		// (get) Token: 0x0600BD9A RID: 48538 RVA: 0x003EF264 File Offset: 0x003ED464
		// (set) Token: 0x0600BD9B RID: 48539 RVA: 0x003EF28C File Offset: 0x003ED48C
		public unsafe bool _deinterlace
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__deinterlace);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__deinterlace)) = value;
			}
		}

		// Token: 0x170023D6 RID: 9174
		// (get) Token: 0x0600BD9C RID: 48540 RVA: 0x003EF2B0 File Offset: 0x003ED4B0
		// (set) Token: 0x0600BD9D RID: 48541 RVA: 0x003EF2D8 File Offset: 0x003ED4D8
		public unsafe bool _playOnStart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__playOnStart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__playOnStart)) = value;
			}
		}

		// Token: 0x170023D7 RID: 9175
		// (get) Token: 0x0600BD9E RID: 48542 RVA: 0x003EF2FC File Offset: 0x003ED4FC
		// (set) Token: 0x0600BD9F RID: 48543 RVA: 0x003EF324 File Offset: 0x003ED524
		public unsafe bool _allowTransparency
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__allowTransparency);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__allowTransparency)) = value;
			}
		}

		// Token: 0x170023D8 RID: 9176
		// (get) Token: 0x0600BDA0 RID: 48544 RVA: 0x003EF348 File Offset: 0x003ED548
		// (set) Token: 0x0600BDA1 RID: 48545 RVA: 0x003EF370 File Offset: 0x003ED570
		public unsafe bool _flipX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__flipX);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__flipX)) = value;
			}
		}

		// Token: 0x170023D9 RID: 9177
		// (get) Token: 0x0600BDA2 RID: 48546 RVA: 0x003EF394 File Offset: 0x003ED594
		// (set) Token: 0x0600BDA3 RID: 48547 RVA: 0x003EF3BC File Offset: 0x003ED5BC
		public unsafe bool _flipY
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__flipY);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__flipY)) = value;
			}
		}

		// Token: 0x170023DA RID: 9178
		// (get) Token: 0x0600BDA4 RID: 48548 RVA: 0x003EF3E0 File Offset: 0x003ED5E0
		// (set) Token: 0x0600BDA5 RID: 48549 RVA: 0x003EF408 File Offset: 0x003ED608
		public unsafe EnumPublicSealedvaLiFu3vUnique _yCbCrRange
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__yCbCrRange);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__yCbCrRange)) = value;
			}
		}

		// Token: 0x170023DB RID: 9179
		// (get) Token: 0x0600BDA6 RID: 48550 RVA: 0x003EF42C File Offset: 0x003ED62C
		// (set) Token: 0x0600BDA7 RID: 48551 RVA: 0x003EF454 File Offset: 0x003ED654
		public unsafe bool _updateHotSwap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__updateHotSwap);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__updateHotSwap)) = value;
			}
		}

		// Token: 0x170023DC RID: 9180
		// (get) Token: 0x0600BDA8 RID: 48552 RVA: 0x003EF478 File Offset: 0x003ED678
		// (set) Token: 0x0600BDA9 RID: 48553 RVA: 0x003EF4A0 File Offset: 0x003ED6A0
		public unsafe bool _updateFrameRates
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__updateFrameRates);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__updateFrameRates)) = value;
			}
		}

		// Token: 0x170023DD RID: 9181
		// (get) Token: 0x0600BDAA RID: 48554 RVA: 0x003EF4C4 File Offset: 0x003ED6C4
		// (set) Token: 0x0600BDAB RID: 48555 RVA: 0x003EF4EC File Offset: 0x003ED6EC
		public unsafe bool _updateSettings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__updateSettings);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr__updateSettings)) = value;
			}
		}

		// Token: 0x170023DE RID: 9182
		// (get) Token: 0x0600BDAC RID: 48556 RVA: 0x003EF510 File Offset: 0x003ED710
		// (set) Token: 0x0600BDAD RID: 48557 RVA: 0x003EF538 File Offset: 0x003ED738
		public unsafe IntPtr field_Private_IntPtr_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr_field_Private_IntPtr_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr_field_Private_IntPtr_0)) = value;
			}
		}

		// Token: 0x170023DF RID: 9183
		// (get) Token: 0x0600BDAE RID: 48558 RVA: 0x003EF55C File Offset: 0x003ED75C
		// (set) Token: 0x0600BDAF RID: 48559 RVA: 0x003EF584 File Offset: 0x003ED784
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x170023E0 RID: 9184
		// (get) Token: 0x0600BDB0 RID: 48560 RVA: 0x003EF5A8 File Offset: 0x003ED7A8
		// (set) Token: 0x0600BDB1 RID: 48561 RVA: 0x003EF5DC File Offset: 0x003ED7DC
		public unsafe YieldInstruction field_Private_YieldInstruction_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr_field_Private_YieldInstruction_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<YieldInstruction>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr_field_Private_YieldInstruction_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170023E1 RID: 9185
		// (get) Token: 0x0600BDB2 RID: 48562 RVA: 0x003EF604 File Offset: 0x003ED804
		// (set) Token: 0x0600BDB3 RID: 48563 RVA: 0x003EF638 File Offset: 0x003ED838
		public unsafe Coroutine field_Private_Coroutine_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr_field_Private_Coroutine_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Coroutine>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr_field_Private_Coroutine_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170023E2 RID: 9186
		// (get) Token: 0x0600BDB4 RID: 48564 RVA: 0x003EF660 File Offset: 0x003ED860
		// (set) Token: 0x0600BDB5 RID: 48565 RVA: 0x003EF688 File Offset: 0x003ED888
		public unsafe int field_Private_Int32_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr_field_Private_Int32_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
			}
		}

		// Token: 0x040099F2 RID: 39410
		private static readonly IntPtr NativeFieldInfoPtr_field_Protected_ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique_0;

		// Token: 0x040099F3 RID: 39411
		private static readonly IntPtr NativeFieldInfoPtr_field_Protected_ObjectPublicObGHInOBJMInPBAOSiInUnique_0;

		// Token: 0x040099F4 RID: 39412
		private static readonly IntPtr NativeFieldInfoPtr_field_Protected_Int32_0;

		// Token: 0x040099F5 RID: 39413
		private static readonly IntPtr NativeFieldInfoPtr__deviceSelection;

		// Token: 0x040099F6 RID: 39414
		private static readonly IntPtr NativeFieldInfoPtr__desiredDeviceNames;

		// Token: 0x040099F7 RID: 39415
		private static readonly IntPtr NativeFieldInfoPtr__desiredDeviceIndex;

		// Token: 0x040099F8 RID: 39416
		private static readonly IntPtr NativeFieldInfoPtr__modeSelection;

		// Token: 0x040099F9 RID: 39417
		private static readonly IntPtr NativeFieldInfoPtr__desiredAnyResolution;

		// Token: 0x040099FA RID: 39418
		private static readonly IntPtr NativeFieldInfoPtr__desiredResolutions;

		// Token: 0x040099FB RID: 39419
		private static readonly IntPtr NativeFieldInfoPtr__desiredModeIndex;

		// Token: 0x040099FC RID: 39420
		private static readonly IntPtr NativeFieldInfoPtr__maintainAspectRatio;

		// Token: 0x040099FD RID: 39421
		private static readonly IntPtr NativeFieldInfoPtr__desiredFrameRate;

		// Token: 0x040099FE RID: 39422
		private static readonly IntPtr NativeFieldInfoPtr__desiredFormatAny;

		// Token: 0x040099FF RID: 39423
		private static readonly IntPtr NativeFieldInfoPtr__desiredTransparencyFormat;

		// Token: 0x04009A00 RID: 39424
		private static readonly IntPtr NativeFieldInfoPtr__desiredFormat;

		// Token: 0x04009A01 RID: 39425
		private static readonly IntPtr NativeFieldInfoPtr__videoInputSelection;

		// Token: 0x04009A02 RID: 39426
		private static readonly IntPtr NativeFieldInfoPtr__desiredVideoInputs;

		// Token: 0x04009A03 RID: 39427
		private static readonly IntPtr NativeFieldInfoPtr__desiredVideoInputIndex;

		// Token: 0x04009A04 RID: 39428
		private static readonly IntPtr NativeFieldInfoPtr__preferPreviewPin;

		// Token: 0x04009A05 RID: 39429
		private static readonly IntPtr NativeFieldInfoPtr__clockMode;

		// Token: 0x04009A06 RID: 39430
		private static readonly IntPtr NativeFieldInfoPtr__deinterlace;

		// Token: 0x04009A07 RID: 39431
		private static readonly IntPtr NativeFieldInfoPtr__playOnStart;

		// Token: 0x04009A08 RID: 39432
		private static readonly IntPtr NativeFieldInfoPtr__allowTransparency;

		// Token: 0x04009A09 RID: 39433
		private static readonly IntPtr NativeFieldInfoPtr__flipX;

		// Token: 0x04009A0A RID: 39434
		private static readonly IntPtr NativeFieldInfoPtr__flipY;

		// Token: 0x04009A0B RID: 39435
		private static readonly IntPtr NativeFieldInfoPtr__yCbCrRange;

		// Token: 0x04009A0C RID: 39436
		private static readonly IntPtr NativeFieldInfoPtr__updateHotSwap;

		// Token: 0x04009A0D RID: 39437
		private static readonly IntPtr NativeFieldInfoPtr__updateFrameRates;

		// Token: 0x04009A0E RID: 39438
		private static readonly IntPtr NativeFieldInfoPtr__updateSettings;

		// Token: 0x04009A0F RID: 39439
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IntPtr_0;

		// Token: 0x04009A10 RID: 39440
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04009A11 RID: 39441
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_YieldInstruction_0;

		// Token: 0x04009A12 RID: 39442
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Coroutine_0;

		// Token: 0x04009A13 RID: 39443
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

		// Token: 0x04009A14 RID: 39444
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_0;

		// Token: 0x04009A15 RID: 39445
		private static readonly IntPtr NativeMethodInfoPtr_get_OutputTexture_Public_get_Texture_0;

		// Token: 0x04009A16 RID: 39446
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_1;

		// Token: 0x04009A17 RID: 39447
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_2;

		// Token: 0x04009A18 RID: 39448
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique_List_1_String_PDM_0;

		// Token: 0x04009A19 RID: 39449
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Public_Void_0;

		// Token: 0x04009A1A RID: 39450
		private static readonly IntPtr NativeMethodInfoPtr_set_Clock_Public_set_Void_EnumNPublicSealedvaNoDe3vUnique_0;

		// Token: 0x04009A1B RID: 39451
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04009A1C RID: 39452
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_2;

		// Token: 0x04009A1D RID: 39453
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_0;

		// Token: 0x04009A1E RID: 39454
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_PDM_0;

		// Token: 0x04009A1F RID: 39455
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_3;

		// Token: 0x04009A20 RID: 39456
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Texture_0;

		// Token: 0x04009A21 RID: 39457
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_0;

		// Token: 0x04009A22 RID: 39458
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_1;

		// Token: 0x04009A23 RID: 39459
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_EnumPublicSealedvaLiFu3vUnique_0;

		// Token: 0x04009A24 RID: 39460
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Void_0;

		// Token: 0x04009A25 RID: 39461
		private static readonly IntPtr NativeMethodInfoPtr_get_PreferPreviewPin_Public_get_Boolean_0;

		// Token: 0x04009A26 RID: 39462
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_1;

		// Token: 0x04009A27 RID: 39463
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_4;

		// Token: 0x04009A28 RID: 39464
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_2;

		// Token: 0x04009A29 RID: 39465
		private static readonly IntPtr NativeMethodInfoPtr_set_PreferPreviewPin_Public_set_Void_Boolean_0;

		// Token: 0x04009A2A RID: 39466
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_EnumPublicSealedvaLiFu3vUnique_1;

		// Token: 0x04009A2B RID: 39467
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_3;

		// Token: 0x04009A2C RID: 39468
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique_List_1_String_PDM_1;

		// Token: 0x04009A2D RID: 39469
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Int32_0;

		// Token: 0x04009A2E RID: 39470
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique_List_1_String_PDM_2;

		// Token: 0x04009A2F RID: 39471
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Private_Void_2;

		// Token: 0x04009A30 RID: 39472
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_2;

		// Token: 0x04009A31 RID: 39473
		private static readonly IntPtr NativeMethodInfoPtr_SelectDeviceAndMode_Public_Void_0;

		// Token: 0x04009A32 RID: 39474
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_ObjectPublicObGHInOBJMInPBAOSiInUnique_0;

		// Token: 0x04009A33 RID: 39475
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_0;

		// Token: 0x04009A34 RID: 39476
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique_0;

		// Token: 0x04009A35 RID: 39477
		private static readonly IntPtr NativeMethodInfoPtr_get_Clock_Public_get_EnumNPublicSealedvaNoDe3vUnique_0;

		// Token: 0x04009A36 RID: 39478
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_0;

		// Token: 0x04009A37 RID: 39479
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_EnumNPublicSealedvaNoDe3vUnique_0;

		// Token: 0x04009A38 RID: 39480
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_2;

		// Token: 0x04009A39 RID: 39481
		private static readonly IntPtr NativeMethodInfoPtr_get_Device_Public_get_ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique_0;

		// Token: 0x04009A3A RID: 39482
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_ObjectPublicObGHInOBJMInPBAOSiInUnique_ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique_Boolean_List_1_Vector2_Boolean_Single_Boolean_Boolean_EnumNPublicSealedvaRAYURGYURAMP13YURAUnique_PDM_0;

		// Token: 0x04009A3B RID: 39483
		private static readonly IntPtr NativeMethodInfoPtr_set_YCbCrRange_Public_set_Void_EnumPublicSealedvaLiFu3vUnique_0;

		// Token: 0x04009A3C RID: 39484
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_EnumPublicSealedvaLiFu3vUnique_0;

		// Token: 0x04009A3D RID: 39485
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_2;

		// Token: 0x04009A3E RID: 39486
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_0;

		// Token: 0x04009A3F RID: 39487
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_EnumNPublicSealedvaNoDe3vUnique_1;

		// Token: 0x04009A40 RID: 39488
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique_List_1_String_PDM_3;

		// Token: 0x04009A41 RID: 39489
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_1;

		// Token: 0x04009A42 RID: 39490
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_PDM_1;

		// Token: 0x04009A43 RID: 39491
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_ObjectPublicObGHInOBJMInPBAOSiInUnique_ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique_Boolean_List_1_Vector2_Boolean_Single_Boolean_Boolean_EnumNPublicSealedvaRAYURGYURAMP13YURAUnique_PDM_1;

		// Token: 0x04009A44 RID: 39492
		private static readonly IntPtr NativeMethodInfoPtr_Begin_Public_Void_0;

		// Token: 0x04009A45 RID: 39493
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique_0;

		// Token: 0x04009A46 RID: 39494
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_5;

		// Token: 0x04009A47 RID: 39495
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_4;

		// Token: 0x04009A48 RID: 39496
		private static readonly IntPtr NativeMethodInfoPtr_get_YCbCrRange_Public_get_EnumPublicSealedvaLiFu3vUnique_0;

		// Token: 0x04009A49 RID: 39497
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_5;

		// Token: 0x04009A4A RID: 39498
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Texture_1;

		// Token: 0x04009A4B RID: 39499
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_EnumPublicSealedvaLiFu3vUnique_1;

		// Token: 0x04009A4C RID: 39500
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Int32_PDM_0;

		// Token: 0x04009A4D RID: 39501
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique_List_1_String_PDM_4;

		// Token: 0x04009A4E RID: 39502
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_6;

		// Token: 0x04009A4F RID: 39503
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_ObjectPublicObGHInOBJMInPBAOSiInUnique_ObjectPublicIDisposableInHKDLInLi1ObNPJDLiUnique_Boolean_List_1_Vector2_Boolean_Single_Boolean_Boolean_EnumNPublicSealedvaRAYURGYURAMP13YURAUnique_PDM_2;

		// Token: 0x0200041D RID: 1053
		[ObfuscatedName("RenderHeads.Media.AVProLiveCamera.AVProLiveCamera/IAFKEFNDGJL")]
		public enum EnumNPublicSealedvaDeNaIn4vUnique
		{
			// Token: 0x04009A51 RID: 39505
			Default,
			// Token: 0x04009A52 RID: 39506
			Name,
			// Token: 0x04009A53 RID: 39507
			Index
		}

		// Token: 0x0200041E RID: 1054
		[ObfuscatedName("RenderHeads.Media.AVProLiveCamera.AVProLiveCamera/AMEHHMPFCBF")]
		public enum EnumNPublicSealedvaDeReIn4vUnique
		{
			// Token: 0x04009A55 RID: 39509
			Default,
			// Token: 0x04009A56 RID: 39510
			Resolution,
			// Token: 0x04009A57 RID: 39511
			Index
		}

		// Token: 0x0200041F RID: 1055
		[ObfuscatedName("RenderHeads.Media.AVProLiveCamera.AVProLiveCamera/AEFBOEOJDIB")]
		public sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAVBoObObUnique : global::Il2CppSystem.Object
		{
			// Token: 0x0600BDB6 RID: 48566 RVA: 0x003EF6AC File Offset: 0x003ED8AC
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAVBoObObUnique(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AVProLiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAVBoObObUnique>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAVBoObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600BDB7 RID: 48567 RVA: 0x003EF70C File Offset: 0x003ED90C
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAVBoObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600BDB8 RID: 48568 RVA: 0x003EF750 File Offset: 0x003ED950
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 444101, XrefRangeEnd = 444109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAVBoObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x170023EC RID: 9196
			// (get) Token: 0x0600BDB9 RID: 48569 RVA: 0x003EF7A0 File Offset: 0x003ED9A0
			public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAVBoObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x0600BDBA RID: 48570 RVA: 0x003EF7F8 File Offset: 0x003ED9F8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 444109, XrefRangeEnd = 444115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAVBoObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170023ED RID: 9197
			// (get) Token: 0x0600BDBB RID: 48571 RVA: 0x003EF83C File Offset: 0x003EDA3C
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAVBoObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x0600BDBC RID: 48572 RVA: 0x003EF894 File Offset: 0x003EDA94
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAVBoObObUnique()
			{
				Il2CppClassPointerStore<AVProLiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAVBoObObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AVProLiveCamera>.NativeClassPtr, "AEFBOEOJDIB");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AVProLiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAVBoObObUnique>.NativeClassPtr);
				AVProLiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAVBoObObUnique.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AVProLiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAVBoObObUnique>.NativeClassPtr, "<>1__state");
				AVProLiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAVBoObObUnique.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AVProLiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAVBoObObUnique>.NativeClassPtr, "<>2__current");
				AVProLiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAVBoObObUnique.NativeFieldInfoPtr_field_Public_AVProLiveCamera_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AVProLiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAVBoObObUnique>.NativeClassPtr, "<>4__this");
				AVProLiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAVBoObObUnique.NativeFieldInfoPtr__hasUpdatedThisFrame_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AVProLiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAVBoObObUnique>.NativeClassPtr, "<hasUpdatedThisFrame>5__2");
				AVProLiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAVBoObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAVBoObObUnique>.NativeClassPtr, 100693689);
				AVProLiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAVBoObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAVBoObObUnique>.NativeClassPtr, 100693690);
				AVProLiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAVBoObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAVBoObObUnique>.NativeClassPtr, 100693691);
				AVProLiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAVBoObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAVBoObObUnique>.NativeClassPtr, 100693692);
				AVProLiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAVBoObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAVBoObObUnique>.NativeClassPtr, 100693693);
				AVProLiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAVBoObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAVBoObObUnique>.NativeClassPtr, 100693694);
			}

			// Token: 0x0600BDBD RID: 48573 RVA: 0x00003C40 File Offset: 0x00001E40
			public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAVBoObObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170023E8 RID: 9192
			// (get) Token: 0x0600BDBE RID: 48574 RVA: 0x003EF988 File Offset: 0x003EDB88
			// (set) Token: 0x0600BDBF RID: 48575 RVA: 0x003EF9B0 File Offset: 0x003EDBB0
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAVBoObObUnique.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAVBoObObUnique.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x170023E9 RID: 9193
			// (get) Token: 0x0600BDC0 RID: 48576 RVA: 0x003EF9D4 File Offset: 0x003EDBD4
			// (set) Token: 0x0600BDC1 RID: 48577 RVA: 0x003EFA08 File Offset: 0x003EDC08
			public unsafe global::Il2CppSystem.Object field_Private_Object_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAVBoObObUnique.NativeFieldInfoPtr_field_Private_Object_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAVBoObObUnique.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170023EA RID: 9194
			// (get) Token: 0x0600BDC2 RID: 48578 RVA: 0x003EFA30 File Offset: 0x003EDC30
			// (set) Token: 0x0600BDC3 RID: 48579 RVA: 0x003EFA64 File Offset: 0x003EDC64
			public unsafe AVProLiveCamera field_Public_AVProLiveCamera_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAVBoObObUnique.NativeFieldInfoPtr_field_Public_AVProLiveCamera_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AVProLiveCamera>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAVBoObObUnique.NativeFieldInfoPtr_field_Public_AVProLiveCamera_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170023EB RID: 9195
			// (get) Token: 0x0600BDC4 RID: 48580 RVA: 0x003EFA8C File Offset: 0x003EDC8C
			// (set) Token: 0x0600BDC5 RID: 48581 RVA: 0x003EFAB4 File Offset: 0x003EDCB4
			public unsafe bool _hasUpdatedThisFrame_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAVBoObObUnique.NativeFieldInfoPtr__hasUpdatedThisFrame_5__2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAVBoObObUnique.NativeFieldInfoPtr__hasUpdatedThisFrame_5__2)) = value;
				}
			}

			// Token: 0x04009A58 RID: 39512
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04009A59 RID: 39513
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

			// Token: 0x04009A5A RID: 39514
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_AVProLiveCamera_0;

			// Token: 0x04009A5B RID: 39515
			private static readonly IntPtr NativeFieldInfoPtr__hasUpdatedThisFrame_5__2;

			// Token: 0x04009A5C RID: 39516
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04009A5D RID: 39517
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04009A5E RID: 39518
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04009A5F RID: 39519
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04009A60 RID: 39520
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04009A61 RID: 39521
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}
