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
using Unity.Profiling;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x02000333 RID: 819
	public class UIRenderDevice : Object
	{
		// Token: 0x17000DC0 RID: 3520
		// (get) Token: 0x06002B76 RID: 11126 RVA: 0x000CB74C File Offset: 0x000C994C
		public unsafe uint maxVerticesPerPage
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRenderDevice.NativeMethodInfoPtr_get_maxVerticesPerPage_Internal_get_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000DC1 RID: 3521
		// (get) Token: 0x06002B77 RID: 11127 RVA: 0x000CB79C File Offset: 0x000C999C
		// (set) Token: 0x06002B78 RID: 11128 RVA: 0x000CB7EC File Offset: 0x000C99EC
		public unsafe bool breakBatches
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRenderDevice.NativeMethodInfoPtr_get_breakBatches_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRenderDevice.NativeMethodInfoPtr_set_breakBatches_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002B79 RID: 11129 RVA: 0x000CB840 File Offset: 0x000C9A40
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 668813, RefRangeEnd = 668814, XrefRangeStart = 668812, XrefRangeEnd = 668813, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UIRenderDevice(uint initialVertexCapacity = 0U, uint initialIndexCapacity = 0U)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref initialVertexCapacity;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref initialIndexCapacity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRenderDevice.NativeMethodInfoPtr__ctor_Public_Void_UInt32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B7A RID: 11130 RVA: 0x000CB8B0 File Offset: 0x000C9AB0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 668973, RefRangeEnd = 668974, XrefRangeStart = 668814, XrefRangeEnd = 668973, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UIRenderDevice(uint initialVertexCapacity, uint initialIndexCapacity, bool mockDevice)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref initialVertexCapacity;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref initialIndexCapacity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mockDevice;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRenderDevice.NativeMethodInfoPtr__ctor_Protected_Void_UInt32_UInt32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000DC2 RID: 3522
		// (get) Token: 0x06002B7B RID: 11131 RVA: 0x000CB934 File Offset: 0x000C9B34
		public unsafe static Texture2D defaultShaderInfoTexFloat
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 669034, RefRangeEnd = 669035, XrefRangeStart = 668974, XrefRangeEnd = 669034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRenderDevice.NativeMethodInfoPtr_get_defaultShaderInfoTexFloat_Internal_Static_get_Texture2D_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
			}
		}

		// Token: 0x17000DC3 RID: 3523
		// (get) Token: 0x06002B7C RID: 11132 RVA: 0x000CB97C File Offset: 0x000C9B7C
		public unsafe static Texture2D defaultShaderInfoTexARGB8
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 669083, RefRangeEnd = 669084, XrefRangeStart = 669035, XrefRangeEnd = 669083, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRenderDevice.NativeMethodInfoPtr_get_defaultShaderInfoTexARGB8_Internal_Static_get_Texture2D_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
			}
		}

		// Token: 0x17000DC4 RID: 3524
		// (get) Token: 0x06002B7D RID: 11133 RVA: 0x000CB9C4 File Offset: 0x000C9BC4
		public unsafe static bool vertexTexturingIsAvailable
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 669084, XrefRangeEnd = 669120, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRenderDevice.NativeMethodInfoPtr_get_vertexTexturingIsAvailable_Internal_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000DC5 RID: 3525
		// (get) Token: 0x06002B7E RID: 11134 RVA: 0x000CBA08 File Offset: 0x000C9C08
		public unsafe static bool shaderModelIs35
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 669120, XrefRangeEnd = 669156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRenderDevice.NativeMethodInfoPtr_get_shaderModelIs35_Internal_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002B7F RID: 11135 RVA: 0x000CBA4C File Offset: 0x000C9C4C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 669172, RefRangeEnd = 669173, XrefRangeStart = 669156, XrefRangeEnd = 669172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitVertexDeclaration()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRenderDevice.NativeMethodInfoPtr_InitVertexDeclaration_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B80 RID: 11136 RVA: 0x000CBA90 File Offset: 0x000C9C90
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 669198, RefRangeEnd = 669200, XrefRangeStart = 669173, XrefRangeEnd = 669198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompleteCreation()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRenderDevice.NativeMethodInfoPtr_CompleteCreation_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000DC6 RID: 3526
		// (get) Token: 0x06002B81 RID: 11137 RVA: 0x000CBAD4 File Offset: 0x000C9CD4
		public unsafe bool fullyCreated
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRenderDevice.NativeMethodInfoPtr_get_fullyCreated_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000DC7 RID: 3527
		// (get) Token: 0x06002B82 RID: 11138 RVA: 0x000CBB24 File Offset: 0x000C9D24
		// (set) Token: 0x06002B83 RID: 11139 RVA: 0x000CBB74 File Offset: 0x000C9D74
		public unsafe bool disposed
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRenderDevice.NativeMethodInfoPtr_get_disposed_Protected_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRenderDevice.NativeMethodInfoPtr_set_disposed_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002B84 RID: 11140 RVA: 0x000CBBC8 File Offset: 0x000C9DC8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 669204, RefRangeEnd = 669205, XrefRangeStart = 669200, XrefRangeEnd = 669204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRenderDevice.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B85 RID: 11141 RVA: 0x000CBC0C File Offset: 0x000C9E0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 669205, XrefRangeEnd = 669223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UIRenderDevice.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002B86 RID: 11142 RVA: 0x000CBC6C File Offset: 0x000C9E6C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 669227, RefRangeEnd = 669230, XrefRangeStart = 669223, XrefRangeEnd = 669227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MeshHandle Allocate(uint vertexCount, uint indexCount, out NativeSlice<Vertex> vertexData, out NativeSlice<ushort> indexData, out ushort indexOffset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref vertexCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indexCount;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &indexOffset;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(UIRenderDevice.NativeMethodInfoPtr_Allocate_Public_MeshHandle_UInt32_UInt32_byref_NativeSlice_1_Vertex_byref_NativeSlice_1_UInt16_byref_UInt16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			vertexData = ((intPtr5 == 0) ? null : new NativeSlice(intPtr5));
			IntPtr intPtr6 = intPtr2;
			indexData = ((intPtr6 == 0) ? null : new NativeSlice(intPtr6));
			IntPtr intPtr7 = intPtr3;
			return (intPtr7 != 0) ? Il2CppObjectPool.Get<MeshHandle>(intPtr7) : null;
		}

		// Token: 0x06002B87 RID: 11143 RVA: 0x000CBD5C File Offset: 0x000C9F5C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 669245, RefRangeEnd = 669247, XrefRangeStart = 669230, XrefRangeEnd = 669245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update(MeshHandle mesh, uint vertexCount, out NativeSlice<Vertex> vertexData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mesh);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref vertexCount;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(UIRenderDevice.NativeMethodInfoPtr_Update_Public_Void_MeshHandle_UInt32_byref_NativeSlice_1_Vertex_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			vertexData = ((intPtr4 == 0) ? null : new NativeSlice(intPtr4));
		}

		// Token: 0x06002B88 RID: 11144 RVA: 0x000CBDF8 File Offset: 0x000C9FF8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 669255, RefRangeEnd = 669256, XrefRangeStart = 669247, XrefRangeEnd = 669255, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update(MeshHandle mesh, uint vertexCount, uint indexCount, out NativeSlice<Vertex> vertexData, out NativeSlice<ushort> indexData, out ushort indexOffset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mesh);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref vertexCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indexCount;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &indexOffset;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(UIRenderDevice.NativeMethodInfoPtr_Update_Public_Void_MeshHandle_UInt32_UInt32_byref_NativeSlice_1_Vertex_byref_NativeSlice_1_UInt16_byref_UInt16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			vertexData = ((intPtr5 == 0) ? null : new NativeSlice(intPtr5));
			IntPtr intPtr6 = intPtr2;
			indexData = ((intPtr6 == 0) ? null : new NativeSlice(intPtr6));
		}

		// Token: 0x06002B89 RID: 11145 RVA: 0x000CBEEC File Offset: 0x000CA0EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 669256, XrefRangeEnd = 669266, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateCopyBackIndices(MeshHandle mesh, bool copyBackIndices)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mesh);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref copyBackIndices;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRenderDevice.NativeMethodInfoPtr_UpdateCopyBackIndices_Private_Void_MeshHandle_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B8A RID: 11146 RVA: 0x000CBF58 File Offset: 0x000CA158
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 669266, XrefRangeEnd = 669271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<UIRenderDevice.AllocToUpdate> ActiveUpdatesForMeshHandle(MeshHandle mesh)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mesh);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRenderDevice.NativeMethodInfoPtr_ActiveUpdatesForMeshHandle_Internal_List_1_AllocToUpdate_MeshHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<UIRenderDevice.AllocToUpdate>>(intPtr3) : null;
			}
		}

		// Token: 0x06002B8B RID: 11147 RVA: 0x000CBFC8 File Offset: 0x000CA1C8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 669277, RefRangeEnd = 669279, XrefRangeStart = 669271, XrefRangeEnd = 669277, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryAllocFromPage(Page page, uint vertexCount, uint indexCount, ref Alloc va, ref Alloc ia, bool shortLived)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(page);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref vertexCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indexCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(va);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(ia);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shortLived;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRenderDevice.NativeMethodInfoPtr_TryAllocFromPage_Private_Boolean_Page_UInt32_UInt32_byref_Alloc_byref_Alloc_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002B8C RID: 11148 RVA: 0x000CC09C File Offset: 0x000CA29C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 669344, RefRangeEnd = 669346, XrefRangeStart = 669279, XrefRangeEnd = 669344, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Allocate(MeshHandle meshHandle, uint vertexCount, uint indexCount, out NativeSlice<Vertex> vertexData, out NativeSlice<ushort> indexData, bool shortLived)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(meshHandle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref vertexCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indexCount;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shortLived;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(UIRenderDevice.NativeMethodInfoPtr_Allocate_Private_Void_MeshHandle_UInt32_UInt32_byref_NativeSlice_1_Vertex_byref_NativeSlice_1_UInt16_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			vertexData = ((intPtr5 == 0) ? null : new NativeSlice(intPtr5));
			IntPtr intPtr6 = intPtr2;
			indexData = ((intPtr6 == 0) ? null : new NativeSlice(intPtr6));
		}

		// Token: 0x06002B8D RID: 11149 RVA: 0x000CC18C File Offset: 0x000CA38C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 669406, RefRangeEnd = 669409, XrefRangeStart = 669346, XrefRangeEnd = 669406, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateAfterGPUUsedData(MeshHandle mesh, uint vertexCount, uint indexCount, out NativeSlice<Vertex> vertexData, out NativeSlice<ushort> indexData, out ushort indexOffset, out UIRenderDevice.AllocToUpdate allocToUpdate, bool copyBackIndices)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mesh);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref vertexCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indexCount;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &indexOffset;
			ref IntPtr ptr4 = ref ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr3 = 0;
			ptr4 = &intPtr3;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref copyBackIndices;
			IntPtr intPtr5;
			IntPtr intPtr4 = IL2CPP.il2cpp_runtime_invoke(UIRenderDevice.NativeMethodInfoPtr_UpdateAfterGPUUsedData_Private_Void_MeshHandle_UInt32_UInt32_byref_NativeSlice_1_Vertex_byref_NativeSlice_1_UInt16_byref_UInt16_byref_AllocToUpdate_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr5);
			Il2CppException.RaiseExceptionIfNecessary(intPtr5);
			IntPtr intPtr6 = intPtr;
			vertexData = ((intPtr6 == 0) ? null : new NativeSlice(intPtr6));
			IntPtr intPtr7 = intPtr2;
			indexData = ((intPtr7 == 0) ? null : new NativeSlice(intPtr7));
			IntPtr intPtr8 = intPtr3;
			allocToUpdate = ((intPtr8 == 0) ? null : new UIRenderDevice.AllocToUpdate(intPtr8));
		}

		// Token: 0x06002B8E RID: 11150 RVA: 0x000CC2C0 File Offset: 0x000CA4C0
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 669466, RefRangeEnd = 669473, XrefRangeStart = 669409, XrefRangeEnd = 669466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Free(MeshHandle mesh)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mesh);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRenderDevice.NativeMethodInfoPtr_Free_Public_Void_MeshHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002B8F RID: 11151 RVA: 0x000CC31C File Offset: 0x000CA51C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 669473, XrefRangeEnd = 669481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector4 GetClipSpaceParams()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRenderDevice.NativeMethodInfoPtr_GetClipSpaceParams_Private_Static_Vector4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002B90 RID: 11152 RVA: 0x000CC360 File Offset: 0x000CA560
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 669488, RefRangeEnd = 669489, XrefRangeStart = 669481, XrefRangeEnd = 669488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnFrameRenderingBegin()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRenderDevice.NativeMethodInfoPtr_OnFrameRenderingBegin_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B91 RID: 11153 RVA: 0x000CC3A4 File Offset: 0x000CA5A4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 669489, RefRangeEnd = 669492, XrefRangeStart = 669489, XrefRangeEnd = 669489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static NativeSlice<T> PtrToSlice<T>(void* p, int count) where T : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRenderDevice.MethodInfoStoreGeneric_PtrToSlice_Private_Static_NativeSlice_1_T_ptr_Void_Int32_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new NativeSlice<T>(intPtr);
		}

		// Token: 0x06002B92 RID: 11154 RVA: 0x000CC40C File Offset: 0x000CA60C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 669492, XrefRangeEnd = 669512, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyDrawCommandState(RenderChainCommand cmd, int textureSlot, Material newMat, bool newMatDiffers, bool newFontDiffers, ref UIRenderDevice.EvaluationState st)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref textureSlot;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(newMat);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newMatDiffers;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newFontDiffers;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(st);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRenderDevice.NativeMethodInfoPtr_ApplyDrawCommandState_Private_Void_RenderChainCommand_Int32_Material_Boolean_Boolean_byref_EvaluationState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B93 RID: 11155 RVA: 0x000CC4D0 File Offset: 0x000CA6D0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 669529, RefRangeEnd = 669531, XrefRangeStart = 669512, XrefRangeEnd = 669529, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyBatchState(ref UIRenderDevice.EvaluationState st, bool allowMaterialChange)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(st);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowMaterialChange;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRenderDevice.NativeMethodInfoPtr_ApplyBatchState_Private_Void_byref_EvaluationState_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B94 RID: 11156 RVA: 0x000CC540 File Offset: 0x000CA740
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 669682, RefRangeEnd = 669684, XrefRangeStart = 669531, XrefRangeEnd = 669682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EvaluateChain(RenderChainCommand head, Material initialMat, Material defaultMat, Texture gradientSettings, Texture shaderInfo, float pixelsPerPoint, NativeSlice<Transform3x4> transforms, NativeSlice<Vector4> clipRects, MaterialPropertyBlock stateMatProps, bool allowMaterialChange, ref Exception immediateException)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(head);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(initialMat);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(defaultMat);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(gradientSettings);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(shaderInfo);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pixelsPerPoint;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(transforms));
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(clipRects));
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stateMatProps);
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowMaterialChange;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(immediateException);
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(UIRenderDevice.NativeMethodInfoPtr_EvaluateChain_Public_Void_RenderChainCommand_Material_Material_Texture_Texture_Single_NativeSlice_1_Transform3x4_NativeSlice_1_Vector4_MaterialPropertyBlock_Boolean_byref_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			immediateException = ((intPtr4 == 0) ? null : new Exception(intPtr4));
		}

		// Token: 0x06002B95 RID: 11157 RVA: 0x000CC6AC File Offset: 0x000CA8AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 669684, XrefRangeEnd = 669689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateFenceValue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRenderDevice.NativeMethodInfoPtr_UpdateFenceValue_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B96 RID: 11158 RVA: 0x000CC6F0 File Offset: 0x000CA8F0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 669713, RefRangeEnd = 669715, XrefRangeStart = 669689, XrefRangeEnd = 669713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void KickRanges(DrawBufferRange* ranges, ref int rangesReady, ref int rangesStart, int rangesCount, Page curPage)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ranges);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &rangesReady;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &rangesStart;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangesCount;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(curPage);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRenderDevice.NativeMethodInfoPtr_KickRanges_Private_Void_ptr_DrawBufferRange_byref_Int32_byref_Int32_Int32_Page_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B97 RID: 11159 RVA: 0x000CC79C File Offset: 0x000CA99C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 669726, RefRangeEnd = 669729, XrefRangeStart = 669715, XrefRangeEnd = 669726, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawRanges<I, T>(Utility.GPUBuffer<I> ib, Utility.GPUBuffer<T> vb, NativeSlice<DrawBufferRange> ranges) where I : new() where T : new()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ib);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(vb);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(ranges));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRenderDevice.MethodInfoStoreGeneric_DrawRanges_Private_Void_GPUBuffer_1_I_GPUBuffer_1_T_NativeSlice_1_DrawBufferRange_0<I, T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B98 RID: 11160 RVA: 0x000CC82C File Offset: 0x000CAA2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 669729, XrefRangeEnd = 669736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WaitOnCpuFence(uint fence)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref fence;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRenderDevice.NativeMethodInfoPtr_WaitOnCpuFence_Private_Void_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002B99 RID: 11161 RVA: 0x000CC880 File Offset: 0x000CAA80
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 669830, RefRangeEnd = 669831, XrefRangeStart = 669736, XrefRangeEnd = 669830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AdvanceFrame()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRenderDevice.NativeMethodInfoPtr_AdvanceFrame_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B9A RID: 11162 RVA: 0x000CC8C4 File Offset: 0x000CAAC4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 669844, RefRangeEnd = 669845, XrefRangeStart = 669831, XrefRangeEnd = 669844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PruneUnusedPages()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRenderDevice.NativeMethodInfoPtr_PruneUnusedPages_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B9B RID: 11163 RVA: 0x000CC908 File Offset: 0x000CAB08
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 669879, RefRangeEnd = 669880, XrefRangeStart = 669845, XrefRangeEnd = 669879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PrepareForGfxDeviceRecreate()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRenderDevice.NativeMethodInfoPtr_PrepareForGfxDeviceRecreate_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B9C RID: 11164 RVA: 0x000CC93C File Offset: 0x000CAB3C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 669884, RefRangeEnd = 669885, XrefRangeStart = 669880, XrefRangeEnd = 669884, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WrapUpGfxDeviceRecreate()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRenderDevice.NativeMethodInfoPtr_WrapUpGfxDeviceRecreate_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B9D RID: 11165 RVA: 0x000CC970 File Offset: 0x000CAB70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 669885, XrefRangeEnd = 669893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FlushAllPendingDeviceDisposes()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRenderDevice.NativeMethodInfoPtr_FlushAllPendingDeviceDisposes_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B9E RID: 11166 RVA: 0x000CC9A4 File Offset: 0x000CABA4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 669893, RefRangeEnd = 669894, XrefRangeStart = 669893, XrefRangeEnd = 669893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UIRenderDevice.DrawStatistics GatherDrawStatistics()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRenderDevice.NativeMethodInfoPtr_GatherDrawStatistics_Internal_DrawStatistics_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002B9F RID: 11167 RVA: 0x000CC9F4 File Offset: 0x000CABF4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 669972, RefRangeEnd = 669976, XrefRangeStart = 669894, XrefRangeEnd = 669972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ProcessDeviceFreeQueue()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRenderDevice.NativeMethodInfoPtr_ProcessDeviceFreeQueue_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002BA0 RID: 11168 RVA: 0x000CCA28 File Offset: 0x000CAC28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 669976, XrefRangeEnd = 669980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void OnEngineUpdateGlobal()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRenderDevice.NativeMethodInfoPtr_OnEngineUpdateGlobal_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002BA1 RID: 11169 RVA: 0x000CCA5C File Offset: 0x000CAC5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 669980, XrefRangeEnd = 669985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void OnFlushPendingResources()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRenderDevice.NativeMethodInfoPtr_OnFlushPendingResources_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002BA2 RID: 11170 RVA: 0x000CCA90 File Offset: 0x000CAC90
		// Note: this type is marked as 'beforefieldinit'.
		static UIRenderDevice()
		{
			Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.UIR", "UIRenderDevice");
			UIRenderDevice.NativeFieldInfoPtr_m_MockDevice = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, "m_MockDevice");
			UIRenderDevice.NativeFieldInfoPtr_m_DefaultStencilState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, "m_DefaultStencilState");
			UIRenderDevice.NativeFieldInfoPtr_m_VertexDecl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, "m_VertexDecl");
			UIRenderDevice.NativeFieldInfoPtr_m_FirstPage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, "m_FirstPage");
			UIRenderDevice.NativeFieldInfoPtr_m_NextPageVertexCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, "m_NextPageVertexCount");
			UIRenderDevice.NativeFieldInfoPtr_m_LargeMeshVertexCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, "m_LargeMeshVertexCount");
			UIRenderDevice.NativeFieldInfoPtr_m_IndexToVertexCountRatio = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, "m_IndexToVertexCountRatio");
			UIRenderDevice.NativeFieldInfoPtr_m_DeferredFrees = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, "m_DeferredFrees");
			UIRenderDevice.NativeFieldInfoPtr_m_Updates = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, "m_Updates");
			UIRenderDevice.NativeFieldInfoPtr_m_Fences = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, "m_Fences");
			UIRenderDevice.NativeFieldInfoPtr_m_StandardMatProps = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, "m_StandardMatProps");
			UIRenderDevice.NativeFieldInfoPtr_m_FrameIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, "m_FrameIndex");
			UIRenderDevice.NativeFieldInfoPtr_m_NextUpdateID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, "m_NextUpdateID");
			UIRenderDevice.NativeFieldInfoPtr_m_DrawStats = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, "m_DrawStats");
			UIRenderDevice.NativeFieldInfoPtr_m_MeshHandles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, "m_MeshHandles");
			UIRenderDevice.NativeFieldInfoPtr_m_DrawParams = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, "m_DrawParams");
			UIRenderDevice.NativeFieldInfoPtr_m_TextureSlotManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, "m_TextureSlotManager");
			UIRenderDevice.NativeFieldInfoPtr_m_DeviceFreeQueue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, "m_DeviceFreeQueue");
			UIRenderDevice.NativeFieldInfoPtr_m_ActiveDeviceCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, "m_ActiveDeviceCount");
			UIRenderDevice.NativeFieldInfoPtr_m_SubscribedToNotifications = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, "m_SubscribedToNotifications");
			UIRenderDevice.NativeFieldInfoPtr_m_SynchronousFree = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, "m_SynchronousFree");
			UIRenderDevice.NativeFieldInfoPtr_s_FontTexPropID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, "s_FontTexPropID");
			UIRenderDevice.NativeFieldInfoPtr_s_FontTexSDFScaleID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, "s_FontTexSDFScaleID");
			UIRenderDevice.NativeFieldInfoPtr_s_GradientSettingsTexID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, "s_GradientSettingsTexID");
			UIRenderDevice.NativeFieldInfoPtr_s_ShaderInfoTexID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, "s_ShaderInfoTexID");
			UIRenderDevice.NativeFieldInfoPtr_s_TransformsPropID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, "s_TransformsPropID");
			UIRenderDevice.NativeFieldInfoPtr_s_ClipRectsPropID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, "s_ClipRectsPropID");
			UIRenderDevice.NativeFieldInfoPtr_s_ClipSpaceParamsID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, "s_ClipSpaceParamsID");
			UIRenderDevice.NativeFieldInfoPtr_s_MarkerAllocate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, "s_MarkerAllocate");
			UIRenderDevice.NativeFieldInfoPtr_s_MarkerFree = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, "s_MarkerFree");
			UIRenderDevice.NativeFieldInfoPtr_s_MarkerAdvanceFrame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, "s_MarkerAdvanceFrame");
			UIRenderDevice.NativeFieldInfoPtr_s_MarkerFence = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, "s_MarkerFence");
			UIRenderDevice.NativeFieldInfoPtr_s_MarkerBeforeDraw = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, "s_MarkerBeforeDraw");
			UIRenderDevice.NativeFieldInfoPtr_s_VertexTexturingIsAvailable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, "s_VertexTexturingIsAvailable");
			UIRenderDevice.NativeFieldInfoPtr_s_ShaderModelIs35 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, "s_ShaderModelIs35");
			UIRenderDevice.NativeFieldInfoPtr_field_Private_UInt32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, "<maxVerticesPerPage>k__BackingField");
			UIRenderDevice.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, "<breakBatches>k__BackingField");
			UIRenderDevice.NativeFieldInfoPtr_s_DefaultShaderInfoTexFloat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, "s_DefaultShaderInfoTexFloat");
			UIRenderDevice.NativeFieldInfoPtr_s_DefaultShaderInfoTexARGB8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, "s_DefaultShaderInfoTexARGB8");
			UIRenderDevice.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, "<disposed>k__BackingField");
			UIRenderDevice.NativeMethodInfoPtr_get_maxVerticesPerPage_Internal_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, 100668222);
			UIRenderDevice.NativeMethodInfoPtr_get_breakBatches_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, 100668223);
			UIRenderDevice.NativeMethodInfoPtr_set_breakBatches_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, 100668224);
			UIRenderDevice.NativeMethodInfoPtr__ctor_Public_Void_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, 100668226);
			UIRenderDevice.NativeMethodInfoPtr__ctor_Protected_Void_UInt32_UInt32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, 100668227);
			UIRenderDevice.NativeMethodInfoPtr_get_defaultShaderInfoTexFloat_Internal_Static_get_Texture2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, 100668228);
			UIRenderDevice.NativeMethodInfoPtr_get_defaultShaderInfoTexARGB8_Internal_Static_get_Texture2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, 100668229);
			UIRenderDevice.NativeMethodInfoPtr_get_vertexTexturingIsAvailable_Internal_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, 100668230);
			UIRenderDevice.NativeMethodInfoPtr_get_shaderModelIs35_Internal_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, 100668231);
			UIRenderDevice.NativeMethodInfoPtr_InitVertexDeclaration_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, 100668232);
			UIRenderDevice.NativeMethodInfoPtr_CompleteCreation_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, 100668233);
			UIRenderDevice.NativeMethodInfoPtr_get_fullyCreated_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, 100668234);
			UIRenderDevice.NativeMethodInfoPtr_get_disposed_Protected_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, 100668235);
			UIRenderDevice.NativeMethodInfoPtr_set_disposed_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, 100668236);
			UIRenderDevice.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, 100668237);
			UIRenderDevice.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, 100668238);
			UIRenderDevice.NativeMethodInfoPtr_Allocate_Public_MeshHandle_UInt32_UInt32_byref_NativeSlice_1_Vertex_byref_NativeSlice_1_UInt16_byref_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, 100668239);
			UIRenderDevice.NativeMethodInfoPtr_Update_Public_Void_MeshHandle_UInt32_byref_NativeSlice_1_Vertex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, 100668240);
			UIRenderDevice.NativeMethodInfoPtr_Update_Public_Void_MeshHandle_UInt32_UInt32_byref_NativeSlice_1_Vertex_byref_NativeSlice_1_UInt16_byref_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, 100668241);
			UIRenderDevice.NativeMethodInfoPtr_UpdateCopyBackIndices_Private_Void_MeshHandle_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, 100668242);
			UIRenderDevice.NativeMethodInfoPtr_ActiveUpdatesForMeshHandle_Internal_List_1_AllocToUpdate_MeshHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, 100668243);
			UIRenderDevice.NativeMethodInfoPtr_TryAllocFromPage_Private_Boolean_Page_UInt32_UInt32_byref_Alloc_byref_Alloc_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, 100668244);
			UIRenderDevice.NativeMethodInfoPtr_Allocate_Private_Void_MeshHandle_UInt32_UInt32_byref_NativeSlice_1_Vertex_byref_NativeSlice_1_UInt16_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, 100668245);
			UIRenderDevice.NativeMethodInfoPtr_UpdateAfterGPUUsedData_Private_Void_MeshHandle_UInt32_UInt32_byref_NativeSlice_1_Vertex_byref_NativeSlice_1_UInt16_byref_UInt16_byref_AllocToUpdate_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, 100668246);
			UIRenderDevice.NativeMethodInfoPtr_Free_Public_Void_MeshHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, 100668247);
			UIRenderDevice.NativeMethodInfoPtr_GetClipSpaceParams_Private_Static_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, 100668248);
			UIRenderDevice.NativeMethodInfoPtr_OnFrameRenderingBegin_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, 100668249);
			UIRenderDevice.NativeMethodInfoPtr_PtrToSlice_Private_Static_NativeSlice_1_T_ptr_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, 100668250);
			UIRenderDevice.NativeMethodInfoPtr_ApplyDrawCommandState_Private_Void_RenderChainCommand_Int32_Material_Boolean_Boolean_byref_EvaluationState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, 100668251);
			UIRenderDevice.NativeMethodInfoPtr_ApplyBatchState_Private_Void_byref_EvaluationState_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, 100668252);
			UIRenderDevice.NativeMethodInfoPtr_EvaluateChain_Public_Void_RenderChainCommand_Material_Material_Texture_Texture_Single_NativeSlice_1_Transform3x4_NativeSlice_1_Vector4_MaterialPropertyBlock_Boolean_byref_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, 100668253);
			UIRenderDevice.NativeMethodInfoPtr_UpdateFenceValue_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, 100668254);
			UIRenderDevice.NativeMethodInfoPtr_KickRanges_Private_Void_ptr_DrawBufferRange_byref_Int32_byref_Int32_Int32_Page_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, 100668255);
			UIRenderDevice.NativeMethodInfoPtr_DrawRanges_Private_Void_GPUBuffer_1_I_GPUBuffer_1_T_NativeSlice_1_DrawBufferRange_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, 100668256);
			UIRenderDevice.NativeMethodInfoPtr_WaitOnCpuFence_Private_Void_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, 100668257);
			UIRenderDevice.NativeMethodInfoPtr_AdvanceFrame_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, 100668258);
			UIRenderDevice.NativeMethodInfoPtr_PruneUnusedPages_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, 100668259);
			UIRenderDevice.NativeMethodInfoPtr_PrepareForGfxDeviceRecreate_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, 100668260);
			UIRenderDevice.NativeMethodInfoPtr_WrapUpGfxDeviceRecreate_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, 100668261);
			UIRenderDevice.NativeMethodInfoPtr_FlushAllPendingDeviceDisposes_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, 100668262);
			UIRenderDevice.NativeMethodInfoPtr_GatherDrawStatistics_Internal_DrawStatistics_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, 100668263);
			UIRenderDevice.NativeMethodInfoPtr_ProcessDeviceFreeQueue_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, 100668264);
			UIRenderDevice.NativeMethodInfoPtr_OnEngineUpdateGlobal_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, 100668265);
			UIRenderDevice.NativeMethodInfoPtr_OnFlushPendingResources_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, 100668266);
		}

		// Token: 0x06002BA3 RID: 11171 RVA: 0x000022B4 File Offset: 0x000004B4
		public UIRenderDevice(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000D98 RID: 3480
		// (get) Token: 0x06002BA4 RID: 11172 RVA: 0x000CD148 File Offset: 0x000CB348
		// (set) Token: 0x06002BA5 RID: 11173 RVA: 0x000CD170 File Offset: 0x000CB370
		public unsafe bool m_MockDevice
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.NativeFieldInfoPtr_m_MockDevice);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.NativeFieldInfoPtr_m_MockDevice)) = value;
			}
		}

		// Token: 0x17000D99 RID: 3481
		// (get) Token: 0x06002BA6 RID: 11174 RVA: 0x000CD194 File Offset: 0x000CB394
		// (set) Token: 0x06002BA7 RID: 11175 RVA: 0x000CD1BC File Offset: 0x000CB3BC
		public unsafe IntPtr m_DefaultStencilState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.NativeFieldInfoPtr_m_DefaultStencilState);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.NativeFieldInfoPtr_m_DefaultStencilState)) = value;
			}
		}

		// Token: 0x17000D9A RID: 3482
		// (get) Token: 0x06002BA8 RID: 11176 RVA: 0x000CD1E0 File Offset: 0x000CB3E0
		// (set) Token: 0x06002BA9 RID: 11177 RVA: 0x000CD208 File Offset: 0x000CB408
		public unsafe IntPtr m_VertexDecl
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.NativeFieldInfoPtr_m_VertexDecl);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.NativeFieldInfoPtr_m_VertexDecl)) = value;
			}
		}

		// Token: 0x17000D9B RID: 3483
		// (get) Token: 0x06002BAA RID: 11178 RVA: 0x000CD22C File Offset: 0x000CB42C
		// (set) Token: 0x06002BAB RID: 11179 RVA: 0x000CD260 File Offset: 0x000CB460
		public unsafe Page m_FirstPage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.NativeFieldInfoPtr_m_FirstPage);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Page>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.NativeFieldInfoPtr_m_FirstPage), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D9C RID: 3484
		// (get) Token: 0x06002BAC RID: 11180 RVA: 0x000CD288 File Offset: 0x000CB488
		// (set) Token: 0x06002BAD RID: 11181 RVA: 0x000CD2B0 File Offset: 0x000CB4B0
		public unsafe uint m_NextPageVertexCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.NativeFieldInfoPtr_m_NextPageVertexCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.NativeFieldInfoPtr_m_NextPageVertexCount)) = value;
			}
		}

		// Token: 0x17000D9D RID: 3485
		// (get) Token: 0x06002BAE RID: 11182 RVA: 0x000CD2D4 File Offset: 0x000CB4D4
		// (set) Token: 0x06002BAF RID: 11183 RVA: 0x000CD2FC File Offset: 0x000CB4FC
		public unsafe uint m_LargeMeshVertexCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.NativeFieldInfoPtr_m_LargeMeshVertexCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.NativeFieldInfoPtr_m_LargeMeshVertexCount)) = value;
			}
		}

		// Token: 0x17000D9E RID: 3486
		// (get) Token: 0x06002BB0 RID: 11184 RVA: 0x000CD320 File Offset: 0x000CB520
		// (set) Token: 0x06002BB1 RID: 11185 RVA: 0x000CD348 File Offset: 0x000CB548
		public unsafe float m_IndexToVertexCountRatio
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.NativeFieldInfoPtr_m_IndexToVertexCountRatio);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.NativeFieldInfoPtr_m_IndexToVertexCountRatio)) = value;
			}
		}

		// Token: 0x17000D9F RID: 3487
		// (get) Token: 0x06002BB2 RID: 11186 RVA: 0x000CD36C File Offset: 0x000CB56C
		// (set) Token: 0x06002BB3 RID: 11187 RVA: 0x000CD3A0 File Offset: 0x000CB5A0
		public unsafe List<List<UIRenderDevice.AllocToFree>> m_DeferredFrees
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.NativeFieldInfoPtr_m_DeferredFrees);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<List<UIRenderDevice.AllocToFree>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.NativeFieldInfoPtr_m_DeferredFrees), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DA0 RID: 3488
		// (get) Token: 0x06002BB4 RID: 11188 RVA: 0x000CD3C8 File Offset: 0x000CB5C8
		// (set) Token: 0x06002BB5 RID: 11189 RVA: 0x000CD3FC File Offset: 0x000CB5FC
		public unsafe List<List<UIRenderDevice.AllocToUpdate>> m_Updates
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.NativeFieldInfoPtr_m_Updates);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<List<UIRenderDevice.AllocToUpdate>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.NativeFieldInfoPtr_m_Updates), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DA1 RID: 3489
		// (get) Token: 0x06002BB6 RID: 11190 RVA: 0x000CD424 File Offset: 0x000CB624
		// (set) Token: 0x06002BB7 RID: 11191 RVA: 0x000CD458 File Offset: 0x000CB658
		public unsafe Il2CppStructArray<uint> m_Fences
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.NativeFieldInfoPtr_m_Fences);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<uint>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.NativeFieldInfoPtr_m_Fences), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DA2 RID: 3490
		// (get) Token: 0x06002BB8 RID: 11192 RVA: 0x000CD480 File Offset: 0x000CB680
		// (set) Token: 0x06002BB9 RID: 11193 RVA: 0x000CD4B4 File Offset: 0x000CB6B4
		public unsafe MaterialPropertyBlock m_StandardMatProps
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.NativeFieldInfoPtr_m_StandardMatProps);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MaterialPropertyBlock>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.NativeFieldInfoPtr_m_StandardMatProps), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DA3 RID: 3491
		// (get) Token: 0x06002BBA RID: 11194 RVA: 0x000CD4DC File Offset: 0x000CB6DC
		// (set) Token: 0x06002BBB RID: 11195 RVA: 0x000CD504 File Offset: 0x000CB704
		public unsafe uint m_FrameIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.NativeFieldInfoPtr_m_FrameIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.NativeFieldInfoPtr_m_FrameIndex)) = value;
			}
		}

		// Token: 0x17000DA4 RID: 3492
		// (get) Token: 0x06002BBC RID: 11196 RVA: 0x000CD528 File Offset: 0x000CB728
		// (set) Token: 0x06002BBD RID: 11197 RVA: 0x000CD550 File Offset: 0x000CB750
		public unsafe uint m_NextUpdateID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.NativeFieldInfoPtr_m_NextUpdateID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.NativeFieldInfoPtr_m_NextUpdateID)) = value;
			}
		}

		// Token: 0x17000DA5 RID: 3493
		// (get) Token: 0x06002BBE RID: 11198 RVA: 0x000CD574 File Offset: 0x000CB774
		// (set) Token: 0x06002BBF RID: 11199 RVA: 0x000CD59C File Offset: 0x000CB79C
		public unsafe UIRenderDevice.DrawStatistics m_DrawStats
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.NativeFieldInfoPtr_m_DrawStats);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.NativeFieldInfoPtr_m_DrawStats)) = value;
			}
		}

		// Token: 0x17000DA6 RID: 3494
		// (get) Token: 0x06002BC0 RID: 11200 RVA: 0x000CD5C0 File Offset: 0x000CB7C0
		// (set) Token: 0x06002BC1 RID: 11201 RVA: 0x000CD5F4 File Offset: 0x000CB7F4
		public unsafe LinkedPool<MeshHandle> m_MeshHandles
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.NativeFieldInfoPtr_m_MeshHandles);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LinkedPool<MeshHandle>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.NativeFieldInfoPtr_m_MeshHandles), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DA7 RID: 3495
		// (get) Token: 0x06002BC2 RID: 11202 RVA: 0x000CD61C File Offset: 0x000CB81C
		// (set) Token: 0x06002BC3 RID: 11203 RVA: 0x000CD650 File Offset: 0x000CB850
		public unsafe DrawParams m_DrawParams
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.NativeFieldInfoPtr_m_DrawParams);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DrawParams>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.NativeFieldInfoPtr_m_DrawParams), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DA8 RID: 3496
		// (get) Token: 0x06002BC4 RID: 11204 RVA: 0x000CD678 File Offset: 0x000CB878
		// (set) Token: 0x06002BC5 RID: 11205 RVA: 0x000CD6AC File Offset: 0x000CB8AC
		public unsafe TextureSlotManager m_TextureSlotManager
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.NativeFieldInfoPtr_m_TextureSlotManager);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextureSlotManager>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.NativeFieldInfoPtr_m_TextureSlotManager), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DA9 RID: 3497
		// (get) Token: 0x06002BC6 RID: 11206 RVA: 0x000CD6D4 File Offset: 0x000CB8D4
		// (set) Token: 0x06002BC7 RID: 11207 RVA: 0x000CD6FF File Offset: 0x000CB8FF
		public unsafe static LinkedList<UIRenderDevice.DeviceToFree> m_DeviceFreeQueue
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UIRenderDevice.NativeFieldInfoPtr_m_DeviceFreeQueue, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LinkedList<UIRenderDevice.DeviceToFree>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIRenderDevice.NativeFieldInfoPtr_m_DeviceFreeQueue, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DAA RID: 3498
		// (get) Token: 0x06002BC8 RID: 11208 RVA: 0x000CD714 File Offset: 0x000CB914
		// (set) Token: 0x06002BC9 RID: 11209 RVA: 0x000CD732 File Offset: 0x000CB932
		public unsafe static int m_ActiveDeviceCount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(UIRenderDevice.NativeFieldInfoPtr_m_ActiveDeviceCount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIRenderDevice.NativeFieldInfoPtr_m_ActiveDeviceCount, (void*)(&value));
			}
		}

		// Token: 0x17000DAB RID: 3499
		// (get) Token: 0x06002BCA RID: 11210 RVA: 0x000CD744 File Offset: 0x000CB944
		// (set) Token: 0x06002BCB RID: 11211 RVA: 0x000CD762 File Offset: 0x000CB962
		public unsafe static bool m_SubscribedToNotifications
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(UIRenderDevice.NativeFieldInfoPtr_m_SubscribedToNotifications, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIRenderDevice.NativeFieldInfoPtr_m_SubscribedToNotifications, (void*)(&value));
			}
		}

		// Token: 0x17000DAC RID: 3500
		// (get) Token: 0x06002BCC RID: 11212 RVA: 0x000CD774 File Offset: 0x000CB974
		// (set) Token: 0x06002BCD RID: 11213 RVA: 0x000CD792 File Offset: 0x000CB992
		public unsafe static bool m_SynchronousFree
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(UIRenderDevice.NativeFieldInfoPtr_m_SynchronousFree, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIRenderDevice.NativeFieldInfoPtr_m_SynchronousFree, (void*)(&value));
			}
		}

		// Token: 0x17000DAD RID: 3501
		// (get) Token: 0x06002BCE RID: 11214 RVA: 0x000CD7A4 File Offset: 0x000CB9A4
		// (set) Token: 0x06002BCF RID: 11215 RVA: 0x000CD7C2 File Offset: 0x000CB9C2
		public unsafe static int s_FontTexPropID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(UIRenderDevice.NativeFieldInfoPtr_s_FontTexPropID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIRenderDevice.NativeFieldInfoPtr_s_FontTexPropID, (void*)(&value));
			}
		}

		// Token: 0x17000DAE RID: 3502
		// (get) Token: 0x06002BD0 RID: 11216 RVA: 0x000CD7D4 File Offset: 0x000CB9D4
		// (set) Token: 0x06002BD1 RID: 11217 RVA: 0x000CD7F2 File Offset: 0x000CB9F2
		public unsafe static int s_FontTexSDFScaleID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(UIRenderDevice.NativeFieldInfoPtr_s_FontTexSDFScaleID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIRenderDevice.NativeFieldInfoPtr_s_FontTexSDFScaleID, (void*)(&value));
			}
		}

		// Token: 0x17000DAF RID: 3503
		// (get) Token: 0x06002BD2 RID: 11218 RVA: 0x000CD804 File Offset: 0x000CBA04
		// (set) Token: 0x06002BD3 RID: 11219 RVA: 0x000CD822 File Offset: 0x000CBA22
		public unsafe static int s_GradientSettingsTexID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(UIRenderDevice.NativeFieldInfoPtr_s_GradientSettingsTexID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIRenderDevice.NativeFieldInfoPtr_s_GradientSettingsTexID, (void*)(&value));
			}
		}

		// Token: 0x17000DB0 RID: 3504
		// (get) Token: 0x06002BD4 RID: 11220 RVA: 0x000CD834 File Offset: 0x000CBA34
		// (set) Token: 0x06002BD5 RID: 11221 RVA: 0x000CD852 File Offset: 0x000CBA52
		public unsafe static int s_ShaderInfoTexID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(UIRenderDevice.NativeFieldInfoPtr_s_ShaderInfoTexID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIRenderDevice.NativeFieldInfoPtr_s_ShaderInfoTexID, (void*)(&value));
			}
		}

		// Token: 0x17000DB1 RID: 3505
		// (get) Token: 0x06002BD6 RID: 11222 RVA: 0x000CD864 File Offset: 0x000CBA64
		// (set) Token: 0x06002BD7 RID: 11223 RVA: 0x000CD882 File Offset: 0x000CBA82
		public unsafe static int s_TransformsPropID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(UIRenderDevice.NativeFieldInfoPtr_s_TransformsPropID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIRenderDevice.NativeFieldInfoPtr_s_TransformsPropID, (void*)(&value));
			}
		}

		// Token: 0x17000DB2 RID: 3506
		// (get) Token: 0x06002BD8 RID: 11224 RVA: 0x000CD894 File Offset: 0x000CBA94
		// (set) Token: 0x06002BD9 RID: 11225 RVA: 0x000CD8B2 File Offset: 0x000CBAB2
		public unsafe static int s_ClipRectsPropID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(UIRenderDevice.NativeFieldInfoPtr_s_ClipRectsPropID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIRenderDevice.NativeFieldInfoPtr_s_ClipRectsPropID, (void*)(&value));
			}
		}

		// Token: 0x17000DB3 RID: 3507
		// (get) Token: 0x06002BDA RID: 11226 RVA: 0x000CD8C4 File Offset: 0x000CBAC4
		// (set) Token: 0x06002BDB RID: 11227 RVA: 0x000CD8E2 File Offset: 0x000CBAE2
		public unsafe static int s_ClipSpaceParamsID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(UIRenderDevice.NativeFieldInfoPtr_s_ClipSpaceParamsID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIRenderDevice.NativeFieldInfoPtr_s_ClipSpaceParamsID, (void*)(&value));
			}
		}

		// Token: 0x17000DB4 RID: 3508
		// (get) Token: 0x06002BDC RID: 11228 RVA: 0x000CD8F4 File Offset: 0x000CBAF4
		// (set) Token: 0x06002BDD RID: 11229 RVA: 0x000CD912 File Offset: 0x000CBB12
		public unsafe static ProfilerMarker s_MarkerAllocate
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(UIRenderDevice.NativeFieldInfoPtr_s_MarkerAllocate, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIRenderDevice.NativeFieldInfoPtr_s_MarkerAllocate, (void*)(&value));
			}
		}

		// Token: 0x17000DB5 RID: 3509
		// (get) Token: 0x06002BDE RID: 11230 RVA: 0x000CD924 File Offset: 0x000CBB24
		// (set) Token: 0x06002BDF RID: 11231 RVA: 0x000CD942 File Offset: 0x000CBB42
		public unsafe static ProfilerMarker s_MarkerFree
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(UIRenderDevice.NativeFieldInfoPtr_s_MarkerFree, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIRenderDevice.NativeFieldInfoPtr_s_MarkerFree, (void*)(&value));
			}
		}

		// Token: 0x17000DB6 RID: 3510
		// (get) Token: 0x06002BE0 RID: 11232 RVA: 0x000CD954 File Offset: 0x000CBB54
		// (set) Token: 0x06002BE1 RID: 11233 RVA: 0x000CD972 File Offset: 0x000CBB72
		public unsafe static ProfilerMarker s_MarkerAdvanceFrame
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(UIRenderDevice.NativeFieldInfoPtr_s_MarkerAdvanceFrame, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIRenderDevice.NativeFieldInfoPtr_s_MarkerAdvanceFrame, (void*)(&value));
			}
		}

		// Token: 0x17000DB7 RID: 3511
		// (get) Token: 0x06002BE2 RID: 11234 RVA: 0x000CD984 File Offset: 0x000CBB84
		// (set) Token: 0x06002BE3 RID: 11235 RVA: 0x000CD9A2 File Offset: 0x000CBBA2
		public unsafe static ProfilerMarker s_MarkerFence
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(UIRenderDevice.NativeFieldInfoPtr_s_MarkerFence, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIRenderDevice.NativeFieldInfoPtr_s_MarkerFence, (void*)(&value));
			}
		}

		// Token: 0x17000DB8 RID: 3512
		// (get) Token: 0x06002BE4 RID: 11236 RVA: 0x000CD9B4 File Offset: 0x000CBBB4
		// (set) Token: 0x06002BE5 RID: 11237 RVA: 0x000CD9D2 File Offset: 0x000CBBD2
		public unsafe static ProfilerMarker s_MarkerBeforeDraw
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(UIRenderDevice.NativeFieldInfoPtr_s_MarkerBeforeDraw, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIRenderDevice.NativeFieldInfoPtr_s_MarkerBeforeDraw, (void*)(&value));
			}
		}

		// Token: 0x17000DB9 RID: 3513
		// (get) Token: 0x06002BE6 RID: 11238 RVA: 0x000CD9E4 File Offset: 0x000CBBE4
		// (set) Token: 0x06002BE7 RID: 11239 RVA: 0x000CDA27 File Offset: 0x000CBC27
		public unsafe static Nullable<bool> s_VertexTexturingIsAvailable
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<bool>>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(UIRenderDevice.NativeFieldInfoPtr_s_VertexTexturingIsAvailable, intPtr);
				return new Nullable<bool>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<bool>>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIRenderDevice.NativeFieldInfoPtr_s_VertexTexturingIsAvailable, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x17000DBA RID: 3514
		// (get) Token: 0x06002BE8 RID: 11240 RVA: 0x000CDA44 File Offset: 0x000CBC44
		// (set) Token: 0x06002BE9 RID: 11241 RVA: 0x000CDA87 File Offset: 0x000CBC87
		public unsafe static Nullable<bool> s_ShaderModelIs35
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<bool>>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(UIRenderDevice.NativeFieldInfoPtr_s_ShaderModelIs35, intPtr);
				return new Nullable<bool>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<bool>>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIRenderDevice.NativeFieldInfoPtr_s_ShaderModelIs35, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x17000DBB RID: 3515
		// (get) Token: 0x06002BEA RID: 11242 RVA: 0x000CDAA4 File Offset: 0x000CBCA4
		// (set) Token: 0x06002BEB RID: 11243 RVA: 0x000CDACC File Offset: 0x000CBCCC
		public unsafe uint field_Private_UInt32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.NativeFieldInfoPtr_field_Private_UInt32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.NativeFieldInfoPtr_field_Private_UInt32_0)) = value;
			}
		}

		// Token: 0x17000DBC RID: 3516
		// (get) Token: 0x06002BEC RID: 11244 RVA: 0x000CDAF0 File Offset: 0x000CBCF0
		// (set) Token: 0x06002BED RID: 11245 RVA: 0x000CDB18 File Offset: 0x000CBD18
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x17000DBD RID: 3517
		// (get) Token: 0x06002BEE RID: 11246 RVA: 0x000CDB3C File Offset: 0x000CBD3C
		// (set) Token: 0x06002BEF RID: 11247 RVA: 0x000CDB67 File Offset: 0x000CBD67
		public unsafe static Texture2D s_DefaultShaderInfoTexFloat
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UIRenderDevice.NativeFieldInfoPtr_s_DefaultShaderInfoTexFloat, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIRenderDevice.NativeFieldInfoPtr_s_DefaultShaderInfoTexFloat, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DBE RID: 3518
		// (get) Token: 0x06002BF0 RID: 11248 RVA: 0x000CDB7C File Offset: 0x000CBD7C
		// (set) Token: 0x06002BF1 RID: 11249 RVA: 0x000CDBA7 File Offset: 0x000CBDA7
		public unsafe static Texture2D s_DefaultShaderInfoTexARGB8
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UIRenderDevice.NativeFieldInfoPtr_s_DefaultShaderInfoTexARGB8, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIRenderDevice.NativeFieldInfoPtr_s_DefaultShaderInfoTexARGB8, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DBF RID: 3519
		// (get) Token: 0x06002BF2 RID: 11250 RVA: 0x000CDBBC File Offset: 0x000CBDBC
		// (set) Token: 0x06002BF3 RID: 11251 RVA: 0x000CDBE4 File Offset: 0x000CBDE4
		public unsafe bool field_Private_Boolean_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.NativeFieldInfoPtr_field_Private_Boolean_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
			}
		}

		// Token: 0x06002BF4 RID: 11252 RVA: 0x000CDC05 File Offset: 0x000CBE05
		public void DisposeImmediate()
		{
			Debug.Assert(!UIRenderDevice.m_SynchronousFree);
			UIRenderDevice.m_SynchronousFree = true;
			this.Dispose();
			UIRenderDevice.m_SynchronousFree = false;
		}

		// Token: 0x06002BF5 RID: 11253 RVA: 0x000CDC2C File Offset: 0x000CBE2C
		public void WaitOnAllCpuFences()
		{
			for (int i = 0; i < this.m_Fences.Length; i++)
			{
				this.WaitOnCpuFence(this.m_Fences[i]);
			}
		}

		// Token: 0x04001E5A RID: 7770
		private static readonly IntPtr NativeFieldInfoPtr_m_MockDevice;

		// Token: 0x04001E5B RID: 7771
		private static readonly IntPtr NativeFieldInfoPtr_m_DefaultStencilState;

		// Token: 0x04001E5C RID: 7772
		private static readonly IntPtr NativeFieldInfoPtr_m_VertexDecl;

		// Token: 0x04001E5D RID: 7773
		private static readonly IntPtr NativeFieldInfoPtr_m_FirstPage;

		// Token: 0x04001E5E RID: 7774
		private static readonly IntPtr NativeFieldInfoPtr_m_NextPageVertexCount;

		// Token: 0x04001E5F RID: 7775
		private static readonly IntPtr NativeFieldInfoPtr_m_LargeMeshVertexCount;

		// Token: 0x04001E60 RID: 7776
		private static readonly IntPtr NativeFieldInfoPtr_m_IndexToVertexCountRatio;

		// Token: 0x04001E61 RID: 7777
		private static readonly IntPtr NativeFieldInfoPtr_m_DeferredFrees;

		// Token: 0x04001E62 RID: 7778
		private static readonly IntPtr NativeFieldInfoPtr_m_Updates;

		// Token: 0x04001E63 RID: 7779
		private static readonly IntPtr NativeFieldInfoPtr_m_Fences;

		// Token: 0x04001E64 RID: 7780
		private static readonly IntPtr NativeFieldInfoPtr_m_StandardMatProps;

		// Token: 0x04001E65 RID: 7781
		private static readonly IntPtr NativeFieldInfoPtr_m_FrameIndex;

		// Token: 0x04001E66 RID: 7782
		private static readonly IntPtr NativeFieldInfoPtr_m_NextUpdateID;

		// Token: 0x04001E67 RID: 7783
		private static readonly IntPtr NativeFieldInfoPtr_m_DrawStats;

		// Token: 0x04001E68 RID: 7784
		private static readonly IntPtr NativeFieldInfoPtr_m_MeshHandles;

		// Token: 0x04001E69 RID: 7785
		private static readonly IntPtr NativeFieldInfoPtr_m_DrawParams;

		// Token: 0x04001E6A RID: 7786
		private static readonly IntPtr NativeFieldInfoPtr_m_TextureSlotManager;

		// Token: 0x04001E6B RID: 7787
		private static readonly IntPtr NativeFieldInfoPtr_m_DeviceFreeQueue;

		// Token: 0x04001E6C RID: 7788
		private static readonly IntPtr NativeFieldInfoPtr_m_ActiveDeviceCount;

		// Token: 0x04001E6D RID: 7789
		private static readonly IntPtr NativeFieldInfoPtr_m_SubscribedToNotifications;

		// Token: 0x04001E6E RID: 7790
		private static readonly IntPtr NativeFieldInfoPtr_m_SynchronousFree;

		// Token: 0x04001E6F RID: 7791
		private static readonly IntPtr NativeFieldInfoPtr_s_FontTexPropID;

		// Token: 0x04001E70 RID: 7792
		private static readonly IntPtr NativeFieldInfoPtr_s_FontTexSDFScaleID;

		// Token: 0x04001E71 RID: 7793
		private static readonly IntPtr NativeFieldInfoPtr_s_GradientSettingsTexID;

		// Token: 0x04001E72 RID: 7794
		private static readonly IntPtr NativeFieldInfoPtr_s_ShaderInfoTexID;

		// Token: 0x04001E73 RID: 7795
		private static readonly IntPtr NativeFieldInfoPtr_s_TransformsPropID;

		// Token: 0x04001E74 RID: 7796
		private static readonly IntPtr NativeFieldInfoPtr_s_ClipRectsPropID;

		// Token: 0x04001E75 RID: 7797
		private static readonly IntPtr NativeFieldInfoPtr_s_ClipSpaceParamsID;

		// Token: 0x04001E76 RID: 7798
		private static readonly IntPtr NativeFieldInfoPtr_s_MarkerAllocate;

		// Token: 0x04001E77 RID: 7799
		private static readonly IntPtr NativeFieldInfoPtr_s_MarkerFree;

		// Token: 0x04001E78 RID: 7800
		private static readonly IntPtr NativeFieldInfoPtr_s_MarkerAdvanceFrame;

		// Token: 0x04001E79 RID: 7801
		private static readonly IntPtr NativeFieldInfoPtr_s_MarkerFence;

		// Token: 0x04001E7A RID: 7802
		private static readonly IntPtr NativeFieldInfoPtr_s_MarkerBeforeDraw;

		// Token: 0x04001E7B RID: 7803
		private static readonly IntPtr NativeFieldInfoPtr_s_VertexTexturingIsAvailable;

		// Token: 0x04001E7C RID: 7804
		private static readonly IntPtr NativeFieldInfoPtr_s_ShaderModelIs35;

		// Token: 0x04001E7D RID: 7805
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_UInt32_0;

		// Token: 0x04001E7E RID: 7806
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04001E7F RID: 7807
		private static readonly IntPtr NativeFieldInfoPtr_s_DefaultShaderInfoTexFloat;

		// Token: 0x04001E80 RID: 7808
		private static readonly IntPtr NativeFieldInfoPtr_s_DefaultShaderInfoTexARGB8;

		// Token: 0x04001E81 RID: 7809
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

		// Token: 0x04001E82 RID: 7810
		private static readonly IntPtr NativeMethodInfoPtr_get_maxVerticesPerPage_Internal_get_UInt32_0;

		// Token: 0x04001E83 RID: 7811
		private static readonly IntPtr NativeMethodInfoPtr_get_breakBatches_Internal_get_Boolean_0;

		// Token: 0x04001E84 RID: 7812
		private static readonly IntPtr NativeMethodInfoPtr_set_breakBatches_Internal_set_Void_Boolean_0;

		// Token: 0x04001E85 RID: 7813
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_UInt32_UInt32_0;

		// Token: 0x04001E86 RID: 7814
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_UInt32_UInt32_Boolean_0;

		// Token: 0x04001E87 RID: 7815
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultShaderInfoTexFloat_Internal_Static_get_Texture2D_0;

		// Token: 0x04001E88 RID: 7816
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultShaderInfoTexARGB8_Internal_Static_get_Texture2D_0;

		// Token: 0x04001E89 RID: 7817
		private static readonly IntPtr NativeMethodInfoPtr_get_vertexTexturingIsAvailable_Internal_Static_get_Boolean_0;

		// Token: 0x04001E8A RID: 7818
		private static readonly IntPtr NativeMethodInfoPtr_get_shaderModelIs35_Internal_Static_get_Boolean_0;

		// Token: 0x04001E8B RID: 7819
		private static readonly IntPtr NativeMethodInfoPtr_InitVertexDeclaration_Private_Void_0;

		// Token: 0x04001E8C RID: 7820
		private static readonly IntPtr NativeMethodInfoPtr_CompleteCreation_Private_Void_0;

		// Token: 0x04001E8D RID: 7821
		private static readonly IntPtr NativeMethodInfoPtr_get_fullyCreated_Private_get_Boolean_0;

		// Token: 0x04001E8E RID: 7822
		private static readonly IntPtr NativeMethodInfoPtr_get_disposed_Protected_get_Boolean_0;

		// Token: 0x04001E8F RID: 7823
		private static readonly IntPtr NativeMethodInfoPtr_set_disposed_Private_set_Void_Boolean_0;

		// Token: 0x04001E90 RID: 7824
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04001E91 RID: 7825
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0;

		// Token: 0x04001E92 RID: 7826
		private static readonly IntPtr NativeMethodInfoPtr_Allocate_Public_MeshHandle_UInt32_UInt32_byref_NativeSlice_1_Vertex_byref_NativeSlice_1_UInt16_byref_UInt16_0;

		// Token: 0x04001E93 RID: 7827
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Void_MeshHandle_UInt32_byref_NativeSlice_1_Vertex_0;

		// Token: 0x04001E94 RID: 7828
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Void_MeshHandle_UInt32_UInt32_byref_NativeSlice_1_Vertex_byref_NativeSlice_1_UInt16_byref_UInt16_0;

		// Token: 0x04001E95 RID: 7829
		private static readonly IntPtr NativeMethodInfoPtr_UpdateCopyBackIndices_Private_Void_MeshHandle_Boolean_0;

		// Token: 0x04001E96 RID: 7830
		private static readonly IntPtr NativeMethodInfoPtr_ActiveUpdatesForMeshHandle_Internal_List_1_AllocToUpdate_MeshHandle_0;

		// Token: 0x04001E97 RID: 7831
		private static readonly IntPtr NativeMethodInfoPtr_TryAllocFromPage_Private_Boolean_Page_UInt32_UInt32_byref_Alloc_byref_Alloc_Boolean_0;

		// Token: 0x04001E98 RID: 7832
		private static readonly IntPtr NativeMethodInfoPtr_Allocate_Private_Void_MeshHandle_UInt32_UInt32_byref_NativeSlice_1_Vertex_byref_NativeSlice_1_UInt16_Boolean_0;

		// Token: 0x04001E99 RID: 7833
		private static readonly IntPtr NativeMethodInfoPtr_UpdateAfterGPUUsedData_Private_Void_MeshHandle_UInt32_UInt32_byref_NativeSlice_1_Vertex_byref_NativeSlice_1_UInt16_byref_UInt16_byref_AllocToUpdate_Boolean_0;

		// Token: 0x04001E9A RID: 7834
		private static readonly IntPtr NativeMethodInfoPtr_Free_Public_Void_MeshHandle_0;

		// Token: 0x04001E9B RID: 7835
		private static readonly IntPtr NativeMethodInfoPtr_GetClipSpaceParams_Private_Static_Vector4_0;

		// Token: 0x04001E9C RID: 7836
		private static readonly IntPtr NativeMethodInfoPtr_OnFrameRenderingBegin_Public_Void_0;

		// Token: 0x04001E9D RID: 7837
		private static readonly IntPtr NativeMethodInfoPtr_PtrToSlice_Private_Static_NativeSlice_1_T_ptr_Void_Int32_0;

		// Token: 0x04001E9E RID: 7838
		private static readonly IntPtr NativeMethodInfoPtr_ApplyDrawCommandState_Private_Void_RenderChainCommand_Int32_Material_Boolean_Boolean_byref_EvaluationState_0;

		// Token: 0x04001E9F RID: 7839
		private static readonly IntPtr NativeMethodInfoPtr_ApplyBatchState_Private_Void_byref_EvaluationState_Boolean_0;

		// Token: 0x04001EA0 RID: 7840
		private static readonly IntPtr NativeMethodInfoPtr_EvaluateChain_Public_Void_RenderChainCommand_Material_Material_Texture_Texture_Single_NativeSlice_1_Transform3x4_NativeSlice_1_Vector4_MaterialPropertyBlock_Boolean_byref_Exception_0;

		// Token: 0x04001EA1 RID: 7841
		private static readonly IntPtr NativeMethodInfoPtr_UpdateFenceValue_Private_Void_0;

		// Token: 0x04001EA2 RID: 7842
		private static readonly IntPtr NativeMethodInfoPtr_KickRanges_Private_Void_ptr_DrawBufferRange_byref_Int32_byref_Int32_Int32_Page_0;

		// Token: 0x04001EA3 RID: 7843
		private static readonly IntPtr NativeMethodInfoPtr_DrawRanges_Private_Void_GPUBuffer_1_I_GPUBuffer_1_T_NativeSlice_1_DrawBufferRange_0;

		// Token: 0x04001EA4 RID: 7844
		private static readonly IntPtr NativeMethodInfoPtr_WaitOnCpuFence_Private_Void_UInt32_0;

		// Token: 0x04001EA5 RID: 7845
		private static readonly IntPtr NativeMethodInfoPtr_AdvanceFrame_Public_Void_0;

		// Token: 0x04001EA6 RID: 7846
		private static readonly IntPtr NativeMethodInfoPtr_PruneUnusedPages_Private_Void_0;

		// Token: 0x04001EA7 RID: 7847
		private static readonly IntPtr NativeMethodInfoPtr_PrepareForGfxDeviceRecreate_Internal_Static_Void_0;

		// Token: 0x04001EA8 RID: 7848
		private static readonly IntPtr NativeMethodInfoPtr_WrapUpGfxDeviceRecreate_Internal_Static_Void_0;

		// Token: 0x04001EA9 RID: 7849
		private static readonly IntPtr NativeMethodInfoPtr_FlushAllPendingDeviceDisposes_Internal_Static_Void_0;

		// Token: 0x04001EAA RID: 7850
		private static readonly IntPtr NativeMethodInfoPtr_GatherDrawStatistics_Internal_DrawStatistics_0;

		// Token: 0x04001EAB RID: 7851
		private static readonly IntPtr NativeMethodInfoPtr_ProcessDeviceFreeQueue_Private_Static_Void_0;

		// Token: 0x04001EAC RID: 7852
		private static readonly IntPtr NativeMethodInfoPtr_OnEngineUpdateGlobal_Private_Static_Void_0;

		// Token: 0x04001EAD RID: 7853
		private static readonly IntPtr NativeMethodInfoPtr_OnFlushPendingResources_Private_Static_Void_0;

		// Token: 0x02000334 RID: 820
		public sealed class AllocToUpdate : ValueType
		{
			// Token: 0x06002BF6 RID: 11254 RVA: 0x000CDC60 File Offset: 0x000CBE60
			// Note: this type is marked as 'beforefieldinit'.
			static AllocToUpdate()
			{
				Il2CppClassPointerStore<UIRenderDevice.AllocToUpdate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, "AllocToUpdate");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UIRenderDevice.AllocToUpdate>.NativeClassPtr);
				UIRenderDevice.AllocToUpdate.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice.AllocToUpdate>.NativeClassPtr, "id");
				UIRenderDevice.AllocToUpdate.NativeFieldInfoPtr_allocTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice.AllocToUpdate>.NativeClassPtr, "allocTime");
				UIRenderDevice.AllocToUpdate.NativeFieldInfoPtr_meshHandle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice.AllocToUpdate>.NativeClassPtr, "meshHandle");
				UIRenderDevice.AllocToUpdate.NativeFieldInfoPtr_permAllocVerts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice.AllocToUpdate>.NativeClassPtr, "permAllocVerts");
				UIRenderDevice.AllocToUpdate.NativeFieldInfoPtr_permAllocIndices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice.AllocToUpdate>.NativeClassPtr, "permAllocIndices");
				UIRenderDevice.AllocToUpdate.NativeFieldInfoPtr_permPage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice.AllocToUpdate>.NativeClassPtr, "permPage");
				UIRenderDevice.AllocToUpdate.NativeFieldInfoPtr_copyBackIndices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice.AllocToUpdate>.NativeClassPtr, "copyBackIndices");
			}

			// Token: 0x06002BF7 RID: 11255 RVA: 0x0000679C File Offset: 0x0000499C
			public AllocToUpdate(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06002BF8 RID: 11256 RVA: 0x000CDD17 File Offset: 0x000CBF17
			public AllocToUpdate()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UIRenderDevice.AllocToUpdate>.NativeClassPtr))
			{
			}

			// Token: 0x17000DC8 RID: 3528
			// (get) Token: 0x06002BF9 RID: 11257 RVA: 0x000CDD2C File Offset: 0x000CBF2C
			// (set) Token: 0x06002BFA RID: 11258 RVA: 0x000CDD54 File Offset: 0x000CBF54
			public unsafe uint id
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.AllocToUpdate.NativeFieldInfoPtr_id);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.AllocToUpdate.NativeFieldInfoPtr_id)) = value;
				}
			}

			// Token: 0x17000DC9 RID: 3529
			// (get) Token: 0x06002BFB RID: 11259 RVA: 0x000CDD78 File Offset: 0x000CBF78
			// (set) Token: 0x06002BFC RID: 11260 RVA: 0x000CDDA0 File Offset: 0x000CBFA0
			public unsafe uint allocTime
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.AllocToUpdate.NativeFieldInfoPtr_allocTime);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.AllocToUpdate.NativeFieldInfoPtr_allocTime)) = value;
				}
			}

			// Token: 0x17000DCA RID: 3530
			// (get) Token: 0x06002BFD RID: 11261 RVA: 0x000CDDC4 File Offset: 0x000CBFC4
			// (set) Token: 0x06002BFE RID: 11262 RVA: 0x000CDDF8 File Offset: 0x000CBFF8
			public unsafe MeshHandle meshHandle
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.AllocToUpdate.NativeFieldInfoPtr_meshHandle);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MeshHandle>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.AllocToUpdate.NativeFieldInfoPtr_meshHandle), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000DCB RID: 3531
			// (get) Token: 0x06002BFF RID: 11263 RVA: 0x000CDE20 File Offset: 0x000CC020
			// (set) Token: 0x06002C00 RID: 11264 RVA: 0x000CDE52 File Offset: 0x000CC052
			public Alloc permAllocVerts
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.AllocToUpdate.NativeFieldInfoPtr_permAllocVerts);
					return new Alloc(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Alloc>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.AllocToUpdate.NativeFieldInfoPtr_permAllocVerts), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Alloc>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000DCC RID: 3532
			// (get) Token: 0x06002C01 RID: 11265 RVA: 0x000CDE88 File Offset: 0x000CC088
			// (set) Token: 0x06002C02 RID: 11266 RVA: 0x000CDEBA File Offset: 0x000CC0BA
			public Alloc permAllocIndices
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.AllocToUpdate.NativeFieldInfoPtr_permAllocIndices);
					return new Alloc(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Alloc>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.AllocToUpdate.NativeFieldInfoPtr_permAllocIndices), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Alloc>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000DCD RID: 3533
			// (get) Token: 0x06002C03 RID: 11267 RVA: 0x000CDEF0 File Offset: 0x000CC0F0
			// (set) Token: 0x06002C04 RID: 11268 RVA: 0x000CDF24 File Offset: 0x000CC124
			public unsafe Page permPage
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.AllocToUpdate.NativeFieldInfoPtr_permPage);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Page>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.AllocToUpdate.NativeFieldInfoPtr_permPage), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000DCE RID: 3534
			// (get) Token: 0x06002C05 RID: 11269 RVA: 0x000CDF4C File Offset: 0x000CC14C
			// (set) Token: 0x06002C06 RID: 11270 RVA: 0x000CDF74 File Offset: 0x000CC174
			public unsafe bool copyBackIndices
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.AllocToUpdate.NativeFieldInfoPtr_copyBackIndices);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.AllocToUpdate.NativeFieldInfoPtr_copyBackIndices)) = value;
				}
			}

			// Token: 0x04001EAE RID: 7854
			private static readonly IntPtr NativeFieldInfoPtr_id;

			// Token: 0x04001EAF RID: 7855
			private static readonly IntPtr NativeFieldInfoPtr_allocTime;

			// Token: 0x04001EB0 RID: 7856
			private static readonly IntPtr NativeFieldInfoPtr_meshHandle;

			// Token: 0x04001EB1 RID: 7857
			private static readonly IntPtr NativeFieldInfoPtr_permAllocVerts;

			// Token: 0x04001EB2 RID: 7858
			private static readonly IntPtr NativeFieldInfoPtr_permAllocIndices;

			// Token: 0x04001EB3 RID: 7859
			private static readonly IntPtr NativeFieldInfoPtr_permPage;

			// Token: 0x04001EB4 RID: 7860
			private static readonly IntPtr NativeFieldInfoPtr_copyBackIndices;
		}

		// Token: 0x02000335 RID: 821
		public sealed class AllocToFree : ValueType
		{
			// Token: 0x06002C07 RID: 11271 RVA: 0x000CDF98 File Offset: 0x000CC198
			// Note: this type is marked as 'beforefieldinit'.
			static AllocToFree()
			{
				Il2CppClassPointerStore<UIRenderDevice.AllocToFree>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, "AllocToFree");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UIRenderDevice.AllocToFree>.NativeClassPtr);
				UIRenderDevice.AllocToFree.NativeFieldInfoPtr_alloc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice.AllocToFree>.NativeClassPtr, "alloc");
				UIRenderDevice.AllocToFree.NativeFieldInfoPtr_page = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice.AllocToFree>.NativeClassPtr, "page");
				UIRenderDevice.AllocToFree.NativeFieldInfoPtr_vertices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice.AllocToFree>.NativeClassPtr, "vertices");
			}

			// Token: 0x06002C08 RID: 11272 RVA: 0x0000679C File Offset: 0x0000499C
			public AllocToFree(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06002C09 RID: 11273 RVA: 0x000CDFFF File Offset: 0x000CC1FF
			public AllocToFree()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UIRenderDevice.AllocToFree>.NativeClassPtr))
			{
			}

			// Token: 0x17000DCF RID: 3535
			// (get) Token: 0x06002C0A RID: 11274 RVA: 0x000CE014 File Offset: 0x000CC214
			// (set) Token: 0x06002C0B RID: 11275 RVA: 0x000CE046 File Offset: 0x000CC246
			public Alloc alloc
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.AllocToFree.NativeFieldInfoPtr_alloc);
					return new Alloc(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Alloc>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.AllocToFree.NativeFieldInfoPtr_alloc), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Alloc>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000DD0 RID: 3536
			// (get) Token: 0x06002C0C RID: 11276 RVA: 0x000CE07C File Offset: 0x000CC27C
			// (set) Token: 0x06002C0D RID: 11277 RVA: 0x000CE0B0 File Offset: 0x000CC2B0
			public unsafe Page page
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.AllocToFree.NativeFieldInfoPtr_page);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Page>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.AllocToFree.NativeFieldInfoPtr_page), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000DD1 RID: 3537
			// (get) Token: 0x06002C0E RID: 11278 RVA: 0x000CE0D8 File Offset: 0x000CC2D8
			// (set) Token: 0x06002C0F RID: 11279 RVA: 0x000CE100 File Offset: 0x000CC300
			public unsafe bool vertices
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.AllocToFree.NativeFieldInfoPtr_vertices);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.AllocToFree.NativeFieldInfoPtr_vertices)) = value;
				}
			}

			// Token: 0x04001EB5 RID: 7861
			private static readonly IntPtr NativeFieldInfoPtr_alloc;

			// Token: 0x04001EB6 RID: 7862
			private static readonly IntPtr NativeFieldInfoPtr_page;

			// Token: 0x04001EB7 RID: 7863
			private static readonly IntPtr NativeFieldInfoPtr_vertices;
		}

		// Token: 0x02000336 RID: 822
		public sealed class DeviceToFree : ValueType
		{
			// Token: 0x06002C10 RID: 11280 RVA: 0x000CE124 File Offset: 0x000CC324
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 668805, RefRangeEnd = 668806, XrefRangeStart = 668800, XrefRangeEnd = 668805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRenderDevice.DeviceToFree.NativeMethodInfoPtr_Dispose_Public_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002C11 RID: 11281 RVA: 0x000CE16C File Offset: 0x000CC36C
			// Note: this type is marked as 'beforefieldinit'.
			static DeviceToFree()
			{
				Il2CppClassPointerStore<UIRenderDevice.DeviceToFree>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, "DeviceToFree");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UIRenderDevice.DeviceToFree>.NativeClassPtr);
				UIRenderDevice.DeviceToFree.NativeFieldInfoPtr_handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice.DeviceToFree>.NativeClassPtr, "handle");
				UIRenderDevice.DeviceToFree.NativeFieldInfoPtr_page = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice.DeviceToFree>.NativeClassPtr, "page");
				UIRenderDevice.DeviceToFree.NativeMethodInfoPtr_Dispose_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRenderDevice.DeviceToFree>.NativeClassPtr, 100668267);
			}

			// Token: 0x06002C12 RID: 11282 RVA: 0x0000679C File Offset: 0x0000499C
			public DeviceToFree(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06002C13 RID: 11283 RVA: 0x000CE1D3 File Offset: 0x000CC3D3
			public DeviceToFree()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UIRenderDevice.DeviceToFree>.NativeClassPtr))
			{
			}

			// Token: 0x17000DD2 RID: 3538
			// (get) Token: 0x06002C14 RID: 11284 RVA: 0x000CE1E8 File Offset: 0x000CC3E8
			// (set) Token: 0x06002C15 RID: 11285 RVA: 0x000CE210 File Offset: 0x000CC410
			public unsafe uint handle
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.DeviceToFree.NativeFieldInfoPtr_handle);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.DeviceToFree.NativeFieldInfoPtr_handle)) = value;
				}
			}

			// Token: 0x17000DD3 RID: 3539
			// (get) Token: 0x06002C16 RID: 11286 RVA: 0x000CE234 File Offset: 0x000CC434
			// (set) Token: 0x06002C17 RID: 11287 RVA: 0x000CE268 File Offset: 0x000CC468
			public unsafe Page page
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.DeviceToFree.NativeFieldInfoPtr_page);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Page>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.DeviceToFree.NativeFieldInfoPtr_page), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001EB8 RID: 7864
			private static readonly IntPtr NativeFieldInfoPtr_handle;

			// Token: 0x04001EB9 RID: 7865
			private static readonly IntPtr NativeFieldInfoPtr_page;

			// Token: 0x04001EBA RID: 7866
			private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Void_0;
		}

		// Token: 0x02000337 RID: 823
		public sealed class EvaluationState : ValueType
		{
			// Token: 0x06002C18 RID: 11288 RVA: 0x000CE290 File Offset: 0x000CC490
			// Note: this type is marked as 'beforefieldinit'.
			static EvaluationState()
			{
				Il2CppClassPointerStore<UIRenderDevice.EvaluationState>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, "EvaluationState");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UIRenderDevice.EvaluationState>.NativeClassPtr);
				UIRenderDevice.EvaluationState.NativeFieldInfoPtr_stateMatProps = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice.EvaluationState>.NativeClassPtr, "stateMatProps");
				UIRenderDevice.EvaluationState.NativeFieldInfoPtr_defaultMat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice.EvaluationState>.NativeClassPtr, "defaultMat");
				UIRenderDevice.EvaluationState.NativeFieldInfoPtr_curState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice.EvaluationState>.NativeClassPtr, "curState");
				UIRenderDevice.EvaluationState.NativeFieldInfoPtr_curPage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice.EvaluationState>.NativeClassPtr, "curPage");
				UIRenderDevice.EvaluationState.NativeFieldInfoPtr_mustApplyMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice.EvaluationState>.NativeClassPtr, "mustApplyMaterial");
				UIRenderDevice.EvaluationState.NativeFieldInfoPtr_mustApplyCommonBlock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice.EvaluationState>.NativeClassPtr, "mustApplyCommonBlock");
				UIRenderDevice.EvaluationState.NativeFieldInfoPtr_mustApplyStateBlock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice.EvaluationState>.NativeClassPtr, "mustApplyStateBlock");
				UIRenderDevice.EvaluationState.NativeFieldInfoPtr_mustApplyStencil = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice.EvaluationState>.NativeClassPtr, "mustApplyStencil");
			}

			// Token: 0x06002C19 RID: 11289 RVA: 0x0000679C File Offset: 0x0000499C
			public EvaluationState(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06002C1A RID: 11290 RVA: 0x000CE35B File Offset: 0x000CC55B
			public EvaluationState()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UIRenderDevice.EvaluationState>.NativeClassPtr))
			{
			}

			// Token: 0x17000DD4 RID: 3540
			// (get) Token: 0x06002C1B RID: 11291 RVA: 0x000CE370 File Offset: 0x000CC570
			// (set) Token: 0x06002C1C RID: 11292 RVA: 0x000CE3A4 File Offset: 0x000CC5A4
			public unsafe MaterialPropertyBlock stateMatProps
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.EvaluationState.NativeFieldInfoPtr_stateMatProps);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MaterialPropertyBlock>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.EvaluationState.NativeFieldInfoPtr_stateMatProps), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000DD5 RID: 3541
			// (get) Token: 0x06002C1D RID: 11293 RVA: 0x000CE3CC File Offset: 0x000CC5CC
			// (set) Token: 0x06002C1E RID: 11294 RVA: 0x000CE400 File Offset: 0x000CC600
			public unsafe Material defaultMat
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.EvaluationState.NativeFieldInfoPtr_defaultMat);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.EvaluationState.NativeFieldInfoPtr_defaultMat), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000DD6 RID: 3542
			// (get) Token: 0x06002C1F RID: 11295 RVA: 0x000CE428 File Offset: 0x000CC628
			// (set) Token: 0x06002C20 RID: 11296 RVA: 0x000CE45A File Offset: 0x000CC65A
			public State curState
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.EvaluationState.NativeFieldInfoPtr_curState);
					return new State(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<State>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.EvaluationState.NativeFieldInfoPtr_curState), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<State>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000DD7 RID: 3543
			// (get) Token: 0x06002C21 RID: 11297 RVA: 0x000CE490 File Offset: 0x000CC690
			// (set) Token: 0x06002C22 RID: 11298 RVA: 0x000CE4C4 File Offset: 0x000CC6C4
			public unsafe Page curPage
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.EvaluationState.NativeFieldInfoPtr_curPage);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Page>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.EvaluationState.NativeFieldInfoPtr_curPage), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000DD8 RID: 3544
			// (get) Token: 0x06002C23 RID: 11299 RVA: 0x000CE4EC File Offset: 0x000CC6EC
			// (set) Token: 0x06002C24 RID: 11300 RVA: 0x000CE514 File Offset: 0x000CC714
			public unsafe bool mustApplyMaterial
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.EvaluationState.NativeFieldInfoPtr_mustApplyMaterial);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.EvaluationState.NativeFieldInfoPtr_mustApplyMaterial)) = value;
				}
			}

			// Token: 0x17000DD9 RID: 3545
			// (get) Token: 0x06002C25 RID: 11301 RVA: 0x000CE538 File Offset: 0x000CC738
			// (set) Token: 0x06002C26 RID: 11302 RVA: 0x000CE560 File Offset: 0x000CC760
			public unsafe bool mustApplyCommonBlock
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.EvaluationState.NativeFieldInfoPtr_mustApplyCommonBlock);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.EvaluationState.NativeFieldInfoPtr_mustApplyCommonBlock)) = value;
				}
			}

			// Token: 0x17000DDA RID: 3546
			// (get) Token: 0x06002C27 RID: 11303 RVA: 0x000CE584 File Offset: 0x000CC784
			// (set) Token: 0x06002C28 RID: 11304 RVA: 0x000CE5AC File Offset: 0x000CC7AC
			public unsafe bool mustApplyStateBlock
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.EvaluationState.NativeFieldInfoPtr_mustApplyStateBlock);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.EvaluationState.NativeFieldInfoPtr_mustApplyStateBlock)) = value;
				}
			}

			// Token: 0x17000DDB RID: 3547
			// (get) Token: 0x06002C29 RID: 11305 RVA: 0x000CE5D0 File Offset: 0x000CC7D0
			// (set) Token: 0x06002C2A RID: 11306 RVA: 0x000CE5F8 File Offset: 0x000CC7F8
			public unsafe bool mustApplyStencil
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.EvaluationState.NativeFieldInfoPtr_mustApplyStencil);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRenderDevice.EvaluationState.NativeFieldInfoPtr_mustApplyStencil)) = value;
				}
			}

			// Token: 0x04001EBB RID: 7867
			private static readonly IntPtr NativeFieldInfoPtr_stateMatProps;

			// Token: 0x04001EBC RID: 7868
			private static readonly IntPtr NativeFieldInfoPtr_defaultMat;

			// Token: 0x04001EBD RID: 7869
			private static readonly IntPtr NativeFieldInfoPtr_curState;

			// Token: 0x04001EBE RID: 7870
			private static readonly IntPtr NativeFieldInfoPtr_curPage;

			// Token: 0x04001EBF RID: 7871
			private static readonly IntPtr NativeFieldInfoPtr_mustApplyMaterial;

			// Token: 0x04001EC0 RID: 7872
			private static readonly IntPtr NativeFieldInfoPtr_mustApplyCommonBlock;

			// Token: 0x04001EC1 RID: 7873
			private static readonly IntPtr NativeFieldInfoPtr_mustApplyStateBlock;

			// Token: 0x04001EC2 RID: 7874
			private static readonly IntPtr NativeFieldInfoPtr_mustApplyStencil;
		}

		// Token: 0x02000338 RID: 824
		[StructLayout(2)]
		public struct DrawStatistics
		{
			// Token: 0x06002C2B RID: 11307 RVA: 0x000CE61C File Offset: 0x000CC81C
			// Note: this type is marked as 'beforefieldinit'.
			static DrawStatistics()
			{
				Il2CppClassPointerStore<UIRenderDevice.DrawStatistics>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, "DrawStatistics");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UIRenderDevice.DrawStatistics>.NativeClassPtr);
				UIRenderDevice.DrawStatistics.NativeFieldInfoPtr_currentFrameIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice.DrawStatistics>.NativeClassPtr, "currentFrameIndex");
				UIRenderDevice.DrawStatistics.NativeFieldInfoPtr_totalIndices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice.DrawStatistics>.NativeClassPtr, "totalIndices");
				UIRenderDevice.DrawStatistics.NativeFieldInfoPtr_commandCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice.DrawStatistics>.NativeClassPtr, "commandCount");
				UIRenderDevice.DrawStatistics.NativeFieldInfoPtr_drawCommandCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice.DrawStatistics>.NativeClassPtr, "drawCommandCount");
				UIRenderDevice.DrawStatistics.NativeFieldInfoPtr_materialSetCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice.DrawStatistics>.NativeClassPtr, "materialSetCount");
				UIRenderDevice.DrawStatistics.NativeFieldInfoPtr_drawRangeCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice.DrawStatistics>.NativeClassPtr, "drawRangeCount");
				UIRenderDevice.DrawStatistics.NativeFieldInfoPtr_drawRangeCallCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice.DrawStatistics>.NativeClassPtr, "drawRangeCallCount");
				UIRenderDevice.DrawStatistics.NativeFieldInfoPtr_immediateDraws = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice.DrawStatistics>.NativeClassPtr, "immediateDraws");
				UIRenderDevice.DrawStatistics.NativeFieldInfoPtr_stencilRefChanges = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice.DrawStatistics>.NativeClassPtr, "stencilRefChanges");
			}

			// Token: 0x06002C2C RID: 11308 RVA: 0x000CE6FB File Offset: 0x000CC8FB
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UIRenderDevice.DrawStatistics>.NativeClassPtr, ref this));
			}

			// Token: 0x04001EC3 RID: 7875
			private static readonly IntPtr NativeFieldInfoPtr_currentFrameIndex;

			// Token: 0x04001EC4 RID: 7876
			private static readonly IntPtr NativeFieldInfoPtr_totalIndices;

			// Token: 0x04001EC5 RID: 7877
			private static readonly IntPtr NativeFieldInfoPtr_commandCount;

			// Token: 0x04001EC6 RID: 7878
			private static readonly IntPtr NativeFieldInfoPtr_drawCommandCount;

			// Token: 0x04001EC7 RID: 7879
			private static readonly IntPtr NativeFieldInfoPtr_materialSetCount;

			// Token: 0x04001EC8 RID: 7880
			private static readonly IntPtr NativeFieldInfoPtr_drawRangeCount;

			// Token: 0x04001EC9 RID: 7881
			private static readonly IntPtr NativeFieldInfoPtr_drawRangeCallCount;

			// Token: 0x04001ECA RID: 7882
			private static readonly IntPtr NativeFieldInfoPtr_immediateDraws;

			// Token: 0x04001ECB RID: 7883
			private static readonly IntPtr NativeFieldInfoPtr_stencilRefChanges;

			// Token: 0x04001ECC RID: 7884
			[FieldOffset(0)]
			public int currentFrameIndex;

			// Token: 0x04001ECD RID: 7885
			[FieldOffset(4)]
			public uint totalIndices;

			// Token: 0x04001ECE RID: 7886
			[FieldOffset(8)]
			public uint commandCount;

			// Token: 0x04001ECF RID: 7887
			[FieldOffset(12)]
			public uint drawCommandCount;

			// Token: 0x04001ED0 RID: 7888
			[FieldOffset(16)]
			public uint materialSetCount;

			// Token: 0x04001ED1 RID: 7889
			[FieldOffset(20)]
			public uint drawRangeCount;

			// Token: 0x04001ED2 RID: 7890
			[FieldOffset(24)]
			public uint drawRangeCallCount;

			// Token: 0x04001ED3 RID: 7891
			[FieldOffset(28)]
			public uint immediateDraws;

			// Token: 0x04001ED4 RID: 7892
			[FieldOffset(32)]
			public uint stencilRefChanges;
		}

		// Token: 0x02000339 RID: 825
		[ObfuscatedName("UnityEngine.UIElements.UIR.UIRenderDevice/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu1MeAc1MeUnique : Object
		{
			// Token: 0x06002C2D RID: 11309 RVA: 0x000CE710 File Offset: 0x000CC910
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu1MeAc1MeUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UIRenderDevice.ObjectCompilerGeneratedNPrivateSealedObFu1MeAc1MeUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRenderDevice.ObjectCompilerGeneratedNPrivateSealedObFu1MeAc1MeUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002C2E RID: 11310 RVA: 0x000CE75C File Offset: 0x000CC95C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 668806, XrefRangeEnd = 668812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MeshHandle __ctor_b__53_0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRenderDevice.ObjectCompilerGeneratedNPrivateSealedObFu1MeAc1MeUnique.NativeMethodInfoPtr___ctor_b__53_0_Internal_MeshHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MeshHandle>(intPtr3) : null;
			}

			// Token: 0x06002C2F RID: 11311 RVA: 0x000CE7B4 File Offset: 0x000CC9B4
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __ctor_b__53_1(MeshHandle mh)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(mh);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRenderDevice.ObjectCompilerGeneratedNPrivateSealedObFu1MeAc1MeUnique.NativeMethodInfoPtr___ctor_b__53_1_Internal_Void_MeshHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002C30 RID: 11312 RVA: 0x000CE810 File Offset: 0x000CCA10
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu1MeAc1MeUnique()
			{
				Il2CppClassPointerStore<UIRenderDevice.ObjectCompilerGeneratedNPrivateSealedObFu1MeAc1MeUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UIRenderDevice.ObjectCompilerGeneratedNPrivateSealedObFu1MeAc1MeUnique>.NativeClassPtr);
				UIRenderDevice.ObjectCompilerGeneratedNPrivateSealedObFu1MeAc1MeUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice.ObjectCompilerGeneratedNPrivateSealedObFu1MeAc1MeUnique>.NativeClassPtr, "<>9");
				UIRenderDevice.ObjectCompilerGeneratedNPrivateSealedObFu1MeAc1MeUnique.NativeFieldInfoPtr___9__53_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice.ObjectCompilerGeneratedNPrivateSealedObFu1MeAc1MeUnique>.NativeClassPtr, "<>9__53_0");
				UIRenderDevice.ObjectCompilerGeneratedNPrivateSealedObFu1MeAc1MeUnique.NativeFieldInfoPtr___9__53_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRenderDevice.ObjectCompilerGeneratedNPrivateSealedObFu1MeAc1MeUnique>.NativeClassPtr, "<>9__53_1");
				UIRenderDevice.ObjectCompilerGeneratedNPrivateSealedObFu1MeAc1MeUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRenderDevice.ObjectCompilerGeneratedNPrivateSealedObFu1MeAc1MeUnique>.NativeClassPtr, 100668269);
				UIRenderDevice.ObjectCompilerGeneratedNPrivateSealedObFu1MeAc1MeUnique.NativeMethodInfoPtr___ctor_b__53_0_Internal_MeshHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRenderDevice.ObjectCompilerGeneratedNPrivateSealedObFu1MeAc1MeUnique>.NativeClassPtr, 100668270);
				UIRenderDevice.ObjectCompilerGeneratedNPrivateSealedObFu1MeAc1MeUnique.NativeMethodInfoPtr___ctor_b__53_1_Internal_Void_MeshHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRenderDevice.ObjectCompilerGeneratedNPrivateSealedObFu1MeAc1MeUnique>.NativeClassPtr, 100668271);
			}

			// Token: 0x06002C31 RID: 11313 RVA: 0x000022B4 File Offset: 0x000004B4
			public ObjectCompilerGeneratedNPrivateSealedObFu1MeAc1MeUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000DDC RID: 3548
			// (get) Token: 0x06002C32 RID: 11314 RVA: 0x000CE8B4 File Offset: 0x000CCAB4
			// (set) Token: 0x06002C33 RID: 11315 RVA: 0x000CE8DF File Offset: 0x000CCADF
			public unsafe static UIRenderDevice.ObjectCompilerGeneratedNPrivateSealedObFu1MeAc1MeUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UIRenderDevice.ObjectCompilerGeneratedNPrivateSealedObFu1MeAc1MeUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UIRenderDevice.ObjectCompilerGeneratedNPrivateSealedObFu1MeAc1MeUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UIRenderDevice.ObjectCompilerGeneratedNPrivateSealedObFu1MeAc1MeUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000DDD RID: 3549
			// (get) Token: 0x06002C34 RID: 11316 RVA: 0x000CE8F4 File Offset: 0x000CCAF4
			// (set) Token: 0x06002C35 RID: 11317 RVA: 0x000CE91F File Offset: 0x000CCB1F
			public unsafe static Func<MeshHandle> __9__53_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UIRenderDevice.ObjectCompilerGeneratedNPrivateSealedObFu1MeAc1MeUnique.NativeFieldInfoPtr___9__53_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<MeshHandle>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UIRenderDevice.ObjectCompilerGeneratedNPrivateSealedObFu1MeAc1MeUnique.NativeFieldInfoPtr___9__53_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000DDE RID: 3550
			// (get) Token: 0x06002C36 RID: 11318 RVA: 0x000CE934 File Offset: 0x000CCB34
			// (set) Token: 0x06002C37 RID: 11319 RVA: 0x000CE95F File Offset: 0x000CCB5F
			public unsafe static Action<MeshHandle> __9__53_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UIRenderDevice.ObjectCompilerGeneratedNPrivateSealedObFu1MeAc1MeUnique.NativeFieldInfoPtr___9__53_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<MeshHandle>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UIRenderDevice.ObjectCompilerGeneratedNPrivateSealedObFu1MeAc1MeUnique.NativeFieldInfoPtr___9__53_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001ED5 RID: 7893
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04001ED6 RID: 7894
			private static readonly IntPtr NativeFieldInfoPtr___9__53_0;

			// Token: 0x04001ED7 RID: 7895
			private static readonly IntPtr NativeFieldInfoPtr___9__53_1;

			// Token: 0x04001ED8 RID: 7896
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04001ED9 RID: 7897
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__53_0_Internal_MeshHandle_0;

			// Token: 0x04001EDA RID: 7898
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__53_1_Internal_Void_MeshHandle_0;
		}

		// Token: 0x0200033A RID: 826
		private sealed class MethodInfoStoreGeneric_PtrToSlice_Private_Static_NativeSlice_1_T_ptr_Void_Int32_0<T>
		{
			// Token: 0x04001EDB RID: 7899
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(UIRenderDevice.NativeMethodInfoPtr_PtrToSlice_Private_Static_NativeSlice_1_T_ptr_Void_Int32_0, Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200033B RID: 827
		private sealed class MethodInfoStoreGeneric_DrawRanges_Private_Void_GPUBuffer_1_I_GPUBuffer_1_T_NativeSlice_1_DrawBufferRange_0<I, T>
		{
			// Token: 0x04001EDC RID: 7900
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(UIRenderDevice.NativeMethodInfoPtr_DrawRanges_Private_Void_GPUBuffer_1_I_GPUBuffer_1_T_NativeSlice_1_DrawBufferRange_0, Il2CppClassPointerStore<UIRenderDevice>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<I>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
			}))));
		}

		// Token: 0x0200033C RID: 828
		[Serializable]
		public sealed class <>c
		{
		}
	}
}
