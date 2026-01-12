using System;
using Il2CppInterop.Runtime;
using Unity.Collections;
using UnityEngine;

namespace Unity.Rendering.HybridV2
{
	// Token: 0x02000A3E RID: 2622
	public class HybridV2ShaderReflection
	{
		// Token: 0x06003625 RID: 13861 RVA: 0x000AEDED File Offset: 0x000ACFED
		public static IntPtr GetDOTSInstancingCbuffersPointer(global::UnityEngine.Shader shader, ref int cbufferCount)
		{
			return HybridV2ShaderReflection.GetDOTSInstancingCbuffersPointerDelegateField(IL2CPP.Il2CppObjectBaseToPtr(shader), ref cbufferCount);
		}

		// Token: 0x06003627 RID: 13863 RVA: 0x000AEE35 File Offset: 0x000AD035
		public static IntPtr GetDOTSInstancingPropertiesPointer(global::UnityEngine.Shader shader, ref int propertyCount)
		{
			return HybridV2ShaderReflection.GetDOTSInstancingPropertiesPointerDelegateField(IL2CPP.Il2CppObjectBaseToPtr(shader), ref propertyCount);
		}

		// Token: 0x06003628 RID: 13864 RVA: 0x000AEE4E File Offset: 0x000AD04E
		public static uint GetDOTSReflectionVersionNumber()
		{
			return HybridV2ShaderReflection.GetDOTSReflectionVersionNumberDelegateField();
		}

		// Token: 0x06003629 RID: 13865 RVA: 0x0000386C File Offset: 0x00001A6C
		public static Unity.Collections.NativeArray<DOTSInstancingCbuffer> GetDOTSInstancingCbuffers(global::UnityEngine.Shader shader)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600362A RID: 13866 RVA: 0x0000386C File Offset: 0x00001A6C
		public static Unity.Collections.NativeArray<DOTSInstancingProperty> GetDOTSInstancingProperties(global::UnityEngine.Shader shader)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x040023FD RID: 9213
		private static readonly HybridV2ShaderReflection.GetDOTSInstancingCbuffersPointerDelegate GetDOTSInstancingCbuffersPointerDelegateField = IL2CPP.ResolveICall<HybridV2ShaderReflection.GetDOTSInstancingCbuffersPointerDelegate>("Unity.Rendering.HybridV2.HybridV2ShaderReflection::GetDOTSInstancingCbuffersPointer");

		// Token: 0x040023FE RID: 9214
		private static readonly HybridV2ShaderReflection.GetDOTSInstancingPropertiesPointerDelegate GetDOTSInstancingPropertiesPointerDelegateField = IL2CPP.ResolveICall<HybridV2ShaderReflection.GetDOTSInstancingPropertiesPointerDelegate>("Unity.Rendering.HybridV2.HybridV2ShaderReflection::GetDOTSInstancingPropertiesPointer");

		// Token: 0x040023FF RID: 9215
		private static readonly HybridV2ShaderReflection.GetDOTSReflectionVersionNumberDelegate GetDOTSReflectionVersionNumberDelegateField = IL2CPP.ResolveICall<HybridV2ShaderReflection.GetDOTSReflectionVersionNumberDelegate>("Unity.Rendering.HybridV2.HybridV2ShaderReflection::GetDOTSReflectionVersionNumber");

		// Token: 0x02000A3F RID: 2623
		// (Invoke) Token: 0x0600362C RID: 13868
		private delegate IntPtr GetDOTSInstancingCbuffersPointerDelegate(IntPtr shader, IntPtr cbufferCount);

		// Token: 0x02000A40 RID: 2624
		// (Invoke) Token: 0x0600362E RID: 13870
		private delegate IntPtr GetDOTSInstancingPropertiesPointerDelegate(IntPtr shader, IntPtr propertyCount);

		// Token: 0x02000A41 RID: 2625
		// (Invoke) Token: 0x06003630 RID: 13872
		private delegate uint GetDOTSReflectionVersionNumberDelegate();
	}
}
