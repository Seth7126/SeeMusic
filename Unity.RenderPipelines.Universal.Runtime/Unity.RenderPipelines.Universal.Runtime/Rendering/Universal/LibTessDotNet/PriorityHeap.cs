using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal.LibTessDotNet
{
	// Token: 0x02000195 RID: 405
	public class PriorityHeap<TValue> : Object where TValue : class
	{
		// Token: 0x170008DF RID: 2271
		// (get) Token: 0x060018C7 RID: 6343 RVA: 0x0006C464 File Offset: 0x0006A664
		public unsafe bool Empty
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 706956, RefRangeEnd = 706958, XrefRangeStart = 706956, XrefRangeEnd = 706958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PriorityHeap<TValue>.NativeMethodInfoPtr_get_Empty_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060018C8 RID: 6344 RVA: 0x0006C4B4 File Offset: 0x0006A6B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 740769, XrefRangeEnd = 740786, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PriorityHeap(int initialSize, PriorityHeap<TValue>.LessOrEqual leq)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PriorityHeap<TValue>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref initialSize;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(leq);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PriorityHeap<TValue>.NativeMethodInfoPtr__ctor_Public_Void_Int32_LessOrEqual_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060018C9 RID: 6345 RVA: 0x0006C52C File Offset: 0x0006A72C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 740786, XrefRangeEnd = 740787, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FloatDown(int curr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref curr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PriorityHeap<TValue>.NativeMethodInfoPtr_FloatDown_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060018CA RID: 6346 RVA: 0x0006C580 File Offset: 0x0006A780
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 740787, XrefRangeEnd = 740788, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FloatUp(int curr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref curr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PriorityHeap<TValue>.NativeMethodInfoPtr_FloatUp_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060018CB RID: 6347 RVA: 0x0006C5D4 File Offset: 0x0006A7D4
		[CallerCount(0)]
		public unsafe void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PriorityHeap<TValue>.NativeMethodInfoPtr_Init_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060018CC RID: 6348 RVA: 0x0006C618 File Offset: 0x0006A818
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 740788, XrefRangeEnd = 740798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PQHandle Insert(TValue value)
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
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(PriorityHeap<TValue>.NativeMethodInfoPtr_Insert_Public_PQHandle_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x060018CD RID: 6349 RVA: 0x0006C6C0 File Offset: 0x0006A8C0
		[CallerCount(0)]
		public unsafe TValue ExtractMin()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PriorityHeap<TValue>.NativeMethodInfoPtr_ExtractMin_Public_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TValue>(intPtr, false, true);
		}

		// Token: 0x060018CE RID: 6350 RVA: 0x0006C710 File Offset: 0x0006A910
		[CallerCount(0)]
		public unsafe TValue Minimum()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PriorityHeap<TValue>.NativeMethodInfoPtr_Minimum_Public_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TValue>(intPtr, false, true);
		}

		// Token: 0x060018CF RID: 6351 RVA: 0x0006C760 File Offset: 0x0006A960
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 740798, XrefRangeEnd = 740799, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Remove(PQHandle handle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PriorityHeap<TValue>.NativeMethodInfoPtr_Remove_Public_Void_PQHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060018D0 RID: 6352 RVA: 0x0006C7B4 File Offset: 0x0006A9B4
		// Note: this type is marked as 'beforefieldinit'.
		static PriorityHeap()
		{
			Il2CppClassPointerStore<PriorityHeap<TValue>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.LibTessDotNet", "PriorityHeap`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValue>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PriorityHeap<TValue>>.NativeClassPtr);
			PriorityHeap<TValue>.NativeFieldInfoPtr__leq = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PriorityHeap<TValue>>.NativeClassPtr, "_leq");
			PriorityHeap<TValue>.NativeFieldInfoPtr__nodes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PriorityHeap<TValue>>.NativeClassPtr, "_nodes");
			PriorityHeap<TValue>.NativeFieldInfoPtr__handles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PriorityHeap<TValue>>.NativeClassPtr, "_handles");
			PriorityHeap<TValue>.NativeFieldInfoPtr__size = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PriorityHeap<TValue>>.NativeClassPtr, "_size");
			PriorityHeap<TValue>.NativeFieldInfoPtr__max = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PriorityHeap<TValue>>.NativeClassPtr, "_max");
			PriorityHeap<TValue>.NativeFieldInfoPtr__freeList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PriorityHeap<TValue>>.NativeClassPtr, "_freeList");
			PriorityHeap<TValue>.NativeFieldInfoPtr__initialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PriorityHeap<TValue>>.NativeClassPtr, "_initialized");
			PriorityHeap<TValue>.NativeMethodInfoPtr_get_Empty_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PriorityHeap<TValue>>.NativeClassPtr, 100665485);
			PriorityHeap<TValue>.NativeMethodInfoPtr__ctor_Public_Void_Int32_LessOrEqual_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PriorityHeap<TValue>>.NativeClassPtr, 100665486);
			PriorityHeap<TValue>.NativeMethodInfoPtr_FloatDown_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PriorityHeap<TValue>>.NativeClassPtr, 100665487);
			PriorityHeap<TValue>.NativeMethodInfoPtr_FloatUp_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PriorityHeap<TValue>>.NativeClassPtr, 100665488);
			PriorityHeap<TValue>.NativeMethodInfoPtr_Init_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PriorityHeap<TValue>>.NativeClassPtr, 100665489);
			PriorityHeap<TValue>.NativeMethodInfoPtr_Insert_Public_PQHandle_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PriorityHeap<TValue>>.NativeClassPtr, 100665490);
			PriorityHeap<TValue>.NativeMethodInfoPtr_ExtractMin_Public_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PriorityHeap<TValue>>.NativeClassPtr, 100665491);
			PriorityHeap<TValue>.NativeMethodInfoPtr_Minimum_Public_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PriorityHeap<TValue>>.NativeClassPtr, 100665492);
			PriorityHeap<TValue>.NativeMethodInfoPtr_Remove_Public_Void_PQHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PriorityHeap<TValue>>.NativeClassPtr, 100665493);
		}

		// Token: 0x060018D1 RID: 6353 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public PriorityHeap(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170008D8 RID: 2264
		// (get) Token: 0x060018D2 RID: 6354 RVA: 0x0006C960 File Offset: 0x0006AB60
		// (set) Token: 0x060018D3 RID: 6355 RVA: 0x0006C994 File Offset: 0x0006AB94
		public unsafe PriorityHeap<TValue>.LessOrEqual _leq
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PriorityHeap<TValue>.NativeFieldInfoPtr__leq);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PriorityHeap<TValue>.LessOrEqual>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PriorityHeap<TValue>.NativeFieldInfoPtr__leq), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008D9 RID: 2265
		// (get) Token: 0x060018D4 RID: 6356 RVA: 0x0006C9BC File Offset: 0x0006ABBC
		// (set) Token: 0x060018D5 RID: 6357 RVA: 0x0006C9F0 File Offset: 0x0006ABF0
		public unsafe Il2CppStructArray<int> _nodes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PriorityHeap<TValue>.NativeFieldInfoPtr__nodes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PriorityHeap<TValue>.NativeFieldInfoPtr__nodes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008DA RID: 2266
		// (get) Token: 0x060018D6 RID: 6358 RVA: 0x0006CA18 File Offset: 0x0006AC18
		// (set) Token: 0x060018D7 RID: 6359 RVA: 0x0006CA4C File Offset: 0x0006AC4C
		public unsafe Il2CppReferenceArray<PriorityHeap<TValue>.HandleElem> _handles
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PriorityHeap<TValue>.NativeFieldInfoPtr__handles);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<PriorityHeap<TValue>.HandleElem>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PriorityHeap<TValue>.NativeFieldInfoPtr__handles), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008DB RID: 2267
		// (get) Token: 0x060018D8 RID: 6360 RVA: 0x0006CA74 File Offset: 0x0006AC74
		// (set) Token: 0x060018D9 RID: 6361 RVA: 0x0006CA9C File Offset: 0x0006AC9C
		public unsafe int _size
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PriorityHeap<TValue>.NativeFieldInfoPtr__size);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PriorityHeap<TValue>.NativeFieldInfoPtr__size)) = value;
			}
		}

		// Token: 0x170008DC RID: 2268
		// (get) Token: 0x060018DA RID: 6362 RVA: 0x0006CAC0 File Offset: 0x0006ACC0
		// (set) Token: 0x060018DB RID: 6363 RVA: 0x0006CAE8 File Offset: 0x0006ACE8
		public unsafe int _max
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PriorityHeap<TValue>.NativeFieldInfoPtr__max);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PriorityHeap<TValue>.NativeFieldInfoPtr__max)) = value;
			}
		}

		// Token: 0x170008DD RID: 2269
		// (get) Token: 0x060018DC RID: 6364 RVA: 0x0006CB0C File Offset: 0x0006AD0C
		// (set) Token: 0x060018DD RID: 6365 RVA: 0x0006CB34 File Offset: 0x0006AD34
		public unsafe int _freeList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PriorityHeap<TValue>.NativeFieldInfoPtr__freeList);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PriorityHeap<TValue>.NativeFieldInfoPtr__freeList)) = value;
			}
		}

		// Token: 0x170008DE RID: 2270
		// (get) Token: 0x060018DE RID: 6366 RVA: 0x0006CB58 File Offset: 0x0006AD58
		// (set) Token: 0x060018DF RID: 6367 RVA: 0x0006CB80 File Offset: 0x0006AD80
		public unsafe bool _initialized
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PriorityHeap<TValue>.NativeFieldInfoPtr__initialized);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PriorityHeap<TValue>.NativeFieldInfoPtr__initialized)) = value;
			}
		}

		// Token: 0x040011A3 RID: 4515
		private static readonly IntPtr NativeFieldInfoPtr__leq;

		// Token: 0x040011A4 RID: 4516
		private static readonly IntPtr NativeFieldInfoPtr__nodes;

		// Token: 0x040011A5 RID: 4517
		private static readonly IntPtr NativeFieldInfoPtr__handles;

		// Token: 0x040011A6 RID: 4518
		private static readonly IntPtr NativeFieldInfoPtr__size;

		// Token: 0x040011A7 RID: 4519
		private static readonly IntPtr NativeFieldInfoPtr__max;

		// Token: 0x040011A8 RID: 4520
		private static readonly IntPtr NativeFieldInfoPtr__freeList;

		// Token: 0x040011A9 RID: 4521
		private static readonly IntPtr NativeFieldInfoPtr__initialized;

		// Token: 0x040011AA RID: 4522
		private static readonly IntPtr NativeMethodInfoPtr_get_Empty_Public_get_Boolean_0;

		// Token: 0x040011AB RID: 4523
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_LessOrEqual_TValue_0;

		// Token: 0x040011AC RID: 4524
		private static readonly IntPtr NativeMethodInfoPtr_FloatDown_Private_Void_Int32_0;

		// Token: 0x040011AD RID: 4525
		private static readonly IntPtr NativeMethodInfoPtr_FloatUp_Private_Void_Int32_0;

		// Token: 0x040011AE RID: 4526
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_0;

		// Token: 0x040011AF RID: 4527
		private static readonly IntPtr NativeMethodInfoPtr_Insert_Public_PQHandle_TValue_0;

		// Token: 0x040011B0 RID: 4528
		private static readonly IntPtr NativeMethodInfoPtr_ExtractMin_Public_TValue_0;

		// Token: 0x040011B1 RID: 4529
		private static readonly IntPtr NativeMethodInfoPtr_Minimum_Public_TValue_0;

		// Token: 0x040011B2 RID: 4530
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_Void_PQHandle_0;

		// Token: 0x02000196 RID: 406
		public sealed class LessOrEqual : MulticastDelegate
		{
			// Token: 0x060018E0 RID: 6368 RVA: 0x0006CBA4 File Offset: 0x0006ADA4
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 740218, RefRangeEnd = 740234, XrefRangeStart = 740218, XrefRangeEnd = 740234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LessOrEqual(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PriorityHeap<TValue>.LessOrEqual>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PriorityHeap<TValue>.LessOrEqual.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060018E1 RID: 6369 RVA: 0x0006CC1C File Offset: 0x0006AE1C
			[CallerCount(0)]
			public unsafe bool Invoke(TValue lhs, TValue rhs)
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
						TValue tvalue = lhs;
						intPtr = ((tvalue is string) ? IL2CPP.ManagedStringToIl2Cpp(tvalue as string) : IL2CPP.Il2CppObjectBaseToPtr(tvalue as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref lhs;
					}
					ptr2 = intPtr;
				}
				ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr2;
				if (!typeof(TValue).IsValueType)
				{
					TValue tvalue2 = rhs;
					intPtr2 = ((tvalue2 is string) ? IL2CPP.ManagedStringToIl2Cpp(tvalue2 as string) : IL2CPP.Il2CppObjectBaseToPtr(tvalue2 as Il2CppObjectBase));
				}
				else
				{
					intPtr2 = ref rhs;
				}
				ptr3 = intPtr2;
				IntPtr intPtr4;
				IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(PriorityHeap<TValue>.LessOrEqual.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Boolean_TValue_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
				Il2CppException.RaiseExceptionIfNecessary(intPtr4);
				return *IL2CPP.il2cpp_object_unbox(intPtr3);
			}

			// Token: 0x060018E2 RID: 6370 RVA: 0x0006CD18 File Offset: 0x0006AF18
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(TValue lhs, TValue rhs, AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(TValue).IsValueType)
					{
						TValue tvalue = lhs;
						intPtr = ((tvalue is string) ? IL2CPP.ManagedStringToIl2Cpp(tvalue as string) : IL2CPP.Il2CppObjectBaseToPtr(tvalue as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref lhs;
					}
					ptr2 = intPtr;
				}
				ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr2;
				if (!typeof(TValue).IsValueType)
				{
					TValue tvalue2 = rhs;
					intPtr2 = ((tvalue2 is string) ? IL2CPP.ManagedStringToIl2Cpp(tvalue2 as string) : IL2CPP.Il2CppObjectBaseToPtr(tvalue2 as Il2CppObjectBase));
				}
				else
				{
					intPtr2 = ref rhs;
				}
				ptr3 = intPtr2;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr4;
				IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(PriorityHeap<TValue>.LessOrEqual.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_TValue_TValue_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
				Il2CppException.RaiseExceptionIfNecessary(intPtr4);
				IntPtr intPtr5 = intPtr3;
				return (intPtr5 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr5) : null;
			}

			// Token: 0x060018E3 RID: 6371 RVA: 0x0006CE4C File Offset: 0x0006B04C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PriorityHeap<TValue>.LessOrEqual.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Boolean_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060018E4 RID: 6372 RVA: 0x0006CEB4 File Offset: 0x0006B0B4
			// Note: this type is marked as 'beforefieldinit'.
			static LessOrEqual()
			{
				Il2CppClassPointerStore<PriorityHeap<TValue>.LessOrEqual>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PriorityHeap<TValue>>.NativeClassPtr, "LessOrEqual"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValue>.NativeClassPtr)) })).TypeHandle.value);
				PriorityHeap<TValue>.LessOrEqual.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PriorityHeap<TValue>.LessOrEqual>.NativeClassPtr, 100665494);
				PriorityHeap<TValue>.LessOrEqual.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Boolean_TValue_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PriorityHeap<TValue>.LessOrEqual>.NativeClassPtr, 100665495);
				PriorityHeap<TValue>.LessOrEqual.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_TValue_TValue_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PriorityHeap<TValue>.LessOrEqual>.NativeClassPtr, 100665496);
				PriorityHeap<TValue>.LessOrEqual.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Boolean_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PriorityHeap<TValue>.LessOrEqual>.NativeClassPtr, 100665497);
			}

			// Token: 0x060018E5 RID: 6373 RVA: 0x0002EF9D File Offset: 0x0002D19D
			public LessOrEqual(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060018E6 RID: 6374 RVA: 0x0006CF60 File Offset: 0x0006B160
			public static implicit operator PriorityHeap<TValue>.LessOrEqual(Func<TValue, TValue, bool> A_0)
			{
				return DelegateSupport.ConvertDelegate<PriorityHeap<TValue>.LessOrEqual>(A_0);
			}

			// Token: 0x060018E7 RID: 6375 RVA: 0x0006CF68 File Offset: 0x0006B168
			public static PriorityHeap<TValue>.LessOrEqual operator +(PriorityHeap<TValue>.LessOrEqual A_0, PriorityHeap<TValue>.LessOrEqual A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<PriorityHeap<TValue>.LessOrEqual>();
			}

			// Token: 0x060018E8 RID: 6376 RVA: 0x0006CF76 File Offset: 0x0006B176
			public static PriorityHeap<TValue>.LessOrEqual operator -(PriorityHeap<TValue>.LessOrEqual A_0, PriorityHeap<TValue>.LessOrEqual A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<PriorityHeap<TValue>.LessOrEqual>();
				}
				return delegate2;
			}

			// Token: 0x040011B3 RID: 4531
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x040011B4 RID: 4532
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Boolean_TValue_TValue_0;

			// Token: 0x040011B5 RID: 4533
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_TValue_TValue_AsyncCallback_Object_0;

			// Token: 0x040011B6 RID: 4534
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Boolean_IAsyncResult_0;
		}

		// Token: 0x02000197 RID: 407
		public class HandleElem : Object
		{
			// Token: 0x060018E9 RID: 6377 RVA: 0x0006CF88 File Offset: 0x0006B188
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe HandleElem()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PriorityHeap<TValue>.HandleElem>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PriorityHeap<TValue>.HandleElem.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060018EA RID: 6378 RVA: 0x0006CFD4 File Offset: 0x0006B1D4
			// Note: this type is marked as 'beforefieldinit'.
			static HandleElem()
			{
				Il2CppClassPointerStore<PriorityHeap<TValue>.HandleElem>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PriorityHeap<TValue>>.NativeClassPtr, "HandleElem"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValue>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PriorityHeap<TValue>.HandleElem>.NativeClassPtr);
				PriorityHeap<TValue>.HandleElem.NativeFieldInfoPtr__key = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PriorityHeap<TValue>.HandleElem>.NativeClassPtr, "_key");
				PriorityHeap<TValue>.HandleElem.NativeFieldInfoPtr__node = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PriorityHeap<TValue>.HandleElem>.NativeClassPtr, "_node");
				PriorityHeap<TValue>.HandleElem.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PriorityHeap<TValue>.HandleElem>.NativeClassPtr, 100665498);
			}

			// Token: 0x060018EB RID: 6379 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public HandleElem(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170008E0 RID: 2272
			// (get) Token: 0x060018EC RID: 6380 RVA: 0x0006D078 File Offset: 0x0006B278
			// (set) Token: 0x060018ED RID: 6381 RVA: 0x0006D0A4 File Offset: 0x0006B2A4
			public unsafe TValue _key
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PriorityHeap<TValue>.HandleElem.NativeFieldInfoPtr__key);
					return IL2CPP.PointerToValueGeneric<TValue>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PriorityHeap<TValue>.HandleElem.NativeFieldInfoPtr__key);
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

			// Token: 0x170008E1 RID: 2273
			// (get) Token: 0x060018EE RID: 6382 RVA: 0x0006D160 File Offset: 0x0006B360
			// (set) Token: 0x060018EF RID: 6383 RVA: 0x0006D188 File Offset: 0x0006B388
			public unsafe int _node
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PriorityHeap<TValue>.HandleElem.NativeFieldInfoPtr__node);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PriorityHeap<TValue>.HandleElem.NativeFieldInfoPtr__node)) = value;
				}
			}

			// Token: 0x040011B7 RID: 4535
			private static readonly IntPtr NativeFieldInfoPtr__key;

			// Token: 0x040011B8 RID: 4536
			private static readonly IntPtr NativeFieldInfoPtr__node;

			// Token: 0x040011B9 RID: 4537
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
