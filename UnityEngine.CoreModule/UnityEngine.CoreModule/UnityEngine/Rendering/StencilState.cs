using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x02000901 RID: 2305
	[StructLayout(2)]
	public struct StencilState
	{
		// Token: 0x17000709 RID: 1801
		// (get) Token: 0x06003077 RID: 12407 RVA: 0x0009D120 File Offset: 0x0009B320
		public unsafe static StencilState defaultValue
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 844779, RefRangeEnd = 844782, XrefRangeStart = 844775, XrefRangeEnd = 844779, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StencilState.NativeMethodInfoPtr_get_defaultValue_Public_Static_get_StencilState_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003078 RID: 12408 RVA: 0x0009D164 File Offset: 0x0009B364
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 844782, XrefRangeEnd = 844783, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StencilState(bool enabled = true, byte readMask = 255, byte writeMask = 255, CompareFunction compareFunction = CompareFunction.Always, StencilOp passOperation = StencilOp.Keep, StencilOp failOperation = StencilOp.Keep, StencilOp zFailOperation = StencilOp.Keep)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref enabled;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref readMask;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref writeMask;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref compareFunction;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref passOperation;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref failOperation;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref zFailOperation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StencilState.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Byte_Byte_CompareFunction_StencilOp_StencilOp_StencilOp_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003079 RID: 12409 RVA: 0x0009D21C File Offset: 0x0009B41C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 844787, RefRangeEnd = 844791, XrefRangeStart = 844783, XrefRangeEnd = 844787, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StencilState(bool enabled, byte readMask, byte writeMask, CompareFunction compareFunctionFront, StencilOp passOperationFront, StencilOp failOperationFront, StencilOp zFailOperationFront, CompareFunction compareFunctionBack, StencilOp passOperationBack, StencilOp failOperationBack, StencilOp zFailOperationBack)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref enabled;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref readMask;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref writeMask;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref compareFunctionFront;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref passOperationFront;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref failOperationFront;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref zFailOperationFront;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref compareFunctionBack;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref passOperationBack;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref failOperationBack;
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref zFailOperationBack;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StencilState.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Byte_Byte_CompareFunction_StencilOp_StencilOp_StencilOp_CompareFunction_StencilOp_StencilOp_StencilOp_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700070A RID: 1802
		// (get) Token: 0x0600307A RID: 12410 RVA: 0x0009D324 File Offset: 0x0009B524
		// (set) Token: 0x0600307B RID: 12411 RVA: 0x0009D368 File Offset: 0x0009B568
		public unsafe bool enabled
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 844795, RefRangeEnd = 844798, XrefRangeStart = 844791, XrefRangeEnd = 844795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StencilState.NativeMethodInfoPtr_get_enabled_Public_get_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 844802, RefRangeEnd = 844806, XrefRangeStart = 844798, XrefRangeEnd = 844802, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StencilState.NativeMethodInfoPtr_set_enabled_Public_set_Void_Boolean_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700070B RID: 1803
		// (get) Token: 0x0600307C RID: 12412 RVA: 0x0009D3B0 File Offset: 0x0009B5B0
		// (set) Token: 0x0600307D RID: 12413 RVA: 0x0009D3F4 File Offset: 0x0009B5F4
		public unsafe byte readMask
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 844806, RefRangeEnd = 844808, XrefRangeStart = 844806, XrefRangeEnd = 844806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StencilState.NativeMethodInfoPtr_get_readMask_Public_get_Byte_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 844808, RefRangeEnd = 844809, XrefRangeStart = 844808, XrefRangeEnd = 844808, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StencilState.NativeMethodInfoPtr_set_readMask_Public_set_Void_Byte_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700070C RID: 1804
		// (get) Token: 0x0600307E RID: 12414 RVA: 0x0009D43C File Offset: 0x0009B63C
		// (set) Token: 0x0600307F RID: 12415 RVA: 0x0009D480 File Offset: 0x0009B680
		public unsafe byte writeMask
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 844809, RefRangeEnd = 844811, XrefRangeStart = 844809, XrefRangeEnd = 844809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StencilState.NativeMethodInfoPtr_get_writeMask_Public_get_Byte_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 844811, RefRangeEnd = 844812, XrefRangeStart = 844811, XrefRangeEnd = 844811, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StencilState.NativeMethodInfoPtr_set_writeMask_Public_set_Void_Byte_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06003080 RID: 12416 RVA: 0x0009D4C8 File Offset: 0x0009B6C8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 844812, RefRangeEnd = 844815, XrefRangeStart = 844812, XrefRangeEnd = 844812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetCompareFunction(CompareFunction value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StencilState.NativeMethodInfoPtr_SetCompareFunction_Public_Void_CompareFunction_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003081 RID: 12417 RVA: 0x0009D510 File Offset: 0x0009B710
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 844815, RefRangeEnd = 844818, XrefRangeStart = 844815, XrefRangeEnd = 844815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetPassOperation(StencilOp value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StencilState.NativeMethodInfoPtr_SetPassOperation_Public_Void_StencilOp_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003082 RID: 12418 RVA: 0x0009D558 File Offset: 0x0009B758
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 844818, RefRangeEnd = 844821, XrefRangeStart = 844818, XrefRangeEnd = 844818, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetFailOperation(StencilOp value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StencilState.NativeMethodInfoPtr_SetFailOperation_Public_Void_StencilOp_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003083 RID: 12419 RVA: 0x0009D5A0 File Offset: 0x0009B7A0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 844821, RefRangeEnd = 844824, XrefRangeStart = 844821, XrefRangeEnd = 844821, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetZFailOperation(StencilOp value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StencilState.NativeMethodInfoPtr_SetZFailOperation_Public_Void_StencilOp_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700070D RID: 1805
		// (get) Token: 0x06003084 RID: 12420 RVA: 0x0009D5E8 File Offset: 0x0009B7E8
		// (set) Token: 0x06003085 RID: 12421 RVA: 0x0009D62C File Offset: 0x0009B82C
		public unsafe CompareFunction compareFunctionFront
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 844824, RefRangeEnd = 844828, XrefRangeStart = 844824, XrefRangeEnd = 844824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StencilState.NativeMethodInfoPtr_get_compareFunctionFront_Public_get_CompareFunction_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 844828, RefRangeEnd = 844829, XrefRangeStart = 844828, XrefRangeEnd = 844828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StencilState.NativeMethodInfoPtr_set_compareFunctionFront_Public_set_Void_CompareFunction_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700070E RID: 1806
		// (get) Token: 0x06003086 RID: 12422 RVA: 0x0009D674 File Offset: 0x0009B874
		// (set) Token: 0x06003087 RID: 12423 RVA: 0x0009D6B8 File Offset: 0x0009B8B8
		public unsafe StencilOp passOperationFront
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 844829, RefRangeEnd = 844831, XrefRangeStart = 844829, XrefRangeEnd = 844829, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StencilState.NativeMethodInfoPtr_get_passOperationFront_Public_get_StencilOp_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 844831, RefRangeEnd = 844832, XrefRangeStart = 844831, XrefRangeEnd = 844831, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StencilState.NativeMethodInfoPtr_set_passOperationFront_Public_set_Void_StencilOp_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700070F RID: 1807
		// (get) Token: 0x06003088 RID: 12424 RVA: 0x0009D700 File Offset: 0x0009B900
		// (set) Token: 0x06003089 RID: 12425 RVA: 0x0009D744 File Offset: 0x0009B944
		public unsafe StencilOp failOperationFront
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 844832, RefRangeEnd = 844834, XrefRangeStart = 844832, XrefRangeEnd = 844832, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StencilState.NativeMethodInfoPtr_get_failOperationFront_Public_get_StencilOp_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 844834, RefRangeEnd = 844835, XrefRangeStart = 844834, XrefRangeEnd = 844834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StencilState.NativeMethodInfoPtr_set_failOperationFront_Public_set_Void_StencilOp_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000710 RID: 1808
		// (get) Token: 0x0600308A RID: 12426 RVA: 0x0009D78C File Offset: 0x0009B98C
		// (set) Token: 0x0600308B RID: 12427 RVA: 0x0009D7D0 File Offset: 0x0009B9D0
		public unsafe StencilOp zFailOperationFront
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 844835, RefRangeEnd = 844837, XrefRangeStart = 844835, XrefRangeEnd = 844835, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StencilState.NativeMethodInfoPtr_get_zFailOperationFront_Public_get_StencilOp_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 844837, RefRangeEnd = 844838, XrefRangeStart = 844837, XrefRangeEnd = 844837, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StencilState.NativeMethodInfoPtr_set_zFailOperationFront_Public_set_Void_StencilOp_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000711 RID: 1809
		// (get) Token: 0x0600308C RID: 12428 RVA: 0x0009D818 File Offset: 0x0009BA18
		// (set) Token: 0x0600308D RID: 12429 RVA: 0x0009D85C File Offset: 0x0009BA5C
		public unsafe CompareFunction compareFunctionBack
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 844838, RefRangeEnd = 844842, XrefRangeStart = 844838, XrefRangeEnd = 844838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StencilState.NativeMethodInfoPtr_get_compareFunctionBack_Public_get_CompareFunction_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 844842, RefRangeEnd = 844843, XrefRangeStart = 844842, XrefRangeEnd = 844842, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StencilState.NativeMethodInfoPtr_set_compareFunctionBack_Public_set_Void_CompareFunction_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000712 RID: 1810
		// (get) Token: 0x0600308E RID: 12430 RVA: 0x0009D8A4 File Offset: 0x0009BAA4
		// (set) Token: 0x0600308F RID: 12431 RVA: 0x0009D8E8 File Offset: 0x0009BAE8
		public unsafe StencilOp passOperationBack
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 844843, RefRangeEnd = 844845, XrefRangeStart = 844843, XrefRangeEnd = 844843, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StencilState.NativeMethodInfoPtr_get_passOperationBack_Public_get_StencilOp_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 844845, RefRangeEnd = 844846, XrefRangeStart = 844845, XrefRangeEnd = 844845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StencilState.NativeMethodInfoPtr_set_passOperationBack_Public_set_Void_StencilOp_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000713 RID: 1811
		// (get) Token: 0x06003090 RID: 12432 RVA: 0x0009D930 File Offset: 0x0009BB30
		// (set) Token: 0x06003091 RID: 12433 RVA: 0x0009D974 File Offset: 0x0009BB74
		public unsafe StencilOp failOperationBack
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 844846, RefRangeEnd = 844848, XrefRangeStart = 844846, XrefRangeEnd = 844846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StencilState.NativeMethodInfoPtr_get_failOperationBack_Public_get_StencilOp_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 844848, RefRangeEnd = 844849, XrefRangeStart = 844848, XrefRangeEnd = 844848, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StencilState.NativeMethodInfoPtr_set_failOperationBack_Public_set_Void_StencilOp_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000714 RID: 1812
		// (get) Token: 0x06003092 RID: 12434 RVA: 0x0009D9BC File Offset: 0x0009BBBC
		// (set) Token: 0x06003093 RID: 12435 RVA: 0x0009DA00 File Offset: 0x0009BC00
		public unsafe StencilOp zFailOperationBack
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 844849, RefRangeEnd = 844851, XrefRangeStart = 844849, XrefRangeEnd = 844849, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StencilState.NativeMethodInfoPtr_get_zFailOperationBack_Public_get_StencilOp_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 844851, RefRangeEnd = 844852, XrefRangeStart = 844851, XrefRangeEnd = 844851, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StencilState.NativeMethodInfoPtr_set_zFailOperationBack_Public_set_Void_StencilOp_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06003094 RID: 12436 RVA: 0x0009DA48 File Offset: 0x0009BC48
		[CallerCount(0)]
		public unsafe bool Equals(StencilState other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StencilState.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_StencilState_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003095 RID: 12437 RVA: 0x0009DA9C File Offset: 0x0009BC9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 844852, XrefRangeEnd = 844856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StencilState.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003096 RID: 12438 RVA: 0x0009DAF4 File Offset: 0x0009BCF4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 844867, RefRangeEnd = 844868, XrefRangeStart = 844856, XrefRangeEnd = 844867, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StencilState.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003097 RID: 12439 RVA: 0x0009DB38 File Offset: 0x0009BD38
		// Note: this type is marked as 'beforefieldinit'.
		static StencilState()
		{
			Il2CppClassPointerStore<StencilState>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Rendering", "StencilState");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StencilState>.NativeClassPtr);
			StencilState.NativeFieldInfoPtr_m_Enabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StencilState>.NativeClassPtr, "m_Enabled");
			StencilState.NativeFieldInfoPtr_m_ReadMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StencilState>.NativeClassPtr, "m_ReadMask");
			StencilState.NativeFieldInfoPtr_m_WriteMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StencilState>.NativeClassPtr, "m_WriteMask");
			StencilState.NativeFieldInfoPtr_m_Padding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StencilState>.NativeClassPtr, "m_Padding");
			StencilState.NativeFieldInfoPtr_m_CompareFunctionFront = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StencilState>.NativeClassPtr, "m_CompareFunctionFront");
			StencilState.NativeFieldInfoPtr_m_PassOperationFront = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StencilState>.NativeClassPtr, "m_PassOperationFront");
			StencilState.NativeFieldInfoPtr_m_FailOperationFront = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StencilState>.NativeClassPtr, "m_FailOperationFront");
			StencilState.NativeFieldInfoPtr_m_ZFailOperationFront = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StencilState>.NativeClassPtr, "m_ZFailOperationFront");
			StencilState.NativeFieldInfoPtr_m_CompareFunctionBack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StencilState>.NativeClassPtr, "m_CompareFunctionBack");
			StencilState.NativeFieldInfoPtr_m_PassOperationBack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StencilState>.NativeClassPtr, "m_PassOperationBack");
			StencilState.NativeFieldInfoPtr_m_FailOperationBack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StencilState>.NativeClassPtr, "m_FailOperationBack");
			StencilState.NativeFieldInfoPtr_m_ZFailOperationBack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StencilState>.NativeClassPtr, "m_ZFailOperationBack");
			StencilState.NativeMethodInfoPtr_get_defaultValue_Public_Static_get_StencilState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StencilState>.NativeClassPtr, 100666888);
			StencilState.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Byte_Byte_CompareFunction_StencilOp_StencilOp_StencilOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StencilState>.NativeClassPtr, 100666889);
			StencilState.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Byte_Byte_CompareFunction_StencilOp_StencilOp_StencilOp_CompareFunction_StencilOp_StencilOp_StencilOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StencilState>.NativeClassPtr, 100666890);
			StencilState.NativeMethodInfoPtr_get_enabled_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StencilState>.NativeClassPtr, 100666891);
			StencilState.NativeMethodInfoPtr_set_enabled_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StencilState>.NativeClassPtr, 100666892);
			StencilState.NativeMethodInfoPtr_get_readMask_Public_get_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StencilState>.NativeClassPtr, 100666893);
			StencilState.NativeMethodInfoPtr_set_readMask_Public_set_Void_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StencilState>.NativeClassPtr, 100666894);
			StencilState.NativeMethodInfoPtr_get_writeMask_Public_get_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StencilState>.NativeClassPtr, 100666895);
			StencilState.NativeMethodInfoPtr_set_writeMask_Public_set_Void_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StencilState>.NativeClassPtr, 100666896);
			StencilState.NativeMethodInfoPtr_SetCompareFunction_Public_Void_CompareFunction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StencilState>.NativeClassPtr, 100666897);
			StencilState.NativeMethodInfoPtr_SetPassOperation_Public_Void_StencilOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StencilState>.NativeClassPtr, 100666898);
			StencilState.NativeMethodInfoPtr_SetFailOperation_Public_Void_StencilOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StencilState>.NativeClassPtr, 100666899);
			StencilState.NativeMethodInfoPtr_SetZFailOperation_Public_Void_StencilOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StencilState>.NativeClassPtr, 100666900);
			StencilState.NativeMethodInfoPtr_get_compareFunctionFront_Public_get_CompareFunction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StencilState>.NativeClassPtr, 100666901);
			StencilState.NativeMethodInfoPtr_set_compareFunctionFront_Public_set_Void_CompareFunction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StencilState>.NativeClassPtr, 100666902);
			StencilState.NativeMethodInfoPtr_get_passOperationFront_Public_get_StencilOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StencilState>.NativeClassPtr, 100666903);
			StencilState.NativeMethodInfoPtr_set_passOperationFront_Public_set_Void_StencilOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StencilState>.NativeClassPtr, 100666904);
			StencilState.NativeMethodInfoPtr_get_failOperationFront_Public_get_StencilOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StencilState>.NativeClassPtr, 100666905);
			StencilState.NativeMethodInfoPtr_set_failOperationFront_Public_set_Void_StencilOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StencilState>.NativeClassPtr, 100666906);
			StencilState.NativeMethodInfoPtr_get_zFailOperationFront_Public_get_StencilOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StencilState>.NativeClassPtr, 100666907);
			StencilState.NativeMethodInfoPtr_set_zFailOperationFront_Public_set_Void_StencilOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StencilState>.NativeClassPtr, 100666908);
			StencilState.NativeMethodInfoPtr_get_compareFunctionBack_Public_get_CompareFunction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StencilState>.NativeClassPtr, 100666909);
			StencilState.NativeMethodInfoPtr_set_compareFunctionBack_Public_set_Void_CompareFunction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StencilState>.NativeClassPtr, 100666910);
			StencilState.NativeMethodInfoPtr_get_passOperationBack_Public_get_StencilOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StencilState>.NativeClassPtr, 100666911);
			StencilState.NativeMethodInfoPtr_set_passOperationBack_Public_set_Void_StencilOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StencilState>.NativeClassPtr, 100666912);
			StencilState.NativeMethodInfoPtr_get_failOperationBack_Public_get_StencilOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StencilState>.NativeClassPtr, 100666913);
			StencilState.NativeMethodInfoPtr_set_failOperationBack_Public_set_Void_StencilOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StencilState>.NativeClassPtr, 100666914);
			StencilState.NativeMethodInfoPtr_get_zFailOperationBack_Public_get_StencilOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StencilState>.NativeClassPtr, 100666915);
			StencilState.NativeMethodInfoPtr_set_zFailOperationBack_Public_set_Void_StencilOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StencilState>.NativeClassPtr, 100666916);
			StencilState.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_StencilState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StencilState>.NativeClassPtr, 100666917);
			StencilState.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StencilState>.NativeClassPtr, 100666918);
			StencilState.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StencilState>.NativeClassPtr, 100666919);
		}

		// Token: 0x06003098 RID: 12440 RVA: 0x0009DED8 File Offset: 0x0009C0D8
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<StencilState>.NativeClassPtr, ref this));
		}

		// Token: 0x06003099 RID: 12441 RVA: 0x0009DEEC File Offset: 0x0009C0EC
		public static bool operator ==(StencilState left, StencilState right)
		{
			return left.Equals(right);
		}

		// Token: 0x0600309A RID: 12442 RVA: 0x0009DF08 File Offset: 0x0009C108
		public static bool operator !=(StencilState left, StencilState right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04001EAA RID: 7850
		private static readonly IntPtr NativeFieldInfoPtr_m_Enabled;

		// Token: 0x04001EAB RID: 7851
		private static readonly IntPtr NativeFieldInfoPtr_m_ReadMask;

		// Token: 0x04001EAC RID: 7852
		private static readonly IntPtr NativeFieldInfoPtr_m_WriteMask;

		// Token: 0x04001EAD RID: 7853
		private static readonly IntPtr NativeFieldInfoPtr_m_Padding;

		// Token: 0x04001EAE RID: 7854
		private static readonly IntPtr NativeFieldInfoPtr_m_CompareFunctionFront;

		// Token: 0x04001EAF RID: 7855
		private static readonly IntPtr NativeFieldInfoPtr_m_PassOperationFront;

		// Token: 0x04001EB0 RID: 7856
		private static readonly IntPtr NativeFieldInfoPtr_m_FailOperationFront;

		// Token: 0x04001EB1 RID: 7857
		private static readonly IntPtr NativeFieldInfoPtr_m_ZFailOperationFront;

		// Token: 0x04001EB2 RID: 7858
		private static readonly IntPtr NativeFieldInfoPtr_m_CompareFunctionBack;

		// Token: 0x04001EB3 RID: 7859
		private static readonly IntPtr NativeFieldInfoPtr_m_PassOperationBack;

		// Token: 0x04001EB4 RID: 7860
		private static readonly IntPtr NativeFieldInfoPtr_m_FailOperationBack;

		// Token: 0x04001EB5 RID: 7861
		private static readonly IntPtr NativeFieldInfoPtr_m_ZFailOperationBack;

		// Token: 0x04001EB6 RID: 7862
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultValue_Public_Static_get_StencilState_0;

		// Token: 0x04001EB7 RID: 7863
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_Byte_Byte_CompareFunction_StencilOp_StencilOp_StencilOp_0;

		// Token: 0x04001EB8 RID: 7864
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_Byte_Byte_CompareFunction_StencilOp_StencilOp_StencilOp_CompareFunction_StencilOp_StencilOp_StencilOp_0;

		// Token: 0x04001EB9 RID: 7865
		private static readonly IntPtr NativeMethodInfoPtr_get_enabled_Public_get_Boolean_0;

		// Token: 0x04001EBA RID: 7866
		private static readonly IntPtr NativeMethodInfoPtr_set_enabled_Public_set_Void_Boolean_0;

		// Token: 0x04001EBB RID: 7867
		private static readonly IntPtr NativeMethodInfoPtr_get_readMask_Public_get_Byte_0;

		// Token: 0x04001EBC RID: 7868
		private static readonly IntPtr NativeMethodInfoPtr_set_readMask_Public_set_Void_Byte_0;

		// Token: 0x04001EBD RID: 7869
		private static readonly IntPtr NativeMethodInfoPtr_get_writeMask_Public_get_Byte_0;

		// Token: 0x04001EBE RID: 7870
		private static readonly IntPtr NativeMethodInfoPtr_set_writeMask_Public_set_Void_Byte_0;

		// Token: 0x04001EBF RID: 7871
		private static readonly IntPtr NativeMethodInfoPtr_SetCompareFunction_Public_Void_CompareFunction_0;

		// Token: 0x04001EC0 RID: 7872
		private static readonly IntPtr NativeMethodInfoPtr_SetPassOperation_Public_Void_StencilOp_0;

		// Token: 0x04001EC1 RID: 7873
		private static readonly IntPtr NativeMethodInfoPtr_SetFailOperation_Public_Void_StencilOp_0;

		// Token: 0x04001EC2 RID: 7874
		private static readonly IntPtr NativeMethodInfoPtr_SetZFailOperation_Public_Void_StencilOp_0;

		// Token: 0x04001EC3 RID: 7875
		private static readonly IntPtr NativeMethodInfoPtr_get_compareFunctionFront_Public_get_CompareFunction_0;

		// Token: 0x04001EC4 RID: 7876
		private static readonly IntPtr NativeMethodInfoPtr_set_compareFunctionFront_Public_set_Void_CompareFunction_0;

		// Token: 0x04001EC5 RID: 7877
		private static readonly IntPtr NativeMethodInfoPtr_get_passOperationFront_Public_get_StencilOp_0;

		// Token: 0x04001EC6 RID: 7878
		private static readonly IntPtr NativeMethodInfoPtr_set_passOperationFront_Public_set_Void_StencilOp_0;

		// Token: 0x04001EC7 RID: 7879
		private static readonly IntPtr NativeMethodInfoPtr_get_failOperationFront_Public_get_StencilOp_0;

		// Token: 0x04001EC8 RID: 7880
		private static readonly IntPtr NativeMethodInfoPtr_set_failOperationFront_Public_set_Void_StencilOp_0;

		// Token: 0x04001EC9 RID: 7881
		private static readonly IntPtr NativeMethodInfoPtr_get_zFailOperationFront_Public_get_StencilOp_0;

		// Token: 0x04001ECA RID: 7882
		private static readonly IntPtr NativeMethodInfoPtr_set_zFailOperationFront_Public_set_Void_StencilOp_0;

		// Token: 0x04001ECB RID: 7883
		private static readonly IntPtr NativeMethodInfoPtr_get_compareFunctionBack_Public_get_CompareFunction_0;

		// Token: 0x04001ECC RID: 7884
		private static readonly IntPtr NativeMethodInfoPtr_set_compareFunctionBack_Public_set_Void_CompareFunction_0;

		// Token: 0x04001ECD RID: 7885
		private static readonly IntPtr NativeMethodInfoPtr_get_passOperationBack_Public_get_StencilOp_0;

		// Token: 0x04001ECE RID: 7886
		private static readonly IntPtr NativeMethodInfoPtr_set_passOperationBack_Public_set_Void_StencilOp_0;

		// Token: 0x04001ECF RID: 7887
		private static readonly IntPtr NativeMethodInfoPtr_get_failOperationBack_Public_get_StencilOp_0;

		// Token: 0x04001ED0 RID: 7888
		private static readonly IntPtr NativeMethodInfoPtr_set_failOperationBack_Public_set_Void_StencilOp_0;

		// Token: 0x04001ED1 RID: 7889
		private static readonly IntPtr NativeMethodInfoPtr_get_zFailOperationBack_Public_get_StencilOp_0;

		// Token: 0x04001ED2 RID: 7890
		private static readonly IntPtr NativeMethodInfoPtr_set_zFailOperationBack_Public_set_Void_StencilOp_0;

		// Token: 0x04001ED3 RID: 7891
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_StencilState_0;

		// Token: 0x04001ED4 RID: 7892
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04001ED5 RID: 7893
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04001ED6 RID: 7894
		[FieldOffset(0)]
		public byte m_Enabled;

		// Token: 0x04001ED7 RID: 7895
		[FieldOffset(1)]
		public byte m_ReadMask;

		// Token: 0x04001ED8 RID: 7896
		[FieldOffset(2)]
		public byte m_WriteMask;

		// Token: 0x04001ED9 RID: 7897
		[FieldOffset(3)]
		public byte m_Padding;

		// Token: 0x04001EDA RID: 7898
		[FieldOffset(4)]
		public byte m_CompareFunctionFront;

		// Token: 0x04001EDB RID: 7899
		[FieldOffset(5)]
		public byte m_PassOperationFront;

		// Token: 0x04001EDC RID: 7900
		[FieldOffset(6)]
		public byte m_FailOperationFront;

		// Token: 0x04001EDD RID: 7901
		[FieldOffset(7)]
		public byte m_ZFailOperationFront;

		// Token: 0x04001EDE RID: 7902
		[FieldOffset(8)]
		public byte m_CompareFunctionBack;

		// Token: 0x04001EDF RID: 7903
		[FieldOffset(9)]
		public byte m_PassOperationBack;

		// Token: 0x04001EE0 RID: 7904
		[FieldOffset(10)]
		public byte m_FailOperationBack;

		// Token: 0x04001EE1 RID: 7905
		[FieldOffset(11)]
		public byte m_ZFailOperationBack;
	}
}
