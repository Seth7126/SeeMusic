using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Rendering;

namespace UnityEngine
{
	// Token: 0x020005D6 RID: 1494
	public sealed class ComputeShader : Object
	{
		// Token: 0x06001EF6 RID: 7926 RVA: 0x00064A48 File Offset: 0x00062C48
		[CallerCount(231)]
		[CachedScanResults(RefRangeStart = 821979, RefRangeEnd = 822210, XrefRangeStart = 821977, XrefRangeEnd = 821979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int FindKernel(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputeShader.NativeMethodInfoPtr_FindKernel_Public_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001EF7 RID: 7927 RVA: 0x00064AB0 File Offset: 0x00062CB0
		[CallerCount(115)]
		[CachedScanResults(RefRangeStart = 822212, RefRangeEnd = 822327, XrefRangeStart = 822210, XrefRangeEnd = 822212, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetFloat(int nameID, float val)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputeShader.NativeMethodInfoPtr_SetFloat_Public_Void_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001EF8 RID: 7928 RVA: 0x00064B18 File Offset: 0x00062D18
		[CallerCount(32)]
		[CachedScanResults(RefRangeStart = 822329, RefRangeEnd = 822361, XrefRangeStart = 822327, XrefRangeEnd = 822329, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetInt(int nameID, int val)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputeShader.NativeMethodInfoPtr_SetInt_Public_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001EF9 RID: 7929 RVA: 0x00064B80 File Offset: 0x00062D80
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 822363, RefRangeEnd = 822366, XrefRangeStart = 822361, XrefRangeEnd = 822363, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetVector(int nameID, Vector4 val)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputeShader.NativeMethodInfoPtr_SetVector_Public_Void_Int32_Vector4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001EFA RID: 7930 RVA: 0x00064BE8 File Offset: 0x00062DE8
		[CallerCount(80)]
		[CachedScanResults(RefRangeStart = 822368, RefRangeEnd = 822448, XrefRangeStart = 822366, XrefRangeEnd = 822368, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetFloatArray(int nameID, Il2CppStructArray<float> values)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputeShader.NativeMethodInfoPtr_SetFloatArray_Private_Void_Int32_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001EFB RID: 7931 RVA: 0x00064C54 File Offset: 0x00062E54
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 822450, RefRangeEnd = 822470, XrefRangeStart = 822448, XrefRangeEnd = 822450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetIntArray(int nameID, Il2CppStructArray<int> values)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputeShader.NativeMethodInfoPtr_SetIntArray_Private_Void_Int32_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001EFC RID: 7932 RVA: 0x00064CC0 File Offset: 0x00062EC0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 822472, RefRangeEnd = 822475, XrefRangeStart = 822470, XrefRangeEnd = 822472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetVectorArray(int nameID, Il2CppStructArray<Vector4> values)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputeShader.NativeMethodInfoPtr_SetVectorArray_Public_Void_Int32_Il2CppStructArray_1_Vector4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001EFD RID: 7933 RVA: 0x00064D2C File Offset: 0x00062F2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 822475, XrefRangeEnd = 822477, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTexture(int kernelIndex, int nameID, Texture texture, int mipLevel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref kernelIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nameID;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(texture);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mipLevel;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputeShader.NativeMethodInfoPtr_SetTexture_Public_Void_Int32_Int32_Texture_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001EFE RID: 7934 RVA: 0x00064DC0 File Offset: 0x00062FC0
		[CallerCount(29)]
		[CachedScanResults(RefRangeStart = 822479, RefRangeEnd = 822508, XrefRangeStart = 822477, XrefRangeEnd = 822479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Internal_SetBuffer(int kernelIndex, int nameID, ComputeBuffer buffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref kernelIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nameID;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputeShader.NativeMethodInfoPtr_Internal_SetBuffer_Private_Void_Int32_Int32_ComputeBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001EFF RID: 7935 RVA: 0x00064E40 File Offset: 0x00063040
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 822510, RefRangeEnd = 822514, XrefRangeStart = 822508, XrefRangeEnd = 822510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Internal_SetGraphicsBuffer(int kernelIndex, int nameID, GraphicsBuffer buffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref kernelIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nameID;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputeShader.NativeMethodInfoPtr_Internal_SetGraphicsBuffer_Private_Void_Int32_Int32_GraphicsBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F00 RID: 7936 RVA: 0x00064EC0 File Offset: 0x000630C0
		[CallerCount(29)]
		[CachedScanResults(RefRangeStart = 822479, RefRangeEnd = 822508, XrefRangeStart = 822479, XrefRangeEnd = 822508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetBuffer(int kernelIndex, int nameID, ComputeBuffer buffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref kernelIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nameID;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputeShader.NativeMethodInfoPtr_SetBuffer_Public_Void_Int32_Int32_ComputeBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F01 RID: 7937 RVA: 0x00064F40 File Offset: 0x00063140
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 822510, RefRangeEnd = 822514, XrefRangeStart = 822510, XrefRangeEnd = 822514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetBuffer(int kernelIndex, int nameID, GraphicsBuffer buffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref kernelIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nameID;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputeShader.NativeMethodInfoPtr_SetBuffer_Public_Void_Int32_Int32_GraphicsBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F02 RID: 7938 RVA: 0x00064FC0 File Offset: 0x000631C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 822516, RefRangeEnd = 822517, XrefRangeStart = 822514, XrefRangeEnd = 822516, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetConstantComputeBuffer(int nameID, ComputeBuffer buffer, int offset, int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputeShader.NativeMethodInfoPtr_SetConstantComputeBuffer_Private_Void_Int32_ComputeBuffer_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F03 RID: 7939 RVA: 0x00065054 File Offset: 0x00063254
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 822519, RefRangeEnd = 822521, XrefRangeStart = 822517, XrefRangeEnd = 822519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetKernelThreadGroupSizes(int kernelIndex, out uint x, out uint y, out uint z)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref kernelIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &x;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &y;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &z;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputeShader.NativeMethodInfoPtr_GetKernelThreadGroupSizes_Public_Void_Int32_byref_UInt32_byref_UInt32_byref_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F04 RID: 7940 RVA: 0x000650E4 File Offset: 0x000632E4
		[CallerCount(47)]
		[CachedScanResults(RefRangeStart = 822523, RefRangeEnd = 822570, XrefRangeStart = 822521, XrefRangeEnd = 822523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispatch(int kernelIndex, int threadGroupsX, int threadGroupsY, int threadGroupsZ)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref kernelIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref threadGroupsX;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref threadGroupsY;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref threadGroupsZ;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputeShader.NativeMethodInfoPtr_Dispatch_Public_Void_Int32_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F05 RID: 7941 RVA: 0x00065174 File Offset: 0x00063374
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 822572, RefRangeEnd = 822584, XrefRangeStart = 822570, XrefRangeEnd = 822572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnableKeyword(string keyword)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(keyword);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputeShader.NativeMethodInfoPtr_EnableKeyword_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001F06 RID: 7942 RVA: 0x000651D0 File Offset: 0x000633D0
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 822586, RefRangeEnd = 822598, XrefRangeStart = 822584, XrefRangeEnd = 822586, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DisableKeyword(string keyword)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(keyword);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputeShader.NativeMethodInfoPtr_DisableKeyword_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001F07 RID: 7943 RVA: 0x0006522C File Offset: 0x0006342C
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 822601, RefRangeEnd = 822621, XrefRangeStart = 822598, XrefRangeEnd = 822601, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetFloat(string name, float val)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputeShader.NativeMethodInfoPtr_SetFloat_Public_Void_String_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F08 RID: 7944 RVA: 0x00065298 File Offset: 0x00063498
		[CallerCount(80)]
		[CachedScanResults(RefRangeStart = 822368, RefRangeEnd = 822448, XrefRangeStart = 822368, XrefRangeEnd = 822448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetFloats(int nameID, Il2CppStructArray<float> values = null)
		{
			if (values == null)
			{
				values = new Il2CppStructArray<float>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputeShader.NativeMethodInfoPtr_SetFloats_Public_Void_Int32_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F09 RID: 7945 RVA: 0x0006531C File Offset: 0x0006351C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 822624, RefRangeEnd = 822626, XrefRangeStart = 822621, XrefRangeEnd = 822624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetInts(string name, Il2CppStructArray<int> values = null)
		{
			if (values == null)
			{
				values = new Il2CppStructArray<int>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputeShader.NativeMethodInfoPtr_SetInts_Public_Void_String_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F0A RID: 7946 RVA: 0x000653A4 File Offset: 0x000635A4
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 822450, RefRangeEnd = 822470, XrefRangeStart = 822450, XrefRangeEnd = 822470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetInts(int nameID, Il2CppStructArray<int> values = null)
		{
			if (values == null)
			{
				values = new Il2CppStructArray<int>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputeShader.NativeMethodInfoPtr_SetInts_Public_Void_Int32_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F0B RID: 7947 RVA: 0x00065428 File Offset: 0x00063628
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 822630, RefRangeEnd = 822631, XrefRangeStart = 822626, XrefRangeEnd = 822630, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetBool(string name, bool val)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputeShader.NativeMethodInfoPtr_SetBool_Public_Void_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F0C RID: 7948 RVA: 0x00065494 File Offset: 0x00063694
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 822634, RefRangeEnd = 822640, XrefRangeStart = 822631, XrefRangeEnd = 822634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTexture(int kernelIndex, string name, Texture texture)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref kernelIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(texture);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputeShader.NativeMethodInfoPtr_SetTexture_Public_Void_Int32_String_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F0D RID: 7949 RVA: 0x00065518 File Offset: 0x00063718
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 822643, RefRangeEnd = 822644, XrefRangeStart = 822640, XrefRangeEnd = 822643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetBuffer(int kernelIndex, string name, ComputeBuffer buffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref kernelIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputeShader.NativeMethodInfoPtr_SetBuffer_Public_Void_Int32_String_ComputeBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F0E RID: 7950 RVA: 0x0006559C File Offset: 0x0006379C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 822516, RefRangeEnd = 822517, XrefRangeStart = 822516, XrefRangeEnd = 822517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetConstantBuffer(int nameID, ComputeBuffer buffer, int offset, int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputeShader.NativeMethodInfoPtr_SetConstantBuffer_Public_Void_Int32_ComputeBuffer_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F0F RID: 7951 RVA: 0x00065630 File Offset: 0x00063830
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 822644, XrefRangeEnd = 822646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetVector_Injected(int nameID, ref Vector4 val)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &val;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputeShader.NativeMethodInfoPtr_SetVector_Injected_Private_Void_Int32_byref_Vector4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F10 RID: 7952 RVA: 0x00065698 File Offset: 0x00063898
		public void SetFloats(int nameID, params float[] values)
		{
			this.SetFloats(nameID, new Il2CppStructArray<float>(values));
		}

		// Token: 0x06001F11 RID: 7953 RVA: 0x000656AD File Offset: 0x000638AD
		public void SetInts(string name, params int[] values)
		{
			this.SetInts(name, new Il2CppStructArray<int>(values));
		}

		// Token: 0x06001F12 RID: 7954 RVA: 0x000656C2 File Offset: 0x000638C2
		public void SetInts(int nameID, params int[] values)
		{
			this.SetInts(nameID, new Il2CppStructArray<int>(values));
		}

		// Token: 0x06001F13 RID: 7955 RVA: 0x000656D8 File Offset: 0x000638D8
		// Note: this type is marked as 'beforefieldinit'.
		static ComputeShader()
		{
			Il2CppClassPointerStore<ComputeShader>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "ComputeShader");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ComputeShader>.NativeClassPtr);
			ComputeShader.NativeMethodInfoPtr_FindKernel_Public_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputeShader>.NativeClassPtr, 100665609);
			ComputeShader.NativeMethodInfoPtr_SetFloat_Public_Void_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputeShader>.NativeClassPtr, 100665610);
			ComputeShader.NativeMethodInfoPtr_SetInt_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputeShader>.NativeClassPtr, 100665611);
			ComputeShader.NativeMethodInfoPtr_SetVector_Public_Void_Int32_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputeShader>.NativeClassPtr, 100665612);
			ComputeShader.NativeMethodInfoPtr_SetFloatArray_Private_Void_Int32_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputeShader>.NativeClassPtr, 100665613);
			ComputeShader.NativeMethodInfoPtr_SetIntArray_Private_Void_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputeShader>.NativeClassPtr, 100665614);
			ComputeShader.NativeMethodInfoPtr_SetVectorArray_Public_Void_Int32_Il2CppStructArray_1_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputeShader>.NativeClassPtr, 100665615);
			ComputeShader.NativeMethodInfoPtr_SetTexture_Public_Void_Int32_Int32_Texture_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputeShader>.NativeClassPtr, 100665616);
			ComputeShader.NativeMethodInfoPtr_Internal_SetBuffer_Private_Void_Int32_Int32_ComputeBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputeShader>.NativeClassPtr, 100665617);
			ComputeShader.NativeMethodInfoPtr_Internal_SetGraphicsBuffer_Private_Void_Int32_Int32_GraphicsBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputeShader>.NativeClassPtr, 100665618);
			ComputeShader.NativeMethodInfoPtr_SetBuffer_Public_Void_Int32_Int32_ComputeBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputeShader>.NativeClassPtr, 100665619);
			ComputeShader.NativeMethodInfoPtr_SetBuffer_Public_Void_Int32_Int32_GraphicsBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputeShader>.NativeClassPtr, 100665620);
			ComputeShader.NativeMethodInfoPtr_SetConstantComputeBuffer_Private_Void_Int32_ComputeBuffer_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputeShader>.NativeClassPtr, 100665621);
			ComputeShader.NativeMethodInfoPtr_GetKernelThreadGroupSizes_Public_Void_Int32_byref_UInt32_byref_UInt32_byref_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputeShader>.NativeClassPtr, 100665622);
			ComputeShader.NativeMethodInfoPtr_Dispatch_Public_Void_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputeShader>.NativeClassPtr, 100665623);
			ComputeShader.NativeMethodInfoPtr_EnableKeyword_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputeShader>.NativeClassPtr, 100665624);
			ComputeShader.NativeMethodInfoPtr_DisableKeyword_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputeShader>.NativeClassPtr, 100665625);
			ComputeShader.NativeMethodInfoPtr_SetFloat_Public_Void_String_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputeShader>.NativeClassPtr, 100665626);
			ComputeShader.NativeMethodInfoPtr_SetFloats_Public_Void_Int32_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputeShader>.NativeClassPtr, 100665627);
			ComputeShader.NativeMethodInfoPtr_SetInts_Public_Void_String_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputeShader>.NativeClassPtr, 100665628);
			ComputeShader.NativeMethodInfoPtr_SetInts_Public_Void_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputeShader>.NativeClassPtr, 100665629);
			ComputeShader.NativeMethodInfoPtr_SetBool_Public_Void_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputeShader>.NativeClassPtr, 100665630);
			ComputeShader.NativeMethodInfoPtr_SetTexture_Public_Void_Int32_String_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputeShader>.NativeClassPtr, 100665631);
			ComputeShader.NativeMethodInfoPtr_SetBuffer_Public_Void_Int32_String_ComputeBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputeShader>.NativeClassPtr, 100665632);
			ComputeShader.NativeMethodInfoPtr_SetConstantBuffer_Public_Void_Int32_ComputeBuffer_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputeShader>.NativeClassPtr, 100665633);
			ComputeShader.NativeMethodInfoPtr_SetVector_Injected_Private_Void_Int32_byref_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputeShader>.NativeClassPtr, 100665634);
			ComputeShader.HasKernelDelegateField = IL2CPP.ResolveICall<ComputeShader.HasKernelDelegate>("UnityEngine.ComputeShader::HasKernel");
			ComputeShader.SetMatrixArrayDelegateField = IL2CPP.ResolveICall<ComputeShader.SetMatrixArrayDelegate>("UnityEngine.ComputeShader::SetMatrixArray");
			ComputeShader.SetRenderTextureDelegateField = IL2CPP.ResolveICall<ComputeShader.SetRenderTextureDelegate>("UnityEngine.ComputeShader::SetRenderTexture");
			ComputeShader.SetTextureFromGlobalDelegateField = IL2CPP.ResolveICall<ComputeShader.SetTextureFromGlobalDelegate>("UnityEngine.ComputeShader::SetTextureFromGlobal");
			ComputeShader.SetConstantGraphicsBufferDelegateField = IL2CPP.ResolveICall<ComputeShader.SetConstantGraphicsBufferDelegate>("UnityEngine.ComputeShader::SetConstantGraphicsBuffer");
			ComputeShader.Internal_DispatchIndirectDelegateField = IL2CPP.ResolveICall<ComputeShader.Internal_DispatchIndirectDelegate>("UnityEngine.ComputeShader::Internal_DispatchIndirect");
			ComputeShader.Internal_DispatchIndirectGraphicsBufferDelegateField = IL2CPP.ResolveICall<ComputeShader.Internal_DispatchIndirectGraphicsBufferDelegate>("UnityEngine.ComputeShader::Internal_DispatchIndirectGraphicsBuffer");
			ComputeShader.IsKeywordEnabledDelegateField = IL2CPP.ResolveICall<ComputeShader.IsKeywordEnabledDelegate>("UnityEngine.ComputeShader::IsKeywordEnabled");
			ComputeShader.IsSupportedDelegateField = IL2CPP.ResolveICall<ComputeShader.IsSupportedDelegate>("UnityEngine.ComputeShader::IsSupported");
			ComputeShader.GetShaderKeywordsDelegateField = IL2CPP.ResolveICall<ComputeShader.GetShaderKeywordsDelegate>("UnityEngine.ComputeShader::GetShaderKeywords");
			ComputeShader.SetShaderKeywordsDelegateField = IL2CPP.ResolveICall<ComputeShader.SetShaderKeywordsDelegate>("UnityEngine.ComputeShader::SetShaderKeywords");
			ComputeShader.SetMatrix_InjectedDelegateField = IL2CPP.ResolveICall<ComputeShader.SetMatrix_InjectedDelegate>("UnityEngine.ComputeShader::SetMatrix_Injected");
		}

		// Token: 0x06001F14 RID: 7956 RVA: 0x0001B9E9 File Offset: 0x00019BE9
		public ComputeShader(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001F15 RID: 7957 RVA: 0x000659C4 File Offset: 0x00063BC4
		public bool HasKernel(string name)
		{
			return ComputeShader.HasKernelDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(name));
		}

		// Token: 0x06001F16 RID: 7958 RVA: 0x000659DF File Offset: 0x00063BDF
		public void SetMatrix(int nameID, Matrix4x4 val)
		{
			this.SetMatrix_Injected(nameID, ref val);
		}

		// Token: 0x06001F17 RID: 7959 RVA: 0x000659EA File Offset: 0x00063BEA
		public void SetMatrixArray(int nameID, Il2CppStructArray<Matrix4x4> values)
		{
			ComputeShader.SetMatrixArrayDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, IL2CPP.Il2CppObjectBaseToPtr(values));
		}

		// Token: 0x06001F18 RID: 7960 RVA: 0x00065A09 File Offset: 0x00063C09
		public void SetRenderTexture(int kernelIndex, int nameID, RenderTexture texture, int mipLevel, UnityEngine.Rendering.RenderTextureSubElement element)
		{
			ComputeShader.SetRenderTextureDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), kernelIndex, nameID, IL2CPP.Il2CppObjectBaseToPtr(texture), mipLevel, element);
		}

