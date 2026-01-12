using System;
using Function.Types;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading.Tasks;

namespace VideoKit.Assets
{
	// Token: 0x02000092 RID: 146
	public sealed class MediaSequenceAsset : MediaAsset
	{
		// Token: 0x060006F0 RID: 1776 RVA: 0x00020F34 File Offset: 0x0001F134
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114019, XrefRangeEnd = 1114032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Task<Value> ToValue(int minUploadSize = 4096)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref minUploadSize;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaSequenceAsset.NativeMethodInfoPtr_ToValue_Public_Virtual_Task_1_Value_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Value>>(intPtr3) : null;
			}
		}

		// Token: 0x060006F1 RID: 1777 RVA: 0x00020F9C File Offset: 0x0001F19C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114032, XrefRangeEnd = 1114045, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Task<string> Share(string message = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaSequenceAsset.NativeMethodInfoPtr_Share_Public_Virtual_Task_1_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<string>>(intPtr3) : null;
			}
		}

		// Token: 0x060006F2 RID: 1778 RVA: 0x0002100C File Offset: 0x0001F20C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114045, XrefRangeEnd = 1114058, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Task<bool> SaveToCameraRoll(string album = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(album);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaSequenceAsset.NativeMethodInfoPtr_SaveToCameraRoll_Public_Virtual_Task_1_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<bool>>(intPtr3) : null;
			}
		}

		// Token: 0x060006F3 RID: 1779 RVA: 0x0002107C File Offset: 0x0001F27C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114058, XrefRangeEnd = 1114059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Delete()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaSequenceAsset.NativeMethodInfoPtr_Delete_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006F4 RID: 1780 RVA: 0x000210C0 File Offset: 0x0001F2C0
		[CallerCount(45)]
		[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MediaSequenceAsset(string path, Il2CppReferenceArray<MediaAsset> assets)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MediaSequenceAsset>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(assets);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaSequenceAsset.NativeMethodInfoPtr__ctor_Internal_Void_String_Il2CppReferenceArray_1_MediaAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006F5 RID: 1781 RVA: 0x0002113C File Offset: 0x0001F33C
		// Note: this type is marked as 'beforefieldinit'.
		static MediaSequenceAsset()
		{
			Il2CppClassPointerStore<MediaSequenceAsset>.NativeClassPtr = IL2CPP.GetIl2CppClass("VideoKit.Runtime.dll", "VideoKit.Assets", "MediaSequenceAsset");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MediaSequenceAsset>.NativeClassPtr);
			MediaSequenceAsset.NativeFieldInfoPtr_assets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaSequenceAsset>.NativeClassPtr, "assets");
			MediaSequenceAsset.NativeMethodInfoPtr_ToValue_Public_Virtual_Task_1_Value_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaSequenceAsset>.NativeClassPtr, 100663958);
			MediaSequenceAsset.NativeMethodInfoPtr_Share_Public_Virtual_Task_1_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaSequenceAsset>.NativeClassPtr, 100663959);
			MediaSequenceAsset.NativeMethodInfoPtr_SaveToCameraRoll_Public_Virtual_Task_1_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaSequenceAsset>.NativeClassPtr, 100663960);
			MediaSequenceAsset.NativeMethodInfoPtr_Delete_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaSequenceAsset>.NativeClassPtr, 100663961);
			MediaSequenceAsset.NativeMethodInfoPtr__ctor_Internal_Void_String_Il2CppReferenceArray_1_MediaAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaSequenceAsset>.NativeClassPtr, 100663962);
		}

		// Token: 0x060006F6 RID: 1782 RVA: 0x0001EDFC File Offset: 0x0001CFFC
		public MediaSequenceAsset(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x060006F7 RID: 1783 RVA: 0x000211E4 File Offset: 0x0001F3E4
		// (set) Token: 0x060006F8 RID: 1784 RVA: 0x00021218 File Offset: 0x0001F418
		public unsafe Il2CppReferenceArray<MediaAsset> assets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaSequenceAsset.NativeFieldInfoPtr_assets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<MediaAsset>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaSequenceAsset.NativeFieldInfoPtr_assets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040004E3 RID: 1251
		private static readonly IntPtr NativeFieldInfoPtr_assets;

		// Token: 0x040004E4 RID: 1252
		private static readonly IntPtr NativeMethodInfoPtr_ToValue_Public_Virtual_Task_1_Value_Int32_0;

		// Token: 0x040004E5 RID: 1253
		private static readonly IntPtr NativeMethodInfoPtr_Share_Public_Virtual_Task_1_String_String_0;

		// Token: 0x040004E6 RID: 1254
		private static readonly IntPtr NativeMethodInfoPtr_SaveToCameraRoll_Public_Virtual_Task_1_Boolean_String_0;

		// Token: 0x040004E7 RID: 1255
		private static readonly IntPtr NativeMethodInfoPtr_Delete_Public_Virtual_Void_0;

		// Token: 0x040004E8 RID: 1256
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_Il2CppReferenceArray_1_MediaAsset_0;

		// Token: 0x02000093 RID: 147
		[ObfuscatedName("VideoKit.Assets.MediaSequenceAsset/<ToValue>d__1")]
		public sealed class _ToValue_d__1 : ValueType
		{
			// Token: 0x060006F9 RID: 1785 RVA: 0x00021240 File Offset: 0x0001F440
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113965, XrefRangeEnd = 1113977, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaSequenceAsset._ToValue_d__1.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060006FA RID: 1786 RVA: 0x00021288 File Offset: 0x0001F488
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113977, XrefRangeEnd = 1113983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaSequenceAsset._ToValue_d__1.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060006FB RID: 1787 RVA: 0x000212E8 File Offset: 0x0001F4E8
			// Note: this type is marked as 'beforefieldinit'.
			static _ToValue_d__1()
			{
				Il2CppClassPointerStore<MediaSequenceAsset._ToValue_d__1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MediaSequenceAsset>.NativeClassPtr, "<ToValue>d__1");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MediaSequenceAsset._ToValue_d__1>.NativeClassPtr);
				MediaSequenceAsset._ToValue_d__1.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaSequenceAsset._ToValue_d__1>.NativeClassPtr, "<>1__state");
				MediaSequenceAsset._ToValue_d__1.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaSequenceAsset._ToValue_d__1>.NativeClassPtr, "<>t__builder");
				MediaSequenceAsset._ToValue_d__1.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaSequenceAsset._ToValue_d__1>.NativeClassPtr, 100663963);
				MediaSequenceAsset._ToValue_d__1.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaSequenceAsset._ToValue_d__1>.NativeClassPtr, 100663964);
			}

			// Token: 0x060006FC RID: 1788 RVA: 0x000033EF File Offset: 0x000015EF
			public _ToValue_d__1(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060006FD RID: 1789 RVA: 0x00021363 File Offset: 0x0001F563
			public _ToValue_d__1()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MediaSequenceAsset._ToValue_d__1>.NativeClassPtr))
			{
			}

			// Token: 0x17000201 RID: 513
			// (get) Token: 0x060006FE RID: 1790 RVA: 0x00021378 File Offset: 0x0001F578
			// (set) Token: 0x060006FF RID: 1791 RVA: 0x000213A0 File Offset: 0x0001F5A0
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaSequenceAsset._ToValue_d__1.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaSequenceAsset._ToValue_d__1.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000202 RID: 514
			// (get) Token: 0x06000700 RID: 1792 RVA: 0x000213C4 File Offset: 0x0001F5C4
			// (set) Token: 0x06000701 RID: 1793 RVA: 0x000213F8 File Offset: 0x0001F5F8
			public unsafe AsyncTaskMethodBuilder<Value> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaSequenceAsset._ToValue_d__1.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<Value>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaSequenceAsset._ToValue_d__1.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040004E9 RID: 1257
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040004EA RID: 1258
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040004EB RID: 1259
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040004EC RID: 1260
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000094 RID: 148
		[ObfuscatedName("VideoKit.Assets.MediaSequenceAsset/<Share>d__2")]
		public sealed class _Share_d__2 : ValueType
		{
			// Token: 0x06000702 RID: 1794 RVA: 0x00021420 File Offset: 0x0001F620
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113983, XrefRangeEnd = 1113995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaSequenceAsset._Share_d__2.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000703 RID: 1795 RVA: 0x00021468 File Offset: 0x0001F668
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113995, XrefRangeEnd = 1114001, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaSequenceAsset._Share_d__2.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000704 RID: 1796 RVA: 0x000214C8 File Offset: 0x0001F6C8
			// Note: this type is marked as 'beforefieldinit'.
			static _Share_d__2()
			{
				Il2CppClassPointerStore<MediaSequenceAsset._Share_d__2>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MediaSequenceAsset>.NativeClassPtr, "<Share>d__2");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MediaSequenceAsset._Share_d__2>.NativeClassPtr);
				MediaSequenceAsset._Share_d__2.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaSequenceAsset._Share_d__2>.NativeClassPtr, "<>1__state");
				MediaSequenceAsset._Share_d__2.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaSequenceAsset._Share_d__2>.NativeClassPtr, "<>t__builder");
				MediaSequenceAsset._Share_d__2.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaSequenceAsset._Share_d__2>.NativeClassPtr, 100663965);
				MediaSequenceAsset._Share_d__2.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaSequenceAsset._Share_d__2>.NativeClassPtr, 100663966);
			}

			// Token: 0x06000705 RID: 1797 RVA: 0x000033EF File Offset: 0x000015EF
			public _Share_d__2(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000706 RID: 1798 RVA: 0x00021543 File Offset: 0x0001F743
			public _Share_d__2()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MediaSequenceAsset._Share_d__2>.NativeClassPtr))
			{
			}

			// Token: 0x17000203 RID: 515
			// (get) Token: 0x06000707 RID: 1799 RVA: 0x00021558 File Offset: 0x0001F758
			// (set) Token: 0x06000708 RID: 1800 RVA: 0x00021580 File Offset: 0x0001F780
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaSequenceAsset._Share_d__2.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaSequenceAsset._Share_d__2.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000204 RID: 516
			// (get) Token: 0x06000709 RID: 1801 RVA: 0x000215A4 File Offset: 0x0001F7A4
			// (set) Token: 0x0600070A RID: 1802 RVA: 0x000215D8 File Offset: 0x0001F7D8
			public unsafe AsyncTaskMethodBuilder<string> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaSequenceAsset._Share_d__2.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaSequenceAsset._Share_d__2.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040004ED RID: 1261
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040004EE RID: 1262
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040004EF RID: 1263
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040004F0 RID: 1264
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000095 RID: 149
		[ObfuscatedName("VideoKit.Assets.MediaSequenceAsset/<SaveToCameraRoll>d__3")]
		public sealed class _SaveToCameraRoll_d__3 : ValueType
		{
			// Token: 0x0600070B RID: 1803 RVA: 0x00021600 File Offset: 0x0001F800
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114001, XrefRangeEnd = 1114013, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaSequenceAsset._SaveToCameraRoll_d__3.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600070C RID: 1804 RVA: 0x00021648 File Offset: 0x0001F848
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114013, XrefRangeEnd = 1114019, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaSequenceAsset._SaveToCameraRoll_d__3.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600070D RID: 1805 RVA: 0x000216A8 File Offset: 0x0001F8A8
			// Note: this type is marked as 'beforefieldinit'.
			static _SaveToCameraRoll_d__3()
			{
				Il2CppClassPointerStore<MediaSequenceAsset._SaveToCameraRoll_d__3>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MediaSequenceAsset>.NativeClassPtr, "<SaveToCameraRoll>d__3");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MediaSequenceAsset._SaveToCameraRoll_d__3>.NativeClassPtr);
				MediaSequenceAsset._SaveToCameraRoll_d__3.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaSequenceAsset._SaveToCameraRoll_d__3>.NativeClassPtr, "<>1__state");
				MediaSequenceAsset._SaveToCameraRoll_d__3.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaSequenceAsset._SaveToCameraRoll_d__3>.NativeClassPtr, "<>t__builder");
				MediaSequenceAsset._SaveToCameraRoll_d__3.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaSequenceAsset._SaveToCameraRoll_d__3>.NativeClassPtr, 100663967);
				MediaSequenceAsset._SaveToCameraRoll_d__3.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaSequenceAsset._SaveToCameraRoll_d__3>.NativeClassPtr, 100663968);
			}

			// Token: 0x0600070E RID: 1806 RVA: 0x000033EF File Offset: 0x000015EF
			public _SaveToCameraRoll_d__3(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600070F RID: 1807 RVA: 0x00021723 File Offset: 0x0001F923
			public _SaveToCameraRoll_d__3()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MediaSequenceAsset._SaveToCameraRoll_d__3>.NativeClassPtr))
			{
			}

			// Token: 0x17000205 RID: 517
			// (get) Token: 0x06000710 RID: 1808 RVA: 0x00021738 File Offset: 0x0001F938
			// (set) Token: 0x06000711 RID: 1809 RVA: 0x00021760 File Offset: 0x0001F960
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaSequenceAsset._SaveToCameraRoll_d__3.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaSequenceAsset._SaveToCameraRoll_d__3.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000206 RID: 518
			// (get) Token: 0x06000712 RID: 1810 RVA: 0x00021784 File Offset: 0x0001F984
			// (set) Token: 0x06000713 RID: 1811 RVA: 0x000217B8 File Offset: 0x0001F9B8
			public unsafe AsyncTaskMethodBuilder<bool> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaSequenceAsset._SaveToCameraRoll_d__3.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaSequenceAsset._SaveToCameraRoll_d__3.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040004F1 RID: 1265
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040004F2 RID: 1266
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040004F3 RID: 1267
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040004F4 RID: 1268
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
