using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Collections.ObjectModel;
using Il2CppSystem.Reflection;

namespace UnityEngine.Rendering
{
	// Token: 0x02000165 RID: 357
	[Serializable]
	public class VolumeComponent : ScriptableObject
	{
		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x06001175 RID: 4469 RVA: 0x000557C0 File Offset: 0x000539C0
		// (set) Token: 0x06001176 RID: 4470 RVA: 0x0005580C File Offset: 0x00053A0C
		public unsafe string displayName
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeComponent.NativeMethodInfoPtr_get_displayName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeComponent.NativeMethodInfoPtr_set_displayName_Protected_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x06001177 RID: 4471 RVA: 0x00055868 File Offset: 0x00053A68
		// (set) Token: 0x06001178 RID: 4472 RVA: 0x000558C0 File Offset: 0x00053AC0
		public unsafe ReadOnlyCollection<VolumeParameter> parameters
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeComponent.NativeMethodInfoPtr_get_parameters_Public_get_ReadOnlyCollection_1_VolumeParameter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<VolumeParameter>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeComponent.NativeMethodInfoPtr_set_parameters_Private_set_Void_ReadOnlyCollection_1_VolumeParameter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001179 RID: 4473 RVA: 0x0005591C File Offset: 0x00053B1C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 937587, RefRangeEnd = 937589, XrefRangeStart = 937534, XrefRangeEnd = 937587, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FindParameters(Object o, List<VolumeParameter> parameters, Func<FieldInfo, bool> filter = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parameters);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(filter);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeComponent.NativeMethodInfoPtr_FindParameters_Internal_Static_Void_Object_List_1_VolumeParameter_Func_2_FieldInfo_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600117A RID: 4474 RVA: 0x00055998 File Offset: 0x00053B98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 937589, XrefRangeEnd = 937628, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VolumeComponent.NativeMethodInfoPtr_OnEnable_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600117B RID: 4475 RVA: 0x000559E8 File Offset: 0x00053BE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 937628, XrefRangeEnd = 937645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VolumeComponent.NativeMethodInfoPtr_OnDisable_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600117C RID: 4476 RVA: 0x00055A38 File Offset: 0x00053C38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 937645, XrefRangeEnd = 937654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Override(VolumeComponent state, float interpFactor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref interpFactor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VolumeComponent.NativeMethodInfoPtr_Override_Public_Virtual_New_Void_VolumeComponent_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600117D RID: 4477 RVA: 0x00055AB0 File Offset: 0x00053CB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 937654, XrefRangeEnd = 937655, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetAllOverridesTo(bool state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeComponent.NativeMethodInfoPtr_SetAllOverridesTo_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600117E RID: 4478 RVA: 0x00055B04 File Offset: 0x00053D04
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 937680, RefRangeEnd = 937683, XrefRangeStart = 937655, XrefRangeEnd = 937680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetOverridesTo(IEnumerable<VolumeParameter> enumerable, bool state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(enumerable);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref state;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeComponent.NativeMethodInfoPtr_SetOverridesTo_Internal_Void_IEnumerable_1_VolumeParameter_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600117F RID: 4479 RVA: 0x00055B70 File Offset: 0x00053D70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 937683, XrefRangeEnd = 937690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VolumeComponent.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001180 RID: 4480 RVA: 0x00055BCC File Offset: 0x00053DCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 937690, XrefRangeEnd = 937691, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VolumeComponent.NativeMethodInfoPtr_OnDestroy_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001181 RID: 4481 RVA: 0x00055C1C File Offset: 0x00053E1C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 937700, RefRangeEnd = 937702, XrefRangeStart = 937691, XrefRangeEnd = 937700, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Release()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeComponent.NativeMethodInfoPtr_Release_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001182 RID: 4482 RVA: 0x00055C60 File Offset: 0x00053E60
		[CallerCount(17)]
		[CachedScanResults(RefRangeStart = 937707, RefRangeEnd = 937724, XrefRangeStart = 937702, XrefRangeEnd = 937707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VolumeComponent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VolumeComponent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeComponent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001183 RID: 4483 RVA: 0x00055CAC File Offset: 0x00053EAC
		// Note: this type is marked as 'beforefieldinit'.
		static VolumeComponent()
		{
			Il2CppClassPointerStore<VolumeComponent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "VolumeComponent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VolumeComponent>.NativeClassPtr);
			VolumeComponent.NativeFieldInfoPtr_active = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumeComponent>.NativeClassPtr, "active");
			VolumeComponent.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumeComponent>.NativeClassPtr, "<displayName>k__BackingField");
			VolumeComponent.NativeFieldInfoPtr_field_Private_ReadOnlyCollection_1_VolumeParameter_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumeComponent>.NativeClassPtr, "<parameters>k__BackingField");
			VolumeComponent.NativeMethodInfoPtr_get_displayName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeComponent>.NativeClassPtr, 100665171);
			VolumeComponent.NativeMethodInfoPtr_set_displayName_Protected_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeComponent>.NativeClassPtr, 100665172);
			VolumeComponent.NativeMethodInfoPtr_get_parameters_Public_get_ReadOnlyCollection_1_VolumeParameter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeComponent>.NativeClassPtr, 100665173);
			VolumeComponent.NativeMethodInfoPtr_set_parameters_Private_set_Void_ReadOnlyCollection_1_VolumeParameter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeComponent>.NativeClassPtr, 100665174);
			VolumeComponent.NativeMethodInfoPtr_FindParameters_Internal_Static_Void_Object_List_1_VolumeParameter_Func_2_FieldInfo_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeComponent>.NativeClassPtr, 100665175);
			VolumeComponent.NativeMethodInfoPtr_OnEnable_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeComponent>.NativeClassPtr, 100665176);
			VolumeComponent.NativeMethodInfoPtr_OnDisable_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeComponent>.NativeClassPtr, 100665177);
			VolumeComponent.NativeMethodInfoPtr_Override_Public_Virtual_New_Void_VolumeComponent_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeComponent>.NativeClassPtr, 100665178);
			VolumeComponent.NativeMethodInfoPtr_SetAllOverridesTo_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeComponent>.NativeClassPtr, 100665179);
			VolumeComponent.NativeMethodInfoPtr_SetOverridesTo_Internal_Void_IEnumerable_1_VolumeParameter_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeComponent>.NativeClassPtr, 100665180);
			VolumeComponent.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeComponent>.NativeClassPtr, 100665181);
			VolumeComponent.NativeMethodInfoPtr_OnDestroy_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeComponent>.NativeClassPtr, 100665182);
			VolumeComponent.NativeMethodInfoPtr_Release_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeComponent>.NativeClassPtr, 100665183);
			VolumeComponent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeComponent>.NativeClassPtr, 100665184);
		}

		// Token: 0x06001184 RID: 4484 RVA: 0x0000C200 File Offset: 0x0000A400
		public VolumeComponent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x06001185 RID: 4485 RVA: 0x00055E30 File Offset: 0x00054030
		// (set) Token: 0x06001186 RID: 4486 RVA: 0x00055E58 File Offset: 0x00054058
		public unsafe bool active
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumeComponent.NativeFieldInfoPtr_active);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumeComponent.NativeFieldInfoPtr_active)) = value;
			}
		}

		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x06001187 RID: 4487 RVA: 0x00055E7C File Offset: 0x0005407C
		// (set) Token: 0x06001188 RID: 4488 RVA: 0x00055EA5 File Offset: 0x000540A5
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumeComponent.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumeComponent.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x06001189 RID: 4489 RVA: 0x00055ECC File Offset: 0x000540CC
		// (set) Token: 0x0600118A RID: 4490 RVA: 0x00055F00 File Offset: 0x00054100
		public unsafe ReadOnlyCollection<VolumeParameter> field_Private_ReadOnlyCollection_1_VolumeParameter_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumeComponent.NativeFieldInfoPtr_field_Private_ReadOnlyCollection_1_VolumeParameter_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<VolumeParameter>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumeComponent.NativeFieldInfoPtr_field_Private_ReadOnlyCollection_1_VolumeParameter_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000CE5 RID: 3301
		private static readonly IntPtr NativeFieldInfoPtr_active;

		// Token: 0x04000CE6 RID: 3302
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04000CE7 RID: 3303
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ReadOnlyCollection_1_VolumeParameter_0;

		// Token: 0x04000CE8 RID: 3304
		private static readonly IntPtr NativeMethodInfoPtr_get_displayName_Public_get_String_0;

		// Token: 0x04000CE9 RID: 3305
		private static readonly IntPtr NativeMethodInfoPtr_set_displayName_Protected_set_Void_String_0;

		// Token: 0x04000CEA RID: 3306
		private static readonly IntPtr NativeMethodInfoPtr_get_parameters_Public_get_ReadOnlyCollection_1_VolumeParameter_0;

		// Token: 0x04000CEB RID: 3307
		private static readonly IntPtr NativeMethodInfoPtr_set_parameters_Private_set_Void_ReadOnlyCollection_1_VolumeParameter_0;

		// Token: 0x04000CEC RID: 3308
		private static readonly IntPtr NativeMethodInfoPtr_FindParameters_Internal_Static_Void_Object_List_1_VolumeParameter_Func_2_FieldInfo_Boolean_0;

		// Token: 0x04000CED RID: 3309
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Protected_Virtual_New_Void_0;

		// Token: 0x04000CEE RID: 3310
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Protected_Virtual_New_Void_0;

		// Token: 0x04000CEF RID: 3311
		private static readonly IntPtr NativeMethodInfoPtr_Override_Public_Virtual_New_Void_VolumeComponent_Single_0;

		// Token: 0x04000CF0 RID: 3312
		private static readonly IntPtr NativeMethodInfoPtr_SetAllOverridesTo_Public_Void_Boolean_0;

		// Token: 0x04000CF1 RID: 3313
		private static readonly IntPtr NativeMethodInfoPtr_SetOverridesTo_Internal_Void_IEnumerable_1_VolumeParameter_Boolean_0;

		// Token: 0x04000CF2 RID: 3314
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04000CF3 RID: 3315
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Protected_Virtual_New_Void_0;

		// Token: 0x04000CF4 RID: 3316
		private static readonly IntPtr NativeMethodInfoPtr_Release_Public_Void_0;

		// Token: 0x04000CF5 RID: 3317
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000166 RID: 358
		public sealed class Indent : PropertyAttribute
		{
			// Token: 0x0600118B RID: 4491 RVA: 0x00055F28 File Offset: 0x00054128
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Indent(int relativeAmount = 1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VolumeComponent.Indent>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref relativeAmount;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeComponent.Indent.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600118C RID: 4492 RVA: 0x00055F88 File Offset: 0x00054188
			// Note: this type is marked as 'beforefieldinit'.
			static Indent()
			{
				Il2CppClassPointerStore<VolumeComponent.Indent>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VolumeComponent>.NativeClassPtr, "Indent");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VolumeComponent.Indent>.NativeClassPtr);
				VolumeComponent.Indent.NativeFieldInfoPtr_relativeAmount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumeComponent.Indent>.NativeClassPtr, "relativeAmount");
				VolumeComponent.Indent.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeComponent.Indent>.NativeClassPtr, 100665185);
			}

			// Token: 0x0600118D RID: 4493 RVA: 0x00055FDB File Offset: 0x000541DB
			public Indent(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170004F6 RID: 1270
			// (get) Token: 0x0600118E RID: 4494 RVA: 0x00055FE4 File Offset: 0x000541E4
			// (set) Token: 0x0600118F RID: 4495 RVA: 0x0005600C File Offset: 0x0005420C
			public unsafe int relativeAmount
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumeComponent.Indent.NativeFieldInfoPtr_relativeAmount);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumeComponent.Indent.NativeFieldInfoPtr_relativeAmount)) = value;
				}
			}

			// Token: 0x04000CF6 RID: 3318
			private static readonly IntPtr NativeFieldInfoPtr_relativeAmount;

			// Token: 0x04000CF7 RID: 3319
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;
		}

		// Token: 0x02000167 RID: 359
		[ObfuscatedName("UnityEngine.Rendering.VolumeComponent/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2FiInUnique : Object
		{
			// Token: 0x06001190 RID: 4496 RVA: 0x00056030 File Offset: 0x00054230
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2FiInUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VolumeComponent.ObjectCompilerGeneratedNPrivateSealedObFu2FiInUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeComponent.ObjectCompilerGeneratedNPrivateSealedObFu2FiInUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001191 RID: 4497 RVA: 0x0005607C File Offset: 0x0005427C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 937533, XrefRangeEnd = 937534, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _FindParameters_b__10_0(FieldInfo t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeComponent.ObjectCompilerGeneratedNPrivateSealedObFu2FiInUnique.NativeMethodInfoPtr__FindParameters_b__10_0_Internal_Int32_FieldInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001192 RID: 4498 RVA: 0x000560E4 File Offset: 0x000542E4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2FiInUnique()
			{
				Il2CppClassPointerStore<VolumeComponent.ObjectCompilerGeneratedNPrivateSealedObFu2FiInUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VolumeComponent>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VolumeComponent.ObjectCompilerGeneratedNPrivateSealedObFu2FiInUnique>.NativeClassPtr);
				VolumeComponent.ObjectCompilerGeneratedNPrivateSealedObFu2FiInUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumeComponent.ObjectCompilerGeneratedNPrivateSealedObFu2FiInUnique>.NativeClassPtr, "<>9");
				VolumeComponent.ObjectCompilerGeneratedNPrivateSealedObFu2FiInUnique.NativeFieldInfoPtr___9__10_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumeComponent.ObjectCompilerGeneratedNPrivateSealedObFu2FiInUnique>.NativeClassPtr, "<>9__10_0");
				VolumeComponent.ObjectCompilerGeneratedNPrivateSealedObFu2FiInUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeComponent.ObjectCompilerGeneratedNPrivateSealedObFu2FiInUnique>.NativeClassPtr, 100665187);
				VolumeComponent.ObjectCompilerGeneratedNPrivateSealedObFu2FiInUnique.NativeMethodInfoPtr__FindParameters_b__10_0_Internal_Int32_FieldInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeComponent.ObjectCompilerGeneratedNPrivateSealedObFu2FiInUnique>.NativeClassPtr, 100665188);
			}

			// Token: 0x06001193 RID: 4499 RVA: 0x00003BB0 File Offset: 0x00001DB0
			public ObjectCompilerGeneratedNPrivateSealedObFu2FiInUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170004F7 RID: 1271
			// (get) Token: 0x06001194 RID: 4500 RVA: 0x00056160 File Offset: 0x00054360
			// (set) Token: 0x06001195 RID: 4501 RVA: 0x0005618B File Offset: 0x0005438B
			public unsafe static VolumeComponent.ObjectCompilerGeneratedNPrivateSealedObFu2FiInUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(VolumeComponent.ObjectCompilerGeneratedNPrivateSealedObFu2FiInUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VolumeComponent.ObjectCompilerGeneratedNPrivateSealedObFu2FiInUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(VolumeComponent.ObjectCompilerGeneratedNPrivateSealedObFu2FiInUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170004F8 RID: 1272
			// (get) Token: 0x06001196 RID: 4502 RVA: 0x000561A0 File Offset: 0x000543A0
			// (set) Token: 0x06001197 RID: 4503 RVA: 0x000561CB File Offset: 0x000543CB
			public unsafe static Func<FieldInfo, int> __9__10_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(VolumeComponent.ObjectCompilerGeneratedNPrivateSealedObFu2FiInUnique.NativeFieldInfoPtr___9__10_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<FieldInfo, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(VolumeComponent.ObjectCompilerGeneratedNPrivateSealedObFu2FiInUnique.NativeFieldInfoPtr___9__10_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000CF8 RID: 3320
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000CF9 RID: 3321
			private static readonly IntPtr NativeFieldInfoPtr___9__10_0;

			// Token: 0x04000CFA RID: 3322
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000CFB RID: 3323
			private static readonly IntPtr NativeMethodInfoPtr__FindParameters_b__10_0_Internal_Int32_FieldInfo_0;
		}
	}
}
