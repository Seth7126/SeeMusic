using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000139 RID: 313
	[StructLayout(2)]
	public struct RenderTargetHandle
	{
		// Token: 0x17000650 RID: 1616
		// (get) Token: 0x0600121B RID: 4635 RVA: 0x00051894 File Offset: 0x0004FA94
		// (set) Token: 0x0600121A RID: 4634 RVA: 0x0005184C File Offset: 0x0004FA4C
		public unsafe int id
		{
			[CallerCount(132)]
			[CachedScanResults(RefRangeStart = 34294, RefRangeEnd = 34426, XrefRangeStart = 34294, XrefRangeEnd = 34426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTargetHandle.NativeMethodInfoPtr_get_id_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 34268, RefRangeEnd = 34286, XrefRangeStart = 34268, XrefRangeEnd = 34286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTargetHandle.NativeMethodInfoPtr_set_id_Public_set_Void_Int32_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000651 RID: 1617
		// (get) Token: 0x0600121D RID: 4637 RVA: 0x00051920 File Offset: 0x0004FB20
		// (set) Token: 0x0600121C RID: 4636 RVA: 0x000518D8 File Offset: 0x0004FAD8
		public unsafe RenderTargetIdentifier rtid
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTargetHandle.NativeMethodInfoPtr_get_rtid_Private_get_RenderTargetIdentifier_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTargetHandle.NativeMethodInfoPtr_set_rtid_Private_set_Void_RenderTargetIdentifier_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600121E RID: 4638 RVA: 0x00051964 File Offset: 0x0004FB64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 735876, XrefRangeEnd = 735879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenderTargetHandle(RenderTargetIdentifier renderTargetIdentifier)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref renderTargetIdentifier;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTargetHandle.NativeMethodInfoPtr__ctor_Public_Void_RenderTargetIdentifier_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600121F RID: 4639 RVA: 0x000519AC File Offset: 0x0004FBAC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 735884, RefRangeEnd = 735886, XrefRangeStart = 735879, XrefRangeEnd = 735884, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RenderTargetHandle GetCameraTarget(XRPass xr)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(xr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTargetHandle.NativeMethodInfoPtr_GetCameraTarget_Internal_Static_RenderTargetHandle_XRPass_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001220 RID: 4640 RVA: 0x00051A04 File Offset: 0x0004FC04
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 735890, RefRangeEnd = 735902, XrefRangeStart = 735886, XrefRangeEnd = 735890, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init(string shaderProperty)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(shaderProperty);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTargetHandle.NativeMethodInfoPtr_Init_Public_Void_String_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001221 RID: 4641 RVA: 0x00051A50 File Offset: 0x0004FC50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 735902, XrefRangeEnd = 735905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init(RenderTargetIdentifier renderTargetIdentifier)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref renderTargetIdentifier;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTargetHandle.NativeMethodInfoPtr_Init_Public_Void_RenderTargetIdentifier_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001222 RID: 4642 RVA: 0x00051A98 File Offset: 0x0004FC98
		[CallerCount(38)]
		[CachedScanResults(RefRangeStart = 735913, RefRangeEnd = 735951, XrefRangeStart = 735905, XrefRangeEnd = 735913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenderTargetIdentifier Identifier()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTargetHandle.NativeMethodInfoPtr_Identifier_Public_RenderTargetIdentifier_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001223 RID: 4643 RVA: 0x00051ADC File Offset: 0x0004FCDC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 735954, RefRangeEnd = 735957, XrefRangeStart = 735951, XrefRangeEnd = 735954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasInternalRenderTargetId()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTargetHandle.NativeMethodInfoPtr_HasInternalRenderTargetId_Public_Boolean_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001224 RID: 4644 RVA: 0x00051B20 File Offset: 0x0004FD20
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 735969, RefRangeEnd = 735978, XrefRangeStart = 735957, XrefRangeEnd = 735969, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(RenderTargetHandle other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTargetHandle.NativeMethodInfoPtr_Equals_Public_Boolean_RenderTargetHandle_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001225 RID: 4645 RVA: 0x00051B74 File Offset: 0x0004FD74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 735978, XrefRangeEnd = 735984, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTargetHandle.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001226 RID: 4646 RVA: 0x00051BCC File Offset: 0x0004FDCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 735984, XrefRangeEnd = 735987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTargetHandle.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001227 RID: 4647 RVA: 0x00051C10 File Offset: 0x0004FE10
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 735991, RefRangeEnd = 736000, XrefRangeStart = 735987, XrefRangeEnd = 735991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(RenderTargetHandle c1, RenderTargetHandle c2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref c2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTargetHandle.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_RenderTargetHandle_RenderTargetHandle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001228 RID: 4648 RVA: 0x00051C78 File Offset: 0x0004FE78
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 736004, RefRangeEnd = 736008, XrefRangeStart = 736000, XrefRangeEnd = 736004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(RenderTargetHandle c1, RenderTargetHandle c2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref c2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTargetHandle.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_RenderTargetHandle_RenderTargetHandle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001229 RID: 4649 RVA: 0x00051CE0 File Offset: 0x0004FEE0
		// Note: this type is marked as 'beforefieldinit'.
		static RenderTargetHandle()
		{
			Il2CppClassPointerStore<RenderTargetHandle>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "RenderTargetHandle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderTargetHandle>.NativeClassPtr);
			RenderTargetHandle.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderTargetHandle>.NativeClassPtr, "<id>k__BackingField");
			RenderTargetHandle.NativeFieldInfoPtr_field_Private_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderTargetHandle>.NativeClassPtr, "<rtid>k__BackingField");
			RenderTargetHandle.NativeFieldInfoPtr_CameraTarget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderTargetHandle>.NativeClassPtr, "CameraTarget");
			RenderTargetHandle.NativeMethodInfoPtr_set_id_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTargetHandle>.NativeClassPtr, 100664997);
			RenderTargetHandle.NativeMethodInfoPtr_get_id_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTargetHandle>.NativeClassPtr, 100664998);
			RenderTargetHandle.NativeMethodInfoPtr_set_rtid_Private_set_Void_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTargetHandle>.NativeClassPtr, 100664999);
			RenderTargetHandle.NativeMethodInfoPtr_get_rtid_Private_get_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTargetHandle>.NativeClassPtr, 100665000);
			RenderTargetHandle.NativeMethodInfoPtr__ctor_Public_Void_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTargetHandle>.NativeClassPtr, 100665001);
			RenderTargetHandle.NativeMethodInfoPtr_GetCameraTarget_Internal_Static_RenderTargetHandle_XRPass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTargetHandle>.NativeClassPtr, 100665002);
			RenderTargetHandle.NativeMethodInfoPtr_Init_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTargetHandle>.NativeClassPtr, 100665003);
			RenderTargetHandle.NativeMethodInfoPtr_Init_Public_Void_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTargetHandle>.NativeClassPtr, 100665004);
			RenderTargetHandle.NativeMethodInfoPtr_Identifier_Public_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTargetHandle>.NativeClassPtr, 100665005);
			RenderTargetHandle.NativeMethodInfoPtr_HasInternalRenderTargetId_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTargetHandle>.NativeClassPtr, 100665006);
			RenderTargetHandle.NativeMethodInfoPtr_Equals_Public_Boolean_RenderTargetHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTargetHandle>.NativeClassPtr, 100665007);
			RenderTargetHandle.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTargetHandle>.NativeClassPtr, 100665008);
			RenderTargetHandle.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTargetHandle>.NativeClassPtr, 100665009);
			RenderTargetHandle.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_RenderTargetHandle_RenderTargetHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTargetHandle>.NativeClassPtr, 100665010);
			RenderTargetHandle.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_RenderTargetHandle_RenderTargetHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTargetHandle>.NativeClassPtr, 100665011);
		}

		// Token: 0x0600122A RID: 4650 RVA: 0x00051E78 File Offset: 0x00050078
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<RenderTargetHandle>.NativeClassPtr, ref this));
		}

		// Token: 0x1700064F RID: 1615
		// (get) Token: 0x0600122B RID: 4651 RVA: 0x00051E8C File Offset: 0x0005008C
		// (set) Token: 0x0600122C RID: 4652 RVA: 0x00051EAA File Offset: 0x000500AA
		public unsafe static RenderTargetHandle CameraTarget
		{
			get
			{
				RenderTargetHandle renderTargetHandle;
				IL2CPP.il2cpp_field_static_get_value(RenderTargetHandle.NativeFieldInfoPtr_CameraTarget, (void*)(&renderTargetHandle));
				return renderTargetHandle;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderTargetHandle.NativeFieldInfoPtr_CameraTarget, (void*)(&value));
			}
		}

		// Token: 0x04000CE5 RID: 3301
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04000CE6 RID: 3302
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_RenderTargetIdentifier_0;

		// Token: 0x04000CE7 RID: 3303
		private static readonly IntPtr NativeFieldInfoPtr_CameraTarget;

		// Token: 0x04000CE8 RID: 3304
		private static readonly IntPtr NativeMethodInfoPtr_set_id_Public_set_Void_Int32_0;

		// Token: 0x04000CE9 RID: 3305
		private static readonly IntPtr NativeMethodInfoPtr_get_id_Public_get_Int32_0;

		// Token: 0x04000CEA RID: 3306
		private static readonly IntPtr NativeMethodInfoPtr_set_rtid_Private_set_Void_RenderTargetIdentifier_0;

		// Token: 0x04000CEB RID: 3307
		private static readonly IntPtr NativeMethodInfoPtr_get_rtid_Private_get_RenderTargetIdentifier_0;

		// Token: 0x04000CEC RID: 3308
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RenderTargetIdentifier_0;

		// Token: 0x04000CED RID: 3309
		private static readonly IntPtr NativeMethodInfoPtr_GetCameraTarget_Internal_Static_RenderTargetHandle_XRPass_0;

		// Token: 0x04000CEE RID: 3310
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_String_0;

		// Token: 0x04000CEF RID: 3311
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_RenderTargetIdentifier_0;

		// Token: 0x04000CF0 RID: 3312
		private static readonly IntPtr NativeMethodInfoPtr_Identifier_Public_RenderTargetIdentifier_0;

		// Token: 0x04000CF1 RID: 3313
		private static readonly IntPtr NativeMethodInfoPtr_HasInternalRenderTargetId_Public_Boolean_0;

		// Token: 0x04000CF2 RID: 3314
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Boolean_RenderTargetHandle_0;

		// Token: 0x04000CF3 RID: 3315
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000CF4 RID: 3316
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04000CF5 RID: 3317
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_RenderTargetHandle_RenderTargetHandle_0;

		// Token: 0x04000CF6 RID: 3318
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_RenderTargetHandle_RenderTargetHandle_0;

		// Token: 0x04000CF7 RID: 3319
		[FieldOffset(0)]
		public int field_Private_Int32_0;

		// Token: 0x04000CF8 RID: 3320
		[FieldOffset(8)]
		public RenderTargetIdentifier field_Private_RenderTargetIdentifier_0;
	}
}
