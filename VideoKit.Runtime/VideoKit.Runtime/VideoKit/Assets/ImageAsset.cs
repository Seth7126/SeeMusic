using System;
using Function.Types;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace VideoKit.Assets
{
	// Token: 0x0200008A RID: 138
	public sealed class ImageAsset : MediaAsset
	{
		// Token: 0x0600068F RID: 1679 RVA: 0x0001F5AC File Offset: 0x0001D7AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113567, XrefRangeEnd = 1113581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<Texture2D> ToTexture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImageAsset.NativeMethodInfoPtr_ToTexture_Public_Task_1_Texture2D_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Texture2D>>(intPtr3) : null;
		}

		// Token: 0x06000690 RID: 1680 RVA: 0x0001F604 File Offset: 0x0001D804
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113581, XrefRangeEnd = 1113595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Task<Value> ToValue(int minUploadSize = 4096)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref minUploadSize;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImageAsset.NativeMethodInfoPtr_ToValue_Public_Virtual_Task_1_Value_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Value>>(intPtr3) : null;
			}
		}

		// Token: 0x06000691 RID: 1681 RVA: 0x0001F66C File Offset: 0x0001D86C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 501865, RefRangeEnd = 501866, XrefRangeStart = 501865, XrefRangeEnd = 501866, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ImageAsset(string path, int width, int height)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ImageAsset>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImageAsset.NativeMethodInfoPtr__ctor_Internal_Void_String_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000692 RID: 1682 RVA: 0x0001F6F4 File Offset: 0x0001D8F4
		// Note: this type is marked as 'beforefieldinit'.
		static ImageAsset()
		{
			Il2CppClassPointerStore<ImageAsset>.NativeClassPtr = IL2CPP.GetIl2CppClass("VideoKit.Runtime.dll", "VideoKit.Assets", "ImageAsset");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ImageAsset>.NativeClassPtr);
			ImageAsset.NativeFieldInfoPtr_width = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImageAsset>.NativeClassPtr, "width");
			ImageAsset.NativeFieldInfoPtr_height = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImageAsset>.NativeClassPtr, "height");
			ImageAsset.NativeMethodInfoPtr_ToTexture_Public_Task_1_Texture2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImageAsset>.NativeClassPtr, 100663929);
			ImageAsset.NativeMethodInfoPtr_ToValue_Public_Virtual_Task_1_Value_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImageAsset>.NativeClassPtr, 100663930);
			ImageAsset.NativeMethodInfoPtr__ctor_Internal_Void_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImageAsset>.NativeClassPtr, 100663931);
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x0001EDFC File Offset: 0x0001CFFC
		public ImageAsset(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x06000694 RID: 1684 RVA: 0x0001F788 File Offset: 0x0001D988
		// (set) Token: 0x06000695 RID: 1685 RVA: 0x0001F7B0 File Offset: 0x0001D9B0
		public unsafe int width
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImageAsset.NativeFieldInfoPtr_width);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImageAsset.NativeFieldInfoPtr_width)) = value;
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06000696 RID: 1686 RVA: 0x0001F7D4 File Offset: 0x0001D9D4
		// (set) Token: 0x06000697 RID: 1687 RVA: 0x0001F7FC File Offset: 0x0001D9FC
		public unsafe int height
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImageAsset.NativeFieldInfoPtr_height);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImageAsset.NativeFieldInfoPtr_height)) = value;
			}
		}

		// Token: 0x040004AB RID: 1195
		private static readonly IntPtr NativeFieldInfoPtr_width;

		// Token: 0x040004AC RID: 1196
		private static readonly IntPtr NativeFieldInfoPtr_height;

		// Token: 0x040004AD RID: 1197
		private static readonly IntPtr NativeMethodInfoPtr_ToTexture_Public_Task_1_Texture2D_0;

		// Token: 0x040004AE RID: 1198
		private static readonly IntPtr NativeMethodInfoPtr_ToValue_Public_Virtual_Task_1_Value_Int32_0;

		// Token: 0x040004AF RID: 1199
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_Int32_Int32_0;

		// Token: 0x0200008B RID: 139
		[ObfuscatedName("VideoKit.Assets.ImageAsset/<ToTexture>d__2")]
		public sealed class _ToTexture_d__2 : ValueType
		{
			// Token: 0x06000698 RID: 1688 RVA: 0x0001F820 File Offset: 0x0001DA20
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113468, XrefRangeEnd = 1113521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImageAsset._ToTexture_d__2.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000699 RID: 1689 RVA: 0x0001F868 File Offset: 0x0001DA68
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113521, XrefRangeEnd = 1113527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImageAsset._ToTexture_d__2.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600069A RID: 1690 RVA: 0x0001F8C8 File Offset: 0x0001DAC8
			// Note: this type is marked as 'beforefieldinit'.
			static _ToTexture_d__2()
			{
				Il2CppClassPointerStore<ImageAsset._ToTexture_d__2>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ImageAsset>.NativeClassPtr, "<ToTexture>d__2");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ImageAsset._ToTexture_d__2>.NativeClassPtr);
				ImageAsset._ToTexture_d__2.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImageAsset._ToTexture_d__2>.NativeClassPtr, "<>1__state");
				ImageAsset._ToTexture_d__2.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImageAsset._ToTexture_d__2>.NativeClassPtr, "<>t__builder");
				ImageAsset._ToTexture_d__2.NativeFieldInfoPtr_field_Public_ImageAsset_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImageAsset._ToTexture_d__2>.NativeClassPtr, "<>4__this");
				ImageAsset._ToTexture_d__2.NativeFieldInfoPtr__request_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImageAsset._ToTexture_d__2>.NativeClassPtr, "<request>5__2");
				ImageAsset._ToTexture_d__2.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImageAsset._ToTexture_d__2>.NativeClassPtr, "<>u__1");
				ImageAsset._ToTexture_d__2.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImageAsset._ToTexture_d__2>.NativeClassPtr, 100663932);
				ImageAsset._ToTexture_d__2.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImageAsset._ToTexture_d__2>.NativeClassPtr, 100663933);
			}

			// Token: 0x0600069B RID: 1691 RVA: 0x000033EF File Offset: 0x000015EF
			public _ToTexture_d__2(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600069C RID: 1692 RVA: 0x0001F97F File Offset: 0x0001DB7F
			public _ToTexture_d__2()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ImageAsset._ToTexture_d__2>.NativeClassPtr))
			{
			}

			// Token: 0x170001E8 RID: 488
			// (get) Token: 0x0600069D RID: 1693 RVA: 0x0001F994 File Offset: 0x0001DB94
			// (set) Token: 0x0600069E RID: 1694 RVA: 0x0001F9BC File Offset: 0x0001DBBC
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImageAsset._ToTexture_d__2.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImageAsset._ToTexture_d__2.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x170001E9 RID: 489
			// (get) Token: 0x0600069F RID: 1695 RVA: 0x0001F9E0 File Offset: 0x0001DBE0
			// (set) Token: 0x060006A0 RID: 1696 RVA: 0x0001FA14 File Offset: 0x0001DC14
			public unsafe AsyncTaskMethodBuilder<Texture2D> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImageAsset._ToTexture_d__2.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<Texture2D>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImageAsset._ToTexture_d__2.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001EA RID: 490
			// (get) Token: 0x060006A1 RID: 1697 RVA: 0x0001FA3C File Offset: 0x0001DC3C
			// (set) Token: 0x060006A2 RID: 1698 RVA: 0x0001FA70 File Offset: 0x0001DC70
			public unsafe ImageAsset field_Public_ImageAsset_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImageAsset._ToTexture_d__2.NativeFieldInfoPtr_field_Public_ImageAsset_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ImageAsset>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImageAsset._ToTexture_d__2.NativeFieldInfoPtr_field_Public_ImageAsset_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001EB RID: 491
			// (get) Token: 0x060006A3 RID: 1699 RVA: 0x0001FA98 File Offset: 0x0001DC98
			// (set) Token: 0x060006A4 RID: 1700 RVA: 0x0001FACC File Offset: 0x0001DCCC
			public unsafe UnityWebRequest _request_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImageAsset._ToTexture_d__2.NativeFieldInfoPtr__request_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityWebRequest>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImageAsset._ToTexture_d__2.NativeFieldInfoPtr__request_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001EC RID: 492
			// (get) Token: 0x060006A5 RID: 1701 RVA: 0x0001FAF4 File Offset: 0x0001DCF4
			// (set) Token: 0x060006A6 RID: 1702 RVA: 0x0001FB1C File Offset: 0x0001DD1C
			public unsafe YieldAwaitable.YieldAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImageAsset._ToTexture_d__2.NativeFieldInfoPtr___u__1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImageAsset._ToTexture_d__2.NativeFieldInfoPtr___u__1)) = value;
				}
			}

			// Token: 0x040004B0 RID: 1200
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040004B1 RID: 1201
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040004B2 RID: 1202
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ImageAsset_0;

			// Token: 0x040004B3 RID: 1203
			private static readonly IntPtr NativeFieldInfoPtr__request_5__2;

			// Token: 0x040004B4 RID: 1204
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040004B5 RID: 1205
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040004B6 RID: 1206
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x0200008C RID: 140
		[ObfuscatedName("VideoKit.Assets.ImageAsset/<ToValue>d__3")]
		public sealed class _ToValue_d__3 : ValueType
		{
			// Token: 0x060006A7 RID: 1703 RVA: 0x0001FB40 File Offset: 0x0001DD40
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113527, XrefRangeEnd = 1113561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImageAsset._ToValue_d__3.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060006A8 RID: 1704 RVA: 0x0001FB88 File Offset: 0x0001DD88
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113561, XrefRangeEnd = 1113567, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImageAsset._ToValue_d__3.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060006A9 RID: 1705 RVA: 0x0001FBE8 File Offset: 0x0001DDE8
			// Note: this type is marked as 'beforefieldinit'.
			static _ToValue_d__3()
			{
				Il2CppClassPointerStore<ImageAsset._ToValue_d__3>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ImageAsset>.NativeClassPtr, "<ToValue>d__3");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ImageAsset._ToValue_d__3>.NativeClassPtr);
				ImageAsset._ToValue_d__3.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImageAsset._ToValue_d__3>.NativeClassPtr, "<>1__state");
				ImageAsset._ToValue_d__3.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImageAsset._ToValue_d__3>.NativeClassPtr, "<>t__builder");
				ImageAsset._ToValue_d__3.NativeFieldInfoPtr_field_Public_ImageAsset_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImageAsset._ToValue_d__3>.NativeClassPtr, "<>4__this");
				ImageAsset._ToValue_d__3.NativeFieldInfoPtr_minUploadSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImageAsset._ToValue_d__3>.NativeClassPtr, "minUploadSize");
				ImageAsset._ToValue_d__3.NativeFieldInfoPtr__stream_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImageAsset._ToValue_d__3>.NativeClassPtr, "<stream>5__2");
				ImageAsset._ToValue_d__3.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImageAsset._ToValue_d__3>.NativeClassPtr, "<>u__1");
				ImageAsset._ToValue_d__3.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImageAsset._ToValue_d__3>.NativeClassPtr, 100663934);
				ImageAsset._ToValue_d__3.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImageAsset._ToValue_d__3>.NativeClassPtr, 100663935);
			}

			// Token: 0x060006AA RID: 1706 RVA: 0x000033EF File Offset: 0x000015EF
			public _ToValue_d__3(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060006AB RID: 1707 RVA: 0x0001FCB3 File Offset: 0x0001DEB3
			public _ToValue_d__3()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ImageAsset._ToValue_d__3>.NativeClassPtr))
			{
			}

			// Token: 0x170001ED RID: 493
			// (get) Token: 0x060006AC RID: 1708 RVA: 0x0001FCC8 File Offset: 0x0001DEC8
			// (set) Token: 0x060006AD RID: 1709 RVA: 0x0001FCF0 File Offset: 0x0001DEF0
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImageAsset._ToValue_d__3.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImageAsset._ToValue_d__3.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x170001EE RID: 494
			// (get) Token: 0x060006AE RID: 1710 RVA: 0x0001FD14 File Offset: 0x0001DF14
			// (set) Token: 0x060006AF RID: 1711 RVA: 0x0001FD48 File Offset: 0x0001DF48
			public unsafe AsyncTaskMethodBuilder<Value> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImageAsset._ToValue_d__3.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<Value>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImageAsset._ToValue_d__3.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001EF RID: 495
			// (get) Token: 0x060006B0 RID: 1712 RVA: 0x0001FD70 File Offset: 0x0001DF70
			// (set) Token: 0x060006B1 RID: 1713 RVA: 0x0001FDA4 File Offset: 0x0001DFA4
			public unsafe ImageAsset field_Public_ImageAsset_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImageAsset._ToValue_d__3.NativeFieldInfoPtr_field_Public_ImageAsset_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ImageAsset>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImageAsset._ToValue_d__3.NativeFieldInfoPtr_field_Public_ImageAsset_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001F0 RID: 496
			// (get) Token: 0x060006B2 RID: 1714 RVA: 0x0001FDCC File Offset: 0x0001DFCC
			// (set) Token: 0x060006B3 RID: 1715 RVA: 0x0001FDF4 File Offset: 0x0001DFF4
			public unsafe int minUploadSize
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImageAsset._ToValue_d__3.NativeFieldInfoPtr_minUploadSize);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImageAsset._ToValue_d__3.NativeFieldInfoPtr_minUploadSize)) = value;
				}
			}

			// Token: 0x170001F1 RID: 497
			// (get) Token: 0x060006B4 RID: 1716 RVA: 0x0001FE18 File Offset: 0x0001E018
			// (set) Token: 0x060006B5 RID: 1717 RVA: 0x0001FE4C File Offset: 0x0001E04C
			public unsafe Stream _stream_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImageAsset._ToValue_d__3.NativeFieldInfoPtr__stream_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImageAsset._ToValue_d__3.NativeFieldInfoPtr__stream_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001F2 RID: 498
			// (get) Token: 0x060006B6 RID: 1718 RVA: 0x0001FE74 File Offset: 0x0001E074
			// (set) Token: 0x060006B7 RID: 1719 RVA: 0x0001FEA8 File Offset: 0x0001E0A8
			public unsafe TaskAwaiter<Value> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImageAsset._ToValue_d__3.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<Value>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImageAsset._ToValue_d__3.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040004B7 RID: 1207
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040004B8 RID: 1208
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040004B9 RID: 1209
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ImageAsset_0;

			// Token: 0x040004BA RID: 1210
			private static readonly IntPtr NativeFieldInfoPtr_minUploadSize;

			// Token: 0x040004BB RID: 1211
			private static readonly IntPtr NativeFieldInfoPtr__stream_5__2;

			// Token: 0x040004BC RID: 1212
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040004BD RID: 1213
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040004BE RID: 1214
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
