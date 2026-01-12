using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x0200083D RID: 2109
	[StructLayout(2)]
	public struct GraphicsFence
	{
		// Token: 0x06002A8A RID: 10890 RVA: 0x00087A0C File Offset: 0x00085C0C
		[CallerCount(0)]
		public unsafe static SynchronisationStageFlags TranslateSynchronizationStageToFlags(SynchronisationStage s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref s;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsFence.NativeMethodInfoPtr_TranslateSynchronizationStageToFlags_Internal_Static_SynchronisationStageFlags_SynchronisationStage_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002A8B RID: 10891 RVA: 0x00087A60 File Offset: 0x00085C60
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 841436, RefRangeEnd = 841438, XrefRangeStart = 841431, XrefRangeEnd = 841436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitPostAllocation()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsFence.NativeMethodInfoPtr_InitPostAllocation_Internal_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A8C RID: 10892 RVA: 0x00087A94 File Offset: 0x00085C94
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 841443, RefRangeEnd = 841444, XrefRangeStart = 841438, XrefRangeEnd = 841443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsFencePending()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsFence.NativeMethodInfoPtr_IsFencePending_Internal_Boolean_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002A8D RID: 10893 RVA: 0x00087AD8 File Offset: 0x00085CD8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 841446, RefRangeEnd = 841447, XrefRangeStart = 841444, XrefRangeEnd = 841446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Validate()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsFence.NativeMethodInfoPtr_Validate_Internal_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A8E RID: 10894 RVA: 0x00087B0C File Offset: 0x00085D0C
		[CallerCount(0)]
		public unsafe int GetPlatformNotSupportedVersion()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsFence.NativeMethodInfoPtr_GetPlatformNotSupportedVersion_Private_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002A8F RID: 10895 RVA: 0x00087B50 File Offset: 0x00085D50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 841447, XrefRangeEnd = 841449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetVersionNumber(IntPtr fencePtr)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref fencePtr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsFence.NativeMethodInfoPtr_GetVersionNumber_Private_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002A90 RID: 10896 RVA: 0x00087BA4 File Offset: 0x00085DA4
		// Note: this type is marked as 'beforefieldinit'.
		static GraphicsFence()
		{
			Il2CppClassPointerStore<GraphicsFence>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Rendering", "GraphicsFence");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GraphicsFence>.NativeClassPtr);
			GraphicsFence.NativeFieldInfoPtr_m_Ptr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GraphicsFence>.NativeClassPtr, "m_Ptr");
			GraphicsFence.NativeFieldInfoPtr_m_Version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GraphicsFence>.NativeClassPtr, "m_Version");
			GraphicsFence.NativeFieldInfoPtr_m_FenceType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GraphicsFence>.NativeClassPtr, "m_FenceType");
			GraphicsFence.NativeMethodInfoPtr_TranslateSynchronizationStageToFlags_Internal_Static_SynchronisationStageFlags_SynchronisationStage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsFence>.NativeClassPtr, 100666407);
			GraphicsFence.NativeMethodInfoPtr_InitPostAllocation_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsFence>.NativeClassPtr, 100666408);
			GraphicsFence.NativeMethodInfoPtr_IsFencePending_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsFence>.NativeClassPtr, 100666409);
			GraphicsFence.NativeMethodInfoPtr_Validate_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsFence>.NativeClassPtr, 100666410);
			GraphicsFence.NativeMethodInfoPtr_GetPlatformNotSupportedVersion_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsFence>.NativeClassPtr, 100666411);
			GraphicsFence.NativeMethodInfoPtr_GetVersionNumber_Private_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsFence>.NativeClassPtr, 100666412);
			GraphicsFence.HasFencePassed_InternalDelegateField = IL2CPP.ResolveICall<GraphicsFence.HasFencePassed_InternalDelegate>("UnityEngine.Rendering.GraphicsFence::HasFencePassed_Internal");
		}

		// Token: 0x06002A91 RID: 10897 RVA: 0x00087C97 File Offset: 0x00085E97
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<GraphicsFence>.NativeClassPtr, ref this));
		}

		// Token: 0x17000644 RID: 1604
		// (get) Token: 0x06002A92 RID: 10898 RVA: 0x00087CAC File Offset: 0x00085EAC
		public bool passed
		{
			get
			{
				this.Validate();
				bool flag = !SystemInfo.supportsGraphicsFence || (this.m_FenceType == GraphicsFenceType.AsyncQueueSynchronisation && !SystemInfo.supportsAsyncCompute);
				if (flag)
				{
					throw new NotSupportedException("Cannot determine if this GraphicsFence has passed as this platform has not implemented GraphicsFences.");
				}
				bool flag2 = !this.IsFencePending();
				return flag2 || GraphicsFence.HasFencePassed_Internal(this.m_Ptr);
			}
		}

		// Token: 0x06002A93 RID: 10899 RVA: 0x00087D0D File Offset: 0x00085F0D
		public static bool HasFencePassed_Internal(IntPtr fencePtr)
		{
			return GraphicsFence.HasFencePassed_InternalDelegateField(fencePtr);
		}

		// Token: 0x04001A54 RID: 6740
		private static readonly IntPtr NativeFieldInfoPtr_m_Ptr;

		// Token: 0x04001A55 RID: 6741
		private static readonly IntPtr NativeFieldInfoPtr_m_Version;

		// Token: 0x04001A56 RID: 6742
		private static readonly IntPtr NativeFieldInfoPtr_m_FenceType;

		// Token: 0x04001A57 RID: 6743
		private static readonly IntPtr NativeMethodInfoPtr_TranslateSynchronizationStageToFlags_Internal_Static_SynchronisationStageFlags_SynchronisationStage_0;

		// Token: 0x04001A58 RID: 6744
		private static readonly IntPtr NativeMethodInfoPtr_InitPostAllocation_Internal_Void_0;

		// Token: 0x04001A59 RID: 6745
		private static readonly IntPtr NativeMethodInfoPtr_IsFencePending_Internal_Boolean_0;

		// Token: 0x04001A5A RID: 6746
		private static readonly IntPtr NativeMethodInfoPtr_Validate_Internal_Void_0;

		// Token: 0x04001A5B RID: 6747
		private static readonly IntPtr NativeMethodInfoPtr_GetPlatformNotSupportedVersion_Private_Int32_0;

		// Token: 0x04001A5C RID: 6748
		private static readonly IntPtr NativeMethodInfoPtr_GetVersionNumber_Private_Static_Int32_IntPtr_0;

		// Token: 0x04001A5D RID: 6749
		[FieldOffset(0)]
		public IntPtr m_Ptr;

		// Token: 0x04001A5E RID: 6750
		[FieldOffset(8)]
		public int m_Version;

		// Token: 0x04001A5F RID: 6751
		[FieldOffset(12)]
		public GraphicsFenceType m_FenceType;

		// Token: 0x04001A60 RID: 6752
		private static readonly GraphicsFence.HasFencePassed_InternalDelegate HasFencePassed_InternalDelegateField;

		// Token: 0x0200083E RID: 2110
		// (Invoke) Token: 0x06002A95 RID: 10901
		private delegate bool HasFencePassed_InternalDelegate(IntPtr fencePtr);
	}
}
