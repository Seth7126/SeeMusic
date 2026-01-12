using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal.Internal
{
	// Token: 0x020001B6 RID: 438
	public static class NormalReconstruction : Object
	{
		// Token: 0x06001C81 RID: 7297 RVA: 0x0007BB58 File Offset: 0x00079D58
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 744250, RefRangeEnd = 744252, XrefRangeStart = 744233, XrefRangeEnd = 744250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetupProperties(CommandBuffer cmd, [In] ref CameraData cameraData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(cameraData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NormalReconstruction.NativeMethodInfoPtr_SetupProperties_Public_Static_Void_CommandBuffer_byref_CameraData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C82 RID: 7298 RVA: 0x0007BBBC File Offset: 0x00079DBC
		// Note: this type is marked as 'beforefieldinit'.
		static NormalReconstruction()
		{
			Il2CppClassPointerStore<NormalReconstruction>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.Internal", "NormalReconstruction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NormalReconstruction>.NativeClassPtr);
			NormalReconstruction.NativeFieldInfoPtr_s_NormalReconstructionMatrixID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NormalReconstruction>.NativeClassPtr, "s_NormalReconstructionMatrixID");
			NormalReconstruction.NativeFieldInfoPtr_s_NormalReconstructionMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NormalReconstruction>.NativeClassPtr, "s_NormalReconstructionMatrix");
			NormalReconstruction.NativeMethodInfoPtr_SetupProperties_Public_Static_Void_CommandBuffer_byref_CameraData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NormalReconstruction>.NativeClassPtr, 100665758);
		}

		// Token: 0x06001C83 RID: 7299 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public NormalReconstruction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000A47 RID: 2631
		// (get) Token: 0x06001C84 RID: 7300 RVA: 0x0007BC28 File Offset: 0x00079E28
		// (set) Token: 0x06001C85 RID: 7301 RVA: 0x0007BC46 File Offset: 0x00079E46
		public unsafe static int s_NormalReconstructionMatrixID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(NormalReconstruction.NativeFieldInfoPtr_s_NormalReconstructionMatrixID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NormalReconstruction.NativeFieldInfoPtr_s_NormalReconstructionMatrixID, (void*)(&value));
			}
		}

		// Token: 0x17000A48 RID: 2632
		// (get) Token: 0x06001C86 RID: 7302 RVA: 0x0007BC58 File Offset: 0x00079E58
		// (set) Token: 0x06001C87 RID: 7303 RVA: 0x0007BC83 File Offset: 0x00079E83
		public unsafe static Il2CppStructArray<Matrix4x4> s_NormalReconstructionMatrix
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NormalReconstruction.NativeFieldInfoPtr_s_NormalReconstructionMatrix, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Matrix4x4>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NormalReconstruction.NativeFieldInfoPtr_s_NormalReconstructionMatrix, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001420 RID: 5152
		private static readonly IntPtr NativeFieldInfoPtr_s_NormalReconstructionMatrixID;

		// Token: 0x04001421 RID: 5153
		private static readonly IntPtr NativeFieldInfoPtr_s_NormalReconstructionMatrix;

		// Token: 0x04001422 RID: 5154
		private static readonly IntPtr NativeMethodInfoPtr_SetupProperties_Public_Static_Void_CommandBuffer_byref_CameraData_0;
	}
}
