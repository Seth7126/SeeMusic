using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Rendering;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	// Token: 0x0200003F RID: 63
	public sealed class RenderGraphParameters : ValueType
	{
		// Token: 0x06000348 RID: 840 RVA: 0x0000F8E0 File Offset: 0x0000DAE0
		// Note: this type is marked as 'beforefieldinit'.
		static RenderGraphParameters()
		{
			Il2CppClassPointerStore<RenderGraphParameters>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Experimental.Rendering.RenderGraphModule", "RenderGraphParameters");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderGraphParameters>.NativeClassPtr);
			RenderGraphParameters.NativeFieldInfoPtr_executionName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphParameters>.NativeClassPtr, "executionName");
			RenderGraphParameters.NativeFieldInfoPtr_currentFrameIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphParameters>.NativeClassPtr, "currentFrameIndex");
			RenderGraphParameters.NativeFieldInfoPtr_rendererListCulling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphParameters>.NativeClassPtr, "rendererListCulling");
			RenderGraphParameters.NativeFieldInfoPtr_scriptableRenderContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphParameters>.NativeClassPtr, "scriptableRenderContext");
			RenderGraphParameters.NativeFieldInfoPtr_commandBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphParameters>.NativeClassPtr, "commandBuffer");
		}

		// Token: 0x06000349 RID: 841 RVA: 0x0000415B File Offset: 0x0000235B
		public RenderGraphParameters(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600034A RID: 842 RVA: 0x0000F974 File Offset: 0x0000DB74
		public RenderGraphParameters()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderGraphParameters>.NativeClassPtr))
		{
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x0600034B RID: 843 RVA: 0x0000F988 File Offset: 0x0000DB88
		// (set) Token: 0x0600034C RID: 844 RVA: 0x0000F9B1 File Offset: 0x0000DBB1
		public unsafe string executionName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphParameters.NativeFieldInfoPtr_executionName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphParameters.NativeFieldInfoPtr_executionName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x0600034D RID: 845 RVA: 0x0000F9D8 File Offset: 0x0000DBD8
		// (set) Token: 0x0600034E RID: 846 RVA: 0x0000FA00 File Offset: 0x0000DC00
		public unsafe int currentFrameIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphParameters.NativeFieldInfoPtr_currentFrameIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphParameters.NativeFieldInfoPtr_currentFrameIndex)) = value;
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x0600034F RID: 847 RVA: 0x0000FA24 File Offset: 0x0000DC24
		// (set) Token: 0x06000350 RID: 848 RVA: 0x0000FA4C File Offset: 0x0000DC4C
		public unsafe bool rendererListCulling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphParameters.NativeFieldInfoPtr_rendererListCulling);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphParameters.NativeFieldInfoPtr_rendererListCulling)) = value;
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x06000351 RID: 849 RVA: 0x0000FA70 File Offset: 0x0000DC70
		// (set) Token: 0x06000352 RID: 850 RVA: 0x0000FA98 File Offset: 0x0000DC98
		public unsafe ScriptableRenderContext scriptableRenderContext
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphParameters.NativeFieldInfoPtr_scriptableRenderContext);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphParameters.NativeFieldInfoPtr_scriptableRenderContext)) = value;
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000353 RID: 851 RVA: 0x0000FABC File Offset: 0x0000DCBC
		// (set) Token: 0x06000354 RID: 852 RVA: 0x0000FAF0 File Offset: 0x0000DCF0
		public unsafe CommandBuffer commandBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphParameters.NativeFieldInfoPtr_commandBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CommandBuffer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphParameters.NativeFieldInfoPtr_commandBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000267 RID: 615
		private static readonly IntPtr NativeFieldInfoPtr_executionName;

		// Token: 0x04000268 RID: 616
		private static readonly IntPtr NativeFieldInfoPtr_currentFrameIndex;

		// Token: 0x04000269 RID: 617
		private static readonly IntPtr NativeFieldInfoPtr_rendererListCulling;

		// Token: 0x0400026A RID: 618
		private static readonly IntPtr NativeFieldInfoPtr_scriptableRenderContext;

		// Token: 0x0400026B RID: 619
		private static readonly IntPtr NativeFieldInfoPtr_commandBuffer;
	}
}
