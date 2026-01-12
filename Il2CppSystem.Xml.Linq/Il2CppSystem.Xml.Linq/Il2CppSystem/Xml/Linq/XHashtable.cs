using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Linq
{
	// Token: 0x02000013 RID: 19
	public sealed class XHashtable<TValue> : Object
	{
		// Token: 0x06000102 RID: 258 RVA: 0x000074A8 File Offset: 0x000056A8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1154723, RefRangeEnd = 1154725, XrefRangeStart = 1154707, XrefRangeEnd = 1154723, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XHashtable(XHashtable<TValue>.ExtractKeyDelegate extractKey, int capacity)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XHashtable<TValue>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(extractKey);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref capacity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XHashtable<TValue>.NativeMethodInfoPtr__ctor_Public_Void_ExtractKeyDelegate_TValue_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00007520 File Offset: 0x00005720
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1154726, RefRangeEnd = 1154728, XrefRangeStart = 1154725, XrefRangeEnd = 1154726, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGetValue(string key, int index, int count, out TValue value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			IntPtr intPtr2;
			if (!typeof(TValue).IsValueType)
			{
				intPtr = 0;
				intPtr2 = &intPtr;
			}
			else
			{
				intPtr2 = ref value;
			}
			ptr2 = intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(XHashtable<TValue>.NativeMethodInfoPtr_TryGetValue_Public_Boolean_String_Int32_Int32_byref_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			if (!typeof(TValue).IsValueType)
			{
				IntPtr intPtr5 = intPtr;
				value = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<TValue>(intPtr5, false, false));
			}
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00007614 File Offset: 0x00005814
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1154733, RefRangeEnd = 1154735, XrefRangeStart = 1154728, XrefRangeEnd = 1154733, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TValue Add(TValue value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TValue).IsValueType)
				{
					TValue tvalue = value;
					intPtr = ((tvalue is string) ? IL2CPP.ManagedStringToIl2Cpp(tvalue as string) : IL2CPP.Il2CppObjectBaseToPtr(tvalue as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref value;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(XHashtable<TValue>.NativeMethodInfoPtr_Add_Public_TValue_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return IL2CPP.PointerToValueGeneric<TValue>(intPtr2, false, true);
			}
		}

		// Token: 0x06000105 RID: 261 RVA: 0x000076B8 File Offset: 0x000058B8
		// Note: this type is marked as 'beforefieldinit'.
		static XHashtable()
		{
			Il2CppClassPointerStore<XHashtable<TValue>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("System.Xml.Linq.dll", "System.Xml.Linq", "XHashtable`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValue>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XHashtable<TValue>>.NativeClassPtr);
			XHashtable<TValue>.NativeFieldInfoPtr__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XHashtable<TValue>>.NativeClassPtr, "_state");
			XHashtable<TValue>.NativeMethodInfoPtr__ctor_Public_Void_ExtractKeyDelegate_TValue_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XHashtable<TValue>>.NativeClassPtr, 100663437);
			XHashtable<TValue>.NativeMethodInfoPtr_TryGetValue_Public_Boolean_String_Int32_Int32_byref_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XHashtable<TValue>>.NativeClassPtr, 100663438);
			XHashtable<TValue>.NativeMethodInfoPtr_Add_Public_TValue_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XHashtable<TValue>>.NativeClassPtr, 100663439);
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00002198 File Offset: 0x00000398
		public XHashtable(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000107 RID: 263 RVA: 0x00007774 File Offset: 0x00005974
		// (set) Token: 0x06000108 RID: 264 RVA: 0x000077A8 File Offset: 0x000059A8
		public unsafe XHashtable<TValue>.XHashtableState _state
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XHashtable<TValue>.NativeFieldInfoPtr__state);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XHashtable<TValue>.XHashtableState>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XHashtable<TValue>.NativeFieldInfoPtr__state), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040000B8 RID: 184
		private static readonly IntPtr NativeFieldInfoPtr__state;

		// Token: 0x040000B9 RID: 185
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ExtractKeyDelegate_TValue_Int32_0;

		// Token: 0x040000BA RID: 186
		private static readonly IntPtr NativeMethodInfoPtr_TryGetValue_Public_Boolean_String_Int32_Int32_byref_TValue_0;

		// Token: 0x040000BB RID: 187
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_TValue_TValue_0;

		// Token: 0x02000014 RID: 20
		public sealed class ExtractKeyDelegate : MulticastDelegate
		{
			// Token: 0x06000109 RID: 265 RVA: 0x000077D0 File Offset: 0x000059D0
			[CallerCount(294)]
			[CachedScanResults(RefRangeStart = 571959, RefRangeEnd = 572253, XrefRangeStart = 571959, XrefRangeEnd = 572253, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ExtractKeyDelegate(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XHashtable<TValue>.ExtractKeyDelegate>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XHashtable<TValue>.ExtractKeyDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600010A RID: 266 RVA: 0x00007848 File Offset: 0x00005A48
			[CallerCount(0)]
			public unsafe string Invoke(TValue value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(TValue).IsValueType)
					{
						TValue tvalue = value;
						intPtr = ((tvalue is string) ? IL2CPP.ManagedStringToIl2Cpp(tvalue as string) : IL2CPP.Il2CppObjectBaseToPtr(tvalue as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref value;
					}
					ptr2 = intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(XHashtable<TValue>.ExtractKeyDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_String_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					return IL2CPP.Il2CppStringToManaged(intPtr2);
				}
			}

			// Token: 0x0600010B RID: 267 RVA: 0x000078E8 File Offset: 0x00005AE8
			// Note: this type is marked as 'beforefieldinit'.
			static ExtractKeyDelegate()
			{
				Il2CppClassPointerStore<XHashtable<TValue>.ExtractKeyDelegate>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XHashtable<TValue>>.NativeClassPtr, "ExtractKeyDelegate"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValue>.NativeClassPtr)) })).TypeHandle.value);
				XHashtable<TValue>.ExtractKeyDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XHashtable<TValue>.ExtractKeyDelegate>.NativeClassPtr, 100663440);
				XHashtable<TValue>.ExtractKeyDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_String_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XHashtable<TValue>.ExtractKeyDelegate>.NativeClassPtr, 100663441);
			}

			// Token: 0x0600010C RID: 268 RVA: 0x0000796C File Offset: 0x00005B6C
			public ExtractKeyDelegate(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600010D RID: 269 RVA: 0x00007975 File Offset: 0x00005B75
			public static implicit operator XHashtable<TValue>.ExtractKeyDelegate(Func<TValue, string> A_0)
			{
				return DelegateSupport.ConvertDelegate<XHashtable<TValue>.ExtractKeyDelegate>(A_0);
			}

			// Token: 0x0600010E RID: 270 RVA: 0x0000797D File Offset: 0x00005B7D
			public static XHashtable<TValue>.ExtractKeyDelegate operator +(XHashtable<TValue>.ExtractKeyDelegate A_0, XHashtable<TValue>.ExtractKeyDelegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<XHashtable<TValue>.ExtractKeyDelegate>();
			}

			// Token: 0x0600010F RID: 271 RVA: 0x0000798B File Offset: 0x00005B8B
			public static XHashtable<TValue>.ExtractKeyDelegate operator -(XHashtable<TValue>.ExtractKeyDelegate A_0, XHashtable<TValue>.ExtractKeyDelegate A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<XHashtable<TValue>.ExtractKeyDelegate>();
				}
				return delegate2;
			}

			// Token: 0x040000BC RID: 188
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x040000BD RID: 189
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_String_TValue_0;
		}

		// Token: 0x02000015 RID: 21
		public sealed class XHashtableState : Object
		{
			// Token: 0x06000110 RID: 272 RVA: 0x0000799C File Offset: 0x00005B9C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1154681, XrefRangeEnd = 1154690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe XHashtableState(XHashtable<TValue>.ExtractKeyDelegate extractKey, int capacity)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XHashtable<TValue>.XHashtableState>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(extractKey);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref capacity;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XHashtable<TValue>.XHashtableState.NativeMethodInfoPtr__ctor_Public_Void_ExtractKeyDelegate_TValue_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000111 RID: 273 RVA: 0x00007A14 File Offset: 0x00005C14
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1154690, XrefRangeEnd = 1154698, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe XHashtable<TValue>.XHashtableState Resize()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XHashtable<TValue>.XHashtableState.NativeMethodInfoPtr_Resize_Public_XHashtableState_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XHashtable<TValue>.XHashtableState>(intPtr3) : null;
			}

			// Token: 0x06000112 RID: 274 RVA: 0x00007A6C File Offset: 0x00005C6C
			[CallerCount(0)]
			public unsafe bool TryGetValue(string key, int index, int count, out TValue value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
				ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr;
				IntPtr intPtr2;
				if (!typeof(TValue).IsValueType)
				{
					intPtr = 0;
					intPtr2 = &intPtr;
				}
				else
				{
					intPtr2 = ref value;
				}
				ptr2 = intPtr2;
				IntPtr intPtr4;
				IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(XHashtable<TValue>.XHashtableState.NativeMethodInfoPtr_TryGetValue_Public_Boolean_String_Int32_Int32_byref_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
				Il2CppException.RaiseExceptionIfNecessary(intPtr4);
				if (!typeof(TValue).IsValueType)
				{
					IntPtr intPtr5 = intPtr;
					value = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<TValue>(intPtr5, false, false));
				}
				return *IL2CPP.il2cpp_object_unbox(intPtr3);
			}

			// Token: 0x06000113 RID: 275 RVA: 0x00007B60 File Offset: 0x00005D60
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1154698, XrefRangeEnd = 1154704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool TryAdd(TValue value, out TValue newValue)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(TValue).IsValueType)
					{
						TValue tvalue = value;
						intPtr = ((tvalue is string) ? IL2CPP.ManagedStringToIl2Cpp(tvalue as string) : IL2CPP.Il2CppObjectBaseToPtr(tvalue as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref value;
					}
					ptr2 = intPtr;
				}
				ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr2;
				IntPtr intPtr3;
				if (!typeof(TValue).IsValueType)
				{
					intPtr2 = 0;
					intPtr3 = &intPtr2;
				}
				else
				{
					intPtr3 = ref newValue;
				}
				ptr3 = intPtr3;
				IntPtr intPtr5;
				IntPtr intPtr4 = IL2CPP.il2cpp_runtime_invoke(XHashtable<TValue>.XHashtableState.NativeMethodInfoPtr_TryAdd_Public_Boolean_TValue_byref_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr5);
				Il2CppException.RaiseExceptionIfNecessary(intPtr5);
				if (!typeof(TValue).IsValueType)
				{
					IntPtr intPtr6 = intPtr2;
					newValue = ((intPtr6 == 0) ? null : IL2CPP.PointerToValueGeneric<TValue>(intPtr6, false, false));
				}
				return *IL2CPP.il2cpp_object_unbox(intPtr4);
			}

			// Token: 0x06000114 RID: 276 RVA: 0x00007C6C File Offset: 0x00005E6C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1154704, XrefRangeEnd = 1154706, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool FindEntry(int hashCode, string key, int index, int count, ref int entryIndex)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref hashCode;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(key);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &entryIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XHashtable<TValue>.XHashtableState.NativeMethodInfoPtr_FindEntry_Private_Boolean_Int32_String_Int32_Int32_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000115 RID: 277 RVA: 0x00007D20 File Offset: 0x00005F20
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1154706, XrefRangeEnd = 1154707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static int ComputeHashCode(string key, int index, int count)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XHashtable<TValue>.XHashtableState.NativeMethodInfoPtr_ComputeHashCode_Private_Static_Int32_String_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000116 RID: 278 RVA: 0x00007DA0 File Offset: 0x00005FA0
			// Note: this type is marked as 'beforefieldinit'.
			static XHashtableState()
			{
				Il2CppClassPointerStore<XHashtable<TValue>.XHashtableState>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XHashtable<TValue>>.NativeClassPtr, "XHashtableState"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValue>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XHashtable<TValue>.XHashtableState>.NativeClassPtr);
				XHashtable<TValue>.XHashtableState.NativeFieldInfoPtr__buckets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XHashtable<TValue>.XHashtableState>.NativeClassPtr, "_buckets");
				XHashtable<TValue>.XHashtableState.NativeFieldInfoPtr__entries = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XHashtable<TValue>.XHashtableState>.NativeClassPtr, "_entries");
				XHashtable<TValue>.XHashtableState.NativeFieldInfoPtr__numEntries = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XHashtable<TValue>.XHashtableState>.NativeClassPtr, "_numEntries");
				XHashtable<TValue>.XHashtableState.NativeFieldInfoPtr__extractKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XHashtable<TValue>.XHashtableState>.NativeClassPtr, "_extractKey");
				XHashtable<TValue>.XHashtableState.NativeMethodInfoPtr__ctor_Public_Void_ExtractKeyDelegate_TValue_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XHashtable<TValue>.XHashtableState>.NativeClassPtr, 100663442);
				XHashtable<TValue>.XHashtableState.NativeMethodInfoPtr_Resize_Public_XHashtableState_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XHashtable<TValue>.XHashtableState>.NativeClassPtr, 100663443);
				XHashtable<TValue>.XHashtableState.NativeMethodInfoPtr_TryGetValue_Public_Boolean_String_Int32_Int32_byref_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XHashtable<TValue>.XHashtableState>.NativeClassPtr, 100663444);
				XHashtable<TValue>.XHashtableState.NativeMethodInfoPtr_TryAdd_Public_Boolean_TValue_byref_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XHashtable<TValue>.XHashtableState>.NativeClassPtr, 100663445);
				XHashtable<TValue>.XHashtableState.NativeMethodInfoPtr_FindEntry_Private_Boolean_Int32_String_Int32_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XHashtable<TValue>.XHashtableState>.NativeClassPtr, 100663446);
				XHashtable<TValue>.XHashtableState.NativeMethodInfoPtr_ComputeHashCode_Private_Static_Int32_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XHashtable<TValue>.XHashtableState>.NativeClassPtr, 100663447);
			}

			// Token: 0x06000117 RID: 279 RVA: 0x00002198 File Offset: 0x00000398
			public XHashtableState(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700004B RID: 75
			// (get) Token: 0x06000118 RID: 280 RVA: 0x00007ED0 File Offset: 0x000060D0
			// (set) Token: 0x06000119 RID: 281 RVA: 0x00007F04 File Offset: 0x00006104
			public unsafe Il2CppStructArray<int> _buckets
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XHashtable<TValue>.XHashtableState.NativeFieldInfoPtr__buckets);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XHashtable<TValue>.XHashtableState.NativeFieldInfoPtr__buckets), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700004C RID: 76
			// (get) Token: 0x0600011A RID: 282 RVA: 0x00007F2C File Offset: 0x0000612C
			// (set) Token: 0x0600011B RID: 283 RVA: 0x00007F60 File Offset: 0x00006160
			public unsafe Il2CppReferenceArray<XHashtable<TValue>.XHashtableState.Entry> _entries
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XHashtable<TValue>.XHashtableState.NativeFieldInfoPtr__entries);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XHashtable<TValue>.XHashtableState.Entry>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XHashtable<TValue>.XHashtableState.NativeFieldInfoPtr__entries), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700004D RID: 77
			// (get) Token: 0x0600011C RID: 284 RVA: 0x00007F88 File Offset: 0x00006188
			// (set) Token: 0x0600011D RID: 285 RVA: 0x00007FB0 File Offset: 0x000061B0
			public unsafe int _numEntries
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XHashtable<TValue>.XHashtableState.NativeFieldInfoPtr__numEntries);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XHashtable<TValue>.XHashtableState.NativeFieldInfoPtr__numEntries)) = value;
				}
			}

			// Token: 0x1700004E RID: 78
			// (get) Token: 0x0600011E RID: 286 RVA: 0x00007FD4 File Offset: 0x000061D4
			// (set) Token: 0x0600011F RID: 287 RVA: 0x00008008 File Offset: 0x00006208
			public unsafe XHashtable<TValue>.ExtractKeyDelegate _extractKey
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XHashtable<TValue>.XHashtableState.NativeFieldInfoPtr__extractKey);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XHashtable<TValue>.ExtractKeyDelegate>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XHashtable<TValue>.XHashtableState.NativeFieldInfoPtr__extractKey), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040000BE RID: 190
			private static readonly IntPtr NativeFieldInfoPtr__buckets;

			// Token: 0x040000BF RID: 191
			private static readonly IntPtr NativeFieldInfoPtr__entries;

			// Token: 0x040000C0 RID: 192
			private static readonly IntPtr NativeFieldInfoPtr__numEntries;

			// Token: 0x040000C1 RID: 193
			private static readonly IntPtr NativeFieldInfoPtr__extractKey;

			// Token: 0x040000C2 RID: 194
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ExtractKeyDelegate_TValue_Int32_0;

			// Token: 0x040000C3 RID: 195
			private static readonly IntPtr NativeMethodInfoPtr_Resize_Public_XHashtableState_TValue_0;

			// Token: 0x040000C4 RID: 196
			private static readonly IntPtr NativeMethodInfoPtr_TryGetValue_Public_Boolean_String_Int32_Int32_byref_TValue_0;

			// Token: 0x040000C5 RID: 197
			private static readonly IntPtr NativeMethodInfoPtr_TryAdd_Public_Boolean_TValue_byref_TValue_0;

			// Token: 0x040000C6 RID: 198
			private static readonly IntPtr NativeMethodInfoPtr_FindEntry_Private_Boolean_Int32_String_Int32_Int32_byref_Int32_0;

			// Token: 0x040000C7 RID: 199
			private static readonly IntPtr NativeMethodInfoPtr_ComputeHashCode_Private_Static_Int32_String_Int32_Int32_0;

			// Token: 0x02000016 RID: 22
			public sealed class Entry : ValueType
			{
				// Token: 0x06000120 RID: 288 RVA: 0x00008030 File Offset: 0x00006230
				// Note: this type is marked as 'beforefieldinit'.
				static Entry()
				{
					Il2CppClassPointerStore<XHashtable<TValue>.XHashtableState.Entry>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XHashtable<TValue>.XHashtableState>.NativeClassPtr, "Entry"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValue>.NativeClassPtr)) })).TypeHandle.value);
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XHashtable<TValue>.XHashtableState.Entry>.NativeClassPtr);
					XHashtable<TValue>.XHashtableState.Entry.NativeFieldInfoPtr_Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XHashtable<TValue>.XHashtableState.Entry>.NativeClassPtr, "Value");
					XHashtable<TValue>.XHashtableState.Entry.NativeFieldInfoPtr_HashCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XHashtable<TValue>.XHashtableState.Entry>.NativeClassPtr, "HashCode");
					XHashtable<TValue>.XHashtableState.Entry.NativeFieldInfoPtr_Next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XHashtable<TValue>.XHashtableState.Entry>.NativeClassPtr, "Next");
				}

				// Token: 0x06000121 RID: 289 RVA: 0x000080D2 File Offset: 0x000062D2
				public Entry(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x06000122 RID: 290 RVA: 0x000080DB File Offset: 0x000062DB
				public Entry()
					: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XHashtable<TValue>.XHashtableState.Entry>.NativeClassPtr))
				{
				}

				// Token: 0x1700004F RID: 79
				// (get) Token: 0x06000123 RID: 291 RVA: 0x000080F0 File Offset: 0x000062F0
				// (set) Token: 0x06000124 RID: 292 RVA: 0x0000811C File Offset: 0x0000631C
				public unsafe TValue Value
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XHashtable<TValue>.XHashtableState.Entry.NativeFieldInfoPtr_Value);
						return IL2CPP.PointerToValueGeneric<TValue>(intPtr, true, false);
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XHashtable<TValue>.XHashtableState.Entry.NativeFieldInfoPtr_Value);
						Type typeFromHandle = typeof(TValue);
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

				// Token: 0x17000050 RID: 80
				// (get) Token: 0x06000125 RID: 293 RVA: 0x000081D8 File Offset: 0x000063D8
				// (set) Token: 0x06000126 RID: 294 RVA: 0x00008200 File Offset: 0x00006400
				public unsafe int HashCode
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XHashtable<TValue>.XHashtableState.Entry.NativeFieldInfoPtr_HashCode);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XHashtable<TValue>.XHashtableState.Entry.NativeFieldInfoPtr_HashCode)) = value;
					}
				}

				// Token: 0x17000051 RID: 81
				// (get) Token: 0x06000127 RID: 295 RVA: 0x00008224 File Offset: 0x00006424
				// (set) Token: 0x06000128 RID: 296 RVA: 0x0000824C File Offset: 0x0000644C
				public unsafe int Next
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XHashtable<TValue>.XHashtableState.Entry.NativeFieldInfoPtr_Next);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XHashtable<TValue>.XHashtableState.Entry.NativeFieldInfoPtr_Next)) = value;
					}
				}

				// Token: 0x040000C8 RID: 200
				private static readonly IntPtr NativeFieldInfoPtr_Value;

				// Token: 0x040000C9 RID: 201
				private static readonly IntPtr NativeFieldInfoPtr_HashCode;

				// Token: 0x040000CA RID: 202
				private static readonly IntPtr NativeFieldInfoPtr_Next;
			}
		}
	}
}
