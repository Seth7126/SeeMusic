using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace ForieroEngine.Collections.NonBlocking
{
	// Token: 0x020000B6 RID: 182
	public class NonBlockingQueue<T> : Object
	{
		// Token: 0x06000560 RID: 1376 RVA: 0x0001A480 File Offset: 0x00018680
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1116893, RefRangeEnd = 1116896, XrefRangeStart = 1116884, XrefRangeEnd = 1116893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NonBlockingQueue()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NonBlockingQueue<T>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NonBlockingQueue<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000561 RID: 1377 RVA: 0x0001A4CC File Offset: 0x000186CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1116896, XrefRangeEnd = 1116897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Method_Private_Boolean_byref_PointerT_T_PointerT_T_PointerT_T_PDM_0(ref NonBlockingQueue<T>.PointerT destination, NonBlockingQueue<T>.PointerT compared, NonBlockingQueue<T>.PointerT exchange)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(destination);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(compared));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(exchange));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NonBlockingQueue<T>.NativeMethodInfoPtr_Method_Private_Boolean_byref_PointerT_T_PointerT_T_PointerT_T_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000562 RID: 1378 RVA: 0x0001A570 File Offset: 0x00018770
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1116898, RefRangeEnd = 1116899, XrefRangeStart = 1116897, XrefRangeEnd = 1116898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Dequeue(ref T t)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(t);
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(NonBlockingQueue<T>.NativeMethodInfoPtr_Dequeue_Public_Boolean_byref_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				t = ((intPtr4 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr4, false, false));
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x0001A5FC File Offset: 0x000187FC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1116904, RefRangeEnd = 1116909, XrefRangeStart = 1116899, XrefRangeEnd = 1116904, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Enqueue(T t)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t2 = t;
					intPtr = ((t2 is string) ? IL2CPP.ManagedStringToIl2Cpp(t2 as string) : IL2CPP.Il2CppObjectBaseToPtr(t2 as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref t;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(NonBlockingQueue<T>.NativeMethodInfoPtr_Enqueue_Public_Void_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x06000564 RID: 1380 RVA: 0x0001A694 File Offset: 0x00018894
		// Note: this type is marked as 'beforefieldinit'.
		static NonBlockingQueue()
		{
			Il2CppClassPointerStore<NonBlockingQueue<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("ForieroEngine.dll", "ForieroEngine.Collections.NonBlocking", "NonBlockingQueue`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NonBlockingQueue<T>>.NativeClassPtr);
			NonBlockingQueue<T>.NativeFieldInfoPtr_Head = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NonBlockingQueue<T>>.NativeClassPtr, "Head");
			NonBlockingQueue<T>.NativeFieldInfoPtr_Tail = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NonBlockingQueue<T>>.NativeClassPtr, "Tail");
			NonBlockingQueue<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NonBlockingQueue<T>>.NativeClassPtr, 100663843);
			NonBlockingQueue<T>.NativeMethodInfoPtr_Method_Private_Boolean_byref_PointerT_T_PointerT_T_PointerT_T_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NonBlockingQueue<T>>.NativeClassPtr, 100663844);
			NonBlockingQueue<T>.NativeMethodInfoPtr_Dequeue_Public_Boolean_byref_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NonBlockingQueue<T>>.NativeClassPtr, 100663845);
			NonBlockingQueue<T>.NativeMethodInfoPtr_Enqueue_Public_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NonBlockingQueue<T>>.NativeClassPtr, 100663846);
		}

		// Token: 0x06000565 RID: 1381 RVA: 0x00004557 File Offset: 0x00002757
		public NonBlockingQueue(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x06000566 RID: 1382 RVA: 0x0001A778 File Offset: 0x00018978
		// (set) Token: 0x06000567 RID: 1383 RVA: 0x0001A7AA File Offset: 0x000189AA
		public NonBlockingQueue<T>.PointerT Head
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NonBlockingQueue<T>.NativeFieldInfoPtr_Head);
				return new NonBlockingQueue<T>.PointerT(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NonBlockingQueue<T>.PointerT>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NonBlockingQueue<T>.NativeFieldInfoPtr_Head), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NonBlockingQueue<T>.PointerT>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x06000568 RID: 1384 RVA: 0x0001A7E0 File Offset: 0x000189E0
		// (set) Token: 0x06000569 RID: 1385 RVA: 0x0001A812 File Offset: 0x00018A12
		public NonBlockingQueue<T>.PointerT Tail
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NonBlockingQueue<T>.NativeFieldInfoPtr_Tail);
				return new NonBlockingQueue<T>.PointerT(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NonBlockingQueue<T>.PointerT>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NonBlockingQueue<T>.NativeFieldInfoPtr_Tail), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NonBlockingQueue<T>.PointerT>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x040003A6 RID: 934
		private static readonly IntPtr NativeFieldInfoPtr_Head;

		// Token: 0x040003A7 RID: 935
		private static readonly IntPtr NativeFieldInfoPtr_Tail;

		// Token: 0x040003A8 RID: 936
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040003A9 RID: 937
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_byref_PointerT_T_PointerT_T_PointerT_T_PDM_0;

		// Token: 0x040003AA RID: 938
		private static readonly IntPtr NativeMethodInfoPtr_Dequeue_Public_Boolean_byref_T_0;

		// Token: 0x040003AB RID: 939
		private static readonly IntPtr NativeMethodInfoPtr_Enqueue_Public_Void_T_0;

		// Token: 0x020000B7 RID: 183
		public class NoteT : Object
		{
			// Token: 0x0600056A RID: 1386 RVA: 0x0001A848 File Offset: 0x00018A48
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NoteT()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NonBlockingQueue<T>.NoteT>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NonBlockingQueue<T>.NoteT.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600056B RID: 1387 RVA: 0x0001A894 File Offset: 0x00018A94
			// Note: this type is marked as 'beforefieldinit'.
			static NoteT()
			{
				Il2CppClassPointerStore<NonBlockingQueue<T>.NoteT>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NonBlockingQueue<T>>.NativeClassPtr, "NoteT"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NonBlockingQueue<T>.NoteT>.NativeClassPtr);
				NonBlockingQueue<T>.NoteT.NativeFieldInfoPtr_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NonBlockingQueue<T>.NoteT>.NativeClassPtr, "value");
				NonBlockingQueue<T>.NoteT.NativeFieldInfoPtr_next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NonBlockingQueue<T>.NoteT>.NativeClassPtr, "next");
				NonBlockingQueue<T>.NoteT.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NonBlockingQueue<T>.NoteT>.NativeClassPtr, 100663847);
			}

			// Token: 0x0600056C RID: 1388 RVA: 0x00004557 File Offset: 0x00002757
			public NoteT(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000160 RID: 352
			// (get) Token: 0x0600056D RID: 1389 RVA: 0x0001A938 File Offset: 0x00018B38
			// (set) Token: 0x0600056E RID: 1390 RVA: 0x0001A964 File Offset: 0x00018B64
			public unsafe T value
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NonBlockingQueue<T>.NoteT.NativeFieldInfoPtr_value);
					return IL2CPP.PointerToValueGeneric<T>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NonBlockingQueue<T>.NoteT.NativeFieldInfoPtr_value);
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

			// Token: 0x17000161 RID: 353
			// (get) Token: 0x0600056F RID: 1391 RVA: 0x0001AA20 File Offset: 0x00018C20
			// (set) Token: 0x06000570 RID: 1392 RVA: 0x0001AA52 File Offset: 0x00018C52
			public NonBlockingQueue<T>.PointerT next
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NonBlockingQueue<T>.NoteT.NativeFieldInfoPtr_next);
					return new NonBlockingQueue<T>.PointerT(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NonBlockingQueue<T>.PointerT>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NonBlockingQueue<T>.NoteT.NativeFieldInfoPtr_next), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NonBlockingQueue<T>.PointerT>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x040003AC RID: 940
			private static readonly IntPtr NativeFieldInfoPtr_value;

			// Token: 0x040003AD RID: 941
			private static readonly IntPtr NativeFieldInfoPtr_next;

			// Token: 0x040003AE RID: 942
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020000B8 RID: 184
		public sealed class PointerT : ValueType
		{
			// Token: 0x06000571 RID: 1393 RVA: 0x0001AA88 File Offset: 0x00018C88
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1116879, XrefRangeEnd = 1116880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PointerT(NonBlockingQueue<T>.PointerT p)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NonBlockingQueue<T>.PointerT>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(p));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NonBlockingQueue<T>.PointerT.NativeMethodInfoPtr__ctor_Public_Void_PointerT_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000572 RID: 1394 RVA: 0x0001AAF4 File Offset: 0x00018CF4
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1116881, RefRangeEnd = 1116884, XrefRangeStart = 1116880, XrefRangeEnd = 1116881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PointerT(NonBlockingQueue<T>.NoteT node, long c)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NonBlockingQueue<T>.PointerT>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NonBlockingQueue<T>.PointerT.NativeMethodInfoPtr__ctor_Public_Void_NoteT_T_Int64_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000573 RID: 1395 RVA: 0x0001AB70 File Offset: 0x00018D70
			// Note: this type is marked as 'beforefieldinit'.
			static PointerT()
			{
				Il2CppClassPointerStore<NonBlockingQueue<T>.PointerT>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NonBlockingQueue<T>>.NativeClassPtr, "PointerT"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NonBlockingQueue<T>.PointerT>.NativeClassPtr);
				NonBlockingQueue<T>.PointerT.NativeFieldInfoPtr_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NonBlockingQueue<T>.PointerT>.NativeClassPtr, "count");
				NonBlockingQueue<T>.PointerT.NativeFieldInfoPtr_ptr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NonBlockingQueue<T>.PointerT>.NativeClassPtr, "ptr");
				NonBlockingQueue<T>.PointerT.NativeMethodInfoPtr__ctor_Public_Void_PointerT_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NonBlockingQueue<T>.PointerT>.NativeClassPtr, 100663848);
				NonBlockingQueue<T>.PointerT.NativeMethodInfoPtr__ctor_Public_Void_NoteT_T_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NonBlockingQueue<T>.PointerT>.NativeClassPtr, 100663849);
			}

			// Token: 0x06000574 RID: 1396 RVA: 0x0000C60C File Offset: 0x0000A80C
			public PointerT(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000575 RID: 1397 RVA: 0x0001AC26 File Offset: 0x00018E26
			public PointerT()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NonBlockingQueue<T>.PointerT>.NativeClassPtr))
			{
			}

			// Token: 0x17000162 RID: 354
			// (get) Token: 0x06000576 RID: 1398 RVA: 0x0001AC38 File Offset: 0x00018E38
			// (set) Token: 0x06000577 RID: 1399 RVA: 0x0001AC60 File Offset: 0x00018E60
			public unsafe long count
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NonBlockingQueue<T>.PointerT.NativeFieldInfoPtr_count);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NonBlockingQueue<T>.PointerT.NativeFieldInfoPtr_count)) = value;
				}
			}

			// Token: 0x17000163 RID: 355
			// (get) Token: 0x06000578 RID: 1400 RVA: 0x0001AC84 File Offset: 0x00018E84
			// (set) Token: 0x06000579 RID: 1401 RVA: 0x0001ACB8 File Offset: 0x00018EB8
			public unsafe NonBlockingQueue<T>.NoteT ptr
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NonBlockingQueue<T>.PointerT.NativeFieldInfoPtr_ptr);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<NonBlockingQueue<T>.NoteT>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NonBlockingQueue<T>.PointerT.NativeFieldInfoPtr_ptr), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040003AF RID: 943
			private static readonly IntPtr NativeFieldInfoPtr_count;

			// Token: 0x040003B0 RID: 944
			private static readonly IntPtr NativeFieldInfoPtr_ptr;

			// Token: 0x040003B1 RID: 945
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_PointerT_T_0;

			// Token: 0x040003B2 RID: 946
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_NoteT_T_Int64_0;
		}
	}
}
