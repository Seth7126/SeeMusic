using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading.Tasks;
using NatML;
using UnityEngine;

namespace VideoKit.AI
{
	// Token: 0x0200009C RID: 156
	public sealed class MatteKitPredictor : global::Il2CppSystem.Object
	{
		// Token: 0x06000763 RID: 1891 RVA: 0x00022BC0 File Offset: 0x00020DC0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1114296, RefRangeEnd = 1114297, XrefRangeStart = 1114245, XrefRangeEnd = 1114296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe global::Il2CppSystem.Object Predict(Il2CppReferenceArray<MLFeature> features = null)
		{
			if (features == null)
			{
				features = new Il2CppReferenceArray<MLFeature>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(features);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MatteKitPredictor.NativeMethodInfoPtr_Predict_Public_Virtual_Final_New_Object_Il2CppReferenceArray_1_MLFeature_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x06000764 RID: 1892 RVA: 0x00022C44 File Offset: 0x00020E44
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1114302, RefRangeEnd = 1114303, XrefRangeStart = 1114297, XrefRangeEnd = 1114302, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MatteKitPredictor.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000765 RID: 1893 RVA: 0x00022C88 File Offset: 0x00020E88
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1114317, RefRangeEnd = 1114318, XrefRangeStart = 1114303, XrefRangeEnd = 1114317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<MatteKitPredictor> Create(MatteKitPredictor.Variant variant = MatteKitPredictor.Variant.Default, MLEdgeModel.Configuration configuration = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref variant;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(configuration);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MatteKitPredictor.NativeMethodInfoPtr_Create_Public_Static_Task_1_MatteKitPredictor_Variant_Configuration_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<MatteKitPredictor>>(intPtr3) : null;
		}

		// Token: 0x06000766 RID: 1894 RVA: 0x00022CFC File Offset: 0x00020EFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114318, XrefRangeEnd = 1114326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MatteKitPredictor(MLEdgeModel model)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MatteKitPredictor>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MatteKitPredictor.NativeMethodInfoPtr__ctor_Private_Void_MLEdgeModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000767 RID: 1895 RVA: 0x00022D60 File Offset: 0x00020F60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114326, XrefRangeEnd = 1114329, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetTag(MatteKitPredictor.Variant variant)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref variant;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MatteKitPredictor.NativeMethodInfoPtr_GetTag_Private_Static_String_Variant_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000768 RID: 1896 RVA: 0x00022DB0 File Offset: 0x00020FB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114329, XrefRangeEnd = 1114343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MatteKitPredictor.Variant GetDefaultVariant()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MatteKitPredictor.NativeMethodInfoPtr_GetDefaultVariant_Private_Static_Variant_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000769 RID: 1897 RVA: 0x00022DF1 File Offset: 0x00020FF1
		public global::Il2CppSystem.Object Predict(params MLFeature[] features)
		{
			return this.Predict(new Il2CppReferenceArray<MLFeature>(features));
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x00022E04 File Offset: 0x00021004
		// Note: this type is marked as 'beforefieldinit'.
		static MatteKitPredictor()
		{
			Il2CppClassPointerStore<MatteKitPredictor>.NativeClassPtr = IL2CPP.GetIl2CppClass("VideoKit.Runtime.dll", "VideoKit.AI", "MatteKitPredictor");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MatteKitPredictor>.NativeClassPtr);
			MatteKitPredictor.NativeFieldInfoPtr_humanTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MatteKitPredictor>.NativeClassPtr, "humanTexture");
			MatteKitPredictor.NativeFieldInfoPtr_model = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MatteKitPredictor>.NativeClassPtr, "model");
			MatteKitPredictor.NativeMethodInfoPtr_Predict_Public_Virtual_Final_New_Object_Il2CppReferenceArray_1_MLFeature_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MatteKitPredictor>.NativeClassPtr, 100663988);
			MatteKitPredictor.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MatteKitPredictor>.NativeClassPtr, 100663989);
			MatteKitPredictor.NativeMethodInfoPtr_Create_Public_Static_Task_1_MatteKitPredictor_Variant_Configuration_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MatteKitPredictor>.NativeClassPtr, 100663990);
			MatteKitPredictor.NativeMethodInfoPtr__ctor_Private_Void_MLEdgeModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MatteKitPredictor>.NativeClassPtr, 100663991);
			MatteKitPredictor.NativeMethodInfoPtr_GetTag_Private_Static_String_Variant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MatteKitPredictor>.NativeClassPtr, 100663992);
			MatteKitPredictor.NativeMethodInfoPtr_GetDefaultVariant_Private_Static_Variant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MatteKitPredictor>.NativeClassPtr, 100663993);
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x000030C0 File Offset: 0x000012C0
		public MatteKitPredictor(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x0600076C RID: 1900 RVA: 0x00022ED4 File Offset: 0x000210D4
		// (set) Token: 0x0600076D RID: 1901 RVA: 0x00022F08 File Offset: 0x00021108
		public unsafe Texture2D humanTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MatteKitPredictor.NativeFieldInfoPtr_humanTexture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MatteKitPredictor.NativeFieldInfoPtr_humanTexture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x0600076E RID: 1902 RVA: 0x00022F30 File Offset: 0x00021130
		// (set) Token: 0x0600076F RID: 1903 RVA: 0x00022F64 File Offset: 0x00021164
		public unsafe MLEdgeModel model
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MatteKitPredictor.NativeFieldInfoPtr_model);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MLEdgeModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MatteKitPredictor.NativeFieldInfoPtr_model), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000520 RID: 1312
		private static readonly IntPtr NativeFieldInfoPtr_humanTexture;

		// Token: 0x04000521 RID: 1313
		private static readonly IntPtr NativeFieldInfoPtr_model;

		// Token: 0x04000522 RID: 1314
		private static readonly IntPtr NativeMethodInfoPtr_Predict_Public_Virtual_Final_New_Object_Il2CppReferenceArray_1_MLFeature_0;

		// Token: 0x04000523 RID: 1315
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000524 RID: 1316
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_Task_1_MatteKitPredictor_Variant_Configuration_0;

		// Token: 0x04000525 RID: 1317
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_MLEdgeModel_0;

		// Token: 0x04000526 RID: 1318
		private static readonly IntPtr NativeMethodInfoPtr_GetTag_Private_Static_String_Variant_0;

		// Token: 0x04000527 RID: 1319
		private static readonly IntPtr NativeMethodInfoPtr_GetDefaultVariant_Private_Static_Variant_0;

		// Token: 0x0200009D RID: 157
		public enum Variant
		{
			// Token: 0x04000529 RID: 1321
			Default,
			// Token: 0x0400052A RID: 1322
			_1280x720,
			// Token: 0x0400052B RID: 1323
			_720x1280
		}

		// Token: 0x0200009E RID: 158
		[ObfuscatedName("VideoKit.AI.MatteKitPredictor/<Create>d__4")]
		public sealed class _Create_d__4 : ValueType
		{
			// Token: 0x06000770 RID: 1904 RVA: 0x00022F8C File Offset: 0x0002118C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114185, XrefRangeEnd = 1114239, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MatteKitPredictor._Create_d__4.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000771 RID: 1905 RVA: 0x00022FD4 File Offset: 0x000211D4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114239, XrefRangeEnd = 1114245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MatteKitPredictor._Create_d__4.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000772 RID: 1906 RVA: 0x00023034 File Offset: 0x00021234
			// Note: this type is marked as 'beforefieldinit'.
			static _Create_d__4()
			{
				Il2CppClassPointerStore<MatteKitPredictor._Create_d__4>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MatteKitPredictor>.NativeClassPtr, "<Create>d__4");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MatteKitPredictor._Create_d__4>.NativeClassPtr);
				MatteKitPredictor._Create_d__4.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MatteKitPredictor._Create_d__4>.NativeClassPtr, "<>1__state");
				MatteKitPredictor._Create_d__4.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MatteKitPredictor._Create_d__4>.NativeClassPtr, "<>t__builder");
				MatteKitPredictor._Create_d__4.NativeFieldInfoPtr_variant = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MatteKitPredictor._Create_d__4>.NativeClassPtr, "variant");
				MatteKitPredictor._Create_d__4.NativeFieldInfoPtr_configuration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MatteKitPredictor._Create_d__4>.NativeClassPtr, "configuration");
				MatteKitPredictor._Create_d__4.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MatteKitPredictor._Create_d__4>.NativeClassPtr, "<>u__1");
				MatteKitPredictor._Create_d__4.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MatteKitPredictor._Create_d__4>.NativeClassPtr, 100663994);
				MatteKitPredictor._Create_d__4.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MatteKitPredictor._Create_d__4>.NativeClassPtr, 100663995);
			}

			// Token: 0x06000773 RID: 1907 RVA: 0x000033EF File Offset: 0x000015EF
			public _Create_d__4(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000774 RID: 1908 RVA: 0x000230EB File Offset: 0x000212EB
			public _Create_d__4()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MatteKitPredictor._Create_d__4>.NativeClassPtr))
			{
			}

			// Token: 0x17000220 RID: 544
			// (get) Token: 0x06000775 RID: 1909 RVA: 0x00023100 File Offset: 0x00021300
			// (set) Token: 0x06000776 RID: 1910 RVA: 0x00023128 File Offset: 0x00021328
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MatteKitPredictor._Create_d__4.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MatteKitPredictor._Create_d__4.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000221 RID: 545
			// (get) Token: 0x06000777 RID: 1911 RVA: 0x0002314C File Offset: 0x0002134C
			// (set) Token: 0x06000778 RID: 1912 RVA: 0x00023180 File Offset: 0x00021380
			public unsafe AsyncTaskMethodBuilder<MatteKitPredictor> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MatteKitPredictor._Create_d__4.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<MatteKitPredictor>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MatteKitPredictor._Create_d__4.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000222 RID: 546
			// (get) Token: 0x06000779 RID: 1913 RVA: 0x000231A8 File Offset: 0x000213A8
			// (set) Token: 0x0600077A RID: 1914 RVA: 0x000231D0 File Offset: 0x000213D0
			public unsafe MatteKitPredictor.Variant variant
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MatteKitPredictor._Create_d__4.NativeFieldInfoPtr_variant);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MatteKitPredictor._Create_d__4.NativeFieldInfoPtr_variant)) = value;
				}
			}

			// Token: 0x17000223 RID: 547
			// (get) Token: 0x0600077B RID: 1915 RVA: 0x000231F4 File Offset: 0x000213F4
			// (set) Token: 0x0600077C RID: 1916 RVA: 0x00023228 File Offset: 0x00021428
			public unsafe MLEdgeModel.Configuration configuration
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MatteKitPredictor._Create_d__4.NativeFieldInfoPtr_configuration);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MLEdgeModel.Configuration>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MatteKitPredictor._Create_d__4.NativeFieldInfoPtr_configuration), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000224 RID: 548
			// (get) Token: 0x0600077D RID: 1917 RVA: 0x00023250 File Offset: 0x00021450
			// (set) Token: 0x0600077E RID: 1918 RVA: 0x00023284 File Offset: 0x00021484
			public unsafe TaskAwaiter<MLEdgeModel> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MatteKitPredictor._Create_d__4.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<MLEdgeModel>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MatteKitPredictor._Create_d__4.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400052C RID: 1324
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x0400052D RID: 1325
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x0400052E RID: 1326
			private static readonly IntPtr NativeFieldInfoPtr_variant;

			// Token: 0x0400052F RID: 1327
			private static readonly IntPtr NativeFieldInfoPtr_configuration;

			// Token: 0x04000530 RID: 1328
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04000531 RID: 1329
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000532 RID: 1330
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
