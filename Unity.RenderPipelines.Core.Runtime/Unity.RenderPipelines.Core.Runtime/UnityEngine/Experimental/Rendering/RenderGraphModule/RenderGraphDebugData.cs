using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	// Token: 0x02000044 RID: 68
	public class RenderGraphDebugData : Object
	{
		// Token: 0x06000394 RID: 916 RVA: 0x00010BCC File Offset: 0x0000EDCC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 924414, RefRangeEnd = 924415, XrefRangeStart = 924402, XrefRangeEnd = 924414, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphDebugData.NativeMethodInfoPtr_Clear_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000395 RID: 917 RVA: 0x00010C10 File Offset: 0x0000EE10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 924415, XrefRangeEnd = 924428, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenderGraphDebugData()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderGraphDebugData>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphDebugData.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000396 RID: 918 RVA: 0x00010C5C File Offset: 0x0000EE5C
		// Note: this type is marked as 'beforefieldinit'.
		static RenderGraphDebugData()
		{
			Il2CppClassPointerStore<RenderGraphDebugData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Experimental.Rendering.RenderGraphModule", "RenderGraphDebugData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderGraphDebugData>.NativeClassPtr);
			RenderGraphDebugData.NativeFieldInfoPtr_passList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphDebugData>.NativeClassPtr, "passList");
			RenderGraphDebugData.NativeFieldInfoPtr_resourceLists = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphDebugData>.NativeClassPtr, "resourceLists");
			RenderGraphDebugData.NativeMethodInfoPtr_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphDebugData>.NativeClassPtr, 100663573);
			RenderGraphDebugData.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphDebugData>.NativeClassPtr, 100663574);
		}

		// Token: 0x06000397 RID: 919 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public RenderGraphDebugData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000398 RID: 920 RVA: 0x00010CDC File Offset: 0x0000EEDC
		// (set) Token: 0x06000399 RID: 921 RVA: 0x00010D10 File Offset: 0x0000EF10
		public unsafe List<RenderGraphDebugData.PassDebugData> passList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDebugData.NativeFieldInfoPtr_passList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<RenderGraphDebugData.PassDebugData>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDebugData.NativeFieldInfoPtr_passList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x0600039A RID: 922 RVA: 0x00010D38 File Offset: 0x0000EF38
		// (set) Token: 0x0600039B RID: 923 RVA: 0x00010D6C File Offset: 0x0000EF6C
		public unsafe Il2CppReferenceArray<List<RenderGraphDebugData.ResourceDebugData>> resourceLists
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDebugData.NativeFieldInfoPtr_resourceLists);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<List<RenderGraphDebugData.ResourceDebugData>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDebugData.NativeFieldInfoPtr_resourceLists), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400028F RID: 655
		private static readonly IntPtr NativeFieldInfoPtr_passList;

		// Token: 0x04000290 RID: 656
		private static readonly IntPtr NativeFieldInfoPtr_resourceLists;

		// Token: 0x04000291 RID: 657
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;

		// Token: 0x04000292 RID: 658
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000045 RID: 69
		public sealed class PassDebugData : ValueType
		{
			// Token: 0x0600039C RID: 924 RVA: 0x00010D94 File Offset: 0x0000EF94
			// Note: this type is marked as 'beforefieldinit'.
			static PassDebugData()
			{
				Il2CppClassPointerStore<RenderGraphDebugData.PassDebugData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RenderGraphDebugData>.NativeClassPtr, "PassDebugData");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderGraphDebugData.PassDebugData>.NativeClassPtr);
				RenderGraphDebugData.PassDebugData.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphDebugData.PassDebugData>.NativeClassPtr, "name");
				RenderGraphDebugData.PassDebugData.NativeFieldInfoPtr_resourceReadLists = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphDebugData.PassDebugData>.NativeClassPtr, "resourceReadLists");
				RenderGraphDebugData.PassDebugData.NativeFieldInfoPtr_resourceWriteLists = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphDebugData.PassDebugData>.NativeClassPtr, "resourceWriteLists");
				RenderGraphDebugData.PassDebugData.NativeFieldInfoPtr_culled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphDebugData.PassDebugData>.NativeClassPtr, "culled");
				RenderGraphDebugData.PassDebugData.NativeFieldInfoPtr_generateDebugData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphDebugData.PassDebugData>.NativeClassPtr, "generateDebugData");
			}

			// Token: 0x0600039D RID: 925 RVA: 0x0000415B File Offset: 0x0000235B
			public PassDebugData(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600039E RID: 926 RVA: 0x00010E23 File Offset: 0x0000F023
			public PassDebugData()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderGraphDebugData.PassDebugData>.NativeClassPtr))
			{
			}

			// Token: 0x17000122 RID: 290
			// (get) Token: 0x0600039F RID: 927 RVA: 0x00010E38 File Offset: 0x0000F038
			// (set) Token: 0x060003A0 RID: 928 RVA: 0x00010E61 File Offset: 0x0000F061
			public unsafe string name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDebugData.PassDebugData.NativeFieldInfoPtr_name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDebugData.PassDebugData.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000123 RID: 291
			// (get) Token: 0x060003A1 RID: 929 RVA: 0x00010E88 File Offset: 0x0000F088
			// (set) Token: 0x060003A2 RID: 930 RVA: 0x00010EBC File Offset: 0x0000F0BC
			public unsafe Il2CppReferenceArray<List<int>> resourceReadLists
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDebugData.PassDebugData.NativeFieldInfoPtr_resourceReadLists);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<List<int>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDebugData.PassDebugData.NativeFieldInfoPtr_resourceReadLists), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000124 RID: 292
			// (get) Token: 0x060003A3 RID: 931 RVA: 0x00010EE4 File Offset: 0x0000F0E4
			// (set) Token: 0x060003A4 RID: 932 RVA: 0x00010F18 File Offset: 0x0000F118
			public unsafe Il2CppReferenceArray<List<int>> resourceWriteLists
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDebugData.PassDebugData.NativeFieldInfoPtr_resourceWriteLists);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<List<int>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDebugData.PassDebugData.NativeFieldInfoPtr_resourceWriteLists), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000125 RID: 293
			// (get) Token: 0x060003A5 RID: 933 RVA: 0x00010F40 File Offset: 0x0000F140
			// (set) Token: 0x060003A6 RID: 934 RVA: 0x00010F68 File Offset: 0x0000F168
			public unsafe bool culled
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDebugData.PassDebugData.NativeFieldInfoPtr_culled);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDebugData.PassDebugData.NativeFieldInfoPtr_culled)) = value;
				}
			}

			// Token: 0x17000126 RID: 294
			// (get) Token: 0x060003A7 RID: 935 RVA: 0x00010F8C File Offset: 0x0000F18C
			// (set) Token: 0x060003A8 RID: 936 RVA: 0x00010FB4 File Offset: 0x0000F1B4
			public unsafe bool generateDebugData
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDebugData.PassDebugData.NativeFieldInfoPtr_generateDebugData);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDebugData.PassDebugData.NativeFieldInfoPtr_generateDebugData)) = value;
				}
			}

			// Token: 0x04000293 RID: 659
			private static readonly IntPtr NativeFieldInfoPtr_name;

			// Token: 0x04000294 RID: 660
			private static readonly IntPtr NativeFieldInfoPtr_resourceReadLists;

			// Token: 0x04000295 RID: 661
			private static readonly IntPtr NativeFieldInfoPtr_resourceWriteLists;

			// Token: 0x04000296 RID: 662
			private static readonly IntPtr NativeFieldInfoPtr_culled;

			// Token: 0x04000297 RID: 663
			private static readonly IntPtr NativeFieldInfoPtr_generateDebugData;
		}

		// Token: 0x02000046 RID: 70
		public sealed class ResourceDebugData : ValueType
		{
			// Token: 0x060003A9 RID: 937 RVA: 0x00010FD8 File Offset: 0x0000F1D8
			// Note: this type is marked as 'beforefieldinit'.
			static ResourceDebugData()
			{
				Il2CppClassPointerStore<RenderGraphDebugData.ResourceDebugData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RenderGraphDebugData>.NativeClassPtr, "ResourceDebugData");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderGraphDebugData.ResourceDebugData>.NativeClassPtr);
				RenderGraphDebugData.ResourceDebugData.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphDebugData.ResourceDebugData>.NativeClassPtr, "name");
				RenderGraphDebugData.ResourceDebugData.NativeFieldInfoPtr_imported = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphDebugData.ResourceDebugData>.NativeClassPtr, "imported");
				RenderGraphDebugData.ResourceDebugData.NativeFieldInfoPtr_creationPassIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphDebugData.ResourceDebugData>.NativeClassPtr, "creationPassIndex");
				RenderGraphDebugData.ResourceDebugData.NativeFieldInfoPtr_releasePassIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphDebugData.ResourceDebugData>.NativeClassPtr, "releasePassIndex");
				RenderGraphDebugData.ResourceDebugData.NativeFieldInfoPtr_consumerList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphDebugData.ResourceDebugData>.NativeClassPtr, "consumerList");
				RenderGraphDebugData.ResourceDebugData.NativeFieldInfoPtr_producerList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphDebugData.ResourceDebugData>.NativeClassPtr, "producerList");
			}

			// Token: 0x060003AA RID: 938 RVA: 0x0000415B File Offset: 0x0000235B
			public ResourceDebugData(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060003AB RID: 939 RVA: 0x0001107B File Offset: 0x0000F27B
			public ResourceDebugData()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderGraphDebugData.ResourceDebugData>.NativeClassPtr))
			{
			}

			// Token: 0x17000127 RID: 295
			// (get) Token: 0x060003AC RID: 940 RVA: 0x00011090 File Offset: 0x0000F290
			// (set) Token: 0x060003AD RID: 941 RVA: 0x000110B9 File Offset: 0x0000F2B9
			public unsafe string name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDebugData.ResourceDebugData.NativeFieldInfoPtr_name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDebugData.ResourceDebugData.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000128 RID: 296
			// (get) Token: 0x060003AE RID: 942 RVA: 0x000110E0 File Offset: 0x0000F2E0
			// (set) Token: 0x060003AF RID: 943 RVA: 0x00011108 File Offset: 0x0000F308
			public unsafe bool imported
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDebugData.ResourceDebugData.NativeFieldInfoPtr_imported);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDebugData.ResourceDebugData.NativeFieldInfoPtr_imported)) = value;
				}
			}

			// Token: 0x17000129 RID: 297
			// (get) Token: 0x060003B0 RID: 944 RVA: 0x0001112C File Offset: 0x0000F32C
			// (set) Token: 0x060003B1 RID: 945 RVA: 0x00011154 File Offset: 0x0000F354
			public unsafe int creationPassIndex
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDebugData.ResourceDebugData.NativeFieldInfoPtr_creationPassIndex);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDebugData.ResourceDebugData.NativeFieldInfoPtr_creationPassIndex)) = value;
				}
			}

			// Token: 0x1700012A RID: 298
			// (get) Token: 0x060003B2 RID: 946 RVA: 0x00011178 File Offset: 0x0000F378
			// (set) Token: 0x060003B3 RID: 947 RVA: 0x000111A0 File Offset: 0x0000F3A0
			public unsafe int releasePassIndex
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDebugData.ResourceDebugData.NativeFieldInfoPtr_releasePassIndex);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDebugData.ResourceDebugData.NativeFieldInfoPtr_releasePassIndex)) = value;
				}
			}

			// Token: 0x1700012B RID: 299
			// (get) Token: 0x060003B4 RID: 948 RVA: 0x000111C4 File Offset: 0x0000F3C4
			// (set) Token: 0x060003B5 RID: 949 RVA: 0x000111F8 File Offset: 0x0000F3F8
			public unsafe List<int> consumerList
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDebugData.ResourceDebugData.NativeFieldInfoPtr_consumerList);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDebugData.ResourceDebugData.NativeFieldInfoPtr_consumerList), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700012C RID: 300
			// (get) Token: 0x060003B6 RID: 950 RVA: 0x00011220 File Offset: 0x0000F420
			// (set) Token: 0x060003B7 RID: 951 RVA: 0x00011254 File Offset: 0x0000F454
			public unsafe List<int> producerList
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDebugData.ResourceDebugData.NativeFieldInfoPtr_producerList);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDebugData.ResourceDebugData.NativeFieldInfoPtr_producerList), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000298 RID: 664
			private static readonly IntPtr NativeFieldInfoPtr_name;

			// Token: 0x04000299 RID: 665
			private static readonly IntPtr NativeFieldInfoPtr_imported;

			// Token: 0x0400029A RID: 666
			private static readonly IntPtr NativeFieldInfoPtr_creationPassIndex;

			// Token: 0x0400029B RID: 667
			private static readonly IntPtr NativeFieldInfoPtr_releasePassIndex;

			// Token: 0x0400029C RID: 668
			private static readonly IntPtr NativeFieldInfoPtr_consumerList;

			// Token: 0x0400029D RID: 669
			private static readonly IntPtr NativeFieldInfoPtr_producerList;
		}
	}
}