		// Token: 0x06001F19 RID: 7961 RVA: 0x00065A34 File Offset: 0x00063C34
		public void SetTextureFromGlobal(int kernelIndex, int nameID, int globalTextureNameID)
		{
			ComputeShader.SetTextureFromGlobalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), kernelIndex, nameID, globalTextureNameID);
		}

		// Token: 0x06001F1A RID: 7962 RVA: 0x00065A52 File Offset: 0x00063C52
		public void SetConstantGraphicsBuffer(int nameID, GraphicsBuffer buffer, int offset, int size)
		{
			ComputeShader.SetConstantGraphicsBufferDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, IL2CPP.Il2CppObjectBaseToPtr(buffer), offset, size);
		}

		// Token: 0x06001F1B RID: 7963 RVA: 0x00065A79 File Offset: 0x00063C79
		public void Internal_DispatchIndirect(int kernelIndex, ComputeBuffer argsBuffer, uint argsOffset)
		{
			ComputeShader.Internal_DispatchIndirectDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), kernelIndex, IL2CPP.Il2CppObjectBaseToPtr(argsBuffer), argsOffset);
		}

		// Token: 0x06001F1C RID: 7964 RVA: 0x00065A9C File Offset: 0x00063C9C
		public void Internal_DispatchIndirectGraphicsBuffer(int kernelIndex, GraphicsBuffer argsBuffer, uint argsOffset)
		{
			ComputeShader.Internal_DispatchIndirectGraphicsBufferDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), kernelIndex, IL2CPP.Il2CppObjectBaseToPtr(argsBuffer), argsOffset);
		}

		// Token: 0x06001F1D RID: 7965 RVA: 0x00065ABF File Offset: 0x00063CBF
		public bool IsKeywordEnabled(string keyword)
		{
			return ComputeShader.IsKeywordEnabledDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(keyword));
		}

		// Token: 0x06001F1E RID: 7966 RVA: 0x00065ADA File Offset: 0x00063CDA
		public bool IsSupported(int kernelIndex)
		{
			return ComputeShader.IsSupportedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), kernelIndex);
		}

		// Token: 0x06001F1F RID: 7967 RVA: 0x00065AF0 File Offset: 0x00063CF0
		public Il2CppStringArray GetShaderKeywords()
		{
			IntPtr intPtr = ComputeShader.GetShaderKeywordsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
		}

		// Token: 0x06001F20 RID: 7968 RVA: 0x00065B25 File Offset: 0x00063D25
		public void SetShaderKeywords(Il2CppStringArray names)
		{
			ComputeShader.SetShaderKeywordsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(names));
		}

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x06001F21 RID: 7969 RVA: 0x00065B40 File Offset: 0x00063D40
		// (set) Token: 0x06001F22 RID: 7970 RVA: 0x00065B58 File Offset: 0x00063D58
		public Il2CppStringArray shaderKeywords
		{
			get
			{
				return this.GetShaderKeywords();
			}
			set
			{
				this.SetShaderKeywords(value);
			}
		}

		// Token: 0x06001F23 RID: 7971 RVA: 0x00065B63 File Offset: 0x00063D63
		public void SetInt(string name, int val)
		{
			this.SetInt(Shader.PropertyToID(name), val);
		}

		// Token: 0x06001F24 RID: 7972 RVA: 0x00065B74 File Offset: 0x00063D74
		public void SetVector(string name, Vector4 val)
		{
			this.SetVector(Shader.PropertyToID(name), val);
		}

		// Token: 0x06001F25 RID: 7973 RVA: 0x00065B85 File Offset: 0x00063D85
		public void SetMatrix(string name, Matrix4x4 val)
		{
			this.SetMatrix(Shader.PropertyToID(name), val);
		}

		// Token: 0x06001F26 RID: 7974 RVA: 0x00065B96 File Offset: 0x00063D96
		public void SetVectorArray(string name, Il2CppStructArray<Vector4> values)
		{
			this.SetVectorArray(Shader.PropertyToID(name), values);
		}

		// Token: 0x06001F27 RID: 7975 RVA: 0x00065BA7 File Offset: 0x00063DA7
		public void SetMatrixArray(string name, Il2CppStructArray<Matrix4x4> values)
		{
			this.SetMatrixArray(Shader.PropertyToID(name), values);
		}

		// Token: 0x06001F28 RID: 7976 RVA: 0x00065BB8 File Offset: 0x00063DB8
		public void SetFloats(string name, Il2CppStructArray<float> values)
		{
			this.SetFloatArray(Shader.PropertyToID(name), values);
		}

		// Token: 0x06001F29 RID: 7977 RVA: 0x00065BC9 File Offset: 0x00063DC9
		public void SetFloats(string name, params float[] values)
		{
			this.SetFloats(name, new Il2CppStructArray<float>(values));
		}

		// Token: 0x06001F2A RID: 7978 RVA: 0x00065BDE File Offset: 0x00063DDE
		public void SetBool(int nameID, bool val)
		{
			this.SetInt(nameID, val ? 1 : 0);
		}

		// Token: 0x06001F2B RID: 7979 RVA: 0x00065BF0 File Offset: 0x00063DF0
		public void SetTexture(int kernelIndex, int nameID, Texture texture)
		{
			this.SetTexture(kernelIndex, nameID, texture, 0);
		}

		// Token: 0x06001F2C RID: 7980 RVA: 0x00065BFE File Offset: 0x00063DFE
		public void SetTexture(int kernelIndex, string name, Texture texture, int mipLevel)
		{
			this.SetTexture(kernelIndex, Shader.PropertyToID(name), texture, mipLevel);
		}

		// Token: 0x06001F2D RID: 7981 RVA: 0x00065C12 File Offset: 0x00063E12
		public void SetTexture(int kernelIndex, int nameID, RenderTexture texture, int mipLevel, UnityEngine.Rendering.RenderTextureSubElement element)
		{
			this.SetRenderTexture(kernelIndex, nameID, texture, mipLevel, element);
		}

		// Token: 0x06001F2E RID: 7982 RVA: 0x00065C23 File Offset: 0x00063E23
		public void SetTexture(int kernelIndex, string name, RenderTexture texture, int mipLevel, UnityEngine.Rendering.RenderTextureSubElement element)
		{
			this.SetRenderTexture(kernelIndex, Shader.PropertyToID(name), texture, mipLevel, element);
		}

		// Token: 0x06001F2F RID: 7983 RVA: 0x00065C39 File Offset: 0x00063E39
		public void SetTextureFromGlobal(int kernelIndex, string name, string globalTextureName)
		{
			this.SetTextureFromGlobal(kernelIndex, Shader.PropertyToID(name), Shader.PropertyToID(globalTextureName));
		}

		// Token: 0x06001F30 RID: 7984 RVA: 0x00065C50 File Offset: 0x00063E50
		public void SetBuffer(int kernelIndex, string name, GraphicsBuffer buffer)
		{
			this.SetBuffer(kernelIndex, Shader.PropertyToID(name), buffer);
		}

		// Token: 0x06001F31 RID: 7985 RVA: 0x00065C62 File Offset: 0x00063E62
		public void SetConstantBuffer(string name, ComputeBuffer buffer, int offset, int size)
		{
			this.SetConstantBuffer(Shader.PropertyToID(name), buffer, offset, size);
		}

		// Token: 0x06001F32 RID: 7986 RVA: 0x00065C76 File Offset: 0x00063E76
		public void SetConstantBuffer(int nameID, GraphicsBuffer buffer, int offset, int size)
		{
			this.SetConstantGraphicsBuffer(nameID, buffer, offset, size);
		}

		// Token: 0x06001F33 RID: 7987 RVA: 0x00065C85 File Offset: 0x00063E85
		public void SetConstantBuffer(string name, GraphicsBuffer buffer, int offset, int size)
		{
			this.SetConstantBuffer(Shader.PropertyToID(name), buffer, offset, size);
		}

		// Token: 0x06001F34 RID: 7988 RVA: 0x00065C9C File Offset: 0x00063E9C
		public void DispatchIndirect(int kernelIndex, ComputeBuffer argsBuffer, uint argsOffset)
		{
			bool flag = argsBuffer == null;
			if (flag)
			{
				throw new ArgumentNullException("argsBuffer");
			}
			bool flag2 = argsBuffer.m_Ptr == IntPtr.Zero;
			if (flag2)
			{
				throw new ObjectDisposedException("argsBuffer");
			}
			this.Internal_DispatchIndirect(kernelIndex, argsBuffer, argsOffset);
		}

		// Token: 0x06001F35 RID: 7989 RVA: 0x00065CE6 File Offset: 0x00063EE6
		public void DispatchIndirect(int kernelIndex, ComputeBuffer argsBuffer)
		{
			this.DispatchIndirect(kernelIndex, argsBuffer, 0U);
		}

		// Token: 0x06001F36 RID: 7990 RVA: 0x00065CF4 File Offset: 0x00063EF4
		public void DispatchIndirect(int kernelIndex, GraphicsBuffer argsBuffer, uint argsOffset)
		{
			bool flag = argsBuffer == null;
			if (flag)
			{
				throw new ArgumentNullException("argsBuffer");
			}
			bool flag2 = argsBuffer.m_Ptr == IntPtr.Zero;
			if (flag2)
			{
				throw new ObjectDisposedException("argsBuffer");
			}
			this.Internal_DispatchIndirectGraphicsBuffer(kernelIndex, argsBuffer, argsOffset);
		}

		// Token: 0x06001F37 RID: 7991 RVA: 0x00065D3E File Offset: 0x00063F3E
		public void DispatchIndirect(int kernelIndex, GraphicsBuffer argsBuffer)
		{
			this.DispatchIndirect(kernelIndex, argsBuffer, 0U);
		}

		// Token: 0x06001F38 RID: 7992 RVA: 0x00065D4B File Offset: 0x00063F4B
		public void SetMatrix_Injected(int nameID, ref Matrix4x4 val)
		{
			ComputeShader.SetMatrix_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, ref val);
		}

		// Token: 0x04001364 RID: 4964
		private static readonly IntPtr NativeMethodInfoPtr_FindKernel_Public_Int32_String_0;

		// Token: 0x04001365 RID: 4965
		private static readonly IntPtr NativeMethodInfoPtr_SetFloat_Public_Void_Int32_Single_0;

		// Token: 0x04001366 RID: 4966
		private static readonly IntPtr NativeMethodInfoPtr_SetInt_Public_Void_Int32_Int32_0;

		// Token: 0x04001367 RID: 4967
		private static readonly IntPtr NativeMethodInfoPtr_SetVector_Public_Void_Int32_Vector4_0;

		// Token: 0x04001368 RID: 4968
		private static readonly IntPtr NativeMethodInfoPtr_SetFloatArray_Private_Void_Int32_Il2CppStructArray_1_Single_0;

		// Token: 0x04001369 RID: 4969
		private static readonly IntPtr NativeMethodInfoPtr_SetIntArray_Private_Void_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x0400136A RID: 4970
		private static readonly IntPtr NativeMethodInfoPtr_SetVectorArray_Public_Void_Int32_Il2CppStructArray_1_Vector4_0;

		// Token: 0x0400136B RID: 4971
		private static readonly IntPtr NativeMethodInfoPtr_SetTexture_Public_Void_Int32_Int32_Texture_Int32_0;

		// Token: 0x0400136C RID: 4972
		private static readonly IntPtr NativeMethodInfoPtr_Internal_SetBuffer_Private_Void_Int32_Int32_ComputeBuffer_0;

		// Token: 0x0400136D RID: 4973
		private static readonly IntPtr NativeMethodInfoPtr_Internal_SetGraphicsBuffer_Private_Void_Int32_Int32_GraphicsBuffer_0;

		// Token: 0x0400136E RID: 4974
		private static readonly IntPtr NativeMethodInfoPtr_SetBuffer_Public_Void_Int32_Int32_ComputeBuffer_0;

		// Token: 0x0400136F RID: 4975
		private static readonly IntPtr NativeMethodInfoPtr_SetBuffer_Public_Void_Int32_Int32_GraphicsBuffer_0;

		// Token: 0x04001370 RID: 4976
		private static readonly IntPtr NativeMethodInfoPtr_SetConstantComputeBuffer_Private_Void_Int32_ComputeBuffer_Int32_Int32_0;

		// Token: 0x04001371 RID: 4977
		private static readonly IntPtr NativeMethodInfoPtr_GetKernelThreadGroupSizes_Public_Void_Int32_byref_UInt32_byref_UInt32_byref_UInt32_0;

		// Token: 0x04001372 RID: 4978
		private static readonly IntPtr NativeMethodInfoPtr_Dispatch_Public_Void_Int32_Int32_Int32_Int32_0;

		// Token: 0x04001373 RID: 4979
		private static readonly IntPtr NativeMethodInfoPtr_EnableKeyword_Public_Void_String_0;

		// Token: 0x04001374 RID: 4980
		private static readonly IntPtr NativeMethodInfoPtr_DisableKeyword_Public_Void_String_0;

		// Token: 0x04001375 RID: 4981
		private static readonly IntPtr NativeMethodInfoPtr_SetFloat_Public_Void_String_Single_0;

		// Token: 0x04001376 RID: 4982
		private static readonly IntPtr NativeMethodInfoPtr_SetFloats_Public_Void_Int32_Il2CppStructArray_1_Single_0;

		// Token: 0x04001377 RID: 4983
		private static readonly IntPtr NativeMethodInfoPtr_SetInts_Public_Void_String_Il2CppStructArray_1_Int32_0;

		// Token: 0x04001378 RID: 4984
		private static readonly IntPtr NativeMethodInfoPtr_SetInts_Public_Void_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x04001379 RID: 4985
		private static readonly IntPtr NativeMethodInfoPtr_SetBool_Public_Void_String_Boolean_0;

		// Token: 0x0400137A RID: 4986
		private static readonly IntPtr NativeMethodInfoPtr_SetTexture_Public_Void_Int32_String_Texture_0;

		// Token: 0x0400137B RID: 4987
		private static readonly IntPtr NativeMethodInfoPtr_SetBuffer_Public_Void_Int32_String_ComputeBuffer_0;

		// Token: 0x0400137C RID: 4988
		private static readonly IntPtr NativeMethodInfoPtr_SetConstantBuffer_Public_Void_Int32_ComputeBuffer_Int32_Int32_0;

		// Token: 0x0400137D RID: 4989
		private static readonly IntPtr NativeMethodInfoPtr_SetVector_Injected_Private_Void_Int32_byref_Vector4_0;

		// Token: 0x0400137E RID: 4990
		private static readonly ComputeShader.HasKernelDelegate HasKernelDelegateField;

		// Token: 0x0400137F RID: 4991
		private static readonly ComputeShader.SetMatrixArrayDelegate SetMatrixArrayDelegateField;

		// Token: 0x04001380 RID: 4992
		private static readonly ComputeShader.SetRenderTextureDelegate SetRenderTextureDelegateField;

		// Token: 0x04001381 RID: 4993
		private static readonly ComputeShader.SetTextureFromGlobalDelegate SetTextureFromGlobalDelegateField;

		// Token: 0x04001382 RID: 4994
		private static readonly ComputeShader.SetConstantGraphicsBufferDelegate SetConstantGraphicsBufferDelegateField;

		// Token: 0x04001383 RID: 4995
		private static readonly ComputeShader.Internal_DispatchIndirectDelegate Internal_DispatchIndirectDelegateField;

		// Token: 0x04001384 RID: 4996
		private static readonly ComputeShader.Internal_DispatchIndirectGraphicsBufferDelegate Internal_DispatchIndirectGraphicsBufferDelegateField;

		// Token: 0x04001385 RID: 4997
		private static readonly ComputeShader.IsKeywordEnabledDelegate IsKeywordEnabledDelegateField;

		// Token: 0x04001386 RID: 4998
		private static readonly ComputeShader.IsSupportedDelegate IsSupportedDelegateField;

		// Token: 0x04001387 RID: 4999
		private static readonly ComputeShader.GetShaderKeywordsDelegate GetShaderKeywordsDelegateField;

		// Token: 0x04001388 RID: 5000
		private static readonly ComputeShader.SetShaderKeywordsDelegate SetShaderKeywordsDelegateField;

		// Token: 0x04001389 RID: 5001
		private static readonly ComputeShader.SetMatrix_InjectedDelegate SetMatrix_InjectedDelegateField;

		// Token: 0x020005D7 RID: 1495
		// (Invoke) Token: 0x06001F3A RID: 7994
		private delegate bool HasKernelDelegate(IntPtr @this, IntPtr name);

		// Token: 0x020005D8 RID: 1496
		// (Invoke) Token: 0x06001F3C RID: 7996
		private delegate void SetMatrixArrayDelegate(IntPtr @this, int nameID, IntPtr values);

		// Token: 0x020005D9 RID: 1497
		// (Invoke) Token: 0x06001F3E RID: 7998
		private delegate void SetRenderTextureDelegate(IntPtr @this, int kernelIndex, int nameID, IntPtr texture, int mipLevel, UnityEngine.Rendering.RenderTextureSubElement element);

		// Token: 0x020005DA RID: 1498
		// (Invoke) Token: 0x06001F40 RID: 8000
		private delegate void SetTextureFromGlobalDelegate(IntPtr @this, int kernelIndex, int nameID, int globalTextureNameID);

		// Token: 0x020005DB RID: 1499
		// (Invoke) Token: 0x06001F42 RID: 8002
		private delegate void SetConstantGraphicsBufferDelegate(IntPtr @this, int nameID, IntPtr buffer, int offset, int size);

		// Token: 0x020005DC RID: 1500
		// (Invoke) Token: 0x06001F44 RID: 8004
		private delegate void Internal_DispatchIndirectDelegate(IntPtr @this, int kernelIndex, IntPtr argsBuffer, uint argsOffset);

		// Token: 0x020005DD RID: 1501
		// (Invoke) Token: 0x06001F46 RID: 8006
		private delegate void Internal_DispatchIndirectGraphicsBufferDelegate(IntPtr @this, int kernelIndex, IntPtr argsBuffer, uint argsOffset);

		// Token: 0x020005DE RID: 1502
		// (Invoke) Token: 0x06001F48 RID: 8008
		private delegate bool IsKeywordEnabledDelegate(IntPtr @this, IntPtr keyword);

		// Token: 0x020005DF RID: 1503
		// (Invoke) Token: 0x06001F4A RID: 8010
		private delegate bool IsSupportedDelegate(IntPtr @this, int kernelIndex);

		// Token: 0x020005E0 RID: 1504
		// (Invoke) Token: 0x06001F4C RID: 8012
		private delegate IntPtr GetShaderKeywordsDelegate(IntPtr @this);

		// Token: 0x020005E1 RID: 1505
		// (Invoke) Token: 0x06001F4E RID: 8014
		private delegate void SetShaderKeywordsDelegate(IntPtr @this, IntPtr names);

		// Token: 0x020005E2 RID: 1506
		// (Invoke) Token: 0x06001F50 RID: 8016
		private delegate void SetMatrix_InjectedDelegate(IntPtr @this, int nameID, IntPtr val);
	}
}
