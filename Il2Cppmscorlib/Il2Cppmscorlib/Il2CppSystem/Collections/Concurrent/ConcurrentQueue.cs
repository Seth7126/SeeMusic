using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Collections.Concurrent
{
	// Token: 0x020006EE RID: 1774
	[Serializable]
	public class ConcurrentQueue<T> : Object
	{
		// Token: 0x060056D0 RID: 22224 RVA: 0x001D4B1C File Offset: 0x001D2D1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358950, XrefRangeEnd = 1358963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ConcurrentQueue()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ConcurrentQueue<T>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentQueue<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060056D1 RID: 22225 RVA: 0x001D4B68 File Offset: 0x001D2D68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358963, XrefRangeEnd = 1358967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void System_Collections_ICollection_CopyTo(Array array, int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentQueue<T>.NativeMethodInfoPtr_System_Collections_ICollection_CopyTo_Private_Virtual_Final_New_Void_Array_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001604 RID: 5636
		// (get) Token: 0x060056D2 RID: 22226 RVA: 0x001D4BD4 File Offset: 0x001D2DD4
		public unsafe virtual bool System.Collections.ICollection.IsSynchronized
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentQueue<T>.NativeMethodInfoPtr_System_Collections_ICollection_get_IsSynchronized_Private_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001605 RID: 5637
		// (get) Token: 0x060056D3 RID: 22227 RVA: 0x001D4C24 File Offset: 0x001D2E24
		public unsafe virtual Object System.Collections.ICollection.SyncRoot
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358967, XrefRangeEnd = 1358974, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentQueue<T>.NativeMethodInfoPtr_System_Collections_ICollection_get_SyncRoot_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060056D4 RID: 22228 RVA: 0x001D4C7C File Offset: 0x001D2E7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358974, XrefRangeEnd = 1358995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator System_Collections_IEnumerable_GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentQueue<T>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x17001606 RID: 5638
		// (get) Token: 0x060056D5 RID: 22229 RVA: 0x001D4CD4 File Offset: 0x001D2ED4
		public unsafe bool IsEmpty
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentQueue<T>.NativeMethodInfoPtr_get_IsEmpty_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060056D6 RID: 22230 RVA: 0x001D4D24 File Offset: 0x001D2F24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358995, XrefRangeEnd = 1359013, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Il2CppArrayBase<T> ToArray()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentQueue<T>.NativeMethodInfoPtr_ToArray_Public_Virtual_Final_New_Il2CppArrayBase_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(intPtr);
		}

		// Token: 0x17001607 RID: 5639
		// (get) Token: 0x060056D7 RID: 22231 RVA: 0x001D4D70 File Offset: 0x001D2F70
		public unsafe virtual int Count
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1359013, XrefRangeEnd = 1359026, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentQueue<T>.NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060056D8 RID: 22232 RVA: 0x001D4DC0 File Offset: 0x001D2FC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1359026, XrefRangeEnd = 1359030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetCount(ConcurrentQueue<T>.Segment s, int head, int tail)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref head;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tail;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentQueue<T>.NativeMethodInfoPtr_GetCount_Private_Static_Int32_Segment_T_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060056D9 RID: 22233 RVA: 0x001D4E40 File Offset: 0x001D3040
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1359030, XrefRangeEnd = 1359039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long GetCount(ConcurrentQueue<T>.Segment head, int headHead, ConcurrentQueue<T>.Segment tail, int tailTail)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(head);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref headHead;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tail);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tailTail;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentQueue<T>.NativeMethodInfoPtr_GetCount_Private_Static_Int64_Segment_T_Int32_Segment_T_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060056DA RID: 22234 RVA: 0x001D4ED8 File Offset: 0x001D30D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1359039, XrefRangeEnd = 1359054, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void CopyTo(Il2CppArrayBase<T> array, int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentQueue<T>.NativeMethodInfoPtr_CopyTo_Public_Virtual_Final_New_Void_Il2CppArrayBase_1_T_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060056DB RID: 22235 RVA: 0x001D4F44 File Offset: 0x001D3144
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1359054, RefRangeEnd = 1359055, XrefRangeStart = 1359054, XrefRangeEnd = 1359054, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator<T> GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentQueue<T>.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<T>>(intPtr3) : null;
		}

		// Token: 0x060056DC RID: 22236 RVA: 0x001D4F9C File Offset: 0x001D319C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1359055, XrefRangeEnd = 1359066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SnapForObservation(out ConcurrentQueue<T>.Segment head, out int headHead, out ConcurrentQueue<T>.Segment tail, out int tailTail)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = 0;
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &headHead;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &tailTail;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(ConcurrentQueue<T>.NativeMethodInfoPtr_SnapForObservation_Private_Void_byref_Segment_T_byref_Int32_byref_Segment_T_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			head = ((intPtr5 == 0) ? null : new ConcurrentQueue.Segment(intPtr5));
			IntPtr intPtr6 = intPtr2;
			tail = ((intPtr6 == 0) ? null : new ConcurrentQueue.Segment(intPtr6));
		}

		// Token: 0x060056DD RID: 22237 RVA: 0x001D5064 File Offset: 0x001D3264
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1359066, XrefRangeEnd = 1359072, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T GetItemWhenAvailable(ConcurrentQueue<T>.Segment segment, int i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(segment);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentQueue<T>.NativeMethodInfoPtr_GetItemWhenAvailable_Private_T_Segment_T_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x060056DE RID: 22238 RVA: 0x001D50DC File Offset: 0x001D32DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1359072, XrefRangeEnd = 1359077, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator<T> Enumerate(ConcurrentQueue<T>.Segment head, int headHead, ConcurrentQueue<T>.Segment tail, int tailTail)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(head);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref headHead;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tail);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tailTail;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentQueue<T>.NativeMethodInfoPtr_Enumerate_Private_IEnumerator_1_T_Segment_T_Int32_Segment_T_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<T>>(intPtr3) : null;
		}

		// Token: 0x060056DF RID: 22239 RVA: 0x001D5188 File Offset: 0x001D3388
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1359077, XrefRangeEnd = 1359078, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Enqueue(T item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = item;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref item;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ConcurrentQueue<T>.NativeMethodInfoPtr_Enqueue_Public_Void_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x060056E0 RID: 22240 RVA: 0x001D5220 File Offset: 0x001D3420
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1359078, XrefRangeEnd = 1359094, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnqueueSlow(T item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = item;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref item;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ConcurrentQueue<T>.NativeMethodInfoPtr_EnqueueSlow_Private_Void_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x060056E1 RID: 22241 RVA: 0x001D52B8 File Offset: 0x001D34B8
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1359095, RefRangeEnd = 1359100, XrefRangeStart = 1359094, XrefRangeEnd = 1359095, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryDequeue(out T result)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				IntPtr intPtr2;
				if (!typeof(T).IsValueType)
				{
					intPtr = 0;
					intPtr2 = &intPtr;
				}
				else
				{
					intPtr2 = ref result;
				}
				ptr2 = intPtr2;
				IntPtr intPtr4;
				IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(ConcurrentQueue<T>.NativeMethodInfoPtr_TryDequeue_Public_Boolean_byref_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
				Il2CppException.RaiseExceptionIfNecessary(intPtr4);
				if (!typeof(T).IsValueType)
				{
					IntPtr intPtr5 = intPtr;
					result = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr5, false, false));
				}
				return *IL2CPP.il2cpp_object_unbox(intPtr3);
			}
		}

		// Token: 0x060056E2 RID: 22242 RVA: 0x001D536C File Offset: 0x001D356C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1359100, XrefRangeEnd = 1359107, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryDequeueSlow(out T item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				IntPtr intPtr2;
				if (!typeof(T).IsValueType)
				{
					intPtr = 0;
					intPtr2 = &intPtr;
				}
				else
				{
					intPtr2 = ref item;
				}
				ptr2 = intPtr2;
				IntPtr intPtr4;
				IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(ConcurrentQueue<T>.NativeMethodInfoPtr_TryDequeueSlow_Private_Boolean_byref_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
				Il2CppException.RaiseExceptionIfNecessary(intPtr4);
				if (!typeof(T).IsValueType)
				{
					IntPtr intPtr5 = intPtr;
					item = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr5, false, false));
				}
				return *IL2CPP.il2cpp_object_unbox(intPtr3);
			}
		}

		// Token: 0x060056E3 RID: 22243 RVA: 0x001D5420 File Offset: 0x001D3620
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1359107, XrefRangeEnd = 1359110, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryPeek(out T result, bool resultUsed)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr2;
				if (!typeof(T).IsValueType)
				{
					intPtr = 0;
					intPtr2 = &intPtr;
				}
				else
				{
					intPtr2 = ref result;
				}
				ptr2 = intPtr2;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref resultUsed;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(ConcurrentQueue<T>.NativeMethodInfoPtr_TryPeek_Private_Boolean_byref_T_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			if (!typeof(T).IsValueType)
			{
				IntPtr intPtr5 = intPtr;
				result = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr5, false, false));
			}
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x060056E4 RID: 22244 RVA: 0x001D54E8 File Offset: 0x001D36E8
		// Note: this type is marked as 'beforefieldinit'.
		static ConcurrentQueue()
		{
			Il2CppClassPointerStore<ConcurrentQueue<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Collections.Concurrent", "ConcurrentQueue`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ConcurrentQueue<T>>.NativeClassPtr);
			ConcurrentQueue<T>.NativeFieldInfoPtr__crossSegmentLock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConcurrentQueue<T>>.NativeClassPtr, "_crossSegmentLock");
			ConcurrentQueue<T>.NativeFieldInfoPtr__tail = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConcurrentQueue<T>>.NativeClassPtr, "_tail");
			ConcurrentQueue<T>.NativeFieldInfoPtr__head = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConcurrentQueue<T>>.NativeClassPtr, "_head");
			ConcurrentQueue<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentQueue<T>>.NativeClassPtr, 100674880);
			ConcurrentQueue<T>.NativeMethodInfoPtr_System_Collections_ICollection_CopyTo_Private_Virtual_Final_New_Void_Array_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentQueue<T>>.NativeClassPtr, 100674881);
			ConcurrentQueue<T>.NativeMethodInfoPtr_System_Collections_ICollection_get_IsSynchronized_Private_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentQueue<T>>.NativeClassPtr, 100674882);
			ConcurrentQueue<T>.NativeMethodInfoPtr_System_Collections_ICollection_get_SyncRoot_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentQueue<T>>.NativeClassPtr, 100674883);
			ConcurrentQueue<T>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentQueue<T>>.NativeClassPtr, 100674884);
			ConcurrentQueue<T>.NativeMethodInfoPtr_get_IsEmpty_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentQueue<T>>.NativeClassPtr, 100674885);
			ConcurrentQueue<T>.NativeMethodInfoPtr_ToArray_Public_Virtual_Final_New_Il2CppArrayBase_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentQueue<T>>.NativeClassPtr, 100674886);
			ConcurrentQueue<T>.NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentQueue<T>>.NativeClassPtr, 100674887);
			ConcurrentQueue<T>.NativeMethodInfoPtr_GetCount_Private_Static_Int32_Segment_T_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentQueue<T>>.NativeClassPtr, 100674888);
			ConcurrentQueue<T>.NativeMethodInfoPtr_GetCount_Private_Static_Int64_Segment_T_Int32_Segment_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentQueue<T>>.NativeClassPtr, 100674889);
			ConcurrentQueue<T>.NativeMethodInfoPtr_CopyTo_Public_Virtual_Final_New_Void_Il2CppArrayBase_1_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentQueue<T>>.NativeClassPtr, 100674890);
			ConcurrentQueue<T>.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentQueue<T>>.NativeClassPtr, 100674891);
			ConcurrentQueue<T>.NativeMethodInfoPtr_SnapForObservation_Private_Void_byref_Segment_T_byref_Int32_byref_Segment_T_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentQueue<T>>.NativeClassPtr, 100674892);
			ConcurrentQueue<T>.NativeMethodInfoPtr_GetItemWhenAvailable_Private_T_Segment_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentQueue<T>>.NativeClassPtr, 100674893);
			ConcurrentQueue<T>.NativeMethodInfoPtr_Enumerate_Private_IEnumerator_1_T_Segment_T_Int32_Segment_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentQueue<T>>.NativeClassPtr, 100674894);
			ConcurrentQueue<T>.NativeMethodInfoPtr_Enqueue_Public_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentQueue<T>>.NativeClassPtr, 100674895);
			ConcurrentQueue<T>.NativeMethodInfoPtr_EnqueueSlow_Private_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentQueue<T>>.NativeClassPtr, 100674896);
			ConcurrentQueue<T>.NativeMethodInfoPtr_TryDequeue_Public_Boolean_byref_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentQueue<T>>.NativeClassPtr, 100674897);
			ConcurrentQueue<T>.NativeMethodInfoPtr_TryDequeueSlow_Private_Boolean_byref_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentQueue<T>>.NativeClassPtr, 100674898);
			ConcurrentQueue<T>.NativeMethodInfoPtr_TryPeek_Private_Boolean_byref_T_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentQueue<T>>.NativeClassPtr, 100674899);
		}

		// Token: 0x060056E5 RID: 22245 RVA: 0x0000215C File Offset: 0x0000035C
		public ConcurrentQueue(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001601 RID: 5633
		// (get) Token: 0x060056E6 RID: 22246 RVA: 0x001D5720 File Offset: 0x001D3920
		// (set) Token: 0x060056E7 RID: 22247 RVA: 0x001D5754 File Offset: 0x001D3954
		public unsafe Object _crossSegmentLock
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentQueue<T>.NativeFieldInfoPtr__crossSegmentLock);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentQueue<T>.NativeFieldInfoPtr__crossSegmentLock), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001602 RID: 5634
		// (get) Token: 0x060056E8 RID: 22248 RVA: 0x001D577C File Offset: 0x001D397C
		// (set) Token: 0x060056E9 RID: 22249 RVA: 0x001D57B0 File Offset: 0x001D39B0
		public unsafe ConcurrentQueue<T>.Segment _tail
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentQueue<T>.NativeFieldInfoPtr__tail);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConcurrentQueue<T>.Segment>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentQueue<T>.NativeFieldInfoPtr__tail), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001603 RID: 5635
		// (get) Token: 0x060056EA RID: 22250 RVA: 0x001D57D8 File Offset: 0x001D39D8
		// (set) Token: 0x060056EB RID: 22251 RVA: 0x001D580C File Offset: 0x001D3A0C
		public unsafe ConcurrentQueue<T>.Segment _head
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentQueue<T>.NativeFieldInfoPtr__head);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConcurrentQueue<T>.Segment>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentQueue<T>.NativeFieldInfoPtr__head), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400491F RID: 18719
		private static readonly IntPtr NativeFieldInfoPtr__crossSegmentLock;

		// Token: 0x04004920 RID: 18720
		private static readonly IntPtr NativeFieldInfoPtr__tail;

		// Token: 0x04004921 RID: 18721
		private static readonly IntPtr NativeFieldInfoPtr__head;

		// Token: 0x04004922 RID: 18722
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04004923 RID: 18723
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_ICollection_CopyTo_Private_Virtual_Final_New_Void_Array_Int32_0;

		// Token: 0x04004924 RID: 18724
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_ICollection_get_IsSynchronized_Private_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04004925 RID: 18725
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_ICollection_get_SyncRoot_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x04004926 RID: 18726
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;

		// Token: 0x04004927 RID: 18727
		private static readonly IntPtr NativeMethodInfoPtr_get_IsEmpty_Public_get_Boolean_0;

		// Token: 0x04004928 RID: 18728
		private static readonly IntPtr NativeMethodInfoPtr_ToArray_Public_Virtual_Final_New_Il2CppArrayBase_1_T_0;

		// Token: 0x04004929 RID: 18729
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x0400492A RID: 18730
		private static readonly IntPtr NativeMethodInfoPtr_GetCount_Private_Static_Int32_Segment_T_Int32_Int32_0;

		// Token: 0x0400492B RID: 18731
		private static readonly IntPtr NativeMethodInfoPtr_GetCount_Private_Static_Int64_Segment_T_Int32_Segment_T_Int32_0;

		// Token: 0x0400492C RID: 18732
		private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Virtual_Final_New_Void_Il2CppArrayBase_1_T_Int32_0;

		// Token: 0x0400492D RID: 18733
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_T_0;

		// Token: 0x0400492E RID: 18734
		private static readonly IntPtr NativeMethodInfoPtr_SnapForObservation_Private_Void_byref_Segment_T_byref_Int32_byref_Segment_T_byref_Int32_0;

		// Token: 0x0400492F RID: 18735
		private static readonly IntPtr NativeMethodInfoPtr_GetItemWhenAvailable_Private_T_Segment_T_Int32_0;

		// Token: 0x04004930 RID: 18736
		private static readonly IntPtr NativeMethodInfoPtr_Enumerate_Private_IEnumerator_1_T_Segment_T_Int32_Segment_T_Int32_0;

		// Token: 0x04004931 RID: 18737
		private static readonly IntPtr NativeMethodInfoPtr_Enqueue_Public_Void_T_0;

		// Token: 0x04004932 RID: 18738
		private static readonly IntPtr NativeMethodInfoPtr_EnqueueSlow_Private_Void_T_0;

		// Token: 0x04004933 RID: 18739
		private static readonly IntPtr NativeMethodInfoPtr_TryDequeue_Public_Boolean_byref_T_0;

		// Token: 0x04004934 RID: 18740
		private static readonly IntPtr NativeMethodInfoPtr_TryDequeueSlow_Private_Boolean_byref_T_0;

		// Token: 0x04004935 RID: 18741
		private static readonly IntPtr NativeMethodInfoPtr_TryPeek_Private_Boolean_byref_T_Boolean_0;

		// Token: 0x020006EF RID: 1775
		public sealed class Segment : Object
		{
			// Token: 0x060056EC RID: 22252 RVA: 0x001D5834 File Offset: 0x001D3A34
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358881, XrefRangeEnd = 1358886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Segment(int boundedLength)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ConcurrentQueue<T>.Segment>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref boundedLength;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentQueue<T>.Segment.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x1700160E RID: 5646
			// (get) Token: 0x060056ED RID: 22253 RVA: 0x001D5894 File Offset: 0x001D3A94
			public unsafe int Capacity
			{
				[CallerCount(167)]
				[CachedScanResults(RefRangeStart = 726975, RefRangeEnd = 727142, XrefRangeStart = 726975, XrefRangeEnd = 727142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentQueue<T>.Segment.NativeMethodInfoPtr_get_Capacity_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x1700160F RID: 5647
			// (get) Token: 0x060056EE RID: 22254 RVA: 0x001D58E4 File Offset: 0x001D3AE4
			public unsafe int FreezeOffset
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentQueue<T>.Segment.NativeMethodInfoPtr_get_FreezeOffset_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060056EF RID: 22255 RVA: 0x001D5934 File Offset: 0x001D3B34
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358886, XrefRangeEnd = 1358894, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EnsureFrozenForEnqueues()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentQueue<T>.Segment.NativeMethodInfoPtr_EnsureFrozenForEnqueues_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060056F0 RID: 22256 RVA: 0x001D5978 File Offset: 0x001D3B78
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358894, XrefRangeEnd = 1358898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool TryDequeue(out T item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					IntPtr intPtr2;
					if (!typeof(T).IsValueType)
					{
						intPtr = 0;
						intPtr2 = &intPtr;
					}
					else
					{
						intPtr2 = ref item;
					}
					ptr2 = intPtr2;
					IntPtr intPtr4;
					IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(ConcurrentQueue<T>.Segment.NativeMethodInfoPtr_TryDequeue_Public_Boolean_byref_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
					Il2CppException.RaiseExceptionIfNecessary(intPtr4);
					if (!typeof(T).IsValueType)
					{
						IntPtr intPtr5 = intPtr;
						item = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr5, false, false));
					}
					return *IL2CPP.il2cpp_object_unbox(intPtr3);
				}
			}

			// Token: 0x060056F1 RID: 22257 RVA: 0x001D5A2C File Offset: 0x001D3C2C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358898, XrefRangeEnd = 1358908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool TryPeek(out T result, bool resultUsed)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				IntPtr intPtr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr2;
					if (!typeof(T).IsValueType)
					{
						intPtr = 0;
						intPtr2 = &intPtr;
					}
					else
					{
						intPtr2 = ref result;
					}
					ptr2 = intPtr2;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref resultUsed;
				IntPtr intPtr4;
				IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(ConcurrentQueue<T>.Segment.NativeMethodInfoPtr_TryPeek_Public_Boolean_byref_T_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
				Il2CppException.RaiseExceptionIfNecessary(intPtr4);
				if (!typeof(T).IsValueType)
				{
					IntPtr intPtr5 = intPtr;
					result = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr5, false, false));
				}
				return *IL2CPP.il2cpp_object_unbox(intPtr3);
			}

			// Token: 0x060056F2 RID: 22258 RVA: 0x001D5AF4 File Offset: 0x001D3CF4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358908, XrefRangeEnd = 1358911, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool TryEnqueue(T item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(T).IsValueType)
					{
						T t = item;
						intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref item;
					}
					ptr2 = intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ConcurrentQueue<T>.Segment.NativeMethodInfoPtr_TryEnqueue_Public_Boolean_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					return *IL2CPP.il2cpp_object_unbox(intPtr2);
				}
			}

			// Token: 0x060056F3 RID: 22259 RVA: 0x001D5B9C File Offset: 0x001D3D9C
			// Note: this type is marked as 'beforefieldinit'.
			static Segment()
			{
				Il2CppClassPointerStore<ConcurrentQueue<T>.Segment>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ConcurrentQueue<T>>.NativeClassPtr, "Segment"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ConcurrentQueue<T>.Segment>.NativeClassPtr);
				ConcurrentQueue<T>.Segment.NativeFieldInfoPtr__slots = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConcurrentQueue<T>.Segment>.NativeClassPtr, "_slots");
				ConcurrentQueue<T>.Segment.NativeFieldInfoPtr__slotsMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConcurrentQueue<T>.Segment>.NativeClassPtr, "_slotsMask");
				ConcurrentQueue<T>.Segment.NativeFieldInfoPtr__headAndTail = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConcurrentQueue<T>.Segment>.NativeClassPtr, "_headAndTail");
				ConcurrentQueue<T>.Segment.NativeFieldInfoPtr__preservedForObservation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConcurrentQueue<T>.Segment>.NativeClassPtr, "_preservedForObservation");
				ConcurrentQueue<T>.Segment.NativeFieldInfoPtr__frozenForEnqueues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConcurrentQueue<T>.Segment>.NativeClassPtr, "_frozenForEnqueues");
				ConcurrentQueue<T>.Segment.NativeFieldInfoPtr__nextSegment = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConcurrentQueue<T>.Segment>.NativeClassPtr, "_nextSegment");
				ConcurrentQueue<T>.Segment.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentQueue<T>.Segment>.NativeClassPtr, 100674900);
				ConcurrentQueue<T>.Segment.NativeMethodInfoPtr_get_Capacity_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentQueue<T>.Segment>.NativeClassPtr, 100674901);
				ConcurrentQueue<T>.Segment.NativeMethodInfoPtr_get_FreezeOffset_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentQueue<T>.Segment>.NativeClassPtr, 100674902);
				ConcurrentQueue<T>.Segment.NativeMethodInfoPtr_EnsureFrozenForEnqueues_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentQueue<T>.Segment>.NativeClassPtr, 100674903);
				ConcurrentQueue<T>.Segment.NativeMethodInfoPtr_TryDequeue_Public_Boolean_byref_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentQueue<T>.Segment>.NativeClassPtr, 100674904);
				ConcurrentQueue<T>.Segment.NativeMethodInfoPtr_TryPeek_Public_Boolean_byref_T_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentQueue<T>.Segment>.NativeClassPtr, 100674905);
				ConcurrentQueue<T>.Segment.NativeMethodInfoPtr_TryEnqueue_Public_Boolean_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentQueue<T>.Segment>.NativeClassPtr, 100674906);
			}

			// Token: 0x060056F4 RID: 22260 RVA: 0x0000215C File Offset: 0x0000035C
			public Segment(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17001608 RID: 5640
			// (get) Token: 0x060056F5 RID: 22261 RVA: 0x001D5D08 File Offset: 0x001D3F08
			// (set) Token: 0x060056F6 RID: 22262 RVA: 0x001D5D3C File Offset: 0x001D3F3C
			public unsafe Il2CppReferenceArray<ConcurrentQueue<T>.Segment.Slot> _slots
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentQueue<T>.Segment.NativeFieldInfoPtr__slots);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ConcurrentQueue<T>.Segment.Slot>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentQueue<T>.Segment.NativeFieldInfoPtr__slots), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001609 RID: 5641
			// (get) Token: 0x060056F7 RID: 22263 RVA: 0x001D5D64 File Offset: 0x001D3F64
			// (set) Token: 0x060056F8 RID: 22264 RVA: 0x001D5D8C File Offset: 0x001D3F8C
			public unsafe int _slotsMask
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentQueue<T>.Segment.NativeFieldInfoPtr__slotsMask);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentQueue<T>.Segment.NativeFieldInfoPtr__slotsMask)) = value;
				}
			}

			// Token: 0x1700160A RID: 5642
			// (get) Token: 0x060056F9 RID: 22265 RVA: 0x001D5DB0 File Offset: 0x001D3FB0
			// (set) Token: 0x060056FA RID: 22266 RVA: 0x001D5DD8 File Offset: 0x001D3FD8
			public unsafe PaddedHeadAndTail _headAndTail
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentQueue<T>.Segment.NativeFieldInfoPtr__headAndTail);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentQueue<T>.Segment.NativeFieldInfoPtr__headAndTail)) = value;
				}
			}

			// Token: 0x1700160B RID: 5643
			// (get) Token: 0x060056FB RID: 22267 RVA: 0x001D5DFC File Offset: 0x001D3FFC
			// (set) Token: 0x060056FC RID: 22268 RVA: 0x001D5E24 File Offset: 0x001D4024
			public unsafe bool _preservedForObservation
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentQueue<T>.Segment.NativeFieldInfoPtr__preservedForObservation);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentQueue<T>.Segment.NativeFieldInfoPtr__preservedForObservation)) = value;
				}
			}

			// Token: 0x1700160C RID: 5644
			// (get) Token: 0x060056FD RID: 22269 RVA: 0x001D5E48 File Offset: 0x001D4048
			// (set) Token: 0x060056FE RID: 22270 RVA: 0x001D5E70 File Offset: 0x001D4070
			public unsafe bool _frozenForEnqueues
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentQueue<T>.Segment.NativeFieldInfoPtr__frozenForEnqueues);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentQueue<T>.Segment.NativeFieldInfoPtr__frozenForEnqueues)) = value;
				}
			}

			// Token: 0x1700160D RID: 5645
			// (get) Token: 0x060056FF RID: 22271 RVA: 0x001D5E94 File Offset: 0x001D4094
			// (set) Token: 0x06005700 RID: 22272 RVA: 0x001D5EC8 File Offset: 0x001D40C8
			public unsafe ConcurrentQueue<T>.Segment _nextSegment
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentQueue<T>.Segment.NativeFieldInfoPtr__nextSegment);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConcurrentQueue<T>.Segment>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentQueue<T>.Segment.NativeFieldInfoPtr__nextSegment), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04004936 RID: 18742
			private static readonly IntPtr NativeFieldInfoPtr__slots;

			// Token: 0x04004937 RID: 18743
			private static readonly IntPtr NativeFieldInfoPtr__slotsMask;

			// Token: 0x04004938 RID: 18744
			private static readonly IntPtr NativeFieldInfoPtr__headAndTail;

			// Token: 0x04004939 RID: 18745
			private static readonly IntPtr NativeFieldInfoPtr__preservedForObservation;

			// Token: 0x0400493A RID: 18746
			private static readonly IntPtr NativeFieldInfoPtr__frozenForEnqueues;

			// Token: 0x0400493B RID: 18747
			private static readonly IntPtr NativeFieldInfoPtr__nextSegment;

			// Token: 0x0400493C RID: 18748
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x0400493D RID: 18749
			private static readonly IntPtr NativeMethodInfoPtr_get_Capacity_Internal_get_Int32_0;

			// Token: 0x0400493E RID: 18750
			private static readonly IntPtr NativeMethodInfoPtr_get_FreezeOffset_Internal_get_Int32_0;

			// Token: 0x0400493F RID: 18751
			private static readonly IntPtr NativeMethodInfoPtr_EnsureFrozenForEnqueues_Internal_Void_0;

			// Token: 0x04004940 RID: 18752
			private static readonly IntPtr NativeMethodInfoPtr_TryDequeue_Public_Boolean_byref_T_0;

			// Token: 0x04004941 RID: 18753
			private static readonly IntPtr NativeMethodInfoPtr_TryPeek_Public_Boolean_byref_T_Boolean_0;

			// Token: 0x04004942 RID: 18754
			private static readonly IntPtr NativeMethodInfoPtr_TryEnqueue_Public_Boolean_T_0;

			// Token: 0x020006F0 RID: 1776
			public sealed class Slot : ValueType
			{
				// Token: 0x06005701 RID: 22273 RVA: 0x001D5EF0 File Offset: 0x001D40F0
				// Note: this type is marked as 'beforefieldinit'.
				static Slot()
				{
					Il2CppClassPointerStore<ConcurrentQueue<T>.Segment.Slot>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ConcurrentQueue<T>.Segment>.NativeClassPtr, "Slot"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ConcurrentQueue<T>.Segment.Slot>.NativeClassPtr);
					ConcurrentQueue<T>.Segment.Slot.NativeFieldInfoPtr_Item = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConcurrentQueue<T>.Segment.Slot>.NativeClassPtr, "Item");
					ConcurrentQueue<T>.Segment.Slot.NativeFieldInfoPtr_SequenceNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConcurrentQueue<T>.Segment.Slot>.NativeClassPtr, "SequenceNumber");
				}

				// Token: 0x06005702 RID: 22274 RVA: 0x00007B0B File Offset: 0x00005D0B
				public Slot(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x06005703 RID: 22275 RVA: 0x001D5F7E File Offset: 0x001D417E
				public Slot()
					: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ConcurrentQueue<T>.Segment.Slot>.NativeClassPtr))
				{
				}

				// Token: 0x17001610 RID: 5648
				// (get) Token: 0x06005704 RID: 22276 RVA: 0x001D5F90 File Offset: 0x001D4190
				// (set) Token: 0x06005705 RID: 22277 RVA: 0x001D5FBC File Offset: 0x001D41BC
				public unsafe T Item
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentQueue<T>.Segment.Slot.NativeFieldInfoPtr_Item);
						return IL2CPP.PointerToValueGeneric<T>(intPtr, true, false);
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentQueue<T>.Segment.Slot.NativeFieldInfoPtr_Item);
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

				// Token: 0x17001611 RID: 5649
				// (get) Token: 0x06005706 RID: 22278 RVA: 0x001D6078 File Offset: 0x001D4278
				// (set) Token: 0x06005707 RID: 22279 RVA: 0x001D60A0 File Offset: 0x001D42A0
				public unsafe int SequenceNumber
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentQueue<T>.Segment.Slot.NativeFieldInfoPtr_SequenceNumber);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentQueue<T>.Segment.Slot.NativeFieldInfoPtr_SequenceNumber)) = value;
					}
				}

				// Token: 0x04004943 RID: 18755
				private static readonly IntPtr NativeFieldInfoPtr_Item;

				// Token: 0x04004944 RID: 18756
				private static readonly IntPtr NativeFieldInfoPtr_SequenceNumber;
			}
		}

		// Token: 0x020006F1 RID: 1777
		[ObfuscatedName("System.Collections.Concurrent.ConcurrentQueue`1/<Enumerate>d__28")]
		public sealed class _Enumerate_d__28 : Object
		{
			// Token: 0x06005708 RID: 22280 RVA: 0x001D60C4 File Offset: 0x001D42C4
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _Enumerate_d__28(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ConcurrentQueue<T>._Enumerate_d__28>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentQueue<T>._Enumerate_d__28.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06005709 RID: 22281 RVA: 0x001D6124 File Offset: 0x001D4324
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentQueue<T>._Enumerate_d__28.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600570A RID: 22282 RVA: 0x001D6168 File Offset: 0x001D4368
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358911, XrefRangeEnd = 1358930, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentQueue<T>._Enumerate_d__28.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x1700161D RID: 5661
			// (get) Token: 0x0600570B RID: 22283 RVA: 0x001D61B8 File Offset: 0x001D43B8
			public unsafe T System.Collections.Generic.IEnumerator<T>.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentQueue<T>._Enumerate_d__28.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_T__get_Current_Private_Virtual_Final_New_get_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
				}
			}

			// Token: 0x0600570C RID: 22284 RVA: 0x001D6208 File Offset: 0x001D4408
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1358930, XrefRangeEnd = 1358950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentQueue<T>._Enumerate_d__28.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700161E RID: 5662
			// (get) Token: 0x0600570D RID: 22285 RVA: 0x001D624C File Offset: 0x001D444C
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentQueue<T>._Enumerate_d__28.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x0600570E RID: 22286 RVA: 0x001D62A4 File Offset: 0x001D44A4
			// Note: this type is marked as 'beforefieldinit'.
			static _Enumerate_d__28()
			{
				Il2CppClassPointerStore<ConcurrentQueue<T>._Enumerate_d__28>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ConcurrentQueue<T>>.NativeClassPtr, "<Enumerate>d__28"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ConcurrentQueue<T>._Enumerate_d__28>.NativeClassPtr);
				ConcurrentQueue<T>._Enumerate_d__28.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConcurrentQueue<T>._Enumerate_d__28>.NativeClassPtr, "<>1__state");
				ConcurrentQueue<T>._Enumerate_d__28.NativeFieldInfoPtr_field_Private_T_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConcurrentQueue<T>._Enumerate_d__28>.NativeClassPtr, "<>2__current");
				ConcurrentQueue<T>._Enumerate_d__28.NativeFieldInfoPtr_head = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConcurrentQueue<T>._Enumerate_d__28>.NativeClassPtr, "head");
				ConcurrentQueue<T>._Enumerate_d__28.NativeFieldInfoPtr_tail = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConcurrentQueue<T>._Enumerate_d__28>.NativeClassPtr, "tail");
				ConcurrentQueue<T>._Enumerate_d__28.NativeFieldInfoPtr_tailTail = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConcurrentQueue<T>._Enumerate_d__28>.NativeClassPtr, "tailTail");
				ConcurrentQueue<T>._Enumerate_d__28.NativeFieldInfoPtr_headHead = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConcurrentQueue<T>._Enumerate_d__28>.NativeClassPtr, "headHead");
				ConcurrentQueue<T>._Enumerate_d__28.NativeFieldInfoPtr_field_Public_ConcurrentQueue_1_T_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConcurrentQueue<T>._Enumerate_d__28>.NativeClassPtr, "<>4__this");
				ConcurrentQueue<T>._Enumerate_d__28.NativeFieldInfoPtr__headTail_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConcurrentQueue<T>._Enumerate_d__28>.NativeClassPtr, "<headTail>5__2");
				ConcurrentQueue<T>._Enumerate_d__28.NativeFieldInfoPtr__i_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConcurrentQueue<T>._Enumerate_d__28>.NativeClassPtr, "<i>5__3");
				ConcurrentQueue<T>._Enumerate_d__28.NativeFieldInfoPtr__s_5__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConcurrentQueue<T>._Enumerate_d__28>.NativeClassPtr, "<s>5__4");
				ConcurrentQueue<T>._Enumerate_d__28.NativeFieldInfoPtr__i_5__5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConcurrentQueue<T>._Enumerate_d__28>.NativeClassPtr, "<i>5__5");
				ConcurrentQueue<T>._Enumerate_d__28.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentQueue<T>._Enumerate_d__28>.NativeClassPtr, 100674907);
				ConcurrentQueue<T>._Enumerate_d__28.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentQueue<T>._Enumerate_d__28>.NativeClassPtr, 100674908);
				ConcurrentQueue<T>._Enumerate_d__28.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentQueue<T>._Enumerate_d__28>.NativeClassPtr, 100674909);
				ConcurrentQueue<T>._Enumerate_d__28.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_T__get_Current_Private_Virtual_Final_New_get_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentQueue<T>._Enumerate_d__28>.NativeClassPtr, 100674910);
				ConcurrentQueue<T>._Enumerate_d__28.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentQueue<T>._Enumerate_d__28>.NativeClassPtr, 100674911);
				ConcurrentQueue<T>._Enumerate_d__28.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentQueue<T>._Enumerate_d__28>.NativeClassPtr, 100674912);
			}

			// Token: 0x0600570F RID: 22287 RVA: 0x0000215C File Offset: 0x0000035C
			public _Enumerate_d__28(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17001612 RID: 5650
			// (get) Token: 0x06005710 RID: 22288 RVA: 0x001D6460 File Offset: 0x001D4660
			// (set) Token: 0x06005711 RID: 22289 RVA: 0x001D6488 File Offset: 0x001D4688
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentQueue<T>._Enumerate_d__28.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentQueue<T>._Enumerate_d__28.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x17001613 RID: 5651
			// (get) Token: 0x06005712 RID: 22290 RVA: 0x001D64AC File Offset: 0x001D46AC
			// (set) Token: 0x06005713 RID: 22291 RVA: 0x001D64D8 File Offset: 0x001D46D8
			public unsafe T field_Private_T_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentQueue<T>._Enumerate_d__28.NativeFieldInfoPtr_field_Private_T_0);
					return IL2CPP.PointerToValueGeneric<T>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentQueue<T>._Enumerate_d__28.NativeFieldInfoPtr_field_Private_T_0);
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

			// Token: 0x17001614 RID: 5652
			// (get) Token: 0x06005714 RID: 22292 RVA: 0x001D6594 File Offset: 0x001D4794
			// (set) Token: 0x06005715 RID: 22293 RVA: 0x001D65C8 File Offset: 0x001D47C8
			public unsafe ConcurrentQueue<T>.Segment head
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentQueue<T>._Enumerate_d__28.NativeFieldInfoPtr_head);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConcurrentQueue<T>.Segment>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentQueue<T>._Enumerate_d__28.NativeFieldInfoPtr_head), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001615 RID: 5653
			// (get) Token: 0x06005716 RID: 22294 RVA: 0x001D65F0 File Offset: 0x001D47F0
			// (set) Token: 0x06005717 RID: 22295 RVA: 0x001D6624 File Offset: 0x001D4824
			public unsafe ConcurrentQueue<T>.Segment tail
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentQueue<T>._Enumerate_d__28.NativeFieldInfoPtr_tail);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConcurrentQueue<T>.Segment>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentQueue<T>._Enumerate_d__28.NativeFieldInfoPtr_tail), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001616 RID: 5654
			// (get) Token: 0x06005718 RID: 22296 RVA: 0x001D664C File Offset: 0x001D484C
			// (set) Token: 0x06005719 RID: 22297 RVA: 0x001D6674 File Offset: 0x001D4874
			public unsafe int tailTail
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentQueue<T>._Enumerate_d__28.NativeFieldInfoPtr_tailTail);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentQueue<T>._Enumerate_d__28.NativeFieldInfoPtr_tailTail)) = value;
				}
			}

			// Token: 0x17001617 RID: 5655
			// (get) Token: 0x0600571A RID: 22298 RVA: 0x001D6698 File Offset: 0x001D4898
			// (set) Token: 0x0600571B RID: 22299 RVA: 0x001D66C0 File Offset: 0x001D48C0
			public unsafe int headHead
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentQueue<T>._Enumerate_d__28.NativeFieldInfoPtr_headHead);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentQueue<T>._Enumerate_d__28.NativeFieldInfoPtr_headHead)) = value;
				}
			}

			// Token: 0x17001618 RID: 5656
			// (get) Token: 0x0600571C RID: 22300 RVA: 0x001D66E4 File Offset: 0x001D48E4
			// (set) Token: 0x0600571D RID: 22301 RVA: 0x001D6718 File Offset: 0x001D4918
			public unsafe ConcurrentQueue<T> field_Public_ConcurrentQueue_1_T_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentQueue<T>._Enumerate_d__28.NativeFieldInfoPtr_field_Public_ConcurrentQueue_1_T_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConcurrentQueue<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentQueue<T>._Enumerate_d__28.NativeFieldInfoPtr_field_Public_ConcurrentQueue_1_T_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001619 RID: 5657
			// (get) Token: 0x0600571E RID: 22302 RVA: 0x001D6740 File Offset: 0x001D4940
			// (set) Token: 0x0600571F RID: 22303 RVA: 0x001D6768 File Offset: 0x001D4968
			public unsafe int _headTail_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentQueue<T>._Enumerate_d__28.NativeFieldInfoPtr__headTail_5__2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentQueue<T>._Enumerate_d__28.NativeFieldInfoPtr__headTail_5__2)) = value;
				}
			}

			// Token: 0x1700161A RID: 5658
			// (get) Token: 0x06005720 RID: 22304 RVA: 0x001D678C File Offset: 0x001D498C
			// (set) Token: 0x06005721 RID: 22305 RVA: 0x001D67B4 File Offset: 0x001D49B4
			public unsafe int _i_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentQueue<T>._Enumerate_d__28.NativeFieldInfoPtr__i_5__3);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentQueue<T>._Enumerate_d__28.NativeFieldInfoPtr__i_5__3)) = value;
				}
			}

			// Token: 0x1700161B RID: 5659
			// (get) Token: 0x06005722 RID: 22306 RVA: 0x001D67D8 File Offset: 0x001D49D8
			// (set) Token: 0x06005723 RID: 22307 RVA: 0x001D680C File Offset: 0x001D4A0C
			public unsafe ConcurrentQueue<T>.Segment _s_5__4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentQueue<T>._Enumerate_d__28.NativeFieldInfoPtr__s_5__4);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConcurrentQueue<T>.Segment>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentQueue<T>._Enumerate_d__28.NativeFieldInfoPtr__s_5__4), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700161C RID: 5660
			// (get) Token: 0x06005724 RID: 22308 RVA: 0x001D6834 File Offset: 0x001D4A34
			// (set) Token: 0x06005725 RID: 22309 RVA: 0x001D685C File Offset: 0x001D4A5C
			public unsafe int _i_5__5
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentQueue<T>._Enumerate_d__28.NativeFieldInfoPtr__i_5__5);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentQueue<T>._Enumerate_d__28.NativeFieldInfoPtr__i_5__5)) = value;
				}
			}

			// Token: 0x04004945 RID: 18757
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04004946 RID: 18758
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_T_0;

			// Token: 0x04004947 RID: 18759
			private static readonly IntPtr NativeFieldInfoPtr_head;

			// Token: 0x04004948 RID: 18760
			private static readonly IntPtr NativeFieldInfoPtr_tail;

			// Token: 0x04004949 RID: 18761
			private static readonly IntPtr NativeFieldInfoPtr_tailTail;

			// Token: 0x0400494A RID: 18762
			private static readonly IntPtr NativeFieldInfoPtr_headHead;

			// Token: 0x0400494B RID: 18763
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ConcurrentQueue_1_T_0;

			// Token: 0x0400494C RID: 18764
			private static readonly IntPtr NativeFieldInfoPtr__headTail_5__2;

			// Token: 0x0400494D RID: 18765
			private static readonly IntPtr NativeFieldInfoPtr__i_5__3;

			// Token: 0x0400494E RID: 18766
			private static readonly IntPtr NativeFieldInfoPtr__s_5__4;

			// Token: 0x0400494F RID: 18767
			private static readonly IntPtr NativeFieldInfoPtr__i_5__5;

			// Token: 0x04004950 RID: 18768
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04004951 RID: 18769
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04004952 RID: 18770
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04004953 RID: 18771
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_T__get_Current_Private_Virtual_Final_New_get_T_0;

			// Token: 0x04004954 RID: 18772
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04004955 RID: 18773
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}
