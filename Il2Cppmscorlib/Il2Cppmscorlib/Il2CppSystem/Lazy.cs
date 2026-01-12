using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Threading;

namespace Il2CppSystem
{
	// Token: 0x02000112 RID: 274
	[Serializable]
	public class Lazy<T> : Object
	{
		// Token: 0x06000E2E RID: 3630 RVA: 0x00054FE4 File Offset: 0x000531E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1233570, XrefRangeEnd = 1233582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T CreateViaDefaultConstructor()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lazy<T>.NativeMethodInfoPtr_CreateViaDefaultConstructor_Private_Static_T_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x06000E2F RID: 3631 RVA: 0x00055024 File Offset: 0x00053224
		[CallerCount(0)]
		public unsafe Lazy()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Lazy<T>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lazy<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E30 RID: 3632 RVA: 0x00055070 File Offset: 0x00053270
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1233582, RefRangeEnd = 1233585, XrefRangeStart = 1233582, XrefRangeEnd = 1233582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Lazy(Func<T> valueFactory)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Lazy<T>>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(valueFactory);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lazy<T>.NativeMethodInfoPtr__ctor_Public_Void_Func_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000E31 RID: 3633 RVA: 0x000550D4 File Offset: 0x000532D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1233585, XrefRangeEnd = 1233600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Lazy(Func<T> valueFactory, LazyThreadSafetyMode mode, bool useDefaultConstructor)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Lazy<T>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(valueFactory);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useDefaultConstructor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lazy<T>.NativeMethodInfoPtr__ctor_Private_Void_Func_1_T_LazyThreadSafetyMode_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E32 RID: 3634 RVA: 0x0005515C File Offset: 0x0005335C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1233600, XrefRangeEnd = 1233609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ViaConstructor()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lazy<T>.NativeMethodInfoPtr_ViaConstructor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E33 RID: 3635 RVA: 0x000551A0 File Offset: 0x000533A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1233609, XrefRangeEnd = 1233612, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ViaFactory(LazyThreadSafetyMode mode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref mode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lazy<T>.NativeMethodInfoPtr_ViaFactory_Private_Void_LazyThreadSafetyMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000E34 RID: 3636 RVA: 0x000551F4 File Offset: 0x000533F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1233612, XrefRangeEnd = 1233620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ExecutionAndPublication(LazyHelper executionAndPublication, bool useDefaultConstructor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(executionAndPublication);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useDefaultConstructor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lazy<T>.NativeMethodInfoPtr_ExecutionAndPublication_Private_Void_LazyHelper_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E35 RID: 3637 RVA: 0x00055260 File Offset: 0x00053460
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1233620, XrefRangeEnd = 1233629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PublicationOnly(LazyHelper publicationOnly, T possibleValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(publicationOnly);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(T).IsValueType)
			{
				T t = possibleValue;
				intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref possibleValue;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Lazy<T>.NativeMethodInfoPtr_PublicationOnly_Private_Void_LazyHelper_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x06000E36 RID: 3638 RVA: 0x00055310 File Offset: 0x00053510
		[CallerCount(0)]
		public unsafe void PublicationOnlyViaConstructor(LazyHelper initializer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(initializer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lazy<T>.NativeMethodInfoPtr_PublicationOnlyViaConstructor_Private_Void_LazyHelper_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000E37 RID: 3639 RVA: 0x0005536C File Offset: 0x0005356C
		[CallerCount(0)]
		public unsafe void PublicationOnlyViaFactory(LazyHelper initializer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(initializer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lazy<T>.NativeMethodInfoPtr_PublicationOnlyViaFactory_Private_Void_LazyHelper_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000E38 RID: 3640 RVA: 0x000553C8 File Offset: 0x000535C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1233629, XrefRangeEnd = 1233635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PublicationOnlyWaitForOtherThreadToPublish()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lazy<T>.NativeMethodInfoPtr_PublicationOnlyWaitForOtherThreadToPublish_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E39 RID: 3641 RVA: 0x0005540C File Offset: 0x0005360C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1233635, XrefRangeEnd = 1233644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T CreateValue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lazy<T>.NativeMethodInfoPtr_CreateValue_Private_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x06000E3A RID: 3642 RVA: 0x0005545C File Offset: 0x0005365C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1233644, XrefRangeEnd = 1233649, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Lazy<T>.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06000E3B RID: 3643 RVA: 0x000554B4 File Offset: 0x000536B4
		public unsafe bool IsValueCreated
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1233649, XrefRangeEnd = 1233650, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lazy<T>.NativeMethodInfoPtr_get_IsValueCreated_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06000E3C RID: 3644 RVA: 0x00055504 File Offset: 0x00053704
		public unsafe T Value
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1233651, RefRangeEnd = 1233652, XrefRangeStart = 1233650, XrefRangeEnd = 1233651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lazy<T>.NativeMethodInfoPtr_get_Value_Public_get_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x06000E3D RID: 3645 RVA: 0x00055554 File Offset: 0x00053754
		// Note: this type is marked as 'beforefieldinit'.
		static Lazy()
		{
			Il2CppClassPointerStore<Lazy<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "Lazy`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Lazy<T>>.NativeClassPtr);
			Lazy<T>.NativeFieldInfoPtr__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Lazy<T>>.NativeClassPtr, "_state");
			Lazy<T>.NativeFieldInfoPtr__factory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Lazy<T>>.NativeClassPtr, "_factory");
			Lazy<T>.NativeFieldInfoPtr__value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Lazy<T>>.NativeClassPtr, "_value");
			Lazy<T>.NativeMethodInfoPtr_CreateViaDefaultConstructor_Private_Static_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lazy<T>>.NativeClassPtr, 100665449);
			Lazy<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lazy<T>>.NativeClassPtr, 100665450);
			Lazy<T>.NativeMethodInfoPtr__ctor_Public_Void_Func_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lazy<T>>.NativeClassPtr, 100665451);
			Lazy<T>.NativeMethodInfoPtr__ctor_Private_Void_Func_1_T_LazyThreadSafetyMode_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lazy<T>>.NativeClassPtr, 100665452);
			Lazy<T>.NativeMethodInfoPtr_ViaConstructor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lazy<T>>.NativeClassPtr, 100665453);
			Lazy<T>.NativeMethodInfoPtr_ViaFactory_Private_Void_LazyThreadSafetyMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lazy<T>>.NativeClassPtr, 100665454);
			Lazy<T>.NativeMethodInfoPtr_ExecutionAndPublication_Private_Void_LazyHelper_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lazy<T>>.NativeClassPtr, 100665455);
			Lazy<T>.NativeMethodInfoPtr_PublicationOnly_Private_Void_LazyHelper_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lazy<T>>.NativeClassPtr, 100665456);
			Lazy<T>.NativeMethodInfoPtr_PublicationOnlyViaConstructor_Private_Void_LazyHelper_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lazy<T>>.NativeClassPtr, 100665457);
			Lazy<T>.NativeMethodInfoPtr_PublicationOnlyViaFactory_Private_Void_LazyHelper_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lazy<T>>.NativeClassPtr, 100665458);
			Lazy<T>.NativeMethodInfoPtr_PublicationOnlyWaitForOtherThreadToPublish_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lazy<T>>.NativeClassPtr, 100665459);
			Lazy<T>.NativeMethodInfoPtr_CreateValue_Private_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lazy<T>>.NativeClassPtr, 100665460);
			Lazy<T>.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lazy<T>>.NativeClassPtr, 100665461);
			Lazy<T>.NativeMethodInfoPtr_get_IsValueCreated_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lazy<T>>.NativeClassPtr, 100665462);
			Lazy<T>.NativeMethodInfoPtr_get_Value_Public_get_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lazy<T>>.NativeClassPtr, 100665463);
		}

		// Token: 0x06000E3E RID: 3646 RVA: 0x0000215C File Offset: 0x0000035C
		public Lazy(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06000E3F RID: 3647 RVA: 0x00055728 File Offset: 0x00053928
		// (set) Token: 0x06000E40 RID: 3648 RVA: 0x0005575C File Offset: 0x0005395C
		public unsafe LazyHelper _state
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lazy<T>.NativeFieldInfoPtr__state);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LazyHelper>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lazy<T>.NativeFieldInfoPtr__state), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06000E41 RID: 3649 RVA: 0x00055784 File Offset: 0x00053984
		// (set) Token: 0x06000E42 RID: 3650 RVA: 0x000557B8 File Offset: 0x000539B8
		public unsafe Func<T> _factory
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lazy<T>.NativeFieldInfoPtr__factory);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<T>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lazy<T>.NativeFieldInfoPtr__factory), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06000E43 RID: 3651 RVA: 0x000557E0 File Offset: 0x000539E0
		// (set) Token: 0x06000E44 RID: 3652 RVA: 0x0005580C File Offset: 0x00053A0C
		public unsafe T _value
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lazy<T>.NativeFieldInfoPtr__value);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, true, false);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lazy<T>.NativeFieldInfoPtr__value);
				Type typeFromHandle = typeof(T);
				if (!typeFromHandle.IsValueType)
				{
					if (!string.Equals(typeFromHandle.FullName, "System.String"))
					{
						IntPtr intPtr4;
						IntPtr intPtr3 = (intPtr4 = IL2CPP.Il2CppObjectBaseToPtr(value as Il2CppObjectBase));
						if (intPtr3 != 0)
						{
							intPtr4 = intPtr3;
							if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(intPtr3)))
							{
								IntPtr intPtr5 = intPtr3;
								cpblk(intPtr2, IL2CPP.il2cpp_object_unbox(intPtr3), IL2CPP.il2cpp_class_value_size(IL2CPP.il2cpp_object_get_class(intPtr5), (UIntPtr)0));
								return;
							}
						}
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, intPtr4);
					}
					else
					{
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, IL2CPP.ManagedStringToIl2Cpp(value as string));
					}
				}
				else
				{
					*intPtr2 = value;
				}
			}
		}

		// Token: 0x04000D38 RID: 3384
		private static readonly IntPtr NativeFieldInfoPtr__state;

		// Token: 0x04000D39 RID: 3385
		private static readonly IntPtr NativeFieldInfoPtr__factory;

		// Token: 0x04000D3A RID: 3386
		private static readonly IntPtr NativeFieldInfoPtr__value;

		// Token: 0x04000D3B RID: 3387
		private static readonly IntPtr NativeMethodInfoPtr_CreateViaDefaultConstructor_Private_Static_T_0;

		// Token: 0x04000D3C RID: 3388
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000D3D RID: 3389
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Func_1_T_0;

		// Token: 0x04000D3E RID: 3390
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Func_1_T_LazyThreadSafetyMode_Boolean_0;

		// Token: 0x04000D3F RID: 3391
		private static readonly IntPtr NativeMethodInfoPtr_ViaConstructor_Private_Void_0;

		// Token: 0x04000D40 RID: 3392
		private static readonly IntPtr NativeMethodInfoPtr_ViaFactory_Private_Void_LazyThreadSafetyMode_0;

		// Token: 0x04000D41 RID: 3393
		private static readonly IntPtr NativeMethodInfoPtr_ExecutionAndPublication_Private_Void_LazyHelper_Boolean_0;

		// Token: 0x04000D42 RID: 3394
		private static readonly IntPtr NativeMethodInfoPtr_PublicationOnly_Private_Void_LazyHelper_T_0;

		// Token: 0x04000D43 RID: 3395
		private static readonly IntPtr NativeMethodInfoPtr_PublicationOnlyViaConstructor_Private_Void_LazyHelper_0;

		// Token: 0x04000D44 RID: 3396
		private static readonly IntPtr NativeMethodInfoPtr_PublicationOnlyViaFactory_Private_Void_LazyHelper_0;

		// Token: 0x04000D45 RID: 3397
		private static readonly IntPtr NativeMethodInfoPtr_PublicationOnlyWaitForOtherThreadToPublish_Private_Void_0;

		// Token: 0x04000D46 RID: 3398
		private static readonly IntPtr NativeMethodInfoPtr_CreateValue_Private_T_0;

		// Token: 0x04000D47 RID: 3399
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000D48 RID: 3400
		private static readonly IntPtr NativeMethodInfoPtr_get_IsValueCreated_Public_get_Boolean_0;

		// Token: 0x04000D49 RID: 3401
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_get_T_0;
	}
}
