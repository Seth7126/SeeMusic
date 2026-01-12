using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading.Tasks;

namespace NatML.Types
{
	// Token: 0x02000022 RID: 34
	public class MLVideoType : MLImageType
	{
		// Token: 0x1700006C RID: 108
		// (get) Token: 0x0600016B RID: 363 RVA: 0x000080F4 File Offset: 0x000062F4
		public unsafe override int width
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120813, XrefRangeEnd = 1120814, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MLVideoType.NativeMethodInfoPtr_get_width_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x0600016C RID: 364 RVA: 0x00008150 File Offset: 0x00006350
		public unsafe override int height
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MLVideoType.NativeMethodInfoPtr_get_height_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x0600016D RID: 365 RVA: 0x000081AC File Offset: 0x000063AC
		public unsafe override int channels
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120814, XrefRangeEnd = 1120815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MLVideoType.NativeMethodInfoPtr_get_channels_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x0600016E RID: 366 RVA: 0x00008208 File Offset: 0x00006408
		public unsafe virtual int frames
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MLVideoType.NativeMethodInfoPtr_get_frames_Public_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00008264 File Offset: 0x00006464
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120815, XrefRangeEnd = 1120830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLVideoType(int width, int height, int frames)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLVideoType>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref frames;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLVideoType.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000170 RID: 368 RVA: 0x000082E8 File Offset: 0x000064E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120830, XrefRangeEnd = 1120839, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLVideoType(int width, int height, int frames, Type type)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLVideoType>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref frames;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLVideoType.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00008384 File Offset: 0x00006584
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1120845, RefRangeEnd = 1120846, XrefRangeStart = 1120839, XrefRangeEnd = 1120845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLVideoType(Il2CppStructArray<int> shape, Type type, string name = null)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLVideoType>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(shape);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLVideoType.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Int32_Type_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000172 RID: 370 RVA: 0x00008418 File Offset: 0x00006618
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1120867, RefRangeEnd = 1120870, XrefRangeStart = 1120846, XrefRangeEnd = 1120867, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MLVideoType FromFile(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLVideoType.NativeMethodInfoPtr_FromFile_Public_Static_MLVideoType_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MLVideoType>(intPtr3) : null;
			}
		}

