using System;
using Function.Types;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;
using Il2CppSystem.Reflection;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading.Tasks;

namespace VideoKit.Assets
{
	// Token: 0x02000096 RID: 150
	public sealed class TextAsset : MediaAsset
	{
		// Token: 0x06000714 RID: 1812 RVA: 0x000217E0 File Offset: 0x0001F9E0
		[CallerCount(0)]
		public unsafe Task<Nullable<T>> To<T>() where T : new()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextAsset.MethodInfoStoreGeneric_To_Public_Task_1_Nullable_1_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Nullable<T>>>(intPtr3) : null;
		}

		// Token: 0x06000715 RID: 1813 RVA: 0x00021838 File Offset: 0x0001FA38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114101, XrefRangeEnd = 1114115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Task<Value> ToValue(int minUploadSize = 4096)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref minUploadSize;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextAsset.NativeMethodInfoPtr_ToValue_Public_Virtual_Task_1_Value_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Value>>(intPtr3) : null;
			}
		}

		// Token: 0x06000716 RID: 1814 RVA: 0x000218A0 File Offset: 0x0001FAA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114115, XrefRangeEnd = 1114122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Task<string> Share(string message = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextAsset.NativeMethodInfoPtr_Share_Public_Virtual_Task_1_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<string>>(intPtr3) : null;
			}
		}

		// Token: 0x06000717 RID: 1815 RVA: 0x00021910 File Offset: 0x0001FB10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114122, XrefRangeEnd = 1114129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Task<bool> SaveToCameraRoll(string album = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(album);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextAsset.NativeMethodInfoPtr_SaveToCameraRoll_Public_Virtual_Task_1_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<bool>>(intPtr3) : null;
			}
		}

		// Token: 0x06000718 RID: 1816 RVA: 0x00021980 File Offset: 0x0001FB80
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 52561, RefRangeEnd = 52573, XrefRangeStart = 52561, XrefRangeEnd = 52573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextAsset(string text)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextAsset>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextAsset.NativeMethodInfoPtr__ctor_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000719 RID: 1817 RVA: 0x000219E4 File Offset: 0x0001FBE4
		[CallerCount(42)]
		[CachedScanResults(RefRangeStart = 524847, RefRangeEnd = 524889, XrefRangeStart = 524847, XrefRangeEnd = 524889, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator string(TextAsset asset)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asset);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextAsset.NativeMethodInfoPtr_op_Implicit_Public_Static_String_TextAsset_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600071A RID: 1818 RVA: 0x00021A38 File Offset: 0x0001FC38
		// Note: this type is marked as 'beforefieldinit'.
		static TextAsset()
		{
			Il2CppClassPointerStore<TextAsset>.NativeClassPtr = IL2CPP.GetIl2CppClass("VideoKit.Runtime.dll", "VideoKit.Assets", "TextAsset");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextAsset>.NativeClassPtr);
			TextAsset.NativeFieldInfoPtr_text = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextAsset>.NativeClassPtr, "text");
			TextAsset.NativeMethodInfoPtr_To_Public_Task_1_Nullable_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextAsset>.NativeClassPtr, 100663969);
			TextAsset.NativeMethodInfoPtr_ToValue_Public_Virtual_Task_1_Value_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextAsset>.NativeClassPtr, 100663970);
			TextAsset.NativeMethodInfoPtr_Share_Public_Virtual_Task_1_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextAsset>.NativeClassPtr, 100663971);
			TextAsset.NativeMethodInfoPtr_SaveToCameraRoll_Public_Virtual_Task_1_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextAsset>.NativeClassPtr, 100663972);
			TextAsset.NativeMethodInfoPtr__ctor_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextAsset>.NativeClassPtr, 100663973);
			TextAsset.NativeMethodInfoPtr_op_Implicit_Public_Static_String_TextAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextAsset>.NativeClassPtr, 100663974);
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x0001EDFC File Offset: 0x0001CFFC
		public TextAsset(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x0600071C RID: 1820 RVA: 0x00021AF4 File Offset: 0x0001FCF4
		// (set) Token: 0x0600071D RID: 1821 RVA: 0x00021B1D File Offset: 0x0001FD1D
		public unsafe string text
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextAsset.NativeFieldInfoPtr_text);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextAsset.NativeFieldInfoPtr_text), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040004F5 RID: 1269
		private static readonly IntPtr NativeFieldInfoPtr_text;

		// Token: 0x040004F6 RID: 1270
		private static readonly IntPtr NativeMethodInfoPtr_To_Public_Task_1_Nullable_1_T_0;

		// Token: 0x040004F7 RID: 1271
		private static readonly IntPtr NativeMethodInfoPtr_ToValue_Public_Virtual_Task_1_Value_Int32_0;

		// Token: 0x040004F8 RID: 1272
		private static readonly IntPtr NativeMethodInfoPtr_Share_Public_Virtual_Task_1_String_String_0;

		// Token: 0x040004F9 RID: 1273
		private static readonly IntPtr NativeMethodInfoPtr_SaveToCameraRoll_Public_Virtual_Task_1_Boolean_String_0;

		// Token: 0x040004FA RID: 1274
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_0;

		// Token: 0x040004FB RID: 1275
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_String_TextAsset_0;

		// Token: 0x02000097 RID: 151
		[ObfuscatedName("VideoKit.Assets.TextAsset/<To>d__1`1")]
		public sealed class _To_d__1<T> : ValueType where T : new()
		{
			// Token: 0x0600071E RID: 1822 RVA: 0x00021B44 File Offset: 0x0001FD44
			[CallerCount(0)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextAsset._To_d__1<T>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600071F RID: 1823 RVA: 0x00021B8C File Offset: 0x0001FD8C
			[CallerCount(0)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextAsset._To_d__1<T>.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000720 RID: 1824 RVA: 0x00021BEC File Offset: 0x0001FDEC
			// Note: this type is marked as 'beforefieldinit'.
			static _To_d__1()
			{
				Il2CppClassPointerStore<TextAsset._To_d__1<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TextAsset>.NativeClassPtr, "<To>d__1`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextAsset._To_d__1<T>>.NativeClassPtr);
				TextAsset._To_d__1<T>.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextAsset._To_d__1<T>>.NativeClassPtr, "<>1__state");
				TextAsset._To_d__1<T>.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextAsset._To_d__1<T>>.NativeClassPtr, "<>t__builder");
				TextAsset._To_d__1<T>.NativeFieldInfoPtr_field_Public_TextAsset_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextAsset._To_d__1<T>>.NativeClassPtr, "<>4__this");
				TextAsset._To_d__1<T>.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextAsset._To_d__1<T>>.NativeClassPtr, "<>u__1");
				TextAsset._To_d__1<T>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextAsset._To_d__1<T>>.NativeClassPtr, 100663975);
				TextAsset._To_d__1<T>.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextAsset._To_d__1<T>>.NativeClassPtr, 100663976);
			}

			// Token: 0x06000721 RID: 1825 RVA: 0x000033EF File Offset: 0x000015EF
			public _To_d__1(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000722 RID: 1826 RVA: 0x00021CCA File Offset: 0x0001FECA
			public _To_d__1()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextAsset._To_d__1<T>>.NativeClassPtr))
			{
			}

			// Token: 0x17000208 RID: 520
			// (get) Token: 0x06000723 RID: 1827 RVA: 0x00021CDC File Offset: 0x0001FEDC
			// (set) Token: 0x06000724 RID: 1828 RVA: 0x00021D04 File Offset: 0x0001FF04
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextAsset._To_d__1<T>.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextAsset._To_d__1<T>.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000209 RID: 521
			// (get) Token: 0x06000725 RID: 1829 RVA: 0x00021D28 File Offset: 0x0001FF28
			// (set) Token: 0x06000726 RID: 1830 RVA: 0x00021D5C File Offset: 0x0001FF5C
			public unsafe AsyncTaskMethodBuilder<Nullable<T>> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextAsset._To_d__1<T>.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<Nullable<T>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextAsset._To_d__1<T>.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700020A RID: 522
			// (get) Token: 0x06000727 RID: 1831 RVA: 0x00021D84 File Offset: 0x0001FF84
			// (set) Token: 0x06000728 RID: 1832 RVA: 0x00021DB8 File Offset: 0x0001FFB8
			public unsafe TextAsset field_Public_TextAsset_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextAsset._To_d__1<T>.NativeFieldInfoPtr_field_Public_TextAsset_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextAsset>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextAsset._To_d__1<T>.NativeFieldInfoPtr_field_Public_TextAsset_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700020B RID: 523
			// (get) Token: 0x06000729 RID: 1833 RVA: 0x00021DE0 File Offset: 0x0001FFE0
			// (set) Token: 0x0600072A RID: 1834 RVA: 0x00021E14 File Offset: 0x00020014
			public unsafe TaskAwaiter<Prediction> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextAsset._To_d__1<T>.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<Prediction>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextAsset._To_d__1<T>.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040004FC RID: 1276
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040004FD RID: 1277
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040004FE RID: 1278
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_TextAsset_0;

			// Token: 0x040004FF RID: 1279
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04000500 RID: 1280
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000501 RID: 1281
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000098 RID: 152
		[ObfuscatedName("VideoKit.Assets.TextAsset/<ToValue>d__2")]
		public sealed class _ToValue_d__2 : ValueType
		{
			// Token: 0x0600072B RID: 1835 RVA: 0x00021E3C File Offset: 0x0002003C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114059, XrefRangeEnd = 1114095, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextAsset._ToValue_d__2.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600072C RID: 1836 RVA: 0x00021E84 File Offset: 0x00020084
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114095, XrefRangeEnd = 1114101, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextAsset._ToValue_d__2.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600072D RID: 1837 RVA: 0x00021EE4 File Offset: 0x000200E4
			// Note: this type is marked as 'beforefieldinit'.
			static _ToValue_d__2()
			{
				Il2CppClassPointerStore<TextAsset._ToValue_d__2>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TextAsset>.NativeClassPtr, "<ToValue>d__2");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextAsset._ToValue_d__2>.NativeClassPtr);
				TextAsset._ToValue_d__2.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextAsset._ToValue_d__2>.NativeClassPtr, "<>1__state");
				TextAsset._ToValue_d__2.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextAsset._ToValue_d__2>.NativeClassPtr, "<>t__builder");
				TextAsset._ToValue_d__2.NativeFieldInfoPtr_field_Public_TextAsset_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextAsset._ToValue_d__2>.NativeClassPtr, "<>4__this");
				TextAsset._ToValue_d__2.NativeFieldInfoPtr_minUploadSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextAsset._ToValue_d__2>.NativeClassPtr, "minUploadSize");
				TextAsset._ToValue_d__2.NativeFieldInfoPtr__stream_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextAsset._ToValue_d__2>.NativeClassPtr, "<stream>5__2");
				TextAsset._ToValue_d__2.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextAsset._ToValue_d__2>.NativeClassPtr, "<>u__1");
				TextAsset._ToValue_d__2.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextAsset._ToValue_d__2>.NativeClassPtr, 100663977);
				TextAsset._ToValue_d__2.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextAsset._ToValue_d__2>.NativeClassPtr, 100663978);
			}

			// Token: 0x0600072E RID: 1838 RVA: 0x000033EF File Offset: 0x000015EF
			public _ToValue_d__2(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600072F RID: 1839 RVA: 0x00021FAF File Offset: 0x000201AF
			public _ToValue_d__2()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextAsset._ToValue_d__2>.NativeClassPtr))
			{
			}

			// Token: 0x1700020C RID: 524
			// (get) Token: 0x06000730 RID: 1840 RVA: 0x00021FC4 File Offset: 0x000201C4
			// (set) Token: 0x06000731 RID: 1841 RVA: 0x00021FEC File Offset: 0x000201EC
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextAsset._ToValue_d__2.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextAsset._ToValue_d__2.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x1700020D RID: 525
			// (get) Token: 0x06000732 RID: 1842 RVA: 0x00022010 File Offset: 0x00020210
			// (set) Token: 0x06000733 RID: 1843 RVA: 0x00022044 File Offset: 0x00020244
			public unsafe AsyncTaskMethodBuilder<Value> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextAsset._ToValue_d__2.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<Value>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextAsset._ToValue_d__2.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700020E RID: 526
			// (get) Token: 0x06000734 RID: 1844 RVA: 0x0002206C File Offset: 0x0002026C
			// (set) Token: 0x06000735 RID: 1845 RVA: 0x000220A0 File Offset: 0x000202A0
			public unsafe TextAsset field_Public_TextAsset_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextAsset._ToValue_d__2.NativeFieldInfoPtr_field_Public_TextAsset_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextAsset>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextAsset._ToValue_d__2.NativeFieldInfoPtr_field_Public_TextAsset_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700020F RID: 527
			// (get) Token: 0x06000736 RID: 1846 RVA: 0x000220C8 File Offset: 0x000202C8
			// (set) Token: 0x06000737 RID: 1847 RVA: 0x000220F0 File Offset: 0x000202F0
			public unsafe int minUploadSize
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextAsset._ToValue_d__2.NativeFieldInfoPtr_minUploadSize);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextAsset._ToValue_d__2.NativeFieldInfoPtr_minUploadSize)) = value;
				}
			}

			// Token: 0x17000210 RID: 528
			// (get) Token: 0x06000738 RID: 1848 RVA: 0x00022114 File Offset: 0x00020314
			// (set) Token: 0x06000739 RID: 1849 RVA: 0x00022148 File Offset: 0x00020348
			public unsafe MemoryStream _stream_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextAsset._ToValue_d__2.NativeFieldInfoPtr__stream_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MemoryStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextAsset._ToValue_d__2.NativeFieldInfoPtr__stream_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000211 RID: 529
			// (get) Token: 0x0600073A RID: 1850 RVA: 0x00022170 File Offset: 0x00020370
			// (set) Token: 0x0600073B RID: 1851 RVA: 0x000221A4 File Offset: 0x000203A4
			public unsafe TaskAwaiter<Value> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextAsset._ToValue_d__2.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<Value>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextAsset._ToValue_d__2.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000502 RID: 1282
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04000503 RID: 1283
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04000504 RID: 1284
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_TextAsset_0;

			// Token: 0x04000505 RID: 1285
			private static readonly IntPtr NativeFieldInfoPtr_minUploadSize;

			// Token: 0x04000506 RID: 1286
			private static readonly IntPtr NativeFieldInfoPtr__stream_5__2;

			// Token: 0x04000507 RID: 1287
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04000508 RID: 1288
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000509 RID: 1289
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000099 RID: 153
		private sealed class MethodInfoStoreGeneric_To_Public_Task_1_Nullable_1_T_0<T>
		{
			// Token: 0x0400050A RID: 1290
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(TextAsset.NativeMethodInfoPtr_To_Public_Task_1_Nullable_1_T_0, Il2CppClassPointerStore<TextAsset>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
