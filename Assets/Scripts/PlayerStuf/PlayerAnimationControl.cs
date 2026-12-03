using System;
using UnityEngine;

namespace FrostGame.PlayerStuf
{
    public class PlayerAnimationControl : MonoBehaviour
    {
        [Serializable]
        class SpriteAndOrder
        {
            public Sprite sprite;
            public int order;
            public SpriteAndOrder(Sprite s, int o)
            {
                sprite = s;
                order = o;
            }

            public SpriteAndOrder()
            {
                sprite = null;
                order = 0;
            }
        }

        [SerializeField] private Animator _animator;
        [SerializeField]private PlayerControl playerControl;
        [SerializeField] private SpriteAndOrder[] right_side_sprites;
        [SerializeField] private SpriteAndOrder[] left_side_sprites;
        [SerializeField] private SpriteAndOrder[] front_sprites;
        [SerializeField] private SpriteAndOrder[] back_sprites;

        [SerializeField] private SpriteRenderer[] part_sprite_renderer;
        // Start is called once before the first execution of Update after the MonoBehaviour is created

        int directionIndex = 0;
        int lastDirectionIndex = 0;

        void Start()
        {
            playerControl.OnMove += HandleMove;
        }

        

        private void HandleMove(Vector2 vector)
        {
            if(vector == Vector2.zero)
            {
                directionIndex = 0;
                if(directionIndex != lastDirectionIndex)
                {
                    lastDirectionIndex = directionIndex;
                    _animator.Play("PlayerIdle");
                }
                
            }
            else
            {
                //up direction move
                if (vector.x == 0 && vector.y > 0)
                {
                    directionIndex = 1;
                    if (directionIndex != lastDirectionIndex)
                    {
                        lastDirectionIndex = directionIndex;
                        UpAnimation();
                    }
                    return;
                }

                //right up direction move
                if (vector.x > 0 && vector.y >0)
                {
                    directionIndex = 2;
                    if (directionIndex != lastDirectionIndex)
                    {
                        lastDirectionIndex = directionIndex;
                        RightUpCornerAnimation(vector);
                    }
                    return;
                }

                //right direction move
                if (vector.x > 0 && vector.y == 0)
                {
                    directionIndex = 3;
                    if (directionIndex != lastDirectionIndex)
                    {
                        lastDirectionIndex = directionIndex;
                        RightAnimation();
                    }
                    return;
                }

                //right bottom direction move
                if (vector.x > 0 && vector.y < 0)
                {
                    directionIndex = 4;
                    if (directionIndex != lastDirectionIndex)
                    {
                        lastDirectionIndex = directionIndex;
                        RightBottomCornerAnimation(vector);
                    }
                    return;
                }

                //bottom direction move
                if (vector.x == 0 && vector.y < 0 && directionIndex != 5)
                {
                    directionIndex = 5;
                    if (directionIndex != lastDirectionIndex)
                    {
                        lastDirectionIndex = directionIndex;
                        BottomAnimation();
                    }
                    return;
                }

                //left bottom direction move
                if (vector.x < 0 && vector.y < 0 && directionIndex != 6)
                {
                    directionIndex = 6;
                    if (directionIndex != lastDirectionIndex)
                    {
                        lastDirectionIndex = directionIndex;
                        LeftBottomCornerAnimation(vector);
                    }
                    return;
                }

                //left direction move
                if (vector.x < 0 && vector.y == 0 && directionIndex != 7)
                {
                    directionIndex = 7;
                    if (directionIndex != lastDirectionIndex)
                    {
                        lastDirectionIndex = directionIndex;
                        LeftAnimation();
                    }
                    return;
                }

                //left up direction move
                if (vector.x < 0 && vector.y > 0 && directionIndex != 8)
                {
                    directionIndex = 8;
                    if (directionIndex != lastDirectionIndex)
                    {
                        lastDirectionIndex = directionIndex;
                        LeftUpCornerAnimation(vector);
                    }
                    return;
                }
            }
        }

        private void UpAnimation()
        {
            for (int i = 0; i < part_sprite_renderer.Length; i++)
            {
                part_sprite_renderer[i].sprite = back_sprites[i].sprite;
                part_sprite_renderer[i].sortingOrder = back_sprites[i].order;
            }
            _animator.Play("PlayerFrontMove");
        }

        private void RightUpCornerAnimation(Vector2 vector)
        {
            if (Math.Abs(vector.x) > Math.Abs(vector.y))
            {
                RightAnimation();
            }
            else
            {
                UpAnimation();
            }

        }

        private void RightAnimation()
        {
            for (int i = 0; i < part_sprite_renderer.Length; i++)
            {
                part_sprite_renderer[i].sprite = right_side_sprites[i].sprite;
                part_sprite_renderer[i].sortingOrder = right_side_sprites[i].order;
            }
            _animator.Play("PlayerSideMove");
        }

        private void RightBottomCornerAnimation(Vector2 vector)
        {
            if (Math.Abs(vector.x) > Math.Abs(vector.y))
            {
                RightAnimation();
            }
            else
            {
                BottomAnimation();
            }

        }

        private void BottomAnimation()
        {
            for (int i = 0; i < part_sprite_renderer.Length; i++)
            {
                part_sprite_renderer[i].sprite = front_sprites[i].sprite;
                part_sprite_renderer[i].sortingOrder = front_sprites[i].order;
            }
            _animator.Play("PlayerFrontMove");
        }

        private void LeftBottomCornerAnimation(Vector2 vector)
        {
            if (Math.Abs(vector.x) > Math.Abs(vector.y))
            {
                LeftAnimation();
            }
            else
            {
                BottomAnimation();
            }

        }

        private void LeftAnimation()
        {
            for (int i = 0; i < part_sprite_renderer.Length; i++)
            {
                part_sprite_renderer[i].sprite = left_side_sprites[i].sprite;
                part_sprite_renderer[i].sortingOrder = left_side_sprites[i].order;
            }
            _animator.Play("PlayerSideMove");
        }

        private void LeftUpCornerAnimation(Vector2 vector)
        {
            if (Math.Abs(vector.x) > Math.Abs(vector.y))
            {
                LeftAnimation();
            }
            else
            {
                UpAnimation();
            }

        }

        // Update is called once per frame
        void Update()
        {

        }
    }
}
