using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Il2CppSystem.Runtime.InteropServices;
using Unity.Collections.LowLevel.Unsafe;

namespace UnityEngine
{
	// Token: 0x02000355 RID: 853
	public sealed class GraphicsBuffer : Object
	{
		// Token: 0x060010DF RID: 4319 RVA: 0x0002F008 File Offset: 0x0002D208
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 767565, XrefRangeEnd = 767569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsBuffer.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010E0 RID: 4320 RVA: 0x0002F04C File Offset: 0x0002D24C
		[CallerCount(29)]
		[CachedScanResults(RefRangeStart = 767579, RefRangeEnd = 767608, XrefRangeStart = 767569, XrefRangeEnd = 767579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsBuffer.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010E1 RID: 4321 RVA: 0x0002F090 File Offset: 0x0002D290
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 767621, RefRangeEnd = 767622, XrefRangeStart = 767608, XrefRangeEnd = 767621, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsBuffer.NativeMethodInfoPtr_Dispose_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060010E2 RID: 4322 RVA: 0x0002F0E4 File Offset: 0x0002D2E4
		[CallerCount(0)]
		public unsafe static bool RequiresCompute(GraphicsBuffer.Target target)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref target;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsBuffer.NativeMethodInfoPtr_RequiresCompute_Private_Static_Boolean_Target_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060010E3 RID: 4323 RVA: 0x0002F138 File Offset: 0x0002D338
		[CallerCount(0)]
		public unsafe static bool IsVertexIndexOrCopyOnly(GraphicsBuffer.Target target)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref target;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsBuffer.NativeMethodInfoPtr_IsVertexIndexOrCopyOnly_Private_Static_Boolean_Target_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060010E4 RID: 4324 RVA: 0x0002F18C File Offset: 0x0002D38C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 767622, XrefRangeEnd = 767624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr InitBuffer(GraphicsBuffer.Target target, int count, int stride)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref target;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stride;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsBuffer.NativeMethodInfoPtr_InitBuffer_Private_Static_IntPtr_Target_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060010E5 RID: 4325 RVA: 0x0002F208 File Offset: 0x0002D408
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 767624, XrefRangeEnd = 767626, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DestroyBuffer(GraphicsBuffer buf)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buf);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsBuffer.NativeMethodInfoPtr_DestroyBuffer_Private_Static_Void_GraphicsBuffer_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060010E6 RID: 4326 RVA: 0x0002F254 File Offset: 0x0002D454
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 767631, RefRangeEnd = 767637, XrefRangeStart = 767626, XrefRangeEnd = 767631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GraphicsBuffer(GraphicsBuffer.Target target, int count, int stride)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GraphicsBuffer>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref target;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stride;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsBuffer.NativeMethodInfoPtr__ctor_Public_Void_Target_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010E7 RID: 4327 RVA: 0x0002F2D8 File Offset: 0x0002D4D8
		[CallerCount(29)]
		[CachedScanResults(RefRangeStart = 767579, RefRangeEnd = 767608, XrefRangeStart = 767579, XrefRangeEnd = 767608, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Release()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsBuffer.NativeMethodInfoPtr_Release_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x060010E8 RID: 4328 RVA: 0x0002F31C File Offset: 0x0002D51C
		public unsafe int count
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 767639, RefRangeEnd = 767645, XrefRangeStart = 767637, XrefRangeEnd = 767639, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsBuffer.NativeMethodInfoPtr_get_count_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x060010E9 RID: 4329 RVA: 0x0002F36C File Offset: 0x0002D56C
		public unsafe int stride
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 767647, RefRangeEnd = 767650, XrefRangeStart = 767645, XrefRangeEnd = 767647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsBuffer.NativeMethodInfoPtr_get_stride_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060010EA RID: 4330 RVA: 0x0002F3BC File Offset: 0x0002D5BC
		// Note: this type is marked as 'beforefieldinit'.
		static GraphicsBuffer()
		{
			Il2CppClassPointerStore<GraphicsBuffer>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "GraphicsBuffer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GraphicsBuffer>.NativeClassPtr);
			GraphicsBuffer.NativeFieldInfoPtr_m_Ptr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GraphicsBuffer>.NativeClassPtr, "m_Ptr");
			GraphicsBuffer.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsBuffer>.NativeClassPtr, 100664284);
			GraphicsBuffer.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsBuffer>.NativeClassPtr, 100664285);
			GraphicsBuffer.NativeMethodInfoPtr_Dispose_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsBuffer>.NativeClassPtr, 100664286);
			GraphicsBuffer.NativeMethodInfoPtr_RequiresCompute_Private_Static_Boolean_Target_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsBuffer>.NativeClassPtr, 100664287);
			GraphicsBuffer.NativeMethodInfoPtr_IsVertexIndexOrCopyOnly_Private_Static_Boolean_Target_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsBuffer>.NativeClassPtr, 100664288);
			GraphicsBuffer.NativeMethodInfoPtr_InitBuffer_Private_Static_IntPtr_Target_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsBuffer>.NativeClassPtr, 100664289);
			GraphicsBuffer.NativeMethodInfoPtr_DestroyBuffer_Private_Static_Void_GraphicsBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsBuffer>.NativeClassPtr, 100664290);
			GraphicsBuffer.NativeMethodInfoPtr__ctor_Public_Void_Target_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsBuffer>.NativeClassPtr, 100664291);
			GraphicsBuffer.NativeMethodInfoPtr_Release_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsBuffer>.NativeClassPtr, 100664292);
			GraphicsBuffer.NativeMethodInfoPtr_get_count_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsBuffer>.NativeClassPtr, 100664293);
			GraphicsBuffer.NativeMethodInfoPtr_get_stride_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsBuffer>.NativeClassPtr, 100664294);
			GraphicsBuffer.IsValidBufferDelegateField = IL2CPP.ResolveICall<GraphicsBuffer.IsValidBufferDelegate>("UnityEngine.GraphicsBuffer::IsValidBuffer");
			GraphicsBuffer.get_targetDelegateField = IL2CPP.ResolveICall<GraphicsBuffer.get_targetDelegate>("UnityEngine.GraphicsBuffer::get_target");
			GraphicsBuffer.InternalSetNativeDataDelegateField = IL2CPP.ResolveICall<GraphicsBuffer.InternalSetNativeDataDelegate>("UnityEngine.GraphicsBuffer::InternalSetNativeData");
			GraphicsBuffer.InternalSetDataDelegateField = IL2CPP.ResolveICall<GraphicsBuffer.InternalSetDataDelegate>("UnityEngine.GraphicsBuffer::InternalSetData");
			GraphicsBuffer.InternalGetDataDelegateField = IL2CPP.ResolveICall<GraphicsBuffer.InternalGetDataDelegate>("UnityEngine.GraphicsBuffer::InternalGetData");
			GraphicsBuffer.GetNativeBufferPtrDelegateField = IL2CPP.ResolveICall<GraphicsBuffer.GetNativeBufferPtrDelegate>("UnityEngine.GraphicsBuffer::GetNativeBufferPtr");
			GraphicsBuffer.SetNameDelegateField = IL2CPP.ResolveICall<GraphicsBuffer.SetNameDelegate>("UnityEngine.GraphicsBuffer::SetName");
			GraphicsBuffer.SetCounterValueDelegateField = IL2CPP.ResolveICall<GraphicsBuffer.SetCounterValueDelegate>("UnityEngine.GraphicsBuffer::SetCounterValue");
			GraphicsBuffer.CopyCountCCDelegateField = IL2CPP.ResolveICall<GraphicsBuffer.CopyCountCCDelegate>("UnityEngine.GraphicsBuffer::CopyCountCC");
			GraphicsBuffer.CopyCountGCDelegateField = IL2CPP.ResolveICall<GraphicsBuffer.CopyCountGCDelegate>("UnityEngine.GraphicsBuffer::CopyCountGC");
			GraphicsBuffer.CopyCountCGDelegateField = IL2CPP.ResolveICall<GraphicsBuffer.CopyCountCGDelegate>("UnityEngine.GraphicsBuffer::CopyCountCG");
			GraphicsBuffer.CopyCountGGDelegateField = IL2CPP.ResolveICall<GraphicsBuffer.CopyCountGGDelegate>("UnityEngine.GraphicsBuffer::CopyCountGG");
		}

		// Token: 0x060010EB RID: 4331 RVA: 0x000039F2 File Offset: 0x00001BF2
		public GraphicsBuffer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x060010EC RID: 4332 RVA: 0x0002F590 File Offset: 0x0002D790
		// (set) Token: 0x060010ED RID: 4333 RVA: 0x0002F5B8 File Offset: 0x0002D7B8
		public unsafe IntPtr m_Ptr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphicsBuffer.NativeFieldInfoPtr_m_Ptr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphicsBuffer.NativeFieldInfoPtr_m_Ptr)) = value;
			}
		}

		// Token: 0x060010EE RID: 4334 RVA: 0x0002F5D9 File Offset: 0x0002D7D9
		public static bool IsValidBuffer(GraphicsBuffer buf)
		{
			return GraphicsBuffer.IsValidBufferDelegateField(IL2CPP.Il2CppObjectBaseToPtr(buf));
		}

		// Token: 0x060010EF RID: 4335 RVA: 0x0002F5F0 File Offset: 0x0002D7F0
		public bool IsValid()
		{
			return this.m_Ptr != IntPtr.Zero && GraphicsBuffer.IsValidBuffer(this);
		}

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x060010F0 RID: 4336 RVA: 0x0002F61D File Offset: 0x0002D81D
		public GraphicsBuffer.Target target
		{
			get
			{
				return GraphicsBuffer.get_targetDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x060010F1 RID: 4337 RVA: 0x0002F630 File Offset: 0x0002D830
		public void SetData(Array data)
		{
			bool flag = data == null;
			if (flag)
			{
				throw new ArgumentNullException("data");
			}
			bool flag2 = !Unity.Collections.LowLevel.Unsafe.UnsafeUtility.IsArrayBlittable(data);
			if (flag2)
			{
				throw new ArgumentException(string.Format("Array passed to GraphicsBuffer.SetData(array) must be blittable.\n{0}", Unity.Collections.LowLevel.Unsafe.UnsafeUtility.GetReasonForArrayNonBlittable(data)));
			}
			this.InternalSetData(data, 0, 0, data.Length, Unity.Collections.LowLevel.Unsafe.UnsafeUtility.SizeOf(data.GetType().GetElementType()));
		}

		// Token: 0x060010F2 RID: 4338 RVA: 0x0002F698 File Offset: 0x0002D898
		public void SetData(Array data, int managedBufferStartIndex, int graphicsBufferStartIndex, int count)
		{
			bool flag = data == null;
			if (flag)
			{
				throw new ArgumentNullException("data");
			}
			bool flag2 = !Unity.Collections.LowLevel.Unsafe.UnsafeUtility.IsArrayBlittable(data);
			if (flag2)
			{
				throw new ArgumentException(string.Format("Array passed to GraphicsBuffer.SetData(array) must be blittable.\n{0}", Unity.Collections.LowLevel.Unsafe.UnsafeUtility.GetReasonForArrayNonBlittable(data)));
			}
			bool flag3 = managedBufferStartIndex < 0 || graphicsBufferStartIndex < 0 || count < 0 || managedBufferStartIndex + count > data.Length;
			if (flag3)
			{
				throw new ArgumentOutOfRangeException(string.Format("Bad indices/count arguments (managedBufferStartIndex:{0} graphicsBufferStartIndex:{1} count:{2})", managedBufferStartIndex, graphicsBufferStartIndex, count));
			}
			this.InternalSetData(data, managedBufferStartIndex, graphicsBufferStartIndex, count, Marshal.SizeOf(data.GetType().GetElementType()));
		}

		// Token: 0x060010F3 RID: 4339 RVA: 0x0002F73C File Offset: 0x0002D93C
		public void InternalSetNativeData(IntPtr data, int nativeBufferStartIndex, int graphicsBufferStartIndex, int count, int elemSize)
		{
			GraphicsBuffer.InternalSetNativeDataDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), data, nativeBufferStartIndex, graphicsBufferStartIndex, count, elemSize);
		}

		// Token: 0x060010F4 RID: 4340 RVA: 0x0002F762 File Offset: 0x0002D962
		public void InternalSetData(Array data, int managedBufferStartIndex, int graphicsBufferStartIndex, int count, int elemSize)
		{
			GraphicsBuffer.InternalSetDataDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(data), managedBufferStartIndex, graphicsBufferStartIndex, count, elemSize);
		}

		// Token: 0x060010F5 RID: 4341 RVA: 0x0002F790 File Offset: 0x0002D990
		public void GetData(Array data)
		{
			bool flag = data == null;
			if (flag)
			{
				throw new ArgumentNullException("data");
			}
			bool flag2 = !Unity.Collections.LowLevel.Unsafe.UnsafeUtility.IsArrayBlittable(data);
			if (flag2)
			{
				throw new ArgumentException(string.Format("Array passed to GraphicsBuffer.GetData(array) must be blittable.\n{0}", Unity.Collections.LowLevel.Unsafe.UnsafeUtility.GetReasonForArrayNonBlittable(data)));
			}
			this.InternalGetData(data, 0, 0, data.Length, Marshal.SizeOf(data.GetType().GetElementType()));
		}

		// Token: 0x060010F6 RID: 4342 RVA: 0x0002F7F8 File Offset: 0x0002D9F8
		public void GetData(Array data, int managedBufferStartIndex, int computeBufferStartIndex, int count)
		{
			bool flag = data == null;
			if (flag)
			{
				throw new ArgumentNullException("data");
			}
			bool flag2 = !Unity.Collections.LowLevel.Unsafe.UnsafeUtility.IsArrayBlittable(data);
			if (flag2)
			{
				throw new ArgumentException(string.Format("Array passed to GraphicsBuffer.GetData(array) must be blittable.\n{0}", Unity.Collections.LowLevel.Unsafe.UnsafeUtility.GetReasonForArrayNonBlittable(data)));
			}
			bool flag3 = managedBufferStartIndex < 0 || computeBufferStartIndex < 0 || count < 0 || managedBufferStartIndex + count > data.Length;
			if (flag3)
			{
				throw new ArgumentOutOfRangeException(string.Format("Bad indices/count argument (managedBufferStartIndex:{0} computeBufferStartIndex:{1} count:{2})", managedBufferStartIndex, computeBufferStartIndex, count));
			}
			this.InternalGetData(data, managedBufferStartIndex, computeBufferStartIndex, count, Marshal.SizeOf(data.GetType().GetElementType()));
		}

		// Token: 0x060010F7 RID: 4343 RVA: 0x0002F89C File Offset: 0x0002DA9C
		public void InternalGetData(Array data, int managedBufferStartIndex, int computeBufferStartIndex, int count, int elemSize)
		{
			GraphicsBuffer.InternalGetDataDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(data), managedBufferStartIndex, computeBufferStartIndex, count, elemSize);
		}

		// Token: 0x060010F8 RID: 4344 RVA: 0x0002F8C7 File Offset: 0x0002DAC7
		public IntPtr GetNativeBufferPtr()
		{
			return GraphicsBuffer.GetNativeBufferPtrDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x1700025C RID: 604
		// (set) Token: 0x060010F9 RID: 4345 RVA: 0x0002F8D9 File Offset: 0x0002DAD9
		public string name
		{
			set
			{
				this.SetName(value);
			}
		}

		// Token: 0x060010FA RID: 4346 RVA: 0x0002F8E3 File Offset: 0x0002DAE3
		public void SetName(string name)
		{
			GraphicsBuffer.SetNameDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(name));
		}

		// Token: 0x060010FB RID: 4347 RVA: 0x0002F8FE File Offset: 0x0002DAFE
		public void SetCounterValue(uint counterValue)
		{
			GraphicsBuffer.SetCounterValueDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), counterValue);
		}

		// Token: 0x060010FC RID: 4348 RVA: 0x0002F914 File Offset: 0x0002DB14
		public static void CopyCountCC(ComputeBuffer src, ComputeBuffer dst, int dstOffsetBytes)
		{
			GraphicsBuffer.CopyCountCCDelegateField(IL2CPP.Il2CppObjectBaseToPtr(src), IL2CPP.Il2CppObjectBaseToPtr(dst), dstOffsetBytes);
		}

		// Token: 0x060010FD RID: 4349 RVA: 0x0002F936 File Offset: 0x0002DB36
		public static void CopyCountGC(GraphicsBuffer src, ComputeBuffer dst, int dstOffsetBytes)
		{
			GraphicsBuffer.CopyCountGCDelegateField(IL2CPP.Il2CppObjectBaseToPtr(src), IL2CPP.Il2CppObjectBaseToPtr(dst), dstOffsetBytes);
		}

		// Token: 0x060010FE RID: 4350 RVA: 0x0002F958 File Offset: 0x0002DB58
		public static void CopyCountCG(ComputeBuffer src, GraphicsBuffer dst, int dstOffsetBytes)
		{
			GraphicsBuffer.CopyCountCGDelegateField(IL2CPP.Il2CppObjectBaseToPtr(src), IL2CPP.Il2CppObjectBaseToPtr(dst), dstOffsetBytes);
		}

		// Token: 0x060010FF RID: 4351 RVA: 0x0002F97A File Offset: 0x0002DB7A
		public static void CopyCountGG(GraphicsBuffer src, GraphicsBuffer dst, int dstOffsetBytes)
		{
			GraphicsBuffer.CopyCountGGDelegateField(IL2CPP.Il2CppObjectBaseToPtr(src), IL2CPP.Il2CppObjectBaseToPtr(dst), dstOffsetBytes);
		}

		// Token: 0x06001100 RID: 4352 RVA: 0x0002F99C File Offset: 0x0002DB9C
		public static void CopyCount(ComputeBuffer src, ComputeBuffer dst, int dstOffsetBytes)
		{
			GraphicsBuffer.CopyCountCC(src, dst, dstOffsetBytes);
		}

		// Token: 0x06001101 RID: 4353 RVA: 0x0002F9A8 File Offset: 0x0002DBA8
		public static void CopyCount(GraphicsBuffer src, ComputeBuffer dst, int dstOffsetBytes)
		{
			GraphicsBuffer.CopyCountGC(src, dst, dstOffsetBytes);
		}

		// Token: 0x06001102 RID: 4354 RVA: 0x0002F9B4 File Offset: 0x0002DBB4
		public static void CopyCount(ComputeBuffer src, GraphicsBuffer dst, int dstOffsetBytes)
		{
			GraphicsBuffer.CopyCountCG(src, dst, dstOffsetBytes);
		}

		// Token: 0x06001103 RID: 4355 RVA: 0x0002F9C0 File Offset: 0x0002DBC0
		public static void CopyCount(GraphicsBuffer src, GraphicsBuffer dst, int dstOffsetBytes)
		{
			GraphicsBuffer.CopyCountGG(src, dst, dstOffsetBytes);
		}

		// Token: 0x040008B0 RID: 2224
		private static readonly IntPtr NativeFieldInfoPtr_m_Ptr;

		// Token: 0x040008B1 RID: 2225
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;

		// Token: 0x040008B2 RID: 2226
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x040008B3 RID: 2227
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Private_Void_Boolean_0;

		// Token: 0x040008B4 RID: 2228
		private static readonly IntPtr NativeMethodInfoPtr_RequiresCompute_Private_Static_Boolean_Target_0;

		// Token: 0x040008B5 RID: 2229
		private static readonly IntPtr NativeMethodInfoPtr_IsVertexIndexOrCopyOnly_Private_Static_Boolean_Target_0;

		// Token: 0x040008B6 RID: 2230
		private static readonly IntPtr NativeMethodInfoPtr_InitBuffer_Private_Static_IntPtr_Target_Int32_Int32_0;

		// Token: 0x040008B7 RID: 2231
		private static readonly IntPtr NativeMethodInfoPtr_DestroyBuffer_Private_Static_Void_GraphicsBuffer_0;

		// Token: 0x040008B8 RID: 2232
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Target_Int32_Int32_0;

		// Token: 0x040008B9 RID: 2233
		private static readonly IntPtr NativeMethodInfoPtr_Release_Public_Void_0;

		// Token: 0x040008BA RID: 2234
		private static readonly IntPtr NativeMethodInfoPtr_get_count_Public_get_Int32_0;

		// Token: 0x040008BB RID: 2235
		private static readonly IntPtr NativeMethodInfoPtr_get_stride_Public_get_Int32_0;

		// Token: 0x040008BC RID: 2236
		private static readonly GraphicsBuffer.IsValidBufferDelegate IsValidBufferDelegateField;

		// Token: 0x040008BD RID: 2237
		private static readonly GraphicsBuffer.get_targetDelegate get_targetDelegateField;

		// Token: 0x040008BE RID: 2238
		private static readonly GraphicsBuffer.InternalSetNativeDataDelegate InternalSetNativeDataDelegateField;

		// Token: 0x040008BF RID: 2239
		private static readonly GraphicsBuffer.InternalSetDataDelegate InternalSetDataDelegateField;

		// Token: 0x040008C0 RID: 2240
		private static readonly GraphicsBuffer.InternalGetDataDelegate InternalGetDataDelegateField;

		// Token: 0x040008C1 RID: 2241
		private static readonly GraphicsBuffer.GetNativeBufferPtrDelegate GetNativeBufferPtrDelegateField;

		// Token: 0x040008C2 RID: 2242
		private static readonly GraphicsBuffer.SetNameDelegate SetNameDelegateField;

		// Token: 0x040008C3 RID: 2243
		private static readonly GraphicsBuffer.SetCounterValueDelegate SetCounterValueDelegateField;

		// Token: 0x040008C4 RID: 2244
		private static readonly GraphicsBuffer.CopyCountCCDelegate CopyCountCCDelegateField;

		// Token: 0x040008C5 RID: 2245
		private static readonly GraphicsBuffer.CopyCountGCDelegate CopyCountGCDelegateField;

		// Token: 0x040008C6 RID: 2246
		private static readonly GraphicsBuffer.CopyCountCGDelegate CopyCountCGDelegateField;

		// Token: 0x040008C7 RID: 2247
		private static readonly GraphicsBuffer.CopyCountGGDelegate CopyCountGGDelegateField;

		// Token: 0x02000356 RID: 854
		[Flags]
		public enum Target
		{
			// Token: 0x040008C9 RID: 2249
			Vertex = 1,
			// Token: 0x040008CA RID: 2250
			Index = 2,
			// Token: 0x040008CB RID: 2251
			CopySource = 4,
			// Token: 0x040008CC RID: 2252
			CopyDestination = 8,
			// Token: 0x040008CD RID: 2253
			Structured = 16,
			// Token: 0x040008CE RID: 2254
			Raw = 32,
			// Token: 0x040008CF RID: 2255
			Append = 64,
			// Token: 0x040008D0 RID: 2256
			Counter = 128,
			// Token: 0x040008D1 RID: 2257
			IndirectArguments = 256,
			// Token: 0x040008D2 RID: 2258
			Constant = 512
		}

		// Token: 0x02000357 RID: 855
		public struct IndirectDrawArgs
		{
		}

		// Token: 0x02000358 RID: 856
		public struct IndirectDrawIndexedArgs
		{
		}

		// Token: 0x02000359 RID: 857
		// (Invoke) Token: 0x06001105 RID: 4357
		private delegate bool IsValidBufferDelegate(IntPtr buf);

		// Token: 0x0200035A RID: 858
		// (Invoke) Token: 0x06001107 RID: 4359
		private delegate GraphicsBuffer.Target get_targetDelegate(IntPtr @this);

		// Token: 0x0200035B RID: 859
		// (Invoke) Token: 0x06001109 RID: 4361
		private delegate void InternalSetNativeDataDelegate(IntPtr @this, IntPtr data, int nativeBufferStartIndex, int graphicsBufferStartIndex, int count, int elemSize);

		// Token: 0x0200035C RID: 860
		// (Invoke) Token: 0x0600110B RID: 4363
		private delegate void InternalSetDataDelegate(IntPtr @this, IntPtr data, int managedBufferStartIndex, int graphicsBufferStartIndex, int count, int elemSize);

		// Token: 0x0200035D RID: 861
		// (Invoke) Token: 0x0600110D RID: 4365
		private delegate void InternalGetDataDelegate(IntPtr @this, IntPtr data, int managedBufferStartIndex, int computeBufferStartIndex, int count, int elemSize);

		// Token: 0x0200035E RID: 862
		// (Invoke) Token: 0x0600110F RID: 4367
		private delegate IntPtr GetNativeBufferPtrDelegate(IntPtr @this);

		// Token: 0x0200035F RID: 863
		// (Invoke) Token: 0x06001111 RID: 4369
		private delegate void SetNameDelegate(IntPtr @this, IntPtr name);

		// Token: 0x02000360 RID: 864
		// (Invoke) Token: 0x06001113 RID: 4371
		private delegate void SetCounterValueDelegate(IntPtr @this, uint counterValue);

		// Token: 0x02000361 RID: 865
		// (Invoke) Token: 0x06001115 RID: 4373
		private delegate void CopyCountCCDelegate(IntPtr src, IntPtr dst, int dstOffsetBytes);

		// Token: 0x02000362 RID: 866
		// (Invoke) Token: 0x06001117 RID: 4375
		private delegate void CopyCountGCDelegate(IntPtr src, IntPtr dst, int dstOffsetBytes);

		// Token: 0x02000363 RID: 867
		// (Invoke) Token: 0x06001119 RID: 4377
		private delegate void CopyCountCGDelegate(IntPtr src, IntPtr dst, int dstOffsetBytes);

		// Token: 0x02000364 RID: 868
		// (Invoke) Token: 0x0600111B RID: 4379
		private delegate void CopyCountGGDelegate(IntPtr src, IntPtr dst, int dstOffsetBytes);
	}
}
