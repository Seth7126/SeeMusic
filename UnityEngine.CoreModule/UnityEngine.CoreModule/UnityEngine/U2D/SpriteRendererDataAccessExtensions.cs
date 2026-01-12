using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Unity.Collections;

namespace UnityEngine.U2D
{
	// Token: 0x02000C17 RID: 3095
	public static class SpriteRendererDataAccessExtensions
	{
		// Token: 0x06003B43 RID: 15171 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void SetDeformableBuffer(SpriteRenderer spriteRenderer, Unity.Collections.NativeArray<byte> src)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003B44 RID: 15172 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void SetDeformableBuffer(SpriteRenderer spriteRenderer, Unity.Collections.NativeArray<Vector3> src)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003B45 RID: 15173 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void SetBatchDeformableBufferAndLocalAABBArray(Il2CppReferenceArray<SpriteRenderer> spriteRenderers, Unity.Collections.NativeArray<IntPtr> buffers, Unity.Collections.NativeArray<int> bufferSizes, Unity.Collections.NativeArray<Bounds> bounds)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003B46 RID: 15174 RVA: 0x000B4380 File Offset: 0x000B2580
		public unsafe static bool IsUsingDeformableBuffer(SpriteRenderer spriteRenderer, IntPtr buffer)
		{
			return SpriteRendererDataAccessExtensions.IsUsingDeformableBuffer(spriteRenderer, (void*)buffer);
		}

		// Token: 0x06003B47 RID: 15175 RVA: 0x000B439E File Offset: 0x000B259E
		public static void DeactivateDeformableBuffer(SpriteRenderer renderer)
		{
			SpriteRendererDataAccessExtensions.DeactivateDeformableBufferDelegateField(IL2CPP.Il2CppObjectBaseToPtr(renderer));
		}

		// Token: 0x06003B49 RID: 15177 RVA: 0x000B440C File Offset: 0x000B260C
		public static void SetLocalAABB(SpriteRenderer renderer, Bounds aabb)
		{
			SpriteRendererDataAccessExtensions.SetLocalAABB_Injected(renderer, ref aabb);
		}

		// Token: 0x06003B4A RID: 15178 RVA: 0x000B4416 File Offset: 0x000B2616
		public unsafe static void SetDeformableBuffer(SpriteRenderer spriteRenderer, void* src, int count)
		{
			SpriteRendererDataAccessExtensions.SetDeformableBufferDelegateField(IL2CPP.Il2CppObjectBaseToPtr(spriteRenderer), IL2CPP.Il2CppObjectBaseToPtr(src), count);
		}

		// Token: 0x06003B4B RID: 15179 RVA: 0x000B4438 File Offset: 0x000B2638
		public unsafe static void SetBatchDeformableBufferAndLocalAABBArray(Il2CppReferenceArray<SpriteRenderer> spriteRenderers, void* buffers, void* bufferSizes, void* bounds, int count)
		{
			SpriteRendererDataAccessExtensions.SetBatchDeformableBufferAndLocalAABBArrayDelegateField(IL2CPP.Il2CppObjectBaseToPtr(spriteRenderers), IL2CPP.Il2CppObjectBaseToPtr(buffers), IL2CPP.Il2CppObjectBaseToPtr(bufferSizes), IL2CPP.Il2CppObjectBaseToPtr(bounds), count);
		}

		// Token: 0x06003B4C RID: 15180 RVA: 0x000B446C File Offset: 0x000B266C
		public unsafe static bool IsUsingDeformableBuffer(SpriteRenderer spriteRenderer, void* buffer)
		{
			return SpriteRendererDataAccessExtensions.IsUsingDeformableBufferDelegateField(IL2CPP.Il2CppObjectBaseToPtr(spriteRenderer), IL2CPP.Il2CppObjectBaseToPtr(buffer));
		}

		// Token: 0x06003B4D RID: 15181 RVA: 0x000B448A File Offset: 0x000B268A
		public static void SetLocalAABB_Injected(SpriteRenderer renderer, ref Bounds aabb)
		{
			SpriteRendererDataAccessExtensions.SetLocalAABB_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtr(renderer), ref aabb);
		}

		// Token: 0x04002655 RID: 9813
		private static readonly SpriteRendererDataAccessExtensions.DeactivateDeformableBufferDelegate DeactivateDeformableBufferDelegateField = IL2CPP.ResolveICall<SpriteRendererDataAccessExtensions.DeactivateDeformableBufferDelegate>("UnityEngine.U2D.SpriteRendererDataAccessExtensions::DeactivateDeformableBuffer");

		// Token: 0x04002656 RID: 9814
		private static readonly SpriteRendererDataAccessExtensions.SetDeformableBufferDelegate SetDeformableBufferDelegateField = IL2CPP.ResolveICall<SpriteRendererDataAccessExtensions.SetDeformableBufferDelegate>("UnityEngine.U2D.SpriteRendererDataAccessExtensions::SetDeformableBuffer");

		// Token: 0x04002657 RID: 9815
		private static readonly SpriteRendererDataAccessExtensions.SetBatchDeformableBufferAndLocalAABBArrayDelegate SetBatchDeformableBufferAndLocalAABBArrayDelegateField = IL2CPP.ResolveICall<SpriteRendererDataAccessExtensions.SetBatchDeformableBufferAndLocalAABBArrayDelegate>("UnityEngine.U2D.SpriteRendererDataAccessExtensions::SetBatchDeformableBufferAndLocalAABBArray");

		// Token: 0x04002658 RID: 9816
		private static readonly SpriteRendererDataAccessExtensions.IsUsingDeformableBufferDelegate IsUsingDeformableBufferDelegateField = IL2CPP.ResolveICall<SpriteRendererDataAccessExtensions.IsUsingDeformableBufferDelegate>("UnityEngine.U2D.SpriteRendererDataAccessExtensions::IsUsingDeformableBuffer");

		// Token: 0x04002659 RID: 9817
		private static readonly SpriteRendererDataAccessExtensions.SetLocalAABB_InjectedDelegate SetLocalAABB_InjectedDelegateField = IL2CPP.ResolveICall<SpriteRendererDataAccessExtensions.SetLocalAABB_InjectedDelegate>("UnityEngine.U2D.SpriteRendererDataAccessExtensions::SetLocalAABB_Injected");

		// Token: 0x02000C18 RID: 3096
		// (Invoke) Token: 0x06003B4F RID: 15183
		private delegate void DeactivateDeformableBufferDelegate(IntPtr renderer);

		// Token: 0x02000C19 RID: 3097
		// (Invoke) Token: 0x06003B51 RID: 15185
		private delegate void SetDeformableBufferDelegate(IntPtr spriteRenderer, IntPtr src, int count);

		// Token: 0x02000C1A RID: 3098
		// (Invoke) Token: 0x06003B53 RID: 15187
		private delegate void SetBatchDeformableBufferAndLocalAABBArrayDelegate(IntPtr spriteRenderers, IntPtr buffers, IntPtr bufferSizes, IntPtr bounds, int count);

		// Token: 0x02000C1B RID: 3099
		// (Invoke) Token: 0x06003B55 RID: 15189
		private delegate bool IsUsingDeformableBufferDelegate(IntPtr spriteRenderer, IntPtr buffer);

		// Token: 0x02000C1C RID: 3100
		// (Invoke) Token: 0x06003B57 RID: 15191
		private delegate void SetLocalAABB_InjectedDelegate(IntPtr renderer, IntPtr aabb);
	}
}
