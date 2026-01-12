using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.LookDev
{
	// Token: 0x020001A4 RID: 420
	public class StageRuntimeInterface : Object
	{
		// Token: 0x0600133A RID: 4922 RVA: 0x0005E47C File Offset: 0x0005C67C
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 602317, RefRangeEnd = 602327, XrefRangeStart = 602317, XrefRangeEnd = 602327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StageRuntimeInterface(Func<bool, GameObject> AddGameObject, Func<Camera> GetCamera, Func<Light> GetSunLight)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StageRuntimeInterface>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(AddGameObject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(GetCamera);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(GetSunLight);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StageRuntimeInterface.NativeMethodInfoPtr__ctor_Public_Void_Func_2_Boolean_GameObject_Func_1_Camera_Func_1_Light_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600133B RID: 4923 RVA: 0x0005E510 File Offset: 0x0005C710
		[CallerCount(0)]
		public unsafe GameObject AddGameObject(bool persistent = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref persistent;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StageRuntimeInterface.NativeMethodInfoPtr_AddGameObject_Public_GameObject_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
			}
		}

		// Token: 0x17000552 RID: 1362
		// (get) Token: 0x0600133C RID: 4924 RVA: 0x0005E578 File Offset: 0x0005C778
		public unsafe Camera camera
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StageRuntimeInterface.NativeMethodInfoPtr_get_camera_Public_get_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr3) : null;
			}
		}

		// Token: 0x17000553 RID: 1363
		// (get) Token: 0x0600133D RID: 4925 RVA: 0x0005E5D0 File Offset: 0x0005C7D0
		public unsafe Light sunLight
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StageRuntimeInterface.NativeMethodInfoPtr_get_sunLight_Public_get_Light_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Light>(intPtr3) : null;
			}
		}

		// Token: 0x0600133E RID: 4926 RVA: 0x0005E628 File Offset: 0x0005C828
		// Note: this type is marked as 'beforefieldinit'.
		static StageRuntimeInterface()
		{
			Il2CppClassPointerStore<StageRuntimeInterface>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering.LookDev", "StageRuntimeInterface");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StageRuntimeInterface>.NativeClassPtr);
			StageRuntimeInterface.NativeFieldInfoPtr_m_AddGameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StageRuntimeInterface>.NativeClassPtr, "m_AddGameObject");
			StageRuntimeInterface.NativeFieldInfoPtr_m_GetCamera = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StageRuntimeInterface>.NativeClassPtr, "m_GetCamera");
			StageRuntimeInterface.NativeFieldInfoPtr_m_GetSunLight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StageRuntimeInterface>.NativeClassPtr, "m_GetSunLight");
			StageRuntimeInterface.NativeFieldInfoPtr_SRPData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StageRuntimeInterface>.NativeClassPtr, "SRPData");
			StageRuntimeInterface.NativeMethodInfoPtr__ctor_Public_Void_Func_2_Boolean_GameObject_Func_1_Camera_Func_1_Light_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StageRuntimeInterface>.NativeClassPtr, 100665383);
			StageRuntimeInterface.NativeMethodInfoPtr_AddGameObject_Public_GameObject_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StageRuntimeInterface>.NativeClassPtr, 100665384);
			StageRuntimeInterface.NativeMethodInfoPtr_get_camera_Public_get_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StageRuntimeInterface>.NativeClassPtr, 100665385);
			StageRuntimeInterface.NativeMethodInfoPtr_get_sunLight_Public_get_Light_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StageRuntimeInterface>.NativeClassPtr, 100665386);
		}

		// Token: 0x0600133F RID: 4927 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public StageRuntimeInterface(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700054E RID: 1358
		// (get) Token: 0x06001340 RID: 4928 RVA: 0x0005E6F8 File Offset: 0x0005C8F8
		// (set) Token: 0x06001341 RID: 4929 RVA: 0x0005E72C File Offset: 0x0005C92C
		public unsafe Func<bool, GameObject> m_AddGameObject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StageRuntimeInterface.NativeFieldInfoPtr_m_AddGameObject);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<bool, GameObject>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StageRuntimeInterface.NativeFieldInfoPtr_m_AddGameObject), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700054F RID: 1359
		// (get) Token: 0x06001342 RID: 4930 RVA: 0x0005E754 File Offset: 0x0005C954
		// (set) Token: 0x06001343 RID: 4931 RVA: 0x0005E788 File Offset: 0x0005C988
		public unsafe Func<Camera> m_GetCamera
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StageRuntimeInterface.NativeFieldInfoPtr_m_GetCamera);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Camera>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StageRuntimeInterface.NativeFieldInfoPtr_m_GetCamera), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000550 RID: 1360
		// (get) Token: 0x06001344 RID: 4932 RVA: 0x0005E7B0 File Offset: 0x0005C9B0
		// (set) Token: 0x06001345 RID: 4933 RVA: 0x0005E7E4 File Offset: 0x0005C9E4
		public unsafe Func<Light> m_GetSunLight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StageRuntimeInterface.NativeFieldInfoPtr_m_GetSunLight);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Light>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StageRuntimeInterface.NativeFieldInfoPtr_m_GetSunLight), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000551 RID: 1361
		// (get) Token: 0x06001346 RID: 4934 RVA: 0x0005E80C File Offset: 0x0005CA0C
		// (set) Token: 0x06001347 RID: 4935 RVA: 0x0005E840 File Offset: 0x0005CA40
		public unsafe Object SRPData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StageRuntimeInterface.NativeFieldInfoPtr_SRPData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StageRuntimeInterface.NativeFieldInfoPtr_SRPData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000DFE RID: 3582
		private static readonly IntPtr NativeFieldInfoPtr_m_AddGameObject;

		// Token: 0x04000DFF RID: 3583
		private static readonly IntPtr NativeFieldInfoPtr_m_GetCamera;

		// Token: 0x04000E00 RID: 3584
		private static readonly IntPtr NativeFieldInfoPtr_m_GetSunLight;

		// Token: 0x04000E01 RID: 3585
		private static readonly IntPtr NativeFieldInfoPtr_SRPData;

		// Token: 0x04000E02 RID: 3586
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Func_2_Boolean_GameObject_Func_1_Camera_Func_1_Light_0;

		// Token: 0x04000E03 RID: 3587
		private static readonly IntPtr NativeMethodInfoPtr_AddGameObject_Public_GameObject_Boolean_0;

		// Token: 0x04000E04 RID: 3588
		private static readonly IntPtr NativeMethodInfoPtr_get_camera_Public_get_Camera_0;

		// Token: 0x04000E05 RID: 3589
		private static readonly IntPtr NativeMethodInfoPtr_get_sunLight_Public_get_Light_0;
	}
}
