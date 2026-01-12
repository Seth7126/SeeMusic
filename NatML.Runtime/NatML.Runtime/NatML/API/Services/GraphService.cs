using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading.Tasks;
using NatML.API.Graph;
using NatML.API.Types;

namespace NatML.API.Services
{
	// Token: 0x0200004D RID: 77
	public sealed class GraphService : Object
	{
		// Token: 0x060003AE RID: 942 RVA: 0x000124B8 File Offset: 0x000106B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1122723, XrefRangeEnd = 1122738, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<Graph> Retrieve(string tag, GraphFormat format)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(tag);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref format;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphService.NativeMethodInfoPtr_Retrieve_Public_Task_1_Graph_String_GraphFormat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Graph>>(intPtr3) : null;
		}

		// Token: 0x060003AF RID: 943 RVA: 0x00012538 File Offset: 0x00010738
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1122738, XrefRangeEnd = 1122753, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<Il2CppReferenceArray<Graph>> List(string tag)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(tag);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphService.NativeMethodInfoPtr_List_Public_Task_1_Il2CppReferenceArray_1_Graph_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Il2CppReferenceArray<Graph>>>(intPtr3) : null;
			}
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x000125A8 File Offset: 0x000107A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1122753, XrefRangeEnd = 1122778, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<Graph> Create(string tag, string graph, GraphFormat format)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(tag);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(graph);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref format;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphService.NativeMethodInfoPtr_Create_Public_Task_1_Graph_String_String_GraphFormat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Graph>>(intPtr3) : null;
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x00012640 File Offset: 0x00010840
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1122778, XrefRangeEnd = 1122801, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<bool> Delete(string tag, GraphFormat format)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(tag);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref format;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphService.NativeMethodInfoPtr_Delete_Public_Task_1_Boolean_String_GraphFormat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<bool>>(intPtr3) : null;
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x000126C0 File Offset: 0x000108C0
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GraphService(IGraphClient client)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GraphService>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(client);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphService.NativeMethodInfoPtr__ctor_Internal_Void_IGraphClient_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x00012724 File Offset: 0x00010924
		// Note: this type is marked as 'beforefieldinit'.
		static GraphService()
		{
			Il2CppClassPointerStore<GraphService>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML.API.Services", "GraphService");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GraphService>.NativeClassPtr);
			GraphService.NativeFieldInfoPtr_client = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GraphService>.NativeClassPtr, "client");
			GraphService.NativeFieldInfoPtr_Fields = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GraphService>.NativeClassPtr, "Fields");
			GraphService.NativeMethodInfoPtr_Retrieve_Public_Task_1_Graph_String_GraphFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphService>.NativeClassPtr, 100663624);
			GraphService.NativeMethodInfoPtr_List_Public_Task_1_Il2CppReferenceArray_1_Graph_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphService>.NativeClassPtr, 100663625);
			GraphService.NativeMethodInfoPtr_Create_Public_Task_1_Graph_String_String_GraphFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphService>.NativeClassPtr, 100663626);
			GraphService.NativeMethodInfoPtr_Delete_Public_Task_1_Boolean_String_GraphFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphService>.NativeClassPtr, 100663627);
			GraphService.NativeMethodInfoPtr__ctor_Internal_Void_IGraphClient_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphService>.NativeClassPtr, 100663628);
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x00002833 File Offset: 0x00000A33
		public GraphService(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060003B5 RID: 949 RVA: 0x000127E0 File Offset: 0x000109E0
		// (set) Token: 0x060003B6 RID: 950 RVA: 0x00012814 File Offset: 0x00010A14
		public unsafe IGraphClient client
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphService.NativeFieldInfoPtr_client);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGraphClient>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphService.NativeFieldInfoPtr_client), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x060003B7 RID: 951 RVA: 0x0001283C File Offset: 0x00010A3C
		// (set) Token: 0x060003B8 RID: 952 RVA: 0x0001285C File Offset: 0x00010A5C
		public unsafe static string Fields
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GraphService.NativeFieldInfoPtr_Fields, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GraphService.NativeFieldInfoPtr_Fields, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000264 RID: 612
		private static readonly IntPtr NativeFieldInfoPtr_client;

		// Token: 0x04000265 RID: 613
		private static readonly IntPtr NativeFieldInfoPtr_Fields;

		// Token: 0x04000266 RID: 614
		private static readonly IntPtr NativeMethodInfoPtr_Retrieve_Public_Task_1_Graph_String_GraphFormat_0;

		// Token: 0x04000267 RID: 615
		private static readonly IntPtr NativeMethodInfoPtr_List_Public_Task_1_Il2CppReferenceArray_1_Graph_String_0;

		// Token: 0x04000268 RID: 616
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Task_1_Graph_String_String_GraphFormat_0;

		// Token: 0x04000269 RID: 617
		private static readonly IntPtr NativeMethodInfoPtr_Delete_Public_Task_1_Boolean_String_GraphFormat_0;

		// Token: 0x0400026A RID: 618
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IGraphClient_0;

		// Token: 0x0200004E RID: 78
		[ObfuscatedName("NatML.API.Services.GraphService/<>c__DisplayClass0_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStvaGrfoUnique : Object
		{
			// Token: 0x060003B9 RID: 953 RVA: 0x00012874 File Offset: 0x00010A74
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStvaGrfoUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GraphService.ObjectCompilerGeneratedNPrivateSealedStvaGrfoUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphService.ObjectCompilerGeneratedNPrivateSealedStvaGrfoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003BA RID: 954 RVA: 0x000128C0 File Offset: 0x00010AC0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1122611, XrefRangeEnd = 1122612, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _Retrieve_b__0(Graph graph)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(graph);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphService.ObjectCompilerGeneratedNPrivateSealedStvaGrfoUnique.NativeMethodInfoPtr__Retrieve_b__0_Internal_Boolean_Graph_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060003BB RID: 955 RVA: 0x00012928 File Offset: 0x00010B28
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStvaGrfoUnique()
			{
				Il2CppClassPointerStore<GraphService.ObjectCompilerGeneratedNPrivateSealedStvaGrfoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GraphService>.NativeClassPtr, "<>c__DisplayClass0_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GraphService.ObjectCompilerGeneratedNPrivateSealedStvaGrfoUnique>.NativeClassPtr);
				GraphService.ObjectCompilerGeneratedNPrivateSealedStvaGrfoUnique.NativeFieldInfoPtr_variant = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GraphService.ObjectCompilerGeneratedNPrivateSealedStvaGrfoUnique>.NativeClassPtr, "variant");
				GraphService.ObjectCompilerGeneratedNPrivateSealedStvaGrfoUnique.NativeFieldInfoPtr_format = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GraphService.ObjectCompilerGeneratedNPrivateSealedStvaGrfoUnique>.NativeClassPtr, "format");
				GraphService.ObjectCompilerGeneratedNPrivateSealedStvaGrfoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphService.ObjectCompilerGeneratedNPrivateSealedStvaGrfoUnique>.NativeClassPtr, 100663629);
				GraphService.ObjectCompilerGeneratedNPrivateSealedStvaGrfoUnique.NativeMethodInfoPtr__Retrieve_b__0_Internal_Boolean_Graph_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphService.ObjectCompilerGeneratedNPrivateSealedStvaGrfoUnique>.NativeClassPtr, 100663630);
			}

			// Token: 0x060003BC RID: 956 RVA: 0x00002833 File Offset: 0x00000A33
			public ObjectCompilerGeneratedNPrivateSealedStvaGrfoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700011A RID: 282
			// (get) Token: 0x060003BD RID: 957 RVA: 0x000129A4 File Offset: 0x00010BA4
			// (set) Token: 0x060003BE RID: 958 RVA: 0x000129CD File Offset: 0x00010BCD
			public unsafe string variant
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphService.ObjectCompilerGeneratedNPrivateSealedStvaGrfoUnique.NativeFieldInfoPtr_variant);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphService.ObjectCompilerGeneratedNPrivateSealedStvaGrfoUnique.NativeFieldInfoPtr_variant), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700011B RID: 283
			// (get) Token: 0x060003BF RID: 959 RVA: 0x000129F4 File Offset: 0x00010BF4
			// (set) Token: 0x060003C0 RID: 960 RVA: 0x00012A1C File Offset: 0x00010C1C
			public unsafe GraphFormat format
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphService.ObjectCompilerGeneratedNPrivateSealedStvaGrfoUnique.NativeFieldInfoPtr_format);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphService.ObjectCompilerGeneratedNPrivateSealedStvaGrfoUnique.NativeFieldInfoPtr_format)) = value;
				}
			}

			// Token: 0x0400026B RID: 619
			private static readonly IntPtr NativeFieldInfoPtr_variant;

			// Token: 0x0400026C RID: 620
			private static readonly IntPtr NativeFieldInfoPtr_format;

			// Token: 0x0400026D RID: 621
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400026E RID: 622
			private static readonly IntPtr NativeMethodInfoPtr__Retrieve_b__0_Internal_Boolean_Graph_0;
		}

		// Token: 0x0200004F RID: 79
		[ObfuscatedName("NatML.API.Services.GraphService/<Retrieve>d__0")]
		public sealed class _Retrieve_d__0 : ValueType
		{
			// Token: 0x060003C1 RID: 961 RVA: 0x00012A40 File Offset: 0x00010C40
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1122612, XrefRangeEnd = 1122671, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphService._Retrieve_d__0.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003C2 RID: 962 RVA: 0x00012A88 File Offset: 0x00010C88
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1122671, XrefRangeEnd = 1122677, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphService._Retrieve_d__0.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060003C3 RID: 963 RVA: 0x00012AE8 File Offset: 0x00010CE8
			// Note: this type is marked as 'beforefieldinit'.
			static _Retrieve_d__0()
			{
				Il2CppClassPointerStore<GraphService._Retrieve_d__0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GraphService>.NativeClassPtr, "<Retrieve>d__0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GraphService._Retrieve_d__0>.NativeClassPtr);
				GraphService._Retrieve_d__0.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GraphService._Retrieve_d__0>.NativeClassPtr, "<>1__state");
				GraphService._Retrieve_d__0.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GraphService._Retrieve_d__0>.NativeClassPtr, "<>t__builder");
				GraphService._Retrieve_d__0.NativeFieldInfoPtr_format = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GraphService._Retrieve_d__0>.NativeClassPtr, "format");
				GraphService._Retrieve_d__0.NativeFieldInfoPtr_tag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GraphService._Retrieve_d__0>.NativeClassPtr, "tag");
				GraphService._Retrieve_d__0.NativeFieldInfoPtr_field_Public_GraphService_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GraphService._Retrieve_d__0>.NativeClassPtr, "<>4__this");
				GraphService._Retrieve_d__0.NativeFieldInfoPtr___8__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GraphService._Retrieve_d__0>.NativeClassPtr, "<>8__1");
				GraphService._Retrieve_d__0.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GraphService._Retrieve_d__0>.NativeClassPtr, "<>u__1");
				GraphService._Retrieve_d__0.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphService._Retrieve_d__0>.NativeClassPtr, 100663631);
				GraphService._Retrieve_d__0.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphService._Retrieve_d__0>.NativeClassPtr, 100663632);
			}

			// Token: 0x060003C4 RID: 964 RVA: 0x00004243 File Offset: 0x00002443
			public _Retrieve_d__0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060003C5 RID: 965 RVA: 0x00012BC7 File Offset: 0x00010DC7
			public _Retrieve_d__0()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GraphService._Retrieve_d__0>.NativeClassPtr))
			{
			}

			// Token: 0x1700011C RID: 284
			// (get) Token: 0x060003C6 RID: 966 RVA: 0x00012BDC File Offset: 0x00010DDC
			// (set) Token: 0x060003C7 RID: 967 RVA: 0x00012C04 File Offset: 0x00010E04
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphService._Retrieve_d__0.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphService._Retrieve_d__0.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x1700011D RID: 285
			// (get) Token: 0x060003C8 RID: 968 RVA: 0x00012C28 File Offset: 0x00010E28
			// (set) Token: 0x060003C9 RID: 969 RVA: 0x00012C5C File Offset: 0x00010E5C
			public unsafe AsyncTaskMethodBuilder<Graph> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphService._Retrieve_d__0.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<Graph>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphService._Retrieve_d__0.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700011E RID: 286
			// (get) Token: 0x060003CA RID: 970 RVA: 0x00012C84 File Offset: 0x00010E84
			// (set) Token: 0x060003CB RID: 971 RVA: 0x00012CAC File Offset: 0x00010EAC
			public unsafe GraphFormat format
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphService._Retrieve_d__0.NativeFieldInfoPtr_format);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphService._Retrieve_d__0.NativeFieldInfoPtr_format)) = value;
				}
			}

			// Token: 0x1700011F RID: 287
			// (get) Token: 0x060003CC RID: 972 RVA: 0x00012CD0 File Offset: 0x00010ED0
			// (set) Token: 0x060003CD RID: 973 RVA: 0x00012CF9 File Offset: 0x00010EF9
			public unsafe string tag
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphService._Retrieve_d__0.NativeFieldInfoPtr_tag);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphService._Retrieve_d__0.NativeFieldInfoPtr_tag), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000120 RID: 288
			// (get) Token: 0x060003CE RID: 974 RVA: 0x00012D20 File Offset: 0x00010F20
			// (set) Token: 0x060003CF RID: 975 RVA: 0x00012D54 File Offset: 0x00010F54
			public unsafe GraphService field_Public_GraphService_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphService._Retrieve_d__0.NativeFieldInfoPtr_field_Public_GraphService_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GraphService>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphService._Retrieve_d__0.NativeFieldInfoPtr_field_Public_GraphService_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000121 RID: 289
			// (get) Token: 0x060003D0 RID: 976 RVA: 0x00012D7C File Offset: 0x00010F7C
			// (set) Token: 0x060003D1 RID: 977 RVA: 0x00012DB0 File Offset: 0x00010FB0
			public unsafe GraphService.ObjectCompilerGeneratedNPrivateSealedStvaGrfoUnique __8__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphService._Retrieve_d__0.NativeFieldInfoPtr___8__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GraphService.ObjectCompilerGeneratedNPrivateSealedStvaGrfoUnique>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphService._Retrieve_d__0.NativeFieldInfoPtr___8__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000122 RID: 290
			// (get) Token: 0x060003D2 RID: 978 RVA: 0x00012DD8 File Offset: 0x00010FD8
			// (set) Token: 0x060003D3 RID: 979 RVA: 0x00012E0C File Offset: 0x0001100C
			public unsafe TaskAwaiter<Il2CppReferenceArray<Graph>> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphService._Retrieve_d__0.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<Il2CppReferenceArray<Graph>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphService._Retrieve_d__0.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400026F RID: 623
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04000270 RID: 624
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04000271 RID: 625
			private static readonly IntPtr NativeFieldInfoPtr_format;

			// Token: 0x04000272 RID: 626
			private static readonly IntPtr NativeFieldInfoPtr_tag;

			// Token: 0x04000273 RID: 627
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_GraphService_0;

			// Token: 0x04000274 RID: 628
			private static readonly IntPtr NativeFieldInfoPtr___8__1;

			// Token: 0x04000275 RID: 629
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04000276 RID: 630
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000277 RID: 631
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000050 RID: 80
		[ObfuscatedName("NatML.API.Services.GraphService/<List>d__1")]
		public sealed class _List_d__1 : ValueType
		{
			// Token: 0x060003D4 RID: 980 RVA: 0x00012E34 File Offset: 0x00011034
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1122677, XrefRangeEnd = 1122717, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphService._List_d__1.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003D5 RID: 981 RVA: 0x00012E7C File Offset: 0x0001107C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1122717, XrefRangeEnd = 1122723, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphService._List_d__1.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060003D6 RID: 982 RVA: 0x00012EDC File Offset: 0x000110DC
			// Note: this type is marked as 'beforefieldinit'.
			static _List_d__1()
			{
				Il2CppClassPointerStore<GraphService._List_d__1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GraphService>.NativeClassPtr, "<List>d__1");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GraphService._List_d__1>.NativeClassPtr);
				GraphService._List_d__1.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GraphService._List_d__1>.NativeClassPtr, "<>1__state");
				GraphService._List_d__1.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GraphService._List_d__1>.NativeClassPtr, "<>t__builder");
				GraphService._List_d__1.NativeFieldInfoPtr_field_Public_GraphService_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GraphService._List_d__1>.NativeClassPtr, "<>4__this");
				GraphService._List_d__1.NativeFieldInfoPtr_tag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GraphService._List_d__1>.NativeClassPtr, "tag");
				GraphService._List_d__1.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GraphService._List_d__1>.NativeClassPtr, "<>u__1");
				GraphService._List_d__1.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphService._List_d__1>.NativeClassPtr, 100663633);
				GraphService._List_d__1.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphService._List_d__1>.NativeClassPtr, 100663634);
			}

			// Token: 0x060003D7 RID: 983 RVA: 0x00004243 File Offset: 0x00002443
			public _List_d__1(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060003D8 RID: 984 RVA: 0x00012F93 File Offset: 0x00011193
			public _List_d__1()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GraphService._List_d__1>.NativeClassPtr))
			{
			}

			// Token: 0x17000123 RID: 291
			// (get) Token: 0x060003D9 RID: 985 RVA: 0x00012FA8 File Offset: 0x000111A8
			// (set) Token: 0x060003DA RID: 986 RVA: 0x00012FD0 File Offset: 0x000111D0
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphService._List_d__1.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphService._List_d__1.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000124 RID: 292
			// (get) Token: 0x060003DB RID: 987 RVA: 0x00012FF4 File Offset: 0x000111F4
			// (set) Token: 0x060003DC RID: 988 RVA: 0x00013028 File Offset: 0x00011228
			public unsafe AsyncTaskMethodBuilder<Il2CppReferenceArray<Graph>> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphService._List_d__1.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<Il2CppReferenceArray<Graph>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphService._List_d__1.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000125 RID: 293
			// (get) Token: 0x060003DD RID: 989 RVA: 0x00013050 File Offset: 0x00011250
			// (set) Token: 0x060003DE RID: 990 RVA: 0x00013084 File Offset: 0x00011284
			public unsafe GraphService field_Public_GraphService_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphService._List_d__1.NativeFieldInfoPtr_field_Public_GraphService_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GraphService>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphService._List_d__1.NativeFieldInfoPtr_field_Public_GraphService_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000126 RID: 294
			// (get) Token: 0x060003DF RID: 991 RVA: 0x000130AC File Offset: 0x000112AC
			// (set) Token: 0x060003E0 RID: 992 RVA: 0x000130D5 File Offset: 0x000112D5
			public unsafe string tag
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphService._List_d__1.NativeFieldInfoPtr_tag);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphService._List_d__1.NativeFieldInfoPtr_tag), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000127 RID: 295
			// (get) Token: 0x060003E1 RID: 993 RVA: 0x000130FC File Offset: 0x000112FC
			// (set) Token: 0x060003E2 RID: 994 RVA: 0x00013130 File Offset: 0x00011330
			public unsafe TaskAwaiter<Predictor> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphService._List_d__1.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<Predictor>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphService._List_d__1.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000278 RID: 632
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04000279 RID: 633
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x0400027A RID: 634
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_GraphService_0;

			// Token: 0x0400027B RID: 635
			private static readonly IntPtr NativeFieldInfoPtr_tag;

			// Token: 0x0400027C RID: 636
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x0400027D RID: 637
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400027E RID: 638
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
