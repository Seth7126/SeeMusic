using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using Unity.Collections;
using UnityEngine.Rendering;

namespace UnityEngine
{
	// Token: 0x020003F4 RID: 1012
	public sealed class Mesh : Object
	{
		// Token: 0x0600129E RID: 4766 RVA: 0x00031BB8 File Offset: 0x0002FDB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 767957, XrefRangeEnd = 767959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Internal_Create(Mesh mono)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mono);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_Internal_Create_Private_Static_Void_Mesh_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600129F RID: 4767 RVA: 0x00031C04 File Offset: 0x0002FE04
		[CallerCount(105)]
		[CachedScanResults(RefRangeStart = 767965, RefRangeEnd = 768070, XrefRangeStart = 767959, XrefRangeEnd = 767965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Mesh()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Mesh>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x06001320 RID: 4896 RVA: 0x00036367 File Offset: 0x00034567
		// (set) Token: 0x060012A0 RID: 4768 RVA: 0x00031C50 File Offset: 0x0002FE50
		public unsafe UnityEngine.Rendering.IndexFormat indexFormat
		{
			get
			{
				return Mesh.get_indexFormatDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 768072, RefRangeEnd = 768079, XrefRangeStart = 768070, XrefRangeEnd = 768072, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_set_indexFormat_Public_set_Void_IndexFormat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060012A1 RID: 4769 RVA: 0x00031CA4 File Offset: 0x0002FEA4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 768081, RefRangeEnd = 768085, XrefRangeStart = 768079, XrefRangeEnd = 768081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetVertexBufferParamsFromArray(int vertexCount, Il2CppStructArray<UnityEngine.Rendering.VertexAttributeDescriptor> attributes = null)
		{
			if (attributes == null)
			{
				attributes = new Il2CppStructArray<UnityEngine.Rendering.VertexAttributeDescriptor>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref vertexCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attributes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_SetVertexBufferParamsFromArray_Private_Void_Int32_Il2CppStructArray_1_VertexAttributeDescriptor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012A2 RID: 4770 RVA: 0x00031D28 File Offset: 0x0002FF28
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 768087, RefRangeEnd = 768088, XrefRangeStart = 768085, XrefRangeEnd = 768087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InternalSetVertexBufferData(int stream, IntPtr data, int dataStart, int meshBufferStart, int count, int elemSize, UnityEngine.Rendering.MeshUpdateFlags flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref stream;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref data;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dataStart;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref meshBufferStart;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elemSize;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_InternalSetVertexBufferData_Private_Void_Int32_IntPtr_Int32_Int32_Int32_Int32_MeshUpdateFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012A3 RID: 4771 RVA: 0x00031DF0 File Offset: 0x0002FFF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 768088, XrefRangeEnd = 768090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe uint GetIndexCountImpl(int submesh)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref submesh;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_GetIndexCountImpl_Private_UInt32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060012A4 RID: 4772 RVA: 0x00031E54 File Offset: 0x00030054
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 768090, XrefRangeEnd = 768092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<int> GetTrianglesImpl(int submesh, bool applyBaseVertex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref submesh;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref applyBaseVertex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_GetTrianglesImpl_Private_Il2CppStructArray_1_Int32_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
		}

		// Token: 0x060012A5 RID: 4773 RVA: 0x00031ED0 File Offset: 0x000300D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 768092, XrefRangeEnd = 768094, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<int> GetIndicesImpl(int submesh, bool applyBaseVertex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref submesh;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref applyBaseVertex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_GetIndicesImpl_Private_Il2CppStructArray_1_Int32_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
		}

		// Token: 0x060012A6 RID: 4774 RVA: 0x00031F4C File Offset: 0x0003014C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 768094, XrefRangeEnd = 768096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetIndicesImpl(int submesh, MeshTopology topology, UnityEngine.Rendering.IndexFormat indicesFormat, Array indices, int arrayStart, int arraySize, bool calculateBounds, int baseVertex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref submesh;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref topology;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indicesFormat;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(indices);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arrayStart;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arraySize;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref calculateBounds;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref baseVertex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_SetIndicesImpl_Private_Void_Int32_MeshTopology_IndexFormat_Array_Int32_Int32_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012A7 RID: 4775 RVA: 0x0003202C File Offset: 0x0003022C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 768098, RefRangeEnd = 768099, XrefRangeStart = 768096, XrefRangeEnd = 768098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetIndicesNativeArrayImpl(int submesh, MeshTopology topology, UnityEngine.Rendering.IndexFormat indicesFormat, IntPtr indices, int arrayStart, int arraySize, bool calculateBounds, int baseVertex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref submesh;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref topology;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indicesFormat;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indices;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arrayStart;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arraySize;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref calculateBounds;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref baseVertex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_SetIndicesNativeArrayImpl_Private_Void_Int32_MeshTopology_IndexFormat_IntPtr_Int32_Int32_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012A8 RID: 4776 RVA: 0x00032108 File Offset: 0x00030308
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 768101, RefRangeEnd = 768102, XrefRangeStart = 768099, XrefRangeEnd = 768101, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PrintErrorCantAccessChannel(UnityEngine.Rendering.VertexAttribute ch)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_PrintErrorCantAccessChannel_Private_Void_VertexAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060012A9 RID: 4777 RVA: 0x0003215C File Offset: 0x0003035C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 768104, RefRangeEnd = 768106, XrefRangeStart = 768102, XrefRangeEnd = 768104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasVertexAttribute(UnityEngine.Rendering.VertexAttribute attr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref attr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_HasVertexAttribute_Public_Boolean_VertexAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060012AA RID: 4778 RVA: 0x000321C0 File Offset: 0x000303C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 768108, RefRangeEnd = 768109, XrefRangeStart = 768106, XrefRangeEnd = 768108, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnityEngine.Rendering.VertexAttributeFormat GetVertexAttributeFormat(UnityEngine.Rendering.VertexAttribute attr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref attr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_GetVertexAttributeFormat_Public_VertexAttributeFormat_VertexAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060012AB RID: 4779 RVA: 0x00032224 File Offset: 0x00030424
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 768111, RefRangeEnd = 768112, XrefRangeStart = 768109, XrefRangeEnd = 768111, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetVertexAttributeStream(UnityEngine.Rendering.VertexAttribute attr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref attr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_GetVertexAttributeStream_Public_Int32_VertexAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060012AC RID: 4780 RVA: 0x00032288 File Offset: 0x00030488
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 768114, RefRangeEnd = 768115, XrefRangeStart = 768112, XrefRangeEnd = 768114, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetVertexAttributeOffset(UnityEngine.Rendering.VertexAttribute attr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref attr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_GetVertexAttributeOffset_Public_Int32_VertexAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060012AD RID: 4781 RVA: 0x000322EC File Offset: 0x000304EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 768115, XrefRangeEnd = 768117, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetArrayForChannelImpl(UnityEngine.Rendering.VertexAttribute channel, UnityEngine.Rendering.VertexAttributeFormat format, int dim, Array values, int arraySize, int valuesStart, int valuesCount, UnityEngine.Rendering.MeshUpdateFlags flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref channel;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref format;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dim;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arraySize;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref valuesStart;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref valuesCount;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_SetArrayForChannelImpl_Private_Void_VertexAttribute_VertexAttributeFormat_Int32_Array_Int32_Int32_Int32_MeshUpdateFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012AE RID: 4782 RVA: 0x000323CC File Offset: 0x000305CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 768119, RefRangeEnd = 768120, XrefRangeStart = 768117, XrefRangeEnd = 768119, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Array GetAllocArrayFromChannelImpl(UnityEngine.Rendering.VertexAttribute channel, UnityEngine.Rendering.VertexAttributeFormat format, int dim)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref channel;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref format;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dim;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_GetAllocArrayFromChannelImpl_Private_Array_VertexAttribute_VertexAttributeFormat_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Array>(intPtr3) : null;
		}

		// Token: 0x060012AF RID: 4783 RVA: 0x0003245C File Offset: 0x0003065C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 768122, RefRangeEnd = 768123, XrefRangeStart = 768120, XrefRangeEnd = 768122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetArrayFromChannelImpl(UnityEngine.Rendering.VertexAttribute channel, UnityEngine.Rendering.VertexAttributeFormat format, int dim, Array values)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref channel;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref format;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dim;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_GetArrayFromChannelImpl_Private_Void_VertexAttribute_VertexAttributeFormat_Int32_Array_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012B0 RID: 4784 RVA: 0x000324F0 File Offset: 0x000306F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 768123, XrefRangeEnd = 768125, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GraphicsBuffer GetVertexBufferImpl(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_GetVertexBufferImpl_Private_GraphicsBuffer_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GraphicsBuffer>(intPtr3) : null;
			}
		}

		// Token: 0x060012B1 RID: 4785 RVA: 0x00032558 File Offset: 0x00030758
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 768125, XrefRangeEnd = 768127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GraphicsBuffer GetIndexBufferImpl()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_GetIndexBufferImpl_Private_GraphicsBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GraphicsBuffer>(intPtr3) : null;
		}

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x060012B2 RID: 4786 RVA: 0x000325B0 File Offset: 0x000307B0
		// (set) Token: 0x060012B3 RID: 4787 RVA: 0x00032600 File Offset: 0x00030800
		public unsafe GraphicsBuffer.Target vertexBufferTarget
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 768129, RefRangeEnd = 768130, XrefRangeStart = 768127, XrefRangeEnd = 768129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_get_vertexBufferTarget_Public_get_Target_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 768132, RefRangeEnd = 768133, XrefRangeStart = 768130, XrefRangeEnd = 768132, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_set_vertexBufferTarget_Public_set_Void_Target_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x060012B4 RID: 4788 RVA: 0x00032654 File Offset: 0x00030854
		// (set) Token: 0x060012B5 RID: 4789 RVA: 0x000326A4 File Offset: 0x000308A4
		public unsafe GraphicsBuffer.Target indexBufferTarget
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 768135, RefRangeEnd = 768136, XrefRangeStart = 768133, XrefRangeEnd = 768135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_get_indexBufferTarget_Public_get_Target_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 768138, RefRangeEnd = 768139, XrefRangeStart = 768136, XrefRangeEnd = 768138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_set_indexBufferTarget_Public_set_Void_Target_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x060012B6 RID: 4790 RVA: 0x000326F8 File Offset: 0x000308F8
		public unsafe bool canAccess
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 768141, RefRangeEnd = 768144, XrefRangeStart = 768139, XrefRangeEnd = 768141, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_get_canAccess_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x060012B7 RID: 4791 RVA: 0x00032748 File Offset: 0x00030948
		public unsafe int vertexCount
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 768146, RefRangeEnd = 768150, XrefRangeStart = 768144, XrefRangeEnd = 768146, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_get_vertexCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x060012B8 RID: 4792 RVA: 0x00032798 File Offset: 0x00030998
		// (set) Token: 0x06001351 RID: 4945 RVA: 0x000368DC File Offset: 0x00034ADC
		public unsafe int subMeshCount
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 768152, RefRangeEnd = 768157, XrefRangeStart = 768150, XrefRangeEnd = 768152, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_get_subMeshCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				Mesh.set_subMeshCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x060012B9 RID: 4793 RVA: 0x000327E8 File Offset: 0x000309E8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 768159, RefRangeEnd = 768162, XrefRangeStart = 768157, XrefRangeEnd = 768159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnityEngine.Rendering.SubMeshDescriptor GetSubMesh(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_GetSubMesh_Public_SubMeshDescriptor_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x060012BA RID: 4794 RVA: 0x0003284C File Offset: 0x00030A4C
		// (set) Token: 0x060012BB RID: 4795 RVA: 0x0003289C File Offset: 0x00030A9C
		public unsafe Bounds bounds
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 768164, RefRangeEnd = 768168, XrefRangeStart = 768162, XrefRangeEnd = 768164, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_get_bounds_Public_get_Bounds_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 768170, RefRangeEnd = 768175, XrefRangeStart = 768168, XrefRangeEnd = 768170, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_set_bounds_Public_set_Void_Bounds_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060012BC RID: 4796 RVA: 0x000328F0 File Offset: 0x00030AF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 768175, XrefRangeEnd = 768177, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearImpl(bool keepVertexLayout)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref keepVertexLayout;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_ClearImpl_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060012BD RID: 4797 RVA: 0x00032944 File Offset: 0x00030B44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 768177, XrefRangeEnd = 768179, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RecalculateBoundsImpl(UnityEngine.Rendering.MeshUpdateFlags flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_RecalculateBoundsImpl_Private_Void_MeshUpdateFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060012BE RID: 4798 RVA: 0x00032998 File Offset: 0x00030B98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 768179, XrefRangeEnd = 768181, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RecalculateNormalsImpl(UnityEngine.Rendering.MeshUpdateFlags flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_RecalculateNormalsImpl_Private_Void_MeshUpdateFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060012BF RID: 4799 RVA: 0x000329EC File Offset: 0x00030BEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 768181, XrefRangeEnd = 768183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MarkDynamicImpl()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_MarkDynamicImpl_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012C0 RID: 4800 RVA: 0x00032A30 File Offset: 0x00030C30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 768183, XrefRangeEnd = 768185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UploadMeshDataImpl(bool markNoLongerReadable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref markNoLongerReadable;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_UploadMeshDataImpl_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060012C1 RID: 4801 RVA: 0x00032A84 File Offset: 0x00030C84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 768185, XrefRangeEnd = 768187, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CombineMeshesImpl(Il2CppStructArray<CombineInstance> combine, bool mergeSubMeshes, bool useMatrices, bool hasLightmapData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(combine);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mergeSubMeshes;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useMatrices;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hasLightmapData;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_CombineMeshesImpl_Private_Void_Il2CppStructArray_1_CombineInstance_Boolean_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012C2 RID: 4802 RVA: 0x00032B18 File Offset: 0x00030D18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 768187, XrefRangeEnd = 768189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OptimizeImpl()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_OptimizeImpl_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012C3 RID: 4803 RVA: 0x00032B5C File Offset: 0x00030D5C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 768189, RefRangeEnd = 768191, XrefRangeStart = 768189, XrefRangeEnd = 768189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnityEngine.Rendering.VertexAttribute GetUVChannel(int uvIndex)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref uvIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_GetUVChannel_Internal_Static_VertexAttribute_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060012C4 RID: 4804 RVA: 0x00032BB0 File Offset: 0x00030DB0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 768191, RefRangeEnd = 768194, XrefRangeStart = 768191, XrefRangeEnd = 768191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int DefaultDimensionForChannel(UnityEngine.Rendering.VertexAttribute channel)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref channel;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_DefaultDimensionForChannel_Internal_Static_Int32_VertexAttribute_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060012C5 RID: 4805 RVA: 0x00032C04 File Offset: 0x00030E04
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 768204, RefRangeEnd = 768205, XrefRangeStart = 768194, XrefRangeEnd = 768204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppArrayBase<T> GetAllocArrayFromChannel<T>(UnityEngine.Rendering.VertexAttribute channel, UnityEngine.Rendering.VertexAttributeFormat format, int dim)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref channel;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref format;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dim;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.MethodInfoStoreGeneric_GetAllocArrayFromChannel_Private_Il2CppArrayBase_1_T_VertexAttribute_VertexAttributeFormat_Int32_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(intPtr);
		}

		// Token: 0x060012C6 RID: 4806 RVA: 0x00032C88 File Offset: 0x00030E88
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 768206, RefRangeEnd = 768211, XrefRangeStart = 768205, XrefRangeEnd = 768206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppArrayBase<T> GetAllocArrayFromChannel<T>(UnityEngine.Rendering.VertexAttribute channel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref channel;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.MethodInfoStoreGeneric_GetAllocArrayFromChannel_Private_Il2CppArrayBase_1_T_VertexAttribute_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(intPtr);
			}
		}

		// Token: 0x060012C7 RID: 4807 RVA: 0x00032CE8 File Offset: 0x00030EE8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 768217, RefRangeEnd = 768221, XrefRangeStart = 768211, XrefRangeEnd = 768217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetSizedArrayForChannel(UnityEngine.Rendering.VertexAttribute channel, UnityEngine.Rendering.VertexAttributeFormat format, int dim, Array values, int valuesArrayLength, int valuesStart, int valuesCount, UnityEngine.Rendering.MeshUpdateFlags flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref channel;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref format;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dim;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref valuesArrayLength;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref valuesStart;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref valuesCount;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_SetSizedArrayForChannel_Private_Void_VertexAttribute_VertexAttributeFormat_Int32_Array_Int32_Int32_Int32_MeshUpdateFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012C8 RID: 4808 RVA: 0x00032DC8 File Offset: 0x00030FC8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 768223, RefRangeEnd = 768224, XrefRangeStart = 768221, XrefRangeEnd = 768223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetArrayForChannel<T>(UnityEngine.Rendering.VertexAttribute channel, UnityEngine.Rendering.VertexAttributeFormat format, int dim, Il2CppArrayBase<T> values, UnityEngine.Rendering.MeshUpdateFlags flags = UnityEngine.Rendering.MeshUpdateFlags.Default)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref channel;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref format;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dim;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.MethodInfoStoreGeneric_SetArrayForChannel_Private_Void_VertexAttribute_VertexAttributeFormat_Int32_Il2CppArrayBase_1_T_MeshUpdateFlags_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012C9 RID: 4809 RVA: 0x00032E70 File Offset: 0x00031070
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 768227, RefRangeEnd = 768233, XrefRangeStart = 768224, XrefRangeEnd = 768227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetArrayForChannel<T>(UnityEngine.Rendering.VertexAttribute channel, Il2CppArrayBase<T> values, UnityEngine.Rendering.MeshUpdateFlags flags = UnityEngine.Rendering.MeshUpdateFlags.Default)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref channel;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.MethodInfoStoreGeneric_SetArrayForChannel_Private_Void_VertexAttribute_Il2CppArrayBase_1_T_MeshUpdateFlags_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012CA RID: 4810 RVA: 0x00032EF0 File Offset: 0x000310F0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 768235, RefRangeEnd = 768238, XrefRangeStart = 768233, XrefRangeEnd = 768235, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetListForChannel<T>(UnityEngine.Rendering.VertexAttribute channel, UnityEngine.Rendering.VertexAttributeFormat format, int dim, List<T> values, int start, int length, UnityEngine.Rendering.MeshUpdateFlags flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref channel;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref format;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dim;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.MethodInfoStoreGeneric_SetListForChannel_Private_Void_VertexAttribute_VertexAttributeFormat_Int32_List_1_T_Int32_Int32_MeshUpdateFlags_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012CB RID: 4811 RVA: 0x00032FBC File Offset: 0x000311BC
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 768241, RefRangeEnd = 768253, XrefRangeStart = 768238, XrefRangeEnd = 768241, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetListForChannel<T>(UnityEngine.Rendering.VertexAttribute channel, List<T> values, int start, int length, UnityEngine.Rendering.MeshUpdateFlags flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref channel;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.MethodInfoStoreGeneric_SetListForChannel_Private_Void_VertexAttribute_List_1_T_Int32_Int32_MeshUpdateFlags_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012CC RID: 4812 RVA: 0x00033064 File Offset: 0x00031264
		[CallerCount(0)]
		public unsafe void GetListForChannel<T>(List<T> buffer, int capacity, UnityEngine.Rendering.VertexAttribute channel, int dim)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref capacity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channel;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dim;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.MethodInfoStoreGeneric_GetListForChannel_Private_Void_List_1_T_Int32_VertexAttribute_Int32_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012CD RID: 4813 RVA: 0x000330F8 File Offset: 0x000312F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 768253, XrefRangeEnd = 768257, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetListForChannel<T>(List<T> buffer, int capacity, UnityEngine.Rendering.VertexAttribute channel, int dim, UnityEngine.Rendering.VertexAttributeFormat channelType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref capacity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channel;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dim;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channelType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.MethodInfoStoreGeneric_GetListForChannel_Private_Void_List_1_T_Int32_VertexAttribute_Int32_VertexAttributeFormat_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x060012CE RID: 4814 RVA: 0x000331A0 File Offset: 0x000313A0
		// (set) Token: 0x060012CF RID: 4815 RVA: 0x000331F8 File Offset: 0x000313F8
		public unsafe Il2CppStructArray<Vector3> vertices
		{
			[CallerCount(17)]
			[CachedScanResults(RefRangeStart = 768260, RefRangeEnd = 768277, XrefRangeStart = 768257, XrefRangeEnd = 768260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_get_vertices_Public_get_Il2CppStructArray_1_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector3>>(intPtr3) : null;
			}
			[CallerCount(95)]
			[CachedScanResults(RefRangeStart = 768280, RefRangeEnd = 768375, XrefRangeStart = 768277, XrefRangeEnd = 768280, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_set_vertices_Public_set_Void_Il2CppStructArray_1_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x060012D0 RID: 4816 RVA: 0x00033254 File Offset: 0x00031454
		// (set) Token: 0x060012D1 RID: 4817 RVA: 0x000332AC File Offset: 0x000314AC
		public unsafe Il2CppStructArray<Vector3> normals
		{
			[CallerCount(13)]
			[CachedScanResults(RefRangeStart = 768378, RefRangeEnd = 768391, XrefRangeStart = 768375, XrefRangeEnd = 768378, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_get_normals_Public_get_Il2CppStructArray_1_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector3>>(intPtr3) : null;
			}
			[CallerCount(52)]
			[CachedScanResults(RefRangeStart = 768394, RefRangeEnd = 768446, XrefRangeStart = 768391, XrefRangeEnd = 768394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_set_normals_Public_set_Void_Il2CppStructArray_1_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x060012D2 RID: 4818 RVA: 0x00033308 File Offset: 0x00031508
		// (set) Token: 0x060012D3 RID: 4819 RVA: 0x00033360 File Offset: 0x00031560
		public unsafe Il2CppStructArray<Vector4> tangents
		{
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 768449, RefRangeEnd = 768459, XrefRangeStart = 768446, XrefRangeEnd = 768449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_get_tangents_Public_get_Il2CppStructArray_1_Vector4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector4>>(intPtr3) : null;
			}
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 768462, RefRangeEnd = 768471, XrefRangeStart = 768459, XrefRangeEnd = 768462, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_set_tangents_Public_set_Void_Il2CppStructArray_1_Vector4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x060012D4 RID: 4820 RVA: 0x000333BC File Offset: 0x000315BC
		// (set) Token: 0x060012D5 RID: 4821 RVA: 0x00033414 File Offset: 0x00031614
		public unsafe Il2CppStructArray<Vector2> uv
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 768474, RefRangeEnd = 768486, XrefRangeStart = 768471, XrefRangeEnd = 768474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_get_uv_Public_get_Il2CppStructArray_1_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr3) : null;
			}
			[CallerCount(26)]
			[CachedScanResults(RefRangeStart = 768489, RefRangeEnd = 768515, XrefRangeStart = 768486, XrefRangeEnd = 768489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_set_uv_Public_set_Void_Il2CppStructArray_1_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x060012D6 RID: 4822 RVA: 0x00033470 File Offset: 0x00031670
		// (set) Token: 0x060012D7 RID: 4823 RVA: 0x000334C8 File Offset: 0x000316C8
		public unsafe Il2CppStructArray<Vector2> uv2
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 768518, RefRangeEnd = 768525, XrefRangeStart = 768515, XrefRangeEnd = 768518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_get_uv2_Public_get_Il2CppStructArray_1_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr3) : null;
			}
			[CallerCount(17)]
			[CachedScanResults(RefRangeStart = 768528, RefRangeEnd = 768545, XrefRangeStart = 768525, XrefRangeEnd = 768528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_set_uv2_Public_set_Void_Il2CppStructArray_1_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x0600136A RID: 4970 RVA: 0x0000386C File Offset: 0x00001A6C
		// (set) Token: 0x060012D8 RID: 4824 RVA: 0x00033524 File Offset: 0x00031724
		public unsafe Il2CppStructArray<Color> colors
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 768548, RefRangeEnd = 768549, XrefRangeStart = 768545, XrefRangeEnd = 768548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_set_colors_Public_set_Void_Il2CppStructArray_1_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x060012D9 RID: 4825 RVA: 0x00033580 File Offset: 0x00031780
		// (set) Token: 0x060012DA RID: 4826 RVA: 0x000335D8 File Offset: 0x000317D8
		public unsafe Il2CppStructArray<Color32> colors32
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 768552, RefRangeEnd = 768553, XrefRangeStart = 768549, XrefRangeEnd = 768552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_get_colors32_Public_get_Il2CppStructArray_1_Color32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Color32>>(intPtr3) : null;
			}
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 768556, RefRangeEnd = 768564, XrefRangeStart = 768553, XrefRangeEnd = 768556, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_set_colors32_Public_set_Void_Il2CppStructArray_1_Color32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060012DB RID: 4827 RVA: 0x00033634 File Offset: 0x00031834
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 768570, RefRangeEnd = 768575, XrefRangeStart = 768564, XrefRangeEnd = 768570, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetVertices(List<Vector3> inVertices)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(inVertices);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_SetVertices_Public_Void_List_1_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060012DC RID: 4828 RVA: 0x00033690 File Offset: 0x00031890
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 768575, XrefRangeEnd = 768578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetVertices(List<Vector3> inVertices, int start, int length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(inVertices);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_SetVertices_Public_Void_List_1_Vector3_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012DD RID: 4829 RVA: 0x00033710 File Offset: 0x00031910
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 768578, XrefRangeEnd = 768581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetVertices(List<Vector3> inVertices, int start, int length, UnityEngine.Rendering.MeshUpdateFlags flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(inVertices);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_SetVertices_Public_Void_List_1_Vector3_Int32_Int32_MeshUpdateFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012DE RID: 4830 RVA: 0x000337A4 File Offset: 0x000319A4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 768587, RefRangeEnd = 768589, XrefRangeStart = 768581, XrefRangeEnd = 768587, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetNormals(List<Vector3> inNormals)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(inNormals);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_SetNormals_Public_Void_List_1_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060012DF RID: 4831 RVA: 0x00033800 File Offset: 0x00031A00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 768589, XrefRangeEnd = 768592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetNormals(List<Vector3> inNormals, int start, int length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(inNormals);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_SetNormals_Public_Void_List_1_Vector3_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012E0 RID: 4832 RVA: 0x00033880 File Offset: 0x00031A80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 768592, XrefRangeEnd = 768595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetNormals(List<Vector3> inNormals, int start, int length, UnityEngine.Rendering.MeshUpdateFlags flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(inNormals);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_SetNormals_Public_Void_List_1_Vector3_Int32_Int32_MeshUpdateFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012E1 RID: 4833 RVA: 0x00033914 File Offset: 0x00031B14
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 768601, RefRangeEnd = 768603, XrefRangeStart = 768595, XrefRangeEnd = 768601, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTangents(List<Vector4> inTangents)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(inTangents);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_SetTangents_Public_Void_List_1_Vector4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060012E2 RID: 4834 RVA: 0x00033970 File Offset: 0x00031B70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 768603, XrefRangeEnd = 768606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTangents(List<Vector4> inTangents, int start, int length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(inTangents);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_SetTangents_Public_Void_List_1_Vector4_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012E3 RID: 4835 RVA: 0x000339F0 File Offset: 0x00031BF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 768606, XrefRangeEnd = 768609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTangents(List<Vector4> inTangents, int start, int length, UnityEngine.Rendering.MeshUpdateFlags flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(inTangents);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_SetTangents_Public_Void_List_1_Vector4_Int32_Int32_MeshUpdateFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012E4 RID: 4836 RVA: 0x00033A84 File Offset: 0x00031C84
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 768615, RefRangeEnd = 768617, XrefRangeStart = 768609, XrefRangeEnd = 768615, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetColors(List<Color> inColors)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(inColors);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_SetColors_Public_Void_List_1_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060012E5 RID: 4837 RVA: 0x00033AE0 File Offset: 0x00031CE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 768617, XrefRangeEnd = 768620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetColors(List<Color> inColors, int start, int length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(inColors);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_SetColors_Public_Void_List_1_Color_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012E6 RID: 4838 RVA: 0x00033B60 File Offset: 0x00031D60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 768620, XrefRangeEnd = 768623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetColors(List<Color> inColors, int start, int length, UnityEngine.Rendering.MeshUpdateFlags flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(inColors);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_SetColors_Public_Void_List_1_Color_Int32_Int32_MeshUpdateFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012E7 RID: 4839 RVA: 0x00033BF4 File Offset: 0x00031DF4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 768629, RefRangeEnd = 768631, XrefRangeStart = 768623, XrefRangeEnd = 768629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetColors(List<Color32> inColors)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(inColors);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_SetColors_Public_Void_List_1_Color32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060012E8 RID: 4840 RVA: 0x00033C50 File Offset: 0x00031E50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 768631, XrefRangeEnd = 768634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetColors(List<Color32> inColors, int start, int length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(inColors);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_SetColors_Public_Void_List_1_Color32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012E9 RID: 4841 RVA: 0x00033CD0 File Offset: 0x00031ED0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 768634, XrefRangeEnd = 768637, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetColors(List<Color32> inColors, int start, int length, UnityEngine.Rendering.MeshUpdateFlags flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(inColors);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_SetColors_Public_Void_List_1_Color32_Int32_Int32_MeshUpdateFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012EA RID: 4842 RVA: 0x00033D64 File Offset: 0x00031F64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 768637, XrefRangeEnd = 768645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetUvsImpl<T>(int uvIndex, int dim, List<T> uvs, int start, int length, UnityEngine.Rendering.MeshUpdateFlags flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref uvIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dim;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(uvs);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.MethodInfoStoreGeneric_SetUvsImpl_Private_Void_Int32_Int32_List_1_T_Int32_Int32_MeshUpdateFlags_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012EB RID: 4843 RVA: 0x00033E1C File Offset: 0x0003201C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 768651, RefRangeEnd = 768652, XrefRangeStart = 768645, XrefRangeEnd = 768651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetUVs(int channel, List<Vector2> uvs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref channel;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(uvs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_SetUVs_Public_Void_Int32_List_1_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012EC RID: 4844 RVA: 0x00033E88 File Offset: 0x00032088
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 768658, RefRangeEnd = 768666, XrefRangeStart = 768652, XrefRangeEnd = 768658, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetUVs(int channel, List<Vector4> uvs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref channel;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(uvs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_SetUVs_Public_Void_Int32_List_1_Vector4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012ED RID: 4845 RVA: 0x00033EF4 File Offset: 0x000320F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 768666, XrefRangeEnd = 768669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetUVs(int channel, List<Vector2> uvs, int start, int length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref channel;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(uvs);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_SetUVs_Public_Void_Int32_List_1_Vector2_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012EE RID: 4846 RVA: 0x00033F88 File Offset: 0x00032188
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 768669, XrefRangeEnd = 768672, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetUVs(int channel, List<Vector2> uvs, int start, int length, UnityEngine.Rendering.MeshUpdateFlags flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref channel;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(uvs);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_SetUVs_Public_Void_Int32_List_1_Vector2_Int32_Int32_MeshUpdateFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012EF RID: 4847 RVA: 0x00034030 File Offset: 0x00032230
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 768672, XrefRangeEnd = 768675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetUVs(int channel, List<Vector4> uvs, int start, int length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref channel;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(uvs);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_SetUVs_Public_Void_Int32_List_1_Vector4_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012F0 RID: 4848 RVA: 0x000340C4 File Offset: 0x000322C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 768675, XrefRangeEnd = 768678, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetUVs(int channel, List<Vector4> uvs, int start, int length, UnityEngine.Rendering.MeshUpdateFlags flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref channel;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(uvs);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_SetUVs_Public_Void_Int32_List_1_Vector4_Int32_Int32_MeshUpdateFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012F1 RID: 4849 RVA: 0x0003416C File Offset: 0x0003236C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 768678, XrefRangeEnd = 768680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetUVsImpl<T>(int uvIndex, List<T> uvs, int dim)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref uvIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(uvs);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dim;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.MethodInfoStoreGeneric_GetUVsImpl_Private_Void_Int32_List_1_T_Int32_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012F2 RID: 4850 RVA: 0x000341EC File Offset: 0x000323EC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 768683, RefRangeEnd = 768687, XrefRangeStart = 768680, XrefRangeEnd = 768683, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetUVs(int channel, List<Vector4> uvs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref channel;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(uvs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_GetUVs_Public_Void_Int32_List_1_Vector4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012F3 RID: 4851 RVA: 0x00034258 File Offset: 0x00032458
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 768081, RefRangeEnd = 768085, XrefRangeStart = 768081, XrefRangeEnd = 768085, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetVertexBufferParams(int vertexCount, Il2CppStructArray<UnityEngine.Rendering.VertexAttributeDescriptor> attributes = null)
		{
			if (attributes == null)
			{
				attributes = new Il2CppStructArray<UnityEngine.Rendering.VertexAttributeDescriptor>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref vertexCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attributes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_SetVertexBufferParams_Public_Void_Int32_Il2CppStructArray_1_VertexAttributeDescriptor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012F4 RID: 4852 RVA: 0x000342DC File Offset: 0x000324DC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 768690, RefRangeEnd = 768694, XrefRangeStart = 768687, XrefRangeEnd = 768690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetVertexBufferData<T>(Unity.Collections.NativeArray<T> data, int dataStart, int meshBufferStart, int count, int stream = 0, UnityEngine.Rendering.MeshUpdateFlags flags = UnityEngine.Rendering.MeshUpdateFlags.Default) where T : new()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(data));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dataStart;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref meshBufferStart;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stream;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.MethodInfoStoreGeneric_SetVertexBufferData_Public_Void_NativeArray_1_T_Int32_Int32_Int32_Int32_MeshUpdateFlags_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012F5 RID: 4853 RVA: 0x0003439C File Offset: 0x0003259C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 768706, RefRangeEnd = 768707, XrefRangeStart = 768694, XrefRangeEnd = 768706, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GraphicsBuffer GetVertexBuffer(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_GetVertexBuffer_Public_GraphicsBuffer_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GraphicsBuffer>(intPtr3) : null;
			}
		}

		// Token: 0x060012F6 RID: 4854 RVA: 0x00034404 File Offset: 0x00032604
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 768719, RefRangeEnd = 768720, XrefRangeStart = 768707, XrefRangeEnd = 768719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GraphicsBuffer GetIndexBuffer()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_GetIndexBuffer_Public_GraphicsBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GraphicsBuffer>(intPtr3) : null;
		}

		// Token: 0x060012F7 RID: 4855 RVA: 0x0003445C File Offset: 0x0003265C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 768728, RefRangeEnd = 768730, XrefRangeStart = 768720, XrefRangeEnd = 768728, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PrintErrorCantAccessIndices()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_PrintErrorCantAccessIndices_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012F8 RID: 4856 RVA: 0x000344A0 File Offset: 0x000326A0
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 768738, RefRangeEnd = 768751, XrefRangeStart = 768730, XrefRangeEnd = 768738, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CheckCanAccessSubmesh(int submesh, bool errorAboutTriangles)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref submesh;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref errorAboutTriangles;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_CheckCanAccessSubmesh_Private_Boolean_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060012F9 RID: 4857 RVA: 0x00034518 File Offset: 0x00032718
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 768751, XrefRangeEnd = 768752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CheckCanAccessSubmeshTriangles(int submesh)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref submesh;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_CheckCanAccessSubmeshTriangles_Private_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060012FA RID: 4858 RVA: 0x0003457C File Offset: 0x0003277C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 768753, RefRangeEnd = 768754, XrefRangeStart = 768752, XrefRangeEnd = 768753, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CheckCanAccessSubmeshIndices(int submesh)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref submesh;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_CheckCanAccessSubmeshIndices_Private_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x060012FB RID: 4859 RVA: 0x000345E0 File Offset: 0x000327E0
		// (set) Token: 0x060012FC RID: 4860 RVA: 0x00034638 File Offset: 0x00032838
		public unsafe Il2CppStructArray<int> triangles
		{
			[CallerCount(13)]
			[CachedScanResults(RefRangeStart = 768762, RefRangeEnd = 768775, XrefRangeStart = 768754, XrefRangeEnd = 768762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_get_triangles_Public_get_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
			}
			[CallerCount(28)]
			[CachedScanResults(RefRangeStart = 768783, RefRangeEnd = 768811, XrefRangeStart = 768775, XrefRangeEnd = 768783, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_set_triangles_Public_set_Void_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060012FD RID: 4861 RVA: 0x00034694 File Offset: 0x00032894
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 768815, RefRangeEnd = 768817, XrefRangeStart = 768811, XrefRangeEnd = 768815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<int> GetIndices(int submesh)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref submesh;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_GetIndices_Public_Il2CppStructArray_1_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
			}
		}

		// Token: 0x060012FE RID: 4862 RVA: 0x000346FC File Offset: 0x000328FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 768817, XrefRangeEnd = 768821, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<int> GetIndices(int submesh, bool applyBaseVertex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref submesh;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref applyBaseVertex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_GetIndices_Public_Il2CppStructArray_1_Int32_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
		}

		// Token: 0x060012FF RID: 4863 RVA: 0x00034778 File Offset: 0x00032978
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 768832, RefRangeEnd = 768833, XrefRangeStart = 768821, XrefRangeEnd = 768832, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe uint GetIndexCount(int submesh)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref submesh;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_GetIndexCount_Public_UInt32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001300 RID: 4864 RVA: 0x000347DC File Offset: 0x000329DC
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 768833, RefRangeEnd = 768843, XrefRangeStart = 768833, XrefRangeEnd = 768833, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckIndicesArrayRange(int valuesLength, int start, int length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref valuesLength;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_CheckIndicesArrayRange_Private_Void_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001301 RID: 4865 RVA: 0x00034858 File Offset: 0x00032A58
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 768846, RefRangeEnd = 768849, XrefRangeStart = 768843, XrefRangeEnd = 768846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTrianglesImpl(int submesh, UnityEngine.Rendering.IndexFormat indicesFormat, Array triangles, int trianglesArrayLength, int start, int length, bool calculateBounds, int baseVertex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref submesh;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indicesFormat;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(triangles);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref trianglesArrayLength;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref calculateBounds;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref baseVertex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_SetTrianglesImpl_Private_Void_Int32_IndexFormat_Array_Int32_Int32_Int32_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001302 RID: 4866 RVA: 0x00034938 File Offset: 0x00032B38
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 768858, RefRangeEnd = 768860, XrefRangeStart = 768849, XrefRangeEnd = 768858, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTriangles(List<int> triangles, int submesh)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(triangles);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref submesh;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_SetTriangles_Public_Void_List_1_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001303 RID: 4867 RVA: 0x000349A4 File Offset: 0x00032BA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 768860, XrefRangeEnd = 768869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTriangles(List<int> triangles, int submesh, bool calculateBounds, int baseVertex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(triangles);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref submesh;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref calculateBounds;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref baseVertex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_SetTriangles_Public_Void_List_1_Int32_Int32_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001304 RID: 4868 RVA: 0x00034A38 File Offset: 0x00032C38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 768869, XrefRangeEnd = 768875, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTriangles(List<int> triangles, int trianglesStart, int trianglesLength, int submesh, bool calculateBounds = true, int baseVertex = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(triangles);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref trianglesStart;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref trianglesLength;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref submesh;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref calculateBounds;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref baseVertex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_SetTriangles_Public_Void_List_1_Int32_Int32_Int32_Int32_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001305 RID: 4869 RVA: 0x00034AF0 File Offset: 0x00032CF0
		[CallerCount(56)]
		[CachedScanResults(RefRangeStart = 768876, RefRangeEnd = 768932, XrefRangeStart = 768875, XrefRangeEnd = 768876, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetIndices(Il2CppStructArray<int> indices, MeshTopology topology, int submesh)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(indices);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref topology;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref submesh;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_SetIndices_Public_Void_Il2CppStructArray_1_Int32_MeshTopology_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001306 RID: 4870 RVA: 0x00034B70 File Offset: 0x00032D70
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 768933, RefRangeEnd = 768934, XrefRangeStart = 768932, XrefRangeEnd = 768933, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetIndices(Il2CppStructArray<int> indices, MeshTopology topology, int submesh, bool calculateBounds)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(indices);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref topology;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref submesh;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref calculateBounds;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_SetIndices_Public_Void_Il2CppStructArray_1_Int32_MeshTopology_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001307 RID: 4871 RVA: 0x00034C04 File Offset: 0x00032E04
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 768940, RefRangeEnd = 768942, XrefRangeStart = 768934, XrefRangeEnd = 768940, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetIndices(Il2CppStructArray<int> indices, MeshTopology topology, int submesh, bool calculateBounds, int baseVertex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(indices);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref topology;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref submesh;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref calculateBounds;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref baseVertex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_SetIndices_Public_Void_Il2CppStructArray_1_Int32_MeshTopology_Int32_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001308 RID: 4872 RVA: 0x00034CAC File Offset: 0x00032EAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 768942, XrefRangeEnd = 768947, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetIndices(Il2CppStructArray<int> indices, int indicesStart, int indicesLength, MeshTopology topology, int submesh, bool calculateBounds = true, int baseVertex = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(indices);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indicesStart;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indicesLength;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref topology;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref submesh;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref calculateBounds;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref baseVertex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_SetIndices_Public_Void_Il2CppStructArray_1_Int32_Int32_Int32_MeshTopology_Int32_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001309 RID: 4873 RVA: 0x00034D78 File Offset: 0x00032F78
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 768953, RefRangeEnd = 768954, XrefRangeStart = 768947, XrefRangeEnd = 768953, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetIndices(Il2CppStructArray<ushort> indices, MeshTopology topology, int submesh, bool calculateBounds = true, int baseVertex = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(indices);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref topology;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref submesh;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref calculateBounds;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref baseVertex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_SetIndices_Public_Void_Il2CppStructArray_1_UInt16_MeshTopology_Int32_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600130A RID: 4874 RVA: 0x00034E20 File Offset: 0x00033020
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 768954, XrefRangeEnd = 768959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetIndices(Il2CppStructArray<ushort> indices, int indicesStart, int indicesLength, MeshTopology topology, int submesh, bool calculateBounds = true, int baseVertex = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(indices);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indicesStart;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indicesLength;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref topology;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref submesh;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref calculateBounds;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref baseVertex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_SetIndices_Public_Void_Il2CppStructArray_1_UInt16_Int32_Int32_MeshTopology_Int32_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600130B RID: 4875 RVA: 0x00034EEC File Offset: 0x000330EC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 768959, RefRangeEnd = 768961, XrefRangeStart = 768959, XrefRangeEnd = 768959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetIndices<T>(Unity.Collections.NativeArray<T> indices, MeshTopology topology, int submesh, bool calculateBounds = true, int baseVertex = 0) where T : new()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(indices));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref topology;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref submesh;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref calculateBounds;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref baseVertex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.MethodInfoStoreGeneric_SetIndices_Public_Void_NativeArray_1_T_MeshTopology_Int32_Boolean_Int32_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600130C RID: 4876 RVA: 0x00034F98 File Offset: 0x00033198
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 768967, RefRangeEnd = 768969, XrefRangeStart = 768961, XrefRangeEnd = 768967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetIndices<T>(Unity.Collections.NativeArray<T> indices, int indicesStart, int indicesLength, MeshTopology topology, int submesh, bool calculateBounds = true, int baseVertex = 0) where T : new()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(indices));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indicesStart;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indicesLength;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref topology;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref submesh;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref calculateBounds;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref baseVertex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.MethodInfoStoreGeneric_SetIndices_Public_Void_NativeArray_1_T_Int32_Int32_MeshTopology_Int32_Boolean_Int32_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600130D RID: 4877 RVA: 0x00035068 File Offset: 0x00033268
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 768980, RefRangeEnd = 768982, XrefRangeStart = 768969, XrefRangeEnd = 768980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetIndices(List<int> indices, MeshTopology topology, int submesh, bool calculateBounds = true, int baseVertex = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(indices);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref topology;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref submesh;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref calculateBounds;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref baseVertex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_SetIndices_Public_Void_List_1_Int32_MeshTopology_Int32_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600130E RID: 4878 RVA: 0x00035110 File Offset: 0x00033310
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 768982, XrefRangeEnd = 768990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetIndices(List<int> indices, int indicesStart, int indicesLength, MeshTopology topology, int submesh, bool calculateBounds = true, int baseVertex = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(indices);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indicesStart;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indicesLength;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref topology;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref submesh;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref calculateBounds;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref baseVertex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_SetIndices_Public_Void_List_1_Int32_Int32_Int32_MeshTopology_Int32_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600130F RID: 4879 RVA: 0x000351DC File Offset: 0x000333DC
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 768992, RefRangeEnd = 769008, XrefRangeStart = 768990, XrefRangeEnd = 768992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_Clear_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001310 RID: 4880 RVA: 0x00035220 File Offset: 0x00033420
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 769020, RefRangeEnd = 769038, XrefRangeStart = 769008, XrefRangeEnd = 769020, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RecalculateBounds()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_RecalculateBounds_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001311 RID: 4881 RVA: 0x00035264 File Offset: 0x00033464
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 769050, RefRangeEnd = 769052, XrefRangeStart = 769038, XrefRangeEnd = 769050, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RecalculateNormals()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_RecalculateNormals_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001312 RID: 4882 RVA: 0x000352A8 File Offset: 0x000334A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 769052, XrefRangeEnd = 769064, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RecalculateBounds(UnityEngine.Rendering.MeshUpdateFlags flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_RecalculateBounds_Public_Void_MeshUpdateFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001313 RID: 4883 RVA: 0x000352FC File Offset: 0x000334FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 769064, XrefRangeEnd = 769076, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RecalculateNormals(UnityEngine.Rendering.MeshUpdateFlags flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_RecalculateNormals_Public_Void_MeshUpdateFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001314 RID: 4884 RVA: 0x00035350 File Offset: 0x00033550
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 769080, RefRangeEnd = 769082, XrefRangeStart = 769076, XrefRangeEnd = 769080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MarkDynamic()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_MarkDynamic_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001315 RID: 4885 RVA: 0x00035394 File Offset: 0x00033594
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 769086, RefRangeEnd = 769088, XrefRangeStart = 769082, XrefRangeEnd = 769086, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UploadMeshData(bool markNoLongerReadable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref markNoLongerReadable;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_UploadMeshData_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001316 RID: 4886 RVA: 0x000353E8 File Offset: 0x000335E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 769100, RefRangeEnd = 769101, XrefRangeStart = 769088, XrefRangeEnd = 769100, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Optimize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_Optimize_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001317 RID: 4887 RVA: 0x0003542C File Offset: 0x0003362C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 769103, RefRangeEnd = 769104, XrefRangeStart = 769101, XrefRangeEnd = 769103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CombineMeshes(Il2CppStructArray<CombineInstance> combine)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(combine);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_CombineMeshes_Public_Void_Il2CppStructArray_1_CombineInstance_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001318 RID: 4888 RVA: 0x00035488 File Offset: 0x00033688
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 769104, XrefRangeEnd = 769106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetSubMesh_Injected(int index, out UnityEngine.Rendering.SubMeshDescriptor ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_GetSubMesh_Injected_Private_Void_Int32_byref_SubMeshDescriptor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001319 RID: 4889 RVA: 0x000354F0 File Offset: 0x000336F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 769106, XrefRangeEnd = 769108, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void get_bounds_Injected(out Bounds ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_get_bounds_Injected_Private_Void_byref_Bounds_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600131A RID: 4890 RVA: 0x00035548 File Offset: 0x00033748
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 769108, XrefRangeEnd = 769110, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void set_bounds_Injected(ref Bounds value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_set_bounds_Injected_Private_Void_byref_Bounds_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600131B RID: 4891 RVA: 0x0003559D File Offset: 0x0003379D
		public void SetVertexBufferParamsFromArray(int vertexCount, params UnityEngine.Rendering.VertexAttributeDescriptor[] attributes)
		{
			this.SetVertexBufferParamsFromArray(vertexCount, new Il2CppStructArray<UnityEngine.Rendering.VertexAttributeDescriptor>(attributes));
		}

		// Token: 0x0600131C RID: 4892 RVA: 0x000355B2 File Offset: 0x000337B2
		public void SetVertexBufferParams(int vertexCount, params UnityEngine.Rendering.VertexAttributeDescriptor[] attributes)
		{
			this.SetVertexBufferParams(vertexCount, new Il2CppStructArray<UnityEngine.Rendering.VertexAttributeDescriptor>(attributes));
		}

		// Token: 0x0600131D RID: 4893 RVA: 0x000355C8 File Offset: 0x000337C8
		// Note: this type is marked as 'beforefieldinit'.
		static Mesh()
		{
			Il2CppClassPointerStore<Mesh>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "Mesh");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Mesh>.NativeClassPtr);
			Mesh.NativeMethodInfoPtr_Internal_Create_Private_Static_Void_Mesh_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664329);
			Mesh.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664330);
			Mesh.NativeMethodInfoPtr_set_indexFormat_Public_set_Void_IndexFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664331);
			Mesh.NativeMethodInfoPtr_SetVertexBufferParamsFromArray_Private_Void_Int32_Il2CppStructArray_1_VertexAttributeDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664332);
			Mesh.NativeMethodInfoPtr_InternalSetVertexBufferData_Private_Void_Int32_IntPtr_Int32_Int32_Int32_Int32_MeshUpdateFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664333);
			Mesh.NativeMethodInfoPtr_GetIndexCountImpl_Private_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664334);
			Mesh.NativeMethodInfoPtr_GetTrianglesImpl_Private_Il2CppStructArray_1_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664335);
			Mesh.NativeMethodInfoPtr_GetIndicesImpl_Private_Il2CppStructArray_1_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664336);
			Mesh.NativeMethodInfoPtr_SetIndicesImpl_Private_Void_Int32_MeshTopology_IndexFormat_Array_Int32_Int32_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664337);
			Mesh.NativeMethodInfoPtr_SetIndicesNativeArrayImpl_Private_Void_Int32_MeshTopology_IndexFormat_IntPtr_Int32_Int32_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664338);
			Mesh.NativeMethodInfoPtr_PrintErrorCantAccessChannel_Private_Void_VertexAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664339);
			Mesh.NativeMethodInfoPtr_HasVertexAttribute_Public_Boolean_VertexAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664340);
			Mesh.NativeMethodInfoPtr_GetVertexAttributeFormat_Public_VertexAttributeFormat_VertexAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664341);
			Mesh.NativeMethodInfoPtr_GetVertexAttributeStream_Public_Int32_VertexAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664342);
			Mesh.NativeMethodInfoPtr_GetVertexAttributeOffset_Public_Int32_VertexAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664343);
			Mesh.NativeMethodInfoPtr_SetArrayForChannelImpl_Private_Void_VertexAttribute_VertexAttributeFormat_Int32_Array_Int32_Int32_Int32_MeshUpdateFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664344);
			Mesh.NativeMethodInfoPtr_GetAllocArrayFromChannelImpl_Private_Array_VertexAttribute_VertexAttributeFormat_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664345);
			Mesh.NativeMethodInfoPtr_GetArrayFromChannelImpl_Private_Void_VertexAttribute_VertexAttributeFormat_Int32_Array_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664346);
			Mesh.NativeMethodInfoPtr_GetVertexBufferImpl_Private_GraphicsBuffer_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664347);
			Mesh.NativeMethodInfoPtr_GetIndexBufferImpl_Private_GraphicsBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664348);
			Mesh.NativeMethodInfoPtr_get_vertexBufferTarget_Public_get_Target_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664349);
			Mesh.NativeMethodInfoPtr_set_vertexBufferTarget_Public_set_Void_Target_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664350);
			Mesh.NativeMethodInfoPtr_get_indexBufferTarget_Public_get_Target_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664351);
			Mesh.NativeMethodInfoPtr_set_indexBufferTarget_Public_set_Void_Target_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664352);
			Mesh.NativeMethodInfoPtr_get_canAccess_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664353);
			Mesh.NativeMethodInfoPtr_get_vertexCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664354);
			Mesh.NativeMethodInfoPtr_get_subMeshCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664355);
			Mesh.NativeMethodInfoPtr_GetSubMesh_Public_SubMeshDescriptor_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664356);
			Mesh.NativeMethodInfoPtr_get_bounds_Public_get_Bounds_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664357);
			Mesh.NativeMethodInfoPtr_set_bounds_Public_set_Void_Bounds_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664358);
			Mesh.NativeMethodInfoPtr_ClearImpl_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664359);
			Mesh.NativeMethodInfoPtr_RecalculateBoundsImpl_Private_Void_MeshUpdateFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664360);
			Mesh.NativeMethodInfoPtr_RecalculateNormalsImpl_Private_Void_MeshUpdateFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664361);
			Mesh.NativeMethodInfoPtr_MarkDynamicImpl_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664362);
			Mesh.NativeMethodInfoPtr_UploadMeshDataImpl_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664363);
			Mesh.NativeMethodInfoPtr_CombineMeshesImpl_Private_Void_Il2CppStructArray_1_CombineInstance_Boolean_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664364);
			Mesh.NativeMethodInfoPtr_OptimizeImpl_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664365);
			Mesh.NativeMethodInfoPtr_GetUVChannel_Internal_Static_VertexAttribute_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664366);
			Mesh.NativeMethodInfoPtr_DefaultDimensionForChannel_Internal_Static_Int32_VertexAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664367);
			Mesh.NativeMethodInfoPtr_GetAllocArrayFromChannel_Private_Il2CppArrayBase_1_T_VertexAttribute_VertexAttributeFormat_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664368);
			Mesh.NativeMethodInfoPtr_GetAllocArrayFromChannel_Private_Il2CppArrayBase_1_T_VertexAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664369);
			Mesh.NativeMethodInfoPtr_SetSizedArrayForChannel_Private_Void_VertexAttribute_VertexAttributeFormat_Int32_Array_Int32_Int32_Int32_MeshUpdateFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664370);
			Mesh.NativeMethodInfoPtr_SetArrayForChannel_Private_Void_VertexAttribute_VertexAttributeFormat_Int32_Il2CppArrayBase_1_T_MeshUpdateFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664371);
			Mesh.NativeMethodInfoPtr_SetArrayForChannel_Private_Void_VertexAttribute_Il2CppArrayBase_1_T_MeshUpdateFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664372);
			Mesh.NativeMethodInfoPtr_SetListForChannel_Private_Void_VertexAttribute_VertexAttributeFormat_Int32_List_1_T_Int32_Int32_MeshUpdateFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664373);
			Mesh.NativeMethodInfoPtr_SetListForChannel_Private_Void_VertexAttribute_List_1_T_Int32_Int32_MeshUpdateFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664374);
			Mesh.NativeMethodInfoPtr_GetListForChannel_Private_Void_List_1_T_Int32_VertexAttribute_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664375);
			Mesh.NativeMethodInfoPtr_GetListForChannel_Private_Void_List_1_T_Int32_VertexAttribute_Int32_VertexAttributeFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664376);
			Mesh.NativeMethodInfoPtr_get_vertices_Public_get_Il2CppStructArray_1_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664377);
			Mesh.NativeMethodInfoPtr_set_vertices_Public_set_Void_Il2CppStructArray_1_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664378);
			Mesh.NativeMethodInfoPtr_get_normals_Public_get_Il2CppStructArray_1_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664379);
			Mesh.NativeMethodInfoPtr_set_normals_Public_set_Void_Il2CppStructArray_1_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664380);
			Mesh.NativeMethodInfoPtr_get_tangents_Public_get_Il2CppStructArray_1_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664381);
			Mesh.NativeMethodInfoPtr_set_tangents_Public_set_Void_Il2CppStructArray_1_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664382);
			Mesh.NativeMethodInfoPtr_get_uv_Public_get_Il2CppStructArray_1_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664383);
			Mesh.NativeMethodInfoPtr_set_uv_Public_set_Void_Il2CppStructArray_1_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664384);
			Mesh.NativeMethodInfoPtr_get_uv2_Public_get_Il2CppStructArray_1_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664385);
			Mesh.NativeMethodInfoPtr_set_uv2_Public_set_Void_Il2CppStructArray_1_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664386);
			Mesh.NativeMethodInfoPtr_set_colors_Public_set_Void_Il2CppStructArray_1_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664387);
			Mesh.NativeMethodInfoPtr_get_colors32_Public_get_Il2CppStructArray_1_Color32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664388);
			Mesh.NativeMethodInfoPtr_set_colors32_Public_set_Void_Il2CppStructArray_1_Color32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664389);
			Mesh.NativeMethodInfoPtr_SetVertices_Public_Void_List_1_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664390);
			Mesh.NativeMethodInfoPtr_SetVertices_Public_Void_List_1_Vector3_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664391);
			Mesh.NativeMethodInfoPtr_SetVertices_Public_Void_List_1_Vector3_Int32_Int32_MeshUpdateFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664392);
			Mesh.NativeMethodInfoPtr_SetNormals_Public_Void_List_1_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664393);
			Mesh.NativeMethodInfoPtr_SetNormals_Public_Void_List_1_Vector3_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664394);
			Mesh.NativeMethodInfoPtr_SetNormals_Public_Void_List_1_Vector3_Int32_Int32_MeshUpdateFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664395);
			Mesh.NativeMethodInfoPtr_SetTangents_Public_Void_List_1_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664396);
			Mesh.NativeMethodInfoPtr_SetTangents_Public_Void_List_1_Vector4_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664397);
			Mesh.NativeMethodInfoPtr_SetTangents_Public_Void_List_1_Vector4_Int32_Int32_MeshUpdateFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664398);
			Mesh.NativeMethodInfoPtr_SetColors_Public_Void_List_1_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664399);
			Mesh.NativeMethodInfoPtr_SetColors_Public_Void_List_1_Color_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664400);
			Mesh.NativeMethodInfoPtr_SetColors_Public_Void_List_1_Color_Int32_Int32_MeshUpdateFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664401);
			Mesh.NativeMethodInfoPtr_SetColors_Public_Void_List_1_Color32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664402);
			Mesh.NativeMethodInfoPtr_SetColors_Public_Void_List_1_Color32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664403);
			Mesh.NativeMethodInfoPtr_SetColors_Public_Void_List_1_Color32_Int32_Int32_MeshUpdateFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664404);
			Mesh.NativeMethodInfoPtr_SetUvsImpl_Private_Void_Int32_Int32_List_1_T_Int32_Int32_MeshUpdateFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664405);
			Mesh.NativeMethodInfoPtr_SetUVs_Public_Void_Int32_List_1_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664406);
			Mesh.NativeMethodInfoPtr_SetUVs_Public_Void_Int32_List_1_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664407);
			Mesh.NativeMethodInfoPtr_SetUVs_Public_Void_Int32_List_1_Vector2_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664408);
			Mesh.NativeMethodInfoPtr_SetUVs_Public_Void_Int32_List_1_Vector2_Int32_Int32_MeshUpdateFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664409);
			Mesh.NativeMethodInfoPtr_SetUVs_Public_Void_Int32_List_1_Vector4_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664410);
			Mesh.NativeMethodInfoPtr_SetUVs_Public_Void_Int32_List_1_Vector4_Int32_Int32_MeshUpdateFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664411);
			Mesh.NativeMethodInfoPtr_GetUVsImpl_Private_Void_Int32_List_1_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664412);
			Mesh.NativeMethodInfoPtr_GetUVs_Public_Void_Int32_List_1_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664413);
			Mesh.NativeMethodInfoPtr_SetVertexBufferParams_Public_Void_Int32_Il2CppStructArray_1_VertexAttributeDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664414);
			Mesh.NativeMethodInfoPtr_SetVertexBufferData_Public_Void_NativeArray_1_T_Int32_Int32_Int32_Int32_MeshUpdateFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664415);
			Mesh.NativeMethodInfoPtr_GetVertexBuffer_Public_GraphicsBuffer_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664416);
			Mesh.NativeMethodInfoPtr_GetIndexBuffer_Public_GraphicsBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664417);
			Mesh.NativeMethodInfoPtr_PrintErrorCantAccessIndices_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664418);
			Mesh.NativeMethodInfoPtr_CheckCanAccessSubmesh_Private_Boolean_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664419);
			Mesh.NativeMethodInfoPtr_CheckCanAccessSubmeshTriangles_Private_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664420);
			Mesh.NativeMethodInfoPtr_CheckCanAccessSubmeshIndices_Private_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664421);
			Mesh.NativeMethodInfoPtr_get_triangles_Public_get_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664422);
			Mesh.NativeMethodInfoPtr_set_triangles_Public_set_Void_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664423);
			Mesh.NativeMethodInfoPtr_GetIndices_Public_Il2CppStructArray_1_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664424);
			Mesh.NativeMethodInfoPtr_GetIndices_Public_Il2CppStructArray_1_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664425);
			Mesh.NativeMethodInfoPtr_GetIndexCount_Public_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664426);
			Mesh.NativeMethodInfoPtr_CheckIndicesArrayRange_Private_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664427);
			Mesh.NativeMethodInfoPtr_SetTrianglesImpl_Private_Void_Int32_IndexFormat_Array_Int32_Int32_Int32_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664428);
			Mesh.NativeMethodInfoPtr_SetTriangles_Public_Void_List_1_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664429);
			Mesh.NativeMethodInfoPtr_SetTriangles_Public_Void_List_1_Int32_Int32_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664430);
			Mesh.NativeMethodInfoPtr_SetTriangles_Public_Void_List_1_Int32_Int32_Int32_Int32_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664431);
			Mesh.NativeMethodInfoPtr_SetIndices_Public_Void_Il2CppStructArray_1_Int32_MeshTopology_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664432);
			Mesh.NativeMethodInfoPtr_SetIndices_Public_Void_Il2CppStructArray_1_Int32_MeshTopology_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664433);
			Mesh.NativeMethodInfoPtr_SetIndices_Public_Void_Il2CppStructArray_1_Int32_MeshTopology_Int32_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664434);
			Mesh.NativeMethodInfoPtr_SetIndices_Public_Void_Il2CppStructArray_1_Int32_Int32_Int32_MeshTopology_Int32_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664435);
			Mesh.NativeMethodInfoPtr_SetIndices_Public_Void_Il2CppStructArray_1_UInt16_MeshTopology_Int32_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664436);
			Mesh.NativeMethodInfoPtr_SetIndices_Public_Void_Il2CppStructArray_1_UInt16_Int32_Int32_MeshTopology_Int32_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664437);
			Mesh.NativeMethodInfoPtr_SetIndices_Public_Void_NativeArray_1_T_MeshTopology_Int32_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664438);
			Mesh.NativeMethodInfoPtr_SetIndices_Public_Void_NativeArray_1_T_Int32_Int32_MeshTopology_Int32_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664439);
			Mesh.NativeMethodInfoPtr_SetIndices_Public_Void_List_1_Int32_MeshTopology_Int32_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664440);
			Mesh.NativeMethodInfoPtr_SetIndices_Public_Void_List_1_Int32_Int32_Int32_MeshTopology_Int32_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664441);
			Mesh.NativeMethodInfoPtr_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664442);
			Mesh.NativeMethodInfoPtr_RecalculateBounds_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664443);
			Mesh.NativeMethodInfoPtr_RecalculateNormals_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664444);
			Mesh.NativeMethodInfoPtr_RecalculateBounds_Public_Void_MeshUpdateFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664445);
			Mesh.NativeMethodInfoPtr_RecalculateNormals_Public_Void_MeshUpdateFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664446);
			Mesh.NativeMethodInfoPtr_MarkDynamic_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664447);
			Mesh.NativeMethodInfoPtr_UploadMeshData_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664448);
			Mesh.NativeMethodInfoPtr_Optimize_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664449);
			Mesh.NativeMethodInfoPtr_CombineMeshes_Public_Void_Il2CppStructArray_1_CombineInstance_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664450);
			Mesh.NativeMethodInfoPtr_GetSubMesh_Injected_Private_Void_Int32_byref_SubMeshDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664451);
			Mesh.NativeMethodInfoPtr_get_bounds_Injected_Private_Void_byref_Bounds_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664452);
			Mesh.NativeMethodInfoPtr_set_bounds_Injected_Private_Void_byref_Bounds_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100664453);
			Mesh.FromInstanceIDDelegateField = IL2CPP.ResolveICall<Mesh.FromInstanceIDDelegate>("UnityEngine.Mesh::FromInstanceID");
			Mesh.get_indexFormatDelegateField = IL2CPP.ResolveICall<Mesh.get_indexFormatDelegate>("UnityEngine.Mesh::get_indexFormat");
			Mesh.GetTotalIndexCountDelegateField = IL2CPP.ResolveICall<Mesh.GetTotalIndexCountDelegate>("UnityEngine.Mesh::GetTotalIndexCount");
			Mesh.SetIndexBufferParamsDelegateField = IL2CPP.ResolveICall<Mesh.SetIndexBufferParamsDelegate>("UnityEngine.Mesh::SetIndexBufferParams");
			Mesh.InternalSetIndexBufferDataDelegateField = IL2CPP.ResolveICall<Mesh.InternalSetIndexBufferDataDelegate>("UnityEngine.Mesh::InternalSetIndexBufferData");
			Mesh.InternalSetIndexBufferDataFromArrayDelegateField = IL2CPP.ResolveICall<Mesh.InternalSetIndexBufferDataFromArrayDelegate>("UnityEngine.Mesh::InternalSetIndexBufferDataFromArray");
			Mesh.SetVertexBufferParamsFromPtrDelegateField = IL2CPP.ResolveICall<Mesh.SetVertexBufferParamsFromPtrDelegate>("UnityEngine.Mesh::SetVertexBufferParamsFromPtr");
			Mesh.InternalSetVertexBufferDataFromArrayDelegateField = IL2CPP.ResolveICall<Mesh.InternalSetVertexBufferDataFromArrayDelegate>("UnityEngine.Mesh::InternalSetVertexBufferDataFromArray");
			Mesh.GetVertexAttributesAllocDelegateField = IL2CPP.ResolveICall<Mesh.GetVertexAttributesAllocDelegate>("UnityEngine.Mesh::GetVertexAttributesAlloc");
			Mesh.GetVertexAttributesArrayDelegateField = IL2CPP.ResolveICall<Mesh.GetVertexAttributesArrayDelegate>("UnityEngine.Mesh::GetVertexAttributesArray");
			Mesh.GetVertexAttributesListDelegateField = IL2CPP.ResolveICall<Mesh.GetVertexAttributesListDelegate>("UnityEngine.Mesh::GetVertexAttributesList");
			Mesh.GetVertexAttributeCountImplDelegateField = IL2CPP.ResolveICall<Mesh.GetVertexAttributeCountImplDelegate>("UnityEngine.Mesh::GetVertexAttributeCountImpl");
			Mesh.GetIndexStartImplDelegateField = IL2CPP.ResolveICall<Mesh.GetIndexStartImplDelegate>("UnityEngine.Mesh::GetIndexStartImpl");
			Mesh.GetTrianglesCountImplDelegateField = IL2CPP.ResolveICall<Mesh.GetTrianglesCountImplDelegate>("UnityEngine.Mesh::GetTrianglesCountImpl");
			Mesh.GetBaseVertexImplDelegateField = IL2CPP.ResolveICall<Mesh.GetBaseVertexImplDelegate>("UnityEngine.Mesh::GetBaseVertexImpl");
			Mesh.GetTrianglesNonAllocImplDelegateField = IL2CPP.ResolveICall<Mesh.GetTrianglesNonAllocImplDelegate>("UnityEngine.Mesh::GetTrianglesNonAllocImpl");
			Mesh.GetTrianglesNonAllocImpl16DelegateField = IL2CPP.ResolveICall<Mesh.GetTrianglesNonAllocImpl16Delegate>("UnityEngine.Mesh::GetTrianglesNonAllocImpl16");
			Mesh.GetIndicesNonAllocImplDelegateField = IL2CPP.ResolveICall<Mesh.GetIndicesNonAllocImplDelegate>("UnityEngine.Mesh::GetIndicesNonAllocImpl");
			Mesh.GetIndicesNonAllocImpl16DelegateField = IL2CPP.ResolveICall<Mesh.GetIndicesNonAllocImpl16Delegate>("UnityEngine.Mesh::GetIndicesNonAllocImpl16");
			Mesh.GetVertexAttributeDimensionDelegateField = IL2CPP.ResolveICall<Mesh.GetVertexAttributeDimensionDelegate>("UnityEngine.Mesh::GetVertexAttributeDimension");
			Mesh.SetNativeArrayForChannelImplDelegateField = IL2CPP.ResolveICall<Mesh.SetNativeArrayForChannelImplDelegate>("UnityEngine.Mesh::SetNativeArrayForChannelImpl");
			Mesh.get_vertexBufferCountDelegateField = IL2CPP.ResolveICall<Mesh.get_vertexBufferCountDelegate>("UnityEngine.Mesh::get_vertexBufferCount");
			Mesh.GetVertexBufferStrideDelegateField = IL2CPP.ResolveICall<Mesh.GetVertexBufferStrideDelegate>("UnityEngine.Mesh::GetVertexBufferStride");
			Mesh.GetNativeVertexBufferPtrDelegateField = IL2CPP.ResolveICall<Mesh.GetNativeVertexBufferPtrDelegate>("UnityEngine.Mesh::GetNativeVertexBufferPtr");
			Mesh.GetNativeIndexBufferPtrDelegateField = IL2CPP.ResolveICall<Mesh.GetNativeIndexBufferPtrDelegate>("UnityEngine.Mesh::GetNativeIndexBufferPtr");
			Mesh.get_blendShapeCountDelegateField = IL2CPP.ResolveICall<Mesh.get_blendShapeCountDelegate>("UnityEngine.Mesh::get_blendShapeCount");
			Mesh.ClearBlendShapesDelegateField = IL2CPP.ResolveICall<Mesh.ClearBlendShapesDelegate>("UnityEngine.Mesh::ClearBlendShapes");
			Mesh.GetBlendShapeNameDelegateField = IL2CPP.ResolveICall<Mesh.GetBlendShapeNameDelegate>("UnityEngine.Mesh::GetBlendShapeName");
			Mesh.GetBlendShapeIndexDelegateField = IL2CPP.ResolveICall<Mesh.GetBlendShapeIndexDelegate>("UnityEngine.Mesh::GetBlendShapeIndex");
			Mesh.GetBlendShapeFrameCountDelegateField = IL2CPP.ResolveICall<Mesh.GetBlendShapeFrameCountDelegate>("UnityEngine.Mesh::GetBlendShapeFrameCount");
			Mesh.GetBlendShapeFrameWeightDelegateField = IL2CPP.ResolveICall<Mesh.GetBlendShapeFrameWeightDelegate>("UnityEngine.Mesh::GetBlendShapeFrameWeight");
			Mesh.GetBlendShapeFrameVerticesDelegateField = IL2CPP.ResolveICall<Mesh.GetBlendShapeFrameVerticesDelegate>("UnityEngine.Mesh::GetBlendShapeFrameVertices");
			Mesh.AddBlendShapeFrameDelegateField = IL2CPP.ResolveICall<Mesh.AddBlendShapeFrameDelegate>("UnityEngine.Mesh::AddBlendShapeFrame");
			Mesh.HasBoneWeightsDelegateField = IL2CPP.ResolveICall<Mesh.HasBoneWeightsDelegate>("UnityEngine.Mesh::HasBoneWeights");
			Mesh.GetBoneWeightsImplDelegateField = IL2CPP.ResolveICall<Mesh.GetBoneWeightsImplDelegate>("UnityEngine.Mesh::GetBoneWeightsImpl");
			Mesh.SetBoneWeightsImplDelegateField = IL2CPP.ResolveICall<Mesh.SetBoneWeightsImplDelegate>("UnityEngine.Mesh::SetBoneWeightsImpl");
			Mesh.InternalSetBoneWeightsDelegateField = IL2CPP.ResolveICall<Mesh.InternalSetBoneWeightsDelegate>("UnityEngine.Mesh::InternalSetBoneWeights");
			Mesh.GetAllBoneWeightsArraySizeDelegateField = IL2CPP.ResolveICall<Mesh.GetAllBoneWeightsArraySizeDelegate>("UnityEngine.Mesh::GetAllBoneWeightsArraySize");
			Mesh.GetAllBoneWeightsArrayDelegateField = IL2CPP.ResolveICall<Mesh.GetAllBoneWeightsArrayDelegate>("UnityEngine.Mesh::GetAllBoneWeightsArray");
			Mesh.GetBonesPerVertexArrayDelegateField = IL2CPP.ResolveICall<Mesh.GetBonesPerVertexArrayDelegate>("UnityEngine.Mesh::GetBonesPerVertexArray");
			Mesh.GetBindposeCountDelegateField = IL2CPP.ResolveICall<Mesh.GetBindposeCountDelegate>("UnityEngine.Mesh::GetBindposeCount");
			Mesh.get_bindposesDelegateField = IL2CPP.ResolveICall<Mesh.get_bindposesDelegate>("UnityEngine.Mesh::get_bindposes");
			Mesh.set_bindposesDelegateField = IL2CPP.ResolveICall<Mesh.set_bindposesDelegate>("UnityEngine.Mesh::set_bindposes");
			Mesh.GetBoneWeightsNonAllocImplDelegateField = IL2CPP.ResolveICall<Mesh.GetBoneWeightsNonAllocImplDelegate>("UnityEngine.Mesh::GetBoneWeightsNonAllocImpl");
			Mesh.GetBindposesNonAllocImplDelegateField = IL2CPP.ResolveICall<Mesh.GetBindposesNonAllocImplDelegate>("UnityEngine.Mesh::GetBindposesNonAllocImpl");
			Mesh.get_isReadableDelegateField = IL2CPP.ResolveICall<Mesh.get_isReadableDelegate>("UnityEngine.Mesh::get_isReadable");
			Mesh.set_subMeshCountDelegateField = IL2CPP.ResolveICall<Mesh.set_subMeshCountDelegate>("UnityEngine.Mesh::set_subMeshCount");
			Mesh.SetAllSubMeshesAtOnceFromArrayDelegateField = IL2CPP.ResolveICall<Mesh.SetAllSubMeshesAtOnceFromArrayDelegate>("UnityEngine.Mesh::SetAllSubMeshesAtOnceFromArray");
			Mesh.SetAllSubMeshesAtOnceFromNativeArrayDelegateField = IL2CPP.ResolveICall<Mesh.SetAllSubMeshesAtOnceFromNativeArrayDelegate>("UnityEngine.Mesh::SetAllSubMeshesAtOnceFromNativeArray");
			Mesh.RecalculateTangentsImplDelegateField = IL2CPP.ResolveICall<Mesh.RecalculateTangentsImplDelegate>("UnityEngine.Mesh::RecalculateTangentsImpl");
			Mesh.MarkModifiedDelegateField = IL2CPP.ResolveICall<Mesh.MarkModifiedDelegate>("UnityEngine.Mesh::MarkModified");
			Mesh.GetTopologyImplDelegateField = IL2CPP.ResolveICall<Mesh.GetTopologyImplDelegate>("UnityEngine.Mesh::GetTopologyImpl");
			Mesh.RecalculateUVDistributionMetricImplDelegateField = IL2CPP.ResolveICall<Mesh.RecalculateUVDistributionMetricImplDelegate>("UnityEngine.Mesh::RecalculateUVDistributionMetricImpl");
			Mesh.RecalculateUVDistributionMetricsImplDelegateField = IL2CPP.ResolveICall<Mesh.RecalculateUVDistributionMetricsImplDelegate>("UnityEngine.Mesh::RecalculateUVDistributionMetricsImpl");
			Mesh.GetUVDistributionMetricDelegateField = IL2CPP.ResolveICall<Mesh.GetUVDistributionMetricDelegate>("UnityEngine.Mesh::GetUVDistributionMetric");
			Mesh.OptimizeIndexBuffersImplDelegateField = IL2CPP.ResolveICall<Mesh.OptimizeIndexBuffersImplDelegate>("UnityEngine.Mesh::OptimizeIndexBuffersImpl");
			Mesh.OptimizeReorderVertexBufferImplDelegateField = IL2CPP.ResolveICall<Mesh.OptimizeReorderVertexBufferImplDelegate>("UnityEngine.Mesh::OptimizeReorderVertexBufferImpl");
			Mesh.GetVertexAttribute_InjectedDelegateField = IL2CPP.ResolveICall<Mesh.GetVertexAttribute_InjectedDelegate>("UnityEngine.Mesh::GetVertexAttribute_Injected");
			Mesh.SetSubMesh_InjectedDelegateField = IL2CPP.ResolveICall<Mesh.SetSubMesh_InjectedDelegate>("UnityEngine.Mesh::SetSubMesh_Injected");
		}

		// Token: 0x0600131E RID: 4894 RVA: 0x0001B9E9 File Offset: 0x00019BE9
		public Mesh(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600131F RID: 4895 RVA: 0x00036334 File Offset: 0x00034534
		public static Mesh FromInstanceID(int id)
		{
			IntPtr intPtr = Mesh.FromInstanceIDDelegateField(id);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr2) : null;
		}

		// Token: 0x06001321 RID: 4897 RVA: 0x00036379 File Offset: 0x00034579
		public uint GetTotalIndexCount()
		{
			return Mesh.GetTotalIndexCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06001322 RID: 4898 RVA: 0x0003638B File Offset: 0x0003458B
		public void SetIndexBufferParams(int indexCount, UnityEngine.Rendering.IndexFormat format)
		{
			Mesh.SetIndexBufferParamsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), indexCount, format);
		}

		// Token: 0x06001323 RID: 4899 RVA: 0x000363A5 File Offset: 0x000345A5
		public void InternalSetIndexBufferData(IntPtr data, int dataStart, int meshBufferStart, int count, int elemSize, UnityEngine.Rendering.MeshUpdateFlags flags)
		{
			Mesh.InternalSetIndexBufferDataDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), data, dataStart, meshBufferStart, count, elemSize, flags);
		}

		// Token: 0x06001324 RID: 4900 RVA: 0x000363CF File Offset: 0x000345CF
		public void InternalSetIndexBufferDataFromArray(Array data, int dataStart, int meshBufferStart, int count, int elemSize, UnityEngine.Rendering.MeshUpdateFlags flags)
		{
			Mesh.InternalSetIndexBufferDataFromArrayDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(data), dataStart, meshBufferStart, count, elemSize, flags);
		}

		// Token: 0x06001325 RID: 4901 RVA: 0x000363FE File Offset: 0x000345FE
		public void SetVertexBufferParamsFromPtr(int vertexCount, IntPtr attributesPtr, int attributesCount)
		{
			Mesh.SetVertexBufferParamsFromPtrDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), vertexCount, attributesPtr, attributesCount);
		}

		// Token: 0x06001326 RID: 4902 RVA: 0x0003641C File Offset: 0x0003461C
		public void InternalSetVertexBufferDataFromArray(int stream, Array data, int dataStart, int meshBufferStart, int count, int elemSize, UnityEngine.Rendering.MeshUpdateFlags flags)
		{
			Mesh.InternalSetVertexBufferDataFromArrayDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), stream, IL2CPP.Il2CppObjectBaseToPtr(data), dataStart, meshBufferStart, count, elemSize, flags);
		}

		// Token: 0x06001327 RID: 4903 RVA: 0x0003645C File Offset: 0x0003465C
		public Array GetVertexAttributesAlloc()
		{
			IntPtr intPtr = Mesh.GetVertexAttributesAllocDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Array>(intPtr2) : null;
		}

		// Token: 0x06001328 RID: 4904 RVA: 0x00036491 File Offset: 0x00034691
		public int GetVertexAttributesArray(Il2CppStructArray<UnityEngine.Rendering.VertexAttributeDescriptor> attributes)
		{
			return Mesh.GetVertexAttributesArrayDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(attributes));
		}

		// Token: 0x06001329 RID: 4905 RVA: 0x000364AC File Offset: 0x000346AC
		public int GetVertexAttributesList(List<UnityEngine.Rendering.VertexAttributeDescriptor> attributes)
		{
			return Mesh.GetVertexAttributesListDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(attributes));
		}

		// Token: 0x0600132A RID: 4906 RVA: 0x000364C7 File Offset: 0x000346C7
		public int GetVertexAttributeCountImpl()
		{
			return Mesh.GetVertexAttributeCountImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x0600132B RID: 4907 RVA: 0x000364DC File Offset: 0x000346DC
		public UnityEngine.Rendering.VertexAttributeDescriptor GetVertexAttribute(int index)
		{
			UnityEngine.Rendering.VertexAttributeDescriptor vertexAttributeDescriptor;
			this.GetVertexAttribute_Injected(index, out vertexAttributeDescriptor);
			return vertexAttributeDescriptor;
		}

		// Token: 0x0600132C RID: 4908 RVA: 0x000364F3 File Offset: 0x000346F3
		public uint GetIndexStartImpl(int submesh)
		{
			return Mesh.GetIndexStartImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), submesh);
		}

		// Token: 0x0600132D RID: 4909 RVA: 0x00036509 File Offset: 0x00034709
		public uint GetTrianglesCountImpl(int submesh)
		{
			return Mesh.GetTrianglesCountImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), submesh);
		}

		// Token: 0x0600132E RID: 4910 RVA: 0x0003651F File Offset: 0x0003471F
		public uint GetBaseVertexImpl(int submesh)
		{
			return Mesh.GetBaseVertexImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), submesh);
		}

		// Token: 0x0600132F RID: 4911 RVA: 0x00036535 File Offset: 0x00034735
		public void GetTrianglesNonAllocImpl([Out] Il2CppStructArray<int> values, int submesh, bool applyBaseVertex)
		{
			Mesh.GetTrianglesNonAllocImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(values), submesh, applyBaseVertex);
		}

		// Token: 0x06001330 RID: 4912 RVA: 0x00036558 File Offset: 0x00034758
		public void GetTrianglesNonAllocImpl16([Out] Il2CppStructArray<ushort> values, int submesh, bool applyBaseVertex)
		{
			Mesh.GetTrianglesNonAllocImpl16DelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(values), submesh, applyBaseVertex);
		}

		// Token: 0x06001331 RID: 4913 RVA: 0x0003657B File Offset: 0x0003477B
		public void GetIndicesNonAllocImpl([Out] Il2CppStructArray<int> values, int submesh, bool applyBaseVertex)
		{
			Mesh.GetIndicesNonAllocImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(values), submesh, applyBaseVertex);
		}

		// Token: 0x06001332 RID: 4914 RVA: 0x0003659E File Offset: 0x0003479E
		public void GetIndicesNonAllocImpl16([Out] Il2CppStructArray<ushort> values, int submesh, bool applyBaseVertex)
		{
			Mesh.GetIndicesNonAllocImpl16DelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(values), submesh, applyBaseVertex);
		}

		// Token: 0x06001333 RID: 4915 RVA: 0x000365C1 File Offset: 0x000347C1
		public int GetVertexAttributeDimension(UnityEngine.Rendering.VertexAttribute attr)
		{
			return Mesh.GetVertexAttributeDimensionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), attr);
		}

		// Token: 0x06001334 RID: 4916 RVA: 0x000365D8 File Offset: 0x000347D8
		public void SetNativeArrayForChannelImpl(UnityEngine.Rendering.VertexAttribute channel, UnityEngine.Rendering.VertexAttributeFormat format, int dim, IntPtr values, int arraySize, int valuesStart, int valuesCount, UnityEngine.Rendering.MeshUpdateFlags flags)
		{
			Mesh.SetNativeArrayForChannelImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), channel, format, dim, values, arraySize, valuesStart, valuesCount, flags);
		}

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x06001335 RID: 4917 RVA: 0x00036615 File Offset: 0x00034815
		public int vertexBufferCount
		{
			get
			{
				return Mesh.get_vertexBufferCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x06001336 RID: 4918 RVA: 0x00036627 File Offset: 0x00034827
		public int GetVertexBufferStride(int stream)
		{
			return Mesh.GetVertexBufferStrideDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), stream);
		}

		// Token: 0x06001337 RID: 4919 RVA: 0x0003663D File Offset: 0x0003483D
		public IntPtr GetNativeVertexBufferPtr(int index)
		{
			return Mesh.GetNativeVertexBufferPtrDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), index);
		}

		// Token: 0x06001338 RID: 4920 RVA: 0x00036653 File Offset: 0x00034853
		public IntPtr GetNativeIndexBufferPtr()
		{
			return Mesh.GetNativeIndexBufferPtrDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x06001339 RID: 4921 RVA: 0x00036665 File Offset: 0x00034865
		public int blendShapeCount
		{
			get
			{
				return Mesh.get_blendShapeCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x0600133A RID: 4922 RVA: 0x00036677 File Offset: 0x00034877
		public void ClearBlendShapes()
		{
			Mesh.ClearBlendShapesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x0600133B RID: 4923 RVA: 0x0003668C File Offset: 0x0003488C
		public string GetBlendShapeName(int shapeIndex)
		{
			IntPtr intPtr = Mesh.GetBlendShapeNameDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), shapeIndex);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600133C RID: 4924 RVA: 0x000366BA File Offset: 0x000348BA
		public int GetBlendShapeIndex(string blendShapeName)
		{
			return Mesh.GetBlendShapeIndexDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(blendShapeName));
		}

		// Token: 0x0600133D RID: 4925 RVA: 0x000366D5 File Offset: 0x000348D5
		public int GetBlendShapeFrameCount(int shapeIndex)
		{
			return Mesh.GetBlendShapeFrameCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), shapeIndex);
		}

		// Token: 0x0600133E RID: 4926 RVA: 0x000366EB File Offset: 0x000348EB
		public float GetBlendShapeFrameWeight(int shapeIndex, int frameIndex)
		{
			return Mesh.GetBlendShapeFrameWeightDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), shapeIndex, frameIndex);
		}

		// Token: 0x0600133F RID: 4927 RVA: 0x00036705 File Offset: 0x00034905
		public void GetBlendShapeFrameVertices(int shapeIndex, int frameIndex, Il2CppStructArray<Vector3> deltaVertices, Il2CppStructArray<Vector3> deltaNormals, Il2CppStructArray<Vector3> deltaTangents)
		{
			Mesh.GetBlendShapeFrameVerticesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), shapeIndex, frameIndex, IL2CPP.Il2CppObjectBaseToPtr(deltaVertices), IL2CPP.Il2CppObjectBaseToPtr(deltaNormals), IL2CPP.Il2CppObjectBaseToPtr(deltaTangents));
		}

		// Token: 0x06001340 RID: 4928 RVA: 0x0003673A File Offset: 0x0003493A
		public void AddBlendShapeFrame(string shapeName, float frameWeight, Il2CppStructArray<Vector3> deltaVertices, Il2CppStructArray<Vector3> deltaNormals, Il2CppStructArray<Vector3> deltaTangents)
		{
			Mesh.AddBlendShapeFrameDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(shapeName), frameWeight, IL2CPP.Il2CppObjectBaseToPtr(deltaVertices), IL2CPP.Il2CppObjectBaseToPtr(deltaNormals), IL2CPP.Il2CppObjectBaseToPtr(deltaTangents));
		}

		// Token: 0x06001341 RID: 4929 RVA: 0x00036774 File Offset: 0x00034974
		public bool HasBoneWeights()
		{
			return Mesh.HasBoneWeightsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06001342 RID: 4930 RVA: 0x00036788 File Offset: 0x00034988
		public Il2CppStructArray<BoneWeight> GetBoneWeightsImpl()
		{
			IntPtr intPtr = Mesh.GetBoneWeightsImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<BoneWeight>>(intPtr2) : null;
		}

		// Token: 0x06001343 RID: 4931 RVA: 0x000367BD File Offset: 0x000349BD
		public void SetBoneWeightsImpl(Il2CppStructArray<BoneWeight> weights)
		{
			Mesh.SetBoneWeightsImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(weights));
		}

		// Token: 0x06001344 RID: 4932 RVA: 0x0000386C File Offset: 0x00001A6C
		public void SetBoneWeights(Unity.Collections.NativeArray<byte> bonesPerVertex, Unity.Collections.NativeArray<BoneWeight1> weights)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06001345 RID: 4933 RVA: 0x000367D8 File Offset: 0x000349D8
		public void InternalSetBoneWeights(IntPtr bonesPerVertex, int bonesPerVertexSize, IntPtr weights, int weightsSize)
		{
			Mesh.InternalSetBoneWeightsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), bonesPerVertex, bonesPerVertexSize, weights, weightsSize);
		}

		// Token: 0x06001346 RID: 4934 RVA: 0x0000386C File Offset: 0x00001A6C
		public Unity.Collections.NativeArray<BoneWeight1> GetAllBoneWeights()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06001347 RID: 4935 RVA: 0x0000386C File Offset: 0x00001A6C
		public Unity.Collections.NativeArray<byte> GetBonesPerVertex()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06001348 RID: 4936 RVA: 0x000367FA File Offset: 0x000349FA
		public int GetAllBoneWeightsArraySize()
		{
			return Mesh.GetAllBoneWeightsArraySizeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06001349 RID: 4937 RVA: 0x0003680C File Offset: 0x00034A0C
		public IntPtr GetAllBoneWeightsArray()
		{
			return Mesh.GetAllBoneWeightsArrayDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x0600134A RID: 4938 RVA: 0x0003681E File Offset: 0x00034A1E
		public IntPtr GetBonesPerVertexArray()
		{
			return Mesh.GetBonesPerVertexArrayDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x0600134B RID: 4939 RVA: 0x00036830 File Offset: 0x00034A30
		public int GetBindposeCount()
		{
			return Mesh.GetBindposeCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x0600134C RID: 4940 RVA: 0x00036844 File Offset: 0x00034A44
		// (set) Token: 0x0600134D RID: 4941 RVA: 0x00036879 File Offset: 0x00034A79
		public Il2CppStructArray<Matrix4x4> bindposes
		{
			get
			{
				IntPtr intPtr = Mesh.get_bindposesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Matrix4x4>>(intPtr2) : null;
			}
			set
			{
				Mesh.set_bindposesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0600134E RID: 4942 RVA: 0x00036894 File Offset: 0x00034A94
		public void GetBoneWeightsNonAllocImpl([Out] Il2CppStructArray<BoneWeight> values)
		{
			Mesh.GetBoneWeightsNonAllocImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(values));
		}

		// Token: 0x0600134F RID: 4943 RVA: 0x000368AF File Offset: 0x00034AAF
		public void GetBindposesNonAllocImpl([Out] Il2CppStructArray<Matrix4x4> values)
		{
			Mesh.GetBindposesNonAllocImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(values));
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06001350 RID: 4944 RVA: 0x000368CA File Offset: 0x00034ACA
		public bool isReadable
		{
			get
			{
				return Mesh.get_isReadableDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x06001352 RID: 4946 RVA: 0x000368F2 File Offset: 0x00034AF2
		public void SetSubMesh(int index, UnityEngine.Rendering.SubMeshDescriptor desc, [Optional] UnityEngine.Rendering.MeshUpdateFlags flags)
		{
			this.SetSubMesh_Injected(index, ref desc, flags);
		}

		// Token: 0x06001353 RID: 4947 RVA: 0x000368FE File Offset: 0x00034AFE
		public void SetAllSubMeshesAtOnceFromArray(Il2CppStructArray<UnityEngine.Rendering.SubMeshDescriptor> desc, int start, int count, [Optional] UnityEngine.Rendering.MeshUpdateFlags flags)
		{
			Mesh.SetAllSubMeshesAtOnceFromArrayDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(desc), start, count, flags);
		}

		// Token: 0x06001354 RID: 4948 RVA: 0x00036925 File Offset: 0x00034B25
		public void SetAllSubMeshesAtOnceFromNativeArray(IntPtr desc, int start, int count, [Optional] UnityEngine.Rendering.MeshUpdateFlags flags)
		{
			Mesh.SetAllSubMeshesAtOnceFromNativeArrayDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), desc, start, count, flags);
		}

		// Token: 0x06001355 RID: 4949 RVA: 0x00036947 File Offset: 0x00034B47
		public void RecalculateTangentsImpl(UnityEngine.Rendering.MeshUpdateFlags flags)
		{
			Mesh.RecalculateTangentsImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), flags);
		}

		// Token: 0x06001356 RID: 4950 RVA: 0x0003695D File Offset: 0x00034B5D
		public void MarkModified()
		{
			Mesh.MarkModifiedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06001357 RID: 4951 RVA: 0x0003696F File Offset: 0x00034B6F
		public MeshTopology GetTopologyImpl(int submesh)
		{
			return Mesh.GetTopologyImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), submesh);
		}

		// Token: 0x06001358 RID: 4952 RVA: 0x00036985 File Offset: 0x00034B85
		public void RecalculateUVDistributionMetricImpl(int uvSetIndex, float uvAreaThreshold)
		{
			Mesh.RecalculateUVDistributionMetricImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), uvSetIndex, uvAreaThreshold);
		}

		// Token: 0x06001359 RID: 4953 RVA: 0x0003699F File Offset: 0x00034B9F
		public void RecalculateUVDistributionMetricsImpl(float uvAreaThreshold)
		{
			Mesh.RecalculateUVDistributionMetricsImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), uvAreaThreshold);
		}

		// Token: 0x0600135A RID: 4954 RVA: 0x000369B5 File Offset: 0x00034BB5
		public float GetUVDistributionMetric(int uvSetIndex)
		{
			return Mesh.GetUVDistributionMetricDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), uvSetIndex);
		}

		// Token: 0x0600135B RID: 4955 RVA: 0x000369CB File Offset: 0x00034BCB
		public void OptimizeIndexBuffersImpl()
		{
			Mesh.OptimizeIndexBuffersImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x0600135C RID: 4956 RVA: 0x000369DD File Offset: 0x00034BDD
		public void OptimizeReorderVertexBufferImpl()
		{
			Mesh.OptimizeReorderVertexBufferImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x0600135D RID: 4957 RVA: 0x000369F0 File Offset: 0x00034BF0
		public void SetSizedNativeArrayForChannel(UnityEngine.Rendering.VertexAttribute channel, UnityEngine.Rendering.VertexAttributeFormat format, int dim, IntPtr values, int valuesArrayLength, int valuesStart, int valuesCount, UnityEngine.Rendering.MeshUpdateFlags flags)
		{
			bool canAccess = this.canAccess;
			if (canAccess)
			{
				bool flag = valuesStart < 0;
				if (flag)
				{
					throw new ArgumentOutOfRangeException("valuesStart", valuesStart, "Mesh data array start index can't be negative.");
				}
				bool flag2 = valuesCount < 0;
				if (flag2)
				{
					throw new ArgumentOutOfRangeException("valuesCount", valuesCount, "Mesh data array length can't be negative.");
				}
				bool flag3 = valuesStart >= valuesArrayLength && valuesCount != 0;
				if (flag3)
				{
					throw new ArgumentOutOfRangeException("valuesStart", valuesStart, "Mesh data array start is outside of array size.");
				}
				bool flag4 = valuesStart + valuesCount > valuesArrayLength;
				if (flag4)
				{
					throw new ArgumentOutOfRangeException("valuesCount", valuesStart + valuesCount, "Mesh data array start+count is outside of array size.");
				}
				this.SetNativeArrayForChannelImpl(channel, format, dim, values, valuesArrayLength, valuesStart, valuesCount, flags);
			}
			else
			{
				this.PrintErrorCantAccessChannel(channel);
			}
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x0600135E RID: 4958 RVA: 0x0000386C File Offset: 0x00001A6C
		// (set) Token: 0x0600135F RID: 4959 RVA: 0x0000386C File Offset: 0x00001A6C
		public Il2CppStructArray<Vector2> uv3
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06001360 RID: 4960 RVA: 0x0000386C File Offset: 0x00001A6C
		// (set) Token: 0x06001361 RID: 4961 RVA: 0x0000386C File Offset: 0x00001A6C
		public Il2CppStructArray<Vector2> uv4
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06001362 RID: 4962 RVA: 0x0000386C File Offset: 0x00001A6C
		// (set) Token: 0x06001363 RID: 4963 RVA: 0x0000386C File Offset: 0x00001A6C
		public Il2CppStructArray<Vector2> uv5
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x06001364 RID: 4964 RVA: 0x0000386C File Offset: 0x00001A6C
		// (set) Token: 0x06001365 RID: 4965 RVA: 0x0000386C File Offset: 0x00001A6C
		public Il2CppStructArray<Vector2> uv6
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x06001366 RID: 4966 RVA: 0x0000386C File Offset: 0x00001A6C
		// (set) Token: 0x06001367 RID: 4967 RVA: 0x0000386C File Offset: 0x00001A6C
		public Il2CppStructArray<Vector2> uv7
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x06001368 RID: 4968 RVA: 0x0000386C File Offset: 0x00001A6C
		// (set) Token: 0x06001369 RID: 4969 RVA: 0x0000386C File Offset: 0x00001A6C
		public Il2CppStructArray<Vector2> uv8
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x0600136B RID: 4971 RVA: 0x0000386C File Offset: 0x00001A6C
		public void GetVertices(List<Vector3> vertices)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600136C RID: 4972 RVA: 0x00036ABD File Offset: 0x00034CBD
		public void SetVertices(Il2CppStructArray<Vector3> inVertices)
		{
			this.SetVertices(inVertices, 0, NoAllocHelpers.SafeLength(inVertices));
		}

		// Token: 0x0600136D RID: 4973 RVA: 0x00036ACF File Offset: 0x00034CCF
		public void SetVertices(Il2CppStructArray<Vector3> inVertices, int start, int length)
		{
			this.SetVertices(inVertices, start, length, UnityEngine.Rendering.MeshUpdateFlags.Default);
		}

		// Token: 0x0600136E RID: 4974 RVA: 0x00036AE0 File Offset: 0x00034CE0
		public void SetVertices(Il2CppStructArray<Vector3> inVertices, int start, int length, UnityEngine.Rendering.MeshUpdateFlags flags)
		{
			this.SetSizedArrayForChannel(UnityEngine.Rendering.VertexAttribute.Position, UnityEngine.Rendering.VertexAttributeFormat.Float32, Mesh.DefaultDimensionForChannel(UnityEngine.Rendering.VertexAttribute.Position), inVertices, NoAllocHelpers.SafeLength(inVertices), start, length, flags);
		}

		// Token: 0x0600136F RID: 4975 RVA: 0x0000386C File Offset: 0x00001A6C
		public void GetNormals(List<Vector3> normals)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06001370 RID: 4976 RVA: 0x00036B08 File Offset: 0x00034D08
		public void SetNormals(Il2CppStructArray<Vector3> inNormals)
		{
			this.SetNormals(inNormals, 0, NoAllocHelpers.SafeLength(inNormals));
		}

		// Token: 0x06001371 RID: 4977 RVA: 0x00036B1A File Offset: 0x00034D1A
		public void SetNormals(Il2CppStructArray<Vector3> inNormals, int start, int length)
		{
			this.SetNormals(inNormals, start, length, UnityEngine.Rendering.MeshUpdateFlags.Default);
		}

		// Token: 0x06001372 RID: 4978 RVA: 0x00036B28 File Offset: 0x00034D28
		public void SetNormals(Il2CppStructArray<Vector3> inNormals, int start, int length, UnityEngine.Rendering.MeshUpdateFlags flags)
		{
			this.SetSizedArrayForChannel(UnityEngine.Rendering.VertexAttribute.Normal, UnityEngine.Rendering.VertexAttributeFormat.Float32, Mesh.DefaultDimensionForChannel(UnityEngine.Rendering.VertexAttribute.Normal), inNormals, NoAllocHelpers.SafeLength(inNormals), start, length, flags);
		}

		// Token: 0x06001373 RID: 4979 RVA: 0x0000386C File Offset: 0x00001A6C
		public void GetTangents(List<Vector4> tangents)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06001374 RID: 4980 RVA: 0x00036B50 File Offset: 0x00034D50
		public void SetTangents(Il2CppStructArray<Vector4> inTangents)
		{
			this.SetTangents(inTangents, 0, NoAllocHelpers.SafeLength(inTangents));
		}

		// Token: 0x06001375 RID: 4981 RVA: 0x00036B62 File Offset: 0x00034D62
		public void SetTangents(Il2CppStructArray<Vector4> inTangents, int start, int length)
		{
			this.SetTangents(inTangents, start, length, UnityEngine.Rendering.MeshUpdateFlags.Default);
		}

		// Token: 0x06001376 RID: 4982 RVA: 0x00036B70 File Offset: 0x00034D70
		public void SetTangents(Il2CppStructArray<Vector4> inTangents, int start, int length, UnityEngine.Rendering.MeshUpdateFlags flags)
		{
			this.SetSizedArrayForChannel(UnityEngine.Rendering.VertexAttribute.Tangent, UnityEngine.Rendering.VertexAttributeFormat.Float32, Mesh.DefaultDimensionForChannel(UnityEngine.Rendering.VertexAttribute.Tangent), inTangents, NoAllocHelpers.SafeLength(inTangents), start, length, flags);
		}

		// Token: 0x06001377 RID: 4983 RVA: 0x0000386C File Offset: 0x00001A6C
		public void GetColors(List<Color> colors)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06001378 RID: 4984 RVA: 0x00036B98 File Offset: 0x00034D98
		public void SetColors(Il2CppStructArray<Color> inColors)
		{
			this.SetColors(inColors, 0, NoAllocHelpers.SafeLength(inColors));
		}

		// Token: 0x06001379 RID: 4985 RVA: 0x00036BAA File Offset: 0x00034DAA
		public void SetColors(Il2CppStructArray<Color> inColors, int start, int length)
		{
			this.SetColors(inColors, start, length, UnityEngine.Rendering.MeshUpdateFlags.Default);
		}

		// Token: 0x0600137A RID: 4986 RVA: 0x00036BB8 File Offset: 0x00034DB8
		public void SetColors(Il2CppStructArray<Color> inColors, int start, int length, UnityEngine.Rendering.MeshUpdateFlags flags)
		{
			this.SetSizedArrayForChannel(UnityEngine.Rendering.VertexAttribute.Color, UnityEngine.Rendering.VertexAttributeFormat.Float32, Mesh.DefaultDimensionForChannel(UnityEngine.Rendering.VertexAttribute.Color), inColors, NoAllocHelpers.SafeLength(inColors), start, length, flags);
		}

		// Token: 0x0600137B RID: 4987 RVA: 0x0000386C File Offset: 0x00001A6C
		public void GetColors(List<Color32> colors)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600137C RID: 4988 RVA: 0x00036BE0 File Offset: 0x00034DE0
		public void SetColors(Il2CppStructArray<Color32> inColors)
		{
			this.SetColors(inColors, 0, NoAllocHelpers.SafeLength(inColors));
		}

		// Token: 0x0600137D RID: 4989 RVA: 0x00036BF2 File Offset: 0x00034DF2
		public void SetColors(Il2CppStructArray<Color32> inColors, int start, int length)
		{
			this.SetColors(inColors, start, length, UnityEngine.Rendering.MeshUpdateFlags.Default);
		}

		// Token: 0x0600137E RID: 4990 RVA: 0x00036C00 File Offset: 0x00034E00
		public void SetColors(Il2CppStructArray<Color32> inColors, int start, int length, UnityEngine.Rendering.MeshUpdateFlags flags)
		{
			this.SetSizedArrayForChannel(UnityEngine.Rendering.VertexAttribute.Color, UnityEngine.Rendering.VertexAttributeFormat.UNorm8, 4, inColors, NoAllocHelpers.SafeLength(inColors), start, length, flags);
		}

		// Token: 0x0600137F RID: 4991 RVA: 0x0000386C File Offset: 0x00001A6C
		public void SetUVs(int channel, List<Vector3> uvs)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06001380 RID: 4992 RVA: 0x00036C23 File Offset: 0x00034E23
		public void SetUVs(int channel, List<Vector3> uvs, int start, int length)
		{
			this.SetUVs(channel, uvs, start, length, UnityEngine.Rendering.MeshUpdateFlags.Default);
		}

		// Token: 0x06001381 RID: 4993 RVA: 0x0000386C File Offset: 0x00001A6C
		public void SetUVs(int channel, List<Vector3> uvs, int start, int length, UnityEngine.Rendering.MeshUpdateFlags flags)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06001382 RID: 4994 RVA: 0x00036C34 File Offset: 0x00034E34
		public void SetUvsImpl(int uvIndex, int dim, Array uvs, int arrayStart, int arraySize, UnityEngine.Rendering.MeshUpdateFlags flags)
		{
			bool flag = uvIndex < 0 || uvIndex > 7;
			if (flag)
			{
				throw new ArgumentOutOfRangeException("uvIndex", uvIndex, "The uv index is invalid. Must be in the range 0 to 7.");
			}
			this.SetSizedArrayForChannel(Mesh.GetUVChannel(uvIndex), UnityEngine.Rendering.VertexAttributeFormat.Float32, dim, uvs, NoAllocHelpers.SafeLength(uvs), arrayStart, arraySize, flags);
		}

		// Token: 0x06001383 RID: 4995 RVA: 0x00036C83 File Offset: 0x00034E83
		public void SetUVs(int channel, Il2CppStructArray<Vector2> uvs)
		{
			this.SetUVs(channel, uvs, 0, NoAllocHelpers.SafeLength(uvs));
		}

		// Token: 0x06001384 RID: 4996 RVA: 0x00036C96 File Offset: 0x00034E96
		public void SetUVs(int channel, Il2CppStructArray<Vector3> uvs)
		{
			this.SetUVs(channel, uvs, 0, NoAllocHelpers.SafeLength(uvs));
		}

		// Token: 0x06001385 RID: 4997 RVA: 0x00036CA9 File Offset: 0x00034EA9
		public void SetUVs(int channel, Il2CppStructArray<Vector4> uvs)
		{
			this.SetUVs(channel, uvs, 0, NoAllocHelpers.SafeLength(uvs));
		}

		// Token: 0x06001386 RID: 4998 RVA: 0x00036CBC File Offset: 0x00034EBC
		public void SetUVs(int channel, Il2CppStructArray<Vector2> uvs, int start, int length)
		{
			this.SetUVs(channel, uvs, start, length, UnityEngine.Rendering.MeshUpdateFlags.Default);
		}

		// Token: 0x06001387 RID: 4999 RVA: 0x00036CCC File Offset: 0x00034ECC
		public void SetUVs(int channel, Il2CppStructArray<Vector2> uvs, int start, int length, UnityEngine.Rendering.MeshUpdateFlags flags)
		{
			this.SetUvsImpl(channel, 2, uvs, start, length, flags);
		}

		// Token: 0x06001388 RID: 5000 RVA: 0x00036CDE File Offset: 0x00034EDE
		public void SetUVs(int channel, Il2CppStructArray<Vector3> uvs, int start, int length)
		{
			this.SetUVs(channel, uvs, start, length, UnityEngine.Rendering.MeshUpdateFlags.Default);
		}

		// Token: 0x06001389 RID: 5001 RVA: 0x00036CEE File Offset: 0x00034EEE
		public void SetUVs(int channel, Il2CppStructArray<Vector3> uvs, int start, int length, UnityEngine.Rendering.MeshUpdateFlags flags)
		{
			this.SetUvsImpl(channel, 3, uvs, start, length, flags);
		}

		// Token: 0x0600138A RID: 5002 RVA: 0x00036D00 File Offset: 0x00034F00
		public void SetUVs(int channel, Il2CppStructArray<Vector4> uvs, int start, int length)
		{
			this.SetUVs(channel, uvs, start, length, UnityEngine.Rendering.MeshUpdateFlags.Default);
		}

		// Token: 0x0600138B RID: 5003 RVA: 0x00036D10 File Offset: 0x00034F10
		public void SetUVs(int channel, Il2CppStructArray<Vector4> uvs, int start, int length, UnityEngine.Rendering.MeshUpdateFlags flags)
		{
			this.SetUvsImpl(channel, 4, uvs, start, length, flags);
		}

		// Token: 0x0600138C RID: 5004 RVA: 0x0000386C File Offset: 0x00001A6C
		public void GetUVs(int channel, List<Vector2> uvs)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600138D RID: 5005 RVA: 0x0000386C File Offset: 0x00001A6C
		public void GetUVs(int channel, List<Vector3> uvs)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x0600138E RID: 5006 RVA: 0x00036D24 File Offset: 0x00034F24
		public int vertexAttributeCount
		{
			get
			{
				return this.GetVertexAttributeCountImpl();
			}
		}

		// Token: 0x0600138F RID: 5007 RVA: 0x00036D3C File Offset: 0x00034F3C
		public Il2CppStructArray<UnityEngine.Rendering.VertexAttributeDescriptor> GetVertexAttributes()
		{
			return this.GetVertexAttributesAlloc().Cast<Il2CppStructArray<UnityEngine.Rendering.VertexAttributeDescriptor>>();
		}

		// Token: 0x06001390 RID: 5008 RVA: 0x00036D5C File Offset: 0x00034F5C
		public int GetVertexAttributes(Il2CppStructArray<UnityEngine.Rendering.VertexAttributeDescriptor> attributes)
		{
			return this.GetVertexAttributesArray(attributes);
		}

		// Token: 0x06001391 RID: 5009 RVA: 0x00036D78 File Offset: 0x00034F78
		public int GetVertexAttributes(List<UnityEngine.Rendering.VertexAttributeDescriptor> attributes)
		{
			return this.GetVertexAttributesList(attributes);
		}

		// Token: 0x06001392 RID: 5010 RVA: 0x0000386C File Offset: 0x00001A6C
		public void SetVertexBufferParams(int vertexCount, Unity.Collections.NativeArray<UnityEngine.Rendering.VertexAttributeDescriptor> attributes)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06001393 RID: 5011 RVA: 0x00036D94 File Offset: 0x00034F94
		public Il2CppStructArray<int> GetTriangles(int submesh)
		{
			return this.GetTriangles(submesh, true);
		}

		// Token: 0x06001394 RID: 5012 RVA: 0x00036DB0 File Offset: 0x00034FB0
		public Il2CppStructArray<int> GetTriangles(int submesh, bool applyBaseVertex)
		{
			return this.CheckCanAccessSubmeshTriangles(submesh) ? this.GetTrianglesImpl(submesh, applyBaseVertex) : new int[0];
		}

		// Token: 0x06001395 RID: 5013 RVA: 0x00036DDB File Offset: 0x00034FDB
		public void GetTriangles(List<int> triangles, int submesh)
		{
			this.GetTriangles(triangles, submesh, true);
		}

		// Token: 0x06001396 RID: 5014 RVA: 0x0000386C File Offset: 0x00001A6C
		public void GetTriangles(List<int> triangles, int submesh, bool applyBaseVertex)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06001397 RID: 5015 RVA: 0x0000386C File Offset: 0x00001A6C
		public void GetTriangles(List<ushort> triangles, int submesh, [Optional] bool applyBaseVertex)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06001398 RID: 5016 RVA: 0x00036DE8 File Offset: 0x00034FE8
		public void GetIndices(List<int> indices, int submesh)
		{
			this.GetIndices(indices, submesh, true);
		}

		// Token: 0x06001399 RID: 5017 RVA: 0x0000386C File Offset: 0x00001A6C
		public void GetIndices(List<int> indices, int submesh, bool applyBaseVertex)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600139A RID: 5018 RVA: 0x0000386C File Offset: 0x00001A6C
		public void GetIndices(List<ushort> indices, int submesh, [Optional] bool applyBaseVertex)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600139B RID: 5019 RVA: 0x00036DF8 File Offset: 0x00034FF8
		public uint GetIndexStart(int submesh)
		{
			bool flag = submesh < 0 || submesh >= this.subMeshCount;
			if (flag)
			{
				throw new IndexOutOfRangeException("Specified sub mesh is out of range. Must be greater or equal to 0 and less than subMeshCount.");
			}
			return this.GetIndexStartImpl(submesh);
		}

		// Token: 0x0600139C RID: 5020 RVA: 0x00036E34 File Offset: 0x00035034
		public uint GetBaseVertex(int submesh)
		{
			bool flag = submesh < 0 || submesh >= this.subMeshCount;
			if (flag)
			{
				throw new IndexOutOfRangeException("Specified sub mesh is out of range. Must be greater or equal to 0 and less than subMeshCount.");
			}
			return this.GetBaseVertexImpl(submesh);
		}

		// Token: 0x0600139D RID: 5021 RVA: 0x00036E6F File Offset: 0x0003506F
		public void SetTriangles(Il2CppStructArray<int> triangles, int submesh)
		{
			this.SetTriangles(triangles, submesh, true, 0);
		}

		// Token: 0x0600139E RID: 5022 RVA: 0x00036E7D File Offset: 0x0003507D
		public void SetTriangles(Il2CppStructArray<int> triangles, int submesh, bool calculateBounds)
		{
			this.SetTriangles(triangles, submesh, calculateBounds, 0);
		}

		// Token: 0x0600139F RID: 5023 RVA: 0x00036E8B File Offset: 0x0003508B
		public void SetTriangles(Il2CppStructArray<int> triangles, int submesh, bool calculateBounds, int baseVertex)
		{
			this.SetTriangles(triangles, 0, NoAllocHelpers.SafeLength(triangles), submesh, calculateBounds, baseVertex);
		}

		// Token: 0x060013A0 RID: 5024 RVA: 0x00036EA4 File Offset: 0x000350A4
		public void SetTriangles(Il2CppStructArray<int> triangles, int trianglesStart, int trianglesLength, int submesh, [Optional] bool calculateBounds, [Optional] int baseVertex)
		{
			bool flag = this.CheckCanAccessSubmeshTriangles(submesh);
			if (flag)
			{
				this.SetTrianglesImpl(submesh, UnityEngine.Rendering.IndexFormat.UInt32, triangles, NoAllocHelpers.SafeLength(triangles), trianglesStart, trianglesLength, calculateBounds, baseVertex);
			}
		}

		// Token: 0x060013A1 RID: 5025 RVA: 0x00036ED5 File Offset: 0x000350D5
		public void SetTriangles(Il2CppStructArray<ushort> triangles, int submesh, [Optional] bool calculateBounds, [Optional] int baseVertex)
		{
			this.SetTriangles(triangles, 0, NoAllocHelpers.SafeLength(triangles), submesh, calculateBounds, baseVertex);
		}

		// Token: 0x060013A2 RID: 5026 RVA: 0x00036EEC File Offset: 0x000350EC
		public void SetTriangles(Il2CppStructArray<ushort> triangles, int trianglesStart, int trianglesLength, int submesh, [Optional] bool calculateBounds, [Optional] int baseVertex)
		{
			bool flag = this.CheckCanAccessSubmeshTriangles(submesh);
			if (flag)
			{
				this.SetTrianglesImpl(submesh, UnityEngine.Rendering.IndexFormat.UInt16, triangles, NoAllocHelpers.SafeLength(triangles), trianglesStart, trianglesLength, calculateBounds, baseVertex);
			}
		}

		// Token: 0x060013A3 RID: 5027 RVA: 0x00036F1D File Offset: 0x0003511D
		public void SetTriangles(List<int> triangles, int submesh, bool calculateBounds)
		{
			this.SetTriangles(triangles, submesh, calculateBounds, 0);
		}

		// Token: 0x060013A4 RID: 5028 RVA: 0x0000386C File Offset: 0x00001A6C
		public void SetTriangles(List<ushort> triangles, int submesh, [Optional] bool calculateBounds, [Optional] int baseVertex)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060013A5 RID: 5029 RVA: 0x0000386C File Offset: 0x00001A6C
		public void SetTriangles(List<ushort> triangles, int trianglesStart, int trianglesLength, int submesh, [Optional] bool calculateBounds, [Optional] int baseVertex)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060013A6 RID: 5030 RVA: 0x0000386C File Offset: 0x00001A6C
		public void SetIndices(List<ushort> indices, MeshTopology topology, int submesh, [Optional] bool calculateBounds, [Optional] int baseVertex)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060013A7 RID: 5031 RVA: 0x0000386C File Offset: 0x00001A6C
		public void SetIndices(List<ushort> indices, int indicesStart, int indicesLength, MeshTopology topology, int submesh, [Optional] bool calculateBounds, [Optional] int baseVertex)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060013A8 RID: 5032 RVA: 0x00036F2C File Offset: 0x0003512C
		public void SetSubMeshes(Il2CppStructArray<UnityEngine.Rendering.SubMeshDescriptor> desc, int start, int count, [Optional] UnityEngine.Rendering.MeshUpdateFlags flags)
		{
			bool flag = count > 0 && desc == null;
			if (flag)
			{
				throw new ArgumentNullException("desc", "Array of submeshes cannot be null unless count is zero.");
			}
			int num = ((desc != null) ? desc.Length : 0);
			bool flag2 = start < 0 || count < 0 || start + count > num;
			if (flag2)
			{
				throw new ArgumentOutOfRangeException(string.Format("Bad start/count arguments (start:{0} count:{1} desc.Length:{2})", start, count, num));
			}
			for (int i = start; i < start + count; i++)
			{
				MeshTopology topology = desc[i].topology;
				bool flag3 = topology < MeshTopology.Triangles || topology > MeshTopology.Points;
				if (flag3)
				{
					throw new ArgumentException("desc", string.Format("{0}-th submesh descriptor has invalid topology ({1}).", i, (int)topology));
				}
				bool flag4 = topology == (MeshTopology)1;
				if (flag4)
				{
					throw new ArgumentException("desc", string.Format("{0}-th submesh descriptor has triangles strip topology, which is no longer supported.", i));
				}
			}
			this.SetAllSubMeshesAtOnceFromArray(desc, start, count, flags);
		}

		// Token: 0x060013A9 RID: 5033 RVA: 0x00037025 File Offset: 0x00035225
		public void SetSubMeshes(Il2CppStructArray<UnityEngine.Rendering.SubMeshDescriptor> desc, [Optional] UnityEngine.Rendering.MeshUpdateFlags flags)
		{
			this.SetSubMeshes(desc, 0, (desc != null) ? desc.Length : 0, flags);
		}

		// Token: 0x060013AA RID: 5034 RVA: 0x0000386C File Offset: 0x00001A6C
		public void SetSubMeshes(List<UnityEngine.Rendering.SubMeshDescriptor> desc, int start, int count, [Optional] UnityEngine.Rendering.MeshUpdateFlags flags)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060013AB RID: 5035 RVA: 0x0000386C File Offset: 0x00001A6C
		public void SetSubMeshes(List<UnityEngine.Rendering.SubMeshDescriptor> desc, [Optional] UnityEngine.Rendering.MeshUpdateFlags flags)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060013AC RID: 5036 RVA: 0x0000386C File Offset: 0x00001A6C
		public void GetBindposes(List<Matrix4x4> bindposes)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060013AD RID: 5037 RVA: 0x0000386C File Offset: 0x00001A6C
		public void GetBoneWeights(List<BoneWeight> boneWeights)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x060013AE RID: 5038 RVA: 0x0003703C File Offset: 0x0003523C
		// (set) Token: 0x060013AF RID: 5039 RVA: 0x00037054 File Offset: 0x00035254
		public Il2CppStructArray<BoneWeight> boneWeights
		{
			get
			{
				return this.GetBoneWeightsImpl();
			}
			set
			{
				this.SetBoneWeightsImpl(value);
			}
		}

		// Token: 0x060013B0 RID: 5040 RVA: 0x0003705F File Offset: 0x0003525F
		public void Clear(bool keepVertexLayout)
		{
			this.ClearImpl(keepVertexLayout);
		}

		// Token: 0x060013B1 RID: 5041 RVA: 0x0003706A File Offset: 0x0003526A
		public void RecalculateTangents()
		{
			this.RecalculateTangents(UnityEngine.Rendering.MeshUpdateFlags.Default);
		}

		// Token: 0x060013B2 RID: 5042 RVA: 0x00037078 File Offset: 0x00035278
		public void RecalculateTangents(UnityEngine.Rendering.MeshUpdateFlags flags)
		{
			bool canAccess = this.canAccess;
			if (canAccess)
			{
				this.RecalculateTangentsImpl(flags);
			}
			else
			{
				Debug.LogError(string.Format("Not allowed to call RecalculateTangents() on mesh '{0}'", base.name));
			}
		}

		// Token: 0x060013B3 RID: 5043 RVA: 0x000370B0 File Offset: 0x000352B0
		public void RecalculateUVDistributionMetric(int uvSetIndex, [Optional] float uvAreaThreshold)
		{
			bool canAccess = this.canAccess;
			if (canAccess)
			{
				this.RecalculateUVDistributionMetricImpl(uvSetIndex, uvAreaThreshold);
			}
			else
			{
				Debug.LogError(string.Format("Not allowed to call RecalculateUVDistributionMetric() on mesh '{0}'", base.name));
			}
		}

		// Token: 0x060013B4 RID: 5044 RVA: 0x000370EC File Offset: 0x000352EC
		public void RecalculateUVDistributionMetrics([Optional] float uvAreaThreshold)
		{
			bool canAccess = this.canAccess;
			if (canAccess)
			{
				this.RecalculateUVDistributionMetricsImpl(uvAreaThreshold);
			}
			else
			{
				Debug.LogError(string.Format("Not allowed to call RecalculateUVDistributionMetrics() on mesh '{0}'", base.name));
			}
		}

		// Token: 0x060013B5 RID: 5045 RVA: 0x00037124 File Offset: 0x00035324
		public void OptimizeIndexBuffers()
		{
			bool canAccess = this.canAccess;
			if (canAccess)
			{
				this.OptimizeIndexBuffersImpl();
			}
			else
			{
				Debug.LogError(string.Format("Not allowed to call OptimizeIndexBuffers() on mesh '{0}'", base.name));
			}
		}

		// Token: 0x060013B6 RID: 5046 RVA: 0x0003715C File Offset: 0x0003535C
		public void OptimizeReorderVertexBuffer()
		{
			bool canAccess = this.canAccess;
			if (canAccess)
			{
				this.OptimizeReorderVertexBufferImpl();
			}
			else
			{
				Debug.LogError(string.Format("Not allowed to call OptimizeReorderVertexBuffer() on mesh '{0}'", base.name));
			}
		}

		// Token: 0x060013B7 RID: 5047 RVA: 0x00037194 File Offset: 0x00035394
		public MeshTopology GetTopology(int submesh)
		{
			bool flag = submesh < 0 || submesh >= this.subMeshCount;
			MeshTopology meshTopology;
			if (flag)
			{
				Debug.LogError("Failed getting topology. Submesh index is out of bounds.", this);
				meshTopology = MeshTopology.Triangles;
			}
			else
			{
				meshTopology = this.GetTopologyImpl(submesh);
			}
			return meshTopology;
		}

		// Token: 0x060013B8 RID: 5048 RVA: 0x000371D5 File Offset: 0x000353D5
		public void CombineMeshes(Il2CppStructArray<CombineInstance> combine, bool mergeSubMeshes, bool useMatrices, bool hasLightmapData)
		{
			this.CombineMeshesImpl(combine, mergeSubMeshes, useMatrices, hasLightmapData);
		}

		// Token: 0x060013B9 RID: 5049 RVA: 0x000371E4 File Offset: 0x000353E4
		public void CombineMeshes(Il2CppStructArray<CombineInstance> combine, bool mergeSubMeshes, bool useMatrices)
		{
			this.CombineMeshesImpl(combine, mergeSubMeshes, useMatrices, false);
		}

		// Token: 0x060013BA RID: 5050 RVA: 0x000371F2 File Offset: 0x000353F2
		public void CombineMeshes(Il2CppStructArray<CombineInstance> combine, bool mergeSubMeshes)
		{
			this.CombineMeshesImpl(combine, mergeSubMeshes, true, false);
		}

		// Token: 0x060013BB RID: 5051 RVA: 0x00037200 File Offset: 0x00035400
		public void GetVertexAttribute_Injected(int index, out UnityEngine.Rendering.VertexAttributeDescriptor ret)
		{
			Mesh.GetVertexAttribute_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), index, out ret);
		}

		// Token: 0x060013BC RID: 5052 RVA: 0x0003721A File Offset: 0x0003541A
		public void SetSubMesh_Injected(int index, ref UnityEngine.Rendering.SubMeshDescriptor desc, [Optional] UnityEngine.Rendering.MeshUpdateFlags flags)
		{
			Mesh.SetSubMesh_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), index, ref desc, flags);
		}

		// Token: 0x04000A69 RID: 2665
		private static readonly IntPtr NativeMethodInfoPtr_Internal_Create_Private_Static_Void_Mesh_0;

		// Token: 0x04000A6A RID: 2666
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000A6B RID: 2667
		private static readonly IntPtr NativeMethodInfoPtr_set_indexFormat_Public_set_Void_IndexFormat_0;

		// Token: 0x04000A6C RID: 2668
		private static readonly IntPtr NativeMethodInfoPtr_SetVertexBufferParamsFromArray_Private_Void_Int32_Il2CppStructArray_1_VertexAttributeDescriptor_0;

		// Token: 0x04000A6D RID: 2669
		private static readonly IntPtr NativeMethodInfoPtr_InternalSetVertexBufferData_Private_Void_Int32_IntPtr_Int32_Int32_Int32_Int32_MeshUpdateFlags_0;

		// Token: 0x04000A6E RID: 2670
		private static readonly IntPtr NativeMethodInfoPtr_GetIndexCountImpl_Private_UInt32_Int32_0;

		// Token: 0x04000A6F RID: 2671
		private static readonly IntPtr NativeMethodInfoPtr_GetTrianglesImpl_Private_Il2CppStructArray_1_Int32_Int32_Boolean_0;

		// Token: 0x04000A70 RID: 2672
		private static readonly IntPtr NativeMethodInfoPtr_GetIndicesImpl_Private_Il2CppStructArray_1_Int32_Int32_Boolean_0;

		// Token: 0x04000A71 RID: 2673
		private static readonly IntPtr NativeMethodInfoPtr_SetIndicesImpl_Private_Void_Int32_MeshTopology_IndexFormat_Array_Int32_Int32_Boolean_Int32_0;

		// Token: 0x04000A72 RID: 2674
		private static readonly IntPtr NativeMethodInfoPtr_SetIndicesNativeArrayImpl_Private_Void_Int32_MeshTopology_IndexFormat_IntPtr_Int32_Int32_Boolean_Int32_0;

		// Token: 0x04000A73 RID: 2675
		private static readonly IntPtr NativeMethodInfoPtr_PrintErrorCantAccessChannel_Private_Void_VertexAttribute_0;

		// Token: 0x04000A74 RID: 2676
		private static readonly IntPtr NativeMethodInfoPtr_HasVertexAttribute_Public_Boolean_VertexAttribute_0;

		// Token: 0x04000A75 RID: 2677
		private static readonly IntPtr NativeMethodInfoPtr_GetVertexAttributeFormat_Public_VertexAttributeFormat_VertexAttribute_0;

		// Token: 0x04000A76 RID: 2678
		private static readonly IntPtr NativeMethodInfoPtr_GetVertexAttributeStream_Public_Int32_VertexAttribute_0;

		// Token: 0x04000A77 RID: 2679
		private static readonly IntPtr NativeMethodInfoPtr_GetVertexAttributeOffset_Public_Int32_VertexAttribute_0;

		// Token: 0x04000A78 RID: 2680
		private static readonly IntPtr NativeMethodInfoPtr_SetArrayForChannelImpl_Private_Void_VertexAttribute_VertexAttributeFormat_Int32_Array_Int32_Int32_Int32_MeshUpdateFlags_0;

		// Token: 0x04000A79 RID: 2681
		private static readonly IntPtr NativeMethodInfoPtr_GetAllocArrayFromChannelImpl_Private_Array_VertexAttribute_VertexAttributeFormat_Int32_0;

		// Token: 0x04000A7A RID: 2682
		private static readonly IntPtr NativeMethodInfoPtr_GetArrayFromChannelImpl_Private_Void_VertexAttribute_VertexAttributeFormat_Int32_Array_0;

		// Token: 0x04000A7B RID: 2683
		private static readonly IntPtr NativeMethodInfoPtr_GetVertexBufferImpl_Private_GraphicsBuffer_Int32_0;

		// Token: 0x04000A7C RID: 2684
		private static readonly IntPtr NativeMethodInfoPtr_GetIndexBufferImpl_Private_GraphicsBuffer_0;

		// Token: 0x04000A7D RID: 2685
		private static readonly IntPtr NativeMethodInfoPtr_get_vertexBufferTarget_Public_get_Target_0;

		// Token: 0x04000A7E RID: 2686
		private static readonly IntPtr NativeMethodInfoPtr_set_vertexBufferTarget_Public_set_Void_Target_0;

		// Token: 0x04000A7F RID: 2687
		private static readonly IntPtr NativeMethodInfoPtr_get_indexBufferTarget_Public_get_Target_0;

		// Token: 0x04000A80 RID: 2688
		private static readonly IntPtr NativeMethodInfoPtr_set_indexBufferTarget_Public_set_Void_Target_0;

		// Token: 0x04000A81 RID: 2689
		private static readonly IntPtr NativeMethodInfoPtr_get_canAccess_Internal_get_Boolean_0;

		// Token: 0x04000A82 RID: 2690
		private static readonly IntPtr NativeMethodInfoPtr_get_vertexCount_Public_get_Int32_0;

		// Token: 0x04000A83 RID: 2691
		private static readonly IntPtr NativeMethodInfoPtr_get_subMeshCount_Public_get_Int32_0;

		// Token: 0x04000A84 RID: 2692
		private static readonly IntPtr NativeMethodInfoPtr_GetSubMesh_Public_SubMeshDescriptor_Int32_0;

		// Token: 0x04000A85 RID: 2693
		private static readonly IntPtr NativeMethodInfoPtr_get_bounds_Public_get_Bounds_0;

		// Token: 0x04000A86 RID: 2694
		private static readonly IntPtr NativeMethodInfoPtr_set_bounds_Public_set_Void_Bounds_0;

		// Token: 0x04000A87 RID: 2695
		private static readonly IntPtr NativeMethodInfoPtr_ClearImpl_Private_Void_Boolean_0;

		// Token: 0x04000A88 RID: 2696
		private static readonly IntPtr NativeMethodInfoPtr_RecalculateBoundsImpl_Private_Void_MeshUpdateFlags_0;

		// Token: 0x04000A89 RID: 2697
		private static readonly IntPtr NativeMethodInfoPtr_RecalculateNormalsImpl_Private_Void_MeshUpdateFlags_0;

		// Token: 0x04000A8A RID: 2698
		private static readonly IntPtr NativeMethodInfoPtr_MarkDynamicImpl_Private_Void_0;

		// Token: 0x04000A8B RID: 2699
		private static readonly IntPtr NativeMethodInfoPtr_UploadMeshDataImpl_Private_Void_Boolean_0;

		// Token: 0x04000A8C RID: 2700
		private static readonly IntPtr NativeMethodInfoPtr_CombineMeshesImpl_Private_Void_Il2CppStructArray_1_CombineInstance_Boolean_Boolean_Boolean_0;

		// Token: 0x04000A8D RID: 2701
		private static readonly IntPtr NativeMethodInfoPtr_OptimizeImpl_Private_Void_0;

		// Token: 0x04000A8E RID: 2702
		private static readonly IntPtr NativeMethodInfoPtr_GetUVChannel_Internal_Static_VertexAttribute_Int32_0;

		// Token: 0x04000A8F RID: 2703
		private static readonly IntPtr NativeMethodInfoPtr_DefaultDimensionForChannel_Internal_Static_Int32_VertexAttribute_0;

		// Token: 0x04000A90 RID: 2704
		private static readonly IntPtr NativeMethodInfoPtr_GetAllocArrayFromChannel_Private_Il2CppArrayBase_1_T_VertexAttribute_VertexAttributeFormat_Int32_0;

		// Token: 0x04000A91 RID: 2705
		private static readonly IntPtr NativeMethodInfoPtr_GetAllocArrayFromChannel_Private_Il2CppArrayBase_1_T_VertexAttribute_0;

		// Token: 0x04000A92 RID: 2706
		private static readonly IntPtr NativeMethodInfoPtr_SetSizedArrayForChannel_Private_Void_VertexAttribute_VertexAttributeFormat_Int32_Array_Int32_Int32_Int32_MeshUpdateFlags_0;

		// Token: 0x04000A93 RID: 2707
		private static readonly IntPtr NativeMethodInfoPtr_SetArrayForChannel_Private_Void_VertexAttribute_VertexAttributeFormat_Int32_Il2CppArrayBase_1_T_MeshUpdateFlags_0;

		// Token: 0x04000A94 RID: 2708
		private static readonly IntPtr NativeMethodInfoPtr_SetArrayForChannel_Private_Void_VertexAttribute_Il2CppArrayBase_1_T_MeshUpdateFlags_0;

		// Token: 0x04000A95 RID: 2709
		private static readonly IntPtr NativeMethodInfoPtr_SetListForChannel_Private_Void_VertexAttribute_VertexAttributeFormat_Int32_List_1_T_Int32_Int32_MeshUpdateFlags_0;

		// Token: 0x04000A96 RID: 2710
		private static readonly IntPtr NativeMethodInfoPtr_SetListForChannel_Private_Void_VertexAttribute_List_1_T_Int32_Int32_MeshUpdateFlags_0;

		// Token: 0x04000A97 RID: 2711
		private static readonly IntPtr NativeMethodInfoPtr_GetListForChannel_Private_Void_List_1_T_Int32_VertexAttribute_Int32_0;

		// Token: 0x04000A98 RID: 2712
		private static readonly IntPtr NativeMethodInfoPtr_GetListForChannel_Private_Void_List_1_T_Int32_VertexAttribute_Int32_VertexAttributeFormat_0;

		// Token: 0x04000A99 RID: 2713
		private static readonly IntPtr NativeMethodInfoPtr_get_vertices_Public_get_Il2CppStructArray_1_Vector3_0;

		// Token: 0x04000A9A RID: 2714
		private static readonly IntPtr NativeMethodInfoPtr_set_vertices_Public_set_Void_Il2CppStructArray_1_Vector3_0;

		// Token: 0x04000A9B RID: 2715
		private static readonly IntPtr NativeMethodInfoPtr_get_normals_Public_get_Il2CppStructArray_1_Vector3_0;

		// Token: 0x04000A9C RID: 2716
		private static readonly IntPtr NativeMethodInfoPtr_set_normals_Public_set_Void_Il2CppStructArray_1_Vector3_0;

		// Token: 0x04000A9D RID: 2717
		private static readonly IntPtr NativeMethodInfoPtr_get_tangents_Public_get_Il2CppStructArray_1_Vector4_0;

		// Token: 0x04000A9E RID: 2718
		private static readonly IntPtr NativeMethodInfoPtr_set_tangents_Public_set_Void_Il2CppStructArray_1_Vector4_0;

		// Token: 0x04000A9F RID: 2719
		private static readonly IntPtr NativeMethodInfoPtr_get_uv_Public_get_Il2CppStructArray_1_Vector2_0;

		// Token: 0x04000AA0 RID: 2720
		private static readonly IntPtr NativeMethodInfoPtr_set_uv_Public_set_Void_Il2CppStructArray_1_Vector2_0;

		// Token: 0x04000AA1 RID: 2721
		private static readonly IntPtr NativeMethodInfoPtr_get_uv2_Public_get_Il2CppStructArray_1_Vector2_0;

		// Token: 0x04000AA2 RID: 2722
		private static readonly IntPtr NativeMethodInfoPtr_set_uv2_Public_set_Void_Il2CppStructArray_1_Vector2_0;

		// Token: 0x04000AA3 RID: 2723
		private static readonly IntPtr NativeMethodInfoPtr_set_colors_Public_set_Void_Il2CppStructArray_1_Color_0;

		// Token: 0x04000AA4 RID: 2724
		private static readonly IntPtr NativeMethodInfoPtr_get_colors32_Public_get_Il2CppStructArray_1_Color32_0;

		// Token: 0x04000AA5 RID: 2725
		private static readonly IntPtr NativeMethodInfoPtr_set_colors32_Public_set_Void_Il2CppStructArray_1_Color32_0;

		// Token: 0x04000AA6 RID: 2726
		private static readonly IntPtr NativeMethodInfoPtr_SetVertices_Public_Void_List_1_Vector3_0;

		// Token: 0x04000AA7 RID: 2727
		private static readonly IntPtr NativeMethodInfoPtr_SetVertices_Public_Void_List_1_Vector3_Int32_Int32_0;

		// Token: 0x04000AA8 RID: 2728
		private static readonly IntPtr NativeMethodInfoPtr_SetVertices_Public_Void_List_1_Vector3_Int32_Int32_MeshUpdateFlags_0;

		// Token: 0x04000AA9 RID: 2729
		private static readonly IntPtr NativeMethodInfoPtr_SetNormals_Public_Void_List_1_Vector3_0;

		// Token: 0x04000AAA RID: 2730
		private static readonly IntPtr NativeMethodInfoPtr_SetNormals_Public_Void_List_1_Vector3_Int32_Int32_0;

		// Token: 0x04000AAB RID: 2731
		private static readonly IntPtr NativeMethodInfoPtr_SetNormals_Public_Void_List_1_Vector3_Int32_Int32_MeshUpdateFlags_0;

		// Token: 0x04000AAC RID: 2732
		private static readonly IntPtr NativeMethodInfoPtr_SetTangents_Public_Void_List_1_Vector4_0;

		// Token: 0x04000AAD RID: 2733
		private static readonly IntPtr NativeMethodInfoPtr_SetTangents_Public_Void_List_1_Vector4_Int32_Int32_0;

		// Token: 0x04000AAE RID: 2734
		private static readonly IntPtr NativeMethodInfoPtr_SetTangents_Public_Void_List_1_Vector4_Int32_Int32_MeshUpdateFlags_0;

		// Token: 0x04000AAF RID: 2735
		private static readonly IntPtr NativeMethodInfoPtr_SetColors_Public_Void_List_1_Color_0;

		// Token: 0x04000AB0 RID: 2736
		private static readonly IntPtr NativeMethodInfoPtr_SetColors_Public_Void_List_1_Color_Int32_Int32_0;

		// Token: 0x04000AB1 RID: 2737
		private static readonly IntPtr NativeMethodInfoPtr_SetColors_Public_Void_List_1_Color_Int32_Int32_MeshUpdateFlags_0;

		// Token: 0x04000AB2 RID: 2738
		private static readonly IntPtr NativeMethodInfoPtr_SetColors_Public_Void_List_1_Color32_0;

		// Token: 0x04000AB3 RID: 2739
		private static readonly IntPtr NativeMethodInfoPtr_SetColors_Public_Void_List_1_Color32_Int32_Int32_0;

		// Token: 0x04000AB4 RID: 2740
		private static readonly IntPtr NativeMethodInfoPtr_SetColors_Public_Void_List_1_Color32_Int32_Int32_MeshUpdateFlags_0;

		// Token: 0x04000AB5 RID: 2741
		private static readonly IntPtr NativeMethodInfoPtr_SetUvsImpl_Private_Void_Int32_Int32_List_1_T_Int32_Int32_MeshUpdateFlags_0;

		// Token: 0x04000AB6 RID: 2742
		private static readonly IntPtr NativeMethodInfoPtr_SetUVs_Public_Void_Int32_List_1_Vector2_0;

		// Token: 0x04000AB7 RID: 2743
		private static readonly IntPtr NativeMethodInfoPtr_SetUVs_Public_Void_Int32_List_1_Vector4_0;

		// Token: 0x04000AB8 RID: 2744
		private static readonly IntPtr NativeMethodInfoPtr_SetUVs_Public_Void_Int32_List_1_Vector2_Int32_Int32_0;

		// Token: 0x04000AB9 RID: 2745
		private static readonly IntPtr NativeMethodInfoPtr_SetUVs_Public_Void_Int32_List_1_Vector2_Int32_Int32_MeshUpdateFlags_0;

		// Token: 0x04000ABA RID: 2746
		private static readonly IntPtr NativeMethodInfoPtr_SetUVs_Public_Void_Int32_List_1_Vector4_Int32_Int32_0;

		// Token: 0x04000ABB RID: 2747
		private static readonly IntPtr NativeMethodInfoPtr_SetUVs_Public_Void_Int32_List_1_Vector4_Int32_Int32_MeshUpdateFlags_0;

		// Token: 0x04000ABC RID: 2748
		private static readonly IntPtr NativeMethodInfoPtr_GetUVsImpl_Private_Void_Int32_List_1_T_Int32_0;

		// Token: 0x04000ABD RID: 2749
		private static readonly IntPtr NativeMethodInfoPtr_GetUVs_Public_Void_Int32_List_1_Vector4_0;

		// Token: 0x04000ABE RID: 2750
		private static readonly IntPtr NativeMethodInfoPtr_SetVertexBufferParams_Public_Void_Int32_Il2CppStructArray_1_VertexAttributeDescriptor_0;

		// Token: 0x04000ABF RID: 2751
		private static readonly IntPtr NativeMethodInfoPtr_SetVertexBufferData_Public_Void_NativeArray_1_T_Int32_Int32_Int32_Int32_MeshUpdateFlags_0;

		// Token: 0x04000AC0 RID: 2752
		private static readonly IntPtr NativeMethodInfoPtr_GetVertexBuffer_Public_GraphicsBuffer_Int32_0;

		// Token: 0x04000AC1 RID: 2753
		private static readonly IntPtr NativeMethodInfoPtr_GetIndexBuffer_Public_GraphicsBuffer_0;

		// Token: 0x04000AC2 RID: 2754
		private static readonly IntPtr NativeMethodInfoPtr_PrintErrorCantAccessIndices_Private_Void_0;

		// Token: 0x04000AC3 RID: 2755
		private static readonly IntPtr NativeMethodInfoPtr_CheckCanAccessSubmesh_Private_Boolean_Int32_Boolean_0;

		// Token: 0x04000AC4 RID: 2756
		private static readonly IntPtr NativeMethodInfoPtr_CheckCanAccessSubmeshTriangles_Private_Boolean_Int32_0;

		// Token: 0x04000AC5 RID: 2757
		private static readonly IntPtr NativeMethodInfoPtr_CheckCanAccessSubmeshIndices_Private_Boolean_Int32_0;

		// Token: 0x04000AC6 RID: 2758
		private static readonly IntPtr NativeMethodInfoPtr_get_triangles_Public_get_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000AC7 RID: 2759
		private static readonly IntPtr NativeMethodInfoPtr_set_triangles_Public_set_Void_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000AC8 RID: 2760
		private static readonly IntPtr NativeMethodInfoPtr_GetIndices_Public_Il2CppStructArray_1_Int32_Int32_0;

		// Token: 0x04000AC9 RID: 2761
		private static readonly IntPtr NativeMethodInfoPtr_GetIndices_Public_Il2CppStructArray_1_Int32_Int32_Boolean_0;

		// Token: 0x04000ACA RID: 2762
		private static readonly IntPtr NativeMethodInfoPtr_GetIndexCount_Public_UInt32_Int32_0;

		// Token: 0x04000ACB RID: 2763
		private static readonly IntPtr NativeMethodInfoPtr_CheckIndicesArrayRange_Private_Void_Int32_Int32_Int32_0;

		// Token: 0x04000ACC RID: 2764
		private static readonly IntPtr NativeMethodInfoPtr_SetTrianglesImpl_Private_Void_Int32_IndexFormat_Array_Int32_Int32_Int32_Boolean_Int32_0;

		// Token: 0x04000ACD RID: 2765
		private static readonly IntPtr NativeMethodInfoPtr_SetTriangles_Public_Void_List_1_Int32_Int32_0;

		// Token: 0x04000ACE RID: 2766
		private static readonly IntPtr NativeMethodInfoPtr_SetTriangles_Public_Void_List_1_Int32_Int32_Boolean_Int32_0;

		// Token: 0x04000ACF RID: 2767
		private static readonly IntPtr NativeMethodInfoPtr_SetTriangles_Public_Void_List_1_Int32_Int32_Int32_Int32_Boolean_Int32_0;

		// Token: 0x04000AD0 RID: 2768
		private static readonly IntPtr NativeMethodInfoPtr_SetIndices_Public_Void_Il2CppStructArray_1_Int32_MeshTopology_Int32_0;

		// Token: 0x04000AD1 RID: 2769
		private static readonly IntPtr NativeMethodInfoPtr_SetIndices_Public_Void_Il2CppStructArray_1_Int32_MeshTopology_Int32_Boolean_0;

		// Token: 0x04000AD2 RID: 2770
		private static readonly IntPtr NativeMethodInfoPtr_SetIndices_Public_Void_Il2CppStructArray_1_Int32_MeshTopology_Int32_Boolean_Int32_0;

		// Token: 0x04000AD3 RID: 2771
		private static readonly IntPtr NativeMethodInfoPtr_SetIndices_Public_Void_Il2CppStructArray_1_Int32_Int32_Int32_MeshTopology_Int32_Boolean_Int32_0;

		// Token: 0x04000AD4 RID: 2772
		private static readonly IntPtr NativeMethodInfoPtr_SetIndices_Public_Void_Il2CppStructArray_1_UInt16_MeshTopology_Int32_Boolean_Int32_0;

		// Token: 0x04000AD5 RID: 2773
		private static readonly IntPtr NativeMethodInfoPtr_SetIndices_Public_Void_Il2CppStructArray_1_UInt16_Int32_Int32_MeshTopology_Int32_Boolean_Int32_0;

		// Token: 0x04000AD6 RID: 2774
		private static readonly IntPtr NativeMethodInfoPtr_SetIndices_Public_Void_NativeArray_1_T_MeshTopology_Int32_Boolean_Int32_0;

		// Token: 0x04000AD7 RID: 2775
		private static readonly IntPtr NativeMethodInfoPtr_SetIndices_Public_Void_NativeArray_1_T_Int32_Int32_MeshTopology_Int32_Boolean_Int32_0;

		// Token: 0x04000AD8 RID: 2776
		private static readonly IntPtr NativeMethodInfoPtr_SetIndices_Public_Void_List_1_Int32_MeshTopology_Int32_Boolean_Int32_0;

		// Token: 0x04000AD9 RID: 2777
		private static readonly IntPtr NativeMethodInfoPtr_SetIndices_Public_Void_List_1_Int32_Int32_Int32_MeshTopology_Int32_Boolean_Int32_0;

		// Token: 0x04000ADA RID: 2778
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;

		// Token: 0x04000ADB RID: 2779
		private static readonly IntPtr NativeMethodInfoPtr_RecalculateBounds_Public_Void_0;

		// Token: 0x04000ADC RID: 2780
		private static readonly IntPtr NativeMethodInfoPtr_RecalculateNormals_Public_Void_0;

		// Token: 0x04000ADD RID: 2781
		private static readonly IntPtr NativeMethodInfoPtr_RecalculateBounds_Public_Void_MeshUpdateFlags_0;

		// Token: 0x04000ADE RID: 2782
		private static readonly IntPtr NativeMethodInfoPtr_RecalculateNormals_Public_Void_MeshUpdateFlags_0;

		// Token: 0x04000ADF RID: 2783
		private static readonly IntPtr NativeMethodInfoPtr_MarkDynamic_Public_Void_0;

		// Token: 0x04000AE0 RID: 2784
		private static readonly IntPtr NativeMethodInfoPtr_UploadMeshData_Public_Void_Boolean_0;

		// Token: 0x04000AE1 RID: 2785
		private static readonly IntPtr NativeMethodInfoPtr_Optimize_Public_Void_0;

		// Token: 0x04000AE2 RID: 2786
		private static readonly IntPtr NativeMethodInfoPtr_CombineMeshes_Public_Void_Il2CppStructArray_1_CombineInstance_0;

		// Token: 0x04000AE3 RID: 2787
		private static readonly IntPtr NativeMethodInfoPtr_GetSubMesh_Injected_Private_Void_Int32_byref_SubMeshDescriptor_0;

		// Token: 0x04000AE4 RID: 2788
		private static readonly IntPtr NativeMethodInfoPtr_get_bounds_Injected_Private_Void_byref_Bounds_0;

		// Token: 0x04000AE5 RID: 2789
		private static readonly IntPtr NativeMethodInfoPtr_set_bounds_Injected_Private_Void_byref_Bounds_0;

		// Token: 0x04000AE6 RID: 2790
		private static readonly Mesh.FromInstanceIDDelegate FromInstanceIDDelegateField;

		// Token: 0x04000AE7 RID: 2791
		private static readonly Mesh.get_indexFormatDelegate get_indexFormatDelegateField;

		// Token: 0x04000AE8 RID: 2792
		private static readonly Mesh.GetTotalIndexCountDelegate GetTotalIndexCountDelegateField;

		// Token: 0x04000AE9 RID: 2793
		private static readonly Mesh.SetIndexBufferParamsDelegate SetIndexBufferParamsDelegateField;

		// Token: 0x04000AEA RID: 2794
		private static readonly Mesh.InternalSetIndexBufferDataDelegate InternalSetIndexBufferDataDelegateField;

		// Token: 0x04000AEB RID: 2795
		private static readonly Mesh.InternalSetIndexBufferDataFromArrayDelegate InternalSetIndexBufferDataFromArrayDelegateField;

		// Token: 0x04000AEC RID: 2796
		private static readonly Mesh.SetVertexBufferParamsFromPtrDelegate SetVertexBufferParamsFromPtrDelegateField;

		// Token: 0x04000AED RID: 2797
		private static readonly Mesh.InternalSetVertexBufferDataFromArrayDelegate InternalSetVertexBufferDataFromArrayDelegateField;

		// Token: 0x04000AEE RID: 2798
		private static readonly Mesh.GetVertexAttributesAllocDelegate GetVertexAttributesAllocDelegateField;

		// Token: 0x04000AEF RID: 2799
		private static readonly Mesh.GetVertexAttributesArrayDelegate GetVertexAttributesArrayDelegateField;

		// Token: 0x04000AF0 RID: 2800
		private static readonly Mesh.GetVertexAttributesListDelegate GetVertexAttributesListDelegateField;

		// Token: 0x04000AF1 RID: 2801
		private static readonly Mesh.GetVertexAttributeCountImplDelegate GetVertexAttributeCountImplDelegateField;

		// Token: 0x04000AF2 RID: 2802
		private static readonly Mesh.GetIndexStartImplDelegate GetIndexStartImplDelegateField;

		// Token: 0x04000AF3 RID: 2803
		private static readonly Mesh.GetTrianglesCountImplDelegate GetTrianglesCountImplDelegateField;

		// Token: 0x04000AF4 RID: 2804
		private static readonly Mesh.GetBaseVertexImplDelegate GetBaseVertexImplDelegateField;

		// Token: 0x04000AF5 RID: 2805
		private static readonly Mesh.GetTrianglesNonAllocImplDelegate GetTrianglesNonAllocImplDelegateField;

		// Token: 0x04000AF6 RID: 2806
		private static readonly Mesh.GetTrianglesNonAllocImpl16Delegate GetTrianglesNonAllocImpl16DelegateField;

		// Token: 0x04000AF7 RID: 2807
		private static readonly Mesh.GetIndicesNonAllocImplDelegate GetIndicesNonAllocImplDelegateField;

		// Token: 0x04000AF8 RID: 2808
		private static readonly Mesh.GetIndicesNonAllocImpl16Delegate GetIndicesNonAllocImpl16DelegateField;

		// Token: 0x04000AF9 RID: 2809
		private static readonly Mesh.GetVertexAttributeDimensionDelegate GetVertexAttributeDimensionDelegateField;

		// Token: 0x04000AFA RID: 2810
		private static readonly Mesh.SetNativeArrayForChannelImplDelegate SetNativeArrayForChannelImplDelegateField;

		// Token: 0x04000AFB RID: 2811
		private static readonly Mesh.get_vertexBufferCountDelegate get_vertexBufferCountDelegateField;

		// Token: 0x04000AFC RID: 2812
		private static readonly Mesh.GetVertexBufferStrideDelegate GetVertexBufferStrideDelegateField;

		// Token: 0x04000AFD RID: 2813
		private static readonly Mesh.GetNativeVertexBufferPtrDelegate GetNativeVertexBufferPtrDelegateField;

		// Token: 0x04000AFE RID: 2814
		private static readonly Mesh.GetNativeIndexBufferPtrDelegate GetNativeIndexBufferPtrDelegateField;

		// Token: 0x04000AFF RID: 2815
		private static readonly Mesh.get_blendShapeCountDelegate get_blendShapeCountDelegateField;

		// Token: 0x04000B00 RID: 2816
		private static readonly Mesh.ClearBlendShapesDelegate ClearBlendShapesDelegateField;

		// Token: 0x04000B01 RID: 2817
		private static readonly Mesh.GetBlendShapeNameDelegate GetBlendShapeNameDelegateField;

		// Token: 0x04000B02 RID: 2818
		private static readonly Mesh.GetBlendShapeIndexDelegate GetBlendShapeIndexDelegateField;

		// Token: 0x04000B03 RID: 2819
		private static readonly Mesh.GetBlendShapeFrameCountDelegate GetBlendShapeFrameCountDelegateField;

		// Token: 0x04000B04 RID: 2820
		private static readonly Mesh.GetBlendShapeFrameWeightDelegate GetBlendShapeFrameWeightDelegateField;

		// Token: 0x04000B05 RID: 2821
		private static readonly Mesh.GetBlendShapeFrameVerticesDelegate GetBlendShapeFrameVerticesDelegateField;

		// Token: 0x04000B06 RID: 2822
		private static readonly Mesh.AddBlendShapeFrameDelegate AddBlendShapeFrameDelegateField;

		// Token: 0x04000B07 RID: 2823
		private static readonly Mesh.HasBoneWeightsDelegate HasBoneWeightsDelegateField;

		// Token: 0x04000B08 RID: 2824
		private static readonly Mesh.GetBoneWeightsImplDelegate GetBoneWeightsImplDelegateField;

		// Token: 0x04000B09 RID: 2825
		private static readonly Mesh.SetBoneWeightsImplDelegate SetBoneWeightsImplDelegateField;

		// Token: 0x04000B0A RID: 2826
		private static readonly Mesh.InternalSetBoneWeightsDelegate InternalSetBoneWeightsDelegateField;

		// Token: 0x04000B0B RID: 2827
		private static readonly Mesh.GetAllBoneWeightsArraySizeDelegate GetAllBoneWeightsArraySizeDelegateField;

		// Token: 0x04000B0C RID: 2828
		private static readonly Mesh.GetAllBoneWeightsArrayDelegate GetAllBoneWeightsArrayDelegateField;

		// Token: 0x04000B0D RID: 2829
		private static readonly Mesh.GetBonesPerVertexArrayDelegate GetBonesPerVertexArrayDelegateField;

		// Token: 0x04000B0E RID: 2830
		private static readonly Mesh.GetBindposeCountDelegate GetBindposeCountDelegateField;

		// Token: 0x04000B0F RID: 2831
		private static readonly Mesh.get_bindposesDelegate get_bindposesDelegateField;

		// Token: 0x04000B10 RID: 2832
		private static readonly Mesh.set_bindposesDelegate set_bindposesDelegateField;

		// Token: 0x04000B11 RID: 2833
		private static readonly Mesh.GetBoneWeightsNonAllocImplDelegate GetBoneWeightsNonAllocImplDelegateField;

		// Token: 0x04000B12 RID: 2834
		private static readonly Mesh.GetBindposesNonAllocImplDelegate GetBindposesNonAllocImplDelegateField;

		// Token: 0x04000B13 RID: 2835
		private static readonly Mesh.get_isReadableDelegate get_isReadableDelegateField;

		// Token: 0x04000B14 RID: 2836
		private static readonly Mesh.set_subMeshCountDelegate set_subMeshCountDelegateField;

		// Token: 0x04000B15 RID: 2837
		private static readonly Mesh.SetAllSubMeshesAtOnceFromArrayDelegate SetAllSubMeshesAtOnceFromArrayDelegateField;

		// Token: 0x04000B16 RID: 2838
		private static readonly Mesh.SetAllSubMeshesAtOnceFromNativeArrayDelegate SetAllSubMeshesAtOnceFromNativeArrayDelegateField;

		// Token: 0x04000B17 RID: 2839
		private static readonly Mesh.RecalculateTangentsImplDelegate RecalculateTangentsImplDelegateField;

		// Token: 0x04000B18 RID: 2840
		private static readonly Mesh.MarkModifiedDelegate MarkModifiedDelegateField;

		// Token: 0x04000B19 RID: 2841
		private static readonly Mesh.GetTopologyImplDelegate GetTopologyImplDelegateField;

		// Token: 0x04000B1A RID: 2842
		private static readonly Mesh.RecalculateUVDistributionMetricImplDelegate RecalculateUVDistributionMetricImplDelegateField;

		// Token: 0x04000B1B RID: 2843
		private static readonly Mesh.RecalculateUVDistributionMetricsImplDelegate RecalculateUVDistributionMetricsImplDelegateField;

		// Token: 0x04000B1C RID: 2844
		private static readonly Mesh.GetUVDistributionMetricDelegate GetUVDistributionMetricDelegateField;

		// Token: 0x04000B1D RID: 2845
		private static readonly Mesh.OptimizeIndexBuffersImplDelegate OptimizeIndexBuffersImplDelegateField;

		// Token: 0x04000B1E RID: 2846
		private static readonly Mesh.OptimizeReorderVertexBufferImplDelegate OptimizeReorderVertexBufferImplDelegateField;

		// Token: 0x04000B1F RID: 2847
		private static readonly Mesh.GetVertexAttribute_InjectedDelegate GetVertexAttribute_InjectedDelegateField;

		// Token: 0x04000B20 RID: 2848
		private static readonly Mesh.SetSubMesh_InjectedDelegate SetSubMesh_InjectedDelegateField;

		// Token: 0x020003F5 RID: 1013
		[StructLayout(2)]
		public struct MeshData
		{
			// Token: 0x060013BD RID: 5053 RVA: 0x00037238 File Offset: 0x00035438
			// Note: this type is marked as 'beforefieldinit'.
			static MeshData()
			{
				Il2CppClassPointerStore<Mesh.MeshData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Mesh>.NativeClassPtr, "MeshData");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Mesh.MeshData>.NativeClassPtr);
				Mesh.MeshData.NativeFieldInfoPtr_m_Ptr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mesh.MeshData>.NativeClassPtr, "m_Ptr");
			}

			// Token: 0x060013BE RID: 5054 RVA: 0x0003726C File Offset: 0x0003546C
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Mesh.MeshData>.NativeClassPtr, ref this));
			}

			// Token: 0x04000B21 RID: 2849
			private static readonly IntPtr NativeFieldInfoPtr_m_Ptr;

			// Token: 0x04000B22 RID: 2850
			[FieldOffset(0)]
			public IntPtr m_Ptr;
		}

		// Token: 0x020003F6 RID: 1014
		private sealed class MethodInfoStoreGeneric_GetAllocArrayFromChannel_Private_Il2CppArrayBase_1_T_VertexAttribute_VertexAttributeFormat_Int32_0<T>
		{
			// Token: 0x04000B23 RID: 2851
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Mesh.NativeMethodInfoPtr_GetAllocArrayFromChannel_Private_Il2CppArrayBase_1_T_VertexAttribute_VertexAttributeFormat_Int32_0, Il2CppClassPointerStore<Mesh>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020003F7 RID: 1015
		private sealed class MethodInfoStoreGeneric_GetAllocArrayFromChannel_Private_Il2CppArrayBase_1_T_VertexAttribute_0<T>
		{
			// Token: 0x04000B24 RID: 2852
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Mesh.NativeMethodInfoPtr_GetAllocArrayFromChannel_Private_Il2CppArrayBase_1_T_VertexAttribute_0, Il2CppClassPointerStore<Mesh>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020003F8 RID: 1016
		private sealed class MethodInfoStoreGeneric_SetArrayForChannel_Private_Void_VertexAttribute_VertexAttributeFormat_Int32_Il2CppArrayBase_1_T_MeshUpdateFlags_0<T>
		{
			// Token: 0x04000B25 RID: 2853
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Mesh.NativeMethodInfoPtr_SetArrayForChannel_Private_Void_VertexAttribute_VertexAttributeFormat_Int32_Il2CppArrayBase_1_T_MeshUpdateFlags_0, Il2CppClassPointerStore<Mesh>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020003F9 RID: 1017
		private sealed class MethodInfoStoreGeneric_SetArrayForChannel_Private_Void_VertexAttribute_Il2CppArrayBase_1_T_MeshUpdateFlags_0<T>
		{
			// Token: 0x04000B26 RID: 2854
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Mesh.NativeMethodInfoPtr_SetArrayForChannel_Private_Void_VertexAttribute_Il2CppArrayBase_1_T_MeshUpdateFlags_0, Il2CppClassPointerStore<Mesh>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020003FA RID: 1018
		private sealed class MethodInfoStoreGeneric_SetListForChannel_Private_Void_VertexAttribute_VertexAttributeFormat_Int32_List_1_T_Int32_Int32_MeshUpdateFlags_0<T>
		{
			// Token: 0x04000B27 RID: 2855
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Mesh.NativeMethodInfoPtr_SetListForChannel_Private_Void_VertexAttribute_VertexAttributeFormat_Int32_List_1_T_Int32_Int32_MeshUpdateFlags_0, Il2CppClassPointerStore<Mesh>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020003FB RID: 1019
		private sealed class MethodInfoStoreGeneric_SetListForChannel_Private_Void_VertexAttribute_List_1_T_Int32_Int32_MeshUpdateFlags_0<T>
		{
			// Token: 0x04000B28 RID: 2856
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Mesh.NativeMethodInfoPtr_SetListForChannel_Private_Void_VertexAttribute_List_1_T_Int32_Int32_MeshUpdateFlags_0, Il2CppClassPointerStore<Mesh>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020003FC RID: 1020
		private sealed class MethodInfoStoreGeneric_GetListForChannel_Private_Void_List_1_T_Int32_VertexAttribute_Int32_0<T>
		{
			// Token: 0x04000B29 RID: 2857
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Mesh.NativeMethodInfoPtr_GetListForChannel_Private_Void_List_1_T_Int32_VertexAttribute_Int32_0, Il2CppClassPointerStore<Mesh>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020003FD RID: 1021
		private sealed class MethodInfoStoreGeneric_GetListForChannel_Private_Void_List_1_T_Int32_VertexAttribute_Int32_VertexAttributeFormat_0<T>
		{
			// Token: 0x04000B2A RID: 2858
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Mesh.NativeMethodInfoPtr_GetListForChannel_Private_Void_List_1_T_Int32_VertexAttribute_Int32_VertexAttributeFormat_0, Il2CppClassPointerStore<Mesh>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020003FE RID: 1022
		private sealed class MethodInfoStoreGeneric_SetUvsImpl_Private_Void_Int32_Int32_List_1_T_Int32_Int32_MeshUpdateFlags_0<T>
		{
			// Token: 0x04000B2B RID: 2859
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Mesh.NativeMethodInfoPtr_SetUvsImpl_Private_Void_Int32_Int32_List_1_T_Int32_Int32_MeshUpdateFlags_0, Il2CppClassPointerStore<Mesh>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020003FF RID: 1023
		private sealed class MethodInfoStoreGeneric_GetUVsImpl_Private_Void_Int32_List_1_T_Int32_0<T>
		{
			// Token: 0x04000B2C RID: 2860
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Mesh.NativeMethodInfoPtr_GetUVsImpl_Private_Void_Int32_List_1_T_Int32_0, Il2CppClassPointerStore<Mesh>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000400 RID: 1024
		private sealed class MethodInfoStoreGeneric_SetVertexBufferData_Public_Void_NativeArray_1_T_Int32_Int32_Int32_Int32_MeshUpdateFlags_0<T>
		{
			// Token: 0x04000B2D RID: 2861
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Mesh.NativeMethodInfoPtr_SetVertexBufferData_Public_Void_NativeArray_1_T_Int32_Int32_Int32_Int32_MeshUpdateFlags_0, Il2CppClassPointerStore<Mesh>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000401 RID: 1025
		private sealed class MethodInfoStoreGeneric_SetIndices_Public_Void_NativeArray_1_T_MeshTopology_Int32_Boolean_Int32_0<T>
		{
			// Token: 0x04000B2E RID: 2862
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Mesh.NativeMethodInfoPtr_SetIndices_Public_Void_NativeArray_1_T_MeshTopology_Int32_Boolean_Int32_0, Il2CppClassPointerStore<Mesh>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000402 RID: 1026
		private sealed class MethodInfoStoreGeneric_SetIndices_Public_Void_NativeArray_1_T_Int32_Int32_MeshTopology_Int32_Boolean_Int32_0<T>
		{
			// Token: 0x04000B2F RID: 2863
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Mesh.NativeMethodInfoPtr_SetIndices_Public_Void_NativeArray_1_T_Int32_Int32_MeshTopology_Int32_Boolean_Int32_0, Il2CppClassPointerStore<Mesh>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000403 RID: 1027
		// (Invoke) Token: 0x060013CD RID: 5069
		private delegate IntPtr FromInstanceIDDelegate(int id);

		// Token: 0x02000404 RID: 1028
		// (Invoke) Token: 0x060013CF RID: 5071
		private delegate UnityEngine.Rendering.IndexFormat get_indexFormatDelegate(IntPtr @this);

		// Token: 0x02000405 RID: 1029
		// (Invoke) Token: 0x060013D1 RID: 5073
		private delegate uint GetTotalIndexCountDelegate(IntPtr @this);

		// Token: 0x02000406 RID: 1030
		// (Invoke) Token: 0x060013D3 RID: 5075
		private delegate void SetIndexBufferParamsDelegate(IntPtr @this, int indexCount, UnityEngine.Rendering.IndexFormat format);

		// Token: 0x02000407 RID: 1031
		// (Invoke) Token: 0x060013D5 RID: 5077
		private delegate void InternalSetIndexBufferDataDelegate(IntPtr @this, IntPtr data, int dataStart, int meshBufferStart, int count, int elemSize, UnityEngine.Rendering.MeshUpdateFlags flags);

		// Token: 0x02000408 RID: 1032
		// (Invoke) Token: 0x060013D7 RID: 5079
		private delegate void InternalSetIndexBufferDataFromArrayDelegate(IntPtr @this, IntPtr data, int dataStart, int meshBufferStart, int count, int elemSize, UnityEngine.Rendering.MeshUpdateFlags flags);

		// Token: 0x02000409 RID: 1033
		// (Invoke) Token: 0x060013D9 RID: 5081
		private delegate void SetVertexBufferParamsFromPtrDelegate(IntPtr @this, int vertexCount, IntPtr attributesPtr, int attributesCount);

		// Token: 0x0200040A RID: 1034
		// (Invoke) Token: 0x060013DB RID: 5083
		private delegate void InternalSetVertexBufferDataFromArrayDelegate(IntPtr @this, int stream, IntPtr data, int dataStart, int meshBufferStart, int count, int elemSize, UnityEngine.Rendering.MeshUpdateFlags flags);

		// Token: 0x0200040B RID: 1035
		// (Invoke) Token: 0x060013DD RID: 5085
		private delegate IntPtr GetVertexAttributesAllocDelegate(IntPtr @this);

		// Token: 0x0200040C RID: 1036
		// (Invoke) Token: 0x060013DF RID: 5087
		private delegate int GetVertexAttributesArrayDelegate(IntPtr @this, IntPtr attributes);

		// Token: 0x0200040D RID: 1037
		// (Invoke) Token: 0x060013E1 RID: 5089
		private delegate int GetVertexAttributesListDelegate(IntPtr @this, IntPtr attributes);

		// Token: 0x0200040E RID: 1038
		// (Invoke) Token: 0x060013E3 RID: 5091
		private delegate int GetVertexAttributeCountImplDelegate(IntPtr @this);

		// Token: 0x0200040F RID: 1039
		// (Invoke) Token: 0x060013E5 RID: 5093
		private delegate uint GetIndexStartImplDelegate(IntPtr @this, int submesh);

		// Token: 0x02000410 RID: 1040
		// (Invoke) Token: 0x060013E7 RID: 5095
		private delegate uint GetTrianglesCountImplDelegate(IntPtr @this, int submesh);

		// Token: 0x02000411 RID: 1041
		// (Invoke) Token: 0x060013E9 RID: 5097
		private delegate uint GetBaseVertexImplDelegate(IntPtr @this, int submesh);

		// Token: 0x02000412 RID: 1042
		// (Invoke) Token: 0x060013EB RID: 5099
		private delegate void GetTrianglesNonAllocImplDelegate(IntPtr @this, [Out] IntPtr values, int submesh, bool applyBaseVertex);

		// Token: 0x02000413 RID: 1043
		// (Invoke) Token: 0x060013ED RID: 5101
		private delegate void GetTrianglesNonAllocImpl16Delegate(IntPtr @this, [Out] IntPtr values, int submesh, bool applyBaseVertex);

		// Token: 0x02000414 RID: 1044
		// (Invoke) Token: 0x060013EF RID: 5103
		private delegate void GetIndicesNonAllocImplDelegate(IntPtr @this, [Out] IntPtr values, int submesh, bool applyBaseVertex);

		// Token: 0x02000415 RID: 1045
		// (Invoke) Token: 0x060013F1 RID: 5105
		private delegate void GetIndicesNonAllocImpl16Delegate(IntPtr @this, [Out] IntPtr values, int submesh, bool applyBaseVertex);

		// Token: 0x02000416 RID: 1046
		// (Invoke) Token: 0x060013F3 RID: 5107
		private delegate int GetVertexAttributeDimensionDelegate(IntPtr @this, UnityEngine.Rendering.VertexAttribute attr);

		// Token: 0x02000417 RID: 1047
		// (Invoke) Token: 0x060013F5 RID: 5109
		private delegate void SetNativeArrayForChannelImplDelegate(IntPtr @this, UnityEngine.Rendering.VertexAttribute channel, UnityEngine.Rendering.VertexAttributeFormat format, int dim, IntPtr values, int arraySize, int valuesStart, int valuesCount, UnityEngine.Rendering.MeshUpdateFlags flags);

		// Token: 0x02000418 RID: 1048
		// (Invoke) Token: 0x060013F7 RID: 5111
		private delegate int get_vertexBufferCountDelegate(IntPtr @this);

		// Token: 0x02000419 RID: 1049
		// (Invoke) Token: 0x060013F9 RID: 5113
		private delegate int GetVertexBufferStrideDelegate(IntPtr @this, int stream);

		// Token: 0x0200041A RID: 1050
		// (Invoke) Token: 0x060013FB RID: 5115
		private delegate IntPtr GetNativeVertexBufferPtrDelegate(IntPtr @this, int index);

		// Token: 0x0200041B RID: 1051
		// (Invoke) Token: 0x060013FD RID: 5117
		private delegate IntPtr GetNativeIndexBufferPtrDelegate(IntPtr @this);

		// Token: 0x0200041C RID: 1052
		// (Invoke) Token: 0x060013FF RID: 5119
		private delegate int get_blendShapeCountDelegate(IntPtr @this);

		// Token: 0x0200041D RID: 1053
		// (Invoke) Token: 0x06001401 RID: 5121
		private delegate void ClearBlendShapesDelegate(IntPtr @this);

		// Token: 0x0200041E RID: 1054
		// (Invoke) Token: 0x06001403 RID: 5123
		private delegate IntPtr GetBlendShapeNameDelegate(IntPtr @this, int shapeIndex);

		// Token: 0x0200041F RID: 1055
		// (Invoke) Token: 0x06001405 RID: 5125
		private delegate int GetBlendShapeIndexDelegate(IntPtr @this, IntPtr blendShapeName);

		// Token: 0x02000420 RID: 1056
		// (Invoke) Token: 0x06001407 RID: 5127
		private delegate int GetBlendShapeFrameCountDelegate(IntPtr @this, int shapeIndex);

		// Token: 0x02000421 RID: 1057
		// (Invoke) Token: 0x06001409 RID: 5129
		private delegate float GetBlendShapeFrameWeightDelegate(IntPtr @this, int shapeIndex, int frameIndex);

		// Token: 0x02000422 RID: 1058
		// (Invoke) Token: 0x0600140B RID: 5131
		private delegate void GetBlendShapeFrameVerticesDelegate(IntPtr @this, int shapeIndex, int frameIndex, IntPtr deltaVertices, IntPtr deltaNormals, IntPtr deltaTangents);

		// Token: 0x02000423 RID: 1059
		// (Invoke) Token: 0x0600140D RID: 5133
		private delegate void AddBlendShapeFrameDelegate(IntPtr @this, IntPtr shapeName, float frameWeight, IntPtr deltaVertices, IntPtr deltaNormals, IntPtr deltaTangents);

		// Token: 0x02000424 RID: 1060
		// (Invoke) Token: 0x0600140F RID: 5135
		private delegate bool HasBoneWeightsDelegate(IntPtr @this);

		// Token: 0x02000425 RID: 1061
		// (Invoke) Token: 0x06001411 RID: 5137
		private delegate IntPtr GetBoneWeightsImplDelegate(IntPtr @this);

		// Token: 0x02000426 RID: 1062
		// (Invoke) Token: 0x06001413 RID: 5139
		private delegate void SetBoneWeightsImplDelegate(IntPtr @this, IntPtr weights);

		// Token: 0x02000427 RID: 1063
		// (Invoke) Token: 0x06001415 RID: 5141
		private delegate void InternalSetBoneWeightsDelegate(IntPtr @this, IntPtr bonesPerVertex, int bonesPerVertexSize, IntPtr weights, int weightsSize);

		// Token: 0x02000428 RID: 1064
		// (Invoke) Token: 0x06001417 RID: 5143
		private delegate int GetAllBoneWeightsArraySizeDelegate(IntPtr @this);

		// Token: 0x02000429 RID: 1065
		// (Invoke) Token: 0x06001419 RID: 5145
		private delegate IntPtr GetAllBoneWeightsArrayDelegate(IntPtr @this);

		// Token: 0x0200042A RID: 1066
		// (Invoke) Token: 0x0600141B RID: 5147
		private delegate IntPtr GetBonesPerVertexArrayDelegate(IntPtr @this);

		// Token: 0x0200042B RID: 1067
		// (Invoke) Token: 0x0600141D RID: 5149
		private delegate int GetBindposeCountDelegate(IntPtr @this);

		// Token: 0x0200042C RID: 1068
		// (Invoke) Token: 0x0600141F RID: 5151
		private delegate IntPtr get_bindposesDelegate(IntPtr @this);

		// Token: 0x0200042D RID: 1069
		// (Invoke) Token: 0x06001421 RID: 5153
		private delegate void set_bindposesDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200042E RID: 1070
		// (Invoke) Token: 0x06001423 RID: 5155
		private delegate void GetBoneWeightsNonAllocImplDelegate(IntPtr @this, [Out] IntPtr values);

		// Token: 0x0200042F RID: 1071
		// (Invoke) Token: 0x06001425 RID: 5157
		private delegate void GetBindposesNonAllocImplDelegate(IntPtr @this, [Out] IntPtr values);

		// Token: 0x02000430 RID: 1072
		// (Invoke) Token: 0x06001427 RID: 5159
		private delegate bool get_isReadableDelegate(IntPtr @this);

		// Token: 0x02000431 RID: 1073
		// (Invoke) Token: 0x06001429 RID: 5161
		private delegate void set_subMeshCountDelegate(IntPtr @this, int value);

		// Token: 0x02000432 RID: 1074
		// (Invoke) Token: 0x0600142B RID: 5163
		private delegate void SetAllSubMeshesAtOnceFromArrayDelegate(IntPtr @this, IntPtr desc, int start, int count, UnityEngine.Rendering.MeshUpdateFlags flags);

		// Token: 0x02000433 RID: 1075
		// (Invoke) Token: 0x0600142D RID: 5165
		private delegate void SetAllSubMeshesAtOnceFromNativeArrayDelegate(IntPtr @this, IntPtr desc, int start, int count, UnityEngine.Rendering.MeshUpdateFlags flags);

		// Token: 0x02000434 RID: 1076
		// (Invoke) Token: 0x0600142F RID: 5167
		private delegate void RecalculateTangentsImplDelegate(IntPtr @this, UnityEngine.Rendering.MeshUpdateFlags flags);

		// Token: 0x02000435 RID: 1077
		// (Invoke) Token: 0x06001431 RID: 5169
		private delegate void MarkModifiedDelegate(IntPtr @this);

		// Token: 0x02000436 RID: 1078
		// (Invoke) Token: 0x06001433 RID: 5171
		private delegate MeshTopology GetTopologyImplDelegate(IntPtr @this, int submesh);

		// Token: 0x02000437 RID: 1079
		// (Invoke) Token: 0x06001435 RID: 5173
		private delegate void RecalculateUVDistributionMetricImplDelegate(IntPtr @this, int uvSetIndex, float uvAreaThreshold);

		// Token: 0x02000438 RID: 1080
		// (Invoke) Token: 0x06001437 RID: 5175
		private delegate void RecalculateUVDistributionMetricsImplDelegate(IntPtr @this, float uvAreaThreshold);

		// Token: 0x02000439 RID: 1081
		// (Invoke) Token: 0x06001439 RID: 5177
		private delegate float GetUVDistributionMetricDelegate(IntPtr @this, int uvSetIndex);

		// Token: 0x0200043A RID: 1082
		// (Invoke) Token: 0x0600143B RID: 5179
		private delegate void OptimizeIndexBuffersImplDelegate(IntPtr @this);

		// Token: 0x0200043B RID: 1083
		// (Invoke) Token: 0x0600143D RID: 5181
		private delegate void OptimizeReorderVertexBufferImplDelegate(IntPtr @this);

		// Token: 0x0200043C RID: 1084
		// (Invoke) Token: 0x0600143F RID: 5183
		private delegate void GetVertexAttribute_InjectedDelegate(IntPtr @this, int index, [Out] IntPtr ret);

		// Token: 0x0200043D RID: 1085
		// (Invoke) Token: 0x06001441 RID: 5185
		private delegate void SetSubMesh_InjectedDelegate(IntPtr @this, int index, IntPtr desc, UnityEngine.Rendering.MeshUpdateFlags flags);
	}
}
