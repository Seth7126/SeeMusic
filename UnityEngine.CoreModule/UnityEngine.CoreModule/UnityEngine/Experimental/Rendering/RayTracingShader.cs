using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace UnityEngine.Experimental.Rendering
{
	// Token: 0x02000CB0 RID: 3248
	public sealed class RayTracingShader : Object
	{
		// Token: 0x06003D34 RID: 15668 RVA: 0x000B5B39 File Offset: 0x000B3D39
		public void SetFloat(string name, float val)
		{
			this.SetFloat(Shader.PropertyToID(name), val);
		}

		// Token: 0x06003D35 RID: 15669 RVA: 0x000B5B4A File Offset: 0x000B3D4A
		public void SetInt(string name, int val)
		{
			this.SetInt(Shader.PropertyToID(name), val);
		}

		// Token: 0x06003D36 RID: 15670 RVA: 0x000B5B5B File Offset: 0x000B3D5B
		public void SetVector(string name, Vector4 val)
		{
			this.SetVector(Shader.PropertyToID(name), val);
		}

		// Token: 0x06003D37 RID: 15671 RVA: 0x000B5B6C File Offset: 0x000B3D6C
		public void SetMatrix(string name, Matrix4x4 val)
		{
			this.SetMatrix(Shader.PropertyToID(name), val);
		}

		// Token: 0x06003D38 RID: 15672 RVA: 0x000B5B7D File Offset: 0x000B3D7D
		public void SetVectorArray(string name, Il2CppStructArray<Vector4> values)
		{
			this.SetVectorArray(Shader.PropertyToID(name), values);
		}

		// Token: 0x06003D39 RID: 15673 RVA: 0x000B5B8E File Offset: 0x000B3D8E
		public void SetMatrixArray(string name, Il2CppStructArray<Matrix4x4> values)
		{
			this.SetMatrixArray(Shader.PropertyToID(name), values);
		}

		// Token: 0x06003D3A RID: 15674 RVA: 0x000B5B9F File Offset: 0x000B3D9F
		public void SetFloats(string name, Il2CppStructArray<float> values)
		{
			this.SetFloatArray(Shader.PropertyToID(name), values);
		}

		// Token: 0x06003D3B RID: 15675 RVA: 0x000B5BB0 File Offset: 0x000B3DB0
		public void SetFloats(string name, params float[] values)
		{
			this.SetFloats(name, new Il2CppStructArray<float>(values));
		}

		// Token: 0x06003D3C RID: 15676 RVA: 0x000B5BC5 File Offset: 0x000B3DC5
		public void SetFloats(int nameID, Il2CppStructArray<float> values)
		{
			this.SetFloatArray(nameID, values);
		}

		// Token: 0x06003D3D RID: 15677 RVA: 0x000B5BD1 File Offset: 0x000B3DD1
		public void SetFloats(int nameID, params float[] values)
		{
			this.SetFloats(nameID, new Il2CppStructArray<float>(values));
		}

		// Token: 0x06003D3E RID: 15678 RVA: 0x000B5BE6 File Offset: 0x000B3DE6
		public void SetInts(string name, Il2CppStructArray<int> values)
		{
			this.SetIntArray(Shader.PropertyToID(name), values);
		}

		// Token: 0x06003D3F RID: 15679 RVA: 0x000B5BF7 File Offset: 0x000B3DF7
		public void SetInts(string name, params int[] values)
		{
			this.SetInts(name, new Il2CppStructArray<int>(values));
		}

		// Token: 0x06003D40 RID: 15680 RVA: 0x000B5C0C File Offset: 0x000B3E0C
		public void SetInts(int nameID, Il2CppStructArray<int> values)
		{
			this.SetIntArray(nameID, values);
		}

		// Token: 0x06003D41 RID: 15681 RVA: 0x000B5C18 File Offset: 0x000B3E18
		public void SetInts(int nameID, params int[] values)
		{
			this.SetInts(nameID, new Il2CppStructArray<int>(values));
		}

		// Token: 0x06003D42 RID: 15682 RVA: 0x000B5C2D File Offset: 0x000B3E2D
		public void SetBool(string name, bool val)
		{
			this.SetInt(Shader.PropertyToID(name), val ? 1 : 0);
		}

		// Token: 0x06003D43 RID: 15683 RVA: 0x000B5C44 File Offset: 0x000B3E44
		public void SetBool(int nameID, bool val)
		{
			this.SetInt(nameID, val ? 1 : 0);
		}

		// Token: 0x06003D44 RID: 15684 RVA: 0x000B5C56 File Offset: 0x000B3E56
		public void SetTexture(string name, Texture texture)
		{
			this.SetTexture(Shader.PropertyToID(name), texture);
		}

		// Token: 0x06003D45 RID: 15685 RVA: 0x000B5C67 File Offset: 0x000B3E67
		public void SetBuffer(string name, ComputeBuffer buffer)
		{
			this.SetBuffer(Shader.PropertyToID(name), buffer);
		}

		// Token: 0x06003D46 RID: 15686 RVA: 0x000B5C78 File Offset: 0x000B3E78
		public void SetBuffer(string name, GraphicsBuffer buffer)
		{
			this.SetBuffer(Shader.PropertyToID(name), buffer);
		}

		// Token: 0x06003D47 RID: 15687 RVA: 0x000B5C89 File Offset: 0x000B3E89
		public void SetConstantBuffer(int nameID, ComputeBuffer buffer, int offset, int size)
		{
			this.SetConstantComputeBuffer(nameID, buffer, offset, size);
		}

		// Token: 0x06003D48 RID: 15688 RVA: 0x000B5C98 File Offset: 0x000B3E98
		public void SetConstantBuffer(string name, ComputeBuffer buffer, int offset, int size)
		{
			this.SetConstantComputeBuffer(Shader.PropertyToID(name), buffer, offset, size);
		}

		// Token: 0x06003D49 RID: 15689 RVA: 0x000B5CAC File Offset: 0x000B3EAC
		public void SetConstantBuffer(int nameID, GraphicsBuffer buffer, int offset, int size)
		{
			this.SetConstantGraphicsBuffer(nameID, buffer, offset, size);
		}

		// Token: 0x06003D4A RID: 15690 RVA: 0x000B5CBB File Offset: 0x000B3EBB
		public void SetConstantBuffer(string name, GraphicsBuffer buffer, int offset, int size)
		{
			this.SetConstantGraphicsBuffer(Shader.PropertyToID(name), buffer, offset, size);
		}

		// Token: 0x06003D4B RID: 15691 RVA: 0x000B5CCF File Offset: 0x000B3ECF
		public void SetAccelerationStructure(string name, RayTracingAccelerationStructure accelerationStructure)
		{
			this.SetAccelerationStructure(Shader.PropertyToID(name), accelerationStructure);
		}

		// Token: 0x06003D4C RID: 15692 RVA: 0x000B5CE0 File Offset: 0x000B3EE0
		public void SetTextureFromGlobal(string name, string globalTextureName)
		{
			this.SetTextureFromGlobal(Shader.PropertyToID(name), Shader.PropertyToID(globalTextureName));
		}

		// Token: 0x1700094E RID: 2382
		// (get) Token: 0x06003D4D RID: 15693 RVA: 0x000B5CF6 File Offset: 0x000B3EF6
		public float maxRecursionDepth
		{
			get
			{
				return RayTracingShader.get_maxRecursionDepthDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x06003D4F RID: 15695 RVA: 0x000B5E23 File Offset: 0x000B4023
		public void SetFloat(int nameID, float val)
		{
			RayTracingShader.SetFloatDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, val);
		}

		// Token: 0x06003D50 RID: 15696 RVA: 0x000B5E3D File Offset: 0x000B403D
		public void SetInt(int nameID, int val)
		{
			RayTracingShader.SetIntDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, val);
		}

		// Token: 0x06003D51 RID: 15697 RVA: 0x000B5E57 File Offset: 0x000B4057
		public void SetVector(int nameID, Vector4 val)
		{
			this.SetVector_Injected(nameID, ref val);
		}

		// Token: 0x06003D52 RID: 15698 RVA: 0x000B5E62 File Offset: 0x000B4062
		public void SetMatrix(int nameID, Matrix4x4 val)
		{
			this.SetMatrix_Injected(nameID, ref val);
		}

		// Token: 0x06003D53 RID: 15699 RVA: 0x000B5E6D File Offset: 0x000B406D
		public void SetFloatArray(int nameID, Il2CppStructArray<float> values)
		{
			RayTracingShader.SetFloatArrayDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, IL2CPP.Il2CppObjectBaseToPtr(values));
		}

		// Token: 0x06003D54 RID: 15700 RVA: 0x000B5E8C File Offset: 0x000B408C
		public void SetIntArray(int nameID, Il2CppStructArray<int> values)
		{
			RayTracingShader.SetIntArrayDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, IL2CPP.Il2CppObjectBaseToPtr(values));
		}

		// Token: 0x06003D55 RID: 15701 RVA: 0x000B5EAB File Offset: 0x000B40AB
		public void SetVectorArray(int nameID, Il2CppStructArray<Vector4> values)
		{
			RayTracingShader.SetVectorArrayDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, IL2CPP.Il2CppObjectBaseToPtr(values));
		}

		// Token: 0x06003D56 RID: 15702 RVA: 0x000B5ECA File Offset: 0x000B40CA
		public void SetMatrixArray(int nameID, Il2CppStructArray<Matrix4x4> values)
		{
			RayTracingShader.SetMatrixArrayDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, IL2CPP.Il2CppObjectBaseToPtr(values));
		}

		// Token: 0x06003D57 RID: 15703 RVA: 0x000B5EE9 File Offset: 0x000B40E9
		public void SetTexture(int nameID, Texture texture)
		{
			RayTracingShader.SetTextureDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, IL2CPP.Il2CppObjectBaseToPtr(texture));
		}

		// Token: 0x06003D58 RID: 15704 RVA: 0x000B5F08 File Offset: 0x000B4108
		public void SetBuffer(int nameID, ComputeBuffer buffer)
		{
			RayTracingShader.SetBufferDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, IL2CPP.Il2CppObjectBaseToPtr(buffer));
		}

		// Token: 0x06003D59 RID: 15705 RVA: 0x000B5F27 File Offset: 0x000B4127
		public void SetGraphicsBuffer(int nameID, GraphicsBuffer buffer)
		{
			RayTracingShader.SetGraphicsBufferDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, IL2CPP.Il2CppObjectBaseToPtr(buffer));
		}

		// Token: 0x06003D5A RID: 15706 RVA: 0x000B5F46 File Offset: 0x000B4146
		public void SetConstantComputeBuffer(int nameID, ComputeBuffer buffer, int offset, int size)
		{
			RayTracingShader.SetConstantComputeBufferDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, IL2CPP.Il2CppObjectBaseToPtr(buffer), offset, size);
		}

		// Token: 0x06003D5B RID: 15707 RVA: 0x000B5F6D File Offset: 0x000B416D
		public void SetConstantGraphicsBuffer(int nameID, GraphicsBuffer buffer, int offset, int size)
		{
			RayTracingShader.SetConstantGraphicsBufferDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, IL2CPP.Il2CppObjectBaseToPtr(buffer), offset, size);
		}

		// Token: 0x06003D5C RID: 15708 RVA: 0x000B5F94 File Offset: 0x000B4194
		public void SetAccelerationStructure(int nameID, RayTracingAccelerationStructure accelerationStructure)
		{
			RayTracingShader.SetAccelerationStructureDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, IL2CPP.Il2CppObjectBaseToPtr(accelerationStructure));
		}

		// Token: 0x06003D5D RID: 15709 RVA: 0x000B5FB3 File Offset: 0x000B41B3
		public void SetShaderPass(string passName)
		{
			RayTracingShader.SetShaderPassDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(passName));
		}

		// Token: 0x06003D5E RID: 15710 RVA: 0x000B5FCE File Offset: 0x000B41CE
		public void SetTextureFromGlobal(int nameID, int globalTextureNameID)
		{
			RayTracingShader.SetTextureFromGlobalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, globalTextureNameID);
		}

		// Token: 0x06003D5F RID: 15711 RVA: 0x000B5FE8 File Offset: 0x000B41E8
		public void Dispatch(string rayGenFunctionName, int width, int height, int depth, [Optional] Camera camera)
		{
			RayTracingShader.DispatchDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(rayGenFunctionName), width, height, depth, IL2CPP.Il2CppObjectBaseToPtr(camera));
		}

		// Token: 0x06003D60 RID: 15712 RVA: 0x000B6018 File Offset: 0x000B4218
		public void SetBuffer(int nameID, GraphicsBuffer buffer)
		{
			this.SetGraphicsBuffer(nameID, buffer);
		}

		// Token: 0x06003D61 RID: 15713 RVA: 0x000B6024 File Offset: 0x000B4224
		public void SetVector_Injected(int nameID, ref Vector4 val)
		{
			RayTracingShader.SetVector_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, ref val);
		}

		// Token: 0x06003D62 RID: 15714 RVA: 0x000B603E File Offset: 0x000B423E
		public void SetMatrix_Injected(int nameID, ref Matrix4x4 val)
		{
			RayTracingShader.SetMatrix_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, ref val);
		}

		// Token: 0x040027B5 RID: 10165
		private static readonly RayTracingShader.get_maxRecursionDepthDelegate get_maxRecursionDepthDelegateField = IL2CPP.ResolveICall<RayTracingShader.get_maxRecursionDepthDelegate>("UnityEngine.Experimental.Rendering.RayTracingShader::get_maxRecursionDepth");

		// Token: 0x040027B6 RID: 10166
		private static readonly RayTracingShader.SetFloatDelegate SetFloatDelegateField = IL2CPP.ResolveICall<RayTracingShader.SetFloatDelegate>("UnityEngine.Experimental.Rendering.RayTracingShader::SetFloat");

		// Token: 0x040027B7 RID: 10167
		private static readonly RayTracingShader.SetIntDelegate SetIntDelegateField = IL2CPP.ResolveICall<RayTracingShader.SetIntDelegate>("UnityEngine.Experimental.Rendering.RayTracingShader::SetInt");

		// Token: 0x040027B8 RID: 10168
		private static readonly RayTracingShader.SetFloatArrayDelegate SetFloatArrayDelegateField = IL2CPP.ResolveICall<RayTracingShader.SetFloatArrayDelegate>("UnityEngine.Experimental.Rendering.RayTracingShader::SetFloatArray");

		// Token: 0x040027B9 RID: 10169
		private static readonly RayTracingShader.SetIntArrayDelegate SetIntArrayDelegateField = IL2CPP.ResolveICall<RayTracingShader.SetIntArrayDelegate>("UnityEngine.Experimental.Rendering.RayTracingShader::SetIntArray");

		// Token: 0x040027BA RID: 10170
		private static readonly RayTracingShader.SetVectorArrayDelegate SetVectorArrayDelegateField = IL2CPP.ResolveICall<RayTracingShader.SetVectorArrayDelegate>("UnityEngine.Experimental.Rendering.RayTracingShader::SetVectorArray");

		// Token: 0x040027BB RID: 10171
		private static readonly RayTracingShader.SetMatrixArrayDelegate SetMatrixArrayDelegateField = IL2CPP.ResolveICall<RayTracingShader.SetMatrixArrayDelegate>("UnityEngine.Experimental.Rendering.RayTracingShader::SetMatrixArray");

		// Token: 0x040027BC RID: 10172
		private static readonly RayTracingShader.SetTextureDelegate SetTextureDelegateField = IL2CPP.ResolveICall<RayTracingShader.SetTextureDelegate>("UnityEngine.Experimental.Rendering.RayTracingShader::SetTexture");

		// Token: 0x040027BD RID: 10173
		private static readonly RayTracingShader.SetBufferDelegate SetBufferDelegateField = IL2CPP.ResolveICall<RayTracingShader.SetBufferDelegate>("UnityEngine.Experimental.Rendering.RayTracingShader::SetBuffer");

		// Token: 0x040027BE RID: 10174
		private static readonly RayTracingShader.SetGraphicsBufferDelegate SetGraphicsBufferDelegateField = IL2CPP.ResolveICall<RayTracingShader.SetGraphicsBufferDelegate>("UnityEngine.Experimental.Rendering.RayTracingShader::SetGraphicsBuffer");

		// Token: 0x040027BF RID: 10175
		private static readonly RayTracingShader.SetConstantComputeBufferDelegate SetConstantComputeBufferDelegateField = IL2CPP.ResolveICall<RayTracingShader.SetConstantComputeBufferDelegate>("UnityEngine.Experimental.Rendering.RayTracingShader::SetConstantComputeBuffer");

		// Token: 0x040027C0 RID: 10176
		private static readonly RayTracingShader.SetConstantGraphicsBufferDelegate SetConstantGraphicsBufferDelegateField = IL2CPP.ResolveICall<RayTracingShader.SetConstantGraphicsBufferDelegate>("UnityEngine.Experimental.Rendering.RayTracingShader::SetConstantGraphicsBuffer");

		// Token: 0x040027C1 RID: 10177
		private static readonly RayTracingShader.SetAccelerationStructureDelegate SetAccelerationStructureDelegateField = IL2CPP.ResolveICall<RayTracingShader.SetAccelerationStructureDelegate>("UnityEngine.Experimental.Rendering.RayTracingShader::SetAccelerationStructure");

		// Token: 0x040027C2 RID: 10178
		private static readonly RayTracingShader.SetShaderPassDelegate SetShaderPassDelegateField = IL2CPP.ResolveICall<RayTracingShader.SetShaderPassDelegate>("UnityEngine.Experimental.Rendering.RayTracingShader::SetShaderPass");

		// Token: 0x040027C3 RID: 10179
		private static readonly RayTracingShader.SetTextureFromGlobalDelegate SetTextureFromGlobalDelegateField = IL2CPP.ResolveICall<RayTracingShader.SetTextureFromGlobalDelegate>("UnityEngine.Experimental.Rendering.RayTracingShader::SetTextureFromGlobal");

		// Token: 0x040027C4 RID: 10180
		private static readonly RayTracingShader.DispatchDelegate DispatchDelegateField = IL2CPP.ResolveICall<RayTracingShader.DispatchDelegate>("UnityEngine.Experimental.Rendering.RayTracingShader::Dispatch");

		// Token: 0x040027C5 RID: 10181
		private static readonly RayTracingShader.SetVector_InjectedDelegate SetVector_InjectedDelegateField = IL2CPP.ResolveICall<RayTracingShader.SetVector_InjectedDelegate>("UnityEngine.Experimental.Rendering.RayTracingShader::SetVector_Injected");

		// Token: 0x040027C6 RID: 10182
		private static readonly RayTracingShader.SetMatrix_InjectedDelegate SetMatrix_InjectedDelegateField = IL2CPP.ResolveICall<RayTracingShader.SetMatrix_InjectedDelegate>("UnityEngine.Experimental.Rendering.RayTracingShader::SetMatrix_Injected");

		// Token: 0x02000CB1 RID: 3249
		// (Invoke) Token: 0x06003D64 RID: 15716
		private delegate float get_maxRecursionDepthDelegate(IntPtr @this);

		// Token: 0x02000CB2 RID: 3250
		// (Invoke) Token: 0x06003D66 RID: 15718
		private delegate void SetFloatDelegate(IntPtr @this, int nameID, float val);

		// Token: 0x02000CB3 RID: 3251
		// (Invoke) Token: 0x06003D68 RID: 15720
		private delegate void SetIntDelegate(IntPtr @this, int nameID, int val);

		// Token: 0x02000CB4 RID: 3252
		// (Invoke) Token: 0x06003D6A RID: 15722
		private delegate void SetFloatArrayDelegate(IntPtr @this, int nameID, IntPtr values);

		// Token: 0x02000CB5 RID: 3253
		// (Invoke) Token: 0x06003D6C RID: 15724
		private delegate void SetIntArrayDelegate(IntPtr @this, int nameID, IntPtr values);

		// Token: 0x02000CB6 RID: 3254
		// (Invoke) Token: 0x06003D6E RID: 15726
		private delegate void SetVectorArrayDelegate(IntPtr @this, int nameID, IntPtr values);

		// Token: 0x02000CB7 RID: 3255
		// (Invoke) Token: 0x06003D70 RID: 15728
		private delegate void SetMatrixArrayDelegate(IntPtr @this, int nameID, IntPtr values);

		// Token: 0x02000CB8 RID: 3256
		// (Invoke) Token: 0x06003D72 RID: 15730
		private delegate void SetTextureDelegate(IntPtr @this, int nameID, IntPtr texture);

		// Token: 0x02000CB9 RID: 3257
		// (Invoke) Token: 0x06003D74 RID: 15732
		private delegate void SetBufferDelegate(IntPtr @this, int nameID, IntPtr buffer);

		// Token: 0x02000CBA RID: 3258
		// (Invoke) Token: 0x06003D76 RID: 15734
		private delegate void SetGraphicsBufferDelegate(IntPtr @this, int nameID, IntPtr buffer);

		// Token: 0x02000CBB RID: 3259
		// (Invoke) Token: 0x06003D78 RID: 15736
		private delegate void SetConstantComputeBufferDelegate(IntPtr @this, int nameID, IntPtr buffer, int offset, int size);

		// Token: 0x02000CBC RID: 3260
		// (Invoke) Token: 0x06003D7A RID: 15738
		private delegate void SetConstantGraphicsBufferDelegate(IntPtr @this, int nameID, IntPtr buffer, int offset, int size);

		// Token: 0x02000CBD RID: 3261
		// (Invoke) Token: 0x06003D7C RID: 15740
		private delegate void SetAccelerationStructureDelegate(IntPtr @this, int nameID, IntPtr accelerationStructure);

		// Token: 0x02000CBE RID: 3262
		// (Invoke) Token: 0x06003D7E RID: 15742
		private delegate void SetShaderPassDelegate(IntPtr @this, IntPtr passName);

		// Token: 0x02000CBF RID: 3263
		// (Invoke) Token: 0x06003D80 RID: 15744
		private delegate void SetTextureFromGlobalDelegate(IntPtr @this, int nameID, int globalTextureNameID);

		// Token: 0x02000CC0 RID: 3264
		// (Invoke) Token: 0x06003D82 RID: 15746
		private delegate void DispatchDelegate(IntPtr @this, IntPtr rayGenFunctionName, int width, int height, int depth, IntPtr camera);

		// Token: 0x02000CC1 RID: 3265
		// (Invoke) Token: 0x06003D84 RID: 15748
		private delegate void SetVector_InjectedDelegate(IntPtr @this, int nameID, IntPtr val);

		// Token: 0x02000CC2 RID: 3266
		// (Invoke) Token: 0x06003D86 RID: 15750
		private delegate void SetMatrix_InjectedDelegate(IntPtr @this, int nameID, IntPtr val);
	}
}
