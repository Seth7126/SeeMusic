using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Unity.Collections;

namespace UnityEngine.UIElements.UIR.Implementation
{
	// Token: 0x0200034C RID: 844
	public class UIRStylePainter : Object
	{
		// Token: 0x06002D37 RID: 11575 RVA: 0x000D3A44 File Offset: 0x000D1C44
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 671898, RefRangeEnd = 671901, XrefRangeStart = 671886, XrefRangeEnd = 671898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MeshWriteData GetPooledMeshWriteData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRStylePainter.NativeMethodInfoPtr_GetPooledMeshWriteData_Private_MeshWriteData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MeshWriteData>(intPtr3) : null;
		}

		// Token: 0x06002D38 RID: 11576 RVA: 0x000D3A9C File Offset: 0x000D1C9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 671901, XrefRangeEnd = 671909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MeshWriteData AllocRawVertsIndices(uint vertexCount, uint indexCount, ref MeshBuilder.AllocMeshData allocatorData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref vertexCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indexCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(allocatorData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRStylePainter.NativeMethodInfoPtr_AllocRawVertsIndices_Private_MeshWriteData_UInt32_UInt32_byref_AllocMeshData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MeshWriteData>(intPtr3) : null;
		}

		// Token: 0x06002D39 RID: 11577 RVA: 0x000D3B30 File Offset: 0x000D1D30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 671909, XrefRangeEnd = 671910, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MeshWriteData AllocThroughDrawMesh(uint vertexCount, uint indexCount, ref MeshBuilder.AllocMeshData allocatorData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref vertexCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indexCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(allocatorData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRStylePainter.NativeMethodInfoPtr_AllocThroughDrawMesh_Private_MeshWriteData_UInt32_UInt32_byref_AllocMeshData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MeshWriteData>(intPtr3) : null;
		}

		// Token: 0x06002D3A RID: 11578 RVA: 0x000D3BC4 File Offset: 0x000D1DC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 671910, XrefRangeEnd = 671911, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MeshWriteData AllocThroughDrawGradients(uint vertexCount, uint indexCount, ref MeshBuilder.AllocMeshData allocatorData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref vertexCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indexCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(allocatorData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRStylePainter.NativeMethodInfoPtr_AllocThroughDrawGradients_Private_MeshWriteData_UInt32_UInt32_byref_AllocMeshData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MeshWriteData>(intPtr3) : null;
		}

		// Token: 0x06002D3B RID: 11579 RVA: 0x000D3C58 File Offset: 0x000D1E58
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 671973, RefRangeEnd = 671974, XrefRangeStart = 671911, XrefRangeEnd = 671973, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UIRStylePainter(RenderChain renderChain)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderChain);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRStylePainter.NativeMethodInfoPtr__ctor_Public_Void_RenderChain_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000E3E RID: 3646
		// (get) Token: 0x06002D3C RID: 11580 RVA: 0x000D3CBC File Offset: 0x000D1EBC
		public unsafe MeshGenerationContext meshGenerationContext
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRStylePainter.NativeMethodInfoPtr_get_meshGenerationContext_Public_get_MeshGenerationContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MeshGenerationContext>(intPtr3) : null;
			}
		}

		// Token: 0x17000E3F RID: 3647
		// (get) Token: 0x06002D3D RID: 11581 RVA: 0x000D3D14 File Offset: 0x000D1F14
		// (set) Token: 0x06002D3E RID: 11582 RVA: 0x000D3D6C File Offset: 0x000D1F6C
		public unsafe VisualElement currentElement
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRStylePainter.NativeMethodInfoPtr_get_currentElement_Public_get_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 671974, XrefRangeEnd = 671975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRStylePainter.NativeMethodInfoPtr_set_currentElement_Private_set_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000E40 RID: 3648
		// (get) Token: 0x06002D3F RID: 11583 RVA: 0x000D3DC8 File Offset: 0x000D1FC8
		public unsafe List<UIRStylePainter.Entry> entries
		{
			[CallerCount(106)]
			[CachedScanResults(RefRangeStart = 635087, RefRangeEnd = 635193, XrefRangeStart = 635087, XrefRangeEnd = 635193, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRStylePainter.NativeMethodInfoPtr_get_entries_Public_get_List_1_Entry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<UIRStylePainter.Entry>>(intPtr3) : null;
			}
		}

		// Token: 0x17000E41 RID: 3649
		// (get) Token: 0x06002D40 RID: 11584 RVA: 0x000D3E20 File Offset: 0x000D2020
		public unsafe UIRStylePainter.ClosingInfo closingInfo
		{
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 671975, RefRangeEnd = 671984, XrefRangeStart = 671975, XrefRangeEnd = 671975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRStylePainter.NativeMethodInfoPtr_get_closingInfo_Public_get_ClosingInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new UIRStylePainter.ClosingInfo(intPtr);
			}
		}

		// Token: 0x17000E42 RID: 3650
		// (get) Token: 0x06002D41 RID: 11585 RVA: 0x000D3E6C File Offset: 0x000D206C
		// (set) Token: 0x06002D42 RID: 11586 RVA: 0x000D3EBC File Offset: 0x000D20BC
		public unsafe int totalVertices
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRStylePainter.NativeMethodInfoPtr_get_totalVertices_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRStylePainter.NativeMethodInfoPtr_set_totalVertices_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000E43 RID: 3651
		// (get) Token: 0x06002D43 RID: 11587 RVA: 0x000D3F10 File Offset: 0x000D2110
		// (set) Token: 0x06002D44 RID: 11588 RVA: 0x000D3F60 File Offset: 0x000D2160
		public unsafe int totalIndices
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRStylePainter.NativeMethodInfoPtr_get_totalIndices_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRStylePainter.NativeMethodInfoPtr_set_totalIndices_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000E44 RID: 3652
		// (get) Token: 0x06002D45 RID: 11589 RVA: 0x000D3FB4 File Offset: 0x000D21B4
		// (set) Token: 0x06002D46 RID: 11590 RVA: 0x000D4004 File Offset: 0x000D2204
		public unsafe bool disposed
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRStylePainter.NativeMethodInfoPtr_get_disposed_Protected_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRStylePainter.NativeMethodInfoPtr_set_disposed_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002D47 RID: 11591 RVA: 0x000D4058 File Offset: 0x000D2258
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 671994, RefRangeEnd = 671995, XrefRangeStart = 671984, XrefRangeEnd = 671994, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRStylePainter.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D48 RID: 11592 RVA: 0x000D409C File Offset: 0x000D229C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 671995, XrefRangeEnd = 672001, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRStylePainter.NativeMethodInfoPtr_Dispose_Protected_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002D49 RID: 11593 RVA: 0x000D40F0 File Offset: 0x000D22F0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 672043, RefRangeEnd = 672045, XrefRangeStart = 672001, XrefRangeEnd = 672043, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Begin(VisualElement ve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRStylePainter.NativeMethodInfoPtr_Begin_Public_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002D4A RID: 11594 RVA: 0x000D414C File Offset: 0x000D234C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 672050, RefRangeEnd = 672051, XrefRangeStart = 672045, XrefRangeEnd = 672050, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LandClipUnregisterMeshDrawCommand(RenderChainCommand cmd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRStylePainter.NativeMethodInfoPtr_LandClipUnregisterMeshDrawCommand_Public_Void_RenderChainCommand_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002D4B RID: 11595 RVA: 0x000D41A8 File Offset: 0x000D23A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 672055, RefRangeEnd = 672056, XrefRangeStart = 672051, XrefRangeEnd = 672055, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LandClipRegisterMesh(NativeSlice<Vertex> vertices, NativeSlice<ushort> indices, int indexOffset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(vertices));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(indices));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indexOffset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRStylePainter.NativeMethodInfoPtr_LandClipRegisterMesh_Public_Void_NativeSlice_1_Vertex_NativeSlice_1_UInt16_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D4C RID: 11596 RVA: 0x000D4238 File Offset: 0x000D2438
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 672087, RefRangeEnd = 672088, XrefRangeStart = 672056, XrefRangeEnd = 672087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MeshWriteData AddGradientsEntry(int vertexCount, int indexCount, TextureId texture, Material material, MeshGenerationContext.MeshFlags flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref vertexCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indexCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref texture;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRStylePainter.NativeMethodInfoPtr_AddGradientsEntry_Public_MeshWriteData_Int32_Int32_TextureId_Material_MeshFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MeshWriteData>(intPtr3) : null;
		}

		// Token: 0x06002D4D RID: 11597 RVA: 0x000D42F4 File Offset: 0x000D24F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 672138, RefRangeEnd = 672139, XrefRangeStart = 672088, XrefRangeEnd = 672138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual MeshWriteData DrawMesh(int vertexCount, int indexCount, Texture texture, Material material, MeshGenerationContext.MeshFlags flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref vertexCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indexCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(texture);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRStylePainter.NativeMethodInfoPtr_DrawMesh_Public_Virtual_Final_New_MeshWriteData_Int32_Int32_Texture_Material_MeshFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MeshWriteData>(intPtr3) : null;
		}

		// Token: 0x06002D4E RID: 11598 RVA: 0x000D43B4 File Offset: 0x000D25B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 672139, XrefRangeEnd = 672144, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void DrawText(MeshGenerationContextUtils.TextParams textParams, ITextHandle handle, float pixelsPerPoint)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(textParams));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(handle);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pixelsPerPoint;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRStylePainter.NativeMethodInfoPtr_DrawText_Public_Virtual_Final_New_Void_TextParams_ITextHandle_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D4F RID: 11599 RVA: 0x000D4440 File Offset: 0x000D2640
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 672144, XrefRangeEnd = 672178, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawTextNative(MeshGenerationContextUtils.TextParams textParams, ITextHandle handle, float pixelsPerPoint)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(textParams));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(handle);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pixelsPerPoint;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRStylePainter.NativeMethodInfoPtr_DrawTextNative_Internal_Void_TextParams_ITextHandle_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D50 RID: 11600 RVA: 0x000D44CC File Offset: 0x000D26CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 672225, RefRangeEnd = 672226, XrefRangeStart = 672178, XrefRangeEnd = 672225, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawTextCore(MeshGenerationContextUtils.TextParams textParams, ITextHandle handle, float pixelsPerPoint)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(textParams));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(handle);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pixelsPerPoint;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRStylePainter.NativeMethodInfoPtr_DrawTextCore_Internal_Void_TextParams_ITextHandle_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D51 RID: 11601 RVA: 0x000D4558 File Offset: 0x000D2758
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 672254, RefRangeEnd = 672256, XrefRangeStart = 672226, XrefRangeEnd = 672254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void DrawRectangle(MeshGenerationContextUtils.RectangleParams rectParams)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(rectParams));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRStylePainter.NativeMethodInfoPtr_DrawRectangle_Public_Virtual_Final_New_Void_RectangleParams_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002D52 RID: 11602 RVA: 0x000D45B8 File Offset: 0x000D27B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 672256, XrefRangeEnd = 672263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void DrawBorder(MeshGenerationContextUtils.BorderParams borderParams)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(borderParams));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRStylePainter.NativeMethodInfoPtr_DrawBorder_Public_Virtual_Final_New_Void_BorderParams_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002D53 RID: 11603 RVA: 0x000D4618 File Offset: 0x000D2818
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 672263, XrefRangeEnd = 672270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void DrawImmediate(Action callback, bool cullingEnabled)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cullingEnabled;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRStylePainter.NativeMethodInfoPtr_DrawImmediate_Public_Virtual_Final_New_Void_Action_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000E45 RID: 3653
		// (get) Token: 0x06002D54 RID: 11604 RVA: 0x000D4684 File Offset: 0x000D2884
		public unsafe virtual VisualElement visualElement
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRStylePainter.NativeMethodInfoPtr_get_visualElement_Public_Virtual_Final_New_get_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
			}
		}

		// Token: 0x06002D55 RID: 11605 RVA: 0x000D46DC File Offset: 0x000D28DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 672385, RefRangeEnd = 672386, XrefRangeStart = 672270, XrefRangeEnd = 672385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawVisualElementBackground()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRStylePainter.NativeMethodInfoPtr_DrawVisualElementBackground_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D56 RID: 11606 RVA: 0x000D4720 File Offset: 0x000D2920
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 672449, RefRangeEnd = 672450, XrefRangeStart = 672386, XrefRangeEnd = 672449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawVisualElementBorder()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRStylePainter.NativeMethodInfoPtr_DrawVisualElementBorder_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D57 RID: 11607 RVA: 0x000D4764 File Offset: 0x000D2964
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 672468, RefRangeEnd = 672470, XrefRangeStart = 672450, XrefRangeEnd = 672468, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyVisualElementClipping()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRStylePainter.NativeMethodInfoPtr_ApplyVisualElementClipping_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D58 RID: 11608 RVA: 0x000D47A8 File Offset: 0x000D29A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 672491, RefRangeEnd = 672492, XrefRangeStart = 672470, XrefRangeEnd = 672491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<ushort> AdjustSpriteWinding(Il2CppStructArray<Vector2> vertices, Il2CppStructArray<ushort> indices)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(vertices);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(indices);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRStylePainter.NativeMethodInfoPtr_AdjustSpriteWinding_Private_Il2CppStructArray_1_UInt16_Il2CppStructArray_1_Vector2_Il2CppStructArray_1_UInt16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<ushort>>(intPtr3) : null;
		}

		// Token: 0x06002D59 RID: 11609 RVA: 0x000D4830 File Offset: 0x000D2A30
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 672529, RefRangeEnd = 672530, XrefRangeStart = 672492, XrefRangeEnd = 672529, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawSprite(MeshGenerationContextUtils.RectangleParams rectParams)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(rectParams));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRStylePainter.NativeMethodInfoPtr_DrawSprite_Public_Void_RectangleParams_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002D5A RID: 11610 RVA: 0x000D4890 File Offset: 0x000D2A90
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 672560, RefRangeEnd = 672561, XrefRangeStart = 672530, XrefRangeEnd = 672560, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyInset(ref MeshGenerationContextUtils.RectangleParams rectParams, Texture tex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(rectParams);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tex);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRStylePainter.NativeMethodInfoPtr_ApplyInset_Private_Void_byref_RectangleParams_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D5B RID: 11611 RVA: 0x000D4904 File Offset: 0x000D2B04
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 672610, RefRangeEnd = 672611, XrefRangeStart = 672561, XrefRangeEnd = 672610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawVectorImage(MeshGenerationContextUtils.RectangleParams rectParams)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(rectParams));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRStylePainter.NativeMethodInfoPtr_DrawVectorImage_Public_Void_RectangleParams_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002D5C RID: 11612 RVA: 0x000D4964 File Offset: 0x000D2B64
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 672621, RefRangeEnd = 672623, XrefRangeStart = 672611, XrefRangeEnd = 672621, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRStylePainter.NativeMethodInfoPtr_Reset_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D5D RID: 11613 RVA: 0x000D49A8 File Offset: 0x000D2BA8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 672695, RefRangeEnd = 672696, XrefRangeStart = 672623, XrefRangeEnd = 672695, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ValidateMeshWriteData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRStylePainter.NativeMethodInfoPtr_ValidateMeshWriteData_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D5E RID: 11614 RVA: 0x000D49EC File Offset: 0x000D2BEC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 672778, RefRangeEnd = 672779, XrefRangeStart = 672696, XrefRangeEnd = 672778, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GenerateStencilClipEntryForRoundedRectBackground()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRStylePainter.NativeMethodInfoPtr_GenerateStencilClipEntryForRoundedRectBackground_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D5F RID: 11615 RVA: 0x000D4A30 File Offset: 0x000D2C30
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 672811, RefRangeEnd = 672812, XrefRangeStart = 672779, XrefRangeEnd = 672811, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GenerateStencilClipEntryForSVGBackground()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRStylePainter.NativeMethodInfoPtr_GenerateStencilClipEntryForSVGBackground_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D60 RID: 11616 RVA: 0x000D4A74 File Offset: 0x000D2C74
		// Note: this type is marked as 'beforefieldinit'.
		static UIRStylePainter()
		{
			Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.UIR.Implementation", "UIRStylePainter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr);
			UIRStylePainter.NativeFieldInfoPtr_m_Owner = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, "m_Owner");
			UIRStylePainter.NativeFieldInfoPtr_m_Entries = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, "m_Entries");
			UIRStylePainter.NativeFieldInfoPtr_m_Atlas = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, "m_Atlas");
			UIRStylePainter.NativeFieldInfoPtr_m_VectorImageManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, "m_VectorImageManager");
			UIRStylePainter.NativeFieldInfoPtr_m_CurrentEntry = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, "m_CurrentEntry");
			UIRStylePainter.NativeFieldInfoPtr_m_ClosingInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, "m_ClosingInfo");
			UIRStylePainter.NativeFieldInfoPtr_m_MaskDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, "m_MaskDepth");
			UIRStylePainter.NativeFieldInfoPtr_m_StencilRef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, "m_StencilRef");
			UIRStylePainter.NativeFieldInfoPtr_m_ClipRectID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, "m_ClipRectID");
			UIRStylePainter.NativeFieldInfoPtr_m_SVGBackgroundEntryIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, "m_SVGBackgroundEntryIndex");
			UIRStylePainter.NativeFieldInfoPtr_m_VertsPool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, "m_VertsPool");
			UIRStylePainter.NativeFieldInfoPtr_m_IndicesPool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, "m_IndicesPool");
			UIRStylePainter.NativeFieldInfoPtr_m_MeshWriteDataPool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, "m_MeshWriteDataPool");
			UIRStylePainter.NativeFieldInfoPtr_m_NextMeshWriteDataPoolItem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, "m_NextMeshWriteDataPoolItem");
			UIRStylePainter.NativeFieldInfoPtr_m_AllocRawVertsIndicesDelegate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, "m_AllocRawVertsIndicesDelegate");
			UIRStylePainter.NativeFieldInfoPtr_m_AllocThroughDrawMeshDelegate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, "m_AllocThroughDrawMeshDelegate");
			UIRStylePainter.NativeFieldInfoPtr_m_AllocThroughDrawGradientsDelegate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, "m_AllocThroughDrawGradientsDelegate");
			UIRStylePainter.NativeFieldInfoPtr_field_Private_MeshGenerationContext_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, "<meshGenerationContext>k__BackingField");
			UIRStylePainter.NativeFieldInfoPtr_field_Private_VisualElement_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, "<currentElement>k__BackingField");
			UIRStylePainter.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, "<totalVertices>k__BackingField");
			UIRStylePainter.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, "<totalIndices>k__BackingField");
			UIRStylePainter.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, "<disposed>k__BackingField");
			UIRStylePainter.NativeMethodInfoPtr_GetPooledMeshWriteData_Private_MeshWriteData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, 100668366);
			UIRStylePainter.NativeMethodInfoPtr_AllocRawVertsIndices_Private_MeshWriteData_UInt32_UInt32_byref_AllocMeshData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, 100668367);
			UIRStylePainter.NativeMethodInfoPtr_AllocThroughDrawMesh_Private_MeshWriteData_UInt32_UInt32_byref_AllocMeshData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, 100668368);
			UIRStylePainter.NativeMethodInfoPtr_AllocThroughDrawGradients_Private_MeshWriteData_UInt32_UInt32_byref_AllocMeshData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, 100668369);
			UIRStylePainter.NativeMethodInfoPtr__ctor_Public_Void_RenderChain_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, 100668370);
			UIRStylePainter.NativeMethodInfoPtr_get_meshGenerationContext_Public_get_MeshGenerationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, 100668371);
			UIRStylePainter.NativeMethodInfoPtr_get_currentElement_Public_get_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, 100668372);
			UIRStylePainter.NativeMethodInfoPtr_set_currentElement_Private_set_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, 100668373);
			UIRStylePainter.NativeMethodInfoPtr_get_entries_Public_get_List_1_Entry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, 100668374);
			UIRStylePainter.NativeMethodInfoPtr_get_closingInfo_Public_get_ClosingInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, 100668375);
			UIRStylePainter.NativeMethodInfoPtr_get_totalVertices_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, 100668376);
			UIRStylePainter.NativeMethodInfoPtr_set_totalVertices_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, 100668377);
			UIRStylePainter.NativeMethodInfoPtr_get_totalIndices_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, 100668378);
			UIRStylePainter.NativeMethodInfoPtr_set_totalIndices_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, 100668379);
			UIRStylePainter.NativeMethodInfoPtr_get_disposed_Protected_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, 100668380);
			UIRStylePainter.NativeMethodInfoPtr_set_disposed_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, 100668381);
			UIRStylePainter.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, 100668382);
			UIRStylePainter.NativeMethodInfoPtr_Dispose_Protected_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, 100668383);
			UIRStylePainter.NativeMethodInfoPtr_Begin_Public_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, 100668384);
			UIRStylePainter.NativeMethodInfoPtr_LandClipUnregisterMeshDrawCommand_Public_Void_RenderChainCommand_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, 100668385);
			UIRStylePainter.NativeMethodInfoPtr_LandClipRegisterMesh_Public_Void_NativeSlice_1_Vertex_NativeSlice_1_UInt16_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, 100668386);
			UIRStylePainter.NativeMethodInfoPtr_AddGradientsEntry_Public_MeshWriteData_Int32_Int32_TextureId_Material_MeshFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, 100668387);
			UIRStylePainter.NativeMethodInfoPtr_DrawMesh_Public_Virtual_Final_New_MeshWriteData_Int32_Int32_Texture_Material_MeshFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, 100668388);
			UIRStylePainter.NativeMethodInfoPtr_DrawText_Public_Virtual_Final_New_Void_TextParams_ITextHandle_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, 100668389);
			UIRStylePainter.NativeMethodInfoPtr_DrawTextNative_Internal_Void_TextParams_ITextHandle_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, 100668390);
			UIRStylePainter.NativeMethodInfoPtr_DrawTextCore_Internal_Void_TextParams_ITextHandle_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, 100668391);
			UIRStylePainter.NativeMethodInfoPtr_DrawRectangle_Public_Virtual_Final_New_Void_RectangleParams_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, 100668392);
			UIRStylePainter.NativeMethodInfoPtr_DrawBorder_Public_Virtual_Final_New_Void_BorderParams_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, 100668393);
			UIRStylePainter.NativeMethodInfoPtr_DrawImmediate_Public_Virtual_Final_New_Void_Action_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, 100668394);
			UIRStylePainter.NativeMethodInfoPtr_get_visualElement_Public_Virtual_Final_New_get_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, 100668395);
			UIRStylePainter.NativeMethodInfoPtr_DrawVisualElementBackground_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, 100668396);
			UIRStylePainter.NativeMethodInfoPtr_DrawVisualElementBorder_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, 100668397);
			UIRStylePainter.NativeMethodInfoPtr_ApplyVisualElementClipping_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, 100668398);
			UIRStylePainter.NativeMethodInfoPtr_AdjustSpriteWinding_Private_Il2CppStructArray_1_UInt16_Il2CppStructArray_1_Vector2_Il2CppStructArray_1_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, 100668399);
			UIRStylePainter.NativeMethodInfoPtr_DrawSprite_Public_Void_RectangleParams_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, 100668400);
			UIRStylePainter.NativeMethodInfoPtr_ApplyInset_Private_Void_byref_RectangleParams_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, 100668401);
			UIRStylePainter.NativeMethodInfoPtr_DrawVectorImage_Public_Void_RectangleParams_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, 100668402);
			UIRStylePainter.NativeMethodInfoPtr_Reset_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, 100668403);
			UIRStylePainter.NativeMethodInfoPtr_ValidateMeshWriteData_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, 100668404);
			UIRStylePainter.NativeMethodInfoPtr_GenerateStencilClipEntryForRoundedRectBackground_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, 100668405);
			UIRStylePainter.NativeMethodInfoPtr_GenerateStencilClipEntryForSVGBackground_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, 100668406);
		}

		// Token: 0x06002D61 RID: 11617 RVA: 0x000022B4 File Offset: 0x000004B4
		public UIRStylePainter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000E28 RID: 3624
		// (get) Token: 0x06002D62 RID: 11618 RVA: 0x000D4F90 File Offset: 0x000D3190
		// (set) Token: 0x06002D63 RID: 11619 RVA: 0x000D4FC4 File Offset: 0x000D31C4
		public unsafe RenderChain m_Owner
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.NativeFieldInfoPtr_m_Owner);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderChain>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.NativeFieldInfoPtr_m_Owner), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E29 RID: 3625
		// (get) Token: 0x06002D64 RID: 11620 RVA: 0x000D4FEC File Offset: 0x000D31EC
		// (set) Token: 0x06002D65 RID: 11621 RVA: 0x000D5020 File Offset: 0x000D3220
		public unsafe List<UIRStylePainter.Entry> m_Entries
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.NativeFieldInfoPtr_m_Entries);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<UIRStylePainter.Entry>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.NativeFieldInfoPtr_m_Entries), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E2A RID: 3626
		// (get) Token: 0x06002D66 RID: 11622 RVA: 0x000D5048 File Offset: 0x000D3248
		// (set) Token: 0x06002D67 RID: 11623 RVA: 0x000D507C File Offset: 0x000D327C
		public unsafe AtlasBase m_Atlas
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.NativeFieldInfoPtr_m_Atlas);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AtlasBase>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.NativeFieldInfoPtr_m_Atlas), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E2B RID: 3627
		// (get) Token: 0x06002D68 RID: 11624 RVA: 0x000D50A4 File Offset: 0x000D32A4
		// (set) Token: 0x06002D69 RID: 11625 RVA: 0x000D50D8 File Offset: 0x000D32D8
		public unsafe VectorImageManager m_VectorImageManager
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.NativeFieldInfoPtr_m_VectorImageManager);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VectorImageManager>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.NativeFieldInfoPtr_m_VectorImageManager), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E2C RID: 3628
		// (get) Token: 0x06002D6A RID: 11626 RVA: 0x000D5100 File Offset: 0x000D3300
		// (set) Token: 0x06002D6B RID: 11627 RVA: 0x000D5132 File Offset: 0x000D3332
		public UIRStylePainter.Entry m_CurrentEntry
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.NativeFieldInfoPtr_m_CurrentEntry);
				return new UIRStylePainter.Entry(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UIRStylePainter.Entry>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.NativeFieldInfoPtr_m_CurrentEntry), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<UIRStylePainter.Entry>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000E2D RID: 3629
		// (get) Token: 0x06002D6C RID: 11628 RVA: 0x000D5168 File Offset: 0x000D3368
		// (set) Token: 0x06002D6D RID: 11629 RVA: 0x000D519A File Offset: 0x000D339A
		public UIRStylePainter.ClosingInfo m_ClosingInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.NativeFieldInfoPtr_m_ClosingInfo);
				return new UIRStylePainter.ClosingInfo(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UIRStylePainter.ClosingInfo>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.NativeFieldInfoPtr_m_ClosingInfo), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<UIRStylePainter.ClosingInfo>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000E2E RID: 3630
		// (get) Token: 0x06002D6E RID: 11630 RVA: 0x000D51D0 File Offset: 0x000D33D0
		// (set) Token: 0x06002D6F RID: 11631 RVA: 0x000D51F8 File Offset: 0x000D33F8
		public unsafe int m_MaskDepth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.NativeFieldInfoPtr_m_MaskDepth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.NativeFieldInfoPtr_m_MaskDepth)) = value;
			}
		}

		// Token: 0x17000E2F RID: 3631
		// (get) Token: 0x06002D70 RID: 11632 RVA: 0x000D521C File Offset: 0x000D341C
		// (set) Token: 0x06002D71 RID: 11633 RVA: 0x000D5244 File Offset: 0x000D3444
		public unsafe int m_StencilRef
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.NativeFieldInfoPtr_m_StencilRef);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.NativeFieldInfoPtr_m_StencilRef)) = value;
			}
		}

		// Token: 0x17000E30 RID: 3632
		// (get) Token: 0x06002D72 RID: 11634 RVA: 0x000D5268 File Offset: 0x000D3468
		// (set) Token: 0x06002D73 RID: 11635 RVA: 0x000D5290 File Offset: 0x000D3490
		public unsafe BMPAlloc m_ClipRectID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.NativeFieldInfoPtr_m_ClipRectID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.NativeFieldInfoPtr_m_ClipRectID)) = value;
			}
		}

		// Token: 0x17000E31 RID: 3633
		// (get) Token: 0x06002D74 RID: 11636 RVA: 0x000D52B4 File Offset: 0x000D34B4
		// (set) Token: 0x06002D75 RID: 11637 RVA: 0x000D52DC File Offset: 0x000D34DC
		public unsafe int m_SVGBackgroundEntryIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.NativeFieldInfoPtr_m_SVGBackgroundEntryIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.NativeFieldInfoPtr_m_SVGBackgroundEntryIndex)) = value;
			}
		}

		// Token: 0x17000E32 RID: 3634
		// (get) Token: 0x06002D76 RID: 11638 RVA: 0x000D5300 File Offset: 0x000D3500
		// (set) Token: 0x06002D77 RID: 11639 RVA: 0x000D5332 File Offset: 0x000D3532
		public UIRStylePainter.TempDataAlloc<Vertex> m_VertsPool
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.NativeFieldInfoPtr_m_VertsPool);
				return new UIRStylePainter.TempDataAlloc<Vertex>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UIRStylePainter.TempDataAlloc<Vertex>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.NativeFieldInfoPtr_m_VertsPool), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<UIRStylePainter.TempDataAlloc<Vertex>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000E33 RID: 3635
		// (get) Token: 0x06002D78 RID: 11640 RVA: 0x000D5368 File Offset: 0x000D3568
		// (set) Token: 0x06002D79 RID: 11641 RVA: 0x000D539A File Offset: 0x000D359A
		public UIRStylePainter.TempDataAlloc<ushort> m_IndicesPool
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.NativeFieldInfoPtr_m_IndicesPool);
				return new UIRStylePainter.TempDataAlloc<ushort>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UIRStylePainter.TempDataAlloc<ushort>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.NativeFieldInfoPtr_m_IndicesPool), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<UIRStylePainter.TempDataAlloc<ushort>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000E34 RID: 3636
		// (get) Token: 0x06002D7A RID: 11642 RVA: 0x000D53D0 File Offset: 0x000D35D0
		// (set) Token: 0x06002D7B RID: 11643 RVA: 0x000D5404 File Offset: 0x000D3604
		public unsafe List<MeshWriteData> m_MeshWriteDataPool
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.NativeFieldInfoPtr_m_MeshWriteDataPool);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MeshWriteData>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.NativeFieldInfoPtr_m_MeshWriteDataPool), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E35 RID: 3637
		// (get) Token: 0x06002D7C RID: 11644 RVA: 0x000D542C File Offset: 0x000D362C
		// (set) Token: 0x06002D7D RID: 11645 RVA: 0x000D5454 File Offset: 0x000D3654
		public unsafe int m_NextMeshWriteDataPoolItem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.NativeFieldInfoPtr_m_NextMeshWriteDataPoolItem);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.NativeFieldInfoPtr_m_NextMeshWriteDataPoolItem)) = value;
			}
		}

		// Token: 0x17000E36 RID: 3638
		// (get) Token: 0x06002D7E RID: 11646 RVA: 0x000D5478 File Offset: 0x000D3678
		// (set) Token: 0x06002D7F RID: 11647 RVA: 0x000D54AC File Offset: 0x000D36AC
		public unsafe MeshBuilder.AllocMeshData.Allocator m_AllocRawVertsIndicesDelegate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.NativeFieldInfoPtr_m_AllocRawVertsIndicesDelegate);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MeshBuilder.AllocMeshData.Allocator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.NativeFieldInfoPtr_m_AllocRawVertsIndicesDelegate), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E37 RID: 3639
		// (get) Token: 0x06002D80 RID: 11648 RVA: 0x000D54D4 File Offset: 0x000D36D4
		// (set) Token: 0x06002D81 RID: 11649 RVA: 0x000D5508 File Offset: 0x000D3708
		public unsafe MeshBuilder.AllocMeshData.Allocator m_AllocThroughDrawMeshDelegate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.NativeFieldInfoPtr_m_AllocThroughDrawMeshDelegate);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MeshBuilder.AllocMeshData.Allocator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.NativeFieldInfoPtr_m_AllocThroughDrawMeshDelegate), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E38 RID: 3640
		// (get) Token: 0x06002D82 RID: 11650 RVA: 0x000D5530 File Offset: 0x000D3730
		// (set) Token: 0x06002D83 RID: 11651 RVA: 0x000D5564 File Offset: 0x000D3764
		public unsafe MeshBuilder.AllocMeshData.Allocator m_AllocThroughDrawGradientsDelegate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.NativeFieldInfoPtr_m_AllocThroughDrawGradientsDelegate);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MeshBuilder.AllocMeshData.Allocator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.NativeFieldInfoPtr_m_AllocThroughDrawGradientsDelegate), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E39 RID: 3641
		// (get) Token: 0x06002D84 RID: 11652 RVA: 0x000D558C File Offset: 0x000D378C
		// (set) Token: 0x06002D85 RID: 11653 RVA: 0x000D55C0 File Offset: 0x000D37C0
		public unsafe MeshGenerationContext field_Private_MeshGenerationContext_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.NativeFieldInfoPtr_field_Private_MeshGenerationContext_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MeshGenerationContext>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.NativeFieldInfoPtr_field_Private_MeshGenerationContext_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E3A RID: 3642
		// (get) Token: 0x06002D86 RID: 11654 RVA: 0x000D55E8 File Offset: 0x000D37E8
		// (set) Token: 0x06002D87 RID: 11655 RVA: 0x000D561C File Offset: 0x000D381C
		public unsafe VisualElement field_Private_VisualElement_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.NativeFieldInfoPtr_field_Private_VisualElement_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.NativeFieldInfoPtr_field_Private_VisualElement_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E3B RID: 3643
		// (get) Token: 0x06002D88 RID: 11656 RVA: 0x000D5644 File Offset: 0x000D3844
		// (set) Token: 0x06002D89 RID: 11657 RVA: 0x000D566C File Offset: 0x000D386C
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17000E3C RID: 3644
		// (get) Token: 0x06002D8A RID: 11658 RVA: 0x000D5690 File Offset: 0x000D3890
		// (set) Token: 0x06002D8B RID: 11659 RVA: 0x000D56B8 File Offset: 0x000D38B8
		public unsafe int field_Private_Int32_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.NativeFieldInfoPtr_field_Private_Int32_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
			}
		}

		// Token: 0x17000E3D RID: 3645
		// (get) Token: 0x06002D8C RID: 11660 RVA: 0x000D56DC File Offset: 0x000D38DC
		// (set) Token: 0x06002D8D RID: 11661 RVA: 0x000D5704 File Offset: 0x000D3904
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x04001F94 RID: 8084
		private static readonly IntPtr NativeFieldInfoPtr_m_Owner;

		// Token: 0x04001F95 RID: 8085
		private static readonly IntPtr NativeFieldInfoPtr_m_Entries;

		// Token: 0x04001F96 RID: 8086
		private static readonly IntPtr NativeFieldInfoPtr_m_Atlas;

		// Token: 0x04001F97 RID: 8087
		private static readonly IntPtr NativeFieldInfoPtr_m_VectorImageManager;

		// Token: 0x04001F98 RID: 8088
		private static readonly IntPtr NativeFieldInfoPtr_m_CurrentEntry;

		// Token: 0x04001F99 RID: 8089
		private static readonly IntPtr NativeFieldInfoPtr_m_ClosingInfo;

		// Token: 0x04001F9A RID: 8090
		private static readonly IntPtr NativeFieldInfoPtr_m_MaskDepth;

		// Token: 0x04001F9B RID: 8091
		private static readonly IntPtr NativeFieldInfoPtr_m_StencilRef;

		// Token: 0x04001F9C RID: 8092
		private static readonly IntPtr NativeFieldInfoPtr_m_ClipRectID;

		// Token: 0x04001F9D RID: 8093
		private static readonly IntPtr NativeFieldInfoPtr_m_SVGBackgroundEntryIndex;

		// Token: 0x04001F9E RID: 8094
		private static readonly IntPtr NativeFieldInfoPtr_m_VertsPool;

		// Token: 0x04001F9F RID: 8095
		private static readonly IntPtr NativeFieldInfoPtr_m_IndicesPool;

		// Token: 0x04001FA0 RID: 8096
		private static readonly IntPtr NativeFieldInfoPtr_m_MeshWriteDataPool;

		// Token: 0x04001FA1 RID: 8097
		private static readonly IntPtr NativeFieldInfoPtr_m_NextMeshWriteDataPoolItem;

		// Token: 0x04001FA2 RID: 8098
		private static readonly IntPtr NativeFieldInfoPtr_m_AllocRawVertsIndicesDelegate;

		// Token: 0x04001FA3 RID: 8099
		private static readonly IntPtr NativeFieldInfoPtr_m_AllocThroughDrawMeshDelegate;

		// Token: 0x04001FA4 RID: 8100
		private static readonly IntPtr NativeFieldInfoPtr_m_AllocThroughDrawGradientsDelegate;

		// Token: 0x04001FA5 RID: 8101
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_MeshGenerationContext_0;

		// Token: 0x04001FA6 RID: 8102
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_VisualElement_0;

		// Token: 0x04001FA7 RID: 8103
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04001FA8 RID: 8104
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

		// Token: 0x04001FA9 RID: 8105
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04001FAA RID: 8106
		private static readonly IntPtr NativeMethodInfoPtr_GetPooledMeshWriteData_Private_MeshWriteData_0;

		// Token: 0x04001FAB RID: 8107
		private static readonly IntPtr NativeMethodInfoPtr_AllocRawVertsIndices_Private_MeshWriteData_UInt32_UInt32_byref_AllocMeshData_0;

		// Token: 0x04001FAC RID: 8108
		private static readonly IntPtr NativeMethodInfoPtr_AllocThroughDrawMesh_Private_MeshWriteData_UInt32_UInt32_byref_AllocMeshData_0;

		// Token: 0x04001FAD RID: 8109
		private static readonly IntPtr NativeMethodInfoPtr_AllocThroughDrawGradients_Private_MeshWriteData_UInt32_UInt32_byref_AllocMeshData_0;

		// Token: 0x04001FAE RID: 8110
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RenderChain_0;

		// Token: 0x04001FAF RID: 8111
		private static readonly IntPtr NativeMethodInfoPtr_get_meshGenerationContext_Public_get_MeshGenerationContext_0;

		// Token: 0x04001FB0 RID: 8112
		private static readonly IntPtr NativeMethodInfoPtr_get_currentElement_Public_get_VisualElement_0;

		// Token: 0x04001FB1 RID: 8113
		private static readonly IntPtr NativeMethodInfoPtr_set_currentElement_Private_set_Void_VisualElement_0;

		// Token: 0x04001FB2 RID: 8114
		private static readonly IntPtr NativeMethodInfoPtr_get_entries_Public_get_List_1_Entry_0;

		// Token: 0x04001FB3 RID: 8115
		private static readonly IntPtr NativeMethodInfoPtr_get_closingInfo_Public_get_ClosingInfo_0;

		// Token: 0x04001FB4 RID: 8116
		private static readonly IntPtr NativeMethodInfoPtr_get_totalVertices_Public_get_Int32_0;

		// Token: 0x04001FB5 RID: 8117
		private static readonly IntPtr NativeMethodInfoPtr_set_totalVertices_Private_set_Void_Int32_0;

		// Token: 0x04001FB6 RID: 8118
		private static readonly IntPtr NativeMethodInfoPtr_get_totalIndices_Public_get_Int32_0;

		// Token: 0x04001FB7 RID: 8119
		private static readonly IntPtr NativeMethodInfoPtr_set_totalIndices_Private_set_Void_Int32_0;

		// Token: 0x04001FB8 RID: 8120
		private static readonly IntPtr NativeMethodInfoPtr_get_disposed_Protected_get_Boolean_0;

		// Token: 0x04001FB9 RID: 8121
		private static readonly IntPtr NativeMethodInfoPtr_set_disposed_Private_set_Void_Boolean_0;

		// Token: 0x04001FBA RID: 8122
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04001FBB RID: 8123
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Void_Boolean_0;

		// Token: 0x04001FBC RID: 8124
		private static readonly IntPtr NativeMethodInfoPtr_Begin_Public_Void_VisualElement_0;

		// Token: 0x04001FBD RID: 8125
		private static readonly IntPtr NativeMethodInfoPtr_LandClipUnregisterMeshDrawCommand_Public_Void_RenderChainCommand_0;

		// Token: 0x04001FBE RID: 8126
		private static readonly IntPtr NativeMethodInfoPtr_LandClipRegisterMesh_Public_Void_NativeSlice_1_Vertex_NativeSlice_1_UInt16_Int32_0;

		// Token: 0x04001FBF RID: 8127
		private static readonly IntPtr NativeMethodInfoPtr_AddGradientsEntry_Public_MeshWriteData_Int32_Int32_TextureId_Material_MeshFlags_0;

		// Token: 0x04001FC0 RID: 8128
		private static readonly IntPtr NativeMethodInfoPtr_DrawMesh_Public_Virtual_Final_New_MeshWriteData_Int32_Int32_Texture_Material_MeshFlags_0;

		// Token: 0x04001FC1 RID: 8129
		private static readonly IntPtr NativeMethodInfoPtr_DrawText_Public_Virtual_Final_New_Void_TextParams_ITextHandle_Single_0;

		// Token: 0x04001FC2 RID: 8130
		private static readonly IntPtr NativeMethodInfoPtr_DrawTextNative_Internal_Void_TextParams_ITextHandle_Single_0;

		// Token: 0x04001FC3 RID: 8131
		private static readonly IntPtr NativeMethodInfoPtr_DrawTextCore_Internal_Void_TextParams_ITextHandle_Single_0;

		// Token: 0x04001FC4 RID: 8132
		private static readonly IntPtr NativeMethodInfoPtr_DrawRectangle_Public_Virtual_Final_New_Void_RectangleParams_0;

		// Token: 0x04001FC5 RID: 8133
		private static readonly IntPtr NativeMethodInfoPtr_DrawBorder_Public_Virtual_Final_New_Void_BorderParams_0;

		// Token: 0x04001FC6 RID: 8134
		private static readonly IntPtr NativeMethodInfoPtr_DrawImmediate_Public_Virtual_Final_New_Void_Action_Boolean_0;

		// Token: 0x04001FC7 RID: 8135
		private static readonly IntPtr NativeMethodInfoPtr_get_visualElement_Public_Virtual_Final_New_get_VisualElement_0;

		// Token: 0x04001FC8 RID: 8136
		private static readonly IntPtr NativeMethodInfoPtr_DrawVisualElementBackground_Public_Void_0;

		// Token: 0x04001FC9 RID: 8137
		private static readonly IntPtr NativeMethodInfoPtr_DrawVisualElementBorder_Public_Void_0;

		// Token: 0x04001FCA RID: 8138
		private static readonly IntPtr NativeMethodInfoPtr_ApplyVisualElementClipping_Public_Void_0;

		// Token: 0x04001FCB RID: 8139
		private static readonly IntPtr NativeMethodInfoPtr_AdjustSpriteWinding_Private_Il2CppStructArray_1_UInt16_Il2CppStructArray_1_Vector2_Il2CppStructArray_1_UInt16_0;

		// Token: 0x04001FCC RID: 8140
		private static readonly IntPtr NativeMethodInfoPtr_DrawSprite_Public_Void_RectangleParams_0;

		// Token: 0x04001FCD RID: 8141
		private static readonly IntPtr NativeMethodInfoPtr_ApplyInset_Private_Void_byref_RectangleParams_Texture_0;

		// Token: 0x04001FCE RID: 8142
		private static readonly IntPtr NativeMethodInfoPtr_DrawVectorImage_Public_Void_RectangleParams_0;

		// Token: 0x04001FCF RID: 8143
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Internal_Void_0;

		// Token: 0x04001FD0 RID: 8144
		private static readonly IntPtr NativeMethodInfoPtr_ValidateMeshWriteData_Private_Void_0;

		// Token: 0x04001FD1 RID: 8145
		private static readonly IntPtr NativeMethodInfoPtr_GenerateStencilClipEntryForRoundedRectBackground_Private_Void_0;

		// Token: 0x04001FD2 RID: 8146
		private static readonly IntPtr NativeMethodInfoPtr_GenerateStencilClipEntryForSVGBackground_Private_Void_0;

		// Token: 0x0200034D RID: 845
		public sealed class Entry : ValueType
		{
			// Token: 0x06002D8E RID: 11662 RVA: 0x000D5728 File Offset: 0x000D3928
			// Note: this type is marked as 'beforefieldinit'.
			static Entry()
			{
				Il2CppClassPointerStore<UIRStylePainter.Entry>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, "Entry");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UIRStylePainter.Entry>.NativeClassPtr);
				UIRStylePainter.Entry.NativeFieldInfoPtr_vertices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter.Entry>.NativeClassPtr, "vertices");
				UIRStylePainter.Entry.NativeFieldInfoPtr_indices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter.Entry>.NativeClassPtr, "indices");
				UIRStylePainter.Entry.NativeFieldInfoPtr_material = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter.Entry>.NativeClassPtr, "material");
				UIRStylePainter.Entry.NativeFieldInfoPtr_custom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter.Entry>.NativeClassPtr, "custom");
				UIRStylePainter.Entry.NativeFieldInfoPtr_font = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter.Entry>.NativeClassPtr, "font");
				UIRStylePainter.Entry.NativeFieldInfoPtr_fontTexSDFScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter.Entry>.NativeClassPtr, "fontTexSDFScale");
				UIRStylePainter.Entry.NativeFieldInfoPtr_texture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter.Entry>.NativeClassPtr, "texture");
				UIRStylePainter.Entry.NativeFieldInfoPtr_customCommand = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter.Entry>.NativeClassPtr, "customCommand");
				UIRStylePainter.Entry.NativeFieldInfoPtr_clipRectID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter.Entry>.NativeClassPtr, "clipRectID");
				UIRStylePainter.Entry.NativeFieldInfoPtr_addFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter.Entry>.NativeClassPtr, "addFlags");
				UIRStylePainter.Entry.NativeFieldInfoPtr_uvIsDisplacement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter.Entry>.NativeClassPtr, "uvIsDisplacement");
				UIRStylePainter.Entry.NativeFieldInfoPtr_isTextEntry = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter.Entry>.NativeClassPtr, "isTextEntry");
				UIRStylePainter.Entry.NativeFieldInfoPtr_isClipRegisterEntry = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter.Entry>.NativeClassPtr, "isClipRegisterEntry");
				UIRStylePainter.Entry.NativeFieldInfoPtr_stencilRef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter.Entry>.NativeClassPtr, "stencilRef");
				UIRStylePainter.Entry.NativeFieldInfoPtr_maskDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter.Entry>.NativeClassPtr, "maskDepth");
			}

			// Token: 0x06002D8F RID: 11663 RVA: 0x0000679C File Offset: 0x0000499C
			public Entry(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06002D90 RID: 11664 RVA: 0x000D587F File Offset: 0x000D3A7F
			public Entry()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UIRStylePainter.Entry>.NativeClassPtr))
			{
			}

			// Token: 0x17000E46 RID: 3654
			// (get) Token: 0x06002D91 RID: 11665 RVA: 0x000D5894 File Offset: 0x000D3A94
			// (set) Token: 0x06002D92 RID: 11666 RVA: 0x000D58C6 File Offset: 0x000D3AC6
			public NativeSlice<Vertex> vertices
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.Entry.NativeFieldInfoPtr_vertices);
					return new NativeSlice<Vertex>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeSlice<Vertex>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.Entry.NativeFieldInfoPtr_vertices), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeSlice<Vertex>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000E47 RID: 3655
			// (get) Token: 0x06002D93 RID: 11667 RVA: 0x000D58FC File Offset: 0x000D3AFC
			// (set) Token: 0x06002D94 RID: 11668 RVA: 0x000D592E File Offset: 0x000D3B2E
			public NativeSlice<ushort> indices
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.Entry.NativeFieldInfoPtr_indices);
					return new NativeSlice<ushort>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeSlice<ushort>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.Entry.NativeFieldInfoPtr_indices), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeSlice<ushort>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000E48 RID: 3656
			// (get) Token: 0x06002D95 RID: 11669 RVA: 0x000D5964 File Offset: 0x000D3B64
			// (set) Token: 0x06002D96 RID: 11670 RVA: 0x000D5998 File Offset: 0x000D3B98
			public unsafe Material material
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.Entry.NativeFieldInfoPtr_material);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.Entry.NativeFieldInfoPtr_material), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000E49 RID: 3657
			// (get) Token: 0x06002D97 RID: 11671 RVA: 0x000D59C0 File Offset: 0x000D3BC0
			// (set) Token: 0x06002D98 RID: 11672 RVA: 0x000D59F4 File Offset: 0x000D3BF4
			public unsafe Texture custom
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.Entry.NativeFieldInfoPtr_custom);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.Entry.NativeFieldInfoPtr_custom), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000E4A RID: 3658
			// (get) Token: 0x06002D99 RID: 11673 RVA: 0x000D5A1C File Offset: 0x000D3C1C
			// (set) Token: 0x06002D9A RID: 11674 RVA: 0x000D5A50 File Offset: 0x000D3C50
			public unsafe Texture font
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.Entry.NativeFieldInfoPtr_font);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.Entry.NativeFieldInfoPtr_font), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000E4B RID: 3659
			// (get) Token: 0x06002D9B RID: 11675 RVA: 0x000D5A78 File Offset: 0x000D3C78
			// (set) Token: 0x06002D9C RID: 11676 RVA: 0x000D5AA0 File Offset: 0x000D3CA0
			public unsafe float fontTexSDFScale
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.Entry.NativeFieldInfoPtr_fontTexSDFScale);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.Entry.NativeFieldInfoPtr_fontTexSDFScale)) = value;
				}
			}

			// Token: 0x17000E4C RID: 3660
			// (get) Token: 0x06002D9D RID: 11677 RVA: 0x000D5AC4 File Offset: 0x000D3CC4
			// (set) Token: 0x06002D9E RID: 11678 RVA: 0x000D5AEC File Offset: 0x000D3CEC
			public unsafe TextureId texture
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.Entry.NativeFieldInfoPtr_texture);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.Entry.NativeFieldInfoPtr_texture)) = value;
				}
			}

			// Token: 0x17000E4D RID: 3661
			// (get) Token: 0x06002D9F RID: 11679 RVA: 0x000D5B10 File Offset: 0x000D3D10
			// (set) Token: 0x06002DA0 RID: 11680 RVA: 0x000D5B44 File Offset: 0x000D3D44
			public unsafe RenderChainCommand customCommand
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.Entry.NativeFieldInfoPtr_customCommand);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderChainCommand>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.Entry.NativeFieldInfoPtr_customCommand), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000E4E RID: 3662
			// (get) Token: 0x06002DA1 RID: 11681 RVA: 0x000D5B6C File Offset: 0x000D3D6C
			// (set) Token: 0x06002DA2 RID: 11682 RVA: 0x000D5B94 File Offset: 0x000D3D94
			public unsafe BMPAlloc clipRectID
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.Entry.NativeFieldInfoPtr_clipRectID);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.Entry.NativeFieldInfoPtr_clipRectID)) = value;
				}
			}

			// Token: 0x17000E4F RID: 3663
			// (get) Token: 0x06002DA3 RID: 11683 RVA: 0x000D5BB8 File Offset: 0x000D3DB8
			// (set) Token: 0x06002DA4 RID: 11684 RVA: 0x000D5BE0 File Offset: 0x000D3DE0
			public unsafe VertexFlags addFlags
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.Entry.NativeFieldInfoPtr_addFlags);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.Entry.NativeFieldInfoPtr_addFlags)) = value;
				}
			}

			// Token: 0x17000E50 RID: 3664
			// (get) Token: 0x06002DA5 RID: 11685 RVA: 0x000D5C04 File Offset: 0x000D3E04
			// (set) Token: 0x06002DA6 RID: 11686 RVA: 0x000D5C2C File Offset: 0x000D3E2C
			public unsafe bool uvIsDisplacement
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.Entry.NativeFieldInfoPtr_uvIsDisplacement);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.Entry.NativeFieldInfoPtr_uvIsDisplacement)) = value;
				}
			}

			// Token: 0x17000E51 RID: 3665
			// (get) Token: 0x06002DA7 RID: 11687 RVA: 0x000D5C50 File Offset: 0x000D3E50
			// (set) Token: 0x06002DA8 RID: 11688 RVA: 0x000D5C78 File Offset: 0x000D3E78
			public unsafe bool isTextEntry
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.Entry.NativeFieldInfoPtr_isTextEntry);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.Entry.NativeFieldInfoPtr_isTextEntry)) = value;
				}
			}

			// Token: 0x17000E52 RID: 3666
			// (get) Token: 0x06002DA9 RID: 11689 RVA: 0x000D5C9C File Offset: 0x000D3E9C
			// (set) Token: 0x06002DAA RID: 11690 RVA: 0x000D5CC4 File Offset: 0x000D3EC4
			public unsafe bool isClipRegisterEntry
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.Entry.NativeFieldInfoPtr_isClipRegisterEntry);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.Entry.NativeFieldInfoPtr_isClipRegisterEntry)) = value;
				}
			}

			// Token: 0x17000E53 RID: 3667
			// (get) Token: 0x06002DAB RID: 11691 RVA: 0x000D5CE8 File Offset: 0x000D3EE8
			// (set) Token: 0x06002DAC RID: 11692 RVA: 0x000D5D10 File Offset: 0x000D3F10
			public unsafe int stencilRef
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.Entry.NativeFieldInfoPtr_stencilRef);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.Entry.NativeFieldInfoPtr_stencilRef)) = value;
				}
			}

			// Token: 0x17000E54 RID: 3668
			// (get) Token: 0x06002DAD RID: 11693 RVA: 0x000D5D34 File Offset: 0x000D3F34
			// (set) Token: 0x06002DAE RID: 11694 RVA: 0x000D5D5C File Offset: 0x000D3F5C
			public unsafe int maskDepth
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.Entry.NativeFieldInfoPtr_maskDepth);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.Entry.NativeFieldInfoPtr_maskDepth)) = value;
				}
			}

			// Token: 0x04001FD3 RID: 8147
			private static readonly IntPtr NativeFieldInfoPtr_vertices;

			// Token: 0x04001FD4 RID: 8148
			private static readonly IntPtr NativeFieldInfoPtr_indices;

			// Token: 0x04001FD5 RID: 8149
			private static readonly IntPtr NativeFieldInfoPtr_material;

			// Token: 0x04001FD6 RID: 8150
			private static readonly IntPtr NativeFieldInfoPtr_custom;

			// Token: 0x04001FD7 RID: 8151
			private static readonly IntPtr NativeFieldInfoPtr_font;

			// Token: 0x04001FD8 RID: 8152
			private static readonly IntPtr NativeFieldInfoPtr_fontTexSDFScale;

			// Token: 0x04001FD9 RID: 8153
			private static readonly IntPtr NativeFieldInfoPtr_texture;

			// Token: 0x04001FDA RID: 8154
			private static readonly IntPtr NativeFieldInfoPtr_customCommand;

			// Token: 0x04001FDB RID: 8155
			private static readonly IntPtr NativeFieldInfoPtr_clipRectID;

			// Token: 0x04001FDC RID: 8156
			private static readonly IntPtr NativeFieldInfoPtr_addFlags;

			// Token: 0x04001FDD RID: 8157
			private static readonly IntPtr NativeFieldInfoPtr_uvIsDisplacement;

			// Token: 0x04001FDE RID: 8158
			private static readonly IntPtr NativeFieldInfoPtr_isTextEntry;

			// Token: 0x04001FDF RID: 8159
			private static readonly IntPtr NativeFieldInfoPtr_isClipRegisterEntry;

			// Token: 0x04001FE0 RID: 8160
			private static readonly IntPtr NativeFieldInfoPtr_stencilRef;

			// Token: 0x04001FE1 RID: 8161
			private static readonly IntPtr NativeFieldInfoPtr_maskDepth;
		}

		// Token: 0x0200034E RID: 846
		public sealed class ClosingInfo : ValueType
		{
			// Token: 0x06002DAF RID: 11695 RVA: 0x000D5D80 File Offset: 0x000D3F80
			// Note: this type is marked as 'beforefieldinit'.
			static ClosingInfo()
			{
				Il2CppClassPointerStore<UIRStylePainter.ClosingInfo>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, "ClosingInfo");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UIRStylePainter.ClosingInfo>.NativeClassPtr);
				UIRStylePainter.ClosingInfo.NativeFieldInfoPtr_needsClosing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter.ClosingInfo>.NativeClassPtr, "needsClosing");
				UIRStylePainter.ClosingInfo.NativeFieldInfoPtr_popViewMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter.ClosingInfo>.NativeClassPtr, "popViewMatrix");
				UIRStylePainter.ClosingInfo.NativeFieldInfoPtr_popScissorClip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter.ClosingInfo>.NativeClassPtr, "popScissorClip");
				UIRStylePainter.ClosingInfo.NativeFieldInfoPtr_blitAndPopRenderTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter.ClosingInfo>.NativeClassPtr, "blitAndPopRenderTexture");
				UIRStylePainter.ClosingInfo.NativeFieldInfoPtr_PopDefaultMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter.ClosingInfo>.NativeClassPtr, "PopDefaultMaterial");
				UIRStylePainter.ClosingInfo.NativeFieldInfoPtr_clipUnregisterDrawCommand = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter.ClosingInfo>.NativeClassPtr, "clipUnregisterDrawCommand");
				UIRStylePainter.ClosingInfo.NativeFieldInfoPtr_clipperRegisterVertices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter.ClosingInfo>.NativeClassPtr, "clipperRegisterVertices");
				UIRStylePainter.ClosingInfo.NativeFieldInfoPtr_clipperRegisterIndices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter.ClosingInfo>.NativeClassPtr, "clipperRegisterIndices");
				UIRStylePainter.ClosingInfo.NativeFieldInfoPtr_clipperRegisterIndexOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter.ClosingInfo>.NativeClassPtr, "clipperRegisterIndexOffset");
				UIRStylePainter.ClosingInfo.NativeFieldInfoPtr_maskStencilRef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter.ClosingInfo>.NativeClassPtr, "maskStencilRef");
			}

			// Token: 0x06002DB0 RID: 11696 RVA: 0x0000679C File Offset: 0x0000499C
			public ClosingInfo(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06002DB1 RID: 11697 RVA: 0x000D5E73 File Offset: 0x000D4073
			public ClosingInfo()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UIRStylePainter.ClosingInfo>.NativeClassPtr))
			{
			}

			// Token: 0x17000E55 RID: 3669
			// (get) Token: 0x06002DB2 RID: 11698 RVA: 0x000D5E88 File Offset: 0x000D4088
			// (set) Token: 0x06002DB3 RID: 11699 RVA: 0x000D5EB0 File Offset: 0x000D40B0
			public unsafe bool needsClosing
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.ClosingInfo.NativeFieldInfoPtr_needsClosing);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.ClosingInfo.NativeFieldInfoPtr_needsClosing)) = value;
				}
			}

			// Token: 0x17000E56 RID: 3670
			// (get) Token: 0x06002DB4 RID: 11700 RVA: 0x000D5ED4 File Offset: 0x000D40D4
			// (set) Token: 0x06002DB5 RID: 11701 RVA: 0x000D5EFC File Offset: 0x000D40FC
			public unsafe bool popViewMatrix
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.ClosingInfo.NativeFieldInfoPtr_popViewMatrix);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.ClosingInfo.NativeFieldInfoPtr_popViewMatrix)) = value;
				}
			}

			// Token: 0x17000E57 RID: 3671
			// (get) Token: 0x06002DB6 RID: 11702 RVA: 0x000D5F20 File Offset: 0x000D4120
			// (set) Token: 0x06002DB7 RID: 11703 RVA: 0x000D5F48 File Offset: 0x000D4148
			public unsafe bool popScissorClip
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.ClosingInfo.NativeFieldInfoPtr_popScissorClip);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.ClosingInfo.NativeFieldInfoPtr_popScissorClip)) = value;
				}
			}

			// Token: 0x17000E58 RID: 3672
			// (get) Token: 0x06002DB8 RID: 11704 RVA: 0x000D5F6C File Offset: 0x000D416C
			// (set) Token: 0x06002DB9 RID: 11705 RVA: 0x000D5F94 File Offset: 0x000D4194
			public unsafe bool blitAndPopRenderTexture
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.ClosingInfo.NativeFieldInfoPtr_blitAndPopRenderTexture);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.ClosingInfo.NativeFieldInfoPtr_blitAndPopRenderTexture)) = value;
				}
			}

			// Token: 0x17000E59 RID: 3673
			// (get) Token: 0x06002DBA RID: 11706 RVA: 0x000D5FB8 File Offset: 0x000D41B8
			// (set) Token: 0x06002DBB RID: 11707 RVA: 0x000D5FE0 File Offset: 0x000D41E0
			public unsafe bool PopDefaultMaterial
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.ClosingInfo.NativeFieldInfoPtr_PopDefaultMaterial);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.ClosingInfo.NativeFieldInfoPtr_PopDefaultMaterial)) = value;
				}
			}

			// Token: 0x17000E5A RID: 3674
			// (get) Token: 0x06002DBC RID: 11708 RVA: 0x000D6004 File Offset: 0x000D4204
			// (set) Token: 0x06002DBD RID: 11709 RVA: 0x000D6038 File Offset: 0x000D4238
			public unsafe RenderChainCommand clipUnregisterDrawCommand
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.ClosingInfo.NativeFieldInfoPtr_clipUnregisterDrawCommand);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderChainCommand>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.ClosingInfo.NativeFieldInfoPtr_clipUnregisterDrawCommand), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000E5B RID: 3675
			// (get) Token: 0x06002DBE RID: 11710 RVA: 0x000D6060 File Offset: 0x000D4260
			// (set) Token: 0x06002DBF RID: 11711 RVA: 0x000D6092 File Offset: 0x000D4292
			public NativeSlice<Vertex> clipperRegisterVertices
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.ClosingInfo.NativeFieldInfoPtr_clipperRegisterVertices);
					return new NativeSlice<Vertex>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeSlice<Vertex>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.ClosingInfo.NativeFieldInfoPtr_clipperRegisterVertices), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeSlice<Vertex>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000E5C RID: 3676
			// (get) Token: 0x06002DC0 RID: 11712 RVA: 0x000D60C8 File Offset: 0x000D42C8
			// (set) Token: 0x06002DC1 RID: 11713 RVA: 0x000D60FA File Offset: 0x000D42FA
			public NativeSlice<ushort> clipperRegisterIndices
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.ClosingInfo.NativeFieldInfoPtr_clipperRegisterIndices);
					return new NativeSlice<ushort>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeSlice<ushort>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.ClosingInfo.NativeFieldInfoPtr_clipperRegisterIndices), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeSlice<ushort>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000E5D RID: 3677
			// (get) Token: 0x06002DC2 RID: 11714 RVA: 0x000D6130 File Offset: 0x000D4330
			// (set) Token: 0x06002DC3 RID: 11715 RVA: 0x000D6158 File Offset: 0x000D4358
			public unsafe int clipperRegisterIndexOffset
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.ClosingInfo.NativeFieldInfoPtr_clipperRegisterIndexOffset);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.ClosingInfo.NativeFieldInfoPtr_clipperRegisterIndexOffset)) = value;
				}
			}

			// Token: 0x17000E5E RID: 3678
			// (get) Token: 0x06002DC4 RID: 11716 RVA: 0x000D617C File Offset: 0x000D437C
			// (set) Token: 0x06002DC5 RID: 11717 RVA: 0x000D61A4 File Offset: 0x000D43A4
			public unsafe int maskStencilRef
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.ClosingInfo.NativeFieldInfoPtr_maskStencilRef);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.ClosingInfo.NativeFieldInfoPtr_maskStencilRef)) = value;
				}
			}

			// Token: 0x04001FE2 RID: 8162
			private static readonly IntPtr NativeFieldInfoPtr_needsClosing;

			// Token: 0x04001FE3 RID: 8163
			private static readonly IntPtr NativeFieldInfoPtr_popViewMatrix;

			// Token: 0x04001FE4 RID: 8164
			private static readonly IntPtr NativeFieldInfoPtr_popScissorClip;

			// Token: 0x04001FE5 RID: 8165
			private static readonly IntPtr NativeFieldInfoPtr_blitAndPopRenderTexture;

			// Token: 0x04001FE6 RID: 8166
			private static readonly IntPtr NativeFieldInfoPtr_PopDefaultMaterial;

			// Token: 0x04001FE7 RID: 8167
			private static readonly IntPtr NativeFieldInfoPtr_clipUnregisterDrawCommand;

			// Token: 0x04001FE8 RID: 8168
			private static readonly IntPtr NativeFieldInfoPtr_clipperRegisterVertices;

			// Token: 0x04001FE9 RID: 8169
			private static readonly IntPtr NativeFieldInfoPtr_clipperRegisterIndices;

			// Token: 0x04001FEA RID: 8170
			private static readonly IntPtr NativeFieldInfoPtr_clipperRegisterIndexOffset;

			// Token: 0x04001FEB RID: 8171
			private static readonly IntPtr NativeFieldInfoPtr_maskStencilRef;
		}

		// Token: 0x0200034F RID: 847
		public sealed class TempDataAlloc<T> : ValueType where T : new()
		{
			// Token: 0x06002DC6 RID: 11718 RVA: 0x000D61C8 File Offset: 0x000D43C8
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 671827, RefRangeEnd = 671829, XrefRangeStart = 671821, XrefRangeEnd = 671827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TempDataAlloc(int maxPoolElems)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UIRStylePainter.TempDataAlloc<T>>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref maxPoolElems;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRStylePainter.TempDataAlloc<T>.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002DC7 RID: 11719 RVA: 0x000D622C File Offset: 0x000D442C
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 671847, RefRangeEnd = 671849, XrefRangeStart = 671829, XrefRangeEnd = 671847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRStylePainter.TempDataAlloc<T>.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002DC8 RID: 11720 RVA: 0x000D6274 File Offset: 0x000D4474
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 671858, RefRangeEnd = 671865, XrefRangeStart = 671849, XrefRangeEnd = 671858, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NativeSlice<T> Alloc(uint count)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref count;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRStylePainter.TempDataAlloc<T>.NativeMethodInfoPtr_Alloc_Internal_NativeSlice_1_T_UInt32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new NativeSlice<T>(intPtr);
				}
			}

			// Token: 0x06002DC9 RID: 11721 RVA: 0x000D62D8 File Offset: 0x000D44D8
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 671885, RefRangeEnd = 671886, XrefRangeStart = 671865, XrefRangeEnd = 671885, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SessionDone()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRStylePainter.TempDataAlloc<T>.NativeMethodInfoPtr_SessionDone_Internal_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002DCA RID: 11722 RVA: 0x000D6320 File Offset: 0x000D4520
			// Note: this type is marked as 'beforefieldinit'.
			static TempDataAlloc()
			{
				Il2CppClassPointerStore<UIRStylePainter.TempDataAlloc<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UIRStylePainter>.NativeClassPtr, "TempDataAlloc`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UIRStylePainter.TempDataAlloc<T>>.NativeClassPtr);
				UIRStylePainter.TempDataAlloc<T>.NativeFieldInfoPtr_maxPoolElemCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter.TempDataAlloc<T>>.NativeClassPtr, "maxPoolElemCount");
				UIRStylePainter.TempDataAlloc<T>.NativeFieldInfoPtr_pool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter.TempDataAlloc<T>>.NativeClassPtr, "pool");
				UIRStylePainter.TempDataAlloc<T>.NativeFieldInfoPtr_excess = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter.TempDataAlloc<T>>.NativeClassPtr, "excess");
				UIRStylePainter.TempDataAlloc<T>.NativeFieldInfoPtr_takenFromPool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRStylePainter.TempDataAlloc<T>>.NativeClassPtr, "takenFromPool");
				UIRStylePainter.TempDataAlloc<T>.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRStylePainter.TempDataAlloc<T>>.NativeClassPtr, 100668407);
				UIRStylePainter.TempDataAlloc<T>.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRStylePainter.TempDataAlloc<T>>.NativeClassPtr, 100668408);
				UIRStylePainter.TempDataAlloc<T>.NativeMethodInfoPtr_Alloc_Internal_NativeSlice_1_T_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRStylePainter.TempDataAlloc<T>>.NativeClassPtr, 100668409);
				UIRStylePainter.TempDataAlloc<T>.NativeMethodInfoPtr_SessionDone_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRStylePainter.TempDataAlloc<T>>.NativeClassPtr, 100668410);
			}

			// Token: 0x06002DCB RID: 11723 RVA: 0x0000679C File Offset: 0x0000499C
			public TempDataAlloc(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06002DCC RID: 11724 RVA: 0x000D6426 File Offset: 0x000D4626
			public TempDataAlloc()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UIRStylePainter.TempDataAlloc<T>>.NativeClassPtr))
			{
			}

			// Token: 0x17000E5F RID: 3679
			// (get) Token: 0x06002DCD RID: 11725 RVA: 0x000D6438 File Offset: 0x000D4638
			// (set) Token: 0x06002DCE RID: 11726 RVA: 0x000D6460 File Offset: 0x000D4660
			public unsafe int maxPoolElemCount
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.TempDataAlloc<T>.NativeFieldInfoPtr_maxPoolElemCount);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.TempDataAlloc<T>.NativeFieldInfoPtr_maxPoolElemCount)) = value;
				}
			}

			// Token: 0x17000E60 RID: 3680
			// (get) Token: 0x06002DCF RID: 11727 RVA: 0x000D6484 File Offset: 0x000D4684
			// (set) Token: 0x06002DD0 RID: 11728 RVA: 0x000D64B6 File Offset: 0x000D46B6
			public NativeArray<T> pool
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.TempDataAlloc<T>.NativeFieldInfoPtr_pool);
					return new NativeArray<T>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<T>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.TempDataAlloc<T>.NativeFieldInfoPtr_pool), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<T>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000E61 RID: 3681
			// (get) Token: 0x06002DD1 RID: 11729 RVA: 0x000D64EC File Offset: 0x000D46EC
			// (set) Token: 0x06002DD2 RID: 11730 RVA: 0x000D6520 File Offset: 0x000D4720
			public unsafe List<NativeArray<T>> excess
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.TempDataAlloc<T>.NativeFieldInfoPtr_excess);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<NativeArray<T>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.TempDataAlloc<T>.NativeFieldInfoPtr_excess), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000E62 RID: 3682
			// (get) Token: 0x06002DD3 RID: 11731 RVA: 0x000D6548 File Offset: 0x000D4748
			// (set) Token: 0x06002DD4 RID: 11732 RVA: 0x000D6570 File Offset: 0x000D4770
			public unsafe uint takenFromPool
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.TempDataAlloc<T>.NativeFieldInfoPtr_takenFromPool);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRStylePainter.TempDataAlloc<T>.NativeFieldInfoPtr_takenFromPool)) = value;
				}
			}

			// Token: 0x04001FEC RID: 8172
			private static readonly IntPtr NativeFieldInfoPtr_maxPoolElemCount;

			// Token: 0x04001FED RID: 8173
			private static readonly IntPtr NativeFieldInfoPtr_pool;

			// Token: 0x04001FEE RID: 8174
			private static readonly IntPtr NativeFieldInfoPtr_excess;

			// Token: 0x04001FEF RID: 8175
			private static readonly IntPtr NativeFieldInfoPtr_takenFromPool;

			// Token: 0x04001FF0 RID: 8176
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04001FF1 RID: 8177
			private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

			// Token: 0x04001FF2 RID: 8178
			private static readonly IntPtr NativeMethodInfoPtr_Alloc_Internal_NativeSlice_1_T_UInt32_0;

			// Token: 0x04001FF3 RID: 8179
			private static readonly IntPtr NativeMethodInfoPtr_SessionDone_Internal_Void_0;
		}
	}
}
