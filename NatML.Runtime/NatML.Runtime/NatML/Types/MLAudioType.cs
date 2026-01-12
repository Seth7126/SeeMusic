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
	// Token: 0x0200001E RID: 30
	public class MLAudioType : MLArrayType
	{
		// Token: 0x1700005E RID: 94
		// (get) Token: 0x0600013D RID: 317 RVA: 0x00007224 File Offset: 0x00005424
		// (set) Token: 0x0600013E RID: 318 RVA: 0x00007280 File Offset: 0x00005480
		public unsafe virtual int sampleRate
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MLAudioType.NativeMethodInfoPtr_get_sampleRate_Public_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MLAudioType.NativeMethodInfoPtr_set_sampleRate_Protected_Virtual_New_set_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600013F RID: 319 RVA: 0x000072E0 File Offset: 0x000054E0
		public unsafe virtual int channelCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MLAudioType.NativeMethodInfoPtr_get_channelCount_Public_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000140 RID: 320 RVA: 0x0000733C File Offset: 0x0000553C
		public unsafe virtual int frames
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MLAudioType.NativeMethodInfoPtr_get_frames_Public_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000141 RID: 321 RVA: 0x00007398 File Offset: 0x00005598
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1120663, RefRangeEnd = 1120666, XrefRangeStart = 1120648, XrefRangeEnd = 1120663, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLAudioType(int sampleRate, int channelCount, int sampleCount, string name = null)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLAudioType>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sampleRate;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channelCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sampleCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLAudioType.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000142 RID: 322 RVA: 0x00007434 File Offset: 0x00005634
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1120678, RefRangeEnd = 1120680, XrefRangeStart = 1120666, XrefRangeEnd = 1120678, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MLAudioType FromFile(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLAudioType.NativeMethodInfoPtr_FromFile_Public_Static_MLAudioType_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MLAudioType>(intPtr3) : null;
			}
		}

		// Token: 0x06000143 RID: 323 RVA: 0x00007494 File Offset: 0x00005694
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120680, XrefRangeEnd = 1120694, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<MLAudioType> FromStreamingAssets(string relativePath)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(relativePath);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLAudioType.NativeMethodInfoPtr_FromStreamingAssets_Public_Static_Task_1_MLAudioType_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<MLAudioType>>(intPtr3) : null;
			}
		}

		// Token: 0x06000144 RID: 324 RVA: 0x000074F4 File Offset: 0x000056F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120694, XrefRangeEnd = 1120704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLAudioType(Il2CppStructArray<int> shape, string name = null)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLAudioType>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(shape);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLAudioType.NativeMethodInfoPtr__ctor_Protected_Void_Il2CppStructArray_1_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000145 RID: 325 RVA: 0x00007570 File Offset: 0x00005770
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120704, XrefRangeEnd = 1120742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MLAudioType.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000146 RID: 326 RVA: 0x000075C8 File Offset: 0x000057C8
		// Note: this type is marked as 'beforefieldinit'.
		static MLAudioType()
		{
			Il2CppClassPointerStore<MLAudioType>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML.Types", "MLAudioType");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MLAudioType>.NativeClassPtr);
			MLAudioType.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLAudioType>.NativeClassPtr, "<sampleRate>k__BackingField");
			MLAudioType.NativeMethodInfoPtr_get_sampleRate_Public_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLAudioType>.NativeClassPtr, 100663393);
			MLAudioType.NativeMethodInfoPtr_set_sampleRate_Protected_Virtual_New_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLAudioType>.NativeClassPtr, 100663394);
			MLAudioType.NativeMethodInfoPtr_get_channelCount_Public_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLAudioType>.NativeClassPtr, 100663395);
			MLAudioType.NativeMethodInfoPtr_get_frames_Public_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLAudioType>.NativeClassPtr, 100663396);
			MLAudioType.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLAudioType>.NativeClassPtr, 100663397);
			MLAudioType.NativeMethodInfoPtr_FromFile_Public_Static_MLAudioType_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLAudioType>.NativeClassPtr, 100663398);
			MLAudioType.NativeMethodInfoPtr_FromStreamingAssets_Public_Static_Task_1_MLAudioType_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLAudioType>.NativeClassPtr, 100663399);
			MLAudioType.NativeMethodInfoPtr__ctor_Protected_Void_Il2CppStructArray_1_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLAudioType>.NativeClassPtr, 100663400);
			MLAudioType.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLAudioType>.NativeClassPtr, 100663401);
		}

		// Token: 0x06000147 RID: 327 RVA: 0x000076C0 File Offset: 0x000058C0
		public MLAudioType(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000148 RID: 328 RVA: 0x000076CC File Offset: 0x000058CC
		// (set) Token: 0x06000149 RID: 329 RVA: 0x000076F4 File Offset: 0x000058F4
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAudioType.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAudioType.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x040000B6 RID: 182
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x040000B7 RID: 183
		private static readonly IntPtr NativeMethodInfoPtr_get_sampleRate_Public_Virtual_New_get_Int32_0;

		// Token: 0x040000B8 RID: 184
		private static readonly IntPtr NativeMethodInfoPtr_set_sampleRate_Protected_Virtual_New_set_Void_Int32_0;

		// Token: 0x040000B9 RID: 185
		private static readonly IntPtr NativeMethodInfoPtr_get_channelCount_Public_Virtual_New_get_Int32_0;

		// Token: 0x040000BA RID: 186
		private static readonly IntPtr NativeMethodInfoPtr_get_frames_Public_Virtual_New_get_Int32_0;

		// Token: 0x040000BB RID: 187
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_String_0;

		// Token: 0x040000BC RID: 188
		private static readonly IntPtr NativeMethodInfoPtr_FromFile_Public_Static_MLAudioType_String_0;

		// Token: 0x040000BD RID: 189
		private static readonly IntPtr NativeMethodInfoPtr_FromStreamingAssets_Public_Static_Task_1_MLAudioType_String_0;

		// Token: 0x040000BE RID: 190
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_Il2CppStructArray_1_Int32_String_0;

		// Token: 0x040000BF RID: 191
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x0200001F RID: 31
		[ObfuscatedName("NatML.Types.MLAudioType/<FromStreamingAssets>d__10")]
		public sealed class _FromStreamingAssets_d__10 : ValueType
		{
			// Token: 0x0600014A RID: 330 RVA: 0x00007718 File Offset: 0x00005918
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120623, XrefRangeEnd = 1120642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLAudioType._FromStreamingAssets_d__10.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600014B RID: 331 RVA: 0x00007760 File Offset: 0x00005960
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120642, XrefRangeEnd = 1120648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLAudioType._FromStreamingAssets_d__10.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600014C RID: 332 RVA: 0x000077C0 File Offset: 0x000059C0
			// Note: this type is marked as 'beforefieldinit'.
			static _FromStreamingAssets_d__10()
			{
				Il2CppClassPointerStore<MLAudioType._FromStreamingAssets_d__10>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MLAudioType>.NativeClassPtr, "<FromStreamingAssets>d__10");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MLAudioType._FromStreamingAssets_d__10>.NativeClassPtr);
				MLAudioType._FromStreamingAssets_d__10.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLAudioType._FromStreamingAssets_d__10>.NativeClassPtr, "<>1__state");
				MLAudioType._FromStreamingAssets_d__10.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLAudioType._FromStreamingAssets_d__10>.NativeClassPtr, "<>t__builder");
				MLAudioType._FromStreamingAssets_d__10.NativeFieldInfoPtr_relativePath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLAudioType._FromStreamingAssets_d__10>.NativeClassPtr, "relativePath");
				MLAudioType._FromStreamingAssets_d__10.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLAudioType._FromStreamingAssets_d__10>.NativeClassPtr, "<>u__1");
				MLAudioType._FromStreamingAssets_d__10.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLAudioType._FromStreamingAssets_d__10>.NativeClassPtr, 100663402);
				MLAudioType._FromStreamingAssets_d__10.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLAudioType._FromStreamingAssets_d__10>.NativeClassPtr, 100663403);
			}

			// Token: 0x0600014D RID: 333 RVA: 0x00004243 File Offset: 0x00002443
			public _FromStreamingAssets_d__10(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600014E RID: 334 RVA: 0x00007863 File Offset: 0x00005A63
			public _FromStreamingAssets_d__10()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLAudioType._FromStreamingAssets_d__10>.NativeClassPtr))
			{
			}

			// Token: 0x17000061 RID: 97
			// (get) Token: 0x0600014F RID: 335 RVA: 0x00007878 File Offset: 0x00005A78
			// (set) Token: 0x06000150 RID: 336 RVA: 0x000078A0 File Offset: 0x00005AA0
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAudioType._FromStreamingAssets_d__10.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAudioType._FromStreamingAssets_d__10.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000062 RID: 98
			// (get) Token: 0x06000151 RID: 337 RVA: 0x000078C4 File Offset: 0x00005AC4
			// (set) Token: 0x06000152 RID: 338 RVA: 0x000078F8 File Offset: 0x00005AF8
			public unsafe AsyncTaskMethodBuilder<MLAudioType> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAudioType._FromStreamingAssets_d__10.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<MLAudioType>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAudioType._FromStreamingAssets_d__10.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000063 RID: 99
			// (get) Token: 0x06000153 RID: 339 RVA: 0x00007920 File Offset: 0x00005B20
			// (set) Token: 0x06000154 RID: 340 RVA: 0x00007949 File Offset: 0x00005B49
			public unsafe string relativePath
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAudioType._FromStreamingAssets_d__10.NativeFieldInfoPtr_relativePath);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAudioType._FromStreamingAssets_d__10.NativeFieldInfoPtr_relativePath), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000064 RID: 100
			// (get) Token: 0x06000155 RID: 341 RVA: 0x00007970 File Offset: 0x00005B70
			// (set) Token: 0x06000156 RID: 342 RVA: 0x000079A4 File Offset: 0x00005BA4
			public unsafe TaskAwaiter<string> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAudioType._FromStreamingAssets_d__10.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAudioType._FromStreamingAssets_d__10.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040000C0 RID: 192
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040000C1 RID: 193
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040000C2 RID: 194
			private static readonly IntPtr NativeFieldInfoPtr_relativePath;

			// Token: 0x040000C3 RID: 195
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040000C4 RID: 196
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040000C5 RID: 197
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
