using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Unity.Collections;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x02000342 RID: 834
	public class Page : Object
	{
		// Token: 0x06002C7B RID: 11387 RVA: 0x000CFA50 File Offset: 0x000CDC50
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 670263, RefRangeEnd = 670265, XrefRangeStart = 670243, XrefRangeEnd = 670263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Page(uint vertexMaxCount, uint indexMaxCount, uint maxQueuedFrameCount, bool mockPage)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Page>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref vertexMaxCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indexMaxCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxQueuedFrameCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mockPage;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Page.NativeMethodInfoPtr__ctor_Public_Void_UInt32_UInt32_UInt32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000DFA RID: 3578
		// (get) Token: 0x06002C7C RID: 11388 RVA: 0x000CFAE8 File Offset: 0x000CDCE8
		// (set) Token: 0x06002C7D RID: 11389 RVA: 0x000CFB38 File Offset: 0x000CDD38
		public unsafe bool disposed
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 52551, RefRangeEnd = 52559, XrefRangeStart = 52551, XrefRangeEnd = 52559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Page.NativeMethodInfoPtr_get_disposed_Protected_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Page.NativeMethodInfoPtr_set_disposed_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002C7E RID: 11390 RVA: 0x000CFB8C File Offset: 0x000CDD8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 670265, XrefRangeEnd = 670269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Page.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002C7F RID: 11391 RVA: 0x000CFBD0 File Offset: 0x000CDDD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 670269, XrefRangeEnd = 670275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Page.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000DFB RID: 3579
		// (get) Token: 0x06002C80 RID: 11392 RVA: 0x000CFC30 File Offset: 0x000CDE30
		public unsafe bool isEmpty
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Page.NativeMethodInfoPtr_get_isEmpty_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002C81 RID: 11393 RVA: 0x000CFC80 File Offset: 0x000CDE80
		// Note: this type is marked as 'beforefieldinit'.
		static Page()
		{
			Il2CppClassPointerStore<Page>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.UIR", "Page");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Page>.NativeClassPtr);
			Page.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Page>.NativeClassPtr, "<disposed>k__BackingField");
			Page.NativeFieldInfoPtr_vertices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Page>.NativeClassPtr, "vertices");
			Page.NativeFieldInfoPtr_indices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Page>.NativeClassPtr, "indices");
			Page.NativeFieldInfoPtr_next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Page>.NativeClassPtr, "next");
			Page.NativeFieldInfoPtr_framesEmpty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Page>.NativeClassPtr, "framesEmpty");
			Page.NativeMethodInfoPtr__ctor_Public_Void_UInt32_UInt32_UInt32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Page>.NativeClassPtr, 100668290);
			Page.NativeMethodInfoPtr_get_disposed_Protected_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Page>.NativeClassPtr, 100668291);
			Page.NativeMethodInfoPtr_set_disposed_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Page>.NativeClassPtr, 100668292);
			Page.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Page>.NativeClassPtr, 100668293);
			Page.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Page>.NativeClassPtr, 100668294);
			Page.NativeMethodInfoPtr_get_isEmpty_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Page>.NativeClassPtr, 100668295);
		}

		// Token: 0x06002C82 RID: 11394 RVA: 0x000022B4 File Offset: 0x000004B4
		public Page(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000DF5 RID: 3573
		// (get) Token: 0x06002C83 RID: 11395 RVA: 0x000CFD8C File Offset: 0x000CDF8C
		// (set) Token: 0x06002C84 RID: 11396 RVA: 0x000CFDB4 File Offset: 0x000CDFB4
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Page.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Page.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x17000DF6 RID: 3574
		// (get) Token: 0x06002C85 RID: 11397 RVA: 0x000CFDD8 File Offset: 0x000CDFD8
		// (set) Token: 0x06002C86 RID: 11398 RVA: 0x000CFE0C File Offset: 0x000CE00C
		public unsafe Page.DataSet<Vertex> vertices
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Page.NativeFieldInfoPtr_vertices);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Page.DataSet<Vertex>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Page.NativeFieldInfoPtr_vertices), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DF7 RID: 3575
		// (get) Token: 0x06002C87 RID: 11399 RVA: 0x000CFE34 File Offset: 0x000CE034
		// (set) Token: 0x06002C88 RID: 11400 RVA: 0x000CFE68 File Offset: 0x000CE068
		public unsafe Page.DataSet<ushort> indices
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Page.NativeFieldInfoPtr_indices);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Page.DataSet<ushort>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Page.NativeFieldInfoPtr_indices), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DF8 RID: 3576
		// (get) Token: 0x06002C89 RID: 11401 RVA: 0x000CFE90 File Offset: 0x000CE090
		// (set) Token: 0x06002C8A RID: 11402 RVA: 0x000CFEC4 File Offset: 0x000CE0C4
		public unsafe Page next
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Page.NativeFieldInfoPtr_next);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Page>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Page.NativeFieldInfoPtr_next), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DF9 RID: 3577
		// (get) Token: 0x06002C8B RID: 11403 RVA: 0x000CFEEC File Offset: 0x000CE0EC
		// (set) Token: 0x06002C8C RID: 11404 RVA: 0x000CFF14 File Offset: 0x000CE114
		public unsafe int framesEmpty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Page.NativeFieldInfoPtr_framesEmpty);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Page.NativeFieldInfoPtr_framesEmpty)) = value;
			}
		}

		// Token: 0x04001F01 RID: 7937
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04001F02 RID: 7938
		private static readonly IntPtr NativeFieldInfoPtr_vertices;

		// Token: 0x04001F03 RID: 7939
		private static readonly IntPtr NativeFieldInfoPtr_indices;

		// Token: 0x04001F04 RID: 7940
		private static readonly IntPtr NativeFieldInfoPtr_next;

		// Token: 0x04001F05 RID: 7941
		private static readonly IntPtr NativeFieldInfoPtr_framesEmpty;

		// Token: 0x04001F06 RID: 7942
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_UInt32_UInt32_UInt32_Boolean_0;

		// Token: 0x04001F07 RID: 7943
		private static readonly IntPtr NativeMethodInfoPtr_get_disposed_Protected_get_Boolean_0;

		// Token: 0x04001F08 RID: 7944
		private static readonly IntPtr NativeMethodInfoPtr_set_disposed_Private_set_Void_Boolean_0;

		// Token: 0x04001F09 RID: 7945
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04001F0A RID: 7946
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0;

		// Token: 0x04001F0B RID: 7947
		private static readonly IntPtr NativeMethodInfoPtr_get_isEmpty_Public_get_Boolean_0;

		// Token: 0x02000343 RID: 835
		public class DataSet<T> : Object where T : new()
		{
			// Token: 0x06002C8D RID: 11405 RVA: 0x000CFF38 File Offset: 0x000CE138
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 670177, RefRangeEnd = 670178, XrefRangeStart = 670164, XrefRangeEnd = 670177, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DataSet(Utility.GPUBufferType bufferType, uint totalCount, uint maxQueuedFrameCount, uint updateRangePoolSize, bool mockBuffer)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Page.DataSet<T>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref bufferType;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref totalCount;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxQueuedFrameCount;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref updateRangePoolSize;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mockBuffer;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Page.DataSet<T>.NativeMethodInfoPtr__ctor_Public_Void_GPUBufferType_UInt32_UInt32_UInt32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000E08 RID: 3592
			// (get) Token: 0x06002C8E RID: 11406 RVA: 0x000CFFE4 File Offset: 0x000CE1E4
			// (set) Token: 0x06002C8F RID: 11407 RVA: 0x000D0034 File Offset: 0x000CE234
			public unsafe bool disposed
			{
				[CallerCount(8)]
				[CachedScanResults(RefRangeStart = 52551, RefRangeEnd = 52559, XrefRangeStart = 52551, XrefRangeEnd = 52559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Page.DataSet<T>.NativeMethodInfoPtr_get_disposed_Protected_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Page.DataSet<T>.NativeMethodInfoPtr_set_disposed_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x06002C90 RID: 11408 RVA: 0x000D0088 File Offset: 0x000CE288
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 670186, RefRangeEnd = 670187, XrefRangeStart = 670178, XrefRangeEnd = 670186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Page.DataSet<T>.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002C91 RID: 11409 RVA: 0x000D00CC File Offset: 0x000CE2CC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 670187, XrefRangeEnd = 670191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Dispose(bool disposing)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref disposing;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Page.DataSet<T>.NativeMethodInfoPtr_Dispose_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002C92 RID: 11410 RVA: 0x000D0120 File Offset: 0x000CE320
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 670208, RefRangeEnd = 670211, XrefRangeStart = 670191, XrefRangeEnd = 670208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void RegisterUpdate(uint start, uint size)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref start;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Page.DataSet<T>.NativeMethodInfoPtr_RegisterUpdate_Public_Void_UInt32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002C93 RID: 11411 RVA: 0x000D0188 File Offset: 0x000CE388
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 670211, XrefRangeEnd = 670232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool HasMappedBufferRange()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Page.DataSet<T>.NativeMethodInfoPtr_HasMappedBufferRange_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06002C94 RID: 11412 RVA: 0x000D01D8 File Offset: 0x000CE3D8
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 670232, RefRangeEnd = 670234, XrefRangeStart = 670232, XrefRangeEnd = 670232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SendUpdates()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Page.DataSet<T>.NativeMethodInfoPtr_SendUpdates_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002C95 RID: 11413 RVA: 0x000D021C File Offset: 0x000CE41C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 670234, XrefRangeEnd = 670240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SendFullRange()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Page.DataSet<T>.NativeMethodInfoPtr_SendFullRange_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002C96 RID: 11414 RVA: 0x000D0260 File Offset: 0x000CE460
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 670240, XrefRangeEnd = 670243, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SendPartialRanges()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Page.DataSet<T>.NativeMethodInfoPtr_SendPartialRanges_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002C97 RID: 11415 RVA: 0x000D02A4 File Offset: 0x000CE4A4
			[CallerCount(0)]
			public unsafe void ResetUpdateState()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Page.DataSet<T>.NativeMethodInfoPtr_ResetUpdateState_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002C98 RID: 11416 RVA: 0x000D02E8 File Offset: 0x000CE4E8
			// Note: this type is marked as 'beforefieldinit'.
			static DataSet()
			{
				Il2CppClassPointerStore<Page.DataSet<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Page>.NativeClassPtr, "DataSet`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Page.DataSet<T>>.NativeClassPtr);
				Page.DataSet<T>.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Page.DataSet<T>>.NativeClassPtr, "<disposed>k__BackingField");
				Page.DataSet<T>.NativeFieldInfoPtr_gpuData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Page.DataSet<T>>.NativeClassPtr, "gpuData");
				Page.DataSet<T>.NativeFieldInfoPtr_cpuData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Page.DataSet<T>>.NativeClassPtr, "cpuData");
				Page.DataSet<T>.NativeFieldInfoPtr_updateRanges = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Page.DataSet<T>>.NativeClassPtr, "updateRanges");
				Page.DataSet<T>.NativeFieldInfoPtr_allocator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Page.DataSet<T>>.NativeClassPtr, "allocator");
				Page.DataSet<T>.NativeFieldInfoPtr_m_UpdateRangePoolSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Page.DataSet<T>>.NativeClassPtr, "m_UpdateRangePoolSize");
				Page.DataSet<T>.NativeFieldInfoPtr_m_ElemStride = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Page.DataSet<T>>.NativeClassPtr, "m_ElemStride");
				Page.DataSet<T>.NativeFieldInfoPtr_m_UpdateRangeMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Page.DataSet<T>>.NativeClassPtr, "m_UpdateRangeMin");
				Page.DataSet<T>.NativeFieldInfoPtr_m_UpdateRangeMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Page.DataSet<T>>.NativeClassPtr, "m_UpdateRangeMax");
				Page.DataSet<T>.NativeFieldInfoPtr_m_UpdateRangesEnqueued = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Page.DataSet<T>>.NativeClassPtr, "m_UpdateRangesEnqueued");
				Page.DataSet<T>.NativeFieldInfoPtr_m_UpdateRangesBatchStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Page.DataSet<T>>.NativeClassPtr, "m_UpdateRangesBatchStart");
				Page.DataSet<T>.NativeFieldInfoPtr_m_UpdateRangesSaturated = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Page.DataSet<T>>.NativeClassPtr, "m_UpdateRangesSaturated");
				Page.DataSet<T>.NativeMethodInfoPtr__ctor_Public_Void_GPUBufferType_UInt32_UInt32_UInt32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Page.DataSet<T>>.NativeClassPtr, 100668296);
				Page.DataSet<T>.NativeMethodInfoPtr_get_disposed_Protected_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Page.DataSet<T>>.NativeClassPtr, 100668297);
				Page.DataSet<T>.NativeMethodInfoPtr_set_disposed_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Page.DataSet<T>>.NativeClassPtr, 100668298);
				Page.DataSet<T>.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Page.DataSet<T>>.NativeClassPtr, 100668299);
				Page.DataSet<T>.NativeMethodInfoPtr_Dispose_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Page.DataSet<T>>.NativeClassPtr, 100668300);
				Page.DataSet<T>.NativeMethodInfoPtr_RegisterUpdate_Public_Void_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Page.DataSet<T>>.NativeClassPtr, 100668301);
				Page.DataSet<T>.NativeMethodInfoPtr_HasMappedBufferRange_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Page.DataSet<T>>.NativeClassPtr, 100668302);
				Page.DataSet<T>.NativeMethodInfoPtr_SendUpdates_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Page.DataSet<T>>.NativeClassPtr, 100668303);
				Page.DataSet<T>.NativeMethodInfoPtr_SendFullRange_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Page.DataSet<T>>.NativeClassPtr, 100668304);
				Page.DataSet<T>.NativeMethodInfoPtr_SendPartialRanges_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Page.DataSet<T>>.NativeClassPtr, 100668305);
				Page.DataSet<T>.NativeMethodInfoPtr_ResetUpdateState_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Page.DataSet<T>>.NativeClassPtr, 100668306);
			}

			// Token: 0x06002C99 RID: 11417 RVA: 0x000022B4 File Offset: 0x000004B4
			public DataSet(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000DFC RID: 3580
			// (get) Token: 0x06002C9A RID: 11418 RVA: 0x000D051C File Offset: 0x000CE71C
			// (set) Token: 0x06002C9B RID: 11419 RVA: 0x000D0544 File Offset: 0x000CE744
			public unsafe bool field_Private_Boolean_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Page.DataSet<T>.NativeFieldInfoPtr_field_Private_Boolean_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Page.DataSet<T>.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
				}
			}

			// Token: 0x17000DFD RID: 3581
			// (get) Token: 0x06002C9C RID: 11420 RVA: 0x000D0568 File Offset: 0x000CE768
			// (set) Token: 0x06002C9D RID: 11421 RVA: 0x000D059C File Offset: 0x000CE79C
			public unsafe Utility.GPUBuffer<T> gpuData
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Page.DataSet<T>.NativeFieldInfoPtr_gpuData);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Utility.GPUBuffer<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Page.DataSet<T>.NativeFieldInfoPtr_gpuData), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000DFE RID: 3582
			// (get) Token: 0x06002C9E RID: 11422 RVA: 0x000D05C4 File Offset: 0x000CE7C4
			// (set) Token: 0x06002C9F RID: 11423 RVA: 0x000D05F6 File Offset: 0x000CE7F6
			public NativeArray<T> cpuData
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Page.DataSet<T>.NativeFieldInfoPtr_cpuData);
					return new NativeArray<T>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<T>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Page.DataSet<T>.NativeFieldInfoPtr_cpuData), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<T>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000DFF RID: 3583
			// (get) Token: 0x06002CA0 RID: 11424 RVA: 0x000D062C File Offset: 0x000CE82C
			// (set) Token: 0x06002CA1 RID: 11425 RVA: 0x000D065E File Offset: 0x000CE85E
			public NativeArray<GfxUpdateBufferRange> updateRanges
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Page.DataSet<T>.NativeFieldInfoPtr_updateRanges);
					return new NativeArray<GfxUpdateBufferRange>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<GfxUpdateBufferRange>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Page.DataSet<T>.NativeFieldInfoPtr_updateRanges), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<GfxUpdateBufferRange>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000E00 RID: 3584
			// (get) Token: 0x06002CA2 RID: 11426 RVA: 0x000D0694 File Offset: 0x000CE894
			// (set) Token: 0x06002CA3 RID: 11427 RVA: 0x000D06C8 File Offset: 0x000CE8C8
			public unsafe GPUBufferAllocator allocator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Page.DataSet<T>.NativeFieldInfoPtr_allocator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GPUBufferAllocator>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Page.DataSet<T>.NativeFieldInfoPtr_allocator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000E01 RID: 3585
			// (get) Token: 0x06002CA4 RID: 11428 RVA: 0x000D06F0 File Offset: 0x000CE8F0
			// (set) Token: 0x06002CA5 RID: 11429 RVA: 0x000D0718 File Offset: 0x000CE918
			public unsafe uint m_UpdateRangePoolSize
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Page.DataSet<T>.NativeFieldInfoPtr_m_UpdateRangePoolSize);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Page.DataSet<T>.NativeFieldInfoPtr_m_UpdateRangePoolSize)) = value;
				}
			}

			// Token: 0x17000E02 RID: 3586
			// (get) Token: 0x06002CA6 RID: 11430 RVA: 0x000D073C File Offset: 0x000CE93C
			// (set) Token: 0x06002CA7 RID: 11431 RVA: 0x000D0764 File Offset: 0x000CE964
			public unsafe uint m_ElemStride
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Page.DataSet<T>.NativeFieldInfoPtr_m_ElemStride);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Page.DataSet<T>.NativeFieldInfoPtr_m_ElemStride)) = value;
				}
			}

			// Token: 0x17000E03 RID: 3587
			// (get) Token: 0x06002CA8 RID: 11432 RVA: 0x000D0788 File Offset: 0x000CE988
			// (set) Token: 0x06002CA9 RID: 11433 RVA: 0x000D07B0 File Offset: 0x000CE9B0
			public unsafe uint m_UpdateRangeMin
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Page.DataSet<T>.NativeFieldInfoPtr_m_UpdateRangeMin);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Page.DataSet<T>.NativeFieldInfoPtr_m_UpdateRangeMin)) = value;
				}
			}

			// Token: 0x17000E04 RID: 3588
			// (get) Token: 0x06002CAA RID: 11434 RVA: 0x000D07D4 File Offset: 0x000CE9D4
			// (set) Token: 0x06002CAB RID: 11435 RVA: 0x000D07FC File Offset: 0x000CE9FC
			public unsafe uint m_UpdateRangeMax
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Page.DataSet<T>.NativeFieldInfoPtr_m_UpdateRangeMax);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Page.DataSet<T>.NativeFieldInfoPtr_m_UpdateRangeMax)) = value;
				}
			}

			// Token: 0x17000E05 RID: 3589
			// (get) Token: 0x06002CAC RID: 11436 RVA: 0x000D0820 File Offset: 0x000CEA20
			// (set) Token: 0x06002CAD RID: 11437 RVA: 0x000D0848 File Offset: 0x000CEA48
			public unsafe uint m_UpdateRangesEnqueued
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Page.DataSet<T>.NativeFieldInfoPtr_m_UpdateRangesEnqueued);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Page.DataSet<T>.NativeFieldInfoPtr_m_UpdateRangesEnqueued)) = value;
				}
			}

			// Token: 0x17000E06 RID: 3590
			// (get) Token: 0x06002CAE RID: 11438 RVA: 0x000D086C File Offset: 0x000CEA6C
			// (set) Token: 0x06002CAF RID: 11439 RVA: 0x000D0894 File Offset: 0x000CEA94
			public unsafe uint m_UpdateRangesBatchStart
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Page.DataSet<T>.NativeFieldInfoPtr_m_UpdateRangesBatchStart);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Page.DataSet<T>.NativeFieldInfoPtr_m_UpdateRangesBatchStart)) = value;
				}
			}

			// Token: 0x17000E07 RID: 3591
			// (get) Token: 0x06002CB0 RID: 11440 RVA: 0x000D08B8 File Offset: 0x000CEAB8
			// (set) Token: 0x06002CB1 RID: 11441 RVA: 0x000D08E0 File Offset: 0x000CEAE0
			public unsafe bool m_UpdateRangesSaturated
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Page.DataSet<T>.NativeFieldInfoPtr_m_UpdateRangesSaturated);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Page.DataSet<T>.NativeFieldInfoPtr_m_UpdateRangesSaturated)) = value;
				}
			}

			// Token: 0x04001F0C RID: 7948
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

			// Token: 0x04001F0D RID: 7949
			private static readonly IntPtr NativeFieldInfoPtr_gpuData;

			// Token: 0x04001F0E RID: 7950
			private static readonly IntPtr NativeFieldInfoPtr_cpuData;

			// Token: 0x04001F0F RID: 7951
			private static readonly IntPtr NativeFieldInfoPtr_updateRanges;

			// Token: 0x04001F10 RID: 7952
			private static readonly IntPtr NativeFieldInfoPtr_allocator;

			// Token: 0x04001F11 RID: 7953
			private static readonly IntPtr NativeFieldInfoPtr_m_UpdateRangePoolSize;

			// Token: 0x04001F12 RID: 7954
			private static readonly IntPtr NativeFieldInfoPtr_m_ElemStride;

			// Token: 0x04001F13 RID: 7955
			private static readonly IntPtr NativeFieldInfoPtr_m_UpdateRangeMin;

			// Token: 0x04001F14 RID: 7956
			private static readonly IntPtr NativeFieldInfoPtr_m_UpdateRangeMax;

			// Token: 0x04001F15 RID: 7957
			private static readonly IntPtr NativeFieldInfoPtr_m_UpdateRangesEnqueued;

			// Token: 0x04001F16 RID: 7958
			private static readonly IntPtr NativeFieldInfoPtr_m_UpdateRangesBatchStart;

			// Token: 0x04001F17 RID: 7959
			private static readonly IntPtr NativeFieldInfoPtr_m_UpdateRangesSaturated;

			// Token: 0x04001F18 RID: 7960
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_GPUBufferType_UInt32_UInt32_UInt32_Boolean_0;

			// Token: 0x04001F19 RID: 7961
			private static readonly IntPtr NativeMethodInfoPtr_get_disposed_Protected_get_Boolean_0;

			// Token: 0x04001F1A RID: 7962
			private static readonly IntPtr NativeMethodInfoPtr_set_disposed_Private_set_Void_Boolean_0;

			// Token: 0x04001F1B RID: 7963
			private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

			// Token: 0x04001F1C RID: 7964
			private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Void_Boolean_0;

			// Token: 0x04001F1D RID: 7965
			private static readonly IntPtr NativeMethodInfoPtr_RegisterUpdate_Public_Void_UInt32_UInt32_0;

			// Token: 0x04001F1E RID: 7966
			private static readonly IntPtr NativeMethodInfoPtr_HasMappedBufferRange_Private_Boolean_0;

			// Token: 0x04001F1F RID: 7967
			private static readonly IntPtr NativeMethodInfoPtr_SendUpdates_Public_Void_0;

			// Token: 0x04001F20 RID: 7968
			private static readonly IntPtr NativeMethodInfoPtr_SendFullRange_Public_Void_0;

			// Token: 0x04001F21 RID: 7969
			private static readonly IntPtr NativeMethodInfoPtr_SendPartialRanges_Public_Void_0;

			// Token: 0x04001F22 RID: 7970
			private static readonly IntPtr NativeMethodInfoPtr_ResetUpdateState_Private_Void_0;
		}
	}
}
