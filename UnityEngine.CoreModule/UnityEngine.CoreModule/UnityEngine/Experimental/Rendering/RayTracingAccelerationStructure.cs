using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace UnityEngine.Experimental.Rendering
{
	// Token: 0x02000C91 RID: 3217
	public sealed class RayTracingAccelerationStructure
	{
		// Token: 0x06003CE5 RID: 15589 RVA: 0x000B56D5 File Offset: 0x000B38D5
		public override void Finalize()
		{
			this.Dispose(false);
		}

		// Token: 0x06003CE6 RID: 15590 RVA: 0x000B56EB File Offset: 0x000B38EB
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06003CE7 RID: 15591 RVA: 0x0000386C File Offset: 0x00001A6C
		public void Dispose(bool disposing)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003CE8 RID: 15592 RVA: 0x000B56FD File Offset: 0x000B38FD
		public static IntPtr Create(RayTracingAccelerationStructure.RASSettings desc)
		{
			return RayTracingAccelerationStructure.Create_Injected(ref desc);
		}

		// Token: 0x06003CE9 RID: 15593 RVA: 0x000B5706 File Offset: 0x000B3906
		public static void Destroy(RayTracingAccelerationStructure accelStruct)
		{
			RayTracingAccelerationStructure.DestroyDelegateField(IL2CPP.Il2CppObjectBaseToPtr(accelStruct));
		}

		// Token: 0x06003CEB RID: 15595 RVA: 0x000B57EC File Offset: 0x000B39EC
		public void Release()
		{
			this.Dispose();
		}

		// Token: 0x06003CEC RID: 15596 RVA: 0x000B57F6 File Offset: 0x000B39F6
		public void Build()
		{
			this.Build(Vector3.zero);
		}

		// Token: 0x06003CED RID: 15597 RVA: 0x000B57F6 File Offset: 0x000B39F6
		public void Update()
		{
			this.Build(Vector3.zero);
		}

		// Token: 0x06003CEE RID: 15598 RVA: 0x000B5805 File Offset: 0x000B3A05
		public void Build(Vector3 relativeOrigin)
		{
			this.Build_Injected(ref relativeOrigin);
		}

		// Token: 0x06003CEF RID: 15599 RVA: 0x000B580F File Offset: 0x000B3A0F
		public void Update(Vector3 relativeOrigin)
		{
			this.Update_Injected(ref relativeOrigin);
		}

		// Token: 0x06003CF0 RID: 15600 RVA: 0x000B581C File Offset: 0x000B3A1C
		public void AddInstance(Renderer targetRenderer, [Optional] Il2CppStructArray<bool> subMeshMask, [Optional] Il2CppStructArray<bool> subMeshTransparencyFlags, [Optional] bool enableTriangleCulling, [Optional] bool frontTriangleCounterClockwise, [Optional] uint mask, [Optional] uint id)
		{
			RayTracingAccelerationStructure.AddInstanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(targetRenderer), IL2CPP.Il2CppObjectBaseToPtr(subMeshMask), IL2CPP.Il2CppObjectBaseToPtr(subMeshTransparencyFlags), enableTriangleCulling, frontTriangleCounterClockwise, mask, id);
		}

		// Token: 0x06003CF1 RID: 15601 RVA: 0x000B5864 File Offset: 0x000B3A64
		public void AddInstance(Renderer targetRenderer, Il2CppStructArray<RayTracingSubMeshFlags> subMeshFlags, [Optional] bool enableTriangleCulling, [Optional] bool frontTriangleCounterClockwise, [Optional] uint mask, [Optional] uint id)
		{
			this.AddInstanceSubMeshFlagsArray(targetRenderer, subMeshFlags, enableTriangleCulling, frontTriangleCounterClockwise, mask, id);
		}

		// Token: 0x06003CF2 RID: 15602 RVA: 0x000B5877 File Offset: 0x000B3A77
		public void RemoveInstance(Renderer targetRenderer)
		{
			RayTracingAccelerationStructure.RemoveInstanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(targetRenderer));
		}

		// Token: 0x06003CF3 RID: 15603 RVA: 0x000B5894 File Offset: 0x000B3A94
		public void AddInstance(GraphicsBuffer aabbBuffer, uint numElements, Material material, bool isCutOff, [Optional] bool enableTriangleCulling, [Optional] bool frontTriangleCounterClockwise, [Optional] uint mask, [Optional] bool reuseBounds, [Optional] uint id)
		{
			this.AddInstance_Procedural(aabbBuffer, numElements, material, Matrix4x4.identity, isCutOff, enableTriangleCulling, frontTriangleCounterClockwise, mask, reuseBounds, id);
		}

		// Token: 0x06003CF4 RID: 15604 RVA: 0x000B58C0 File Offset: 0x000B3AC0
		public void AddInstance(GraphicsBuffer aabbBuffer, uint numElements, Material material, Matrix4x4 instanceTransform, bool isCutOff, [Optional] bool enableTriangleCulling, [Optional] bool frontTriangleCounterClockwise, [Optional] uint mask, [Optional] bool reuseBounds, [Optional] uint id)
		{
			this.AddInstance_Procedural(aabbBuffer, numElements, material, instanceTransform, isCutOff, enableTriangleCulling, frontTriangleCounterClockwise, mask, reuseBounds, id);
		}

		// Token: 0x06003CF5 RID: 15605 RVA: 0x000B58E8 File Offset: 0x000B3AE8
		public void AddInstance_Procedural(GraphicsBuffer aabbBuffer, uint numElements, Material material, Matrix4x4 instanceTransform, bool isCutOff, [Optional] bool enableTriangleCulling, [Optional] bool frontTriangleCounterClockwise, [Optional] uint mask, [Optional] bool reuseBounds, [Optional] uint id)
		{
			this.AddInstance_Procedural_Injected(aabbBuffer, numElements, material, ref instanceTransform, isCutOff, enableTriangleCulling, frontTriangleCounterClockwise, mask, reuseBounds, id);
		}

		// Token: 0x06003CF6 RID: 15606 RVA: 0x000B590C File Offset: 0x000B3B0C
		public void UpdateInstanceTransform(Renderer renderer)
		{
			RayTracingAccelerationStructure.UpdateInstanceTransformDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(renderer));
		}

		// Token: 0x06003CF7 RID: 15607 RVA: 0x000B5927 File Offset: 0x000B3B27
		public void UpdateInstanceMask(Renderer renderer, uint mask)
		{
			RayTracingAccelerationStructure.UpdateInstanceMaskDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(renderer), mask);
		}

		// Token: 0x06003CF8 RID: 15608 RVA: 0x000B5946 File Offset: 0x000B3B46
		public void UpdateInstanceID(Renderer renderer, uint instanceID)
		{
			RayTracingAccelerationStructure.UpdateInstanceIDDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(renderer), instanceID);
		}

		// Token: 0x06003CF9 RID: 15609 RVA: 0x000B5965 File Offset: 0x000B3B65
		public ulong GetSize()
		{
			return RayTracingAccelerationStructure.GetSizeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06003CFA RID: 15610 RVA: 0x000B5977 File Offset: 0x000B3B77
		public uint GetInstanceCount()
		{
			return RayTracingAccelerationStructure.GetInstanceCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06003CFB RID: 15611 RVA: 0x000B5989 File Offset: 0x000B3B89
		public void AddInstanceSubMeshFlagsArray(Renderer targetRenderer, Il2CppStructArray<RayTracingSubMeshFlags> subMeshFlags, [Optional] bool enableTriangleCulling, [Optional] bool frontTriangleCounterClockwise, [Optional] uint mask, [Optional] uint id)
		{
			RayTracingAccelerationStructure.AddInstanceSubMeshFlagsArrayDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(targetRenderer), IL2CPP.Il2CppObjectBaseToPtr(subMeshFlags), enableTriangleCulling, frontTriangleCounterClockwise, mask, id);
		}

		// Token: 0x06003CFC RID: 15612 RVA: 0x000B59BD File Offset: 0x000B3BBD
		public static IntPtr Create_Injected(ref RayTracingAccelerationStructure.RASSettings desc)
		{
			return RayTracingAccelerationStructure.Create_InjectedDelegateField(ref desc);
		}

		// Token: 0x06003CFD RID: 15613 RVA: 0x000B59CD File Offset: 0x000B3BCD
		public void Build_Injected(ref Vector3 relativeOrigin)
		{
			RayTracingAccelerationStructure.Build_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref relativeOrigin);
		}

		// Token: 0x06003CFE RID: 15614 RVA: 0x000B59E3 File Offset: 0x000B3BE3
		public void Update_Injected(ref Vector3 relativeOrigin)
		{
			RayTracingAccelerationStructure.Update_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref relativeOrigin);
		}

		// Token: 0x06003CFF RID: 15615 RVA: 0x000B59FC File Offset: 0x000B3BFC
		public void AddInstance_Procedural_Injected(GraphicsBuffer aabbBuffer, uint numElements, Material material, ref Matrix4x4 instanceTransform, bool isCutOff, [Optional] bool enableTriangleCulling, [Optional] bool frontTriangleCounterClockwise, [Optional] uint mask, [Optional] bool reuseBounds, [Optional] uint id)
		{
			RayTracingAccelerationStructure.AddInstance_Procedural_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(aabbBuffer), numElements, IL2CPP.Il2CppObjectBaseToPtr(material), ref instanceTransform, isCutOff, enableTriangleCulling, frontTriangleCounterClockwise, mask, reuseBounds, id);
		}

		// Token: 0x0400278B RID: 10123
		private static readonly RayTracingAccelerationStructure.DestroyDelegate DestroyDelegateField = IL2CPP.ResolveICall<RayTracingAccelerationStructure.DestroyDelegate>("UnityEngine.Experimental.Rendering.RayTracingAccelerationStructure::Destroy");

		// Token: 0x0400278C RID: 10124
		private static readonly RayTracingAccelerationStructure.AddInstanceDelegate AddInstanceDelegateField = IL2CPP.ResolveICall<RayTracingAccelerationStructure.AddInstanceDelegate>("UnityEngine.Experimental.Rendering.RayTracingAccelerationStructure::AddInstance");

		// Token: 0x0400278D RID: 10125
		private static readonly RayTracingAccelerationStructure.RemoveInstanceDelegate RemoveInstanceDelegateField = IL2CPP.ResolveICall<RayTracingAccelerationStructure.RemoveInstanceDelegate>("UnityEngine.Experimental.Rendering.RayTracingAccelerationStructure::RemoveInstance");

		// Token: 0x0400278E RID: 10126
		private static readonly RayTracingAccelerationStructure.UpdateInstanceTransformDelegate UpdateInstanceTransformDelegateField = IL2CPP.ResolveICall<RayTracingAccelerationStructure.UpdateInstanceTransformDelegate>("UnityEngine.Experimental.Rendering.RayTracingAccelerationStructure::UpdateInstanceTransform");

		// Token: 0x0400278F RID: 10127
		private static readonly RayTracingAccelerationStructure.UpdateInstanceMaskDelegate UpdateInstanceMaskDelegateField = IL2CPP.ResolveICall<RayTracingAccelerationStructure.UpdateInstanceMaskDelegate>("UnityEngine.Experimental.Rendering.RayTracingAccelerationStructure::UpdateInstanceMask");

		// Token: 0x04002790 RID: 10128
		private static readonly RayTracingAccelerationStructure.UpdateInstanceIDDelegate UpdateInstanceIDDelegateField = IL2CPP.ResolveICall<RayTracingAccelerationStructure.UpdateInstanceIDDelegate>("UnityEngine.Experimental.Rendering.RayTracingAccelerationStructure::UpdateInstanceID");

		// Token: 0x04002791 RID: 10129
		private static readonly RayTracingAccelerationStructure.GetSizeDelegate GetSizeDelegateField = IL2CPP.ResolveICall<RayTracingAccelerationStructure.GetSizeDelegate>("UnityEngine.Experimental.Rendering.RayTracingAccelerationStructure::GetSize");

		// Token: 0x04002792 RID: 10130
		private static readonly RayTracingAccelerationStructure.GetInstanceCountDelegate GetInstanceCountDelegateField = IL2CPP.ResolveICall<RayTracingAccelerationStructure.GetInstanceCountDelegate>("UnityEngine.Experimental.Rendering.RayTracingAccelerationStructure::GetInstanceCount");

		// Token: 0x04002793 RID: 10131
		private static readonly RayTracingAccelerationStructure.AddInstanceSubMeshFlagsArrayDelegate AddInstanceSubMeshFlagsArrayDelegateField = IL2CPP.ResolveICall<RayTracingAccelerationStructure.AddInstanceSubMeshFlagsArrayDelegate>("UnityEngine.Experimental.Rendering.RayTracingAccelerationStructure::AddInstanceSubMeshFlagsArray");

		// Token: 0x04002794 RID: 10132
		private static readonly RayTracingAccelerationStructure.Create_InjectedDelegate Create_InjectedDelegateField = IL2CPP.ResolveICall<RayTracingAccelerationStructure.Create_InjectedDelegate>("UnityEngine.Experimental.Rendering.RayTracingAccelerationStructure::Create_Injected");

		// Token: 0x04002795 RID: 10133
		private static readonly RayTracingAccelerationStructure.Build_InjectedDelegate Build_InjectedDelegateField = IL2CPP.ResolveICall<RayTracingAccelerationStructure.Build_InjectedDelegate>("UnityEngine.Experimental.Rendering.RayTracingAccelerationStructure::Build_Injected");

		// Token: 0x04002796 RID: 10134
		private static readonly RayTracingAccelerationStructure.Update_InjectedDelegate Update_InjectedDelegateField = IL2CPP.ResolveICall<RayTracingAccelerationStructure.Update_InjectedDelegate>("UnityEngine.Experimental.Rendering.RayTracingAccelerationStructure::Update_Injected");

		// Token: 0x04002797 RID: 10135
		private static readonly RayTracingAccelerationStructure.AddInstance_Procedural_InjectedDelegate AddInstance_Procedural_InjectedDelegateField = IL2CPP.ResolveICall<RayTracingAccelerationStructure.AddInstance_Procedural_InjectedDelegate>("UnityEngine.Experimental.Rendering.RayTracingAccelerationStructure::AddInstance_Procedural_Injected");

		// Token: 0x02000C92 RID: 3218
		public enum RayTracingModeMask
		{
			// Token: 0x04002799 RID: 10137
			Nothing,
			// Token: 0x0400279A RID: 10138
			Static = 2,
			// Token: 0x0400279B RID: 10139
			DynamicTransform = 4,
			// Token: 0x0400279C RID: 10140
			DynamicGeometry = 8,
			// Token: 0x0400279D RID: 10141
			Everything = 14
		}

		// Token: 0x02000C93 RID: 3219
		public enum ManagementMode
		{
			// Token: 0x0400279F RID: 10143
			Manual,
			// Token: 0x040027A0 RID: 10144
			Automatic
		}

		// Token: 0x02000C94 RID: 3220
		public struct RASSettings
		{
		}

		// Token: 0x02000C95 RID: 3221
		// (Invoke) Token: 0x06003D01 RID: 15617
		private delegate void DestroyDelegate(IntPtr accelStruct);

		// Token: 0x02000C96 RID: 3222
		// (Invoke) Token: 0x06003D03 RID: 15619
		private delegate void AddInstanceDelegate(IntPtr @this, IntPtr targetRenderer, IntPtr subMeshMask, IntPtr subMeshTransparencyFlags, bool enableTriangleCulling, bool frontTriangleCounterClockwise, uint mask, uint id);

		// Token: 0x02000C97 RID: 3223
		// (Invoke) Token: 0x06003D05 RID: 15621
		private delegate void RemoveInstanceDelegate(IntPtr @this, IntPtr targetRenderer);

		// Token: 0x02000C98 RID: 3224
		// (Invoke) Token: 0x06003D07 RID: 15623
		private delegate void UpdateInstanceTransformDelegate(IntPtr @this, IntPtr renderer);

		// Token: 0x02000C99 RID: 3225
		// (Invoke) Token: 0x06003D09 RID: 15625
		private delegate void UpdateInstanceMaskDelegate(IntPtr @this, IntPtr renderer, uint mask);

		// Token: 0x02000C9A RID: 3226
		// (Invoke) Token: 0x06003D0B RID: 15627
		private delegate void UpdateInstanceIDDelegate(IntPtr @this, IntPtr renderer, uint instanceID);

		// Token: 0x02000C9B RID: 3227
		// (Invoke) Token: 0x06003D0D RID: 15629
		private delegate ulong GetSizeDelegate(IntPtr @this);

		// Token: 0x02000C9C RID: 3228
		// (Invoke) Token: 0x06003D0F RID: 15631
		private delegate uint GetInstanceCountDelegate(IntPtr @this);

		// Token: 0x02000C9D RID: 3229
		// (Invoke) Token: 0x06003D11 RID: 15633
		private delegate void AddInstanceSubMeshFlagsArrayDelegate(IntPtr @this, IntPtr targetRenderer, IntPtr subMeshFlags, bool enableTriangleCulling, bool frontTriangleCounterClockwise, uint mask, uint id);

		// Token: 0x02000C9E RID: 3230
		// (Invoke) Token: 0x06003D13 RID: 15635
		private delegate IntPtr Create_InjectedDelegate(IntPtr desc);

		// Token: 0x02000C9F RID: 3231
		// (Invoke) Token: 0x06003D15 RID: 15637
		private delegate void Build_InjectedDelegate(IntPtr @this, IntPtr relativeOrigin);

		// Token: 0x02000CA0 RID: 3232
		// (Invoke) Token: 0x06003D17 RID: 15639
		private delegate void Update_InjectedDelegate(IntPtr @this, IntPtr relativeOrigin);

		// Token: 0x02000CA1 RID: 3233
		// (Invoke) Token: 0x06003D19 RID: 15641
		private delegate void AddInstance_Procedural_InjectedDelegate(IntPtr @this, IntPtr aabbBuffer, uint numElements, IntPtr material, IntPtr instanceTransform, bool isCutOff, bool enableTriangleCulling, bool frontTriangleCounterClockwise, uint mask, bool reuseBounds, uint id);
	}
}
