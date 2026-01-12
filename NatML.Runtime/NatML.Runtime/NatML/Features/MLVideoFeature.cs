using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading.Tasks;
using NatML.API.Types;
using UnityEngine;

namespace NatML.Features
{
	// Token: 0x02000038 RID: 56
	public sealed class MLVideoFeature : MLFeature
	{
		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060002A9 RID: 681 RVA: 0x0000F040 File Offset: 0x0000D240
		public unsafe int width
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1122349, XrefRangeEnd = 1122352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLVideoFeature.NativeMethodInfoPtr_get_width_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x060002AA RID: 682 RVA: 0x0000F090 File Offset: 0x0000D290
		public unsafe int height
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1122352, XrefRangeEnd = 1122355, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLVideoFeature.NativeMethodInfoPtr_get_height_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x060002AB RID: 683 RVA: 0x0000F0E0 File Offset: 0x0000D2E0
		public unsafe int frames
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1122355, XrefRangeEnd = 1122358, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLVideoFeature.NativeMethodInfoPtr_get_frames_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002AC RID: 684 RVA: 0x0000F130 File Offset: 0x0000D330
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1122358, XrefRangeEnd = 1122366, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLVideoFeature(string path)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLVideoFeature>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLVideoFeature.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002AD RID: 685 RVA: 0x0000F194 File Offset: 0x0000D394
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1122366, XrefRangeEnd = 1122380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<MLVideoFeature> FromStreamingAssets(string relativePath)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(relativePath);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLVideoFeature.NativeMethodInfoPtr_FromStreamingAssets_Public_Static_Task_1_MLVideoFeature_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<MLVideoFeature>>(intPtr3) : null;
			}
		}

		// Token: 0x060002AE RID: 686 RVA: 0x0000F1F4 File Offset: 0x0000D3F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1122380, XrefRangeEnd = 1122385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator<ValueTuple<MLImageFeature, long>> System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLVideoFeature.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_ValueTuple_2_MLImageFeature_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<ValueTuple<MLImageFeature, long>>>(intPtr3) : null;
		}

		// Token: 0x060002AF RID: 687 RVA: 0x0000F24C File Offset: 0x0000D44C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1122385, XrefRangeEnd = 1122388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLVideoFeature.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x0000F2A4 File Offset: 0x0000D4A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1122401, RefRangeEnd = 1122402, XrefRangeStart = 1122388, XrefRangeEnd = 1122401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MLImageFeature CreateImageFeature(IntPtr feature)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref feature;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLVideoFeature.NativeMethodInfoPtr_CreateImageFeature_Private_Static_MLImageFeature_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MLImageFeature>(intPtr3) : null;
			}
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x0000F300 File Offset: 0x0000D500
		// Note: this type is marked as 'beforefieldinit'.
		static MLVideoFeature()
		{
			Il2CppClassPointerStore<MLVideoFeature>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML.Features", "MLVideoFeature");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MLVideoFeature>.NativeClassPtr);
			MLVideoFeature.NativeFieldInfoPtr_path = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLVideoFeature>.NativeClassPtr, "path");
			MLVideoFeature.NativeFieldInfoPtr_mean = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLVideoFeature>.NativeClassPtr, "mean");
			MLVideoFeature.NativeFieldInfoPtr_std = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLVideoFeature>.NativeClassPtr, "std");
			MLVideoFeature.NativeFieldInfoPtr_aspectMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLVideoFeature>.NativeClassPtr, "aspectMode");
			MLVideoFeature.NativeMethodInfoPtr_get_width_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLVideoFeature>.NativeClassPtr, 100663592);
			MLVideoFeature.NativeMethodInfoPtr_get_height_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLVideoFeature>.NativeClassPtr, 100663593);
			MLVideoFeature.NativeMethodInfoPtr_get_frames_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLVideoFeature>.NativeClassPtr, 100663594);
			MLVideoFeature.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLVideoFeature>.NativeClassPtr, 100663595);
			MLVideoFeature.NativeMethodInfoPtr_FromStreamingAssets_Public_Static_Task_1_MLVideoFeature_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLVideoFeature>.NativeClassPtr, 100663596);
			MLVideoFeature.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_ValueTuple_2_MLImageFeature_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLVideoFeature>.NativeClassPtr, 100663597);
			MLVideoFeature.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLVideoFeature>.NativeClassPtr, 100663598);
			MLVideoFeature.NativeMethodInfoPtr_CreateImageFeature_Private_Static_MLImageFeature_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLVideoFeature>.NativeClassPtr, 100663599);
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x0000BB9B File Offset: 0x00009D9B
		public MLVideoFeature(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060002B3 RID: 691 RVA: 0x0000F420 File Offset: 0x0000D620
		// (set) Token: 0x060002B4 RID: 692 RVA: 0x0000F449 File Offset: 0x0000D649
		public unsafe string path
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLVideoFeature.NativeFieldInfoPtr_path);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLVideoFeature.NativeFieldInfoPtr_path), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060002B5 RID: 693 RVA: 0x0000F470 File Offset: 0x0000D670
		// (set) Token: 0x060002B6 RID: 694 RVA: 0x0000F498 File Offset: 0x0000D698
		public unsafe Vector4 mean
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLVideoFeature.NativeFieldInfoPtr_mean);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLVideoFeature.NativeFieldInfoPtr_mean)) = value;
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060002B7 RID: 695 RVA: 0x0000F4BC File Offset: 0x0000D6BC
		// (set) Token: 0x060002B8 RID: 696 RVA: 0x0000F4E4 File Offset: 0x0000D6E4
		public unsafe Vector4 std
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLVideoFeature.NativeFieldInfoPtr_std);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLVideoFeature.NativeFieldInfoPtr_std)) = value;
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060002B9 RID: 697 RVA: 0x0000F508 File Offset: 0x0000D708
		// (set) Token: 0x060002BA RID: 698 RVA: 0x0000F530 File Offset: 0x0000D730
		public unsafe AspectMode aspectMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLVideoFeature.NativeFieldInfoPtr_aspectMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLVideoFeature.NativeFieldInfoPtr_aspectMode)) = value;
			}
		}

		// Token: 0x040001B2 RID: 434
		private static readonly IntPtr NativeFieldInfoPtr_path;

		// Token: 0x040001B3 RID: 435
		private static readonly IntPtr NativeFieldInfoPtr_mean;

		// Token: 0x040001B4 RID: 436
		private static readonly IntPtr NativeFieldInfoPtr_std;

		// Token: 0x040001B5 RID: 437
		private static readonly IntPtr NativeFieldInfoPtr_aspectMode;

		// Token: 0x040001B6 RID: 438
		private static readonly IntPtr NativeMethodInfoPtr_get_width_Public_get_Int32_0;

		// Token: 0x040001B7 RID: 439
		private static readonly IntPtr NativeMethodInfoPtr_get_height_Public_get_Int32_0;

		// Token: 0x040001B8 RID: 440
		private static readonly IntPtr NativeMethodInfoPtr_get_frames_Public_get_Int32_0;

		// Token: 0x040001B9 RID: 441
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x040001BA RID: 442
		private static readonly IntPtr NativeMethodInfoPtr_FromStreamingAssets_Public_Static_Task_1_MLVideoFeature_String_0;

		// Token: 0x040001BB RID: 443
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_ValueTuple_2_MLImageFeature_Int64_0;

		// Token: 0x040001BC RID: 444
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;

		// Token: 0x040001BD RID: 445
		private static readonly IntPtr NativeMethodInfoPtr_CreateImageFeature_Private_Static_MLImageFeature_IntPtr_0;

		// Token: 0x02000039 RID: 57
		[ObfuscatedName("NatML.Features.MLVideoFeature/<FromStreamingAssets>d__11")]
		public sealed class _FromStreamingAssets_d__11 : ValueType
		{
			// Token: 0x060002BB RID: 699 RVA: 0x0000F554 File Offset: 0x0000D754
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1122281, XrefRangeEnd = 1122310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLVideoFeature._FromStreamingAssets_d__11.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002BC RID: 700 RVA: 0x0000F59C File Offset: 0x0000D79C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1122310, XrefRangeEnd = 1122316, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLVideoFeature._FromStreamingAssets_d__11.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060002BD RID: 701 RVA: 0x0000F5FC File Offset: 0x0000D7FC
			// Note: this type is marked as 'beforefieldinit'.
			static _FromStreamingAssets_d__11()
			{
				Il2CppClassPointerStore<MLVideoFeature._FromStreamingAssets_d__11>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MLVideoFeature>.NativeClassPtr, "<FromStreamingAssets>d__11");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MLVideoFeature._FromStreamingAssets_d__11>.NativeClassPtr);
				MLVideoFeature._FromStreamingAssets_d__11.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLVideoFeature._FromStreamingAssets_d__11>.NativeClassPtr, "<>1__state");
				MLVideoFeature._FromStreamingAssets_d__11.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLVideoFeature._FromStreamingAssets_d__11>.NativeClassPtr, "<>t__builder");
				MLVideoFeature._FromStreamingAssets_d__11.NativeFieldInfoPtr_relativePath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLVideoFeature._FromStreamingAssets_d__11>.NativeClassPtr, "relativePath");
				MLVideoFeature._FromStreamingAssets_d__11.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLVideoFeature._FromStreamingAssets_d__11>.NativeClassPtr, "<>u__1");
				MLVideoFeature._FromStreamingAssets_d__11.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLVideoFeature._FromStreamingAssets_d__11>.NativeClassPtr, 100663600);
				MLVideoFeature._FromStreamingAssets_d__11.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLVideoFeature._FromStreamingAssets_d__11>.NativeClassPtr, 100663601);
			}

			// Token: 0x060002BE RID: 702 RVA: 0x00004243 File Offset: 0x00002443
			public _FromStreamingAssets_d__11(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060002BF RID: 703 RVA: 0x0000F69F File Offset: 0x0000D89F
			public _FromStreamingAssets_d__11()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLVideoFeature._FromStreamingAssets_d__11>.NativeClassPtr))
			{
			}

			// Token: 0x170000B6 RID: 182
			// (get) Token: 0x060002C0 RID: 704 RVA: 0x0000F6B4 File Offset: 0x0000D8B4
			// (set) Token: 0x060002C1 RID: 705 RVA: 0x0000F6DC File Offset: 0x0000D8DC
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLVideoFeature._FromStreamingAssets_d__11.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLVideoFeature._FromStreamingAssets_d__11.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x170000B7 RID: 183
			// (get) Token: 0x060002C2 RID: 706 RVA: 0x0000F700 File Offset: 0x0000D900
			// (set) Token: 0x060002C3 RID: 707 RVA: 0x0000F734 File Offset: 0x0000D934
			public unsafe AsyncTaskMethodBuilder<MLVideoFeature> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLVideoFeature._FromStreamingAssets_d__11.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<MLVideoFeature>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLVideoFeature._FromStreamingAssets_d__11.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000B8 RID: 184
			// (get) Token: 0x060002C4 RID: 708 RVA: 0x0000F75C File Offset: 0x0000D95C
			// (set) Token: 0x060002C5 RID: 709 RVA: 0x0000F785 File Offset: 0x0000D985
			public unsafe string relativePath
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLVideoFeature._FromStreamingAssets_d__11.NativeFieldInfoPtr_relativePath);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLVideoFeature._FromStreamingAssets_d__11.NativeFieldInfoPtr_relativePath), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170000B9 RID: 185
			// (get) Token: 0x060002C6 RID: 710 RVA: 0x0000F7AC File Offset: 0x0000D9AC
			// (set) Token: 0x060002C7 RID: 711 RVA: 0x0000F7E0 File Offset: 0x0000D9E0
			public unsafe TaskAwaiter<string> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLVideoFeature._FromStreamingAssets_d__11.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLVideoFeature._FromStreamingAssets_d__11.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040001BE RID: 446
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040001BF RID: 447
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040001C0 RID: 448
			private static readonly IntPtr NativeFieldInfoPtr_relativePath;

			// Token: 0x040001C1 RID: 449
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040001C2 RID: 450
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040001C3 RID: 451
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x0200003A RID: 58
		[ObfuscatedName("NatML.Features.MLVideoFeature/<System-Collections-Generic-IEnumerable<(NatML-Features-MLImageFeaturefeature,System-Int64timestamp)>-GetEnumerator>d__12")]
		public sealed class _System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_d__12 : global::Il2CppSystem.Object
		{
			// Token: 0x060002C8 RID: 712 RVA: 0x0000F808 File Offset: 0x0000DA08
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_d__12(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLVideoFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_d__12>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLVideoFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_d__12.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060002C9 RID: 713 RVA: 0x0000F868 File Offset: 0x0000DA68
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLVideoFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_d__12.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002CA RID: 714 RVA: 0x0000F8AC File Offset: 0x0000DAAC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1122316, XrefRangeEnd = 1122340, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLVideoFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_d__12.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060002CB RID: 715 RVA: 0x0000F8FC File Offset: 0x0000DAFC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLVideoFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_d__12.NativeMethodInfoPtr___m__Finally1_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170000BF RID: 191
			// (get) Token: 0x060002CC RID: 716 RVA: 0x0000F940 File Offset: 0x0000DB40
			public unsafe ValueTuple<MLImageFeature, long> System.Collections.Generic.IEnumerator<(NatML.Features.MLImageFeature,System.Int64)>.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLVideoFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_d__12.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator__NatML_Features_MLImageFeature_System_Int64___get_Current_Private_Virtual_Final_New_get_ValueTuple_2_MLImageFeature_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new ValueTuple<MLImageFeature, long>(intPtr);
				}
			}

			// Token: 0x060002CD RID: 717 RVA: 0x0000F98C File Offset: 0x0000DB8C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1122340, XrefRangeEnd = 1122346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLVideoFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_d__12.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170000C0 RID: 192
			// (get) Token: 0x060002CE RID: 718 RVA: 0x0000F9D0 File Offset: 0x0000DBD0
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1122346, XrefRangeEnd = 1122349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLVideoFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_d__12.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060002CF RID: 719 RVA: 0x0000FA28 File Offset: 0x0000DC28
			// Note: this type is marked as 'beforefieldinit'.
			static _System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_d__12()
			{
				Il2CppClassPointerStore<MLVideoFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_d__12>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MLVideoFeature>.NativeClassPtr, "<System-Collections-Generic-IEnumerable<(NatML-Features-MLImageFeaturefeature,System-Int64timestamp)>-GetEnumerator>d__12");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MLVideoFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_d__12>.NativeClassPtr);
				MLVideoFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_d__12.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLVideoFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_d__12>.NativeClassPtr, "<>1__state");
				MLVideoFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_d__12.NativeFieldInfoPtr_field_Private_ValueTuple_2_MLImageFeature_Int64_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLVideoFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_d__12>.NativeClassPtr, "<>2__current");
				MLVideoFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_d__12.NativeFieldInfoPtr_field_Public_MLVideoFeature_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLVideoFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_d__12>.NativeClassPtr, "<>4__this");
				MLVideoFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_d__12.NativeFieldInfoPtr__reader_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLVideoFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_d__12>.NativeClassPtr, "<reader>5__2");
				MLVideoFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_d__12.NativeFieldInfoPtr__feature_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLVideoFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_d__12>.NativeClassPtr, "<feature>5__3");
				MLVideoFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_d__12.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLVideoFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_d__12>.NativeClassPtr, 100663602);
				MLVideoFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_d__12.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLVideoFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_d__12>.NativeClassPtr, 100663603);
				MLVideoFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_d__12.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLVideoFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_d__12>.NativeClassPtr, 100663604);
				MLVideoFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_d__12.NativeMethodInfoPtr___m__Finally1_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLVideoFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_d__12>.NativeClassPtr, 100663605);
				MLVideoFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_d__12.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator__NatML_Features_MLImageFeature_System_Int64___get_Current_Private_Virtual_Final_New_get_ValueTuple_2_MLImageFeature_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLVideoFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_d__12>.NativeClassPtr, 100663606);
				MLVideoFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_d__12.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLVideoFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_d__12>.NativeClassPtr, 100663607);
				MLVideoFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_d__12.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLVideoFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_d__12>.NativeClassPtr, 100663608);
			}

			// Token: 0x060002D0 RID: 720 RVA: 0x00002833 File Offset: 0x00000A33
			public _System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_d__12(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000BA RID: 186
			// (get) Token: 0x060002D1 RID: 721 RVA: 0x0000FB44 File Offset: 0x0000DD44
			// (set) Token: 0x060002D2 RID: 722 RVA: 0x0000FB6C File Offset: 0x0000DD6C
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLVideoFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_d__12.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLVideoFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_d__12.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x170000BB RID: 187
			// (get) Token: 0x060002D3 RID: 723 RVA: 0x0000FB90 File Offset: 0x0000DD90
			// (set) Token: 0x060002D4 RID: 724 RVA: 0x0000FBC2 File Offset: 0x0000DDC2
			public ValueTuple<MLImageFeature, long> field_Private_ValueTuple_2_MLImageFeature_Int64_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLVideoFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_d__12.NativeFieldInfoPtr_field_Private_ValueTuple_2_MLImageFeature_Int64_0);
					return new ValueTuple<MLImageFeature, long>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ValueTuple<MLImageFeature, long>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLVideoFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_d__12.NativeFieldInfoPtr_field_Private_ValueTuple_2_MLImageFeature_Int64_0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ValueTuple<MLImageFeature, long>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170000BC RID: 188
			// (get) Token: 0x060002D5 RID: 725 RVA: 0x0000FBF8 File Offset: 0x0000DDF8
			// (set) Token: 0x060002D6 RID: 726 RVA: 0x0000FC2C File Offset: 0x0000DE2C
			public unsafe MLVideoFeature field_Public_MLVideoFeature_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLVideoFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_d__12.NativeFieldInfoPtr_field_Public_MLVideoFeature_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MLVideoFeature>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLVideoFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_d__12.NativeFieldInfoPtr_field_Public_MLVideoFeature_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000BD RID: 189
			// (get) Token: 0x060002D7 RID: 727 RVA: 0x0000FC54 File Offset: 0x0000DE54
			// (set) Token: 0x060002D8 RID: 728 RVA: 0x0000FC7C File Offset: 0x0000DE7C
			public unsafe IntPtr _reader_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLVideoFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_d__12.NativeFieldInfoPtr__reader_5__2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLVideoFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_d__12.NativeFieldInfoPtr__reader_5__2)) = value;
				}
			}

			// Token: 0x170000BE RID: 190
			// (get) Token: 0x060002D9 RID: 729 RVA: 0x0000FCA0 File Offset: 0x0000DEA0
			// (set) Token: 0x060002DA RID: 730 RVA: 0x0000FCC8 File Offset: 0x0000DEC8
			public unsafe IntPtr _feature_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLVideoFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_d__12.NativeFieldInfoPtr__feature_5__3);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLVideoFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLImageFeaturefeature_System_Int64timestamp___GetEnumerator_d__12.NativeFieldInfoPtr__feature_5__3)) = value;
				}
			}

			// Token: 0x040001C4 RID: 452
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x040001C5 RID: 453
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_ValueTuple_2_MLImageFeature_Int64_0;

			// Token: 0x040001C6 RID: 454
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_MLVideoFeature_0;

			// Token: 0x040001C7 RID: 455
			private static readonly IntPtr NativeFieldInfoPtr__reader_5__2;

			// Token: 0x040001C8 RID: 456
			private static readonly IntPtr NativeFieldInfoPtr__feature_5__3;

			// Token: 0x040001C9 RID: 457
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x040001CA RID: 458
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x040001CB RID: 459
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x040001CC RID: 460
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally1_Private_Void_0;

			// Token: 0x040001CD RID: 461
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator__NatML_Features_MLImageFeature_System_Int64___get_Current_Private_Virtual_Final_New_get_ValueTuple_2_MLImageFeature_Int64_0;

			// Token: 0x040001CE RID: 462
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x040001CF RID: 463
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}