		// Token: 0x06000173 RID: 371 RVA: 0x00008478 File Offset: 0x00006678
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120870, XrefRangeEnd = 1120884, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<MLVideoType> FromStreamingAssets(string relativePath)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(relativePath);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLVideoType.NativeMethodInfoPtr_FromStreamingAssets_Public_Static_Task_1_MLVideoType_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<MLVideoType>>(intPtr3) : null;
			}
		}

		// Token: 0x06000174 RID: 372 RVA: 0x000084D8 File Offset: 0x000066D8
		// Note: this type is marked as 'beforefieldinit'.
		static MLVideoType()
		{
			Il2CppClassPointerStore<MLVideoType>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML.Types", "MLVideoType");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MLVideoType>.NativeClassPtr);
			MLVideoType.NativeMethodInfoPtr_get_width_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLVideoType>.NativeClassPtr, 100663416);
			MLVideoType.NativeMethodInfoPtr_get_height_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLVideoType>.NativeClassPtr, 100663417);
			MLVideoType.NativeMethodInfoPtr_get_channels_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLVideoType>.NativeClassPtr, 100663418);
			MLVideoType.NativeMethodInfoPtr_get_frames_Public_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLVideoType>.NativeClassPtr, 100663419);
			MLVideoType.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLVideoType>.NativeClassPtr, 100663420);
			MLVideoType.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLVideoType>.NativeClassPtr, 100663421);
			MLVideoType.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Int32_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLVideoType>.NativeClassPtr, 100663422);
			MLVideoType.NativeMethodInfoPtr_FromFile_Public_Static_MLVideoType_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLVideoType>.NativeClassPtr, 100663423);
			MLVideoType.NativeMethodInfoPtr_FromStreamingAssets_Public_Static_Task_1_MLVideoType_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLVideoType>.NativeClassPtr, 100663424);
		}

		// Token: 0x06000175 RID: 373 RVA: 0x000085BC File Offset: 0x000067BC
		public MLVideoType(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040000D4 RID: 212
		private static readonly IntPtr NativeMethodInfoPtr_get_width_Public_Virtual_get_Int32_0;

		// Token: 0x040000D5 RID: 213
		private static readonly IntPtr NativeMethodInfoPtr_get_height_Public_Virtual_get_Int32_0;

		// Token: 0x040000D6 RID: 214
		private static readonly IntPtr NativeMethodInfoPtr_get_channels_Public_Virtual_get_Int32_0;

		// Token: 0x040000D7 RID: 215
		private static readonly IntPtr NativeMethodInfoPtr_get_frames_Public_Virtual_New_get_Int32_0;

		// Token: 0x040000D8 RID: 216
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_0;

		// Token: 0x040000D9 RID: 217
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Type_0;

		// Token: 0x040000DA RID: 218
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Int32_Type_String_0;

		// Token: 0x040000DB RID: 219
		private static readonly IntPtr NativeMethodInfoPtr_FromFile_Public_Static_MLVideoType_String_0;

		// Token: 0x040000DC RID: 220
		private static readonly IntPtr NativeMethodInfoPtr_FromStreamingAssets_Public_Static_Task_1_MLVideoType_String_0;

		// Token: 0x02000023 RID: 35
		[ObfuscatedName("NatML.Types.MLVideoType/<FromStreamingAssets>d__12")]
		public sealed class _FromStreamingAssets_d__12 : ValueType
		{
			// Token: 0x06000176 RID: 374 RVA: 0x000085C8 File Offset: 0x000067C8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120788, XrefRangeEnd = 1120807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLVideoType._FromStreamingAssets_d__12.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000177 RID: 375 RVA: 0x00008610 File Offset: 0x00006810
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120807, XrefRangeEnd = 1120813, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLVideoType._FromStreamingAssets_d__12.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000178 RID: 376 RVA: 0x00008670 File Offset: 0x00006870
			// Note: this type is marked as 'beforefieldinit'.
			static _FromStreamingAssets_d__12()
			{
				Il2CppClassPointerStore<MLVideoType._FromStreamingAssets_d__12>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MLVideoType>.NativeClassPtr, "<FromStreamingAssets>d__12");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MLVideoType._FromStreamingAssets_d__12>.NativeClassPtr);
				MLVideoType._FromStreamingAssets_d__12.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLVideoType._FromStreamingAssets_d__12>.NativeClassPtr, "<>1__state");
				MLVideoType._FromStreamingAssets_d__12.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLVideoType._FromStreamingAssets_d__12>.NativeClassPtr, "<>t__builder");
				MLVideoType._FromStreamingAssets_d__12.NativeFieldInfoPtr_relativePath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLVideoType._FromStreamingAssets_d__12>.NativeClassPtr, "relativePath");
				MLVideoType._FromStreamingAssets_d__12.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLVideoType._FromStreamingAssets_d__12>.NativeClassPtr, "<>u__1");
				MLVideoType._FromStreamingAssets_d__12.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLVideoType._FromStreamingAssets_d__12>.NativeClassPtr, 100663425);
				MLVideoType._FromStreamingAssets_d__12.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLVideoType._FromStreamingAssets_d__12>.NativeClassPtr, 100663426);
			}

			// Token: 0x06000179 RID: 377 RVA: 0x00004243 File Offset: 0x00002443
			public _FromStreamingAssets_d__12(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600017A RID: 378 RVA: 0x00008713 File Offset: 0x00006913
			public _FromStreamingAssets_d__12()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLVideoType._FromStreamingAssets_d__12>.NativeClassPtr))
			{
			}

			// Token: 0x17000070 RID: 112
			// (get) Token: 0x0600017B RID: 379 RVA: 0x00008728 File Offset: 0x00006928
			// (set) Token: 0x0600017C RID: 380 RVA: 0x00008750 File Offset: 0x00006950
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLVideoType._FromStreamingAssets_d__12.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLVideoType._FromStreamingAssets_d__12.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000071 RID: 113
			// (get) Token: 0x0600017D RID: 381 RVA: 0x00008774 File Offset: 0x00006974
			// (set) Token: 0x0600017E RID: 382 RVA: 0x000087A8 File Offset: 0x000069A8
			public unsafe AsyncTaskMethodBuilder<MLVideoType> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLVideoType._FromStreamingAssets_d__12.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<MLVideoType>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLVideoType._FromStreamingAssets_d__12.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000072 RID: 114
			// (get) Token: 0x0600017F RID: 383 RVA: 0x000087D0 File Offset: 0x000069D0
			// (set) Token: 0x06000180 RID: 384 RVA: 0x000087F9 File Offset: 0x000069F9
			public unsafe string relativePath
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLVideoType._FromStreamingAssets_d__12.NativeFieldInfoPtr_relativePath);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLVideoType._FromStreamingAssets_d__12.NativeFieldInfoPtr_relativePath), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000073 RID: 115
			// (get) Token: 0x06000181 RID: 385 RVA: 0x00008820 File Offset: 0x00006A20
			// (set) Token: 0x06000182 RID: 386 RVA: 0x00008854 File Offset: 0x00006A54
			public unsafe TaskAwaiter<string> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLVideoType._FromStreamingAssets_d__12.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLVideoType._FromStreamingAssets_d__12.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040000DD RID: 221
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040000DE RID: 222
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040000DF RID: 223
			private static readonly IntPtr NativeFieldInfoPtr_relativePath;

			// Token: 0x040000E0 RID: 224
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040000E1 RID: 225
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040000E2 RID: 226
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
